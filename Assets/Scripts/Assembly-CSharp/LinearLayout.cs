using UnityEngine;

public class LinearLayout : MonoBehaviour
{
	public enum LayoutDirection
	{
		Horizontal = 0
	}

	public enum LayoutAlignment
	{
		Center = 0
	}

	[SerializeField]
	private bool _updateManually;

	[SerializeField]
	private int _horizontalSpacing;

	[SerializeField]
	private bool _useHorizontalWeights;

	[SerializeField]
	private WeightList _layoutWeights;

	public WeightList LayoutWeights => null;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public void UpdateChildren()
	{
	}

	private void UpdateWidgetAnchors(UIWidget widget)
	{
	}
}
