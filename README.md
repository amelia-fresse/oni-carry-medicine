# Personal Medkit

An Oxygen Not Included mod: Duplicants carry a small personal stash of medicine, take it on the
spot when they need it, and refill it from colony stocks during Downtime.

No more walking back across the asteroid with food poisoning to find a Curative Tablet, and crews
on another planetoid (Spaced Out) can bring their own Rad Pills.

## How it works

- **Carrying.** Each Duplicant has a private medkit. Other Duplicants never take from it and
  haulers ignore it.
- **Taking.** When a Duplicant needs a medicine they carry, they take it where they stand, with
  the same animation and effect as the base game. They no longer walk to medicine lying around
  the base when the same medicine is in their medkit.
- **Restocking.** During Downtime, a Duplicant whose medkit is below its targets fetches the
  missing medicine from the closest reachable stack, then gets back to relaxing. Eating and other
  personal needs come first. Restocking can be allowed at any time in the mod options.
- **Excess.** If a target is lowered, or a medicine is forbidden, the extra medicine is dropped at
  the next Downtime and hauled back to storage as usual.

### What can be carried

Only medicine Duplicants take by themselves:

| Medicine | Default | Taken when |
|---|---|---|
| Curative Tablet | 1 | the Duplicant has Food Poisoning |
| Allergy Medication | 1 | the Duplicant has an allergic reaction or a bite |
| Vitamin Chews | 0 | its effect is not active |
| Immuno Booster | 0 | its effect is not active |
| Rad Pills (Spaced Out) | 0 | its effect is not active |

Medical Packs and Serum Vials are given out at doctor stations, so they are not carried. Medicine
added by other mods is picked up automatically (default: 0).

Boosters are taken again as soon as their effect wears off, so a carried booster keeps its effect
up permanently and uses stock faster. That is why they default to 0.

### Configuring

- **Mod options** (main menu, Mods): default quantity of each medicine for every Duplicant,
  restock only during Downtime, show the medkit status line.
- **Per Duplicant:** select a Duplicant. The *Personal Medkit* panel at the top of the Errands
  tab shows what they carry, with `-`/`+` buttons to change each quantity (`*` marks a change
  from the default), *Use defaults*, and *Drop medkit*.
- **Consumables screen:** forbidding a medicine there also stops the Duplicant carrying it.

### Rockets, death, and saves

- **Rockets.** Duplicants keep their medkit in rocket interiors (Spaced Out) and when stored in a
  Command Capsule or a drop module, and restock from whatever world they are on.
- **Death.** A Duplicant who dies drops their medkit at the body.
- **Adding the mod** to an existing save is safe: everyone starts with an empty medkit.
- **Removing the mod** is safe, but **medicine still in medkits is lost**. Use *Drop medkit*
  on each Duplicant first if you want to keep it.

## Compatibility

- Works with the base game and all DLCs. Bionic Duplicants get a medkit too, and use whatever
  medicine the base game lets them take.
- [Better Rad Pill](https://github.com/amelia-fresse/betterradpill): carried Rad Pills follow its
  rad threshold.
- Other mods that add conditions to taking medicine via `TakeMedicineChore` preconditions are
  **not** consulted for carried medicine.

## Building

Requires the .NET SDK and the game installed. Then run:

```
dotnet build
```

The build merges PLib into `PersonalMedkit.dll` and deploys the mod to
`~/.config/unity3d/Klei/Oxygen Not Included/mods/Dev/PersonalMedkit` (Windows: `Documents\Klei\OxygenNotIncluded\mods\Dev`).
Override the paths with `-p:GameFolder=...` or `-p:ModsFolder=...`, or skip deployment with `-p:DeployMod=false`.

## License

MIT, see [LICENSE.txt](LICENSE.txt).
