using System;
using System.Collections.Generic;

namespace SYBO.Subway.App
{
	public class AppServicesSettings
	{
		[AppServiceSettingId]
		public AppServiceSettings MailBox;

		[AppServiceSettingId]
		public AppServiceSettings IAP;

		[AppServiceSettingId]
		public AppServiceSettings Profile;

		[AppServiceSettingId]
		public AppServiceSettings PromoCodes;

		[AppServiceSettingId]
		public AppServiceSettings TopRun;

		[AppServiceSettingId]
		public AppServiceSettings Friends;

		[AppServiceSettingId]
		public AppServiceSettings Challenges;

		[AppServiceSettingId]
		public AppServiceSettings DataProtection;

		[NonSerialized]
		private Dictionary<string, AppServiceSettings> _cache;

		public AppServiceSettings Get(string key)
		{
			return null;
		}
	}
}
