using SYBO.Subway;

public class RunnerAnimPlayer : AnimationSoundPlayer
{
	private Game game;

	public AudioClipInfo run__LeftFoot;

	public AudioClipInfo run__RightFoot;

	public AudioClipInfo superRun__LeftFoot;

	public AudioClipInfo superRun__RightFoot;

	public AudioClipInfo groundLeft;

	public AudioClipInfo groundRight;

	public AudioClipInfo groundLeft_super;

	public AudioClipInfo groundRight_super;

	public AudioClipInfo jump;

	public AudioClipInfo roll;

	public AudioClipInfo landing;

	public AudioClipInfo h_jump;

	public AudioClipInfo h_roll;

	public AudioClipInfo h_kick;

	public AudioClipInfo h_miniKick;

	public AudioClipInfo h_long;

	public AudioClipInfo h_mid;

	public AudioClipInfo h_short;

	public AudioClipInfo h_landingGrind;

	public AudioClipInfo superJump;

	public AudioClipInfo idlePaintSpray;

	public AudioClipInfo idlePaintSprayHigh;

	public AudioClipInfo idlePaintShake;

	public AudioClipInfo deathMovingTrain;

	public AudioClipInfo deathBodyfall;

	public AudioStateLoop audioStateLoop;

	public bool playPaintSound;

	public void Initialize()
	{
	}

	public void InitializeHoverboardClips()
	{
	}

	public void PlayOrMutePaintSound(bool doPlay)
	{
	}

	public void PlayIdlePaintSound(KeyFrameAudio info)
	{
	}

	public void PlayJumpSound(KeyFrameAudio info)
	{
	}
}
