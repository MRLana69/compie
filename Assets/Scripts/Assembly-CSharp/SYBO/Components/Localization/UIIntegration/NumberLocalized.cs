using System;
using TMPro;
using UnityEngine;

namespace SYBO.Components.Localization.UIIntegration
{
	public class NumberLocalized : MonoBehaviour
	{
		private Color DefaultColor;

		[SerializeField]
		private TMP_Text _textField;

		private IFormattable _value;

		private string _format;

		private Color _color;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetValue(IFormattable value)
		{
		}

		public void SetValue(IFormattable value, string format)
		{
		}

		public void SetFormat(string format)
		{
		}

		public void SetColor(Color color)
		{
		}

		private void UpdateText()
		{
		}

		private void OnLocalizationLoaded()
		{
		}
	}
}
