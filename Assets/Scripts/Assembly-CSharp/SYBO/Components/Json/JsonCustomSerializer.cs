namespace SYBO.Components.Json
{
	public abstract class JsonCustomSerializer
	{
		public virtual object Deserialize(JsonDict json, JsonContext context)
		{
			return null;
		}

		public virtual JsonDict Serialize(object obj, JsonContext context)
		{
			return null;
		}

		public virtual object DeserializeList(JsonList jsonList, JsonContext context)
		{
			return null;
		}

		public virtual JsonList SerializeList(object obj, JsonContext context)
		{
			return null;
		}
	}
}
