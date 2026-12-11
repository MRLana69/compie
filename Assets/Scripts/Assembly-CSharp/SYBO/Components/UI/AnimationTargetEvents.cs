using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class AnimationTargetEvents : MonoBehaviour
	{
		public Action OnAnimateInDone;

		public Action OnAnimateOutDone;

		public void FireAnimateInDoneEvent()
		{
		}

		public void FireAnimateOutDoneEvent()
		{
		}
	}
}
