import { HttpErrorResponse } from '@angular/common/http';

export interface ApiFieldError {
  field: string;
  code: string;
  message: string;
}

const UNEXPECTED: ApiFieldError = {
  field: '',
  code: 'unexpected',
  message: 'The server did not answer as expected. Try again.',
};

export function readApiErrors(error: unknown): ApiFieldError[] {
  const errors = error instanceof HttpErrorResponse ? error.error?.errors : undefined;

  return Array.isArray(errors) && errors.length > 0 ? errors : [UNEXPECTED];
}

export function isNotFound(error: unknown): boolean {
  return error instanceof HttpErrorResponse && error.status === 404;
}
