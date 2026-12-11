using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	public class StaticImageLoader : ImageLoader
	{
		[SerializeField]
		[AssetId]
		private string _imageId;

		protected override void OnInnerEnabled()
		{
		}
	}
}
