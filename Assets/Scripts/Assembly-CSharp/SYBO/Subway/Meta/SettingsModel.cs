using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SettingsModel : ModelBase
	{
		public const string FilePath = "user_settings.json";

		[CompilerGenerated]
		private Action m_OnSelectedMusicChanged;

		[CompilerGenerated]
		private Action m_OnSoundSettingsChanged;

		[DataMember]
		public bool MusicEnabled;

		[DataMember]
		public string SelectedMusic;

		[DataMember]
		public string SelectedMusicVersion;

		[DataMember]
		public bool SoundEnabled;

		[DataMember]
		public bool RemindersEnabled;

		[DataMember]
		public bool TopRunFriendsVisible;

		[NonSerialized]
		private bool _tempMuted;

		public override string Identifier => null;

		public override string FileName => null;

		public bool ShouldPlayMusic => false;

		public bool ShouldPlaySFX => false;

		public event Action OnSelectedMusicChanged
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

		public event Action OnSoundSettingsChanged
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

		public void MuteTemporary()
		{
		}

		public void RestoreFromTemporaryMute()
		{
		}

		public void SetMusicEnabled(bool value)
		{
		}

		public void SetSelectedMusic(string value)
		{
		}

		public void SetSoundEnabled(bool value)
		{
		}

		public void SetRemindersEnabled(bool value)
		{
		}

		public void SetTopRunFriendsVisible(bool value)
		{
		}
	}
}
