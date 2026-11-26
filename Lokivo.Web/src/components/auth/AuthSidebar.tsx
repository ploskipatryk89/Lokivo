import { Logo } from "../ui/Logo";
import background from "../../assets/tlo.png"
import { AuthSidebarFooter } from "./authSiedebarFooter";

type AuthSidebarProps = {
    title: string;
    highlight: string;
    description: string;

};

export function AuthSidebar({
    title, 
    highlight,
    description
}: AuthSidebarProps) {
    return(
        <aside
        className="relative flex min-h-screen flex-col justify-between bg-cover bg-center p-16"
        style={{ backgroundImage: `url(${background})` }}
        >
        <div className="absolute inset-0 bg-black/30"/>

        <div className="relative z-10">
            <Logo/>

        </div>

        <div className="relative z-10 ">
            <h1 className="text-6xl font-bold tracking-tight">
                <span className="block text-white">
                    {title}
                </span>

                <span className="block text-cyan-400">
                    {highlight}
                </span>
            </h1>

             <p className="mt-5 mb-5 max-w-md text-xl text-white/90">
                {description}
             </p>

             
        </div>

        <AuthSidebarFooter/>
        </aside>
    )
}