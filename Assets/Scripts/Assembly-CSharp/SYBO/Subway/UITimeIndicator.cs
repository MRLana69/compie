using System;
using SYBO.Components.Localization.UIIntegration;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class UITimeIndicator : MonoBehaviour
	{
		[SerializeField]
		private Image _backgroundImage;

		[SerializeField]
		private TextMeshProUGUI _textField;

		[SerializeField]
		private TextMeshProLocalized _localizedText;

		[SerializeField]
		private string _prefixKey;

		[SerializeField]
		private Image[] _clockImages;

		[SerializeField]
		private bool _usesLocalTime;

		private TimeSpan _lastTimeSpan;

		private string _lastTimeText;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnLocalizationLoaded()
		{
		}

		public void SetTargetTime(DateTime endTime)
		{
		}

		public void SetTimeSpan(TimeSpan timeSpan)
		{
		}

		private void SetColor(Color backgroundColor)
		{
		}

		private void SetColor(Color backgroundColor, Color textColor)
		{
		}

		public void SetColor(string backgroundRGB, string textRGB)
		{
		}

		private string GetLocalizedTextWithPrefix()
		{
			return null;
		}

		private string GetPrefixText()
		{
			return null;
		}

		private void SetTimeText(string timeText)
		{
		}
	}
}
