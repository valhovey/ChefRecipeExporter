using System;
using System.Collections.Generic;

[Serializable]
public class RecipeExportRoot
{
    public List<RecipeExport> recipes;
}

[Serializable]
public class RecipeExport
{
    public RecipeResult result;
    public List<RecipeInputSlot> inputs;
}

[Serializable]
public class RecipeResult
{
    public string name;
    public int amount;
    public string type;   // "item" or "equipment"
    public string rarity; // "common", "uncommon", etc.
}

[Serializable]
public class RecipeInputSlot
{
    public List<RecipeInput> options;
}

[Serializable]
public class RecipeInput
{
    public string name;
    public string type;
    public string rarity;
}
