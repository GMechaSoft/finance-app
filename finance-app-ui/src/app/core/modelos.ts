/** API contracts. Enums travel as numbers, dates as `YYYY-MM-DD` and a missing value as `null`. */

export const TipoCuenta = { Debito: 1, Credito: 2, Deuda: 3, Inversion: 4, Billetera: 5 } as const;
export type TipoCuenta = (typeof TipoCuenta)[keyof typeof TipoCuenta];

export const TipoNota = { Debito: 1, Credito: 2 } as const;
export type TipoNota = (typeof TipoNota)[keyof typeof TipoNota];

export const Moneda = { USD: 0, COP: 1 } as const;
export type Moneda = (typeof Moneda)[keyof typeof Moneda];

export const TipoEntidadFinanciera = {
    Banco: 1,
    BilleteraDigital: 2,
    Efectivo: 3,
    Otra: 4,
} as const;
export type TipoEntidadFinanciera =
    (typeof TipoEntidadFinanciera)[keyof typeof TipoEntidadFinanciera];

export interface PerfilUsuario {
    readonly id: string;
    readonly name: string;
    readonly userName: string;
    readonly email: string;
}

export interface SesionDto {
    readonly token: string;
    /** UTC instant at which the token expires (ISO 8601). */
    readonly expiraEn: string;
    readonly usuario: PerfilUsuario;
}

export interface Persona {
    readonly id: string;
    readonly nombre: string;
    readonly segundoNombre: string | null;
    readonly primerApellido: string;
    readonly segundoApellido: string | null;
}

export interface EntidadFinanciera {
    readonly id: string;
    readonly nombre: string;
    readonly tipo: TipoEntidadFinanciera;
}

export interface Cuenta {
    readonly id: string;
    readonly nombre: string;
    readonly tipo: TipoCuenta;
    readonly personaId: string;
    readonly saldo: number;
    readonly saldoInicial: number;
    readonly moneda: Moneda;
    readonly idEntidadFinanciera: string;
    readonly fechaCorte: string;
    readonly observacion: string | null;
}

export const TipoTasa = { EfectivaAnual: 1, MensualVencida: 2 } as const;
export type TipoTasa = (typeof TipoTasa)[keyof typeof TipoTasa];

/** The same rate in its two forms, as percentages: 28.5 means 28.5 %. */
export interface Tasa {
    readonly efectivaAnual: number;
    readonly mensualVencida: number;
}

/** Data that only a credit card account has. */
export interface Tarjeta {
    readonly diaCorte: number;
    readonly diaLimitePago: number;
    readonly cupo: number;
    readonly saldoAdeudado: number;
    /** Negative when the card is overdrawn. */
    readonly cupoDisponible: number;
    readonly tasaCompras: Tasa;
    readonly tasaAvances: Tasa;
    readonly proximoCorte: string;
    readonly proximoLimitePago: string;
}

export interface TasaIngresada {
    readonly valor: number;
    readonly tipo: TipoTasa;
}

export interface DatosTarjeta {
    readonly diaCorte: number;
    readonly diaLimitePago: number;
    readonly cupo: number;
    readonly tasaCompras: TasaIngresada;
    readonly tasaAvances: TasaIngresada;
}

/** Instalment of a purchase, billed in the statement of `corte`. */
export interface Cuota {
    readonly numero: number;
    readonly corte: string;
    /** Pending of the purchase before this instalment. */
    readonly saldo: number;
    readonly valor: number;
    readonly interes: number;
    readonly total: number;
}

export interface DatosCompra {
    readonly valor: number;
    readonly fecha: string;
    readonly descripcion: string | null;
    readonly numeroCuotas: number;
    /** Monthly percentage; with `null` the API takes the one of the card. */
    readonly tasaMensual: number | null;
    readonly esAvance: boolean;
    readonly radicado: string | null;
    readonly categoriaId: string | null;
    readonly conceptoId: string | null;
}

/** Purchase or cash advance of a card. It is also a movement of the account, with the same id. */
export interface Compra extends DatosCompra {
    readonly id: string;
    readonly valorCuota: number;
    readonly cuotasFacturadas: number;
    readonly saldo: number;
    readonly interesTotal: number;
    readonly cuotas: Cuota[];
}

/** Open: not closed yet. Pending and overdue: closed, with something left to pay. */
export const EstadoExtracto = { Abierto: 1, Pendiente: 2, Vencido: 3, Pagado: 4 } as const;
export type EstadoExtracto = (typeof EstadoExtracto)[keyof typeof EstadoExtracto];

export interface CuotaExtracto {
    readonly compraId: string;
    readonly fecha: string;
    readonly descripcion: string | null;
    /** First instalment: the purchase is new in this statement. */
    readonly esNueva: boolean;
    readonly numero: number;
    readonly numeroCuotas: number;
    readonly valor: number;
    readonly interes: number;
    readonly total: number;
    readonly saldoRestante: number;
}

/** What a card bills on a statement date, and how much of it is paid. */
export interface Extracto {
    readonly corte: string;
    readonly corteAnterior: string;
    readonly corteSiguiente: string;
    readonly fechaLimitePago: string;
    readonly estado: EstadoExtracto;
    readonly cuotas: CuotaExtracto[];
    readonly valorCuotas: number;
    readonly intereses: number;
    readonly total: number;
    /** Interest already charged to the balance of the card. */
    readonly interesesRegistrados: number;
    /** Unpaid when it closed; negative when the payments were ahead. */
    readonly saldoAnterior: number;
    /** Part of the payments received after it closed that covers it. */
    readonly pagado: number;
    readonly pendiente: number;
}

export interface Nota {
    readonly id: string;
    readonly valor: number;
    readonly tipo: TipoNota;
    readonly fecha: string;
    readonly comentario: string | null;
    readonly cuentaId: string;
    readonly categoriaId: string | null;
    /** Only with its category. */
    readonly conceptoId: string | null;
    /** Same value in the two movements of a transfer; `null` if it is not part of one. */
    readonly transferenciaId: string | null;
    /** Account of the other movement of the transfer. */
    readonly cuentaContraparteId: string | null;
    /** Instalments of a card purchase, which is always a debit; `null` in any other movement. */
    readonly numeroCuotas: number | null;
}

/** An inactive one stays on its movements but cannot be chosen again. */
export interface Categoria {
    readonly id: string;
    readonly nombre: string;
    readonly esActiva: boolean;
}

/** Detail inside a category, for example "Internet" in "Servicios". */
export interface Concepto {
    readonly id: string;
    readonly categoriaId: string;
    readonly nombre: string;
    readonly esActivo: boolean;
}

export type DatosPersona = Omit<Persona, 'id'>;
/** `saldo` is the opening balance on create; the API ignores it (and the owner) on update. */
export type DatosCuenta = Omit<Cuenta, 'id' | 'saldoInicial'>;
/** The API ignores the account on update: a note never moves to another account. */
export type DatosNota = Omit<
    Nota,
    'id' | 'transferenciaId' | 'cuentaContraparteId' | 'numeroCuotas'
>;

/** Creates a debit in the origin and a credit in the destination, linked. */
export interface DatosTransferencia {
    readonly cuentaOrigenId: string;
    readonly cuentaDestinoId: string;
    readonly valor: number;
    readonly fecha: string;
    readonly comentario: string | null;
}
