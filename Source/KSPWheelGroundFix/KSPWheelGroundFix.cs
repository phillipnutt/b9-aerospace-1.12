// KSPWheelGroundFix: workaround for KSPWheel 0.16.14 on KSP 1.12.
// If a KSPWheel gear is retracted while its wheel is still touching the ground (e.g. pressing G right at lift-off),
// the gear part keeps Part.GroundContact = true for the rest of the flight. Stock Vessel.checkLanded() then marks the
// whole vessel Landed, which blocks time warp ("cannot warp ... while moving over terrain") and makes KSP treat a
// fast-moving vessel as landed (camera/physics jitter at speed).
// Once a vessel is well above the terrain no gear can be touching anything, so clear the stale flag (and KSPWheel's
// cached copy of it) on KSPWheel parts and let KSP recompute Landed. Near the ground nothing is changed.
using System.Reflection;
using UnityEngine;

[KSPAddon(KSPAddon.Startup.Flight, false)]
public class KSPWheelGroundFix : MonoBehaviour
{
    const double MinHeight = 20.0;      // metres above terrain (or sea) before a gear contact is considered stale
    const float CheckInterval = 0.5f;   // seconds between checks
    float nextCheck;

    static readonly BindingFlags Bf = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

    void FixedUpdate()
    {
        if (Time.time < nextCheck) return;
        nextCheck = Time.time + CheckInterval;
        var vessels = FlightGlobals.VesselsLoaded;
        for (int i = 0; i < vessels.Count; i++) Check(vessels[i]);
    }

    static void Check(Vessel v)
    {
        if (v == null || v.packed || !v.loaded || v.Splashed) return;
        double height = v.heightFromTerrain >= 0 ? v.heightFromTerrain : v.altitude;
        if (v.altitude < height) height = v.altitude;  // over water heightFromTerrain measures to the sea floor
        if (height < MinHeight) return;

        int cleared = 0;
        for (int i = 0; i < v.parts.Count; i++)
        {
            Part p = v.parts[i];
            if (!p.GroundContact) continue;
            for (int m = 0; m < p.Modules.Count; m++)
            {
                PartModule pm = p.Modules[m];
                if (pm.moduleName != "KSPWheelBase") continue;
                if (AnyWheelGrounded(pm)) break;  // a wheel really is touching something (e.g. parked on a roof): leave it
                // KSPWheelBase writes part.GroundContact from these each tick; reset them so it doesn't re-assert.
                SetField(pm, "grounded", false);
                SetField(pm, "landedBiomeName", string.Empty);
                SetField(pm, "landedOnVessel", null);
                SetField(pm, "prevCollider", null);
                p.GroundContact = false;
                cleared++;
                break;
            }
        }
        if (cleared > 0)
        {
            v.checkLanded();
            Debug.Log("[KSPWheelGroundFix] " + v.vesselName + ": cleared stale ground contact on " + cleared
                + " KSPWheel part(s) at " + height.ToString("F0") + " m; Landed=" + v.Landed);
        }
    }

    // KSPWheelBase.wheelData[i].wheel.isGrounded, read by reflection so there is no compile-time dependency on KSPWheel.
    static bool AnyWheelGrounded(PartModule pm)
    {
        FieldInfo wd = pm.GetType().GetField("wheelData", Bf);
        var arr = wd != null ? wd.GetValue(pm) as System.Array : null;
        if (arr == null) return false;
        foreach (object w in arr)
        {
            if (w == null) continue;
            FieldInfo wf = w.GetType().GetField("wheel", Bf);
            object wheel = wf != null ? wf.GetValue(w) : null;
            PropertyInfo g = wheel != null ? wheel.GetType().GetProperty("isGrounded", Bf) : null;
            if (g != null && (bool)g.GetValue(wheel, null)) return true;
        }
        return false;
    }

    static void SetField(PartModule pm, string name, object value)
    {
        FieldInfo f = pm.GetType().GetField(name, Bf);
        if (f != null) f.SetValue(pm, value);
    }
}
