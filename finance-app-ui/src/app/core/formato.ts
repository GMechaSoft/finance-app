import { Moneda, Persona, TipoCuenta, TipoEntidadFinanciera, TipoNota, TipoTasa } from './modelos';

export const TIPO_CUENTA: Readonly<Record<TipoCuenta, string>> = {
    [TipoCuenta.Debito]: 'Ahorros o corriente',
    [TipoCuenta.Credito]: 'Tarjeta de crédito',
    [TipoCuenta.Deuda]: 'Préstamo o deuda',
    [TipoCuenta.Inversion]: 'Inversión',
    [TipoCuenta.Billetera]: 'Efectivo o billetera',
};

export const TIPO_NOTA: Readonly<Record<TipoNota, string>> = {
    [TipoNota.Debito]: 'Débito (sale)',
    [TipoNota.Credito]: 'Crédito (entra)',
};

export const MONEDA: Readonly<Record<Moneda, string>> = {
    [Moneda.COP]: 'COP',
    [Moneda.USD]: 'USD',
};

export const TIPO_ENTIDAD: Readonly<Record<TipoEntidadFinanciera, string>> = {
    [TipoEntidadFinanciera.Banco]: 'Bancos',
    [TipoEntidadFinanciera.BilleteraDigital]: 'Billeteras digitales',
    [TipoEntidadFinanciera.Efectivo]: 'Efectivo',
    [TipoEntidadFinanciera.Otra]: 'Otra',
};

export const TIPO_TASA: Readonly<Record<TipoTasa, string>> = {
    [TipoTasa.EfectivaAnual]: 'Efectiva anual (EA)',
    [TipoTasa.MensualVencida]: 'Mensual vencida (MV)',
};

/** Options of a `<select>` built from one of the label maps, whose keys are the numeric enum values. */
export function opciones<T extends number>(
    etiquetas: Readonly<Record<T, string>>,
): { valor: T; etiqueta: string }[] {
    return Object.entries<string>(etiquetas).map(([valor, etiqueta]) => ({
        valor: Number(valor) as T,
        etiqueta,
    }));
}

/** Amount with its currency, in the Colombian format. Always with cents: `Intl` would round them away for COP. */
export function formatearImporte(valor: number, moneda: Moneda): string {
    return new Intl.NumberFormat('es-CO', {
        style: 'currency',
        currency: MONEDA[moneda],
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
    }).format(valor);
}

/** Percentage with up to 4 decimals, such as "2,1 %". */
export function formatearTasa(porcentaje: number): string {
    return `${new Intl.NumberFormat('es-CO', { maximumFractionDigits: 4 }).format(porcentaje)} %`;
}

/** `YYYY-MM-DD` as `DD/MM/YYYY`. Works on the text: a `Date` would shift the day with the time zone. */
export function formatearFecha(iso: string): string {
    return iso.split('-').reverse().join('/');
}

/** Today in the user's time zone, as `YYYY-MM-DD`. */
export function hoyIso(ahora: Date = new Date()): string {
    const mes = String(ahora.getMonth() + 1).padStart(2, '0');
    const dia = String(ahora.getDate()).padStart(2, '0');
    return `${ahora.getFullYear()}-${mes}-${dia}`;
}

export function nombreCompleto(persona: Persona): string {
    return [persona.nombre, persona.segundoNombre, persona.primerApellido, persona.segundoApellido]
        .filter((parte) => parte !== null)
        .join(' ');
}

/** Value of an optional text field as the API expects it: blank means "no value", which is `null`. */
export function textoOpcional(texto: string): string | null {
    return texto.trim() === '' ? null : texto.trim();
}
