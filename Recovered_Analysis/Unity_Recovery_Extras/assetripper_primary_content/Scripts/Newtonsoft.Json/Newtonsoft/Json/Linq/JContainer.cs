using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace Newtonsoft.Json.Linq;

public abstract class JContainer : JToken, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable, IBindingList, ICollection, IList
{
	internal ListChangedEventHandler _listChanged;

	internal NotifyCollectionChangedEventHandler _collectionChanged;

	private object _syncRoot;

	private bool _busy;

	protected abstract IList<JToken> ChildrenTokens { get; }

	public override bool HasValues => false;

	public override JToken First => null;

	public override JToken Last => null;

	// C# has no syntax for parameterized property 'System.Collections.Generic.IList<Newtonsoft.Json.Linq.JToken>.Item'.
	JToken IList<JToken>.get_Item(int index)
	{
		return null;
	}

	void IList<JToken>.set_Item(int index, JToken value)
	{
	}

	bool ICollection<JToken>.IsReadOnly => false;

	bool IList.IsFixedSize => false;

	bool IList.IsReadOnly => false;

	// C# has no syntax for parameterized property 'System.Collections.IList.Item'.
	object IList.get_Item(int index)
	{
		return null;
	}

	void IList.set_Item(int index, object value)
	{
	}

	public int Count => 0;

	object ICollection.SyncRoot => null;

	internal JContainer()
	{
	}

	internal JContainer(JContainer other)
	{
	}

	internal void CheckReentrancy()
	{
	}

	protected virtual void OnListChanged(ListChangedEventArgs e)
	{
	}

	protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
	}

	public override JEnumerable<JToken> Children()
	{
		return default;
	}

	internal bool IsMultiContent([NotNull] object content)
	{
		return false;
	}

	internal JToken EnsureParentToken(JToken item, bool skipParentCheck)
	{
		return null;
	}

	internal abstract int IndexOfItem(JToken item);

	internal virtual void InsertItem(int index, JToken item, bool skipParentCheck)
	{
	}

	internal virtual void RemoveItemAt(int index)
	{
	}

	internal virtual bool RemoveItem(JToken item)
	{
		return false;
	}

	internal virtual JToken GetItem(int index)
	{
		return null;
	}

	internal virtual void SetItem(int index, JToken item)
	{
	}

	internal virtual void ClearItems()
	{
	}

	internal virtual void ReplaceItem(JToken existing, JToken replacement)
	{
	}

	internal virtual bool ContainsItem(JToken item)
	{
		return false;
	}

	internal virtual void CopyItemsTo(Array array, int arrayIndex)
	{
	}

	internal static bool IsTokenUnchanged(JToken currentValue, JToken newValue)
	{
		return false;
	}

	internal virtual void ValidateToken(JToken o, JToken existing)
	{
	}

	public virtual void Add(object content)
	{
	}

	internal void AddAndSkipParentCheck(JToken token)
	{
	}

	internal void AddInternal(int index, object content, bool skipParentCheck)
	{
	}

	internal static JToken CreateFromContent(object content)
	{
		return null;
	}

	public void RemoveAll()
	{
	}

	internal void ReadTokenFrom(JsonReader reader, JsonLoadSettings options)
	{
	}

	internal void ReadContentFrom(JsonReader r, JsonLoadSettings settings)
	{
	}

	private static JProperty ReadProperty(JsonReader r, JsonLoadSettings settings, IJsonLineInfo lineInfo, JContainer parent)
	{
		return null;
	}

	int IList<JToken>.IndexOf(JToken item)
	{
		return 0;
	}

	void IList<JToken>.Insert(int index, JToken item)
	{
	}

	void IList<JToken>.RemoveAt(int index)
	{
	}

	void ICollection<JToken>.Add(JToken item)
	{
	}

	void ICollection<JToken>.Clear()
	{
	}

	bool ICollection<JToken>.Contains(JToken item)
	{
		return false;
	}

	void ICollection<JToken>.CopyTo(JToken[] array, int arrayIndex)
	{
	}

	bool ICollection<JToken>.Remove(JToken item)
	{
		return false;
	}

	private JToken EnsureValue(object value)
	{
		return null;
	}

	int IList.Add(object value)
	{
		return 0;
	}

	void IList.Clear()
	{
	}

	bool IList.Contains(object value)
	{
		return false;
	}

	int IList.IndexOf(object value)
	{
		return 0;
	}

	void IList.Insert(int index, object value)
	{
	}

	void IList.Remove(object value)
	{
	}

	void IList.RemoveAt(int index)
	{
	}

	void ICollection.CopyTo(Array array, int index)
	{
	}
}
