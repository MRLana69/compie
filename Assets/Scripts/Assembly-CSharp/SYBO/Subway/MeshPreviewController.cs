using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class MeshPreviewController : MonoBehaviour
	{
		[SerializeField]
		private MeshCharacterPreview _characterWidget;

		[SerializeField]
		private MeshBoardPreview _boardWidget;

		[SerializeField]
		private MeshTokenBoostPreview _tokenBoostWidget;

		[SerializeField]
		private Camera _renderCamera;

		public void ShowFromRewardItem(ProductData product)
		{
		}
	}
}
