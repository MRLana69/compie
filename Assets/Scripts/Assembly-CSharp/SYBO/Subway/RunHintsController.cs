using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class RunHintsController : MonoBehaviour
	{
		[Serializable]
		public class HintVisuals
		{
			public string VisualId;

			public RunHintVisualController Prefab;

			public float Duration;

			public float DisplayDelay;
		}

		[SerializeField]
		private List<HintVisuals> _hintVisuals;

		[SerializeField]
		private Transform _root;

		[SerializeField]
		private FadingText _hintText;

		[SerializeField]
		private float _textFadeInDuration;

		[SerializeField]
		private float _textFadeOutDuration;

		private readonly Dictionary<string, RunHintVisualController> _visualPrefabInstances;

		private RunHintVisualController _currentHintPrefab;

		private RunHintInstance _displayedHint;

		private readonly List<RunHintInstance> _runHintInstances;

		private void Start()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void HandleHintAvailabilityChanged(RunHintInstance instance, bool available)
		{
		}

		private void HandleHideHint(RunHintInstance instance)
		{
		}

		private void HandleShowHint(RunHintInstance instance)
		{
		}

		private void HideHintElements(RunHintInstance instance, bool force)
		{
		}

		private void ShowHintElements(RunHintInstance instance)
		{
		}

		private RunHintInstance GetNextHintToDisplay()
		{
			return null;
		}

		private RunHintVisualController GetHintVisualPrefab(string visualId)
		{
			return null;
		}

		private HintVisuals GetHintVisuals(string visualId)
		{
			return null;
		}
	}
}
