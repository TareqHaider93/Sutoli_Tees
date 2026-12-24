import { HttpErrorResponse } from '@angular/common/http';

import { isNotFound, readApiErrors } from './api-error';

describe('API error mapping', () => {
  it('returns_the_servers_typed_errors_as_sent', () => {
    const error = new HttpErrorResponse({
      error: { errors: [{ field: 'deadline', code: 'required', message: 'Enter the deadline' }] },
      status: 422,
      statusText: 'Unprocessable',
    });

    expect(readApiErrors(error)).toEqual([
      { field: 'deadline', code: 'required', message: 'Enter the deadline' },
    ]);
  });

  it('maps_an_untyped_error_to_one_clear_message_and_never_a_stack_trace', () => {
    const error = new HttpErrorResponse({
      error: 'System.Exception at Lead.cs',
      status: 500,
      statusText: 'Server Error',
    });

    expect(readApiErrors(error)).toEqual([
      {
        field: '',
        code: 'unexpected',
        message: 'The server did not answer as expected. Try again.',
      },
    ]);
  });

  it('reads_404_as_not_found_and_other_answers_as_something_else', () => {
    expect(isNotFound(new HttpErrorResponse({ status: 404, statusText: 'Not Found' }))).toBe(true);
    expect(isNotFound(new HttpErrorResponse({ status: 500, statusText: 'Server Error' }))).toBe(false);
    expect(isNotFound(new Error('not an http answer'))).toBe(false);
  });
});
