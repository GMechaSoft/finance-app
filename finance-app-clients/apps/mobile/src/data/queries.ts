import type { CuentaInput, NotaInput, PersonaInput, TransferenciaInput } from '@finance/api-client';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { services } from '../composition';

const keys = {
	personas: ['personas'] as const,
	cuentas: ['cuentas'] as const,
	persona: (id: string) => ['personas', id] as const,
	cuentasDePersona: (personaId: string) => ['personas', personaId, 'cuentas'] as const,
	cuenta: (id: string) => ['cuentas', id] as const,
	notasDeCuenta: (cuentaId: string) => ['cuentas', cuentaId, 'notas'] as const,
	entidadesFinancieras: ['entidades-financieras'] as const,
	categorias: ['categorias'] as const,
	conceptos: ['conceptos'] as const,
	nota: (id: string) => ['notas', id] as const,
};

export const usePersonas = () =>
	useQuery({ queryKey: keys.personas, queryFn: ({ signal }) => services.personas.listar(signal) });

export const usePersona = (id: string | undefined) =>
	useQuery({
		queryKey: keys.persona(id ?? ''),
		queryFn: ({ signal }) => services.personas.obtener(id as string, signal),
		enabled: id !== undefined,
	});

export const useCuentasDePersona = (personaId: string) =>
	useQuery({
		queryKey: keys.cuentasDePersona(personaId),
		queryFn: ({ signal }) => services.personas.listarCuentas(personaId, signal),
	});

export const useCuentas = () =>
	useQuery({ queryKey: keys.cuentas, queryFn: ({ signal }) => services.cuentas.listar(undefined, signal) });

export const useCuenta = (id: string | undefined) =>
	useQuery({
		queryKey: keys.cuenta(id ?? ''),
		queryFn: ({ signal }) => services.cuentas.obtener(id as string, signal),
		enabled: id !== undefined,
	});

export const useEntidadesFinancieras = () =>
	useQuery({
		queryKey: keys.entidadesFinancieras,
		queryFn: ({ signal }) => services.entidadesFinancieras.listar(signal),
	});

export const useCategorias = () =>
	useQuery({
		queryKey: keys.categorias,
		queryFn: ({ signal }) => services.clasificacion.listarCategorias(signal),
	});

export const useConceptos = () =>
	useQuery({
		queryKey: keys.conceptos,
		queryFn: ({ signal }) => services.clasificacion.listarConceptos(signal),
	});

export const useNotasDeCuenta = (cuentaId: string) =>
	useQuery({
		queryKey: keys.notasDeCuenta(cuentaId),
		queryFn: ({ signal }) => services.cuentas.listarNotas(cuentaId, signal),
	});

export const useNota = (id: string | undefined) =>
	useQuery({
		queryKey: keys.nota(id ?? ''),
		queryFn: ({ signal }) => services.notas.obtener(id as string, signal),
		enabled: id !== undefined,
	});

/** Notes move the balance and accounts hang from persons, so any write refreshes everything cached. */
function useWrite<TVariables, TResult>(run: (variables: TVariables) => Promise<TResult>) {
	const queryClient = useQueryClient();
	return useMutation({
		mutationFn: run,
		onSuccess: () => queryClient.invalidateQueries(),
	});
}

export const useGuardarPersona = () =>
	useWrite(({ id, persona }: { id?: string | undefined; persona: PersonaInput }) =>
		id === undefined ? services.personas.registrar(persona) : services.personas.actualizar(id, persona),
	);

export const useEliminarPersona = () => useWrite((id: string) => services.personas.eliminar(id));

export const useGuardarCuenta = () =>
	useWrite(({ id, cuenta }: { id?: string | undefined; cuenta: CuentaInput }) =>
		id === undefined ? services.cuentas.registrar(cuenta) : services.cuentas.actualizar(id, cuenta),
	);

export const useEliminarCuenta = () => useWrite((id: string) => services.cuentas.eliminar(id));

export const useRecalcularSaldo = () => useWrite((id: string) => services.cuentas.recalcularSaldo(id));

export const useGuardarNota = () =>
	useWrite(({ id, nota }: { id?: string | undefined; nota: NotaInput }) =>
		id === undefined ? services.notas.registrar(nota) : services.notas.actualizar(id, nota),
	);

export const useTransferir = () =>
	useWrite((transferencia: TransferenciaInput) => services.notas.transferir(transferencia));

export const useEliminarNota = () => useWrite((id: string) => services.notas.eliminar(id));
