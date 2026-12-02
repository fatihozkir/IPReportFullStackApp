export class StringHelper {
  static StringIsNullOrWhiteSpace(value: string): boolean {
    return value === null || value === undefined || value.trim() === '';
  }

  static IsValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim());
  }
}
