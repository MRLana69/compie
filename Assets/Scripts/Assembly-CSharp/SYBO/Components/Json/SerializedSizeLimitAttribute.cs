namespace SYBO.Components.Json
{
	public class SerializedSizeLimitAttribute : JsonFieldInfoModifierAttribute
	{
		public readonly bool FailOnLimit;

		public readonly int Size;

		public SerializedSizeLimitAttribute(int size, bool failOnLimit = false)
		{
		}

		public override void ModifyFieldInfo(JsonFieldInfo fieldInfo)
		{
		}
	}
}
