using System;

namespace GooglePlayGames.BasicApi;

public class Achievement
{
	private static readonly DateTime UnixEpoch;

	private string mId;

	private bool mIsIncremental;

	private bool mIsRevealed;

	private bool mIsUnlocked;

	private int mCurrentSteps;

	private int mTotalSteps;

	private string mDescription;

	private string mName;

	private long mLastModifiedTime;

	private ulong mPoints;

	private string mRevealedImageUrl;

	private string mUnlockedImageUrl;

	public bool IsIncremental
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int CurrentSteps
	{
		set
		{
		}
	}

	public int TotalSteps
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsUnlocked
	{
		set
		{
		}
	}

	public bool IsRevealed
	{
		set
		{
		}
	}

	public string Id
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string Description
	{
		set
		{
		}
	}

	public string Name
	{
		set
		{
		}
	}

	public DateTime LastModifiedTime
	{
		set
		{
		}
	}

	public ulong Points
	{
		set
		{
		}
	}

	public string RevealedImageUrl
	{
		set
		{
		}
	}

	public string UnlockedImageUrl
	{
		set
		{
		}
	}

	public override string ToString()
	{
		return null;
	}
}
