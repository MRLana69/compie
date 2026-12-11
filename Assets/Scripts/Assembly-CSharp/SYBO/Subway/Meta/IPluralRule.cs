namespace SYBO.Subway.Meta
{
	public interface IPluralRule
	{
		int PluralForms { get; }

		int GetPluralFormIndex(int number);
	}
}
