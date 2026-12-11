using UnityEngine.Video;

namespace SYBO.CrossPromo.Data;

public class VideoDataClip : VideoData
{
	public VideoClip Clip;

	protected override void PrepareInternal(VideoPlayer player)
	{
	}

	public override void Destroy()
	{
	}
}
