import { ComponentFixture } from '@angular/core/testing';

/** Types in a text, number, date or textarea field, found by its `formControlName`. */
export function typeInto(fixture: ComponentFixture<unknown>, field: string, value: string): void {
    const element = find<HTMLInputElement>(fixture, `[formControlName=${field}]`);
    element.value = value;
    element.dispatchEvent(new Event('input'));
}

/** Picks the option of a `<select>`, found by its control name, by its visible text. */
export function choose(fixture: ComponentFixture<unknown>, field: string, text: string): void {
    const element = find<HTMLSelectElement>(
        fixture,
        `select:is([formControlName=${field}], [name=${field}])`,
    );
    element.selectedIndex = [...element.options].findIndex((o) => o.text.trim() === text);
    element.dispatchEvent(new Event('change'));
}

/** Visible texts of the options of a `<select>`. */
export function textsOf(fixture: ComponentFixture<unknown>, field: string): string[] {
    const element = find<HTMLSelectElement>(
        fixture,
        `select:is([formControlName=${field}], [name=${field}])`,
    );
    return [...element.options].map((o) => o.text.trim());
}

export async function submit(fixture: ComponentFixture<unknown>): Promise<void> {
    find(fixture, 'form').dispatchEvent(new Event('submit'));
    await fixture.whenStable();
}

/** Clicks the first button with that text. */
export async function press(fixture: ComponentFixture<unknown>, text: string): Promise<void> {
    const buttons = [...fixture.nativeElement.querySelectorAll('button')] as HTMLButtonElement[];
    const button = buttons.find((b) => b.textContent?.trim() === text);
    if (button === undefined) throw new Error(`There is no button "${text}".`);
    button.click();
    await fixture.whenStable();
}

function find<T extends HTMLElement>(fixture: ComponentFixture<unknown>, selector: string): T {
    const element = (fixture.nativeElement as HTMLElement).querySelector<T>(selector);
    if (element === null) throw new Error(`There is no element "${selector}".`);
    return element;
}
