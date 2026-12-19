import { useState } from "react";
import { AuthRedirect } from "./AuthRedirect";
import { AuthHeaderForm } from "./AuthHeaderForm";
import { RegistrationField } from "./RegistrationField";
import { CompanyField } from "./CompanyField";
import { Authbutton } from "./Authbutton";
import { useNavigate } from "react-router";
import { register } from "../../api/authService";
import type {RegisterRequest} from "../../types/request/RegisterRequest";
import { useUiTexts } from "../../context/UiTextContext";
export function RegisterForm() {
  const [formData, setFormData] = useState({
    organizationType: "private",
    firstName: "",
    lastName: "",
    email: "",
    password: "",
    confirmPassword: "",

  });

  const [companyData, setCompanyData] = useState({
    name: "",
    nip: "",
    managementModel: "ownProperties",
  });

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const navigate = useNavigate();
  const texts = useUiTexts();

  const handleRegister = async () => {
  setError("");
  setLoading(true);

  const isCompany = formData.organizationType === "company";

  const request: RegisterRequest = {
    type: formData.organizationType,
    firstName: formData.firstName,
    lastName: formData.lastName,
    email: formData.email,
    password: formData.password,
    repeatedPassword: formData.confirmPassword,
    organizationName: isCompany ? companyData.name : null,
    taxNumber: isCompany ? companyData.nip : null,
    model: isCompany ? companyData.managementModel : "ownProperties",
  };

  try {
    await register(request);
    navigate("/login");
  } catch (error) {
    setError(
      error instanceof Error
        ? error.message
        : "Wystąpił błąd podczas rejestracji.",
    );
  } finally {
    setLoading(false);
  }
};
  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-2 px-6">
      <div className="flex justify-end">
        <AuthRedirect
          text={texts["register.redirectText"]}
          linkText={texts["register.redirectLinkText"]}
          to="/login"
        />
      </div>

      <AuthHeaderForm
        headerText={texts["register.heading"]}
        subtitleText={texts["register.subtitle"]}
      />

      <RegistrationField
        formData={formData}
        setFormData={setFormData}
      />

      {formData.organizationType === "company" && (
        <CompanyField
          companyData={companyData}
          setCompanyData={setCompanyData}
        />
      )}

       {error && (
        <div className="rounded-lg bg-red-50 p-3 text-sm text-red-600">
          {error}
        </div>
      )}


        <Authbutton
        text={loading ? texts["register.authButtonLoading"] : texts["register.authButton"]}
        onclick={() => {
          if (!loading) {
            handleRegister();
          }
        }}
      />
    </div>
  );
}