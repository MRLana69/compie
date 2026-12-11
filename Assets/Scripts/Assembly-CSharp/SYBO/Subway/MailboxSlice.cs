using System.Collections.Generic;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MailboxSlice : Slice
	{
		[SerializeField]
		private MailBoxEntryWidget _entryPrefab;

		[SerializeField]
		private Transform _entriesRoot;

		[SerializeField]
		private GameObject _noMessagesLegend;

		private List<MailBoxEntryWidget> _entries;

		protected override void Awake()
		{
		}

		private void OnMailUpdated()
		{
		}

		public override void PrepareShow()
		{
		}

		private void FillList()
		{
		}

		private void HandleOnSelect(Mail mail)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
