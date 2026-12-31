using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ReplicatorStock
{
    /// <summary>The "Have 12" labels under the ingredient icons.</summary>
    internal static class StockLabels
    {
        private const string LabelName = "replicator-stock-label";
        private const int NeededText = 2; // the game's own count is the target of this button transition

        private static readonly Color Enough = new Color(1f, 1f, 1f, 0.75f);
        private static readonly Color Short = new Color(1f, 0.65f, 0.2f, 1f);

        internal static void Update(RecipeProto recipe, int batches, List<UIButton> buttons, MechaForge forge)
        {
            int shown = Math.Min(recipe.Items.Length, buttons.Count);
            for (int i = 0; i < shown; i++)
            {
                int itemId = recipe.Items[i];
                int have = forge.player.package.GetItemCount(itemId);
                // The replicator also uses items left over from queued work before it makes more.
                int usable = have + Math.Max(0, forge.extraItems.GetCount(itemId));
                // Fractionator recipes list a ratio, not an amount to collect.
                bool enough = recipe.Type == ERecipeType.Fractionate || usable >= recipe.ItemCounts[i] * batches;

                Text label = GetLabel(buttons[i]);
                label.text = "Have " + have;
                label.color = enough ? Enough : Short;
            }
        }

        // Looked up by name, not cached: the game makes extra ingredient buttons by copying the first one,
        // and those copies already include our label.
        private static Text GetLabel(UIButton button)
        {
            Transform existing = button.transform.Find(LabelName);
            if (existing != null) return existing.GetComponent<Text>();

            var needed = (Text)button.transitions[NeededText].target;
            Text label = UnityEngine.Object.Instantiate(needed, button.transform);
            label.name = LabelName;
            label.material = null; // the game's text material makes bright text glow
            label.enabled = true; // the original is hidden for fractionator recipes
            label.raycastTarget = false;
            label.alignment = TextAnchor.UpperCenter;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;

            RectTransform rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, 5f); // the text has empty space above it, so tuck it up to the icon
            return label;
        }
    }
}
