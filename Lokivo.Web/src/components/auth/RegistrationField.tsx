import { FormField } from "../ui/FormField";
import { OrganizationTypeSelect } from "./OrganizationTypeSelect";
import { UserRound, LockKeyhole, Mail } from "lucide-react";
import { useUiTexts } from "../../context/UiTextContext";
type FormData = {
  organizationType: string;
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  confirmPassword: string;

};

type RegistrationFieldProps = {
  formData: FormData;
  setFormData: (value: FormData) => void;
};

export function RegistrationField({
  formData,
  setFormData,
}: RegistrationFieldProps) {

  const texts = useUiTexts();
  return (
    <div className="flex flex-col gap-3">
      <OrganizationTypeSelect
        organizationType={formData.organizationType}
        setOrganizationType={(value) =>
          setFormData({ ...formData, organizationType: value })
        }
      />

      <div className="grid lg:grid-cols-2 grid-cols-1 gap-2">
        <FormField
          id="firstName"
          labelText={texts["register.firstNameLabell"]}
          type="text"
          value={formData.firstName}
          onChange={(e) =>
            setFormData({ ...formData, firstName: e.target.value })
          }

          placeholder={texts["register.firstNameLabellPlaceholder"]}
          icon = {<UserRound/>}
        />

        <FormField
          id="lastName"
          labelText={texts["register.lastNameLabel"]}
          type="text"
          value={formData.lastName}
          onChange={(e) =>
            setFormData({ ...formData, lastName: e.target.value })
          }
          placeholder={texts["register.lastNameLabelPlaceholder"]}
          icon = {<UserRound/>}

        />

      </div>

       <div className="grid grid-cols-1">
          <FormField
          id="email"
          labelText={texts["register.emailLabel"]}
          type="email"
          value={formData.email}
          onChange={(e) =>
            setFormData({...formData, email: e.target.value})
          }
          placeholder={texts["register.emailLabelPlaceholder"]}
          icon = {<Mail/>}
          />
        </div>

        <div className="grid lg:grid-cols-2 grid-cols-1 gap-2">
          <FormField
          id="password"
          labelText={texts["register.passwordLabel"]}
          type="password"
          value={formData.password}
          onChange={(e) => 
            setFormData({...formData, password: e.target.value})
          }
          placeholder={texts["register.passwordLabelPlaceholder"]}
          icon = {<LockKeyhole/>}
          />

            <FormField
          id="confirmPassword"
          labelText="Powtórz hasło"
          type="password"
          value={formData.confirmPassword}
          onChange={(e) =>
            setFormData({
              ...formData,
              confirmPassword: e.target.value,
            })
          }
          placeholder={texts["register.repeatPasswordPlaceholder"]}
        />

        </div>
    </div>
  );
}