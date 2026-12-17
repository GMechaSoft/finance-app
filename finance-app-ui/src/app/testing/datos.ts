import {
    Categoria,
    Compra,
    Concepto,
    Cuenta,
    EntidadFinanciera,
    EstadoExtracto,
    Extracto,
    Moneda,
    Nota,
    Persona,
    SesionDto,
    Tarjeta,
    TipoCuenta,
    TipoEntidadFinanciera,
    TipoNota,
} from '../core/modelos';

/** Data shared by the specs. The ids are recognizable, so a test can check that none reaches the screen. */
export const PERSONA: Persona = {
    id: 'id-persona-1',
    nombre: 'Ana',
    segundoNombre: null,
    primerApellido: 'Pérez',
    segundoApellido: null,
};

export const BANCO: EntidadFinanciera = {
    id: 'id-entidad-1',
    nombre: 'Bancolombia',
    tipo: TipoEntidadFinanciera.Banco,
};

export const CATEGORIAS: Categoria[] = [
    { id: 'id-categoria-1', nombre: 'Estudios', esActiva: false },
    { id: 'id-categoria-2', nombre: 'Hogar', esActiva: true },
    { id: 'id-categoria-3', nombre: 'Servicios', esActiva: true },
];

export const CONCEPTOS: Concepto[] = [
    { id: 'id-concepto-1', categoriaId: 'id-categoria-2', nombre: 'Arriendo', esActivo: true },
    { id: 'id-concepto-2', categoriaId: 'id-categoria-3', nombre: 'Internet', esActivo: true },
    { id: 'id-concepto-3', categoriaId: 'id-categoria-3', nombre: 'Telefonía', esActivo: false },
];

export function cuentaDePrueba(cambios: Partial<Cuenta> = {}): Cuenta {
    return {
        id: 'id-cuenta-1',
        nombre: 'Ahorros nómina',
        tipo: TipoCuenta.Debito,
        personaId: PERSONA.id,
        saldo: 150,
        saldoInicial: 100,
        moneda: Moneda.COP,
        idEntidadFinanciera: BANCO.id,
        fechaCorte: '2026-12-30',
        observacion: null,
        ...cambios,
    };
}

export const TARJETA: Tarjeta = {
    diaCorte: 15,
    diaLimitePago: 5,
    cupo: 1000,
    saldoAdeudado: 300,
    cupoDisponible: 700,
    tasaCompras: { efectivaAnual: 26.824179, mensualVencida: 2 },
    tasaAvances: { efectivaAnual: 30, mensualVencida: 2.210445 },
    proximoCorte: '2027-01-15',
    proximoLimitePago: '2027-02-05',
};

/** 1200 in 3 instalments at 2 % a month; the first one is already billed. */
export const COMPRA: Compra = {
    id: 'id-compra-1',
    fecha: '2026-12-05',
    descripcion: 'Nevera',
    valor: 1200,
    numeroCuotas: 3,
    tasaMensual: 2,
    esAvance: false,
    radicado: null,
    categoriaId: null,
    conceptoId: null,
    valorCuota: 400,
    cuotasFacturadas: 1,
    saldo: 800,
    interesTotal: 32,
    cuotas: [
        { numero: 1, corte: '2026-12-15', saldo: 1200, valor: 400, interes: 8, total: 408 },
        { numero: 2, corte: '2027-01-15', saldo: 800, valor: 400, interes: 16, total: 416 },
        { numero: 3, corte: '2027-02-15', saldo: 400, valor: 400, interes: 8, total: 408 },
    ],
};

/** Statement that bills the first instalment of `COMPRA`, closed and not paid. */
export const EXTRACTO: Extracto = {
    corte: '2026-12-15',
    corteAnterior: '2026-11-15',
    corteSiguiente: '2027-01-15',
    fechaLimitePago: '2027-01-05',
    estado: EstadoExtracto.Pendiente,
    cuotas: [
        {
            compraId: COMPRA.id,
            fecha: COMPRA.fecha,
            descripcion: COMPRA.descripcion,
            esNueva: true,
            numero: 1,
            numeroCuotas: 3,
            valor: 400,
            interes: 8,
            total: 408,
            saldoRestante: 800,
        },
    ],
    valorCuotas: 400,
    intereses: 8,
    total: 408,
    interesesRegistrados: 0,
    saldoAnterior: 0,
    pagado: 0,
    pendiente: 408,
};

export function notaDePrueba(cambios: Partial<Nota> = {}): Nota {
    return {
        id: 'id-nota-1',
        valor: 50,
        tipo: TipoNota.Credito,
        fecha: '2026-12-02',
        comentario: 'Salario',
        cuentaId: 'id-cuenta-1',
        categoriaId: null,
        conceptoId: null,
        transferenciaId: null,
        cuentaContraparteId: null,
        numeroCuotas: null,
        ...cambios,
    };
}

export function sesionDePrueba(expiraEn = new Date(Date.now() + 60_000)): SesionDto {
    return {
        token: 'token-de-prueba',
        expiraEn: expiraEn.toISOString(),
        usuario: { id: 'id-usuario-1', name: 'Ana Pérez', userName: 'anaperez', email: 'ana@e.co' },
    };
}
