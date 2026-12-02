export const AUTH_API_ENDPOINTS = {
  login: '/api/v1/Auth/Login',
  register: '/api/v1/Auth/Register'
} as const;

export const IP_FORENSICS_API_ENDPOINTS = {
  generateReport: '/api/v1/IPForensicsReport/GenerateReport',
  getById: '/api/v1/IPForensicsReport/GetReportById',
  getPaginated: '/api/v1/IPForensicsReport/GetPaginatedReports'
} as const;
