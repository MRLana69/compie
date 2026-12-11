using System;
using UnityEngine;

namespace SYBO.Common.Visuals
{
	public class AnimationInitializer : MonoBehaviour
	{
		[Serializable]
		public struct Config
		{
			[SerializeField]
			public float StartTimeMin;

			[SerializeField]
			public float StartTimeMax;
		}

		[SerializeField]
		private Config _config;

		private Animation _animation;

		private bool _initialized;

		private void OnEnable()
		{
		}

		private void OnValidate()
		{
		}

		private void Initialize()
		{
		}

		public void InitializeAnimation(Config config)
		{
		}

		public Config ClampToDefaultAnimationLength(Config config, bool validating = false)
		{
			return default;
		}
	}
}
