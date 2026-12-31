# Replicator Stock

A mod for Dyson Sphere Program. The replicator's recipe diagram shows how many of each ingredient a recipe needs. This mod adds how many you are carrying, so you can tell whether the replicator will have to make parts first.

- **White "Have" count:** you carry enough for the number of batches you've chosen.
- **Orange "Have" count:** you don't, so the replicator would have to make the rest first.
- The game's own red marking still means you can't get the ingredient at all.

It only changes what is displayed and stores nothing in your save.

## Building

```
dotnet build -c Release -p:ProfileDir="C:\path\to\your\r2modman\profile"
```

This also copies the mod into that profile. Add `-p:Deploy=false` to build without copying. Close the game first, because it locks the file.

## License

[MIT](LICENSE)
