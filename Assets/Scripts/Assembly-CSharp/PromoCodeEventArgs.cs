using System;

public class PromoCodeEventArgs : EventArgs
{
	private string _code;

	private int _numCharacters;

	private int _numBoards;

	private int _numKeys;

	private int _numCoins;

	public string code => null;

	public int numCharacters => 0;

	public int numBoards => 0;

	public int numKeys => 0;

	public int numCoins => 0;

	public PromoCodeEventArgs(string code, int nCharacters, int nBoards, int nKeys, int nCoins)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
