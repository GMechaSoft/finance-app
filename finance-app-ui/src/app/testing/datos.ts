import {
    Categoria,
    Concepto,
    Cuenta,
    EntidadFinanciera,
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
