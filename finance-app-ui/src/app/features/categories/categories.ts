import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { fieldError, errorMessage } from '../../core/errors';
import { Category, Concept } from '../../core/models';
import { requiredText } from '../../core/validators';
import { CategoriesAndConcepts, Classification } from '../../services/classification';

/** What the only form of the screen is editing. Without `current` it creates a new one. */
type Editing =
    | { readonly what: 'category'; readonly current?: Category }
    | { readonly what: 'concept'; readonly category: Category; readonly current?: Concept };

/** Categories of the user with their concepts: create, rename, deactivate and delete. */
@Component({
    selector: 'app-categories',
    imports: [NgTemplateOutlet, ReactiveFormsModule],
    templateUrl: './categories.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Categories {
    private readonly classification = inject(Classification);

    /** `undefined` while loading. */
    private readonly data = signal<CategoriesAndConcepts | undefined>(undefined);
    protected readonly groups = computed(() => {
        const data = this.data();
        return data?.categories.map((category) => ({
            category,
            concepts: data.concepts.filter((c) => c.categoryId === category.id),
        }));
    });
    protected readonly editing = signal<Editing | null>(null);
    protected readonly error = signal<string | null>(null);
    protected readonly busy = signal(false);
    protected readonly form = inject(NonNullableFormBuilder).group({
        name: ['', [requiredText, Validators.minLength(2), Validators.maxLength(50)]],
    });
    protected readonly errorOf = fieldError;

    constructor() {
        this.load();
    }

    protected edit(editing: Editing): void {
        this.error.set(null);
        this.form.reset({ name: editing.current?.name ?? '' });
        this.editing.set(editing);
    }

    /** Whether the form belongs in this place of the list: on the row it renames, or under the category it adds to. */
    protected isBeingEdited(category: Category, concept?: Concept): boolean {
        const editing = this.editing();
        if (editing === null) return false;
        return editing.what === 'category'
            ? concept === undefined && editing.current?.id === category.id
            : editing.category.id === category.id && editing.current?.id === concept?.id;
    }

    protected save(editing: Editing): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.busy()) return;

        const name = this.form.getRawValue().name.trim();
        this.run(
            editing.what === 'category'
                ? this.classification.saveCategory(name, editing.current?.id)
                : this.classification.saveConcept(name, editing.category.id, editing.current?.id),
        );
    }

    protected changeCategoryStatus({ id, isActive }: Category): void {
        this.run(this.classification.activateCategory(id, !isActive));
    }

    protected changeConceptStatus({ id, isActive }: Concept): void {
        this.run(this.classification.activateConcept(id, !isActive));
    }

    protected deleteCategory({ id, name }: Category): void {
        if (confirm(`¿Eliminar la categoría ${name} y sus conceptos?`))
            this.run(this.classification.deleteCategory(id));
    }

    protected deleteConcept({ id, name }: Concept): void {
        if (confirm(`¿Eliminar el concepto ${name}?`))
            this.run(this.classification.deleteConcept(id));
    }

    /** Runs a change, then closes the form and reads the lists again. On failure the form stays as it was. */
    private run(change: Observable<unknown>): void {
        this.busy.set(true);
        this.error.set(null);
        change.subscribe({
            next: () => {
                this.busy.set(false);
                this.editing.set(null);
                this.load();
            },
            error: (error: unknown) => {
                this.busy.set(false);
                this.error.set(errorMessage(error));
            },
        });
    }

    private load(): void {
        this.classification.list().subscribe({
            next: (data) => this.data.set(data),
            error: (error: unknown) => {
                this.data.update((data) => data ?? { categories: [], concepts: [] });
                this.error.set(errorMessage(error));
            },
        });
    }
}
