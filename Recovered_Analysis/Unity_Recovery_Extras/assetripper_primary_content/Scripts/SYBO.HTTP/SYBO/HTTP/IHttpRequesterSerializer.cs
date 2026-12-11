namespace SYBO.HTTP;

public interface IHttpRequesterSerializer
{
	string Serialize<T>(T value);
}
