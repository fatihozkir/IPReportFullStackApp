import { Injectable, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';

type ToastType = 'info' | 'success' | 'error';

@Injectable({providedIn: 'root'})
export class ToasterService {
  private readonly snackBar = inject(MatSnackBar);

  info(message: string): void {
    this.open(message, 'info', 3000);
  }

  success(message: string): void {
    this.open(message, 'success', 3000);
  }

  error(message: string): void {
    this.open(message, 'error', 5000);
  }

  private open(
    message: string,
    type: ToastType,
    duration: number
  ): void {
    this.snackBar.open(`${message}`, 'Close', {
      duration,
      horizontalPosition: 'center',
      verticalPosition: 'bottom',
      panelClass: [`toast-${type}`]
    });
  }
}
