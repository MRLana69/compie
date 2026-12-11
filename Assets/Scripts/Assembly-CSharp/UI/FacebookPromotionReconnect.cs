using System;
using UnityEngine;

namespace UI
{
	public class FacebookPromotionReconnect : MonoBehaviour
	{
		public class ReconnectPayload
		{
			public Action clickedAction;

			public int panelOffset;
		}

		[SerializeField]
		private GameObject _loginButton;

		[SerializeField]
		private UILabel _warningLabel;

		[SerializeField]
		private DinoLogoCharacterHelper _dinoLogoPrefab;

		[SerializeField]
		private UIWidget _modelContainer;

		private DinoLogoCharacterHelper _dino;

		public void Init(ReconnectPayload payload)
		{
		}

		private void CreateDinoLogo(int subPanelOffset)
		{
		}
	}
}
