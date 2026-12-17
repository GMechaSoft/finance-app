import { Routes } from '@angular/router';
import { conSesion, sinSesion } from './core/autenticacion';
import { Categorias } from './features/categorias/categorias';
import { DetalleCuenta } from './features/cuentas/detalle-cuenta';
import { FormularioCuenta } from './features/cuentas/formulario-cuenta';
import { ListaCuentas } from './features/cuentas/lista-cuentas';
import { Login } from './features/login/login';
import { Register } from './features/register/register';
import { PaginaExtracto } from './features/tarjeta/pagina-extracto';
import { PaginaTarjeta } from './features/tarjeta/pagina-tarjeta';
import { Titulares } from './features/titulares/titulares';

/** Accounts are addressed by name, never by id (see `slugsDeCuentas`). */
export const routes: Routes = [
    { path: 'login', component: Login, canActivate: [sinSesion], title: 'Iniciar sesión' },
    { path: 'register', component: Register, canActivate: [sinSesion], title: 'Registro' },
    {
        path: '',
        canActivate: [conSesion],
        children: [
            { path: 'categorias', component: Categorias, title: 'Categorías' },
            { path: 'titulares', component: Titulares, title: 'Titulares' },
            { path: 'cuentas', component: ListaCuentas, title: 'Cuentas' },
            // Not under /cuentas: an account can be named "Nueva".
            { path: 'nueva-cuenta', component: FormularioCuenta, title: 'Nueva cuenta' },
            { path: 'cuentas/:slug', component: DetalleCuenta, title: 'Cuenta' },
            { path: 'cuentas/:slug/tarjeta', component: PaginaTarjeta, title: 'Tarjeta' },
            { path: 'cuentas/:slug/extracto', component: PaginaExtracto, title: 'Extracto' },
            { path: 'cuentas/:slug/editar', component: FormularioCuenta, title: 'Editar cuenta' },
            { path: '', redirectTo: 'cuentas', pathMatch: 'full' },
        ],
    },
    { path: '**', redirectTo: 'cuentas' },
];
