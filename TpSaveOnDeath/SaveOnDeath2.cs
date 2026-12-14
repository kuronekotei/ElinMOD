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
	public class SaveOnDeath2
	{

		static System.Reflection.MethodInfo TargetMethod() {
			// Listメソッドを取得
			var method = AccessTools.Method(typeof(Dialog), "List");
			// 特定の型引数で具象化（例: string）
			return method.MakeGenericMethod(typeof(string));
		}

		[HarmonyPrefix]
		public static bool List(string langDetail, ICollection<string> items, Func<string, string> getString, Func<int, string, bool> onSelect, bool canCancel) {
			if (!Mod_SaveOnDeath.ModConfig.IsContinue.Value || langDetail != "pc_deathChoice".lang()) {
				return true;    // 設定によるキャンセルorタイトルでスキップ　本来処理をする
			}
			string x1 = items.First();
			string x2 = getString(x1);
			Debug.Log($"SaveOnDeath {x1} {x2}");
			onSelect(0, x2);
			if (Mod_SaveOnDeath.ModConfig.IsSave.Value) {
				EClass.game.Save(true);
			}
			return false;   // 本来処理を飛ばす
		}

	}
}
