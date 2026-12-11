namespace SYBO.Subway
{
	public interface IConstraintProvider
	{
		ConstraintPair GetConstraints(SyboRandom random);
	}
}
