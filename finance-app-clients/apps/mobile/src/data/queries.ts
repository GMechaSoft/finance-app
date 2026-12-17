import type { AccountInput, NoteInput, PersonInput, TransferInput } from '@finance/api-client';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { services } from '../composition';

const keys = {
	persons: ['persons'] as const,
	accounts: ['accounts'] as const,
	person: (id: string) => ['persons', id] as const,
	personAccounts: (personId: string) => ['persons', personId, 'accounts'] as const,
	account: (id: string) => ['accounts', id] as const,
	accountNotes: (accountId: string) => ['accounts', accountId, 'notes'] as const,
	financialInstitutions: ['financial-institutions'] as const,
	categories: ['categories'] as const,
	concepts: ['concepts'] as const,
	note: (id: string) => ['notes', id] as const,
};

export const usePersons = () =>
	useQuery({ queryKey: keys.persons, queryFn: ({ signal }) => services.persons.list(signal) });

export const usePerson = (id: string | undefined) =>
	useQuery({
		queryKey: keys.person(id ?? ''),
		queryFn: ({ signal }) => services.persons.get(id as string, signal),
		enabled: id !== undefined,
	});

export const usePersonAccounts = (personId: string) =>
	useQuery({
		queryKey: keys.personAccounts(personId),
		queryFn: ({ signal }) => services.persons.listAccounts(personId, signal),
	});

export const useAccounts = () =>
	useQuery({ queryKey: keys.accounts, queryFn: ({ signal }) => services.accounts.list(undefined, signal) });

export const useAccount = (id: string | undefined) =>
	useQuery({
		queryKey: keys.account(id ?? ''),
		queryFn: ({ signal }) => services.accounts.get(id as string, signal),
		enabled: id !== undefined,
	});

export const useFinancialInstitutions = () =>
	useQuery({
		queryKey: keys.financialInstitutions,
		queryFn: ({ signal }) => services.financialInstitutions.list(signal),
	});

export const useCategories = () =>
	useQuery({
		queryKey: keys.categories,
		queryFn: ({ signal }) => services.classification.listCategories(signal),
	});

export const useConcepts = () =>
	useQuery({
		queryKey: keys.concepts,
		queryFn: ({ signal }) => services.classification.listConcepts(signal),
	});

export const useAccountNotes = (accountId: string) =>
	useQuery({
		queryKey: keys.accountNotes(accountId),
		queryFn: ({ signal }) => services.accounts.listNotes(accountId, signal),
	});

export const useNote = (id: string | undefined) =>
	useQuery({
		queryKey: keys.note(id ?? ''),
		queryFn: ({ signal }) => services.notes.get(id as string, signal),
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

export const useSavePerson = () =>
	useWrite(({ id, person }: { id?: string | undefined; person: PersonInput }) =>
		id === undefined ? services.persons.create(person) : services.persons.update(id, person),
	);

export const useDeletePerson = () => useWrite((id: string) => services.persons.delete(id));

export const useSaveAccount = () =>
	useWrite(({ id, account }: { id?: string | undefined; account: AccountInput }) =>
		id === undefined ? services.accounts.create(account) : services.accounts.update(id, account),
	);

export const useDeleteAccount = () => useWrite((id: string) => services.accounts.delete(id));

export const useRecalculateBalance = () => useWrite((id: string) => services.accounts.recalculateBalance(id));

export const useSaveNote = () =>
	useWrite(({ id, note }: { id?: string | undefined; note: NoteInput }) =>
		id === undefined ? services.notes.create(note) : services.notes.update(id, note),
	);

export const useTransfer = () => useWrite((transfer: TransferInput) => services.notes.transfer(transfer));

export const useDeleteNote = () => useWrite((id: string) => services.notes.delete(id));
