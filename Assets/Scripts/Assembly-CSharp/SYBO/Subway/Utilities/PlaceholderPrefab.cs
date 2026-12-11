using SYBO.Components.Utilities;
using SYBO.Subway.Level;
using UnityEngine;

namespace SYBO.Subway.Utilities
{
	public class PlaceholderPrefab : MonoBehaviour, IPrefabBehaviour
	{
		[SerializeField]
		[HideInInspector]
		private TrackObject[] _trackObjects;

		[SerializeField]
		[HideInInspector]
		private Selector[] _selectors;

		public TrackObject[] TrackObjects => null;

		public Selector[] Selectors => null;

		public void Initialize()
		{
		}
	}
}
