using System.IO;

namespace SYBO.Build.Testlab;

public interface ITestlabContext
{
	int Scenario { get; }

	Stream Results { get; }

	void Done();
}
