using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntTokenRenderImage : MonoBehaviour, IContentRenderImage
	{
		[SerializeField]
		private RenderImage _renderImage;

		[SerializeField]
		private SeasonHuntTokenLoader _tokenLoader;

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public void LoadToken()
		{
		}

		private void OnTokenLoaded()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
