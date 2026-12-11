using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class PromoCodesManager
	{
		private const string RedeemCodeAttributionKey = "subway_promo_code";

		[CompilerGenerated]
		private Action<string> m_CodeRedeemed;

		private string _pendingCodeToRedeem;

		public PromoCodeRedeemResult PendingToClaim;

		private Log _logger;

		private bool _lazyClaiming;

		public event Action<string> CodeRedeemed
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

		public bool HasPendingRedeems()
		{
			return false;
		}

		public bool HasPendingClaims()
		{
			return false;
		}

		public void ClearPendingClaims()
		{
		}

		public Task RedeemAllPending()
		{
			return null;
		}

		private void OnAttributionReceived()
		{
		}

		public void ConsumePending()
		{
		}

		private void LazyClaim()
		{
		}

		private Task<PromoCodeRedeemResult> Redeem(string code)
		{
			return null;
		}
	}
}
