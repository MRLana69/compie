using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class RunHintVisualController : MonoBehaviour
	{
		[SerializeField]
		private UIAnimation _uiAnimation;

		[SerializeField]
		private string _showAnimationName;

		[SerializeField]
		private string _idleAnimationName;

		[SerializeField]
		private string _hideAnimationName;

		public void Show(Action callback = null)
		{
		}

		public void Hide(Action callback)
		{
		}
	}
}
