import type { Moneda } from './moneda';
import type { TipoCuenta } from './tipo-cuenta';

export interface CuentaContable {
	readonly id: string;
	readonly nombre: string;
	readonly tipo: TipoCuenta;
	readonly personaId: string;
	/** Current balance. It only moves through notes. */
	readonly saldo: number;
	/** Opening balance. It never changes. */
	readonly saldoInicial: number;
	readonly moneda: Moneda;
	/** Id of an `EntidadFinanciera` of the catalog. Show its name, never the id. */
	readonly idEntidadFinanciera: string;
	/** ISO date (`YYYY-MM-DD`). */
	readonly fechaCorte: string;
	/** `null` when there is no remark. */
	readonly observacion: string | null;
}
