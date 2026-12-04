export interface AuthUser {
  id: number;
  fullName: string;
}

export interface AuthState {
  user?: AuthUser;
  accessToken?: string;
  accessTokenExpiresAtUtc?: Date;
}

export interface InputRegistrationDto {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface OutputLoginResultDto {
  userId: number;
  firstName: string;
  lastName: string;
  accessToken: string;
  accessTokenExpiresAtUtc: Date;
}

export interface OutputUserDto {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
}
