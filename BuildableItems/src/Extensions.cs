using UnityEngine;

namespace BuildableItems;

public static class Extensions
{
    public static bool HasIcons(this ItemDrop.ItemData item)
    {
        return item.m_shared.m_icons.Length > 0;
    }

    public static bool IsMeshReadable(this GameObject prefab)
    {
        foreach (var renderer in prefab.GetComponentsInChildren<MeshFilter>(true))
            if (!renderer.mesh.isReadable)
                return false;
        return true;
    }
}