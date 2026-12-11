using System.Collections.Generic;
using UnityEngine;

public class UIToggledObjects : MonoBehaviour
{
	public List<GameObject> activate;

	public List<GameObject> deactivate;

	[SerializeField]
	[HideInInspector]
	private GameObject target;

	[HideInInspector]
	[SerializeField]
	private bool inverse;

	private void Awake()
	{
	}

	public void Toggle()
	{
	}

	private void Set(GameObject go, bool state)
	{
	}
}
