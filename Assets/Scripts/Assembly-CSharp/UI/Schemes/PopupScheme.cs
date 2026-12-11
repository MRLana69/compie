using System.Collections.Generic;
using UnityEngine;

namespace UI.Schemes
{
	public class PopupScheme : MonoBehaviour
	{
		private enum Size
		{
			Medium = 0,
			Large = 1
		}

		private struct CustomSetup
		{
			public Color32? backgroundColor;

			public int? maxHeight;
		}

		[SerializeField]
		private Size _size;

		[SerializeField]
		private UISprite _bgFill;

		[SerializeField]
		private UISprite _bgOutline;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _closeButton;

		private const int WIDTH_LARGE = 300;

		private const int WIDTH_MEDIUM = 280;

		private const int HEIGHT_MAX = 432;

		private readonly Vector4 _outlineAnchor;

		private Dictionary<string, CustomSetup> _customSetup;

		private const int ANCHOR_LEFT = 0;

		private const int ANCHOR_RIGHT = 1;

		private const int ANCHOR_BOTTOM = 0;

		private const int ANCHOR_TOP = 1;

		private bool TryFindChild(Transform trans, out Transform child, params string[] names)
		{
			child = null;
			return false;
		}

		private void ResetReferences()
		{
		}

		private void SetupBg()
		{
		}

		private void DestroyStretchAndAnchorIfExists(Component obj)
		{
		}

		private void SetAnchorsRegular(UIWidget widget, Transform target, float left, float right, float bottom, float top)
		{
		}

		private void RemoveAnchors(UIWidget widget)
		{
		}

		private void SetupBgOutline()
		{
		}

		private void SetupBgFill()
		{
		}

		private void SetupCloseButton()
		{
		}

		private bool IsSamePanel(UIWidget widget)
		{
			return false;
		}
	}
}
