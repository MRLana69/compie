using UnityEngine;

namespace SYBO.Subway
{
	public abstract class MeshPreview<TData> : MonoBehaviour
	{
		[SerializeField]
		protected Transform _graphicsParent;

		[SerializeField]
		protected Transform _modelRoot;

		protected abstract IContentRenderImage RenderImage { get; }

		public abstract void SetData(TData data);

		public void SetRenderCamera(Camera renderCamera)
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}
	}
}
