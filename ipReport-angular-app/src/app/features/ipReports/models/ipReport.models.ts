export interface OutputIPForensicsReportDto {
  id: number;
  ipAddress: string;
  abuseConfidenceScore: number;
  totalReports: number;
  lastReportedDate: Date;
  continent: string;
  country: string;
  region: string;
  city: string;
  createdDate: Date;
  isHosting: boolean;
  isMobile: boolean;
  isProxy: boolean;
  isTor: boolean;
}

export interface InputGenerateIPForensicsReportDto {
  ipAddress: string;
  maxAgeInDays: number;
}
