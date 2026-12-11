using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class StackedMultiplierListWidget : MonoBehaviour
	{
		[SerializeField]
		private UIElementSpawner _spawner;

		[SerializeField]
		private ScoreMultiplierInfoWidget _basePrefab;

		[SerializeField]
		private EventScoreMultiplierWidget _eventMultiplierPrefab;

		[SerializeField]
		private bool _deactivateOnEmpty;

		private List<ScoreMultiplierInfoWidget> _instantiatedMultipliers;

		public void SetData(IReadOnlyList<AddedScoreMultiplier> multipliers)
		{
		}

		public void Cleanup()
		{
		}

		private ScoreMultiplierInfoWidget GetPrefabForMultiplier(AddedScoreMultiplier multiplier)
		{
			return null;
		}
	}
}
