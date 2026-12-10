// B9PSDragCubeFix: workaround for B9PartSwitch 2.21 on KSP 1.12.
// When a part with geometry-changing subtypes starts in flight, B9PartSwitch clears and re-renders its drag cubes,
// but KSP re-adds the prefab cubes at the same time. The part ends up with two copies of each cube (stale prefab
// cube rendered with every variant mesh visible + the correct one) and blends them, overstating drag.
// This addon removes the stale earlier copy of each duplicated cube name on parts that have ModuleB9PartSwitch.
// No reference to B9PartSwitch's assembly; does nothing if no duplicates exist (e.g. once B9PartSwitch is fixed).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[KSPAddon(KSPAddon.Startup.Flight, false)]
public class B9PSDragCubeFix : MonoBehaviour
{
    void Start()
    {
        GameEvents.onFlightReady.Add(OnFlightReady);
        GameEvents.onVesselLoaded.Add(OnVessel);
        GameEvents.onVesselGoOffRails.Add(OnVessel);
    }

    void OnDestroy()
    {
        GameEvents.onFlightReady.Remove(OnFlightReady);
        GameEvents.onVesselLoaded.Remove(OnVessel);
        GameEvents.onVesselGoOffRails.Remove(OnVessel);
    }

    void OnFlightReady()
    {
        foreach (Vessel v in FlightGlobals.VesselsLoaded) OnVessel(v);
    }

    void OnVessel(Vessel v)
    {
        if (v != null) StartCoroutine(FixAfterB9PS(v));
    }

    // B9PartSwitch's re-render is a coroutine that finishes a few frames after OnStartFinished; check a few times.
    IEnumerator FixAfterB9PS(Vessel v)
    {
        float[] delays = { 0.5f, 1.5f, 3f };
        foreach (float d in delays)
        {
            yield return new WaitForSeconds(d);
            if (v == null || !v.loaded) yield break;
            for (int i = 0; i < v.parts.Count; i++) Dedupe(v.parts[i]);
        }
    }

    static void Dedupe(Part p)
    {
        if (p == null || p.DragCubes == null || !p.Modules.Contains("ModuleB9PartSwitch")) return;
        List<DragCube> cubes = p.DragCubes.Cubes;
        if (cubes.Count < 2) return;

        var lastIndex = new Dictionary<string, int>();
        for (int i = 0; i < cubes.Count; i++) lastIndex[cubes[i].Name] = i;
        if (lastIndex.Count == cubes.Count) return;

        // Keep the last (freshly rendered) copy of each name, carrying over the weight of the first copy,
        // which is the one KSP and the part's modules were driving.
        var firstWeight = new Dictionary<string, float>();
        for (int i = 0; i < cubes.Count; i++)
            if (!firstWeight.ContainsKey(cubes[i].Name)) firstWeight[cubes[i].Name] = cubes[i].Weight;

        var keep = new List<DragCube>();
        for (int i = 0; i < cubes.Count; i++)
        {
            if (lastIndex[cubes[i].Name] != i) continue;
            cubes[i].Weight = firstWeight[cubes[i].Name];
            keep.Add(cubes[i]);
        }
        int removed = cubes.Count - keep.Count;
        cubes.Clear();
        cubes.AddRange(keep);
        p.DragCubes.ForceUpdate(true, true);
        Debug.Log("[B9PSDragCubeFix] " + p.partInfo.name + ": removed " + removed + " stale duplicate drag cube(s)");
    }
}
