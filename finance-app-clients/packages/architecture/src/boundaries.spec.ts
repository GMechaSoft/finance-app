import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs';
import { join, resolve } from 'node:path';
import { describe, expect, it } from 'vitest';

/**
 * Package boundaries (ADR-0012). This is the source of truth: when a rule changes, change it here.
 * `allowed` lists the only workspace packages each workspace may depend on, in `package.json` and in code.
 */
const root = resolve(import.meta.dirname, '../../..');

const allowed: Record<string, readonly string[]> = {
	'packages/core': [],
	'packages/api-client': ['@finance/core'],
	'apps/mobile': ['@finance/core', '@finance/api-client'],
	'apps/mobile-local': ['@finance/core'],
};

const UI_PACKAGES = /^(react|react-native|react-dom|expo)($|[-/])/;

function sourceFiles(dir: string): string[] {
	if (!existsSync(dir)) return [];
	return readdirSync(dir).flatMap((entry) => {
		const path = join(dir, entry);
		if (statSync(path).isDirectory()) return entry === 'node_modules' ? [] : sourceFiles(path);
		return /\.(ts|tsx)$/.test(entry) && !/\.spec\.tsx?$/.test(entry) ? [path] : [];
	});
}

function importsOf(file: string): string[] {
	const text = readFileSync(file, 'utf8');
	return [...text.matchAll(/(?:from|import)\s+['"]([^'"]+)['"]/g)].map((m) => m[1] as string);
}

function declaredDependencies(workspace: string): string[] {
	const manifest = JSON.parse(readFileSync(join(root, workspace, 'package.json'), 'utf8')) as {
		dependencies?: Record<string, string>;
		devDependencies?: Record<string, string>;
	};
	return Object.keys({ ...manifest.dependencies, ...manifest.devDependencies });
}

const existing = Object.entries(allowed).filter(([workspace]) => existsSync(join(root, workspace, 'package.json')));

describe('package boundaries', () => {
	it.each(existing)('%s_WhenDeclaringDependencies_ShouldOnlyDependOnAllowedWorkspacePackages', (workspace, allow) => {
		const workspaceDeps = declaredDependencies(workspace).filter((d) => d.startsWith('@finance/'));

		expect(workspaceDeps.filter((d) => !allow.includes(d))).toEqual([]);
	});

	it.each(existing)('%s_WhenImportingInCode_ShouldOnlyImportAllowedWorkspacePackages', (workspace, allow) => {
		const imports = sourceFiles(join(root, workspace, 'src')).flatMap(importsOf);

		expect(
			imports.filter((i) => i.startsWith('@finance/') && !allow.includes(i.split('/').slice(0, 2).join('/'))),
		).toEqual([]);
	});

	it.each(['packages/core', 'packages/api-client'])(
		'%s_WhenImportingInCode_ShouldNotUseReactNativeOrExpo',
		(workspace) => {
			const imports = sourceFiles(join(root, workspace, 'src')).flatMap(importsOf);

			expect(imports.filter((i) => UI_PACKAGES.test(i))).toEqual([]);
		},
	);

	it('core_WhenDeclaringDependencies_ShouldHaveNoRuntimeDependencies', () => {
		const manifest = JSON.parse(readFileSync(join(root, 'packages/core/package.json'), 'utf8')) as {
			dependencies?: Record<string, string>;
		};

		expect(Object.keys(manifest.dependencies ?? {})).toEqual([]);
	});

	it('core_WhenReadingSources_ShouldNotMentionAuthentication', () => {
		const text = sourceFiles(join(root, 'packages/core/src'))
			.map((f) => readFileSync(f, 'utf8'))
			.join('\n');

		expect(text).not.toMatch(/token|sesion|contrasenia|password|bearer/i);
	});

	it('mobile_WhenReadingScreens_ShouldNotCallFetchDirectly', () => {
		const offenders = sourceFiles(join(root, 'apps/mobile')).filter((f) =>
			/(^|[^.\w])fetch\s*\(/.test(readFileSync(f, 'utf8')),
		);

		expect(offenders).toEqual([]);
	});
});
