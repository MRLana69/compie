using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	[Serializable]
	public class SliceConfig
	{
		[SerializeField]
		private Slice _slice;

		[SerializeField]
		private bool _overrideViewShowTransition;

		[SerializeField]
		private bool _overrideViewHideTransition;

		[SerializeField]
		private TransitionConfig _showTransitionConfig;

		[SerializeField]
		private TransitionConfig _hideTransitionConfig;

		public Slice Slice
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string SliceName => null;

		public bool OverrideViewShowTransition => false;

		public bool OverrideViewHideTransition => false;

		public TransitionConfig ShowTransitionConfig => null;

		public TransitionConfig HideTransitionConfig => null;
	}
}
