using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class RunSystemsBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "RunSystemsBootstrapItemAsync";

		[SerializeField]
		private List<ScriptableObjectSystem> _systems;

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}
