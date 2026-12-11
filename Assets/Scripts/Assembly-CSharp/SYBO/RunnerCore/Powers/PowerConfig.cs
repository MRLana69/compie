using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	[CreateAssetMenu]
	public class PowerConfig : ScriptableObject
	{
		public Power.DurationType DurationType;

		public Power.ActivationType ActivationType;

		public float BaseDuration;

		public float BaseCooldown;

		public string PowerId;

		public PowerEffect[] EffectPrefabs;

		public string MutexGroupName;

		public string PauseGroupName;

		public string PausedByGroupName;

		public List<PowerConfig> PausedBy;

		public bool PausedByHeadstart;

		public PropertyValue[] ActivePropertyValues;

		public PropertyValue[] PassivePropertyValues;

		public EventChannel[] OnActivated;

		public EventChannel[] OnDeactivated;

		public EventChannel[] OnExpired;

		public bool IsRegularBoard;

		public bool IsRandomBoard;

		public bool IsFlightPower;
	}
}
