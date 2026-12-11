using UnityEngine;

public static class WorldConstants
{
	public const int ChunkBorderCellDepth = 4;

	public const float CellWidth = 20f;

	public const float CellHeight = 14f;

	public const float CellDepth = 11.25f;

	public const float HalfCellDepth = 5.625f;

	public const float TotalWidth = 60f;

	public static Vector3 CellSize => default;

	public static int GetLanePosition(float worldX)
	{
		return 0;
	}

	public static Vector3 WorldFromCellPosition(Vector3i cell)
	{
		return default;
	}

	public static Vector3 WorldFromCellPosition(Vector3 cell)
	{
		return default;
	}

	public static Vector3i CellFromWorldPositionRounded(Vector3 p)
	{
		return default;
	}

	public static Vector3 WorldFromCellPositionCentered(Vector3i cell)
	{
		return default;
	}

	public static Vector3 CellFromWorldPosition(Vector3 p)
	{
		return default;
	}

	public static Bounds GetBlockLocalBounds(Vector3i cellDimensions)
	{
		return default;
	}

	public static Bounds GetBlockWorldBounds(Vector3 position, Vector3i cellDimensions)
	{
		return default;
	}
}
