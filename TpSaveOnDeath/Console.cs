using ReflexCLI.Attributes;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

using UnityEngine;

namespace TpSaveOnDeath
{
	[ConsoleCommandClassCustomizer("")]
	public class Console : EScriptable
	{
		[ConsoleCommand]
		public static string _Suicide() {
			EClass.pc.Die();

			return $"_Suicide";
		}


	}
}