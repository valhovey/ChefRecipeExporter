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
}

[Serializable]
public class RecipeInputSlot
{
    public int slot;
    public List<string> options;
}