import { Routes } from '@angular/router';
import { requireSession, requireNoSession } from './core/authentication';
import { Categories } from './features/categories/categories';
import { AccountDetail } from './features/accounts/account-detail';
import { AccountForm } from './features/accounts/account-form';
import { AccountList } from './features/accounts/account-list';
import { Login } from './features/login/login';
import { Register } from './features/register/register';
import { StatementPage } from './features/card/statement-page';
import { CardPage } from './features/card/card-page';
import { LoanPage } from './features/loan/loan-page';
import { Holders } from './features/holders/holders';
import { ScheduledPage } from './features/scheduled/scheduled-page';

/** Accounts are addressed by name, never by id (see `accountSlugs`). */
export const routes: Routes = [
    { path: 'login', component: Login, canActivate: [requireNoSession], title: 'Iniciar sesión' },
    { path: 'register', component: Register, canActivate: [requireNoSession], title: 'Registro' },
    {
        path: '',
        canActivate: [requireSession],
        children: [
            { path: 'programados', component: ScheduledPage, title: 'Programados' },
            { path: 'categorias', component: Categories, title: 'Categorías' },
            { path: 'titulares', component: Holders, title: 'Titulares' },
            { path: 'cuentas', component: AccountList, title: 'Cuentas' },
            // Not under /cuentas: an account can be named "Nueva".
            { path: 'nueva-cuenta', component: AccountForm, title: 'Nueva cuenta' },
            { path: 'cuentas/:slug', component: AccountDetail, title: 'Cuenta' },
            { path: 'cuentas/:slug/tarjeta', component: CardPage, title: 'Cupo, fechas y tasas' },
            { path: 'cuentas/:slug/extracto', component: StatementPage, title: 'Extracto' },
            { path: 'cuentas/:slug/credito', component: LoanPage, title: 'Condiciones y cuotas' },
            { path: 'cuentas/:slug/editar', component: AccountForm, title: 'Editar cuenta' },
            { path: '', redirectTo: 'cuentas', pathMatch: 'full' },
        ],
    },
    { path: '**', redirectTo: 'cuentas' },
];
