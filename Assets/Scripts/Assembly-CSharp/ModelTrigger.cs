using UnityEngine;

public class ModelTrigger : MonoBehaviour
{
	public enum ModelPosition
	{
		CharacterScreen = 0,
		LoseScreen = 1
	}

	public ModelPosition modelPosition;
}
