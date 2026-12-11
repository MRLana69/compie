using JetBrains.Annotations;
using UnityEngine;

public class FriendCrewPokeHelper : MonoBehaviour
{
	[SerializeField]
	private GameObject _pokeButtonContainer;

	[SerializeField]
	private BoxCollider _pokeCollider;

	private Friend _friend;

	public void ActivatePoke(Friend friend)
	{
	}

	public void DeactivatePoke()
	{
	}

	[UsedImplicitly]
	private void OnClick()
	{
	}
}
