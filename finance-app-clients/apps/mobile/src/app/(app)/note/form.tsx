import { TipoNota } from '@finance/core';
import { useLocalSearchParams, useRouter } from 'expo-router';
import { useEffect, useState } from 'react';
import { Alert } from 'react-native';
import { useCategorias, useConceptos, useEliminarNota, useGuardarNota, useNota } from '../../../data/queries';
import {
	esFechaIso,
	hoyIso,
	mensajeDeError,
	parsearImporte,
	textoOpcional,
	TIPO_NOTA_LABEL,
} from '../../../format/format';
import { Button, Choice, ErrorText, Field, Muted, QueryState, Screen } from '../../../ui/components';

const TIPOS = Object.values(TipoNota).map((value) => ({ value, label: TIPO_NOTA_LABEL[value] }));

/** The API takes `null` for "not classified"; the chips need a value of their own. */
const NINGUNA = '';

export default function NotaFormScreen() {
	const { id, cuentaId } = useLocalSearchParams<{ id?: string; cuentaId?: string }>();
	const router = useRouter();
	const existing = useNota(id);
	const categorias = useCategorias();
	const conceptos = useConceptos();
	const guardar = useGuardarNota();
	const eliminar = useEliminarNota();
	const [tipo, setTipo] = useState<TipoNota>(TipoNota.Credito);
	const [valor, setValor] = useState('');
	const [fecha, setFecha] = useState(hoyIso());
	const [comentario, setComentario] = useState('');
	const [categoriaId, setCategoriaId] = useState(NINGUNA);
	const [conceptoId, setConceptoId] = useState(NINGUNA);
	const [error, setError] = useState<string>();

	useEffect(() => {
		const nota = existing.data;
		if (nota === undefined) return;
		setTipo(nota.tipo);
		setValor(String(nota.valor));
		setFecha(nota.fecha);
		setComentario(nota.comentario ?? '');
		setCategoriaId(nota.categoriaId ?? NINGUNA);
		setConceptoId(nota.conceptoId ?? NINGUNA);
	}, [existing.data]);

	// Inactive ones are offered only to the note that already has them.
	const opcionesDeCategoria = [
		{ value: NINGUNA, label: 'None' },
		...(categorias.data ?? [])
			.filter((c) => c.esActiva || c.id === existing.data?.categoriaId)
			.map((c) => ({ value: c.id, label: c.nombre })),
	];
	const opcionesDeConcepto = [
		{ value: NINGUNA, label: 'None' },
		...(conceptos.data ?? [])
			.filter((c) => c.categoriaId === categoriaId && (c.esActivo || c.id === existing.data?.conceptoId))
			.map((c) => ({ value: c.id, label: c.nombre })),
	];

	const elegirCategoria = (value: string) => {
		setCategoriaId(value);
		// A concept belongs to one category.
		if (value !== categoriaId) setConceptoId(NINGUNA);
	};

	const submit = () => {
		const cuenta = existing.data?.cuentaId ?? cuentaId;
		const valorNumerico = parsearImporte(valor);
		if (cuenta === undefined) return setError('The note has no account.');
		if (valorNumerico === undefined) return setError('Amount must be a number.');
		if (!esFechaIso(fecha)) return setError('Date must be YYYY-MM-DD.');
		setError(undefined);
		guardar.mutate(
			{
				id,
				nota: {
					cuentaId: cuenta,
					tipo,
					valor: valorNumerico,
					fecha,
					comentario: textoOpcional(comentario),
					categoriaId: textoOpcional(categoriaId),
					conceptoId: textoOpcional(conceptoId),
				},
			},
			{ onSuccess: () => router.back(), onError: (e) => setError(mensajeDeError(e)) },
		);
	};

	const esTransferencia = existing.data !== undefined && existing.data.transferenciaId !== null;
	const esCompra = existing.data !== undefined && existing.data.numeroCuotas !== null;
	const avisoAlEliminar = esTransferencia
		? 'The transfer is deleted in both accounts and their balances are adjusted.'
		: 'The account balance is adjusted.';

	const confirmarEliminar = () =>
		Alert.alert('Delete note', avisoAlEliminar, [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () =>
					id !== undefined &&
					eliminar.mutate(id, {
						onSuccess: () => router.back(),
						onError: (e) => setError(mensajeDeError(e)),
					}),
			},
		]);

	return (
		<Screen>
			<QueryState
				loading={id !== undefined && existing.isPending}
				error={existing.error ? mensajeDeError(existing.error) : undefined}
			>
				{esTransferencia ? (
					<Muted>Part of a transfer: amount, date and comment also change in the other account.</Muted>
				) : esCompra ? (
					<Muted>Card purchase: its instalments are edited on the web.</Muted>
				) : (
					<Choice label="Type" options={TIPOS} value={tipo} onChange={setTipo} />
				)}
				<Field label="Amount" value={valor} onChangeText={setValor} keyboardType="decimal-pad" />
				<Field label="Date (YYYY-MM-DD)" value={fecha} onChangeText={setFecha} />
				<Choice label="Category" options={opcionesDeCategoria} value={categoriaId} onChange={elegirCategoria} />
				{opcionesDeConcepto.length > 1 ? (
					<Choice label="Concept" options={opcionesDeConcepto} value={conceptoId} onChange={setConceptoId} />
				) : null}
				<Field label="Comment" value={comentario} onChangeText={setComentario} multiline />
				<ErrorText message={error} />
				<Button label={guardar.isPending ? 'Saving…' : 'Save'} onPress={submit} disabled={guardar.isPending} />
				{id === undefined ? null : <Button label="Delete note" variant="danger" onPress={confirmarEliminar} />}
			</QueryState>
		</Screen>
	);
}
