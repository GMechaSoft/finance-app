import {
    ChangeDetectionStrategy,
    Component,
    inject,
    input,
    OnInit,
    output,
    signal,
} from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { fieldError, errorMessage } from '../../core/errors';
import { formatDate, todayIso, options, optionalText, NOTE_TYPE } from '../../core/format';
import { Note, NoteType } from '../../core/models';
import { twoDecimals } from '../../core/validators';
import { CategoriesAndConcepts } from '../../services/classification';
import { Notes } from '../../services/notes';
import { ClassificationFields } from './classification-fields';

/** Registers a movement on an account, or corrects an existing one. */
@Component({
    selector: 'app-note-form',
    imports: [ClassificationFields, ReactiveFormsModule],
    templateUrl: './note-form.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class NoteForm implements OnInit {
    private readonly notes = inject(Notes);
    private readonly fb = inject(FormBuilder);

    readonly accountId = input.required<string>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** Movement to correct; `null` to register one. Read once: create the component again for another one. */
    readonly note = input<Note | null>(null);
    /**
     * Type of the movement when the account does not let the user choose it, as in a card, where a
     * refund is always a credit. `null` shows the choice.
     */
    readonly fixedType = input<NoteType | null>(null);
    /** Name of what is registered, such as "devolución"; without it, "movimiento". */
    readonly subject = input('movimiento');
    /** Whether `subject` is feminine, which changes "Nuevo" to "Nueva". */
    readonly feminine = input(false);
    /** The movement was stored, so the balance changed. */
    readonly saved = output<void>();
    readonly cancelled = output<void>();

    protected readonly form = this.fb.group({
        type: this.fb.nonNullable.control<NoteType>(NoteType.Debit),
        amount: this.fb.control<number | null>(null, [
            Validators.required,
            Validators.min(0.01),
            twoDecimals,
        ]),
        date: this.fb.nonNullable.control(todayIso(), Validators.required),
        categoryId: this.fb.control<string | null>(null),
        conceptId: this.fb.control<string | null>(null),
        comment: this.fb.nonNullable.control('', Validators.maxLength(500)),
    });
    protected readonly error = signal<string | null>(null);
    protected readonly submitting = signal(false);
    protected readonly types = options(NOTE_TYPE);
    protected readonly errorOf = fieldError;

    /** Says which movement is corrected: the form opens away from its row. */
    protected heading(): string {
        const note = this.note();
        if (note === null) return `${this.feminine() ? 'Nueva' : 'Nuevo'} ${this.subject()}`;
        const detail = [formatDate(note.date), note.comment].filter((part) => part !== null);
        return `Corregir ${this.subject()}: ${detail.join(' · ')}`;
    }

    ngOnInit(): void {
        const note = this.note();
        const fixedType = this.fixedType();
        if (fixedType !== null) this.form.controls.type.setValue(fixedType);
        if (note === null) return;
        this.form.reset({ ...note, comment: note.comment ?? '' });
        // The type is the direction of a transfer, and a purchase is always a debit.
        if (note.transferId !== null || note.instalmentCount !== null)
            this.form.controls.type.disable();
    }

    protected save(): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.submitting()) return;

        const { amount, ...rest } = this.form.getRawValue();
        // Already validated as required; the check is for the compiler.
        if (amount === null) return;

        this.submitting.set(true);
        this.error.set(null);
        this.notes
            .save(
                {
                    ...rest,
                    amount,
                    comment: optionalText(rest.comment),
                    accountId: this.accountId(),
                },
                this.note()?.id,
            )
            .subscribe({
                next: () => this.saved.emit(),
                error: (error: unknown) => {
                    this.error.set(errorMessage(error));
                    this.submitting.set(false);
                },
            });
    }
}
