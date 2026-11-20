# Arc Framework for Persona 3 Reload

A framework for editing Arc assets (an asset with the data type `UArcAsset`) in Persona 3 Reload. This allows for editing of table entries for a given file within an Arc asset with built-in merging with other mods.

In P3R, `AF_FldBinaryData` in `Xrd777/Field/Data/DataAsset` and `Astrea/Field/Data/DataAsset` as well as `AF_ScheBinaryData` in `Schedule/Data/DataAsset` are editable with the framework.

## Usage

For reference, an example mod (`p3rpc.arcframework.test`) is available which provides usage examples that you can build off of for your own mod.

Include `p3rpc.arcframework` as a dependency for your Reloaded-II mod, then create a `ArcAsset` folder in your mod folder.
For each file that you want to edit, create a YAML file for it (e.g Create `CmmExistTable.yaml` if you want to edit `CmmExistTable.fbd`. A full list of available files are listed in [File List](#file-list)).

To edit an existing entry, create a mapping with the index of the entry you want to edit:

```yaml
5:
    # your fields
```

...then add child mappings named after the fields that you want to edit:

```yaml
5:
  ArcanaId: 6
  OkBitflag: "CMM_06LOVERS_____CMM_OK"
  PreOpenBitflag: "CMM_06LOVERS_____PRE_OPEN"
  NGPlusBitflag: "CMM_06LOVERS_____PLAY_NG"
  NPCBitflag: "CMM_06LOVERS_____NPC"
```

## File List

### AF_FldBinaryData
*(P3R/Content/[Xrd777 or Astrea]/Field/Data/DataAsset/AF_FldBinaryData)*
- `F101_NpcExistTable.fbd`
- `F102_NpcExistTable.fbd`
- `F103_NpcExistTable.fbd`
- `F104_NpcExistTable.fbd`
- `F105_NpcExistTable.fbd`
- `F106_NpcExistTable.fbd`
- `F107_NpcExistTable.fbd`
- `F122_NpcExistTable.fbd` (Astrea only)
- `F123_NpcExistTable.fbd` (Astrea only)
- `F401_NpcExistTable.fbd` (Astrea only)
- `NpcUnreadTable.fbd`
- `CmmExixtTable.fbd`
- `SpNpcDataTable_FUKABORI.fbd`
- `SpNpcDataTable_RYOSEIKATSU.fbd`
- `SpNpcDataTable_BENKYOUKAI.fbd`
- `FldShortcutIndivTable.fbd`
- `FldShortcutListTable.fbd`
- `FldKfevShortcutTable.fbd`
- `FldPlaceNameTable.fbd`

### AF_ScheBinaryData
*(P3R/Content/Xrd777/Schedule/Data/DataAsset/AF_ScheBinaryData)*$
- `ScheMorningEventTable.fbd`
- `ScheTeachingEventTable.fbd`