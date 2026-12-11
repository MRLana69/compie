using System.Collections.Generic;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class BoardDataCollection
	{
		[DataMember]
		public DefaultBoardsData DefaultBoards;

		[DataMember]
		public Dictionary<string, BoardData> Boards;

		public bool BoardExists(string boardId)
		{
			return false;
		}

		public BoardData GetBoard(string boardId)
		{
			return null;
		}

		public void AddBoardsData(BoardData[] data)
		{
		}

		public void AddBoardsData(BoardData[] data, BoardDataCollection collection)
		{
		}
	}
}
