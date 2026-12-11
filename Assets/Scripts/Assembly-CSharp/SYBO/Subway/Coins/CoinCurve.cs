using System.Collections.Generic;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Coins
{
	public class CoinCurve : MonoBehaviour
	{
		public enum CoinSpaceMode
		{
			NonStraight = 0,
			Straight = 1
		}

		public enum ScaleMode
		{
			NoScale = 0,
			PreserveSpacing = 1,
			ScaleSpacing = 2
		}

		public const float TOP_LEVEL_HEIGHT_THRESHOLD = 70f;

		public const float StraightSpacing = 30f;

		public const float NonStraightSpacing = 15f;

		[SerializeField]
		private CurveParent _curveParent;

		[SerializeField]
		private ScaleMode _scaleMode;

		[SerializeField]
		private CoinSpaceMode _spacingMode;

		[SerializeField]
		private float _curveOffset;

		[SerializeField]
		private int _coinIndexToSkip;

		[SerializeField]
		private bool _redistributeAlongCurveOnSpeedChange;

		[SerializeField]
		private bool _debugIsMovingTrain;

		private CoinManager _coinManager;

		private Character _character;

		private TrackObject _trackObject;

		private List<Coin> _placedCoins;

		private Game _game;

		private bool _allCoinsActive;

		private int _coinsAtSpawn;

		private bool _activating;

		private int lastSpawnedCoinIndex;

		private float SpeedForCurve => 0f;

		private float UnscaledCoinSpacing => 0f;

		private bool IsOnTopLevel => false;

		protected void Awake()
		{
		}

		protected void OnValidate()
		{
		}

		private void SpeedChanged(float newSpeed)
		{
		}

		private void PogostickStart()
		{
		}

		private void JetpackStart()
		{
		}

		private Vector3 GetCoinPosition(int index)
		{
			return default;
		}

		private Vector3 GetCoinPosition(int index, float speed, bool speedChanged = false)
		{
			return default;
		}

		private Vector3 EvaluateCurve(float t)
		{
			return default;
		}

		private Vector3 EvaluateCurve(float t, float speed)
		{
			return default;
		}

		private void RepositionCoins(float speed)
		{
		}

		private void ResizeIfNeeded(float speed)
		{
		}

		private Coin SpawnCoin(Vector3 spawnPos)
		{
			return null;
		}

		private float ScaleZ(float speed, float z)
		{
			return 0f;
		}

		private float JumpLength(float speed)
		{
			return 0f;
		}

		private float LengthOfCurve(float speed)
		{
			return 0f;
		}

		private float CoinSpacing(float speed)
		{
			return 0f;
		}

		private int NumberOfCoinsIgnoringSkip(float speed)
		{
			return 0;
		}

		private int NumberOfCoins(float speed)
		{
			return 0;
		}

		private bool IsSkippingCoin(float speed)
		{
			return false;
		}

		private void ToggleRenderers(bool doRender)
		{
		}

		private void TrackObject_OnActivate()
		{
		}

		private void ActivateOneCoinUtilDone()
		{
		}

		private void Update()
		{
		}

		protected bool IsZAvailableToJetpackState()
		{
			return false;
		}

		private void TrackObject_OnDeactivate()
		{
		}

		public void DeactivateCoin(Coin coin)
		{
		}

		private void Game_OnSpeedChanged(float newSpeed)
		{
		}

		private void Jetpack_OnStart()
		{
		}

		private void PogoStick_OnStart()
		{
		}

		public void OnDrawGizmos()
		{
		}

		public void DrawCurve(float speed, Color color)
		{
		}

		public List<Vector3> GetCoinPositions()
		{
			return null;
		}
	}
}
