using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	[Serializable]
	internal class BaseState : ObjectState<GameObject>
	{
		[SerializeField]
		private string _stateID;

		[SerializeField]
		private bool _activeSelf;

		[SerializeField]
		private TransformState _transformState;

		[SerializeField]
		private RectTransformState _rectTransformState;

		[SerializeField]
		private ImageState _imageState;

		public string StateID => null;

		public BaseState(string stateID, GameObject target)
		{
		}

		public override void Save()
		{
		}

		private void SaveState<T>(ObjectState<T> objectState) where T : UnityEngine.Object
		{
		}

		public override void Apply()
		{
		}

		private void ApplyState<T>(ObjectState<T> objectState) where T : UnityEngine.Object
		{
		}

		private void ValidateSavedStates()
		{
		}

		private void ValidateTransformStates()
		{
		}

		private void CheckForState<T, U>(ref T savedTarget, U target) where T : ObjectState<U>, new() where U : UnityEngine.Object
		{
		}
	}
}
