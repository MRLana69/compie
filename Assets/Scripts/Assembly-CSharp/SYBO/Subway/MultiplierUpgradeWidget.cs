using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MultiplierUpgradeWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _textLocalized;

		[SerializeField]
		private GameObject _graphics;

		[SerializeField]
		private GameObject _background;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private bool _autoShow;

		[SerializeField]
		private bool _forceEnabled;

		[SerializeField]
		private ModifierSubType _modifierSubType;

		private ProductData _overrideProduct;

		private void Awake()
		{
		}

		public void Show()
		{
		}

		private string GetMultiplierText()
		{
			return null;
		}

		private void OnUpgradesChanged()
		{
		}

		public void ForceShowProduct(string productId, ModifierSubType subType)
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
		{
		}

		private void SetState(bool state)
		{
		}

		private int GetShownValue()
		{
			return 0;
		}

		private void OnDestroy()
		{
		}
	}
}
