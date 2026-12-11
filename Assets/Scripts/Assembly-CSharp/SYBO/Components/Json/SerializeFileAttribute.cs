namespace SYBO.Components.Json
{
	public class SerializeFileAttribute : JsonFieldInfoModifierAttribute
	{
		public string SerializedFilename;

		public SerializeFileAttribute(string SerializedFilename)
		{
		}

		public override void ModifyFieldInfo(JsonFieldInfo fieldInfo)
		{
		}
	}
}
