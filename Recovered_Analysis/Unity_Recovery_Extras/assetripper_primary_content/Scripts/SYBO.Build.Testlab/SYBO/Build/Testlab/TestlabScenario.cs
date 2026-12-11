using System;

namespace SYBO.Build.Testlab;

public struct TestlabScenario : IEquatable<TestlabScenario>
{
	public string Label;

	public string Name;

	public bool Equals(TestlabScenario other)
	{
		return false;
	}
}
