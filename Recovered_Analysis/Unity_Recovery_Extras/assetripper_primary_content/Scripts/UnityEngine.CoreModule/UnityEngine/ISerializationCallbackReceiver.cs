using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public interface ISerializationCallbackReceiver
{
	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnBeforeSerialize();

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnAfterDeserialize();
}
