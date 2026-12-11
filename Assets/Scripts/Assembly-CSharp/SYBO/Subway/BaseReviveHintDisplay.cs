using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class BaseReviveHintDisplay : MonoBehaviour
	{
		[SerializeField]
		protected GameObject _visualsRoot;

		[SerializeField]
		protected TextMeshProUGUI _headerText;

		[SerializeField]
		protected TextMeshProUGUI _descriptionText;

		protected MilestoneProvider _provider;

		public virtual void SetData(MilestoneProvider provider)
		{
		}

		protected virtual void UpdateVisuals()
		{
		}

		private void UpdateTexts()
		{
		}

		protected virtual void UpdateHeader()
		{
		}

		protected virtual void UpdateDescription()
		{
		}

		public void SetActive(bool active)
		{
		}

		protected bool HasMilestoneData()
		{
			return false;
		}
	}
}
