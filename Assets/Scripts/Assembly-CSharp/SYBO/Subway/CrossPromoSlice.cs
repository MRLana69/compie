using SYBO.Components.UI;
using SYBO.CrossPromo;
using SYBO.CrossPromo.Data;
using SYBO.CrossPromo.Render;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SYBO.Subway
{
	public class CrossPromoSlice : Slice
	{
		[SerializeField]
		private CrossPromoPresenter _presenter;

		[SerializeField]
		private VideoPlayerPlayButtonWidget _playButton;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private SYBOButton _actionButton;

		[SerializeField]
		private TextMeshProUGUI _actionButtonText;

		[SerializeField]
		private TextMeshProUGUI _headerText;

		[SerializeField]
		private TextMeshProUGUI _bodyText;

		[SerializeField]
		private GameObject _videoContainer;

		[SerializeField]
		private GameObject _imageContainer;

		[SerializeField]
		private VideoXpRenderer _renderer;

		[SerializeField]
		private RawImage _videoRendererImage;

		private const string PlayTextKey = "ui.flow.play";

		private const string ErrorHeadlineKey = "ui.video.errorHeadline";

		private const string ErrorBodyKey = "ui.video.errorBodyKey";

		private CrossPromoStateInfo _info;

		private bool _isSeedGameInstalled;

		private string _impressionUuid;

		public override void PrepareShow()
		{
		}

		private void ShowPreviewImage()
		{
		}

		private bool IsSeedGameInstalled()
		{
			return false;
		}

		private void SetupButton()
		{
		}

		private void SetupTexts()
		{
		}

		private void Prepare<T>(RendererData<T> data, GameObject container) where T : Object
		{
		}

		public override void PrepareHide()
		{
		}

		private void OnDestroy()
		{
		}

		public void HandleCloseClick()
		{
		}

		private void HandleActionButtonClick()
		{
		}

		private void HandleVideoPlayStateChanged(bool playing)
		{
		}

		private void HandleRendererError(string error)
		{
		}

		private void OnPlayerErrorReceived(VideoPlayer source, string message)
		{
		}

		private void OnPlayerPrepared(VideoPlayer source)
		{
		}

		public void ShowErrorDialogue(string error)
		{
		}

		private void MuteIfNeeded()
		{
		}

		private void UnmuteIfNeeded()
		{
		}
	}
}
