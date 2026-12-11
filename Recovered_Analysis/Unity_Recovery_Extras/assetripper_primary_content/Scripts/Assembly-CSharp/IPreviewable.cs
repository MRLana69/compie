using UnityEngine;

public interface IPreviewable
{
	Bounds WorldBounds { get; }

	GameObject gameObject { get; }

	void DrawPreview(PreviewDrawProperties properties);
}
