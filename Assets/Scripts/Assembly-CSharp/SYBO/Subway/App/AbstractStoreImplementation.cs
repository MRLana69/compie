namespace SYBO.Subway.App
{
	internal abstract class AbstractStoreImplementation
	{
		public abstract void OpenStore();

		public abstract void OpenForReview();

		public abstract bool HasAvailableUpdate();

		public abstract void StartUpdate();

		protected void OpenURL(string key, string fallback)
		{
		}
	}
}
