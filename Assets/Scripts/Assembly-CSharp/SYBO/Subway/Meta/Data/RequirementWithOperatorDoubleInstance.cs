namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementWithOperatorDoubleInstance : RequirementWithOperatorInstance<double>
	{
		protected RequirementWithOperatorDoubleInstance(string rawValue, RequirementOperation operation)
			: base((string)null, RequirementOperation.Equal)
		{
		}

		protected override double Convert(string rawValue)
		{
			return 0.0;
		}

		protected override bool Compare(double source)
		{
			return false;
		}
	}
}
