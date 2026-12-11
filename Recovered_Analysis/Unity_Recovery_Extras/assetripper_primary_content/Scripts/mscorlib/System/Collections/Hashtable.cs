using System.Runtime.Serialization;

namespace System.Collections;

[Serializable]
public class Hashtable : IDictionary, ICollection, IEnumerable, ISerializable, IDeserializationCallback, ICloneable
{
	private struct bucket
	{
		public object key;

		public object val;

		public int hash_coll;
	}

	[Serializable]
	private class KeyCollection : ICollection, IEnumerable
	{
		private Hashtable _hashtable;

		public virtual object SyncRoot => null;

		public virtual int Count => 0;

		internal KeyCollection(Hashtable hashtable)
		{
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	private class ValueCollection : ICollection, IEnumerable
	{
		private Hashtable _hashtable;

		public virtual object SyncRoot => null;

		public virtual int Count => 0;

		internal ValueCollection(Hashtable hashtable)
		{
		}

		public virtual void CopyTo(Array array, int arrayIndex)
		{
		}

		public virtual IEnumerator GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	private class SyncHashtable : Hashtable, IEnumerable
	{
		protected Hashtable _table;

		public override int Count => 0;

		// C# has no syntax for parameterized property 'Item'.
		public override object get_Item(object key)
		{
			return null;
		}

		public override void set_Item(object key, object value)
		{
		}

		public override object SyncRoot => null;

		public override ICollection Keys => null;

		public override ICollection Values => null;

		internal SyncHashtable(Hashtable table)
			: base(trash: false)
		{
		}

		internal SyncHashtable(SerializationInfo info, StreamingContext context)
			: base(trash: false)
		{
		}

		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		public override void Add(object key, object value)
		{
		}

		public override void Clear()
		{
		}

		public override bool Contains(object key)
		{
			return false;
		}

		public override bool ContainsKey(object key)
		{
			return false;
		}

		public override void CopyTo(Array array, int arrayIndex)
		{
		}

		public override object Clone()
		{
			return null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		public override IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		public override void Remove(object key)
		{
		}

		public override void OnDeserialization(object sender)
		{
		}
	}

	[Serializable]
	private class HashtableEnumerator : IDictionaryEnumerator, IEnumerator, ICloneable
	{
		private Hashtable hashtable;

		private int bucket;

		private int version;

		private bool current;

		private int getObjectRetType;

		private object currentKey;

		private object currentValue;

		public virtual object Key => null;

		public virtual DictionaryEntry Entry => default;

		public virtual object Current => null;

		public virtual object Value => null;

		internal HashtableEnumerator(Hashtable hashtable, int getObjRetType)
		{
		}

		public object Clone()
		{
			return null;
		}

		public virtual bool MoveNext()
		{
			return false;
		}

		public virtual void Reset()
		{
		}
	}

	internal class HashtableDebugView
	{
	}

	internal const int HashPrime = 101;

	private const int InitialSize = 3;

	private const string LoadFactorName = "LoadFactor";

	private const string VersionName = "Version";

	private const string ComparerName = "Comparer";

	private const string HashCodeProviderName = "HashCodeProvider";

	private const string HashSizeName = "HashSize";

	private const string KeysName = "Keys";

	private const string ValuesName = "Values";

	private const string KeyComparerName = "KeyComparer";

	private bucket[] buckets;

	private int count;

	private int occupancy;

	private int loadsize;

	private float loadFactor;

	private int version;

	private bool isWriterInProgress;

	private ICollection keys;

	private ICollection values;

	private IEqualityComparer _keycomparer;

	private object _syncRoot;

	// C# has no syntax for parameterized property 'Item'.
	public virtual object get_Item(object key)
	{
		return null;
	}

	public virtual void set_Item(object key, object value)
	{
	}

	public virtual ICollection Keys => null;

	public virtual ICollection Values => null;

	public virtual object SyncRoot => null;

	public virtual int Count => 0;

	internal Hashtable(bool trash)
	{
	}

	public Hashtable()
	{
	}

	public Hashtable(int capacity)
	{
	}

	public Hashtable(int capacity, float loadFactor)
	{
	}

	[Obsolete]
	public Hashtable(int capacity, float loadFactor, IHashCodeProvider hcp, IComparer comparer)
	{
	}

	public Hashtable(int capacity, float loadFactor, IEqualityComparer equalityComparer)
	{
	}

	[Obsolete]
	public Hashtable(IHashCodeProvider hcp, IComparer comparer)
	{
	}

	public Hashtable(IEqualityComparer equalityComparer)
	{
	}

	public Hashtable(int capacity, IEqualityComparer equalityComparer)
	{
	}

	protected Hashtable(SerializationInfo info, StreamingContext context)
	{
	}

	private uint InitHash(object key, int hashsize, out uint seed, out uint incr)
	{
		seed = default;
		incr = default;
		return 0u;
	}

	public virtual void Add(object key, object value)
	{
	}

	public virtual void Clear()
	{
	}

	public virtual object Clone()
	{
		return null;
	}

	public virtual bool Contains(object key)
	{
		return false;
	}

	public virtual bool ContainsKey(object key)
	{
		return false;
	}

	private void CopyKeys(Array array, int arrayIndex)
	{
	}

	private void CopyEntries(Array array, int arrayIndex)
	{
	}

	public virtual void CopyTo(Array array, int arrayIndex)
	{
	}

	private void CopyValues(Array array, int arrayIndex)
	{
	}

	private void expand()
	{
	}

	private void rehash()
	{
	}

	private void UpdateVersion()
	{
	}

	private void rehash(int newsize, bool forceNewHashCode)
	{
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	public virtual IDictionaryEnumerator GetEnumerator()
	{
		return null;
	}

	protected virtual int GetHash(object key)
	{
		return 0;
	}

	protected virtual bool KeyEquals(object item, object key)
	{
		return false;
	}

	private void Insert(object key, object nvalue, bool add)
	{
	}

	private void putEntry(bucket[] newBuckets, object key, object nvalue, int hashcode)
	{
	}

	public virtual void Remove(object key)
	{
	}

	public static Hashtable Synchronized(Hashtable table)
	{
		return null;
	}

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
	}

	public virtual void OnDeserialization(object sender)
	{
	}
}
