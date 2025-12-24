using BepInEx;
using RoR2;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using System;

[BepInPlugin("com.valence.chefrecorded", "Chef Recipe Exporter", "1.0.0")]
public class ChefRecipeExporter : BaseUnityPlugin
{
    private void Awake()
    {
        RoR2Application.onLoadFinished += OnLoadFinished;
    }

    private void OnDestroy()
    {
        RoR2Application.onLoadFinished -= OnLoadFinished;
    }

    private void OnLoadFinished()
    {
        StartCoroutine(PollForRecipes());
    }

    private IEnumerator PollForRecipes()
    {
        FieldInfo allRecipesField = typeof(CraftableCatalog)
            .GetField("allRecipes", BindingFlags.NonPublic | BindingFlags.Static);

        List<CraftableCatalog.RecipeEntry> allRecipes = null;

        while (allRecipes == null || allRecipes.Count == 0)
        {
            allRecipes = allRecipesField?.GetValue(null) as List<CraftableCatalog.RecipeEntry>;
            yield return null;
        }

        DumpRecipes(allRecipes);
    }

    private void DumpRecipes(List<CraftableCatalog.RecipeEntry> allRecipes)
    {
        var exported = new RecipeExportRoot
        {
            recipes = new List<RecipeExport>()
        };

        foreach (var recipeEntry in allRecipes)
        {
            var resultPickup = PickupCatalog.GetPickupDef(recipeEntry.result);

            var recipeExport = new RecipeExport
            {
                result = new RecipeResult
                {
                    name = PickupNameResolver.GetDisplayName(resultPickup),
                    amount = recipeEntry.amountToDrop,
                    type = PickupNameResolver.GetType(resultPickup),
                    rarity = PickupNameResolver.GetRarity(resultPickup)
                },
                inputs = new List<RecipeInputSlot>()
            };

            foreach (var slot in recipeEntry.possibleIngredients)
            {
                var inputSlot = new RecipeInputSlot
                {
                    options = new List<RecipeInput>()
                };

                foreach (var pickup in slot.pickups)
                {
                    var pickupDef = PickupCatalog.GetPickupDef(pickup);
                    inputSlot.options.Add(new RecipeInput
                    {
                        name = PickupNameResolver.GetDisplayName(pickupDef),
                        type = PickupNameResolver.GetType(pickupDef),
                        rarity = PickupNameResolver.GetRarity(pickupDef)
                    });
                }

                recipeExport.inputs.Add(inputSlot);
            }

            exported.recipes.Add(recipeExport);
        }

        WriteJson(exported);
    }

    private void WriteJson(RecipeExportRoot data)
    {
        string json = UnityEngine.JsonUtility.ToJson(data, true);

        string downloadsPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
            "Downloads",
            "ChefRecipes.json"
        );

        File.WriteAllText(downloadsPath, json);
        Logger.LogInfo($"Chef recipes exported to {downloadsPath}");
    }
}
