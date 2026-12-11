using UnityEngine;

namespace SYBO.Subway
{
	public class DataConsentSensitiveUIElement : MonoBehaviour
	{
		private enum VisibilityType
		{
			Default = 0,
			OnlyOnReduced = 1,
			OnlyOnFull = 2,
			OnlyOnReducedAboveLegalAge = 3
		}

		[SerializeField]
		private GameObject _visibleRoot;

		[SerializeField]
		private VisibilityType _visibility;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void UpdateVisibility()
		{
		}

		private void HandleConsentStatusChanged()
		{
		}

		private bool ShouldBeDisplayed()
		{
			return false;
		}
	}
}
