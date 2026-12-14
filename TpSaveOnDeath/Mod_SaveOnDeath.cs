using BepInEx;

using HarmonyLib;

using ReflexCLI;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TpSaveOnDeath
{
	[BepInPlugin("net.kuronekotei.save_on_death", "SaveOnDeath", "1.0.0.0")]
	public class Mod_SaveOnDeath : BaseUnityPlugin
	{
		public static ModConfig ModConfig;

		private void Awake() {
			new Harmony("SaveOnDeath").PatchAll();
			CommandRegistry.assemblies.Add(this.GetType().Assembly);
			ModConfig = new ModConfig(this.Config);
		}

		public void OnStartCore() {
			SaveOnDeath.OnStartCore();


		}
	}
}
