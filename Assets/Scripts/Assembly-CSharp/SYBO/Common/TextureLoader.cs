using SYBO.Subway.AssetManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Common
{
	public class TextureLoader : AbstractAssetLoaderBehavior<Texture2D>
	{
		[SerializeField]
		private Image _spinner;

		[SerializeField]
		private RawImage _image;

		private Color _originalColor;

		private Color _loadingColor;

		private Texture2D _defaultImage;

		private bool _active;

		private RectTransform _spinnerTransform;

		private float _rotation;

		protected override void OnAwake()
		{
		}

		protected override void OnRequestStarted()
		{
		}

		protected override void OnRequestStopped()
		{
		}

		protected override void OnRequestSuccess(Texture2D asset)
		{
		}

		protected override void OnRequestError()
		{
		}

		public void Request(string imageId, Texture2D defaultImage)
		{
		}

		private void GetOriginalColor()
		{
		}

		private void ToogleSpinner(bool activate)
		{
		}

		private void Update()
		{
		}

		protected override void OnInnerEnabled()
		{
		}

		protected override void OnInnerDisabled()
		{
		}
	}
}
