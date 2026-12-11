using System.Collections.Generic;
using SYBO.Components.Pooling;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class TooltipManager
	{
		private static int TooltipInstanceId;

		private SpawnPool _pool;

		private Dictionary<TooltipLocation, TooltipBehavior> _activeBehaviors;

		private Dictionary<TooltipIdentifier, TooltipPrefab> _mappings;

		private List<TooltipPrefab> _activeTooltips;

		public void Initialize()
		{
		}

		public void RegisterMe(TooltipBehavior behavior)
		{
		}

		public void UnregisterMe(TooltipBehavior behavior)
		{
		}

		public void HideMe(TooltipPrefab tooltip)
		{
		}

		public void MarkAsSeen(TooltipBehavior tooltip, bool Remove)
		{
		}

		public void HideTooltips(string contextName)
		{
		}

		public void TryShowTooltips(string contextName)
		{
		}

		private bool CanShow(TooltipEntry entry)
		{
			return false;
		}

		public int ForceShowTooltip(TooltipIdentifier identifier, Transform anchorPoint, Transform container, TooltipData data)
		{
			return 0;
		}

		public void SetMapping(IEnumerable<TooltipMapping> mappingList)
		{
		}

		public void HideTooltip(int tooltipInstanceId)
		{
		}
	}
}
