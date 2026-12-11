using UnityEngine;

namespace UI
{
	public class UICameraScreenClipping : MonoBehaviour
	{
		private const float SCREEN_WIDTH = 326f;

		private const float POPUP_WIDTH = 274f;

		private Rect previousRect;

		[SerializeField]
		private bool _setClippingOnStart;

		private void Start()
		{
		}

		public void CalculateClipping(bool popupSizedClip)
		{
		}

		public void ResetClipping()
		{
		}
	}
}
