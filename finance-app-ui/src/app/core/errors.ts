import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl } from '@angular/forms';

/**
 * Messages to show for a failed request. The API's `ExceptionMiddleware` answers
 * `{ Message, Validations? }` in PascalCase; the individual validations are more useful than the summary.
 */
export function errorMessage(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) return 'Ocurrió un error inesperado.';
    if (error.status === 0 || error.status >= 500)
        return 'No se pudo completar: el servidor no responde bien.';
    // A record of another user is also a 404, and the API's text for it is technical and carries the id.
    if (error.status === 404) return 'No se encontró el registro. Puede que se haya eliminado.';

    const body: { Message?: unknown; Validations?: unknown } =
        typeof error.error === 'object' && error.error !== null ? error.error : {};
    const validations = Array.isArray(body.Validations)
        ? body.Validations.filter((v): v is string => typeof v === 'string')
        : [];
    if (validations.length > 0) return validations.join('\n');
    return typeof body.Message === 'string' ? body.Message : 'No se pudo completar la operación.';
}

/** Message of an invalid field once the user has been through it; `null` while there is nothing to show. */
export function fieldError(control: AbstractControl): string | null {
    if (!control.touched || control.valid) return null;
    if (control.hasError('required')) return 'Es obligatorio.';
    if (control.hasError('minlength'))
        return `Debe tener al menos ${control.getError('minlength').requiredLength} caracteres.`;
    if (control.hasError('maxlength'))
        return `Debe tener como máximo ${control.getError('maxlength').requiredLength} caracteres.`;
    if (control.hasError('min')) return `Debe ser al menos ${control.getError('min').min}.`;
    if (control.hasError('max')) return `Debe ser como máximo ${control.getError('max').max}.`;
    if (control.hasError('signed')) return 'Escríbelo en positivo, sin el signo menos.';
    if (control.hasError('decimals')) return 'Admite como máximo 2 decimales.';
    return 'No es válido.';
}
