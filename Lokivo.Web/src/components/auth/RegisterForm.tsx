import { useState } from "react";
import { AuthRedirect } from "./AuthRedirect";
import { AuthHeaderForm } from "./AuthHeaderForm";
import { RegistrationField } from "./RegistrationField";
import { CompanyField } from "./CompanyField";
import { Authbutton } from "./Authbutton";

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

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-2 px-6">
      <div className="flex justify-end">
        <AuthRedirect
          text="Masz już konto?"
          linkText="Zaloguj się"
          to="/login"
        />
      </div>

      <AuthHeaderForm
        headerText="Zacznij z lokivo"
        subtitleText="Utwórz konto i swoją organizację"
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

      <Authbutton
      text="Zarejestruj się"

      />
    </div>
  );
}