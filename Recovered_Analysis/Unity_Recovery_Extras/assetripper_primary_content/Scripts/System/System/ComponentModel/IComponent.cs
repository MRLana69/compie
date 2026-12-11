namespace System.ComponentModel;

[TypeConverter]
public interface IComponent : IDisposable
{
	ISite Site { get; }
}
