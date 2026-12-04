import { inject, Injectable } from '@angular/core';
import { InputRegistrationDto, OutputLoginResultDto, OutputUserDto } from '../models/auth.models';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';
import { AUTH_API_ENDPOINTS } from '../../../shared/statics/api.endpoints';
import { StringHelper } from '../../../shared/utils/string.helper';

@Injectable({providedIn: 'root'})
export class AuthDataService {

  private readonly _httpClient: HttpClient = inject(HttpClient);

  login(email: string, password: string): Observable<OutputLoginResultDto> {
    if (!StringHelper.IsValidEmail(email)) throw new Error('Invalid email format');
    if (StringHelper.StringIsNullOrWhiteSpace(password)) throw new Error('Password is required');

    return this._httpClient.post<OutputLoginResultDto>(AUTH_API_ENDPOINTS.login, {email, password});
  }

  register(registerDto: InputRegistrationDto): Observable<OutputUserDto> {
    if (!registerDto) throw new Error('RegisterDto is required');
    if (StringHelper.StringIsNullOrWhiteSpace(registerDto.password)) throw new Error('Password is required');
    if (!StringHelper.IsValidEmail(registerDto.email)) throw new Error('Invalid email format');
    if (registerDto.password.length < 6) throw new Error('Password must be at least 6 characters long');

    return this._httpClient.post<OutputUserDto>(AUTH_API_ENDPOINTS.register, registerDto);
  }

  refresh(): Observable<OutputLoginResultDto> {
    return this._httpClient.post<OutputLoginResultDto>(AUTH_API_ENDPOINTS.refresh, {});
  }

  logout(): Observable<void> {
    return this._httpClient.post<void>(AUTH_API_ENDPOINTS.logout, {});
  }
}
