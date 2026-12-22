using Brutal.VulkanApi;
using RimWorld;
using System;
using System.Collections.Generic;
using System.Text;
using Verse;

namespace RoboticServitude
{
    public class IncidentWorker_ServitorGonePostal : IncidentWorker
    {
        private const float BaseWeight = 0.1f;
        private const float MaxWeight = 6.5f;

        private static readonly SimpleCurve ChanceModifierCurve = new SimpleCurve
    {
        new CurvePoint(60f, 0.1f),
        new CurvePoint(450000, 3.3f),
        new CurvePoint(562500, 5.8f),
        new CurvePoint(675000, 6.2f),
        new CurvePoint(787500, 6.3f),
        new CurvePoint(900000,  6.5f)
    };
        public override float ChanceFactorNow(IIncidentTarget target)
        {
            int ticksTotal = 0;
            int servitorCount = 0;
            int ticksNormalised = 0;
            foreach (var pawn in target.PlayerPawnsForStoryteller)
            {
                if (IsServitor(pawn))
                {
                    CompGlitchVolatility comp = GetServitorComp(pawn);
                    servitorCount++;
                    ticksTotal += comp.mentalBreakTicksMultiplied;
                }
            }
            ticksNormalised = ticksTotal / servitorCount;
            return Math.Max(ChanceModifierCurve.Evaluate(ticksNormalised), MaxWeight);
        }

        protected override bool CanFireNowSub(IncidentParms parms)
        {
            if (!base.CanFireNowSub(parms))
            {
                return false;
            }
            Map map = (Map)parms.target;
            if (map.PlayerPawnsForStoryteller.Any(p => IsServitor(p)))
            {
                return true;
            }
            return false;
        }
        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = (Map)parms.target;
            Pawn p = map.PlayerPawnsForStoryteller.Where(p => IsServitor(p)).RandomElement();
            CompGlitchVolatility comp = GetServitorComp(p);
            MentalStateDef mentalStateDef = comp.StartMentalBreak();
            return true;
        }

        public static bool IsServitor(Pawn pawn)
        {
            if (pawn != null && pawn.HasComp<CompGlitchVolatility>())
            {
                return true;
            }
            return false;
        }
        public static CompGlitchVolatility GetServitorComp(Pawn pawn)
        {
            if (pawn != null && pawn.HasComp<CompGlitchVolatility>())
            {
                return pawn.GetComp<CompGlitchVolatility>();
            }
            return null;
        }

    }
}
