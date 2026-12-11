using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class AnimationPropagator : MonoBehaviour
	{
		[SerializeField]
		private List<SlicePanel> _associatedPanels;

		[SerializeField]
		private List<RootPropagator> _propagators;
	}
}
