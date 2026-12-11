public static class Layers
{
	public struct Layer
	{
		private int _layer;

		private readonly string _layerName;

		public int Value => 0;

		public int Mask => 0;

		public Layer(string name)
		{
			_layer = 0;
			_layerName = null;
		}
	}

	public static readonly Layer CharacterNoCollision;

	public static readonly Layer Character;

	public static readonly Layer CharacterTrigger;

	public static readonly Layer Environment;

	public static readonly Layer EnvironmentTrigger;

	public static readonly Layer Entity;

	public static readonly Layer EntityTrigger;

	public static readonly Layer LanePushTrigger;

	public static readonly Layer Default;

	public static readonly Layer UI;

	public static readonly Layer UI3D;

	public static readonly Layer UI3DOrtho;

	public static readonly Layer Ground;

	public static readonly Layer UpperFloor;

	public static readonly Layer Pickup;
}
