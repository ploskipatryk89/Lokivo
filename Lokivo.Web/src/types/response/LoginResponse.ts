import type { UserOrganization } from "../CurrentUser";

export interface LoginResponse {
    accessToken: string;
    user: LoginUser;
    organizations: UserOrganization[];
}

export interface LoginUser {
    id: string;
    firstName: string;
    lastName: string;
    email: string;
    systemRoles: string[];
}