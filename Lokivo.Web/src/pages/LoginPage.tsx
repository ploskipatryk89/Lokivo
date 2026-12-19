import { AuthSidebar } from "../components/auth/AuthSidebar";
import { LoginForm } from "../components/auth/LoginForm";
import { useUiTexts } from "../context/UiTextContext";
export function LoginPage(){

  const texts = useUiTexts();
    return(
        <div className="grid grid-cols-1 lg:grid-cols-2 min-h-screen w-full bg-white">
            <div className="hidden lg:block">
  <AuthSidebar
    title={texts["login.sidebar.title"]}
    highlight={texts["login.sidebar.subtitle"]}
    description={texts["login.sidebar.description"]}
  />
</div>

        <div className="flex items-center justify-center">
    <LoginForm />
  </div>
        </div>
    )
}