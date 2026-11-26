import { AuthSidebar } from "../components/auth/AuthSidebar";
import { LoginForm } from "../components/auth/LoginForm";

export function LoginPage(){

    return(
        <div className="grid grid-cols-1 lg:grid-cols-2 min-h-screen w-full bg-white">
            <div className="hidden lg:block">
  <AuthSidebar
    title="Najem"
    highlight="pod kontrolą"
    description="Twoje nieruchomości, najemcy i rozliczenia w jednym miejscu."
  />
</div>

        <div className="flex items-center justify-center">
    <LoginForm />
  </div>
        </div>
    )
}