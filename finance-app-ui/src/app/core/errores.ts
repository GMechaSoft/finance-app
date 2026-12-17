import { HttpErrorResponse } from '@angular/common/http';
import { AbstractControl } from '@angular/forms';

/**
 * Messages to show for a failed request. The API's `ExceptionMiddleware` answers
 * `{ Mensaje, Validations? }` in PascalCase; the individual validations are more useful than the summary.
 */
export function mensajeDeError(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) return 'Ocurrió un error inesperado.';
    if (error.status === 0 || error.status >= 500)
        return 'No se pudo completar: el servidor no responde bien.';
    // A record of another user is also a 404, and the API's text for it is technical and carries the id.
    if (error.status === 404) return 'No se encontró el registro. Puede que se haya eliminado.';

    const cuerpo: { Mensaje?: unknown; Validations?: unknown } =
        typeof error.error === 'object' && error.error !== null ? error.error : {};
    const validaciones = Array.isArray(cuerpo.Validations)
        ? cuerpo.Validations.filter((v): v is string => typeof v === 'string')
        : [];
    if (validaciones.length > 0) return validaciones.join('\n');
    return typeof cuerpo.Mensaje === 'string'
        ? cuerpo.Mensaje
        : 'No se pudo completar la operación.';
}

/** Message of an invalid field once the user has been through it; `null` while there is nothing to show. */
export function errorDeCampo(control: AbstractControl): string | null {
    if (!control.touched || control.valid) return null;
    if (control.hasError('required')) return 'Es obligatorio.';
    if (control.hasError('minlength'))
        return `Debe tener al menos ${control.getError('minlength').requiredLength} caracteres.`;
    if (control.hasError('maxlength'))
        return `Debe tener como máximo ${control.getError('maxlength').requiredLength} caracteres.`;
    if (control.hasError('min')) return `Debe ser al menos ${control.getError('min').min}.`;
    if (control.hasError('max')) return `Debe ser como máximo ${control.getError('max').max}.`;
    if (control.hasError('decimales')) return 'Admite como máximo 2 decimales.';
    return 'No es válido.';
}
