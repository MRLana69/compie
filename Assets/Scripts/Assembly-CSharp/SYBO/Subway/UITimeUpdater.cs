using System;
using System.Runtime.CompilerServices;
using SYBO.Components.Localization.UIIntegration;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class UITimeUpdater : MonoBehaviour
	{
		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private TextMeshProLocalized _timerText;

		[SerializeField]
		private bool _usesLocalTime;

		private int _lastSecondsLeft;

		private string _textKey;

		private DateTime _endTime;

		private TimeSpan _lastTimeSpan;

		private string _timeText;

		[CompilerGenerated]
		private Action m_OnTimeExpired;

		private DateTime LocalTime => default;

		public bool UpdateTimer { get; set; }

		public event Action OnTimeExpired
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLocalizationLoaded()
		{
		}

		public void Init(DateTime endTime, bool showBackground = true, string textKey = null, bool updateTimer = true, bool usesLocalTime = false)
		{
		}

		private void SetTargetTime(DateTime endTime)
		{
		}

		private void SetTimeSpan(TimeSpan timeSpan)
		{
		}

		private string UpdateTextTime()
		{
			return null;
		}

		private void Update()
		{
		}

		public void SetColor(string textRGB)
		{
		}
	}
}
