using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups.CloudSaveComparisonPopupInternal
{
	public class CloudSaveConflictBlock : MonoBehaviour
	{
		public class ConflictBlockPayload
		{
			public string buttonText;

			public string topSpriteName;

			public bool isImprovement;

			public List<CloudSaveProgressCell.CloudSaveProgressCellPayload> cellPayloads;

			public Action onButtonClicked;

			public void OnButtonClicked()
			{
			}
		}

		[SerializeField]
		private CloudSaveProgressCell _cellPrefab;

		[SerializeField]
		private UISprite _banner;

		[SerializeField]
		private FitSpriteToWidget _topIconFitter;

		[SerializeField]
		private UISprite _topIcon;

		[SerializeField]
		private UILabel _bannerTopLabel;

		[SerializeField]
		private UILabel _bannerBottomLabel;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private Layout _cellLayout;

		private ConflictBlockPayload _payload;

		public void Setup(ConflictBlockPayload payload)
		{
		}

		private void SetupBasic()
		{
		}

		[UsedImplicitly]
		public void ButtonClicked()
		{
		}
	}
}
