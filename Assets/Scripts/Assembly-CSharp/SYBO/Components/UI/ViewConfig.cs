using System.Collections.Generic;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.Components.UI
{
	[CreateAssetMenu]
	public class ViewConfig : ScriptableObject
	{
		private const string Name = "ViewConfig";

		[SerializeField]
		private ViewOcclusion _occlusion;

		[SerializeField]
		private bool _hidePrevious;

		[SerializeField]
		private bool _blockInteractionDuringTransition;

		[SerializeField]
		private TransitionConfig _showTransitionConfig;

		[SerializeField]
		private TransitionConfig _hideTransitionConfig;

		[SerializeField]
		private List<SliceConfig> _sliceConfigList;

		[SerializeField]
		private BaseViewBackground _customBackground;

		[SerializeField]
		private bool _topBarVisible;

		[SerializeField]
		private TopBarElementsVisibility _topBarElements;

		[SerializeField]
		private DefaultNavigationContextBase[] _defaultContexts;

		[SerializeField]
		private List<Object> _explicitDependencies;

		public DefaultNavigationContextBase[] DefaultContexts => null;

		public ViewOcclusion Occlusion
		{
			get
			{
				return ViewOcclusion.None;
			}
			set
			{
			}
		}

		public BaseViewBackground CustomBackground => null;

		public bool TopBarVisible => false;

		public TopBarElementsVisibility TopBarElements => (TopBarElementsVisibility)0;

		public bool HidePrevious => false;

		public bool BlockInteractionDuringTransition => false;

		public List<SliceConfig> SliceConfigList => null;

		public TransitionConfig ShowTransitionConfig => null;

		public TransitionConfig HideTransitionConfig => null;
	}
}
