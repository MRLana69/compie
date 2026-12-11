using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyBoardsInventory
	{
		[DataMember]
		public string SelectedBoard;

		[DataMember]
		public List<OwnedBoardEntryV1> OwnedBoards;
	}
}
