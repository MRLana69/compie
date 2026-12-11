namespace NaughtyAttributes
{
	public class RequiredAttribute : ValidatorAttribute
	{
		private string message;

		public string Message => null;

		public RequiredAttribute(string message = null)
		{
		}
	}
}
