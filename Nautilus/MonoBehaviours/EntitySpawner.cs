using System.Linq;
using Nautilus.Patchers.HandlerPatches;

namespace Nautilus.MonoBehaviours;

using System.Collections;
using System.Collections.Generic;
using Nautilus.Handlers;
using Nautilus.Patchers;
using Nautilus.Utility;
using UnityEngine;
using UWE;

internal class EntitySpawner : MonoBehaviour
{
    internal Int3 batchId;
    internal IReadOnlyCollection<SpawnInfo> spawnInfos;
    internal bool global;

    private IEnumerator Start()
    {
        yield return SpawnAsync();
        Destroy(gameObject);
    }

    private IEnumerator SpawnAsync()
    {
        LargeWorldStreamer lws = LargeWorldStreamer.main;
        yield return new WaitUntil(() => lws != null && lws.IsReady()); // first we make sure the world streamer is initialized
        
        var waitUntilBatchReady = new WaitUntil(() => lws.IsBatchReadyToCompile(batchId));

        if (!global)
        {
            // then we wait until the terrain is fully loaded (must be checked on each frame for faster spawns)
            yield return waitUntilBatchReady;
        }

        LargeWorld lw = LargeWorld.main;
        
        yield return new WaitUntil(() => lw != null && lw.streamer.globalRoot != null); // need to make sure global root is ready too for global spawns.

        var remainingSpawns = spawnInfos.Reverse().ToList();
        while (remainingSpawns.Count > 0)
        {
            if (!global)
            {
                yield return waitUntilBatchReady;
            }

            for (int i = remainingSpawns.Count - 1; i >= 0; i--)
            {
                var spawnInfo = remainingSpawns[i];
                
                string stringToLog = spawnInfo.Type switch
                {
                    SpawnInfo.SpawnType.ClassId => spawnInfo.ClassId,
                    _ => spawnInfo.TechType.AsString()
                };
            
                InternalLogger.Debug($"Spawning {stringToLog}");
            
                TaskResult<GameObject> task = new();
                yield return GetPrefabAsync(spawnInfo, task);

                if (!global && !lws.IsBatchReadyToCompile(batchId))
                {
                    break;
                }

                GameObject prefab = task.Get();
                if (prefab == null)
                {
                    InternalLogger.Error($"no prefab found for {stringToLog}; process for Coordinated Spawn canceled.");
                    remainingSpawns.RemoveAt(i);
                    continue;
                }

                LargeWorldEntity lwe = prefab.GetComponent<LargeWorldEntity>();

                if (!lwe)
                {
                    InternalLogger.Error($"No LargeWorldEntity component found for prefab '{stringToLog}'; process for Coordinated Spawn canceled.");
                    remainingSpawns.RemoveAt(i);
                    continue;
                }

                GameObject obj = Instantiate(prefab, spawnInfo.SpawnPosition, spawnInfo.Rotation);
                obj.transform.localScale = spawnInfo.ActualScale;

                obj.SetActive(true);

                spawnInfo.OnSpawned?.Invoke(obj);
                remainingSpawns.RemoveAt(i);

                LargeWorldEntity.Register(obj);

                CoordinatedSpawnsPatcher.SavedSpawnInfos.Add(spawnInfo);
                InternalLogger.Debug($"spawned {stringToLog}.");
            }
        }
    }

    private IEnumerator GetPrefabAsync(SpawnInfo spawnInfo, IOut<GameObject> gameObject)
    {
        GameObject obj;

        if (spawnInfo.Type == SpawnInfo.SpawnType.ClassId) // Spawn is via ClassID.
        {
            IPrefabRequest request = PrefabDatabase.GetPrefabAsync(spawnInfo.ClassId);
            yield return request;

            request.TryGetPrefab(out obj);
        }
        else // spawn is via TechType.
        {
            CoroutineTask<GameObject> task = CraftData.GetPrefabForTechTypeAsync(spawnInfo.TechType);
            yield return task;

            obj = task.GetResult();
        }

        gameObject.Set(obj);
    }
}