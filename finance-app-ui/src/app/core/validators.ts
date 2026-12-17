import { AbstractControl, ValidationErrors } from '@angular/forms';

/** Required text: unlike `Validators.required`, blank text counts as missing, as in the API. */
export function requiredText(control: AbstractControl<string | null>): ValidationErrors | null {
    return (control.value ?? '').trim() === '' ? { required: true } : null;
}

/** Amounts have at most 2 decimals; the API rejects more instead of rounding. */
export function twoDecimals(control: AbstractControl<number | null>): ValidationErrors | null {
    const value = control.value;
    return value === null || Number(value.toFixed(2)) === value ? null : { decimals: true };
}
