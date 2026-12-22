using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
namespace RoboticServitude
{
    public class RoboticServitudeMod : Mod
    {
        public RoboticServitudeSettings settings;
        public RoboticServitudeMod(ModContentPack pack) : base(pack)
        {
            new Harmony("RoboticServitudeMod").PatchAll();
            LongEventHandler.ExecuteWhenFinished(delegate
            {
                settings = GetSettings<RoboticServitudeSettings>();
            });
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);
            settings.DoSettingsWindowContents(inRect);
        }


        public override string SettingsCategory()
        {
            return Content.Name;
        }
    }


    public class RoboticServitudeSettings : ModSettings
    {
        public static Dictionary<ThingDef, float> mentalBreakRates = new Dictionary<ThingDef, float>();

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref mentalBreakRates, "mentalBreakRates", LookMode.Def, LookMode.Value);
        }

        public void DoSettingsWindowContents(Rect inRect)
        {
            var listing = new Listing_Standard();
            listing.Begin(inRect);
            listing.Label("Adjust mental break rates per laborer types. 1 means once per day, 0 means it never occurs.");
            listing.End();
        }
    }
}
