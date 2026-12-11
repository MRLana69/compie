using System;
using System.Collections;
using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Calendar;
using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class CalendarPopupSlice : Slice
	{
		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private GameObject _ribbonBackground;

		[SerializeField]
		private ImageLoader _topImageLoader;

		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _bodyText;

		[SerializeField]
		private GameObject _regularRewardWidgetPrefab;

		[SerializeField]
		private MegaRewardWidget _megaRewardWidget;

		[SerializeField]
		private Transform _calendarGridRoot;

		[SerializeField]
		private GameObject _completedStateRoot;

		[SerializeField]
		private GameObject _completedStateBackgroundImage;

		[SerializeField]
		private TMP_Text _completedStateText;

		[SerializeField]
		private UIElementColorReceiver _colorSchemaReceiver;

		[SerializeField]
		private GridLayoutGroup _gridLayoutGroup;

		private CalendarInstanceData _calendarInstance;

		private List<DailyRewardWidget> _regularRewards;

		private CalendarWidgetColorSchema _colorSchema;

		private float _expirationCheck;

		private DateTime _deactivationTime;

		public override void PrepareShow()
		{
		}

		private void HandleRewardClaimed()
		{
		}

		private void Refresh(bool init = false)
		{
		}

		private IEnumerator ShowCompletedDelayed()
		{
			return null;
		}

		private void Populate()
		{
		}

		private void RefreshMegaReward(CalendarInstanceData calendarInstance, bool init)
		{
		}

		public override void PrepareHide()
		{
		}

		private CalendarWidgetColorSchema GetSchema()
		{
			return null;
		}

		private void TryApplyColorSchema()
		{
		}

		private void ClosePopup()
		{
		}

		private void Update()
		{
		}
	}
}
