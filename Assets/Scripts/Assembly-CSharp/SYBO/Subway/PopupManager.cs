using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class PopupManager
	{
		public const string ExternalPopupRequestAttributionKey = "external_popup_request";

		[CompilerGenerated]
		private Action m_OnExternalPopupRequest;

		private Dictionary<PopupType, ICustomPopupRequirement> _customRequirements;

		private Dictionary<PopupType, PopupOpening> _customOpeningLogic;

		private Dictionary<string, string> _externalPopupRequests;

		public event Action OnExternalPopupRequest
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

		public void Initialize()
		{
		}

		private void OnAttributionReceived()
		{
		}

		private void AddOrReplaceExternalPopupRequest(string key, string value)
		{
		}

		public bool HasAnyExternalPopupRequests()
		{
			return false;
		}

		public bool HasExternalPopupRequest(string id)
		{
			return false;
		}

		public string GetExternalPopupRequest(string id)
		{
			return null;
		}

		public void RemoveExternalPopupRequest(string id)
		{
		}

		public PopupCollection GetEligiblePopups(PopupPlacement flags)
		{
			return null;
		}

		private void AddPopups(PopupPlacement flags, PopupPlacement check, List<PopupEntry> output, PopupCollection result, PopupEntry[] entries)
		{
		}

		public void ShowSpecific(PopupPlacementType placementType, object extraData = null)
		{
		}

		public void ShowSpecific(PopupType type, object extraData = null)
		{
		}

		public bool TryShowSpecific(PopupType type, PopupPlacement placement, object extraData = null)
		{
			return false;
		}

		public void Open(PopupEntry entry, object extraData = null)
		{
		}

		private void AddEligableFor(List<PopupEntry> output, PopupEntry[] popups, PopupPlacement placement)
		{
		}

		private bool IsEntryValid(PopupEntry entry, PopupPlacement placement)
		{
			return false;
		}

		private void UpdateSeenInfo(PopupEntry entry)
		{
		}

		private void ShowPopup(PopupEntry entry, object extraData = null)
		{
		}

		private bool CanSee(PopupSeenInfo info, PopupEntry entry, DateTime nowTime)
		{
			return false;
		}

		public void MarkAsSeen(PopupType type, bool time, bool count)
		{
		}

		public void MarkAsSeen(PopupSeenInfo info, bool time, bool count)
		{
		}

		public bool Validate(PopupPlacement placementType, PopupType type)
		{
			return false;
		}
	}
}
