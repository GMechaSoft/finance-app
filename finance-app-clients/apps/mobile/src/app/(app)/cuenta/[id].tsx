import { Stack, useLocalSearchParams, useRouter } from 'expo-router';
import { Alert } from 'react-native';
import {
	useCategorias,
	useConceptos,
	useCuenta,
	useEliminarCuenta,
	useEntidadesFinancieras,
	useNotasDeCuenta,
	useRecalcularSaldo,
} from '../../../data/queries';
import { formatearImporte, formatearNota, mensajeDeError, TIPO_CUENTA_LABEL } from '../../../format/format';
import { Button, ErrorText, Muted, QueryState, Row, Screen, Title } from '../../../ui/components';

export default function CuentaScreen() {
	const { id } = useLocalSearchParams<{ id: string }>();
	const router = useRouter();
	const cuenta = useCuenta(id);
	const entidades = useEntidadesFinancieras();
	const categorias = useCategorias();
	const conceptos = useConceptos();
	const notas = useNotasDeCuenta(id);
	const recalcular = useRecalcularSaldo();
	const eliminar = useEliminarCuenta();

	const confirmarEliminar = () =>
		Alert.alert('Delete account', 'This cannot be undone.', [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () => eliminar.mutate(id, { onSuccess: () => router.back() }),
			},
		]);

	const actionError = recalcular.error ?? eliminar.error;
	const moneda = cuenta.data?.moneda;
	const entidad = entidades.data?.find((e) => e.id === cuenta.data?.idEntidadFinanciera);

	return (
		<Screen>
			<Stack.Screen options={{ title: cuenta.data?.nombre ?? 'Account' }} />
			<QueryState loading={cuenta.isPending} error={cuenta.error ? mensajeDeError(cuenta.error) : undefined}>
				{cuenta.data === undefined ? null : (
					<>
						<Title>{formatearImporte(cuenta.data.saldo, cuenta.data.moneda)}</Title>
						<Muted>
							{entidad === undefined ? null : `${entidad.nombre} · `}
							{TIPO_CUENTA_LABEL[cuenta.data.tipo]} · opening{' '}
							{formatearImporte(cuenta.data.saldoInicial, cuenta.data.moneda)}
						</Muted>
					</>
				)}
			</QueryState>

			<Title>Notes</Title>
			<QueryState loading={notas.isPending} error={notas.error ? mensajeDeError(notas.error) : undefined}>
				{notas.data?.length === 0 ? <Muted>No notes yet.</Muted> : null}
				{moneda === undefined
					? null
					: notas.data?.map((nota) => (
							<Row
								key={nota.id}
								title={formatearNota(nota, moneda)}
								subtitle={[
									nota.fecha,
									nota.transferenciaId === null ? null : 'Transfer',
									nota.numeroCuotas === null ? null : `${nota.numeroCuotas} instalments`,
									categorias.data?.find((c) => c.id === nota.categoriaId)?.nombre,
									conceptos.data?.find((c) => c.id === nota.conceptoId)?.nombre,
									nota.comentario,
								]
									.filter((p) => p !== undefined && p !== null && p !== '')
									.join(' · ')}
								onPress={() =>
									router.push({ pathname: '/nota/form', params: { id: nota.id, cuentaId: id } })
								}
							/>
						))}
			</QueryState>

			<Button
				label="Add note"
				onPress={() => router.push({ pathname: '/nota/form', params: { cuentaId: id } })}
			/>
			<Button
				label="Transfer"
				variant="secondary"
				onPress={() => router.push({ pathname: '/transferencia/form', params: { cuentaId: id } })}
			/>
			<Button
				label={recalcular.isPending ? 'Recalculating…' : 'Recalculate balance'}
				variant="secondary"
				onPress={() => recalcular.mutate(id)}
				disabled={recalcular.isPending}
			/>
			<Button
				label="Edit account"
				variant="secondary"
				onPress={() => router.push({ pathname: '/cuenta/form', params: { id } })}
			/>
			<Button label="Delete account" variant="danger" onPress={confirmarEliminar} />
			<ErrorText message={actionError ? mensajeDeError(actionError) : undefined} />
		</Screen>
	);
}
