using UnityEngine;

namespace UI.Helpers
{
	public class FirstPurchaseBonusStoreHelper : MonoBehaviour
	{
		private float FIRST_PURCHASE_BONUS_STATIC_OBJECTS_HEIGHT;

		private float FIRST_PURCHASE_BONUS_TOP_STATIC_OBJECTS_HEIGHT;

		[SerializeField]
		private ScrollViewHeightResizer _scrollViewHeightResizer;

		private float _staticObjectsHeightStartValue;

		private float _topStaticObjectsHeightStartValue;

		private bool _hasSetSafeAreaOffsetsIfNecessary;

		private void OnFirstPurchaseBonusBecameInactive()
		{
		}

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void SetPropertiesNeededForFirstPurchaseBonus()
		{
		}

		private void ResetProperties()
		{
		}
	}
}
