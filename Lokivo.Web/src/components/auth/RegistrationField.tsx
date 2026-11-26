import { FormField } from "../ui/FormField";
import { OrganizationTypeSelect } from "./OrganizationTypeSelect";
import { UserRound, LockKeyhole, Mail } from "lucide-react";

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
          labelText="Imię"
          type="text"
          value={formData.firstName}
          onChange={(e) =>
            setFormData({ ...formData, firstName: e.target.value })
          }

          placeholder="Jan"
          icon = {<UserRound/>}
        />

        <FormField
          id="lastName"
          labelText="Nazwisko"
          type="text"
          value={formData.lastName}
          onChange={(e) =>
            setFormData({ ...formData, lastName: e.target.value })
          }
          placeholder="Kowalski"
          icon = {<UserRound/>}

        />

      </div>

       <div className="grid grid-cols-1">
          <FormField
          id="email"
          labelText="Adres e-mail"
          type="email"
          value={formData.email}
          onChange={(e) =>
            setFormData({...formData, email: e.target.value})
          }
          placeholder="jan@twojafirma.pl"
          icon = {<Mail/>}
          />
        </div>

        <div className="grid lg:grid-cols-2 grid-cols-1 gap-2">
          <FormField
          id="password"
          labelText="Hasło"
          type="password"
          value={formData.password}
          onChange={(e) => 
            setFormData({...formData, password: e.target.value})
          }
          placeholder="Utwórz hasło"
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
          placeholder="Powtórz hasło"
        />

        </div>
    </div>
  );
}