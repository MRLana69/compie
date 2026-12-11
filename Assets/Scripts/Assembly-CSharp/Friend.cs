using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Friend
{
	public class Status
	{
		public DateTime lastPokeTime;

		public int gamesCashedIn;
	}

	public const int RELATION_FACEBOOK_MASK = 1;

	public const int RELATION_GAMECENTER_MASK = 2;

	public int userid;

	public int score;

	public int meters;

	public int games;

	public int rank;

	public GameCenterProfile gcProfile;

	public FacebookProfile fbProfile;

	public OfflineProfile offlineProfile;

	public Status status;

	[CompilerGenerated]
	private Action m_updated;

	public string name
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Texture2D image => null;

	public int relation => 0;

	public string id => null;

	public int gamesToCashIn => 0;

	public bool shouldBePoked => false;

	public event Action updated
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private bool IsPokeTime(DateTime lastPokeTime)
	{
		return false;
	}

	public void InvokeUpdatedHandler()
	{
	}
}
