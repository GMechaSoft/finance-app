import {
    ChangeDetectionStrategy,
    Component,
    computed,
    inject,
    input,
    OnInit,
    signal,
    viewChild,
} from '@angular/core';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { errorMessage } from '../../core/errors';
import { monthOf, todayIso } from '../../core/format';
import { Account, ScheduledMovement } from '../../core/models';
import { Accounts } from '../../services/accounts';
import { CategoriesAndConcepts, Classification } from '../../services/classification';
import { ScheduledMovements } from '../../services/scheduled-movements';
import { ScheduledPanel } from './scheduled-panel';

const MONTH = /^\d{4}-(0[1-9]|1[0-2])$/;

/** Plans of a month, pending and done, including those with no account yet. */
@Component({
    selector: 'app-scheduled-page',
    imports: [ScheduledPanel],
    templateUrl: './scheduled-page.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ScheduledPage implements OnInit {
    private readonly service = inject(ScheduledMovements);
    private readonly accountService = inject(Accounts);
    private readonly classificationService = inject(Classification);
    private readonly router = inject(Router);

    /** `?mes=YYYY-MM`; the current month when it is missing or wrong. */
    readonly mes = input<string | undefined>();

    protected readonly month = computed(() => {
        const month = this.mes();
        return month !== undefined && MONTH.test(month) ? month : monthOf(todayIso());
    });
    /** A new plan starts on the first day of the month shown, unless it is the current one. */
    protected readonly defaultDate = computed(() =>
        this.month() === monthOf(todayIso()) ? todayIso() : `${this.month()}-01`,
    );
    protected readonly title = computed(() => {
        const [year, month] = this.month().split('-').map(Number);
        const name = new Intl.DateTimeFormat('es-CO', { month: 'long' }).format(
            new Date(year, month - 1, 1),
        );
        return `${name} de ${year}`;
    });
    protected readonly plans = signal<ScheduledMovement[]>([]);
    protected readonly accounts = signal<Account[]>([]);
    protected readonly classification = signal<CategoriesAndConcepts>({
        categories: [],
        concepts: [],
    });
    protected readonly loading = signal(true);
    protected readonly error = signal<string | null>(null);
    private readonly panel = viewChild(ScheduledPanel);

    ngOnInit(): void {
        forkJoin({
            accounts: this.accountService.list(),
            classification: this.classificationService.list(),
        }).subscribe({
            next: ({ accounts, classification }) => {
                this.accounts.set(accounts);
                this.classification.set(classification);
                this.read();
            },
            error: (error: unknown) => this.fail(error),
        });
    }

    protected openNew(): void {
        this.panel()?.openNew();
    }

    /** Moves to the previous (-1) or the next (+1) month. */
    protected move(months: number): void {
        const [year, month] = this.month().split('-').map(Number);
        const target = new Date(year, month - 1 + months, 1);
        this.goTo(`${target.getFullYear()}-${String(target.getMonth() + 1).padStart(2, '0')}`);
    }

    protected pick(event: Event): void {
        const month = (event.target as HTMLInputElement).value;
        if (MONTH.test(month)) this.goTo(month);
    }

    protected read(): void {
        this.error.set(null);
        this.service.list({ month: this.month() }).subscribe({
            next: (plans) => {
                this.plans.set(plans);
                this.loading.set(false);
            },
            error: (error: unknown) => this.fail(error),
        });
    }

    private goTo(month: string): void {
        void this.router
            .navigate([], { queryParams: { mes: month }, replaceUrl: true })
            .then(() => this.read());
    }

    private fail(error: unknown): void {
        this.error.set(errorMessage(error));
        this.loading.set(false);
    }
}
