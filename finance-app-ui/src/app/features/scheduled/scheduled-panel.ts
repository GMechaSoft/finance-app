import {
    afterNextRender,
    ChangeDetectionStrategy,
    Component,
    ElementRef,
    inject,
    Injector,
    input,
    output,
    signal,
    viewChild,
} from '@angular/core';
import { errorMessage } from '../../core/errors';
import { Account, ScheduledMovement } from '../../core/models';
import { CategoriesAndConcepts } from '../../services/classification';
import { ScheduledMovements } from '../../services/scheduled-movements';
import { DoneForm } from './done-form';
import { ScheduledForm } from './scheduled-form';
import { ScheduledList } from './scheduled-list';

/** Form open in the panel: a new plan, a pending one to change, or one to mark done. */
type OpenForm =
    | { readonly mode: 'new' }
    | { readonly mode: 'change' | 'done'; readonly plan: ScheduledMovement };

/** Plans with their forms: used by the page of an account and by the page of the month. */
@Component({
    selector: 'app-scheduled-panel',
    imports: [DoneForm, ScheduledForm, ScheduledList],
    templateUrl: './scheduled-panel.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduledPanel {
    private readonly service = inject(ScheduledMovements);
    private readonly injector = inject(Injector);

    readonly plans = input.required<ScheduledMovement[]>();
    /** Every account of the user. */
    readonly accounts = input.required<Account[]>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** Account a new plan is made from, already chosen in its form. */
    readonly fromAccount = input<Account | null>(null);
    /** Day a new plan starts on. */
    readonly defaultDate = input<string | null>(null);
    /** Shown when there are no plans. */
    readonly emptyText = input('No hay movimientos programados.');
    /** A plan was stored, changed, marked done or deleted: the owner reads the plans (and balances) again. */
    readonly changed = output<void>();

    protected readonly open = signal<OpenForm | null>(null);
    protected readonly busy = signal(false);
    protected readonly error = signal<string | null>(null);
    private readonly formAnchor = viewChild<ElementRef<HTMLElement>>('formAnchor');

    /** Opens the form of a new plan. */
    openNew(): void {
        this.show({ mode: 'new' });
    }

    protected markDone(plan: ScheduledMovement): void {
        this.show({ mode: 'done', plan });
    }

    protected change(plan: ScheduledMovement): void {
        this.show({ mode: 'change', plan });
    }

    protected selectedId(): string | null {
        const open = this.open();
        return open === null || open.mode === 'new' ? null : open.plan.id;
    }

    protected remove(plan: ScheduledMovement): void {
        const question = plan.isDone
            ? '¿Eliminar este programado? El movimiento que se registró al efectuarlo se conserva.'
            : '¿Eliminar este movimiento programado?';
        if (!confirm(question)) return;
        this.busy.set(true);
        this.error.set(null);
        this.service.delete(plan.id).subscribe({
            next: () => {
                this.busy.set(false);
                if (this.selectedId() === plan.id) this.open.set(null);
                this.changed.emit();
            },
            error: (error: unknown) => {
                this.busy.set(false);
                this.error.set(errorMessage(error));
            },
        });
    }

    protected saved(): void {
        this.open.set(null);
        this.changed.emit();
    }

    private show(form: OpenForm): void {
        this.error.set(null);
        this.open.set(form);
        // On a tablet the form opens far from the row that was pressed.
        afterNextRender(
            () =>
                this.formAnchor()?.nativeElement.scrollIntoView?.({
                    behavior: 'smooth',
                    block: 'start',
                }),
            { injector: this.injector },
        );
    }
}
