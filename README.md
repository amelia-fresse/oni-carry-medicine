# Personal Medkit

An Oxygen Not Included mod: Duplicants carry a small personal stash of medicine, take it on the
spot when they need it, and refill it from colony stocks during Downtime.

No more walking back across the asteroid with food poisoning to find a Curative Tablet, and crews
on another planetoid (Spaced Out) can bring their own Rad Pills.

> **Status: early version, not yet tested in game.** It builds against U60 (build 766861) and
> follows the game's own code paths, but please back up your save and report problems.

## How it works

- **Carrying.** Each Duplicant has a private medkit. Other Duplicants never take from it and
  haulers ignore it.
- **Taking.** When a Duplicant needs a medicine they carry, they take it where they stand, with
  the same animation and effect as the base game. They no longer walk to medicine lying around
  the base when the same medicine is in their medkit.
- **Restocking.** During Downtime, a Duplicant whose medkit is below its targets fetches the
  missing medicine from the closest reachable stack, then gets back to relaxing. Eating and other
  personal needs come first. Restocking can be allowed at any time, per Duplicant.
- **Excess.** If a target is lowered, or a medicine is forbidden, the extra medicine is dropped at
  the next Downtime and hauled back to storage as usual.

### What can be carried

Only medicine Duplicants take by themselves. Nothing is carried until you set a quantity on the
Consumables screen:

| Medicine | Taken when |
|---|---|
| Curative Tablet | the Duplicant has Food Poisoning |
| Allergy Medication | the Duplicant has an allergic reaction or a bite |
| Vitamin Chews | its effect is not active |
| Immuno Booster | its effect is not active |
| Rad Pills (Spaced Out) | its effect is not active |

Medical Packs and Serum Vials are given out at doctor stations, so they are not carried. Medicine
added by other mods is picked up automatically.

Boosters are taken again as soon as their effect wears off, so a carried booster keeps its effect
up permanently and uses stock faster.

### Configuring

Everything is set in game, on the **Consumables screen**, next to the base game's permission
checkboxes. Settings are saved with each save file. The mod has no options window.

- **Kit columns:** one per medicine, after the base game's columns (scroll right if needed). Each
  cell shows how many units that Duplicant carries. **Left-click** adds one, **right-click**
  removes one (0 to 10).
- **Downtime column** (Downtime icon): checked means the Duplicant restocks only during Downtime;
  unchecked means they restock whenever their medkit runs short.
- Like the base game's columns:
  - the **header** cell changes every Duplicant at once;
  - the **Default** row sets what newly printed Duplicants start with;
  - each other row is one Duplicant.
- Forbidding a medicine with the base game's checkbox also stops the Duplicant carrying it.

### Rockets, death, and saves

These follow the game's own mechanisms and are designed to work this way:

- **Rockets.** Duplicants keep their medkit in rocket interiors (Spaced Out) and when stored in a
  Command Capsule or a drop module, and restock from whatever world they are on.
- **Death.** A Duplicant who dies drops their medkit at the body.
- **Adding the mod** to an existing save: nothing changes until you set quantities on the
  Consumables screen (the Default row and every existing Duplicant start at 0).
- **Removing the mod:** the save loads without the medkits, so **medicine still in medkits is
  lost**. To keep it, first right-click each Kit header down to 0. Duplicants drop their medkit at
  their next Downtime (or at once for those not restricted to Downtime); save after that.

## Compatibility

- Meant for the base game and all DLCs. Bionic Duplicants get a medkit too, and use whatever
  medicine the base game lets them take.
- [Better Rad Pill](https://github.com/amelia-fresse/oni-better-rad-pill): carried Rad Pills follow its
  rad threshold.
- Other mods that add conditions to taking medicine via `TakeMedicineChore` preconditions are
  **not** consulted for carried medicine.

## My other mods

- [Better Rad Pill](https://steamcommunity.com/sharedfiles/filedetails/?id=2972282656)
  ([source](https://github.com/amelia-fresse/oni-better-rad-pill)): Duplicants only take a Rad Pill
  once their radiation reaches a threshold you set in the Radiation Overlay, and swallow it faster.
  It pairs nicely with this mod: carried Rad Pills are kept until they are actually needed.

## Testing checklist

1. The game starts with the mod enabled, and `Player.log` shows no `[PersonalMedkit]` or Harmony errors.
2. A Duplicant with food poisoning and a Curative Tablet in their medkit takes exactly one, where they stand.
3. Restocking happens only during Downtime and stops at the target quantity.
4. Saving and reloading keeps medkits on standard and bionic Duplicants, and bionic batteries and oxygen tanks are untouched.
5. On the Consumables screen, the Kit and Downtime columns show and are reachable, left- and
   right-click change the values, and right-click does not close the screen. The header changes
   everyone, and the Default row applies to a newly printed Duplicant.
6. A Duplicant who dies drops their medkit; a save loads after removing the mod.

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
