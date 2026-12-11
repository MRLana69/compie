using UnityEngine;

namespace SYBO.Subway
{
	public class TrackControllerStatic : TrackController
	{
		[SerializeField]
		private bool _hasTracks;

		[SerializeField]
		private bool _hasShadow;

		public override void Prepare(bool hasTracks, bool hasShadow)
		{
		}
	}
}
