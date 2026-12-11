using System;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopRunHeader : MonoBehaviour
	{
		private const string WeekKey = "ui.toprun.week";

		private const string TimeLeftKey = "ui.toprun.timeLeft";

		private const string DaysKey = "ui.time.dayPlural";

		[SerializeField]
		private TMP_Text _countryNameLabel;

		[SerializeField]
		private GameObject _weekBannerGroup;

		[SerializeField]
		private TMP_Text _weekLabel;

		[SerializeField]
		private TMP_Text _weekEndTime;

		[SerializeField]
		private Color _daysLeftColor;

		private TopRunGroup _topRunGroup;

		private TimeSpan _previousTimeLeft;

		[SerializeField]
		private ImageLoader _loader;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLocalizationChanged()
		{
		}

		public void SetHeaderInfo(TopRunGroup group = null)
		{
		}

		public void HideTimeInfo()
		{
		}

		private void UpdateTimeLeftText()
		{
		}

		private bool GetTimeLeftText(TimeSpan timeLeft, out string result)
		{
			result = null;
			return false;
		}

		private void Update()
		{
		}
	}
}
