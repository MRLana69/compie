using System;
using System.Collections.Generic;

namespace UnityEngine.Events;

[Serializable]
internal class PersistentCallGroup
{
	[SerializeField]
	private List<PersistentCall> m_Calls;

	public void Initialize(InvokableCallList invokableList, UnityEventBase unityEventBase)
	{
	}
}
