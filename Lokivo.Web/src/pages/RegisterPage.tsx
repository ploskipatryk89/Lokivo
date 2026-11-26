import { AuthSidebar } from "../components/auth/AuthSidebar";
import { RegisterForm } from "../components/auth/RegisterForm";

export function RegisterPage() {
  return (
    <div className="grid min-h-screen w-full grid-cols-1 bg-white lg:grid-cols-2">
      <div className="hidden lg:block">
        <AuthSidebar
          title="Twój najem"
          highlight="Nowy porządek"
          description="Stwórz swoją przestrzeń do zarządzania nieruchomościami"
        />
      </div>

      <div className="flex items-center justify-center">
        <RegisterForm />
      </div>
    </div>
  );
}