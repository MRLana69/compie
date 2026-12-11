using System;
using SYBO.Common;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CurrencyVariableMapping
	{
		public CurrencyType Type;

		public IntVariable CurrencyVariable;
	}
}
