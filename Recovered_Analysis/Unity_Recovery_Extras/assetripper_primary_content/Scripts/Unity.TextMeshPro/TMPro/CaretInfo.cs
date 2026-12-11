namespace TMPro;

public struct CaretInfo(int index, CaretPosition position)
{
	public int index = 0;

	public CaretPosition position = CaretPosition.None;
}
