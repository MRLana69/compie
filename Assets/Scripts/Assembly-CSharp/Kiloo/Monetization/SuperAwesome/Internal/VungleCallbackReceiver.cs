using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Monetization.AdBridgeCommon;

namespace Kiloo.Monetization.SuperAwesome.Internal
{
	public class VungleCallbackReceiver : AdBridgeCallbackReceiver
	{
		[CompilerGenerated]
		private VungleInitialized m_onInitialized;

		public event VungleInitialized onInitialized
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

		[UsedImplicitly]
		private void CallbackOnInitialized(string result)
		{
		}

		private void OnInitialized(bool success)
		{
		}
	}
}
