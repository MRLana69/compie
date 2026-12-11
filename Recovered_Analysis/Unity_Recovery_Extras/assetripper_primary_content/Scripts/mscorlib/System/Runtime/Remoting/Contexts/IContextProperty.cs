namespace System.Runtime.Remoting.Contexts;

public interface IContextProperty
{
	string Name { get; }

	void Freeze(Context newContext);

	bool IsNewContextOK(Context newCtx);
}
