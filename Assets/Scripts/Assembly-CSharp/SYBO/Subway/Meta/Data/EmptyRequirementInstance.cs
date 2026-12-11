namespace SYBO.Subway.Meta.Data
{
	public class EmptyRequirementInstance : AbstractRequirementInstance
	{
		public override bool Validate()
		{
			return false;
		}
	}
}
