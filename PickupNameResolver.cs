using RoR2;
using UnityEngine;

public static class PickupNameResolver
{
    public static string GetName(PickupIndex pickupIndex)
    {
        PickupDef pickupDef = PickupCatalog.GetPickupDef(pickupIndex);
        if (pickupDef == null) return "unknown";

        if (pickupDef.itemIndex != ItemIndex.None)
        {
            ItemDef itemDef = ItemCatalog.GetItemDef(pickupDef.itemIndex);
            if (itemDef != null && !string.IsNullOrEmpty(itemDef.nameToken))
            {
                return Language.GetString(itemDef.nameToken);
            }
        }
        else if (pickupDef.equipmentIndex != EquipmentIndex.None)
        {
            EquipmentDef equipDef = EquipmentCatalog.GetEquipmentDef(pickupDef.equipmentIndex);
            if (equipDef != null && !string.IsNullOrEmpty(equipDef.nameToken))
            {
                return Language.GetString(equipDef.nameToken);
            }
        }

        return "unknown";
    }
}