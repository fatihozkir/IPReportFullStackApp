import { HttpErrorResponse } from '@angular/common/http';

export const getErrorMessage = (error: HttpErrorResponse): string => {
  if (error.status === 0) {
    return 'The server could not be reached.';
  }

  if (typeof error.error === 'string' && error.error.trim()) {
    return error.error;
  }

  const problemDetails = error.error as ApiProblemDetails | null;

  if (problemDetails?.detail) {
    return problemDetails.detail;
  }

  if (problemDetails?.errors) {
    const validationMessages = Object
      .values(problemDetails.errors)
      .flat()
      .filter(message => !!message);

    if (validationMessages.length) {
      return validationMessages.join(' ');
    }
  }

  if (problemDetails?.title) {
    return problemDetails.title;
  }

  return 'An unexpected error occurred.';
}
