using UnityEngine;

public class JetpackModel : MonoBehaviour
{
	[SerializeField]
	private MeshRenderer mesh;

	[SerializeField]
	private Transform jetpackCloudPositionL;

	[SerializeField]
	private Transform jetpackCloudPositionR;

	[SerializeField]
	private Transform[] jetpackThrusters;

	public MeshRenderer Mesh => null;

	public Transform JetpackCloudPositionL => null;

	public Transform JetpackCloudPositionR => null;

	public Transform[] JetpackThrusters => null;
}
