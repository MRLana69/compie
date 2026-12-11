using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	public class SpawnPoolsDict : IDictionary<string, SpawnPool>, ICollection<KeyValuePair<string, SpawnPool>>, IEnumerable<KeyValuePair<string, SpawnPool>>, IEnumerable
	{
		private Dictionary<string, SpawnPool> _pools;

		bool ICollection<KeyValuePair<string, SpawnPool>>.IsReadOnly => false;

		public int Count => 0;

		// C# has no syntax for parameterized property 'Item'.
		public SpawnPool get_Item(string key)
		{
			return null;
		}

		public void set_Item(string key, SpawnPool value)
		{
		}

		public ICollection<string> Keys => null;

		public ICollection<SpawnPool> Values => null;

		private bool IsReadOnly => false;

		public SpawnPool Create(string poolName)
		{
			return null;
		}

		public SpawnPool Create(string poolName, GameObject owner)
		{
			return null;
		}

		private bool assertValidPoolName(string poolName)
		{
			return false;
		}

		public override string ToString()
		{
			return null;
		}

		public bool Destroy(string poolName)
		{
			return false;
		}

		public void DestroyAll()
		{
		}

		internal void Add(SpawnPool spawnPool)
		{
		}

		public void Add(string key, SpawnPool value)
		{
		}

		internal bool Remove(SpawnPool spawnPool)
		{
			return false;
		}

		public bool Remove(string poolName)
		{
			return false;
		}

		public bool ContainsKey(string poolName)
		{
			return false;
		}

		public bool TryGetValue(string poolName, out SpawnPool spawnPool)
		{
			spawnPool = null;
			return false;
		}

		public bool Contains(KeyValuePair<string, SpawnPool> item)
		{
			return false;
		}

		public void Add(KeyValuePair<string, SpawnPool> item)
		{
		}

		public void Clear()
		{
		}

		private void CopyTo(KeyValuePair<string, SpawnPool>[] array, int arrayIndex)
		{
		}

		void ICollection<KeyValuePair<string, SpawnPool>>.CopyTo(KeyValuePair<string, SpawnPool>[] array, int arrayIndex)
		{
		}

		public bool Remove(KeyValuePair<string, SpawnPool> item)
		{
			return false;
		}

		public IEnumerator<KeyValuePair<string, SpawnPool>> GetEnumerator()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}
	}
}
