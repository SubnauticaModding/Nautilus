using System.Collections.Generic;
using BepInEx.Logging;
using HarmonyLib;
using mset;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;
using UWE;

namespace Nautilus.Patchers.HandlerPatches;

internal static class BiomePatcher
{
    private static readonly List<CustomBiomeData> CustomBiomes = new();
    private static readonly List<CustomBiomeSoundData> CustomBiomeSoundDatas = new();
    private static readonly SelfCheckingDictionary<Int3, string> BatchAtmosphereVolumeOverrides =
        new("BatchAtmosphereVolumePrefabOverrides");

    internal static void Patch(Harmony harmony)
    {
        harmony.PatchAll(typeof(BiomePatcher));
    }

    internal static void RegisterBiome(CustomBiomeData biome)
    {
        CustomBiomes.Add(biome);

        var manager = WaterBiomeManager.main;
        if (manager != null && !InMainMenu(manager))
        {
            AddBiomeToWaterBiomeManager(manager, biome);
        }
    }

    internal static void RegisterBiomeSoundData(CustomBiomeSoundData biomeSoundData)
    {
        CustomBiomeSoundDatas.Add(biomeSoundData);

        // Water ambience is the parent of all biome sounds. If it exists, we missed our chance to add it automatically, so add it now.
        if (Player.main == null)
            return;
        var waterAmbienceComponent = Player.main.GetComponentInChildren<WaterAmbience>();
        if (waterAmbienceComponent != null)
        {
            AddBiomeSoundEmitterToWaterAmbience(waterAmbienceComponent, biomeSoundData);
        }
    }

    internal static void SetBatchAtmosphereVolume(Int3 batch, string atmosphereVolumeClassId)
    {
        BatchAtmosphereVolumeOverrides[batch] = atmosphereVolumeClassId;
    }
    
    internal static void ResetBatchAtmosphereVolume(Int3 batch)
    {
        BatchAtmosphereVolumeOverrides.Remove(batch);
    }

    [HarmonyPatch(typeof(WaterBiomeManager), nameof(WaterBiomeManager.Start))]
    [HarmonyPostfix]
    internal static void WaterBiomeManagerStartPostfix(WaterBiomeManager __instance)
    {
        if (InMainMenu(__instance))
        {
            return;
        }
        
        foreach (var customBiome in CustomBiomes)
        {
            AddBiomeToWaterBiomeManager(__instance, customBiome);
        }
    }

    [HarmonyPatch(typeof(WaterAmbience), nameof(WaterAmbience.Start))]
    [HarmonyPostfix]
    internal static void WaterAmbienceStartPostfix(WaterAmbience __instance)
    {
        foreach (var soundData in CustomBiomeSoundDatas)
        {
            AddBiomeSoundEmitterToWaterAmbience(__instance, soundData);
        }
    }
    
    [HarmonyPatch(typeof(LargeWorldBatchRoot), nameof(LargeWorldBatchRoot.Start))]
    [HarmonyPrefix]
    internal static void PatchBatchBiome(LargeWorldBatchRoot __instance)
    {
        // The batchId will consistently be set to 0,0,0 due to a race condition.
        // The batchId is set only after all batch objects load. Therefore, we must ensure it is correct.
        
        Int3 batchId = __instance.batchId;
        if (batchId == Int3.zero)
        {
            // Check slightly further into the batch to prevent rounding errors
            batchId = LargeWorldStreamer.main.GetContainingBatch(__instance.transform.position + Vector3.one);
        }
        
        if (BatchAtmosphereVolumeOverrides.TryGetValue(batchId, out var overrideVolume))
        {
            if (!PrefabDatabase.prefabFiles.ContainsKey(overrideVolume))
            {
                InternalLogger.Log($"Error while patching batch {batchId}: No atmosphere volume prefab exists with Class ID '{overrideVolume}'. Batch biome will not be replaced.", LogLevel.Error);
                return;
            }
            __instance.atmospherePrefabClassId = overrideVolume;
        }
    }
    
    private static bool InMainMenu(WaterBiomeManager waterBiomeManager)
    {
        return waterBiomeManager.biomeSkies == null || waterBiomeManager.biomeSkies.Count == 1;
    }

    internal static void AddBiomeToWaterBiomeManager(WaterBiomeManager manager, CustomBiomeData biome)
    {
        var skyPrefab = biome.Sky.GetSkyPrefabAtRuntime(manager);
        manager.biomeSettings.Add(new WaterBiomeManager.BiomeSettings()
            {name = biome.Name, settings = biome.Settings, skyPrefab = skyPrefab});
        var newIndexInBiomeLookup = manager.biomeLookup.Count;
        Sky biomeSky = null;
        if (skyPrefab != null && MarmoSkies.main != null)
        {
            biomeSky = MarmoSkies.main.GetSky(skyPrefab);
        }

        manager.biomeSkies.Add(biomeSky);
        if (manager.biomeLookup.ContainsKey(biome.Name))
        {
            Debug.LogWarningFormat(
                "WaterBiomeManager: biomeSettings contains multiple instances of the same biome name: {0}", new object[]
                {
                    biome.Name
                });
        }
        else
        {
            manager.biomeLookup.Add(biome.Name, newIndexInBiomeLookup);
        }
    }

    internal static void AddBiomeSoundEmitterToWaterAmbience(WaterAmbience waterAmbience, CustomBiomeSoundData biomeSoundData)
    {
        var parent = waterAmbience.transform.Find(biomeSoundData.SoundType == CustomBiomeSoundData.Type.Music ? "music" : "background");
        var emitterObject = new GameObject(biomeSoundData.BiomeName + (biomeSoundData.SoundType == CustomBiomeSoundData.Type.Music ? "Music" : "Ambience"));
        emitterObject.transform.parent = parent;
        var emitter = emitterObject.AddComponent<FMOD_CustomLoopingEmitter>();
        emitter.SetAsset(biomeSoundData.SoundAsset);
#if SUBNAUTICA
        emitter.stopImmediatelyOnDisable = true;
#endif
        var gameParams = emitterObject.AddComponent<FMODGameParams>();
        gameParams.loopingEmitter = emitter;
        gameParams.onlyInBiome = biomeSoundData.BiomeName;
        gameParams.interiorState = biomeSoundData.InteriorState;
    }

    internal class CustomBiomeData
    {
        public string Name { get; }
        public WaterscapeVolume.Settings Settings { get; }
        public BiomeHandler.SkyReference Sky { get; }

        public CustomBiomeData(string name, WaterscapeVolume.Settings settings, BiomeHandler.SkyReference sky)
        {
            Name = name;
            Settings = settings;
            Sky = sky;
        }
    }

    internal class CustomBiomeSoundData
    {
        public Type SoundType { get; }
        public string BiomeName { get; }
        public FMODAsset SoundAsset { get; }
        public FMODGameParams.InteriorState InteriorState { get; }

        public CustomBiomeSoundData(Type soundType, string biomeName, FMODAsset soundAsset,
            FMODGameParams.InteriorState interiorState)
        {
            SoundType = soundType;
            BiomeName = biomeName;
            SoundAsset = soundAsset;
            InteriorState = interiorState;
        }

        public enum Type
        {
            Ambience,
            Music
        }
    }
}