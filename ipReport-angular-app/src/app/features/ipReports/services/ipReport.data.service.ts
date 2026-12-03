import { inject, Injectable } from '@angular/core';
import { Observable, throwError } from 'rxjs';
import { InputGenerateIPForensicsReportDto, OutputIPForensicsReportDto } from '../models/ipReport.models';
import { HttpClient } from '@angular/common/http';
import { IP_FORENSICS_API_ENDPOINTS } from '../../../shared/statics/api.endpoints';
import { StringHelper } from '../../../shared/utils/string.helper';
import { AuthStateService } from '../../auth/state/auth.state.service';
import { InputPaginationRequestDto, OutputPaginationResponseDto } from '../../../core/models/pagination.models';

@Injectable()
export class IPReportDataService {
  private readonly _httpClient: HttpClient = inject(HttpClient);
  private readonly _authStateService = inject(AuthStateService);

  getPaginatedReports(inputPaginationRequestDto: InputPaginationRequestDto): Observable<OutputPaginationResponseDto<OutputIPForensicsReportDto>> {
    if (!inputPaginationRequestDto) return throwError(() => new Error('InputPaginationRequestDto is required'));
    const {pageSize, pageIndex} = inputPaginationRequestDto;
    if (pageSize <= 0) return throwError(() => new Error('pageSize must be greater than 0'));
    if (pageIndex < 0) return throwError(() => new Error('pageIndex must be greater than or equal to 0'));

    return this._httpClient.get<OutputPaginationResponseDto<OutputIPForensicsReportDto>>(`${IP_FORENSICS_API_ENDPOINTS.getPaginated}?pageIndex=${pageIndex}&pageSize=${pageSize}`, {
      headers: {
        authorization: `Bearer ${localStorage.getItem('accessToken') || this._authStateService.getAuthState()?.accessToken}`
      }
    })
  }

  getReportById(id: number): Observable<OutputIPForensicsReportDto> {
    if (id <= 0) return throwError(() => new Error('Id must be greater than 0'));
    return this._httpClient.get<OutputIPForensicsReportDto>(`${IP_FORENSICS_API_ENDPOINTS.getById}/${id}`);
  }

  generateReport(inputGenerateIPForensicsReportDto: InputGenerateIPForensicsReportDto): Observable<OutputIPForensicsReportDto> {
    if (!inputGenerateIPForensicsReportDto) return throwError(() => new Error('InputGenerateIPForensicsReportDto is required'));
    if (inputGenerateIPForensicsReportDto.maxAgeInDays <= 0 || inputGenerateIPForensicsReportDto.maxAgeInDays > 365) return throwError(() => new Error('maxAgeInDays must be between 1 and 365 days'));
    if (!StringHelper.IsValidIPAddress(inputGenerateIPForensicsReportDto.ipAddress)) return throwError(() => new Error('Invalid IP address format'));

    return this._httpClient.post<OutputIPForensicsReportDto>(IP_FORENSICS_API_ENDPOINTS.generateReport, inputGenerateIPForensicsReportDto, {
      headers: {
        authorization: `Bearer ${localStorage.getItem('accessToken') || this._authStateService.getAuthState()?.accessToken}`
      }
    })
  }

}
