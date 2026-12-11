namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementStringArrayInstance : RequirementArrayInstance<string>
	{
		protected RequirementStringArrayInstance(string rawValue, RequirementOperation operation)
			: base((string)null, RequirementOperation.Equal)
		{
		}

		protected override string[] Convert(string rawValue)
		{
			return null;
		}

		protected override bool Compare(string source)
		{
			return false;
		}

		public bool Contains(string value)
		{
			return false;
		}
	}
}
