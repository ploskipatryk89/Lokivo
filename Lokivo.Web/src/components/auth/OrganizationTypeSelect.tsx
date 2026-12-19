
import { SelectableCard } from "./SelectableCard"
import { UserRound, BuildingComplex } from "lucide-react"
import { useUiTexts } from "../../context/UiTextContext"

type OrganizationTypeProps = {
    organizationType: string;
    setOrganizationType: (value: string) => void;
}


export function OrganizationTypeSelect({
    organizationType, 
    setOrganizationType,
} : OrganizationTypeProps){

    const texts = useUiTexts();

    return(
  <div className="grid lg:grid-cols-2 grid-cols-1 gap-2">
        <SelectableCard
        title={texts["register.privateTitle"]}
        description={texts["register.privateDescription"]}
        icon={<UserRound size={24} />}
        value="private"
        name="organizationType"
        variant="icon"
        selected={organizationType === "private"}
        onSelect={() => setOrganizationType("private")}
        />
        
         <SelectableCard
        title={texts["register.companyTitle"]}
        description={texts["register.companyDescription"]}
        icon={<BuildingComplex size={24} />}
        value="company"
        name="organizationType"
        variant="icon"
        selected={organizationType === "company"}
        onSelect={() => setOrganizationType("company")}
        />
        
    </div>
    )
  
}