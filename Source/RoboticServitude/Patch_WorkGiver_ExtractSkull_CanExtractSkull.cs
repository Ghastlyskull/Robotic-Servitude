using HarmonyLib;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace RoboticServitude
{
    [HarmonyPatch]
    public class Patch_WorkGiver_ExtractSkull_CanExtractSkull
    {
        [HarmonyPatch(typeof(WorkGiver_ExtractSkull), "CanExtractSkull")]
        [HarmonyPostfix]
        public static void CanExtractSkull_Postfix(Ideo ideo, ref bool __result)
        {
            if (ResearchProjectDefOf.BasicMechtech.IsFinished)
            {
                __result = true;
            }

        }
    }
}

