using System.Collections.Generic;

namespace OFHMS.Api
{
    /// <summary>Whitelist of stored procedures API endpoints may execute.</summary>
    public static class SpCatalog
    {
        private static readonly HashSet<string> Allowed = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase)
        {
            "spAcmstCombo",
            "spUsersLogin",
            "spUsersAuthenticate",
            "spYmodlList",
            "spYfeatList",
            "spYsttsCombo",
            "spDepttCombo",
            "spCustmCombo",
            "spItemsCombo",
            "spCstcnCombo",
            "spDepttGrid",
            "spDepttAdd",
            "spDepttEdit",
            "spDepttDelete",
            "spAcchdGrid",
            "spAcchdAdd",
            "spAcchdEdit",
            "spAcchdDelete",
            "spAcchdCombo",
            "spUsersGrid",
            "spUsersAdd",
            "spUsersEdit",
            "spUsersDelete",
            "spUsprvGrid",
            "spUsprvAdd",
            "spUsprvDelete",
            "spYobjtCombo",
            "spYoprnCombo",
            "spDashboard",
            // Master-detail documents (Quotation / DeliveryChallan / Invoice / PurchaseOrder)
            "spQuotnGrid", "spQuotnAdd", "spQuotnEdit", "spQuotnDelete",
            "spQitemGrid", "spQitemAdd", "spQitemDelete",
            "spDchlnGrid", "spDchlnAdd", "spDchlnEdit", "spDchlnDelete",
            "spDitemGrid", "spDitemAdd", "spDitemDelete",
            "spInvceGrid", "spInvceAdd",
            "spIitemGrid", "spIitemAdd", "spIitemDelete",
            "spPordrGrid", "spPordrAdd", "spPordrEdit", "spPordrDelete",
            "spPitemGrid", "spPitemAdd", "spPitemDelete",
            // Document combos
            "spPordrCombo", "spQuotnCombo", "spDchlnCombo", "spVctypInvtyCombo"
        };

        public static bool IsAllowed(string spName)
        {
            return !string.IsNullOrEmpty(spName) && Allowed.Contains(spName);
        }
    }
}
