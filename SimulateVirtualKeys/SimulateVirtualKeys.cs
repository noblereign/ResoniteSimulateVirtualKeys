using FrooxEngine;
using FrooxEngine.ProtoFlux;
using HarmonyLib;
using ProtoFlux.Runtimes.Execution.Nodes.Actions;
using ResoniteModLoader;

namespace SimulateVirtualKeys;
//More info on creating mods can be found https://github.com/resonite-modding-group/ResoniteModLoader/wiki/Creating-Mods
public class SimulateVirtualKeys : ResoniteMod {
	internal const string VERSION_CONSTANT = "1.0.0"; //Changing the version here updates it in all locations needed
	public override string Name => "SimulateVirtualKeys";
	public override string Author => "Noble";
	public override string Version => VERSION_CONSTANT;
	public override string Link => "https://github.com/noblereign/ResoniteSimulateVirtualKeys/";

	public static ModConfiguration? Config;

	[AutoRegisterConfigKey]
	public static ModConfigurationKey<bool> Enabled = new("Enabled", "Enables the mod, pretty self-explanatory.", () => true);

	public override void OnEngineInit() {
		Config = GetConfiguration()!;
		Config!.Save(true);

		Harmony harmony = new("dog.glacier.SimulateVirtualKeys");
		harmony.PatchAll();
	}


	[HarmonyPatch(typeof(DynamicImpulseHelper), "TriggerDynamicImpulse", typeof(Slot), typeof(string), typeof(bool), typeof(FrooxEngineContext))]
	class DynamicImpulseHelper_TriggerDynamicImpulse_Patch {
		static void Postfix(DynamicImpulseHelper __instance, Slot hierarchy, string tag, bool excludeDisabled, FrooxEngineContext sourceContext = null) {
			if (!Config!.GetValue(Enabled)) return;
			if ((hierarchy != null) && (hierarchy.World == Userspace.Current.World)) {
				if (tag == "VirtualKey.Press") {
					List<VirtualKey> virtualKeys = hierarchy.GetComponents<VirtualKey>();
					virtualKeys.OrderBy(vkey => vkey.UpdateOrder)
						.ToList()
						.ForEach(vkey => vkey.Press());
				}
			}
		}
	}
}
