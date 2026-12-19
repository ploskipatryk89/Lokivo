export interface CurrentUser {
    id: string;
    email: string;
    firstName: string;
    lastName: string;
    fullName: string;
    initials: string;
    systemRoles: string[];
    organizations: UserOrganization[];
}

export interface UserOrganization {
    id: string;
    name: string;
    organizationType: string;
    managementModel: string;
    role: string;
}