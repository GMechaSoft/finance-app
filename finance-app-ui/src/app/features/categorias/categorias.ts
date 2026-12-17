import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Observable } from 'rxjs';
import { errorDeCampo, mensajeDeError } from '../../core/errores';
import { Categoria, Concepto } from '../../core/modelos';
import { textoObligatorio } from '../../core/validadores';
import { CategoriasYConceptos, Clasificacion } from '../../services/clasificacion';

/** What the only form of the screen is editing. Without `actual` it creates a new one. */
type Edicion =
    | { readonly que: 'categoria'; readonly actual?: Categoria }
    | { readonly que: 'concepto'; readonly categoria: Categoria; readonly actual?: Concepto };

/** Categories of the user with their concepts: create, rename, deactivate and delete. */
@Component({
    selector: 'app-categorias',
    imports: [NgTemplateOutlet, ReactiveFormsModule],
    templateUrl: './categorias.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
})
export class Categorias {
    private readonly clasificacion = inject(Clasificacion);

    /** `undefined` while loading. */
    private readonly datos = signal<CategoriasYConceptos | undefined>(undefined);
    protected readonly grupos = computed(() => {
        const datos = this.datos();
        return datos?.categorias.map((categoria) => ({
            categoria,
            conceptos: datos.conceptos.filter((c) => c.categoriaId === categoria.id),
        }));
    });
    protected readonly edicion = signal<Edicion | null>(null);
    protected readonly error = signal<string | null>(null);
    protected readonly ocupado = signal(false);
    protected readonly form = inject(NonNullableFormBuilder).group({
        nombre: ['', [textoObligatorio, Validators.minLength(2), Validators.maxLength(50)]],
    });
    protected readonly errorDe = errorDeCampo;

    constructor() {
        this.cargar();
    }

    protected editar(edicion: Edicion): void {
        this.error.set(null);
        this.form.reset({ nombre: edicion.actual?.nombre ?? '' });
        this.edicion.set(edicion);
    }

    /** Whether the form belongs in this place of the list: on the row it renames, or under the category it adds to. */
    protected seEdita(categoria: Categoria, concepto?: Concepto): boolean {
        const edicion = this.edicion();
        if (edicion === null) return false;
        return edicion.que === 'categoria'
            ? concepto === undefined && edicion.actual?.id === categoria.id
            : edicion.categoria.id === categoria.id && edicion.actual?.id === concepto?.id;
    }

    protected guardar(edicion: Edicion): void {
        this.form.markAllAsTouched();
        if (this.form.invalid || this.ocupado()) return;

        const nombre = this.form.getRawValue().nombre.trim();
        this.ejecutar(
            edicion.que === 'categoria'
                ? this.clasificacion.guardarCategoria(nombre, edicion.actual?.id)
                : this.clasificacion.guardarConcepto(
                      nombre,
                      edicion.categoria.id,
                      edicion.actual?.id,
                  ),
        );
    }

    protected cambiarEstadoCategoria({ id, esActiva }: Categoria): void {
        this.ejecutar(this.clasificacion.activarCategoria(id, !esActiva));
    }

    protected cambiarEstadoConcepto({ id, esActivo }: Concepto): void {
        this.ejecutar(this.clasificacion.activarConcepto(id, !esActivo));
    }

    protected eliminarCategoria({ id, nombre }: Categoria): void {
        if (confirm(`¿Eliminar la categoría ${nombre} y sus conceptos?`))
            this.ejecutar(this.clasificacion.eliminarCategoria(id));
    }

    protected eliminarConcepto({ id, nombre }: Concepto): void {
        if (confirm(`¿Eliminar el concepto ${nombre}?`))
            this.ejecutar(this.clasificacion.eliminarConcepto(id));
    }

    /** Runs a change, then closes the form and reads the lists again. On failure the form stays as it was. */
    private ejecutar(cambio: Observable<unknown>): void {
        this.ocupado.set(true);
        this.error.set(null);
        cambio.subscribe({
            next: () => {
                this.ocupado.set(false);
                this.edicion.set(null);
                this.cargar();
            },
            error: (error: unknown) => {
                this.ocupado.set(false);
                this.error.set(mensajeDeError(error));
            },
        });
    }

    private cargar(): void {
        this.clasificacion.listar().subscribe({
            next: (datos) => this.datos.set(datos),
            error: (error: unknown) => {
                this.datos.update((datos) => datos ?? { categorias: [], conceptos: [] });
                this.error.set(mensajeDeError(error));
            },
        });
    }
}
