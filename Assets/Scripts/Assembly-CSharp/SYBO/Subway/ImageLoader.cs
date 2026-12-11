using SYBO.Subway.AssetManagement;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ImageLoader : AbstractAssetLoaderBehavior<Sprite>
	{
		[SerializeField]
		private Image _spinner;

		[SerializeField]
		private Image _image;

		private Color _originalColor;

		private Color _loadingColor;

		private Sprite _defaultImage;

		private bool _active;

		private RectTransform _spinnerTransform;

		private float _rotation;

		protected override void OnAwake()
		{
		}

		protected override void OnInnerEnabled()
		{
		}

		protected override void OnInnerDisabled()
		{
		}

		protected override void OnRequestStarted()
		{
		}

		protected override void OnRequestStopped()
		{
		}

		protected override void OnRequestSuccess(Sprite asset)
		{
		}

		protected override void OnRequestError()
		{
		}

		public void Request(string imageId, Sprite defaultImage)
		{
		}

		public void Clear()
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
	}
}
