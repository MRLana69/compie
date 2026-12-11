using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class ColorChangingTeleportEffectController : AnimatedTeleportEffectController
	{
		[SerializeField]
		private int _colorCount;

		[SerializeField]
		private Renderer[] _effectRenderers;

		[SerializeField]
		private bool _offsetInXAxis;

		private List<Material> _affectedMaterials;

		public override void Initialize(CharacterInfo characterInfo)
		{
		}

		public override void OnLaneChangingStarted(int direction)
		{
		}
	}
}
