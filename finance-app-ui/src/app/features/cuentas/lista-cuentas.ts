import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { mensajeDeError } from '../../core/errores';
import { formatearImporte, nombreCompleto, TIPO_CUENTA } from '../../core/formato';
import { Cuenta, EntidadFinanciera, Persona } from '../../core/modelos';
import { slugsDeCuentas } from '../../core/slugs';
import { Cuentas } from '../../services/cuentas';
import { Personas } from '../../services/personas';

interface Datos {
    readonly cuentas: Cuenta[];
    readonly personas: Persona[];
    readonly entidades: EntidadFinanciera[];
}

/** Accounts with their balance, grouped by holder. */
@Component({
    selector: 'app-lista-cuentas',
    imports: [RouterLink],
    templateUrl: './lista-cuentas.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ListaCuentas {
    private readonly datos = signal<Datos | undefined>(undefined);
    protected readonly error = signal<string | null>(null);

    /** `undefined` while loading. Holders without accounts are included. */
    protected readonly grupos = computed(() => {
        const datos = this.datos();
        if (datos === undefined) return undefined;
        const slugs = slugsDeCuentas(datos.cuentas);
        const entidades = new Map(datos.entidades.map((e) => [e.id, e.nombre]));
        return datos.personas.map((persona) => ({
            persona,
            titular: nombreCompleto(persona),
            cuentas: datos.cuentas
                .filter((cuenta) => cuenta.personaId === persona.id)
                .map((cuenta) => ({
                    id: cuenta.id,
                    slug: slugs.get(cuenta.id),
                    nombre: cuenta.nombre,
                    detalle: [entidades.get(cuenta.idEntidadFinanciera), TIPO_CUENTA[cuenta.tipo]]
                        .filter((parte) => parte !== undefined)
                        .join(' · '),
                    saldo: formatearImporte(cuenta.saldo, cuenta.moneda),
                    enRojo: cuenta.saldo < 0,
                })),
        }));
    });

    constructor() {
        const cuentas = inject(Cuentas);
        forkJoin({
            cuentas: cuentas.listar(),
            personas: inject(Personas).listar(),
            entidades: cuentas.entidades(),
        }).subscribe({
            next: (datos) => this.datos.set(datos),
            error: (error: unknown) => this.error.set(mensajeDeError(error)),
        });
    }
}
