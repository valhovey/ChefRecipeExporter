using RoR2;

public static class PickupNameResolver
{
    public static string GetDisplayName(PickupDef pickupDef)
    {
        if (pickupDef == null) return "unknown";

        if (pickupDef.itemIndex != ItemIndex.None)
        {
            var itemDef = ItemCatalog.GetItemDef(pickupDef.itemIndex);
            if (itemDef != null) return Language.GetString(itemDef.nameToken);
        }
        else if (pickupDef.equipmentIndex != EquipmentIndex.None)
        {
            var equipDef = EquipmentCatalog.GetEquipmentDef(pickupDef.equipmentIndex);
            if (equipDef != null) return Language.GetString(equipDef.nameToken);
        }

        return "unknown";
    }

    public static string GetType(PickupDef pickupDef)
    {
        if (pickupDef.itemIndex != ItemIndex.None) return "item";
        if (pickupDef.equipmentIndex != EquipmentIndex.None) return "equipment";
        return "unknown";
    }

    public static string GetRarity(PickupDef pickupDef)
    {
        if (pickupDef.itemIndex != ItemIndex.None)
        {
            var itemDef = ItemCatalog.GetItemDef(pickupDef.itemIndex);
            if (itemDef != null)
            {
                switch (itemDef.tier)
                {
                    case ItemTier.Tier1: return "common";
                    case ItemTier.Tier2: return "uncommon";
                    case ItemTier.Tier3: return "rare";
                    case ItemTier.Lunar: return "lunar";
                    case ItemTier.Boss: return "boss";
                }
            }
        }
        else if (pickupDef.equipmentIndex != EquipmentIndex.None)
        {
            var equipDef = EquipmentCatalog.GetEquipmentDef(pickupDef.equipmentIndex);
            if (equipDef != null)
            {
                return equipDef.isLunar ? "lunar" : "equipment";
            }
        }

        return "unknown";
    }
}
