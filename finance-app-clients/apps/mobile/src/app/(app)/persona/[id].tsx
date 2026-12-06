import { Stack, useLocalSearchParams, useRouter } from 'expo-router';
import { Alert } from 'react-native';
import { useCuentasDePersona, useEliminarPersona, usePersona } from '../../../data/queries';
import { etiquetaDeCuenta, formatearImporte, mensajeDeError, nombreCompleto } from '../../../format/format';
import { Button, ErrorText, Muted, QueryState, Row, Screen, Title } from '../../../ui/components';

export default function PersonaScreen() {
	const { id } = useLocalSearchParams<{ id: string }>();
	const router = useRouter();
	const persona = usePersona(id);
	const cuentas = useCuentasDePersona(id);
	const eliminar = useEliminarPersona();

	const confirmarEliminar = () =>
		Alert.alert('Delete person', 'This cannot be undone.', [
			{ text: 'Cancel', style: 'cancel' },
			{
				text: 'Delete',
				style: 'destructive',
				onPress: () => eliminar.mutate(id, { onSuccess: () => router.back() }),
			},
		]);

	return (
		<Screen>
			<Stack.Screen options={{ title: persona.data === undefined ? 'Accounts' : nombreCompleto(persona.data) }} />
			<Title>Accounts</Title>
			<QueryState loading={cuentas.isPending} error={cuentas.error ? mensajeDeError(cuentas.error) : undefined}>
				{cuentas.data?.length === 0 ? <Muted>No accounts yet.</Muted> : null}
				{cuentas.data?.map((cuenta) => (
					<Row
						key={cuenta.id}
						title={etiquetaDeCuenta(cuenta)}
						trailing={formatearImporte(cuenta.saldo, cuenta.moneda)}
						onPress={() => router.push(`/cuenta/${cuenta.id}`)}
					/>
				))}
			</QueryState>
			<Button
				label="Add account"
				onPress={() => router.push({ pathname: '/cuenta/form', params: { personaId: id } })}
			/>
			<Button
				label="Edit person"
				variant="secondary"
				onPress={() => router.push({ pathname: '/persona/form', params: { id } })}
			/>
			<Button label="Delete person" variant="danger" onPress={confirmarEliminar} />
			<ErrorText message={eliminar.error ? mensajeDeError(eliminar.error) : undefined} />
		</Screen>
	);
}
