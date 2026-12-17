import type { ReactNode } from 'react';
import {
	ActivityIndicator,
	Pressable,
	ScrollView,
	StyleSheet,
	Text,
	TextInput,
	View,
	type TextInputProps,
} from 'react-native';

export const colors = {
	background: '#f6f7f9',
	surface: '#ffffff',
	text: '#16181d',
	muted: '#667085',
	border: '#d0d5dd',
	primary: '#1d4ed8',
	danger: '#b42318',
	positive: '#067647',
};

export function Screen({ children }: { readonly children: ReactNode }) {
	return (
		<ScrollView
			style={styles.screen}
			contentContainerStyle={styles.screenContent}
			keyboardShouldPersistTaps="handled"
		>
			{children}
		</ScrollView>
	);
}

export function Title({ children }: { readonly children: ReactNode }) {
	return <Text style={styles.title}>{children}</Text>;
}

export function Muted({ children }: { readonly children: ReactNode }) {
	return <Text style={styles.muted}>{children}</Text>;
}

export function ErrorText({ message }: { readonly message: string | undefined }) {
	return message === undefined ? null : <Text style={styles.error}>{message}</Text>;
}

interface ButtonProps {
	readonly label: string;
	readonly onPress: () => void;
	readonly variant?: 'primary' | 'secondary' | 'danger';
	readonly disabled?: boolean;
}

export function Button({ label, onPress, variant = 'primary', disabled = false }: ButtonProps) {
	return (
		<Pressable
			accessibilityRole="button"
			onPress={onPress}
			disabled={disabled}
			style={[styles.button, styles[variant], disabled && styles.disabled]}
		>
			<Text style={[styles.buttonLabel, variant === 'secondary' && styles.secondaryLabel]}>{label}</Text>
		</Pressable>
	);
}

interface FieldProps extends Omit<TextInputProps, 'style'> {
	readonly label: string;
}

export function Field({ label, ...input }: FieldProps) {
	return (
		<View style={styles.field}>
			<Text style={styles.label}>{label}</Text>
			<TextInput style={styles.input} placeholderTextColor={colors.muted} autoCapitalize="none" {...input} />
		</View>
	);
}

interface ChoiceProps<T extends number | string> {
	readonly label: string;
	readonly options: readonly { readonly value: T; readonly label: string }[];
	/** `undefined` while nothing is selected. */
	readonly value: T | undefined;
	readonly onChange: (value: T) => void;
}

export function Choice<T extends number | string>({ label, options, value, onChange }: ChoiceProps<T>) {
	return (
		<View style={styles.field}>
			<Text style={styles.label}>{label}</Text>
			<View style={styles.chips}>
				{options.map((option) => (
					<Pressable
						key={option.value}
						accessibilityRole="radio"
						accessibilityState={{ selected: option.value === value }}
						onPress={() => onChange(option.value)}
						style={[styles.chip, option.value === value && styles.chipSelected]}
					>
						<Text style={[styles.chipLabel, option.value === value && styles.chipLabelSelected]}>
							{option.label}
						</Text>
					</Pressable>
				))}
			</View>
		</View>
	);
}

export function Row({
	title,
	subtitle,
	trailing,
	onPress,
}: {
	readonly title: string;
	readonly subtitle?: string;
	readonly trailing?: string;
	readonly onPress?: () => void;
}) {
	return (
		<Pressable accessibilityRole="button" onPress={onPress} style={styles.row}>
			<View style={styles.rowText}>
				<Text style={styles.rowTitle}>{title}</Text>
				{subtitle === undefined ? null : <Text style={styles.muted}>{subtitle}</Text>}
			</View>
			{trailing === undefined ? null : <Text style={styles.rowTrailing}>{trailing}</Text>}
		</Pressable>
	);
}

/** Shows a spinner, an error, or the content of a query. */
export function QueryState({
	loading,
	error,
	children,
}: {
	readonly loading: boolean;
	readonly error: string | undefined;
	readonly children: ReactNode;
}) {
	if (loading) return <ActivityIndicator style={styles.spinner} />;
	if (error !== undefined) return <ErrorText message={error} />;
	return <>{children}</>;
}

const styles = StyleSheet.create({
	screen: { flex: 1, backgroundColor: colors.background },
	screenContent: { padding: 16, gap: 12 },
	title: { fontSize: 22, fontWeight: '700', color: colors.text },
	muted: { fontSize: 14, color: colors.muted },
	error: { color: colors.danger, fontSize: 14 },
	spinner: { marginVertical: 24 },
	button: { borderRadius: 8, paddingVertical: 12, alignItems: 'center' },
	primary: { backgroundColor: colors.primary },
	secondary: { backgroundColor: colors.surface, borderWidth: 1, borderColor: colors.border },
	danger: { backgroundColor: colors.danger },
	disabled: { opacity: 0.5 },
	buttonLabel: { color: '#fff', fontWeight: '600', fontSize: 16 },
	secondaryLabel: { color: colors.text },
	field: { gap: 4 },
	label: { fontSize: 14, fontWeight: '600', color: colors.text },
	input: {
		backgroundColor: colors.surface,
		borderWidth: 1,
		borderColor: colors.border,
		borderRadius: 8,
		paddingHorizontal: 12,
		paddingVertical: 10,
		fontSize: 16,
		color: colors.text,
	},
	chips: { flexDirection: 'row', flexWrap: 'wrap', gap: 8 },
	chip: {
		borderWidth: 1,
		borderColor: colors.border,
		borderRadius: 16,
		paddingHorizontal: 12,
		paddingVertical: 6,
		backgroundColor: colors.surface,
	},
	chipSelected: { backgroundColor: colors.primary, borderColor: colors.primary },
	chipLabel: { color: colors.text },
	chipLabelSelected: { color: '#fff' },
	row: {
		flexDirection: 'row',
		alignItems: 'center',
		backgroundColor: colors.surface,
		borderRadius: 8,
		borderWidth: 1,
		borderColor: colors.border,
		padding: 12,
		gap: 8,
	},
	rowText: { flex: 1, gap: 2 },
	rowTitle: { fontSize: 16, fontWeight: '600', color: colors.text },
	rowTrailing: { fontSize: 15, fontWeight: '600', color: colors.text },
});
