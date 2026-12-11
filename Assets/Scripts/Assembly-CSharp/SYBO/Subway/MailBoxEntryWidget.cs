using System;
using SYBO.Common;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MailBoxEntryWidget : UIRecycleScrollingElement
	{
		public Action<Mail> OnClicked;

		[SerializeField]
		private TMP_Text _titleText;

		[SerializeField]
		private TMP_Text _sentDate;

		[SerializeField]
		private TMP_Text _expiresIn;

		[SerializeField]
		private GameObject _expiresInContainer;

		[SerializeField]
		private GameObject[] _unreadObjects;

		[SerializeField]
		private ImageLoader _iconLoader;

		public Mail Data { get; protected set; }

		public void InitializeButton(Mail mail)
		{
		}

		private string GetIcon()
		{
			return null;
		}

		private void OnStateChanged()
		{
		}

		public void HandleOnClicked()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
