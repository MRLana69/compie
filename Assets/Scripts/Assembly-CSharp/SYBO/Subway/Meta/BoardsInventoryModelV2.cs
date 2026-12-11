using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class BoardsInventoryModelV2 : ModelBase
	{
		[DataMember]
		public string SelectedBoard;

		[DataMember]
		public Dictionary<string, OwnedBoardEntryV1> OwnedBoards;

		public override string Identifier => null;

		public override string FileName => null;
	}
}
