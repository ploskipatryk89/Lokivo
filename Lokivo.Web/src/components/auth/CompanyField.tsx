import { FormField } from "../ui/FormField";
import { BuildingComplex } from "lucide-react";
import { ManagementModelSelect } from "./ManagementModelSelect";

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
  return (
    <div className="flex flex-col gap-3">
      <h3>Dane organizacji</h3>

      <div className="grid grid-cols-2 gap-3">
        <FormField
          id="name"
          labelText="Nazwa firmy"
          type="text"
          value={companyData.name}
          onChange={(e) =>
            setCompanyData({ ...companyData, name: e.target.value })
          }
          placeholder="Twoja firma sp. z o.o."
          icon={<BuildingComplex />}
        />

        <FormField
          id="nip"
          labelText="NIP"
          type="text"
          value={companyData.nip}
          onChange={(e) =>
            setCompanyData({ ...companyData, nip: e.target.value })
          }
          placeholder="Wpisz NIP"
          icon={<BuildingComplex />}
        />
      </div>

      <h3>Jakimi nieruchomościami zarządzasz?</h3>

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