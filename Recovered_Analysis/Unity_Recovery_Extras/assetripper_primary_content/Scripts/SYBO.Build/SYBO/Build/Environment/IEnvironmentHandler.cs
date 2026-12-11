namespace SYBO.Build.Environment;

public interface IEnvironmentHandler
{
	void LoadEnvironments();

	void UnloadBuildEnvironment();
}
