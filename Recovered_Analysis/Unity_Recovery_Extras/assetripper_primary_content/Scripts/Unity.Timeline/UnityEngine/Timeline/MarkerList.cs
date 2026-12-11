using System;
using System.Collections.Generic;
using UnityEngine.Playables;

namespace UnityEngine.Timeline;

[Serializable]
internal struct MarkerList : ISerializationCallbackReceiver
{
	[SerializeField]
	[HideInInspector]
	private List<ScriptableObject> m_Objects = null;

	[NonSerialized]
	[HideInInspector]
	private List<IMarker> m_Cache = null;

	private bool m_CacheDirty = false;

	private bool m_HasNotifications = false;

	public List<IMarker> markers => null;

	public int Count => 0;

	// C# has no syntax for parameterized property 'Item'.
	public IMarker get_Item(int idx)
	{
		return null;
	}

	public MarkerList(int capacity)
	{
	}

	public void Add(ScriptableObject item)
	{
	}

	public bool Remove(IMarker item)
	{
		return false;
	}

	public bool Remove(ScriptableObject item, TimelineAsset timelineAsset, PlayableAsset thingToDirty)
	{
		return false;
	}

	public void Clear()
	{
	}

	public IEnumerable<IMarker> GetMarkers()
	{
		return null;
	}

	public List<ScriptableObject> GetRawMarkerList()
	{
		return null;
	}

	public IMarker CreateMarker(Type type, double time, TrackAsset owner)
	{
		return null;
	}

	public bool HasNotifications()
	{
		return false;
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	private void BuildCache()
	{
	}
}
