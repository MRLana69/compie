using System;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;

namespace SYBO.Subway.Managers
{
	public class QualitySettingsManager : SingletonMonoBehaviour<QualitySettingsManager>
	{
		public class QualityTypeChangedEventArgs : EventArgs
		{
			public QualityType QualityType { get; internal set; }

			public QualityTypeChangedEventArgs(QualityType qualityType)
			{
			}
		}

		private const string _QUALITY_LEVEL_NAME_GOOD = "Good";

		private const string _QUALITY_LEVEL_NAME_DEMO_VIDEO_MODE = "Demo Video Mode";

		[CompilerGenerated]
		private EventHandler<QualityTypeChangedEventArgs> m_OnQualityTypeChanged;

		public event EventHandler<QualityTypeChangedEventArgs> OnQualityTypeChanged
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

		protected override void SubclassInitialize()
		{
		}

		public void SetQualityType(QualityType qualityType)
		{
		}

		private int GetQualityLevelIntFromName(string qualityLevelName)
		{
			return 0;
		}

		private bool HasQualityLevelIntFromName(string qualityLevelName)
		{
			return false;
		}

		private void SetQualityLevel(int qualityLevel)
		{
		}

		private void SetQualityLevel(string qualityLevelName)
		{
		}

		private void DebugLogQualitySettings(string callingMethodName)
		{
		}

		private void RaiseOnQualityLevelChanged(QualityTypeChangedEventArgs e)
		{
		}
	}
}
