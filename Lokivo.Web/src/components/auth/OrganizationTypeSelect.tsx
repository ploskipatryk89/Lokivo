
import { SelectableCard } from "./SelectableCard"
import { UserRound, BuildingComplex } from "lucide-react"


type OrganizationTypeProps = {
    organizationType: string;
    setOrganizationType: (value: string) => void;
}


export function OrganizationTypeSelect({
    organizationType, 
    setOrganizationType,
} : OrganizationTypeProps){

    

    return(
  <div className="grid lg:grid-cols-2 grid-cols-1 gap-2">
        <SelectableCard
        title="Osoba prywatna"
        description="Zarządzaj swoimi nieruchomościami"
        icon={<UserRound size={24} />}
        value="private"
        name="organizationType"
        variant="icon"
        selected={organizationType === "private"}
        onSelect={() => setOrganizationType("private")}
        />
        
         <SelectableCard
        title="Firma"
        description="Zarządzaj w ramach organizacji"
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