using BepInEx.Configuration;

using UnityEngine;

namespace TpSaveOnDeath
{
	/// <summary>
	/// Modコンフィグ用.
	/// </summary>
	public class ModConfig
	{
		public ConfigEntry<bool> IsCanselLastWord { get; set; }
		public ConfigEntry<bool> IsContinue { get; set; }
		public ConfigEntry<bool> IsSave { get; set; }

		public ModConfig(ConfigFile config) {
			IsCanselLastWord = config.Bind("IsCanselLastWord", nameof(IsCanselLastWord), false, "IsCanselLastWord");
			IsContinue = config.Bind("IsContinue", nameof(IsContinue), true, "IsContinue");
			IsSave = config.Bind("IsSave", nameof(IsSave), true, "IsSave");
		}
	}
}