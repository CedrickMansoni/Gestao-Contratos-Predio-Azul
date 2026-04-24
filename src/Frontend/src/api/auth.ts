import client from './client'
import type { ApiResponse, LoginRequest, LoginResponse } from '../types'

export const login = (data: LoginRequest) =>
    client.post<ApiResponse<LoginResponse>>('/auth/login', data)
