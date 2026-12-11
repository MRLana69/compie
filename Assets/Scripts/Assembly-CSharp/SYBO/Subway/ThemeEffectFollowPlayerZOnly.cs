using SYBO.RunnerCore.Character;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	public class ThemeEffectFollowPlayerZOnly : ThemeEffect
	{
		[SerializeField]
		private Vector3 _offset;

		[SerializeField]
		private UnityEvent _playEffect;

		[SerializeField]
		private UnityEvent _stopEffect;

		private Vector3 _originalPosition;

		private CharacterMotor _motor;

		private MainCharacterSystem _mainCharacterSystem;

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
