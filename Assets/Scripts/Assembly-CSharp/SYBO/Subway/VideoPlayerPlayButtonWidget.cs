using SYBO.Common;
using SYBO.CrossPromo.Render;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class VideoPlayerPlayButtonWidget : MonoBehaviour
	{
		[SerializeField]
		private VideoXpRenderer _renderer;

		[SerializeField]
		private Button _playButton;

		[SerializeField]
		private GameObject _playIcon;

		[SerializeField]
		private GameObject _previewContainer;

		[SerializeField]
		private TextureLoader _textureLoader;

		[SerializeField]
		private GameObject _textureLoaderContainer;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private GameObject _imageLoaderContainer;

		private bool _allowReplay;

		private bool _active;

		private bool _hasEnded;

		private void Awake()
		{
		}

		private void OnVideoCompleted()
		{
		}

		private void OnVideoLoaded()
		{
		}

		private void OnPlayClick()
		{
		}

		public void ForcePlayClick()
		{
		}

		public void InitializeUrl(string id, string url, bool allowReplay)
		{
		}

		public void InitializeAddressables(string assetId, bool allowReplay)
		{
		}

		private void OnDestroy()
		{
		}

		public void SetButtonActiveState(bool newState)
		{
		}
	}
}
