using System;
using UnityEngine;

namespace SYBO.Components.Localization.UIIntegration
{
	public abstract class BaseLocalized : MonoBehaviour
	{
		public abstract void SetTextDirectly(string text);
	}
	public abstract class BaseLocalized<T> : BaseLocalized where T : UnityEngine.Object
	{
		[SerializeField]
		private bool _isSetAtRuntime;

		[SerializeField]
		private string _key;

		[HideInInspector]
		[SerializeField]
		protected T _textField;

		private Func<string> _text;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		[Obsolete]
		public void SetKey(string key)
		{
		}

		public void SetText(Func<string> text)
		{
		}

		public void Clean()
		{
		}

		public void UpdateText()
		{
		}

		protected abstract void SetLocalizedText(string value);

		private void OnLocalizationLoaded()
		{
		}
	}
}
