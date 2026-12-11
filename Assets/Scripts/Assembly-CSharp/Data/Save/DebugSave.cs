namespace Data.Save
{
	public class DebugSave : DataManager<DebugSave>
	{
		public static SaveDataStrings debug_saveData
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static int overridePerformanceLevel
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static bool disableAdSystem
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool useLocalTimeInsteadOfServerTime
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
