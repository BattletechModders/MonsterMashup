using BattleTech;
using BattleTech.Data;
using CustomComponents;
using IRBTModUtils.Extension;
using MonsterMashup.Component;
using System;
using System.Collections.Generic;

namespace MonsterMashup.Helper
{
    public static class DataLoadHelper
    {
        public static void LoadLinkedResources(CombatGameState combat)
        {
            // Load the necessary turret defs
            Mod.Log.Info?.Log($"== BEGIN load request for all possible ambush spawns");
            LoadRequest asyncSpawnReq = combat.DataManager.CreateLoadRequest(
                delegate (LoadRequest loadRequest) { OnLoadComplete(combat); }, false
                );
            Mod.Log.Info?.Log($" -- Pre-load counts => " +
                $"weaponDefs: {combat.DataManager.WeaponDefs.Count}  " +
                $"pilotDefs: {combat.DataManager.PilotDefs.Count}  mechDefs: {combat.DataManager.MechDefs.Count}  " +
                $"turretDefs: {combat.DataManager.TurretDefs.Count}  vehicleDefs: {combat.DataManager.VehicleDefs.Count}");

            // Filter requests so we don't load multiple times
            HashSet<string> vehiclesToLoad = new HashSet<string>();
            HashSet<string> pilotsToLoad = new HashSet<string>();
            Mod.Log.Info?.Log($"== Checking all actors for linked turrets");
            foreach (AbstractActor actor in combat.AllActors)
            {
                Mod.Log.Info?.Log($" -- Found actor: {actor.DistinctId()}");
                foreach (MechComponent component in actor.allComponents)
                {
                    Mod.Log.Debug?.Log($" --- Component: {component.UIName}");
                    if (component.mechComponentRef.Is<LinkedActorComponent>(out LinkedActorComponent linkedTurret))
                    {
                        Mod.Log.Info?.Log($" ---- linked actor at location: {component.mechComponentRef.MountedLocation}  " +
                            $"attachPoint: {linkedTurret.AttachPoint}  CU vehicle: {linkedTurret.CUVehicleDefId}  pilotDefId: {linkedTurret.PilotDefId}");

                        if (!String.IsNullOrEmpty(linkedTurret.CUVehicleDefId))
                            vehiclesToLoad.Add(linkedTurret.CUVehicleDefId);

                        pilotsToLoad.Add(linkedTurret.PilotDefId);

                        ModState.ComponentsToLink.Add((component, linkedTurret));
                    }
                }

                if (actor is Mech mech)
                {
                    if (mech.MechDef.Chassis.Is<CombatSpawnComponent>(out CombatSpawnComponent timedSpawnComponent))
                    {
                        foreach (SpawnConfig spawnConfig in timedSpawnComponent.Spawns)
                        {
                            Mod.Log.Info?.Log($"  -- TimedSpawnConfig =>  attachPoint: {spawnConfig.AttachPoint}  " +
                                $"CU vehicle: {spawnConfig.CUVehicleDefId}  pilotDefId: {spawnConfig.PilotDefId}");

                            if (!String.IsNullOrEmpty(spawnConfig.CUVehicleDefId))
                                vehiclesToLoad.Add(spawnConfig.CUVehicleDefId);

                            pilotsToLoad.Add(spawnConfig.PilotDefId);
                        }
                    }
                    else
                    {
                        Mod.Log.Debug?.Log($"  - actor had no TimedSpawnComponent");
                    }


                }

            }
            Mod.Log.Info?.Log($"== DONE");

            if (vehiclesToLoad.Count == 0 || pilotsToLoad.Count == 0)
                return; // Nothing to do

            // Add the filtered requests to the async load
            foreach (string defId in vehiclesToLoad)
            {
                Mod.Log.Info?.Log($"  - CU VehicleDefId: {defId}");
                asyncSpawnReq.AddBlindLoadRequest(BattleTechResourceType.VehicleDef, defId, new bool?(false));
            }
            foreach (string defId in pilotsToLoad)
            {
                Mod.Log.Info?.Log($"  - PilotDefId: {defId}");
                asyncSpawnReq.AddBlindLoadRequest(BattleTechResourceType.PilotDef, defId, new bool?(false));
            }

            // Fire the load request
            asyncSpawnReq.ProcessRequests(1000U);
        }

        private static void OnLoadComplete(CombatGameState combat)
        {
            Mod.Log.Info?.Log($"== END load request for linked components");
            Mod.Log.Info?.Log($" -- Post-load counts => " +
                $"weaponDefs: {combat.DataManager.WeaponDefs.Count}  " +
                $"pilotDefs: {combat.DataManager.PilotDefs.Count}  mechDefs: {combat.DataManager.MechDefs.Count}  " +
                $"CU vehicleDefs: {combat.DataManager.VehicleDefs.Count}");

            SpawnHelper.SpawnAllLinkedActors();
        }

        public static void UnloadAmbushResources(CombatGameState combat)
        {
            // TODO: Looks like data manager has no unload function, just a 'clear' function?
            // Possibly just set defs=true for clear... but would that screw up say salvage?
        }

    }
}
