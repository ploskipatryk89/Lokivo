import { type ReactNode } from "react";
import { NavLink} from "react-router";
import { useAuth } from "../../context/AuthContext";

import { House, Houses, Users, HandCoins, ReceiptText, TriangleExclamationPoint, Settings, Palette, Building2, KeyRound, ContactRound, Wrench } from "lucide-react";
import { useUiTexts } from "../../context/UiTextContext";
interface NavItem {
  name: string;
  path: string;
  icon: ReactNode;
  roles?: string[];
  managementModels?: string[];
}


const navItems: NavItem[] = [

    {name: "nav.dashboard" , path: '/dashboard', icon: <House/>},
    {name: "nav.uiTexts", path: '/appSettings', icon: <Palette/>, roles: ['SystemAdmin']},
    {name: "nav.users" , path: '/appSettings', icon: <Users/>, roles: ['SystemAdmin']},
    {name: "nav.organizations" , path: '/appSettings', icon: <Building2/>, roles: ['SystemAdmin']},
    {name: "nav.properties" , path: '/locals', icon: <Houses/>, roles: ['OrganizationAdmin', 'Employee']},
    {name: "nav.owners" , path: '/locals', icon: <KeyRound/>, roles: ['OrganizationAdmin', 'Employee'], managementModels: ["OnBehalfOfOwners", "Mixed"]},
    {name: "nav.tenants" , path: '/tenants', icon: <ContactRound/>, roles: ['OrganizationAdmin', 'Employee']},
    {name: "nav.contracts" , path: '/contracts', icon: <ReceiptText/>, roles: ['OrganizationAdmin', 'Employee']},
    {name: "nav.financials" , path: '/cos', icon: <HandCoins/>, roles: ['OrganizationAdmin', 'Employee']},
    {name: "nav.meldungs" , path: '/cos', icon: <TriangleExclamationPoint/>, roles: ['OrganizationAdmin', 'Employee', 'Maintenance']},
    {name: "nav.repairContractors" , path: '/cos', icon: <Wrench/>, roles: ['OrganizationAdmin', 'Employee']},
    {name: "nav.workers" , path: '/cos', icon: <Users/>, roles: ['OrganizationAdmin', 'Employee'], },
    {name: "nav.settings", path: '/cos', icon: <Settings/>, roles: ['OrganizationAdmin', 'Employee']},
]

export function SidebarNav() {

  const {user} = useAuth();
  const texts = useUiTexts();

  const visibleNavItems = navItems.filter((item) => {
    const matchesRole =
      !item.roles || item.roles.some((role) => user?.systemRoles.includes(role));

    const matchingModels = item.managementModels;
    const matchesManagementModel =
      !matchingModels?.length ||
      (user?.organizations.some((organization) =>
        matchingModels.includes(organization.managementModel)
      ) ?? false);

    return matchesRole && matchesManagementModel;
  });

  const baseStyles =
    "flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all duration-150";
  const activeStyles =
    "bg-teal-700/80 text-white  rounded pl-2 font-semibold";
  const inactiveStyles =
    "text-slate-400 hover:bg-teal-700 hover:text-white";

  return (
    <nav className="flex-1 px-3 py-4 space-y-1">
      {visibleNavItems.map((item) => (
        
        <NavLink
        
          key={item.name}
          to={item.path}
          className={({ isActive }) =>
            `${baseStyles} ${isActive ? activeStyles : inactiveStyles}`
          }
        >
          <span className="flex w-5 h-5 shrink-0 [&>svg]:w-full [&>svg]:h-full">
            {item.icon}
          </span>
          <span>{texts[item.name]}</span>
        </NavLink>
      ))}
    </nav>
  );
}