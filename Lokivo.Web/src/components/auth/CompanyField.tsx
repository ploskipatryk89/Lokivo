import { FormField } from "../ui/FormField";
import { BuildingComplex } from "lucide-react";
import { ManagementModelSelect } from "./ManagementModelSelect";
import { useUiTexts } from "../../context/UiTextContext";
type CompanyData = {
  name: string;
  nip: string;
  managementModel: string;
};

type CompanyFieldProps = {
  companyData: CompanyData;
  setCompanyData: (value: CompanyData) => void;
};

export function CompanyField({
  companyData,
  setCompanyData,
}: CompanyFieldProps) {

  const texts = useUiTexts();
  return (
    <div className="flex flex-col gap-3">
      <h3>{texts["register.organizationTitle"]}</h3>

      <div className="grid grid-cols-2 gap-3">
        <FormField
          id="name"
          labelText={texts["register.companyName"]}
          type="text"
          value={companyData.name}
          onChange={(e) =>
            setCompanyData({ ...companyData, name: e.target.value })
          }
          placeholder={texts["register.companyNamePlaceholder"]}
          icon={<BuildingComplex />}
        />

        <FormField
          id="nip"
          labelText={texts["register.nip"]}
          type="text"
          value={companyData.nip}
          onChange={(e) =>
            setCompanyData({ ...companyData, nip: e.target.value })
          }
          placeholder={texts["register.nipPlaceholder"]}
          icon={<BuildingComplex />}
        />
      </div>

      <h3>{texts["register.managementModelTitle"]}</h3>

      <ManagementModelSelect
  managementModel={companyData.managementModel}
  setManagementModel={(value) =>
    setCompanyData({
      ...companyData,
      managementModel: value,
    })
  }
/>
    </div>
  );
}