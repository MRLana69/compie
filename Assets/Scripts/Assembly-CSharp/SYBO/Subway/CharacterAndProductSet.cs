using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	[Serializable]
	public class CharacterAndProductSet
	{
		public CharacterData Character;

		public Dictionary<string, ProductData> Products;
	}
}
