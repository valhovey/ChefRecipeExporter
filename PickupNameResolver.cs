using RoR2;
using UnityEngine;
using System;

public static class PickupNameResolver
{
    public static string GetName(PickupIndex pickupIndex)
    {
        PickupDef pickupDef = PickupCatalog.GetPickupDef(pickupIndex);
        if (pickupDef == null)
            return "unknown";

        if (pickupDef.itemIndex != ItemIndex.None)
        {
            ItemDef itemDef = ItemCatalog.GetItemDef(pickupDef.itemIndex);
            return itemDef != null ? itemDef.name : "unknown";
        }

        if (pickupDef.equipmentIndex != EquipmentIndex.None)
        {
            EquipmentDef equipDef = EquipmentCatalog.GetEquipmentDef(pickupDef.equipmentIndex);
            return equipDef != null ? equipDef.name : "unknown";
        }

        return "unknown";
    }
}