using SYBO.Subway.Placeholders;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class AnimationPlaceholderInitializer : MonoBehaviour, IPlaceholderInitializer
	{
		[SerializeField]
		private AnimationInitializer.Config _config;

		public void Initialize(Placeholder parent, Transform spawnedObject)
		{
		}
	}
}
