using SYBO.Subway.Pickups.Pickers;

namespace SYBO.Subway.Pickups.Picker.Pickers
{
	public class XTestPicker : BasePicker, IPicker
	{
		private int _temp_totalSpawnByThisPicker;

		void IPicker.Add(PickupManager pickupManager)
		{
		}

		bool IPicker.UpdatePicker()
		{
			return false;
		}

		private bool MakeManyAndDontLetOtherPickersHaveATurn()
		{
			return false;
		}

		private bool TestToJustMake5()
		{
			return false;
		}
	}
}
