namespace SYBO.Subway.Meta.Data
{
	public abstract class RequirementArrayInstance<T> : AbstractRequirementInstance
	{
		protected RequirementOperation _operation;

		protected T[] _target;

		public T[] Target => null;

		protected RequirementArrayInstance(string rawValue, RequirementOperation operation)
		{
		}

		protected abstract bool Compare(T target);

		protected abstract T[] Convert(string rawValue);
	}
}
