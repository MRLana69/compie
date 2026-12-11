using UnityEngine;

namespace SYBO.Subway
{
	public class ThemeEffectBaseChallenge : ThemeEffect
	{
		[SerializeField]
		private Transform _followRootZ;

		[SerializeField]
		private Transform _followRootZX;

		[SerializeField]
		private bool _effectRequiresBoard;

		[SerializeField]
		private string _specialBoardRequired;

		private bool _isEffectActive;

		protected Transform _mainCharacter;

		protected bool IsEffectActive => false;

		public override void Initialize(Transform root)
		{
		}

		private void BoardStateChanged(bool boardActive)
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

		protected virtual void OnUpdateActiveEffect()
		{
		}

		private void BoardDisabled()
		{
		}

		protected virtual void OnBoardDisabled()
		{
		}

		private void BoardEnabled()
		{
		}

		protected virtual void StartEffect()
		{
		}

		protected virtual void OnBoardEnabled()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
