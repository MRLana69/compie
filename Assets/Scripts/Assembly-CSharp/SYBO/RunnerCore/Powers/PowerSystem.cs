using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	[CreateAssetMenu]
	public class PowerSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private EventChannel _onPowerActivated;

		[SerializeField]
		private EventChannel _onGameEndedRun;

		[SerializeField]
		private EventChannel _onHeadstartStart;

		[SerializeField]
		private EventChannel _onHeadstartEnd;

		[SerializeField]
		private Power _powerPrefab;

		private List<Power> _activePowers;

		private PropertyValues _propertyValues;

		[CompilerGenerated]
		private Action<Power> m_OnPowerActivated;

		public event Action<Power> OnPowerActivated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public override void Initialize()
		{
		}

		public override void Cleanup()
		{
		}

		public Power AddPower(PowerConfig powerConfig, Action<Power> afterInitialize = null)
		{
			return null;
		}

		public void ExpireMutexGroup(string mutexGroup)
		{
		}

		public void DeactivateMutexGroup(string mutexGroup)
		{
		}

		private bool IsRandomBoardActive()
		{
			return false;
		}

		public bool IsRegularBoardActive()
		{
			return false;
		}

		public bool IsFlightPowerActive()
		{
			return false;
		}

		public bool IsJetpackPowerActive()
		{
			return false;
		}

		public bool CanActivateDoubleTap()
		{
			return false;
		}

		public bool CanTriggerDoubleTap()
		{
			return false;
		}

		public void SetPowerOffCooldown(PowerConfig config)
		{
		}

		public void TriggerDoubleTap()
		{
		}

		public void UpdatePowers()
		{
		}

		private void RemoveAllNonPermanentPowers()
		{
		}

		public void RemoveAllPowers()
		{
		}

		public void DeactivateAndRemoveAllPowers()
		{
		}

		private void ClearExpired()
		{
		}

		private void HandleOnGameEndedRun()
		{
		}

		private void HandleOnHeadstartStarted()
		{
		}

		private void HandleOnHeadstartEnded()
		{
		}

		public Power GetPower(string id)
		{
			return null;
		}
	}
}
