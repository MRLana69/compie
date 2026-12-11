using System;
using SYBO.Common;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class MapCityDataEventVariable : EventVariable
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<CityData>
		{
		}

		[Serializable]
		public class OnAssignedEvent : UnityEvent<CityData>
		{
		}

		protected CityData _value;

		public OnChangedEvent OnChanged;

		public OnAssignedEvent OnAssigned;

		public CityData Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public static implicit operator CityData(MapCityDataEventVariable i)
		{
			return null;
		}
	}
}
