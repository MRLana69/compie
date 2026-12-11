using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class BoardsInventoryModelV1 : ModelBase
	{
		[DataMember]
		public string SelectedBoard;

		[DataMember]
		public List<OwnedBoardEntryV1> OwnedBoards;

		public override string Identifier => null;

		public override string FileName => null;
	}
}
