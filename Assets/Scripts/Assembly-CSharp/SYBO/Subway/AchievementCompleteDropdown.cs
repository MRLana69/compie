using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AchievementCompleteDropdown : Dropdown
	{
		private const string CompleteText = "complete";

		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _descriptionText;

		[SerializeField]
		private Image _tierImage;

		public void Initialize(Achievement achievement)
		{
		}
	}
}
