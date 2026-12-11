using UnityEngine.Scripting;

namespace UnityEngine.Playables;

public interface IPlayableBehaviour
{
	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnGraphStart(Playable playable);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnGraphStop(Playable playable);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnPlayableCreate(Playable playable);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnPlayableDestroy(Playable playable);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnBehaviourPlay(Playable playable, FrameData info);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void OnBehaviourPause(Playable playable, FrameData info);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void PrepareFrame(Playable playable, FrameData info);

	[UnityEngine.Scripting.RequiredByNativeCode]
	void ProcessFrame(Playable playable, FrameData info, object playerData);
}
