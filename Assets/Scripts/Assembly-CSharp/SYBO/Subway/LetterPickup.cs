using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class LetterPickup : Pickup
	{
		public enum LetterType
		{
			WordHunt = 0,
			CharacterHunt = 1
		}

		[SerializeField]
		private LetterType _letterType;

		[SerializeField]
		private Mesh[] _letterMeshes;

		[SerializeField]
		private MeshFilter _letterMeshFilter;

		[SerializeField]
		private Transform _animationRoot;

		private bool _pickedUp;

		public LetterType Type => LetterType.WordHunt;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public override void PickUp(CharacterMotor motor)
		{
		}

		public void ResetPickup()
		{
		}

		public void UpdateLetterModel(char letter)
		{
		}

		private void HandleLetterUpdated()
		{
		}

		private int GetMeshIndex(char letter)
		{
			return 0;
		}
	}
}
