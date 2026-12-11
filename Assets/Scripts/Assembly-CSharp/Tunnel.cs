using SYBO.Subway;
using UnityEngine;

public class Tunnel : MonoBehaviour
{
	[SerializeField]
	private float _tunnelLength;

	private Game _game;

	public AudioStateLoop audioStateLoop;

	private void Awake()
	{
	}

	private void OnTriggerEnter(Collider collider)
	{
	}
}
