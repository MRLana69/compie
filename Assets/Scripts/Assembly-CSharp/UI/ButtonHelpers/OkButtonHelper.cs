using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.ButtonHelpers
{
	public class OkButtonHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _okButtonLabel;

		[CompilerGenerated]
		private Action m_OkButtonClicked;

		public event Action OkButtonClicked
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

		private void OnEnable()
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}
	}
}
