using SYBO.Core.Logging;

namespace SYBO.Build.Testlab;

public class Testlab
{
	public static ITestlabContext MakeContext(Log log)
	{
		return null;
	}

	public static TestlabScenario GetScenario(ITestlabContext context)
	{
		return default;
	}

	private static TestlabScenario GetScenarioFromSettings(TestlabSettings settings, int scenarioIndex)
	{
		return default;
	}
}
