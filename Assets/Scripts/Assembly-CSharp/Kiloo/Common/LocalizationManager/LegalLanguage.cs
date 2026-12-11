using System;
using System.Collections.Generic;
using System.Globalization;
using NaughtyAttributes;
using UnityEngine;

namespace Kiloo.Common.LocalizationManager
{
	[CreateAssetMenu]
	public class LegalLanguage : ScriptableObject
	{
		[Serializable]
		public class Term
		{
			public string key;

			public string value;
		}

		[ReadOnly]
		public string id;

		[SerializeField]
		private string _localeId;

		public List<string> affectedLocales;

		[SerializeField]
		private string _pasteLocaleList;

		[SerializeField]
		[ResizableTextArea]
		private string _pasteTermValues;

		public List<Term> terms;

		// C# has no syntax for parameterized property 'Item'.
		public string get_Item(string key)
		{
			return null;
		}

		public CultureInfo GetCulture()
		{
			return null;
		}

		private void ImportLocalePaste()
		{
		}

		private void ImportValuePaste()
		{
		}

		private void OnValidate()
		{
		}
	}
}
