using JetBrains.Annotations;

namespace NaughtyAttributes
{
	[MeansImplicitUse]
	public class ButtonAttribute : DrawerAttribute
	{
		private string text;

		public string Text => null;

		public ButtonAttribute(string text = null)
		{
		}
	}
}
