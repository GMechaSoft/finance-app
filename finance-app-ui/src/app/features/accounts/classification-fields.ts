import { ChangeDetectionStrategy, Component, computed, input, OnInit, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { eligibleCategories, eligibleConcepts } from '../../core/classification';
import { CategoriesAndConcepts } from '../../services/classification';

/** Category and concept fields of a movement form. The form keeps the controls. */
@Component({
    selector: 'app-classification-fields',
    imports: [ReactiveFormsModule],
    templateUrl: './classification-fields.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    // Its fields take part in the grid of the form.
    host: { style: 'display: contents' },
})
export class ClassificationFields implements OnInit {
    readonly options = input.required<CategoriesAndConcepts>();
    readonly categoryId = input.required<FormControl<string | null>>();
    readonly conceptId = input.required<FormControl<string | null>>();

    private readonly chosen = signal<string | null>(null);
    /** What the movement already has: it stays available even if it is inactive now. */
    private readonly current = signal<{ category: string | null; concept: string | null }>({
        category: null,
        concept: null,
    });
    protected readonly categories = computed(() =>
        eligibleCategories(this.options().categories, this.current().category),
    );
    protected readonly concepts = computed(() =>
        eligibleConcepts(this.options().concepts, this.chosen(), this.current().concept),
    );

    ngOnInit(): void {
        const category = this.categoryId().value;
        this.current.set({ category, concept: this.conceptId().value });
        this.chosen.set(category);
    }

    /** A concept belongs to one category, so it does not survive the change. */
    protected changeCategory(): void {
        this.conceptId().setValue(null);
        this.chosen.set(this.categoryId().value);
    }
}
