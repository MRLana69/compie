using System;
using System.Collections.Generic;

namespace SYBO.Subway.Meta.Merger
{
	public abstract class ModelMerger
	{
		public delegate TValue PreferedValueGetter<TValue>(TValue a, TValue b);

		public abstract void Merge(ModelBase merge, ModelBase otherModel, MergeGameSnapshot gameSnapshot);

		protected void Merge<T>(List<T> current, List<T> other)
		{
		}

		protected void MergeOrKeepHighest<TKey>(Dictionary<TKey, ExpirableValue<int>> current, Dictionary<TKey, ExpirableValue<int>> other)
		{
		}

		protected void MergeOrKeepCustom<TKey, TValue>(Dictionary<TKey, TValue> current, Dictionary<TKey, TValue> other, PreferedValueGetter<TValue> valueGetter)
		{
		}

		protected void MergeOrKeepLongest<TKey, TValue>(Dictionary<TKey, ExpirableValue<TValue>> current, Dictionary<TKey, ExpirableValue<TValue>> other, PreferedValueGetter<TValue> valueGetter)
		{
		}

		protected void MergeOrKeepHighest<TKey>(Dictionary<TKey, int> current, Dictionary<TKey, int> other)
		{
		}

		protected void MergeOrKeepTrue<TKey>(Dictionary<TKey, bool> current, Dictionary<TKey, bool> other)
		{
		}

		protected void MergeOrKeepNewest<TKey>(Dictionary<TKey, DateTime> current, Dictionary<TKey, DateTime> other)
		{
		}

		protected DateTime GetNewest(DateTime current, DateTime other)
		{
			return default;
		}

		protected DateTime GetOldest(DateTime current, DateTime other)
		{
			return default;
		}

		protected int GetHighest(int current, int other)
		{
			return 0;
		}

		protected float GetHighest(float current, float other)
		{
			return 0f;
		}

		protected long GetHighest(long current, long other)
		{
			return 0L;
		}

		protected DateTime GetHighest(DateTime current, DateTime other)
		{
			return default;
		}
	}
	public abstract class ModelMerger<TBase> : ModelMerger where TBase : ModelBase
	{
		public abstract void MergeInner(TBase source, TBase other, MergeGameSnapshot gameSnapshot);

		public override void Merge(ModelBase source, ModelBase otherModel, MergeGameSnapshot gameSnapshot)
		{
		}
	}
}
