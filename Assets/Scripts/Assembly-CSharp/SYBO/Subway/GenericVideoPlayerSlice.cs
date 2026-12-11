using SYBO.Components.UI;
using SYBO.CrossPromo.Render;
using UnityEngine;

namespace SYBO.Subway
{
	public class GenericVideoPlayerSlice : Slice
	{
		[SerializeField]
		private VideoPlayerPlayButtonWidget _playButton;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private VideoXpRenderer _renderer;

		private GenericVideoPlayerStateInfo _info;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		public void HandleCloseClick()
		{
		}
	}
}
