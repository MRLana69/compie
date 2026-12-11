using SYBO.Components.Pooling;
using SYBO.Components.Utilities;
using SYBO.Subway;
using UnityEngine;

namespace SYBO.Components.UI
{
	[ExecuteInEditMode]
	public class UIManager : SingletonMonoBehaviour<UIManager>
	{
		private ViewConfigId _startView;

		[SerializeField]
		private NavigationManager _navigationManager;

		[SerializeField]
		private InteractionBlocker _interactionBlocker;

		[SerializeField]
		private DropdownPanel _dropdownPanel;

		[SerializeField]
		private FlyingSpriteController _flyingSpriteController;

		[SerializeField]
		private UIColorSchemaProvider _schemas;

		[SerializeField]
		private SpawnPool _tooltipSpawnPool;

		public NavigationManager NavigationManager => null;

		public InteractionBlocker InteractionBlocker => null;

		public DropdownPanel DropdownPanel => null;

		public TopMenuBar TopBar => null;

		public FlyingSpriteController FlyingSprite => null;

		public UIColorSchemaProvider Schemas => null;

		public SpawnPool TooltipSpawnPool => null;

		public override bool IsSavedInHierarchy
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void StartUISystemsWithView(ViewConfigId view)
		{
		}

		public void StartUISystemsSilentWithView(ViewConfigId view)
		{
		}

		public void StartUISystems(bool startSilent = false)
		{
		}

		private void OnAbsInitialized()
		{
		}

		private void StartNavigation()
		{
		}
	}
}
