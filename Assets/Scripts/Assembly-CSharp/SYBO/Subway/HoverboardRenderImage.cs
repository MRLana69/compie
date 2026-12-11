using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardRenderImage : MonoBehaviour, IContentRenderImage
	{
		[SerializeField]
		private RenderImage _renderImage;

		[SerializeField]
		private Transform _boardModelRoot;

		[SerializeField]
		private Transform _boardModelParent;

		[SerializeField]
		private GameObject _thinkingOverlay;

		[SerializeField]
		private BoardPurpose _boardPurpose;

		[SerializeField]
		private MenuModelPlacement _placement;

		[SerializeField]
		private bool _renderOneFrame;

		private Transform _modelRoot;

		private HoverboardLoader _loader;

		private BoardController _boardController;

		public BoardUpgradeIdentifier CurrentBoard { get; protected set; }

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public void ShowBoard(BoardUpgradeIdentifier boardIdentifier)
		{
		}

		private void HandleOnHoverboardLoaded()
		{
		}

		public void Cleanup()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
