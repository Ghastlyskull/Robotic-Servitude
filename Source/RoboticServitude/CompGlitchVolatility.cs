using RimWorld;
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;
namespace RoboticServitude
{
    public class CompGlitchVolatility : ThingComp
    {
        public bool autoFix = false;
        public CompProperties_GlitchVolatility Props => props as CompProperties_GlitchVolatility;
        public float MentalBreakChanceMultiplier => Props.mentalBreakChanceMultiplier;
        public int ticksSinceLastMentalBreak;
        public Effecter effecter;
        public int mentalBreakTicksMultiplied => (int)(ticksSinceLastMentalBreak * MentalBreakChanceMultiplier);

        public override void CompTick()
        {
            base.CompTick();
            var pawn = parent as Pawn;
            if (pawn.InMentalState)
            {
                effecter ??= EffecterDefOf.ControlMech.SpawnAttached(pawn, pawn.Map);
                effecter.EffectTick(pawn, pawn);
            }
            else
            {
                effecter?.Cleanup();
                effecter = null;
                ticksSinceLastMentalBreak = 0;
            }
            ticksSinceLastMentalBreak++;
        }
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (parent.Faction == Faction.OfPlayer)
            {
                Command_Toggle command_Toggle = new Command_Toggle();
                command_Toggle.defaultLabel = "RS.AutoFix".Translate();
                command_Toggle.defaultDesc = "RS.AutoFixDesc".Translate();
                command_Toggle.icon = ContentFinder<Texture2D>.Get("UI/Gizmos/AutoRepair");
                command_Toggle.isActive = () => autoFix;
                command_Toggle.toggleAction = (Action)Delegate.Combine(command_Toggle.toggleAction, (Action)delegate
                {
                    autoFix = !autoFix;
                });
                yield return command_Toggle;
            }
        }

        public MentalStateDef StartMentalBreak()
        {
            MentalStateDef mentalStateDef = Props.mentalBreaks.RandomElement();
            if(((Pawn)this.parent).mindState.mentalStateHandler.TryStartMentalState(mentalStateDef))
            {
                return mentalStateDef;
            }
            return null;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref ticksSinceLastMentalBreak, "ticksSinceLastMentalBreak");
            Scribe_Values.Look(ref autoFix, "autoFix", false);
        }
    }
}
