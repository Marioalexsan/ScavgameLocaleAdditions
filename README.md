# ScavgameLocaleAdditions

A BepInEx 5 mod that aims to impove the quality of translations for Casualties: Unknown.

# Installation

- Install the latest release of BepInEx 5 from https://github.com/BepInEx/BepInEx/releases into the game's folder
- Download the latest release of the mod into the game's folder
- Drag and drop the mod's BepInEx folder into the game folder to add the mod files

# Features

## Image translations through replacements

You can replace certain images by specifying the path to them relative to the `CasualtiesUnknown_Data/Lang` folder in
specific translation keys from the `other` section of the locale file.

The following images are replaceable:
- Last stand sequence frames:
  - `texreplacement-laststand1`
  - `texreplacement-laststand2`
  - `texreplacement-laststand3`
- Main game logo
  - `texreplacement-logonew`

This can be used to provide a localized version of those textures.

An example usage looks like this:
```json
{
  "name": "ro-RO.json",
  "other": {
    "texreplacement-logonew": "ro-images/logonew.png"
  }
}
```

## Specific limb condition translations

Additional translation keys are available that can be used for limb + condition combinations for character barks.
This can be useful for languages where the differing gender and case of the limb texts makes it difficult to provide a 
good translation when accounting for all possible combinations. This way, you can specify the exact text to use for each
limb.

You can combine a "limb" prefix with a "condition" suffix. The following options are available:
- For conditions, use one of the following:
 - `muscle` corresonds to the game's `limbmuscle`, i.e. barks about low muscle health
 - `infected` corresponds to the game's `limbinfected`, i.e. barks about limb infections
 - `skin` corresponds to the game's `limbskin`, i.e. barks about low skin health
 - `pain` corresponds to the game's `pain`, i.e. barks about limb pain
- For limbs, you can use a specific limb identifier, or you can use a group specified in the parentesis:
  - `head` - the head
  - `torso` or `uptorso` - the thorax
  - `abdomen` or `downtorso` - the abdomen
  - `arm` - covers all of:
    - `uparm` - covers both of: 
      - `uparmf` - upper right arm
      - `uparmb` - upper left arm
    - `downarm` - both of: 
      - `downarmf` - right forearm
      - `downarmb` - left forearm
  - `hand` - covers both of:
    - `handf` - Right hand
    - `handb` - Left hand
  - `leg` - covers all of:
    - `thigh` - covers both of:
      - `thighf` - Right thigh
      - `thighb` - Left thigh
    - `crus` - covers both of:
      - `crusf` - Right crus
      - `crusb` - Left crus
  - `foot` - covers both of:
    - `footf` - Right foot
    - `footb` - Left foot

For example, a minimal setup for translating infections for specific limbs would consist of the following keys:
- `headinfected`
- `torsoinfected`
- `abdomeninfected`
- `arminfected` (covers all arm parts)
- `handinfected` (covers both hands)
- `leginfected` (covers all leg parts)
- `footinfected` (covers both feet)

You will have to repeat this setup in a similar way for the other 3 conditions.

If both the original keys and the limb specific keys are present, the mod will use the limb specific ones instead.
The custom keys ideally still need to match the original keys in terms of text and context.

An example usage looks like this:
```json
{
  "name": "de-DE.json",
  "character": [
    {
      "handmuscle": [
        "Ich kann meine Hand nicht bewegen!",
        "Meine Hand tut weh...",
        "Ich glaube meine Hand ist verletzt.",
        "Ich brauche eine Untersuchung.",
        "Ich glaube ich habe meine Hand ordentlich mitgenommen.",
        "Meine Hand ist so wund...",
        "Meine Hand ist im Eimer.",
        "Ich hab meine Hand mies verletzt.",
        "Soll sich meine Hand so anfühlen?",
        "Irgendwas stimmt mit meiner Hand nicht...",
        "Ough! Meine Hand fühlt sich komisch an!",
        "Meine Hand fühlt sich merkwürdig an.",
        "Meine Hand funktioniert nicht."
      ]
    }
  ]
}
```
