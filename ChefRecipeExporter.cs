using BepInEx;
using RoR2;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;
using System;
using HarmonyLib; // for 0Harmony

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
        // Start polling coroutine
        StartCoroutine(PollForRecipes());
    }

    private IEnumerator PollForRecipes()
    {
        FieldInfo allRecipesField = typeof(CraftableCatalog)
            .GetField("allRecipes", BindingFlags.NonPublic | BindingFlags.Static);

        List<CraftableCatalog.RecipeEntry> allRecipes = null;

        // Poll until allRecipes is populated
        while (allRecipes == null || allRecipes.Count == 0)
        {
            allRecipes = allRecipesField?.GetValue(null) as List<CraftableCatalog.RecipeEntry>;
            if (allRecipes == null || allRecipes.Count == 0)
            {
                yield return null; // wait one frame
            }
        }

        // Now that allRecipes is ready, dump them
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
            var recipeExport = new RecipeExport
            {
                result = new RecipeResult
                {
                    name = PickupNameResolver.GetName(recipeEntry.result),
                    amount = recipeEntry.amountToDrop
                },
                inputs = new List<RecipeInputSlot>()
            };

            foreach (var slot in recipeEntry.possibleIngredients)
            {
                var inputSlot = new RecipeInputSlot
                {
                    slot = slot.slotIndex,
                    options = new List<string>()
                };

                foreach (var pickup in slot.pickups)
                {
                    inputSlot.options.Add(PickupNameResolver.GetName(pickup));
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