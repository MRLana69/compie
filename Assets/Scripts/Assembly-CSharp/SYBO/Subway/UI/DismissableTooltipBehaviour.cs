using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class DismissableTooltipBehaviour : MonoBehaviour
	{
		[SerializeField]
		private DetectClickWidget _clickDetection;

		[SerializeField]
		private TooltipPrefab _tooltip;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
