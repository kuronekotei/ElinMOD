using BepInEx;

using HarmonyLib;

using ReflexCLI.Attributes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

using UnityEngine;

using static Dialog;
using static TextureReplace;


namespace TpSaveOnDeath
{
	[HarmonyPatch]
	public class SaveOnDeath
	{
		static ModConfig config;
		public static void OnStartCore() {
			config = Mod_SaveOnDeath.ModConfig;
		}

		[HarmonyPrefix, HarmonyPatch(typeof(Dialog), nameof(Dialog.InputName))]
		public static bool InputName(string langDetail, string text, Action<bool, string> onClose, InputType inputType /*= InputType.Default*/) {
			if(!config.IsCanselLastWord.Value || langDetail != "dialogLastword") {
				return true;	// 設定によるキャンセルorタイトルでスキップ　本来処理をする
			}

			onClose(false, "");	// 何も入力しなかった

			return false;	// 本来処理を飛ばす
		}


	}
}
