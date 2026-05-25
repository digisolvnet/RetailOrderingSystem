export enum UserRole {
  Customer = 'Customer',
  Admin = 'Admin',
  Staff = 'Staff'
}

export interface AuthResponse {
  id: number;
  username: string;
  email: string;
  role: string;
  token: string;
}

export interface LoginRequest {
  username?: string;
  password?: string;
}

export interface RegisterRequest {
  username?: string;
  email?: string;
  password?: string;
  role?: UserRole;
}
