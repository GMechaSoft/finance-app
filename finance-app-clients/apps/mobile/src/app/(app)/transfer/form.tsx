import { useLocalSearchParams, useRouter } from 'expo-router';
import { useState } from 'react';
import { useCuenta, useCuentas, useTransferir } from '../../../data/queries';
import {
	esFechaIso,
	hoyIso,
	mensajeDeError,
	parsearImporte,
	textoOpcional,
	TIPO_CUENTA_LABEL,
} from '../../../format/format';
import { Button, Choice, ErrorText, Field, Muted, QueryState, Screen } from '../../../ui/components';

/** Moves money from the account to another one; towards a card or a loan it is a payment. */
export default function TransferenciaFormScreen() {
	const { cuentaId } = useLocalSearchParams<{ cuentaId: string }>();
	const router = useRouter();
	const origen = useCuenta(cuentaId);
	const cuentas = useCuentas();
	const transferir = useTransferir();
	const [destinoId, setDestinoId] = useState<string>();
	const [valor, setValor] = useState('');
	const [fecha, setFecha] = useState(hoyIso());
	const [comentario, setComentario] = useState('');
	const [error, setError] = useState<string>();

	const destinos = (cuentas.data ?? [])
		.filter((c) => c.id !== cuentaId && c.moneda === origen.data?.moneda)
		.map((c) => ({ value: c.id, label: `${c.nombre} · ${TIPO_CUENTA_LABEL[c.tipo]}` }));

	const submit = () => {
		const valorNumerico = parsearImporte(valor);
		if (destinoId === undefined) return setError('Choose the destination account.');
		if (valorNumerico === undefined) return setError('Amount must be a number.');
		if (!esFechaIso(fecha)) return setError('Date must be YYYY-MM-DD.');
		setError(undefined);
		transferir.mutate(
			{
				cuentaOrigenId: cuentaId,
				cuentaDestinoId: destinoId,
				valor: valorNumerico,
				fecha,
				comentario: textoOpcional(comentario),
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(mensajeDeError(e)) },
		);
	};

	const loadError = origen.error ?? cuentas.error;
	return (
		<Screen>
			<QueryState
				loading={origen.isPending || cuentas.isPending}
				error={loadError ? mensajeDeError(loadError) : undefined}
			>
				{destinos.length === 0 ? (
					<Muted>There is no other account in the same currency.</Muted>
				) : (
					<>
						<Choice label="To" options={destinos} value={destinoId} onChange={setDestinoId} />
						<Field label="Amount" value={valor} onChangeText={setValor} keyboardType="decimal-pad" />
						<Field label="Date (YYYY-MM-DD)" value={fecha} onChangeText={setFecha} />
						<Field label="Comment" value={comentario} onChangeText={setComentario} multiline />
						<ErrorText message={error} />
						<Button
							label={transferir.isPending ? 'Transferring…' : 'Transfer'}
							onPress={submit}
							disabled={transferir.isPending}
						/>
					</>
				)}
			</QueryState>
		</Screen>
	);
}
