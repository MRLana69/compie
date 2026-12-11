using JetBrains.Annotations;
using UnityEngine;

namespace UI.Helpers
{
	public class LocalizationTitleHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subTitle;

		[SerializeField]
		private string _titleStringId;

		[SerializeField]
		private string _subTitleStringId;

		[UsedImplicitly]
		[SerializeField]
		private int _titleStringIdIndex;

		[UsedImplicitly]
		[SerializeField]
		private int _subTitleStringIdIndex;

		private void OnEnable()
		{
		}
	}
}
