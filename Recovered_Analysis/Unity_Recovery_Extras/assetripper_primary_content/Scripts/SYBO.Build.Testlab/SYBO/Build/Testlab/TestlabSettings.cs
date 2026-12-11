using System.Collections.Generic;
using SYBO.Core.Settings;

namespace SYBO.Build.Testlab;

public class TestlabSettings : ISettingsMergable<TestlabSettings>
{
	public string MainScene;

	public int DefaultEditorScenarioIndex;

	public List<TestlabScenario> Scenarios;

	public void MergeSettings(TestlabSettings other)
	{
	}
}
