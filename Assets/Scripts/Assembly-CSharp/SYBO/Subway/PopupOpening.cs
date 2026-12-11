using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public abstract class PopupOpening
	{
		protected object _extraData;

		public abstract void Open(PopupEntry entry);

		public void SetExtraData(object data)
		{
		}
	}
}
