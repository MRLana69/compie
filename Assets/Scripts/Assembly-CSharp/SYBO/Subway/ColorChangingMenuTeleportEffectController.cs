using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class ColorChangingMenuTeleportEffectController : SimpleWarpsMenuTeleportEffectController
	{
		[SerializeField]
		private int _colorCount;

		[SerializeField]
		private Renderer[] _effectRenderers;

		[SerializeField]
		private bool _offsetInXAxis;

		private List<Material> _affectedMaterials;

		protected override void Start()
		{
		}

		private void SetupMaterials()
		{
		}

		public override void Cleanup()
		{
		}

		public override void TeleportStart()
		{
		}
	}
}
