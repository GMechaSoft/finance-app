import { Moneda, TipoCuenta } from '@finance/core';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { useCuenta, useGuardarCuenta } from '../../../data/queries';
import {
	esFechaIso,
	hoyIso,
	MONEDA_LABEL,
	mensajeDeError,
	parsearImporte,
	textoOpcional,
	TIPO_CUENTA_LABEL,
} from '../../../format/format';
import { Button, Choice, ErrorText, Field, QueryState, Screen } from '../../../ui/components';

/**
 * The API requires a financial entity id but has no catalog of entities yet, so every account
 * uses this placeholder until one exists (see docs/BITACORA.md).
 */
const ENTIDAD_FINANCIERA_POR_DEFECTO = '00000000-0000-0000-0000-000000000001';

const TIPOS = Object.values(TipoCuenta).map((value) => ({ value, label: TIPO_CUENTA_LABEL[value] }));
const MONEDAS = Object.values(Moneda).map((value) => ({ value, label: MONEDA_LABEL[value] }));

export default function CuentaFormScreen() {
	const { id, personaId } = useLocalSearchParams<{ id?: string; personaId?: string }>();
	const router = useRouter();
	const existing = useCuenta(id);
	const guardar = useGuardarCuenta();
	const [nombre, setNombre] = useState('');
	const [tipo, setTipo] = useState<TipoCuenta>(TipoCuenta.Debito);
	const [moneda, setMoneda] = useState<Moneda>(Moneda.USD);
	const [saldo, setSaldo] = useState('0');
	const [fechaCorte, setFechaCorte] = useState(hoyIso());
	const [observacion, setObservacion] = useState('');
	const [error, setError] = useState<string>();

	useEffect(() => {
		const cuenta = existing.data;
		if (cuenta === undefined) return;
		setNombre(cuenta.nombre);
		setTipo(cuenta.tipo);
		setMoneda(cuenta.moneda);
		setSaldo(String(cuenta.saldo));
		setFechaCorte(cuenta.fechaCorte);
		setObservacion(cuenta.observacion ?? '');
	}, [existing.data]);

	const submit = () => {
		const owner = existing.data?.personaId ?? personaId;
		const saldoNumerico = parsearImporte(saldo);
		if (owner === undefined) return setError('The account has no person.');
		if (nombre.trim() === '') return setError('Name is required.');
		if (saldoNumerico === undefined) return setError('Balance must be a number.');
		if (!esFechaIso(fechaCorte)) return setError('Cut-off date must be YYYY-MM-DD.');
		setError(undefined);
		guardar.mutate(
			{
				id,
				cuenta: {
					nombre,
					tipo,
					personaId: owner,
					// On update the balance is ignored by the API: it only moves through notes.
					saldo: existing.data?.saldo ?? saldoNumerico,
					moneda,
					idEntidadFinanciera: existing.data?.idEntidadFinanciera ?? ENTIDAD_FINANCIERA_POR_DEFECTO,
					fechaCorte,
					observacion: textoOpcional(observacion),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(mensajeDeError(e)) },
		);
	};

	return (
		<Screen>
			<QueryState
				loading={id !== undefined && existing.isPending}
				error={existing.error ? mensajeDeError(existing.error) : undefined}
			>
				<Field label="Name" value={nombre} onChangeText={setNombre} autoCapitalize="words" />
				<Choice label="Type" options={TIPOS} value={tipo} onChange={setTipo} />
				<Choice label="Currency" options={MONEDAS} value={moneda} onChange={setMoneda} />
				{id === undefined ? (
					<Field label="Opening balance" value={saldo} onChangeText={setSaldo} keyboardType="decimal-pad" />
				) : null}
				<Field label="Cut-off date (YYYY-MM-DD)" value={fechaCorte} onChangeText={setFechaCorte} />
				<Field label="Observation" value={observacion} onChangeText={setObservacion} multiline />
				<ErrorText message={error} />
				<Button label={guardar.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={guardar.isPending} />
			</QueryState>
		</Screen>
	);
}
