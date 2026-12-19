export interface RegisterRequest {
    type: string;
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    repeatedPassword: string;
    organizationName?: string | null;
    taxNumber?: string | null;
    model: string;
}