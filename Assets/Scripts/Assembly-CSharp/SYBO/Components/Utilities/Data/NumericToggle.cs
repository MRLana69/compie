using System;
using UnityEngine;

namespace SYBO.Components.Utilities.Data
{
	[Serializable]
	public abstract class NumericToggle
	{
		public const string DefaultMessage = "(Default)";

		public const int UnsetInt = -1;

		[SerializeField]
		private bool _isEnabled;

		[HideInInspector]
		private bool _isEnabledOriginal;

		[SerializeField]
		[HideInInspector]
		private string _inspectorMessage;

		[SerializeField]
		[HideInInspector]
		private string _inspectorMessageOriginal;

		[SerializeField]
		[HideInInspector]
		private bool _showInspectorMessage;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsEnabledOriginal
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public string InspectorMessage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string InspectorMessageOriginal
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool ShowInspectorMessage
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected abstract bool IsOriginalValue();

		public virtual void OnChanged()
		{
		}
	}
}
