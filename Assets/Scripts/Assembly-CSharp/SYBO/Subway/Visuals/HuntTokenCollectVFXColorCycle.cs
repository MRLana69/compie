using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Visuals
{
	public class HuntTokenCollectVFXColorCycle : HuntTokenCollectVFX
	{
		[Serializable]
		public class ColorEntry
		{
			[SerializeField]
			private Color _minColor;

			[SerializeField]
			private Color _maxColor;

			public ParticleSystem.MinMaxGradient Gradient => default;
		}

		private System.Random _randomGen;

		private ParticleSystem.MainModule _mainParticleModule;

		[SerializeField]
		private List<ColorEntry> _colorEntries;

		private int _randomSeed;

		public override void Setup()
		{
		}

		public override IEnumerator PlayEffect()
		{
			return null;
		}

		private ParticleSystem.MinMaxGradient PickRandomColorGradient()
		{
			return default;
		}
	}
}
