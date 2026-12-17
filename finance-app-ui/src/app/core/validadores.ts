import { AbstractControl, ValidationErrors } from '@angular/forms';

/** Required text: unlike `Validators.required`, blank text counts as missing, as in the API. */
export function textoObligatorio(control: AbstractControl<string | null>): ValidationErrors | null {
    return (control.value ?? '').trim() === '' ? { required: true } : null;
}

/** Amounts have at most 2 decimals; the API rejects more instead of rounding. */
export function dosDecimales(control: AbstractControl<number | null>): ValidationErrors | null {
    const valor = control.value;
    return valor === null || Number(valor.toFixed(2)) === valor ? null : { decimales: true };
}
