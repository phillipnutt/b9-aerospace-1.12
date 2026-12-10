// KSPWheelAutoStrut: give KSPWheel landing gear the same forced autostrut that stock wheels get.
// Stock KSP forces every stock wheel and landing gear to autostrut to the vessel's heaviest part, because a wheel carries
// a big share of the vessel's weight through one small attach joint, and that joint flexes and wobbles. KSPWheel parts
// don't get this (they keep autostrut Off unless the player turns it on), and KSPWheel applies the suspension force to
// the gear's parent part (useParentRigidbody), which on a plane is often a light wing piece. B9's HDG gear on small B9
// winglets (seen on a small spaceplane, 2026-11-24): the plane jitters and the wheel stress spikes on the runway.
// Added by MM to the parts that need it (B9_HDG_Suspension.cfg). mode = any Part.AutoStrutMode name; default
// ForceHeaviest (what stock wheels use: the player can't switch it off, the editor shows it as Heaviest).
// Works for craft already built: the mode is set again whenever the part starts, in the editor and in flight.
using System;
using System.Collections;
using UnityEngine;

public class KSPWheelAutoStrut : PartModule
{
    [KSPField] public string mode = "ForceHeaviest";

    public override void OnStart(StartState state)
    {
        if (!HighLogic.LoadedSceneIsFlight && !HighLogic.LoadedSceneIsEditor) return;
        Part.AutoStrutMode m;
        try { m = (Part.AutoStrutMode)Enum.Parse(typeof(Part.AutoStrutMode), mode); }
        catch (Exception) { Debug.LogWarning("[KSPWheelAutoStrut] " + part.partInfo.name + ": unknown mode '" + mode + "'"); return; }
        if (part.autoStrutMode == m) return;
        Part.AutoStrutMode was = part.autoStrutMode;
        part.autoStrutMode = m;
        if (HighLogic.LoadedSceneIsFlight) StartCoroutine(RebuildStruts(was));
        else Debug.Log("[KSPWheelAutoStrut] editor: " + part.partInfo.name + " autostrut " + was + " -> " + m);
    }

    // In flight the vessel's autostruts are built when it goes off rails; rebuild them once that has happened so this
    // part's new mode takes effect (stock does the same after docking/decoupling).
    IEnumerator RebuildStruts(Part.AutoStrutMode was)
    {
        while (vessel == null || vessel.packed || !FlightGlobals.ready) yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        vessel.CycleAllAutoStrut();
        Debug.Log("[KSPWheelAutoStrut] " + vessel.vesselName + ": " + part.partInfo.name + " autostrut " + was + " -> " + part.autoStrutMode);
    }
}
