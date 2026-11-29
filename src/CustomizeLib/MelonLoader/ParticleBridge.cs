using UnityEngine;
using UnityEngine.Rendering;

namespace CustomizeLib.MelonLoader;

public static class ParticleBridge
{
    public static GameObject Spawn(ParticleType type, Vector3 position, int row = 11, bool setLayer = true)
    {
        var manager = ParticleManager.Instance;
        if (manager == null && Board.Instance != null)
            manager = ParticleManager.GetOrCreate(Board.Instance.transform);
        if (manager == null) return null;
        if (CustomCore.CustomParticles.TryGetValue(type, out var prefab) && prefab != null)
            return manager.Spawn(prefab, position, row, setLayer, default, null);
        return manager.Spawn(type, position, row, setLayer, default, null);
    }

    public static GameObject SpawnLegacy(int id, Vector3 position, int row = 11, bool setLayer = true) =>
        Spawn(ParticleManager.GetLegacyType(id), position, row, setLayer);

    public static void SetLayer(GameObject effect, int row)
    {
        if (effect == null) return;
        string layer = ParticleManager.GetParticleLayerName(row);
        if (string.IsNullOrEmpty(layer)) return;
        foreach (var group in effect.GetComponentsInChildren<SortingGroup>(true))
            group.sortingLayerName = layer;
        foreach (var renderer in effect.GetComponentsInChildren<Renderer>(true))
            renderer.sortingLayerName = layer;
    }
}
