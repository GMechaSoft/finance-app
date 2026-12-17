import { ComponentFixture } from '@angular/core/testing';

/** Types in a text, number, date or textarea field, found by its `formControlName`. */
export function escribir(fixture: ComponentFixture<unknown>, campo: string, valor: string): void {
    const elemento = buscar<HTMLInputElement>(fixture, `[formControlName=${campo}]`);
    elemento.value = valor;
    elemento.dispatchEvent(new Event('input'));
}

/** Picks the option of a `<select>`, found by its control name, by its visible text. */
export function elegir(fixture: ComponentFixture<unknown>, campo: string, texto: string): void {
    const elemento = buscar<HTMLSelectElement>(
        fixture,
        `select:is([formControlName=${campo}], [name=${campo}])`,
    );
    elemento.selectedIndex = [...elemento.options].findIndex((o) => o.text.trim() === texto);
    elemento.dispatchEvent(new Event('change'));
}

/** Visible texts of the options of a `<select>`. */
export function textosDe(fixture: ComponentFixture<unknown>, campo: string): string[] {
    const elemento = buscar<HTMLSelectElement>(
        fixture,
        `select:is([formControlName=${campo}], [name=${campo}])`,
    );
    return [...elemento.options].map((o) => o.text.trim());
}

export async function enviar(fixture: ComponentFixture<unknown>): Promise<void> {
    buscar(fixture, 'form').dispatchEvent(new Event('submit'));
    await fixture.whenStable();
}

/** Clicks the first button with that text. */
export async function pulsar(fixture: ComponentFixture<unknown>, texto: string): Promise<void> {
    const botones = [...fixture.nativeElement.querySelectorAll('button')] as HTMLButtonElement[];
    const boton = botones.find((b) => b.textContent?.trim() === texto);
    if (boton === undefined) throw new Error(`There is no button "${texto}".`);
    boton.click();
    await fixture.whenStable();
}

function buscar<T extends HTMLElement>(fixture: ComponentFixture<unknown>, selector: string): T {
    const elemento = (fixture.nativeElement as HTMLElement).querySelector<T>(selector);
    if (elemento === null) throw new Error(`There is no element "${selector}".`);
    return elemento;
}
