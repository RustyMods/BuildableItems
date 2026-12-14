using HarmonyLib;
using UnityEngine;

namespace BuildableItems;

public static class Placement
{
    private static int xRotation;
    private static int zRotation;
    private static int heightOffset;
    private static float lastInputTime;
    private const float delay = 0.5f;
    private const float heightIncrement = 0.5f;
    
    [HarmonyPatch(typeof(Player), nameof(Player.SetupPlacementGhost))]
    private static class Player_SetupPlacementGhost_Patch
    {
        private static void Postfix(Player __instance)
        {
            xRotation = 0;
            zRotation = 0;
            heightOffset = 0;
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.UpdatePlacementGhost))]
    private static class Player_UpdatePlacementGhost_Patch
    {
        private static void Postfix(Player __instance)
        {
            if (!BuildableItemsPlugin.enableRot) return;
            
            if (__instance.m_placementGhost == null) return;
            if (!__instance.m_placementGhost.GetComponent<BuildItem>()) return;
            
            if (ZInput.GetKey(BuildableItemsPlugin.xKey) && Time.time - lastInputTime > delay)
            {
                lastInputTime = Time.time;
                ++xRotation;
            }

            if (ZInput.GetKey(BuildableItemsPlugin.zKey) && Time.time - lastInputTime > delay)
            {
                lastInputTime = Time.time;
                ++zRotation;
            }
            
            if (ZInput.GetKeyDown(BuildableItemsPlugin.up) && Time.time - lastInputTime > delay)
            {
                lastInputTime = Time.time;
                ++heightOffset;
            }

            if (ZInput.GetKeyDown(BuildableItemsPlugin.down) && Time.time - lastInputTime > delay)
            {
                lastInputTime = Time.time;
                --heightOffset;
            }

            if (ZInput.GetKey(BuildableItemsPlugin.resetKey) && Time.time - lastInputTime > delay)
            {
                lastInputTime = Time.time;
                xRotation = 0;
                zRotation = 0;
                heightOffset = 0;
            }
            
            __instance.m_placementGhost.transform.position += new Vector3(0f, heightOffset * heightIncrement, 0f);
            
            __instance.m_placementGhost.transform.rotation = 
                Quaternion.Euler(
                    xRotation * __instance.m_placeRotationDegrees, 
                    __instance.m_placeRotationDegrees * __instance.m_placeRotation, 
                    zRotation * __instance.m_placeRotationDegrees
                    );
        }
    }
}