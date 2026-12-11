using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class AdUserDataButton : SYBOButton
	{
		[SerializeField]
		private TextMeshProUGUI _labelUserData;

		private string _userDataString;

		private void Start()
		{
		}

		protected override void Clicked()
		{
		}
	}
}
