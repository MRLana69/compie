using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeCostWidget : MonoBehaviour
	{
		[SerializeField]
		private ChallengeTravelWidget _travelWidget;

		[SerializeField]
		private StagesIndicatorWidget _stagesIndicatorWidget;

		[SerializeField]
		private GameObject _ticketsInventoryRoot;

		[SerializeField]
		private TextMeshProUGUI _inventoryText;

		private ParticipationCost _participationCost;

		private ChallengeInstanceData _challengeInstance;

		private bool _accessEnabled;

		public void Initialize(ChallengeInstanceData challengeInstance, AccessState state, bool accessEnabled)
		{
		}

		public void UpdateVisuals(AccessState state)
		{
		}

		private void UpdateTicketsInventory()
		{
		}
	}
}
