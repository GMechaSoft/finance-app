import { ChangeDetectionStrategy, Component, computed, input, OnInit, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { categoriasElegibles, conceptosElegibles } from '../../core/clasificacion';
import { CategoriasYConceptos } from '../../services/clasificacion';

/** Category and concept fields of a movement form. The form keeps the controls. */
@Component({
    selector: 'app-campos-clasificacion',
    imports: [ReactiveFormsModule],
    templateUrl: './campos-clasificacion.html',
    changeDetection: ChangeDetectionStrategy.OnPush,
    // Its fields take part in the grid of the form.
    host: { style: 'display: contents' },
})
export class CamposClasificacion implements OnInit {
    readonly opciones = input.required<CategoriasYConceptos>();
    readonly categoriaId = input.required<FormControl<string | null>>();
    readonly conceptoId = input.required<FormControl<string | null>>();

    private readonly elegida = signal<string | null>(null);
    /** What the movement already has: it stays available even if it is inactive now. */
    private readonly actual = signal<{ categoria: string | null; concepto: string | null }>({
        categoria: null,
        concepto: null,
    });
    protected readonly categorias = computed(() =>
        categoriasElegibles(this.opciones().categorias, this.actual().categoria),
    );
    protected readonly conceptos = computed(() =>
        conceptosElegibles(this.opciones().conceptos, this.elegida(), this.actual().concepto),
    );

    ngOnInit(): void {
        const categoria = this.categoriaId().value;
        this.actual.set({ categoria, concepto: this.conceptoId().value });
        this.elegida.set(categoria);
    }

    /** A concept belongs to one category, so it does not survive the change. */
    protected cambiarCategoria(): void {
        this.conceptoId().setValue(null);
        this.elegida.set(this.categoriaId().value);
    }
}
