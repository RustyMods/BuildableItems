using System.Collections.Generic;
using HarmonyLib;
using JetBrains.Annotations;
using UnityEngine;

namespace BuildableItems;

public static class Patches
{
    [HarmonyPriority(Priority.Last)]
    [HarmonyPatch(typeof(ObjectDB), nameof(ObjectDB.Awake))]
    private static class ObjectDB_Awake_Patch
    {
        private static void Postfix(ObjectDB __instance)
        {
            if (!ZNetScene.instance) return;
            var hammer = __instance.GetItemPrefab("Hammer").GetComponent<ItemDrop>();
            var workbench = ZNetScene.instance.GetPrefab("piece_workbench").GetComponent<Piece>();
            foreach (var prefab in __instance.m_items)
            {
                if (prefab == null ||
                    !prefab.TryGetComponent(out ItemDrop component) ||
                    !component.m_itemData.HasIcons() ||
                    prefab.GetComponent<Piece>() ||
                    prefab.GetComponent<Fish>() ||
                    prefab.name.ToLower().EndsWith("_material") ||
                    !prefab.IsMeshReadable()) continue;

                if (prefab.name.StartsWith("SP_") || prefab.name.StartsWith("FW_")) continue;

                var piece = prefab.AddComponent<Piece>();
                piece.m_name = component.m_itemData.m_shared.m_name;
                piece.m_icon = component.m_itemData.GetIcon();
                piece.m_description = component.m_itemData.m_shared.m_description;
                piece.m_placeEffect = workbench.m_placeEffect;

                piece.m_category = Piece.PieceCategory.Misc;
                piece.m_usage = Piece.UsageTagFlags.Decor;
                piece.m_canBeRemoved = true;

                piece.m_resources = new List<Piece.Requirement>
                {
                    new()
                    {
                        m_resItem = component,
                        m_amount = 1,
                        m_recover = true
                    }
                }.ToArray();

                var wear = prefab.AddComponent<WearNTear>();
                wear.m_materialType = WearNTear.MaterialType.Wood;
                wear.m_health = 1000f;
                wear.m_autoCreateFragments = true;
                wear.enabled = false;

                component.m_piece = piece;
                component.m_wnt = wear;
                hammer.m_itemData.m_shared.m_buildPieces.m_pieces.Add(prefab);

                prefab.AddComponent<BuildItem>();
            }
        }
    }

    [HarmonyPatch(typeof(ItemDrop), nameof(ItemDrop.MakePiece))]
    private static class ItemDrop_MakePiece_Patch
    {
        [UsedImplicitly]
        private static void Postfix(ItemDrop __instance)
        {
            if (__instance.TryGetComponent(out ParticleSystem system)) system.Pause();
        }
    }
}