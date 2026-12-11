using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class UserWarningDropdown : Dropdown
	{
		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _descriptionText;

		[SerializeField]
		private ImageLoader _imageLoader;

		[SerializeField]
		private GameObject _imageContainer;

		private UserWarning _info;

		public void Initialize(UserWarning info)
		{
		}

		public bool Equals(UserWarning info)
		{
			return false;
		}
	}
}
