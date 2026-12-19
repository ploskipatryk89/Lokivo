import { AuthSidebar } from "../components/auth/AuthSidebar";
import { RegisterForm } from "../components/auth/RegisterForm";
import { useUiTexts } from "../context/UiTextContext";
export function RegisterPage() {

  const texts = useUiTexts();
  return (
    <div className="grid min-h-screen w-full grid-cols-1 bg-white lg:grid-cols-2">
      <div className="hidden lg:block">
        <AuthSidebar
          title={texts["register.sidebar.title"]}
          highlight={texts["register.sidebar.subtitle"]}
          description={texts["register.sidebar.description"]}
        />
      </div>

      <div className="flex items-center justify-center">
        <RegisterForm />
      </div>
    </div>
  );
}