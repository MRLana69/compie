using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class ModularBackgroundStateInfo : StateInfo
	{
		public const string DefaultSchemaId = "blue_background";

		public const string EpicSchemaId = "purple_background";

		public DynamicBackgroundSettings DynamicBackgroundSettings;

		public string SchemaId;

		public bool CheckReverseParticlesByContext(NavigationContext context)
		{
			return false;
		}

		public string GetSchemaByContext(NavigationContext context)
		{
			return null;
		}
	}
}
