using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class UIToggledComponents : MonoBehaviour
{
	public List<MonoBehaviour> activate;

	public List<MonoBehaviour> deactivate;

	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target;

	[SerializeField]
	[HideInInspector]
	private bool inverse;

	private void Awake()
	{
	}

	public void Toggle()
	{
	}
}
