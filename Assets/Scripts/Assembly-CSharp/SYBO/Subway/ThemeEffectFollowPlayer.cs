using SYBO.RunnerCore.Character;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class ThemeEffectFollowPlayer : ThemeEffect
	{
		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		private UnityEvent _playEffect;

		[SerializeField]
		private UnityEvent _stopEffect;

		private CharacterMotor _motor;

		public override void Initialize(Transform root)
		{
		}

		public override void Play()
		{
		}

		public override void Stop()
		{
		}

		public override void UpdateEffect()
		{
		}
	}
}
