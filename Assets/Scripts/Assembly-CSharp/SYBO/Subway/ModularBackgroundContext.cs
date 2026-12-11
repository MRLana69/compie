using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class ModularBackgroundContext : DefaultNavigationContextBase
	{
		public const string MenuItem = "ModularBackgroundContext";

		[SerializeField]
		private DynamicBackgroundSettings _dynamicBackgroundSettings;

		[SerializeField]
		[ColorSchemaId]
		private string _backgroundSchemaId;

		public override StateInfo GetStateInfo()
		{
			return null;
		}
	}
}
