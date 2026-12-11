namespace System.Resources;

public sealed class NeutralResourcesLanguageAttribute : Attribute
{
	private string _culture;

	private UltimateResourceFallbackLocation _fallbackLoc;

	public string CultureName => null;

	public UltimateResourceFallbackLocation Location => UltimateResourceFallbackLocation.MainAssembly;

	public NeutralResourcesLanguageAttribute(string cultureName)
	{
	}
}
