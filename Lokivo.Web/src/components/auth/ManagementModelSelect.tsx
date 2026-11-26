import { SelectableCard } from "./SelectableCard";

type ManagementModelSelectProps = {
  managementModel: string;
  setManagementModel: (value: string) => void;
};

export function ManagementModelSelect({
  managementModel,
  setManagementModel,
}: ManagementModelSelectProps) {
  return (
    <div className="grid grid-cols-3 gap-3">
      <SelectableCard
        title="Własnymi"
        description="Moje nieruchomości"
        value="ownProperties"
        name="managementModel"
        variant="radio"
        selected={managementModel === "ownProperties"}
        onSelect={() => setManagementModel("ownProperties")}
      />

      <SelectableCard
        title="W imieniu właścicieli"
        description="Nieruchomości innych"
        value="onBehalfOfOwners"
        name="managementModel"
        variant="radio"
        selected={managementModel === "onBehalfOfOwners"}
        onSelect={() => setManagementModel("onBehalfOfOwners")}
      />

      <SelectableCard
        title="Oba warianty"
        description="Własne i w imieniu innych"
        value="mixed"
        name="managementModel"
        variant="radio"
        selected={managementModel === "mixed"}
        onSelect={() => setManagementModel("mixed")}
      />
    </div>
  );
}