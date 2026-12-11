using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class TooltipParentContainerBehaviour : MonoBehaviour
	{
		[SerializeField]
		private List<TooltipPrefab> _tooltips;

		public void Add(TooltipPrefab tooltip)
		{
		}

		public void Remove(TooltipPrefab tooltip)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
