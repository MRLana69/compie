namespace SYBO.Components.Utilities
{
	public interface ILink<T> where T : class, ILink<T>
	{
		T Next { get; set; }

		T Previous { get; set; }
	}
}
