using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThumbnailsColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private ThumbnailColorReceiver[] _thumbnailColorReceivers;

		private ColorData _latestColorData;

		public override void ApplyColorData(ColorData data)
		{
		}

		public void ApplyLatestColorData()
		{
		}

		public void SetColorReceivers(ThumbnailColorReceiver[] colorReceivers)
		{
		}
	}
}
