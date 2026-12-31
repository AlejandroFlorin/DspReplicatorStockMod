using System;
using System.Collections.Generic;
using HarmonyLib;

namespace ReplicatorStock
{
    [HarmonyPatch]
    internal static class Patches
    {
        private static bool _failed;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(UIReplicatorWindow), "_OnUpdate")]
        private static void AfterReplicatorUpdate(RecipeProto ___selectedRecipe, List<UIButton> ___treeDownList,
            Dictionary<int, int> ___multipliers, MechaForge ___mechaForge)
        {
            if (_failed || ___selectedRecipe == null || ___mechaForge == null) return;
            try
            {
                int batches = ___multipliers.TryGetValue(___selectedRecipe.ID, out int chosen) ? chosen : 1;
                StockLabels.Update(___selectedRecipe, batches, ___treeDownList, ___mechaForge);
            }
            catch (Exception e)
            {
                _failed = true; // log once and leave the game's own window working
                Plugin.Log.LogError(e);
            }
        }
    }
}
