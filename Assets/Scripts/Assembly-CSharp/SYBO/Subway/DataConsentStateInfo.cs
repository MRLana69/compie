using System;
using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class DataConsentStateInfo : StateInfo
	{
		public Action OnConsentProvided;

		public bool HandleAttConsent;
	}
}
