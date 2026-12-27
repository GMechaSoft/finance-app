import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { formatDate } from '../../core/format';
import { Account, ScheduledMovement } from '../../core/models';
import { describeScheduled } from '../../core/scheduled';
import { CategoriesAndConcepts } from '../../services/classification';

/** Table of plans. A pending one can be marked done, changed or deleted; a done one can only be deleted. */
@Component({
    selector: 'app-scheduled-list',
    templateUrl: './scheduled-list.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduledList {
    readonly plans = input.required<ScheduledMovement[]>();
    /** Every account of the user, to name the accounts of each plan. */
    readonly accounts = input.required<Account[]>();
    readonly classification = input.required<CategoriesAndConcepts>();
    /** Account the list is about, which gives a transfer its sign; `null` for the month of every account. */
    readonly viewpoint = input<string | null>(null);
    readonly busy = input(false);
    /** Id of the plan whose form is open, to mark its row. */
    readonly selected = input<string | null>(null);
    readonly markDone = output<ScheduledMovement>();
    readonly edit = output<ScheduledMovement>();
    readonly remove = output<ScheduledMovement>();

    protected readonly rows = computed(() =>
        describeScheduled(
            this.plans(),
            this.accounts(),
            this.classification().categories,
            this.classification().concepts,
            this.viewpoint(),
        ).map((row) => ({
            ...row,
            done:
                row.plan.doneDate === null ? null : `Efectuado el ${formatDate(row.plan.doneDate)}`,
        })),
    );
}
