using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonInfoWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private TextMeshProLocalized _descriptionText;

		public virtual void Init(string headerKey, string descKey)
		{
		}
	}
}
