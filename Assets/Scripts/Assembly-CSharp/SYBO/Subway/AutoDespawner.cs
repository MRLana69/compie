using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class AutoDespawner : MonoBehaviour
	{
		[SerializeField]
		private bool _selfDestructWhenDone;

		protected int ElementsToDespawn => 0;

		private void Update()
		{
		}

		public abstract bool ShouldDespawn();

		public virtual void DespawnAll()
		{
		}

		public virtual void Add(Transform target)
		{
		}

		public virtual void Add(IEnumerable<Transform> targets)
		{
		}
	}
}
