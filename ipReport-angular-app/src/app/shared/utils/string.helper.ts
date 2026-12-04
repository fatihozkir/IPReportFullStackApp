export class StringHelper {
  static StringIsNullOrWhiteSpace(value?: string): boolean {
    return value === null || value === undefined || value.trim() === '';
  }

  static IsValidEmail(email: string): boolean {
    return /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim());
  }

  static IsValidIPAddress(ipAddress: string) {
    return this.isValidIPv4(ipAddress) || this.isValidIPv6(ipAddress);
  }

  static isValidIPv4(ipAddress: string): boolean {
    const parts = ipAddress.split('.');

    if (parts.length !== 4) {
      return false;
    }

    return parts.every(part => {
      if (!/^(0|[1-9]\d{0,2})$/.test(part)) {
        return false;
      }

      const number = Number(part);

      return number >= 0 && number <= 255;
    });
  }

  static isValidIPv6(ipAddress: string): boolean {
    if (
      !ipAddress.includes(':') ||
      ipAddress.includes('[') ||
      ipAddress.includes(']') ||
      ipAddress.includes('%')
    ) {
      return false;
    }

    try {
      const url = new URL(`http://[${ipAddress}]/`);

      return (
        url.hostname.startsWith('[') &&
        url.hostname.endsWith(']')
      );
    } catch {
      return false;
    }
  }
}
