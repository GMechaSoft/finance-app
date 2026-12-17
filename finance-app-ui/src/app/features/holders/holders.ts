import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { fieldError, errorMessage } from '../../core/errors';
import { fullName, optionalText } from '../../core/format';
import { Person } from '../../core/models';
import { requiredText } from '../../core/validators';
import { Persons } from '../../services/persons';

const MAX_LENGTH = 50;

/** Account holders: list, and one form to create or edit. */
@Component({
    selector: 'app-holders',
    imports: [ReactiveFormsModule],
    templateUrl: './holders.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Holders {
    private readonly persons = inject(Persons);

    protected readonly form = inject(NonNullableFormBuilder).group({
        name: ['', [requiredText, Validators.maxLength(MAX_LENGTH)]],
        middleName: ['', Validators.maxLength(MAX_LENGTH)],
        firstSurname: ['', [requiredText, Validators.maxLength(MAX_LENGTH)]],
        secondSurname: ['', Validators.maxLength(MAX_LENGTH)],
    });
    /** `undefined` while loading. */
    protected readonly list = signal<Person[] | undefined>(undefined);
    protected readonly editing = signal<Person | null>(null);
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly errorOf = fieldError;
    protected readonly fullName = fullName;

    constructor() {
        this.load();
    }

    protected edit(person: Person): void {
        this.editing.set(person);
        this.error.set(null);
        this.form.reset({
            name: person.name,
            middleName: person.middleName ?? '',
            firstSurname: person.firstSurname,
            secondSurname: person.secondSurname ?? '',
        });
    }

    protected cancel(): void {
        this.editing.set(null);
        this.error.set(null);
        this.form.reset();
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const value = this.form.getRawValue();
        this.submitting.set(true);
        this.error.set(null);
        this.persons
            .save(
                {
                    name: value.name,
                    middleName: optionalText(value.middleName),
                    firstSurname: value.firstSurname,
                    secondSurname: optionalText(value.secondSurname),
                },
                this.editing()?.id,
            )
            .subscribe({
                next: () => {
                    this.submitting.set(false);
                    this.cancel();
                    this.load();
                },
                error: (error: unknown) => {
                    this.submitting.set(false);
                    this.error.set(errorMessage(error));
                },
            });
    }

    protected delete(person: Person): void {
        if (!confirm(`¿Eliminar a ${fullName(person)}?`)) return;
        this.error.set(null);
        this.persons.delete(person.id).subscribe({
            next: () => {
                if (this.editing()?.id === person.id) this.cancel();
                this.load();
            },
            error: (error: unknown) => this.error.set(errorMessage(error)),
        });
    }

    private load(): void {
        this.persons.list().subscribe({
            next: (persons) => this.list.set(persons),
            error: (error: unknown) => {
                this.list.update((list) => list ?? []);
                this.error.set(errorMessage(error));
            },
        });
    }
}
