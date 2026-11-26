using System;
using System.Collections.Generic;
using System.Text;

namespace Lokivo.Domain.Enums
{
    public enum ManagementModel
    {
        OwnProperties = 1, //zarzadzanie wlasnymi mieszkaniami
        OnBehalfOfOwners = 2, // zarzadzanie w imieniu wlascicieli
        Mixed = 3 // oba warianty
    }
}
