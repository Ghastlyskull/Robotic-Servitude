using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace RoboticServitude
{
    [StaticConstructorOnStartup]
    public class HarmonyStarter
    {
        static HarmonyStarter()
        {
            var harmony = new HarmonyLib.Harmony("rimworld.robots.servitude");
            harmony.PatchAll();
        }
    }
}
