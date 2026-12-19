import { useState } from "react";
import { AuthRedirect } from "./AuthRedirect";
import { AuthHeaderForm } from "./AuthHeaderForm";
import { Authbutton } from "./Authbutton";
import { FormField } from "../ui/FormField";
import { Mail, LockKeyhole } from "lucide-react";
import { Link, useNavigate } from "react-router";
import { login, getCurrentUser } from "../../api/authService";
import { useAuth } from "../../context/AuthContext";
import { useUiTexts } from "../../context/UiTextContext";
export function LoginForm() {
  const [formData, setFormData] = useState({
    email: "",
    password: "",
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const navigate = useNavigate();
  const { setUser } = useAuth();

  const texts = useUiTexts();
  const handleLogin = async () => {
    setError("");
    setLoading(true);

    try {
      const response = await login(formData);

      sessionStorage.setItem("accessToken", response.accessToken);

      const currentUser = await getCurrentUser();

      setUser(currentUser);

      navigate("/dashboard");
    } catch (error) {
      sessionStorage.removeItem("accessToken");

      if (error instanceof Error) {
        setError(error.message);
      } else {
        setError("Wystąpił błąd podczas logowania.");
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-2 px-6">
      <div className="flex justify-end">
        <AuthRedirect
          text={texts["login.redirectText"]}
          linkText={texts["login.redirectLinkText"]}
          to="/register"
        />
      </div>

      <AuthHeaderForm
        headerText={texts["login.heading"]}
        subtitleText={texts["login.subtitle"]}
      />

      <FormField
        id="email"
        labelText={texts["login.emailLabel"]}
        type="email"
        value={formData.email}
        onChange={(e) =>
          setFormData({ ...formData, email: e.target.value })
        }
        placeholder={texts["login.emailLabelPlaceholder"]}
        icon={<Mail />}
      />

      <FormField
        id="password"
        labelText={texts["login.passwordLabel"]}
        type="password"
        value={formData.password}
        onChange={(e) =>
          setFormData({ ...formData, password: e.target.value })
        }
        icon={<LockKeyhole />}
      />

      <div className="flex justify-end">
        <Link
          to={""}
          className="text-teal-700 hover:text-teal-600"
        >
          {texts["login.forgotPassword"]}
        </Link>
      </div>

      {error && (
        <div className="rounded-lg bg-red-50 p-3 text-sm text-red-600">
          {error}
        </div>
      )}

      <Authbutton
        text={loading ? texts["login.authButtonLoading"] : texts["login.authButton"]}
        onclick={() => {
          if (!loading) {
            handleLogin();
          }
        }}
      />
    </div>
  );
}