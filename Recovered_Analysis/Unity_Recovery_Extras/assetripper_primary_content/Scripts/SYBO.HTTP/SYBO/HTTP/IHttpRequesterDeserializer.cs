namespace SYBO.HTTP;

public interface IHttpRequesterDeserializer
{
	T Deserialize<T>(string value);
}
