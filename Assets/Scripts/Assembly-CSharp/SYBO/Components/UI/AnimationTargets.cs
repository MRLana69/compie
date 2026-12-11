using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class AnimationTargets : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _defaultPanel;

		[SerializeField]
		private List<RectTransform> _allTargets;

		public RectTransform DefaultTarget => null;

		public List<RectTransform> AllTargets => null;

		public void ResetAnimationTargets()
		{
		}
	}
}
