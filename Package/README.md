# Replicator Stock

The replicator shows how many of each ingredient a recipe needs. Replicator Stock adds how many you're carrying, so you can see at a glance whether parts will have to be made first.

![Recipe diagram with the number carried under each ingredient](https://raw.githubusercontent.com/AlejandroFlorin/DspReplicatorStockMod/main/Package/images/replicator.jpg)

## What the colors mean

- **White:** you're carrying enough of this ingredient.
- **Orange:** you're not, so the replicator would have to make the rest first.
- **Red icon:** the game's own marking, unchanged. You don't have enough and can't make the rest by hand.

The label color follows the batch multiplier: if a recipe needs 2 and you have 5, the label is white at 1x and orange at 3x.

## Good to know

- Only your main inventory is counted, not logistics delivery slots.
- If two ingredients share a raw material, making one can use up some of the other. In that case a white label can be too optimistic.
- The mod only changes what is displayed. It stores nothing in your save, and you can remove it at any time.
- There are no settings. The word "Have" is in English for now.
- **BUG_UIFix** puts its own count in the same place. If you use both, turn off its `ReplicatorInventoryCounts` setting.

## Feedback

Found a bug? Open an issue on [GitHub](https://github.com/AlejandroFlorin/DspReplicatorStockMod/issues). Please include the `LogOutput.log` file from your profile's `BepInEx` folder, and mention which other mods you use.
