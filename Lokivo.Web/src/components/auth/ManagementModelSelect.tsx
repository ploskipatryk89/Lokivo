import { SelectableCard } from "./SelectableCard";
import { useUiTexts } from "../../context/UiTextContext";
type ManagementModelSelectProps = {
  managementModel: string;
  setManagementModel: (value: string) => void;
};

export function ManagementModelSelect({
  managementModel,
  setManagementModel,
}: ManagementModelSelectProps) {

  const texts = useUiTexts();
  return (
    <div className="grid grid-cols-3 gap-3">
      <SelectableCard
        title={texts["register.ownProperties"]}
        description={texts["register.ownPropertiesDescription"]}
        value="ownProperties"
        name="managementModel"
        variant="radio"
        selected={managementModel === "ownProperties"}
        onSelect={() => setManagementModel("ownProperties")}
      />

      <SelectableCard
        title={texts["register.onBehalfOfOwners"]}
        description={texts["register.onBehalfOfOwnersDescription"]}
        value="onBehalfOfOwners"
        name="managementModel"
        variant="radio"
        selected={managementModel === "onBehalfOfOwners"}
        onSelect={() => setManagementModel("onBehalfOfOwners")}
      />

      <SelectableCard
        title={texts["register.mixed"]}
        description={texts["register.mixedDescription"]}
        value="mixed"
        name="managementModel"
        variant="radio"
        selected={managementModel === "mixed"}
        onSelect={() => setManagementModel("mixed")}
      />
    </div>
  );
}