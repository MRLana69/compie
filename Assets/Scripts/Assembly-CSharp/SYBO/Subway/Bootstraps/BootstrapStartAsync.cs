using System.Collections.Generic;
using SYBO.Subway.UI;
using SYBO.Subway.UI.Schemas;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	public class BootstrapStartAsync : SceneBootstrapAsync
	{
		[SerializeField]
		private Dropdown[] _dropdownsWidgets;

		[SerializeField]
		private List<FlyingSpriteSetup> _flyingSpritesSetups;

		[SerializeField]
		private List<TooltipMapping> _tooltipMapping;

		[SerializeField]
		private List<PickupDecorationMapping> _pickupDecorationMappings;

		[SerializeField]
		private UIColorSchemaCollection _uiSchemas;

		[SerializeField]
		private TopMenuBar _topBarPrefab;

		protected override void Start()
		{
		}
	}
}
