using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class CharacterHuntManager
	{
		[CompilerGenerated]
		private Action m_OnCharacterHuntProgress;

		[CompilerGenerated]
		private Action m_OnCharacterHuntCompleted;

		public CharacterHuntInstanceData CharacterHuntInstance;

		private readonly List<string> _characterHuntSet;

		private string _characterHuntEventId;

		public string LastCharacterCompleted { get; protected set; }

		public event Action OnCharacterHuntProgress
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

		public event Action OnCharacterHuntCompleted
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

		public Currency GetCharacterHuntSkipCost()
		{
			return null;
		}

		public List<string> GetCharacterSet()
		{
			return null;
		}

		public void Initialize()
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void OnProfileLoaded(ProfileModel profile)
		{
		}

		public void Refresh()
		{
		}

		public void ClearEventData()
		{
		}

		public void ApplyEventData(CharacterSetSelectionData selectionData, TimeSlotStatus status, string eventId)
		{
		}

		private void BuildCharacterHuntSet(CharacterSetSelectionData selectionData)
		{
		}

		public TimeSlotStatus GetCharacterHuntTimeStatus()
		{
			return default;
		}

		public void CharacterHuntLetterPickedUp()
		{
		}

		public void CharacterHuntCharacterSkipped()
		{
		}

		public bool IsCurrentHuntCharacter(string characterId)
		{
			return false;
		}

		public void HandleCharacterHuntRewardClaimed()
		{
		}

		protected void NotifyCharacterHuntCompleted()
		{
		}

		protected void NotifyCharacterHuntProgress()
		{
		}
	}
}
