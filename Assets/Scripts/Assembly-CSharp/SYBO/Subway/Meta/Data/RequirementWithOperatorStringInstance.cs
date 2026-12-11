namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementWithOperatorStringInstance : RequirementWithOperatorInstance<string>
	{
		protected RequirementWithOperatorStringInstance(string rawValue, RequirementOperation operation)
			: base((string)null, RequirementOperation.Equal)
		{
		}

		protected override string Convert(string rawValue)
		{
			return null;
		}

		protected override bool Compare(string source)
		{
			return false;
		}
	}
}
