using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class ViewportCatcher : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _areaToCatchRect;

		[SerializeField]
		private RectTransform _viewPortRect;

		private Camera _renderCamera;

		private bool _insideViewport;

		private Action<bool> _onInViewport;

		public void SetRenderElements(Camera renderCamera, Action<bool> onInViewport = null)
		{
		}

		public bool IsInsideViewport()
		{
			return false;
		}

		private void Update()
		{
		}
	}
}
