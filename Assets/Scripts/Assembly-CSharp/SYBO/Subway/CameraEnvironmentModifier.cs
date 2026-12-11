using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraEnvironmentModifier : CameraModifier
	{
		private readonly List<ICameraEnvironment> _environments;

		public void Register(ICameraEnvironment environment)
		{
		}

		public void Unregister(ICameraEnvironment environment)
		{
		}

		public override bool Apply(CameraContext context)
		{
			return false;
		}
	}
}
