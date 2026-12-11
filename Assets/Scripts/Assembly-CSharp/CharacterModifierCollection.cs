using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class CharacterModifierCollection
{
	private CoinMagnet coinMagnet;

	private SuperSneakers superSneakers;

	private Hoverboard hoverboard;

	private DoubleScoreMultiplier doubleScoreMultiplier;

	private DoubleCoins doubleCoins;

	private DoubleJump doubleJump;

	private PlusMultiplier plusMultiplier;

	private List<CharacterModifier> modifiers;

	public static float TIME_LEFT_FOR_EXPIRE_SOON;

	private List<CharacterModifier> deadModifiers;

	[CompilerGenerated]
	private EventHandler<CharacterModifierCollectionChangedEventArgs> m_OnChanged;

	public CoinMagnet CoinMagnet => null;

	public SuperSneakers SuperSneakes => null;

	public Hoverboard Hoverboard => null;

	public DoubleScoreMultiplier DoubleScoreMultiplier => null;

	public DoubleCoins DoubleCoins => null;

	public DoubleJump DoubleJump => null;

	public PlusMultiplier PlusMultiplier => null;

	public event EventHandler<CharacterModifierCollectionChangedEventArgs> OnChanged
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

	public void Add(CharacterModifier modifier)
	{
	}

	public void Update()
	{
	}

	public bool IsActive(CharacterModifier modifier)
	{
		return false;
	}

	public void StopWithNoEnding()
	{
	}

	public void Stop()
	{
	}

	public void ExpireSoon()
	{
	}

	public void Pause()
	{
	}

	public void PauseInJetpackMode()
	{
	}

	public void PauseInAlternateRoutes()
	{
	}

	public void Resume()
	{
	}

	public void Reset()
	{
	}

	private void RaiseOnEventChanged(CharacterModifierCollectionChangedEventArgs characterModifierCollectionChangedEventArgs)
	{
	}
}
