# FMOD and Custom Audio

This is a tutorial on adding custom sounds to Subnautica that integrate seamlessly with FMOD systems.

## What is FMOD?

[FMOD](https://www.fmod.com/) is the third-party sound engine used by Subnautica. The specific version used by
Subnautica
is [FMOD for Unity](https://www.fmod.com/unity), also known as FMODUnity.

### FMOD Studio
The developers of Subnautica used a program called [FMOD Studio](https://www.fmod.com/download#fmodstudio), which is software specifically designed to add sounds to games with a plethora of additional features for mixing and effects. The game was created using FMOD Studio 2.01.15 for both Subnautica and Below Zero.

Since this guide was originally written, FMOD Studio has become freely accessible and can be used by modders to add custom sound events to the game. This guide primarily documents the FMOD utilities provided by Nautilus, which are convenient workarounds that require no external software, but they do not register events in the same way.

![Screenshot of the FMOD Studio UI with several folders of events](../images/tutorials/fmod-studio-ui.png)
A screenshot of an FMOD Studio project for a Subnautica mod.

## Can I Use Unity Audio?

While yes, Unity audio (AudioSources, AudioClips, etc.) does function in Subnautica
thanks to the BepInEx pack that we use, it has various problems:

- It is not affected by the volume slider.
- Any effects, such as muffling and reverb, are not supported.
- These sounds continue to play while the game is paused.
- In some cases users report hearing a terrible ear-piercing, screeching sound.
- It may send audio to the wrong output device.
- Unity audio cannot directly be used in *any* of the game's sound systems.
- Not all users use the same BepInEx fork, meaning it will not work for everyone.

There is, however, no difficulty with converting an AudioClip to an FMOD Event.

> [!WARNING]
> While converting AudioClips to FMOD Events is an established practice in many mods, it is not very efficient. This process involves storing the raw audio data loosely in memory which does not allow for streaming and other optimizations. This is a major reason behind long load times and excessive memory usage in large content mods.

## Important Concepts

### Sounds

**FMOD documentation**: https://fmod.com/docs/2.01/api/core-api-sound.html.

A `Sound` in FMOD is a struct which essentially points to byte data of an audio clip. Sounds also have a `MODE`, as
explained below. Sounds are necessary to create events.

To create a Sound, see [AudioUtils.CreateSound](https://subnauticamodding.github.io/Nautilus/api/Nautilus.Utility.AudioUtils.html#Nautilus_Utility_AudioUtils_CreateSound_UnityEngine_AudioClip_FMOD_MODE_) and similar methods in the
same class. In Nautilus, you can create a Sound from a Unity AudioClip (with an Asset Bundle) or a raw sound file.

You cannot (or at least generally should not) directly play a Sound. Instead, register the sound as an Event.

### Events

**FMOD documentation**: [EventDescription](https://fmod.com/docs/2.01/api/studio-api-eventdescription.html) | [EventInstance](https://fmod.com/docs/2.01/api/studio-api-eventinstance.html).

Events are essential to playing audio in-game. According to the [FMOD Studio API Guide](https://fmod.com/docs/2.01/api/studio-guide.html#playing-events):

> An event is an instanceable unit of sound content that can be triggered, controlled and stopped from game code. Everything that produces a sound in a game should have a corresponding event

Events can contain one sound or multiple random sounds. Each event is assigned to a bus, and they can have various effects applied.

Every FMOD Event has a path and an ID. In custom sounds these are interchangeable. The path/ID is required to play the
sound. Here is an example of a path: `event:/bz/creature/glow_whale/call`. Paths do not necessarily have to follow this format to be playable.

To directly register a sound (or multiple) as an event, use the methods in
the [CustomSoundHandler](xref:Nautilus.Handlers.CustomSoundHandler).

### FMODAssets

This is a concept created by Unknown Worlds, rather than a core part of FMOD (it could also have possibly originated from a Unity plugin). An `FMODAsset` is a type of
[ScriptableObject](https://docs.unity3d.com/6000.1/Documentation/Manual/class-ScriptableObject.html)
that holds fields for an event's `path` and `id`. These are used by the vast majority of the game's sound systems.
In many cases, the game's system only uses the path, but it's a good practice to set both values (for custom sounds, the path and ID are often interchangeable).

![An FMODAsset ScriptableObject in the Unity Editor where the asset name is garry underscore idle and path field is event colon slash creature slash garry slash idle and id field is open curly bracket 8fe12e63 dash 374e dash 469a dash 8416 dash 19eb187b7fe9 close curly bracket](../images/tutorials/fmod-asset-example-garry-idle.png)

To quickly create an FMOD Asset, you can call
[AudioUtils.GetFmodAsset](https://subnauticamodding.github.io/Nautilus/api/Nautilus.Utility.AudioUtils.html#Nautilus_Utility_AudioUtils_GetFmodAsset_System_String_System_String_),
store the result, and use it as needed.
It is recommended that you cache FmodAssets to avoid creating instances that remain in memory indefinitely.

- **List of FMOD Events for Subnautica**: [SN1-FMODEvents.txt](https://github.com/SubnauticaModding/Nautilus/blob/master/Nautilus/Documentation/resources/SN1-FMODEvents.txt)

- **List of FMOD Events for Below Zero**: [BZ-FMODEvents.txt](https://github.com/SubnauticaModding/Nautilus/blob/master/Nautilus/Documentation/resources/BZ-FMODEvents.txt)

#### Common ways to play FMOD Assets:

1. Assigning it to the `asset` field on the following built-in components (use the `SetAsset()` method at runtime):
    - `FMOD_CustomEmitter`
    - `FMOD_CustomLoopingEmitter`
2. Setting the `path` field on the `FMOD_StudioEventEmitter` component.
3. Using `FMODUWE.PlayOneShot(asset, position)`, or `global::Utils.PlayFMODAsset(asset, position)`
    - Always provide a position when possible.

### Buses

**FMOD documentation**: https://fmod.com/docs/2.01/api/studio-api-bus.html

In FMOD, buses or "mixer buses" are used to organize sounds into categories, primarily for volume control and special effects. For
example, many buses can be affected by various aspects of the game, such as when the player is inside a base or swimming underwater.
This is how muffling effects are controlled.

Every sound event must be assigned a valid bus. You can find a complete list of bus 
paths for Subnautica [here](https://github.com/SubnauticaModding/Nautilus/blob/master/Nautilus/Documentation/resources/SN1-FMODBuses.txt), and a list for Below Zero [here](https://github.com/SubnauticaModding/Nautilus/blob/master/Nautilus/Documentation/resources/BZ-FMODBuses.txt).

### Modes

**FMOD documentation**: https://fmod.com/docs/2.01/api/core-api-common.html#fmod_mode
> Sound description bitfields, bitwise OR them together for loading and describing sounds.

Sounds can have various 'modes' applied to them. At least some must be applied for any sound to work properly. This
is especially important for the distinction between directional (3D) and non-directional (2D) audio.

#### Recommended modes:

- For common 3D sounds: [AudioUtils.StandardSoundModes_3D](xref:Nautilus.Utility.AudioUtils.StandardSoundModes_3D):
  `MODE._3D | MODE.ACCURATETIME | MODE._3D_LINEARSQUAREROLLOFF`
- For common 2D sounds: [AudioUtils.StandardSoundModes_2D](xref:Nautilus.Utility.AudioUtils.StandardSoundModes_2D):
  `MODE._2D | MODE.ACCURATETIME`
- For streamed 2D sounds: [AudioUtils.StandardSoundModes_Stream](xref:Nautilus.Utility.AudioUtils.StandardSoundModes_Stream):
  `MODE._2D | MODE.ACCURATETIME | MODE.CREATESTREAM` (e.g. music or ambience)

## The FModSoundBuilder

The [FModSoundBuilder](xref:Nautilus.FMod.FModSoundBuilder) is a helpful builder class that simplifies the registration
of audio in mods.

### Step 1: Define the audio source

The FModSoundBuilder requires a 'CustomSoundSource' to function properly. The two implementations of this in Nautilus
that you can use are the `AssetBundleSoundSource`, which takes in a loaded AssetBundle (so that you load clips by their
clip name), and the `ModFolderSoundSource`, which loads clips directly from a folder within your mod folder. Keep in
mind that the folder should be devoid of any other unrelated files if you choose to use that option.

Example 1 (AssetBundleSoundSource):

```csharp
// Load the asset bundle (keep in mind, you should cache the AssetBundle in an actual project, and never load one twice)
AssetBundle bundle = AssetBundleLoadingUtils.LoadFromAssetsFolder(Assembly, "assetbundlename");
// Tell the system to load clips from the given asset bundle by their name
CustomSoundSourceBase soundSource = new AssetBundleSoundSource(bundle);
```

Example 2 (ModFolderSoundSource)

```csharp
// Tell the system to load clips from a folder called "SoundsFolder", which is directly inside your mod folder
CustomSoundSourceBase soundSource = new ModFolderSoundSource("SoundsFolder");
```

### Step 2: Create the builder

```csharp
FModSoundBuilder builder = new FModSoundBuilder(soundSource);
```

### Step 3: Register events

> [!WARNING]
> Do not use any file extensions with the FModSoundBuilder class. Extensions should be excluded from any strings here.
> For example, it would be 'CreatureSound1', not 'CreatureSound1.mp3'.

Call the builder's `CreateNewEvent(id, bus)` method, passing in the ID/event path you want to register, and an existing
bus path.

Now, use the returned value to set any settings as necessary using the fluent syntax setup.
See [IFModSoundBuilder](xref:Nautilus.FMod.Interfaces.IFModSoundBuilder) for a list of possible functions.

Be sure to always call the `Register` method on the builder when you are done with a sound.

Examples:

```csharp
// Registers a generic underwater sound
builder.CreateNewEvent("EpicExplosionSound", Nautilus.Utility.AudioUtils.BusPaths.UnderwaterAmbient)
    .SetMode3D(3, 70) // Distance falloff starts at 3 meters, and it cannot be heard beyond 70 meters.
    .SetSound("ExplosionSound") // This could load ExplosionSound.mp3, ExplosionSound.wav, or an AssetBundle clip with the name, depending on the source and setup.
    .Register(); // Never forget to register your audio.

// Registers a 2D user interface sound
builder.CreateNewEvent("NewButtonSound", "bus:/master/SFX_for_pause/PDA_pause/all/SFX")
    .SetMode2D()
    .SetSounds(true, "NewButtonSound1", "NewButtonSound2") // This loads two sounds. The one that plays each time is random.
    .Register();

// Registers a creature sound
builder.CreateNewEvent("NewCreatureSound", "bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures")
    .SetMode3D(1, 20) // Distance falloff starts at 1 meter, and it cannot be heard beyond 20 meters.
    .SetSounds(true, s => s.StartsWith("CreatureSound")) // Loads all files that start with "CreatureSound", such as "CreatureSound1", "CreatureSound2", etc.
    .Register();

// Registers custom music
builder.CreateNewEvent("EpicBiomeMusic", AudioUtils.BusPaths.Music)
    .SetModeMusic() // Sets the mode to be 2D and optimized for music.
    .SetFadeDuration(2) // The music will take 2 seconds to fade out if stopped while playing.
    .SetSounds(true, "BiomeTrack1", "BiomeTrack2", "BiomeTrack3") // The music will play one of these tracks at random.
    .Register();
```

If you wanted to, you could now play one of those sounds like this:

```csharp
FMODUWE.PlayOneShot(Nautilus.Utility.AudioUtils.GetFmodAsset("NewCreatureSound"), Player.main.transform.position);
```