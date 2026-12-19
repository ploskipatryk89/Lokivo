import { post, get } from "./apiService";
import type { LoginRequest } from "../types/request/LoginRequest";
import type { LoginResponse } from "../types/response/LoginResponse";
import type { CurrentUser } from "../types/CurrentUser";
import type { RegisterRequest } from "../types/request/RegisterRequest";

export async function login(data: LoginRequest): Promise<LoginResponse> {
    return await post<LoginRequest, LoginResponse>("/api/auth/login", data);
}

export async function register(data: RegisterRequest): Promise<string> {
    return await post<RegisterRequest, string>("/api/auth/register", data);
}
export async function getCurrentUser(): Promise<CurrentUser> {
    return await get<CurrentUser>("/api/auth/me");
}