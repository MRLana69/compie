using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.Powers;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class HoverboardSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private string _defaultSet;

		[SerializeField]
		private PowerConfig _defaultHoverboardPower;

		[SerializeField]
		private PowerConfig _alternativeHoverboardPower;

		[SerializeField]
		private PowerEffect _defaultHoverboardPowerEffect;

		[SerializeField]
		private List<HoverboardPowerMapping> _powerEffects;

		[SerializeField]
		private List<CustomHoverboardPowerMapping> _customPowerEffects;

		[SerializeField]
		private List<CustomHoverboardPowerConfigMapping> _customPowerConfigs;

		[SerializeField]
		private List<HoverboardPowerUIVisuals> _powerVisuals;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private PowerEffect _randomHoverboardPowerEffect;

		private PowerSystem _powerSystem;

		private HoverboardLoader _runHoverboardLoader;

		private Action _runHoverboardLoadComplete;

		private const int NumberOfRandomBoardPreloads = 2;

		private HoverboardLoader[] _randomBoardLoaders;

		private AvailableBoard[] _randomAvailableBoards;

		private int _nextRandomBoardIndex;

		public PowerConfig SelectedHoverboardPowerConfig => null;

		public Hoverboard SelectedHoverboard { get; private set; }

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		private void HandleHoverboardChanged(AvailableBoard board)
		{
		}

		private void HandleBoardUpgradesChanged(AvailableBoard board)
		{
		}

		private void SetHoverboardForRun()
		{
		}

		private Hoverboard GetHoverboardFromLoader(string boardId, HoverboardLoader loader)
		{
			return null;
		}

		public void LoadSelectedRunBoard(Action callback)
		{
		}

		private void LoadBoard(Action OnSuccess, Action OnFailed)
		{
		}

		private void HandleRunBoardLoaded()
		{
		}

		private void HandleRunBoardFailed()
		{
		}

		public void RefreshSelectedBoard()
		{
		}

		public void TurnOnBoardUpgrade(string boardId, string upgradeId)
		{
		}

		public void TurnOffBoardUpgrade(string boardId, string upgradeId)
		{
		}

		public HoverboardPowerUIVisuals GetDefaultVisualsForPower(HoverboardPowerType powerType)
		{
			return null;
		}

		private void AddHoverboardPower(Hoverboard board, PowerConfig baseConfig, PowerEffect powerEffect)
		{
		}

		private void ConfigureBoardPower(PowerConfig powerConfig)
		{
		}

		public void RequestRandomOwnedHoverboard()
		{
		}

		public void SetupRandomBoards()
		{
		}

		private void SetupRandomBoardLoader(int loaderIndex, bool releasePreviousLoader)
		{
		}

		private (HoverboardLoader, AvailableBoard) GetNextRandomBoardLoader()
		{
			return default;
		}

		public bool HasActiveHoverboard()
		{
			return false;
		}
	}
}
