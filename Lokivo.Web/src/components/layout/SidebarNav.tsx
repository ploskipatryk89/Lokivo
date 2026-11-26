import { type ReactNode } from "react";
import { NavLink} from "react-router";

import { House, Houses, Users, HandCoins, ReceiptText, TriangleExclamationPoint, Settings } from "lucide-react";

interface NavItem{
    name: string;
    path: string;
    icon: ReactNode;
}

const navItems: NavItem[] = [

    {name: 'Pulpit' , path: '/dashboard', icon: <House/>},
    {name: 'Lokale' , path: '/locals', icon: <Houses/>},
    {name: 'Właściciele' , path: '/locals', icon: <Users/>},
    {name: 'Najemcy' , path: '/tenants', icon: <Users/>},
    {name: 'Umowy' , path: '/contracts', icon: <ReceiptText/>},
    {name: 'Rozliczenia' , path: '/cos', icon: <HandCoins/>},
    {name: 'Zgłoszenia' , path: '/cos', icon: <TriangleExclamationPoint/>},
    {name: 'Wykonawcy' , path: '/cos', icon: <TriangleExclamationPoint/>},
    {name: 'Ustawienia' , path: '/cos', icon: <Settings/>},
]

export function SidebarNav() {
  const baseStyles =
    "flex items-center gap-3 px-3 py-2.5 rounded-lg text-sm font-medium transition-all duration-150";
  const activeStyles =
    "bg-teal-700/80 text-white  rounded pl-2 font-semibold";
  const inactiveStyles =
    "text-slate-400 hover:bg-teal-700 hover:text-white";

  return (
    <nav className="flex-1 px-3 py-4 space-y-1">
      {navItems.map((item) => (
        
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
          <span>{item.name}</span>
        </NavLink>
      ))}
    </nav>
  );
}