using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq.Expressions;
using JetBrains.Annotations;

namespace Kiloo.Common.Serialization
{
	public class KilooSerializerMapping
	{
		private struct Member
		{
			[UsedImplicitly]
			public readonly Type type;

			[UsedImplicitly]
			public readonly string name;

			public Member(Type type, string name)
			{
				this.type = null;
				this.name = null;
			}
		}

		public class MapFrom<TFrom>
		{
			private readonly KilooSerializerMapping _mapping;

			public MapFrom(KilooSerializerMapping mapping)
			{
			}

			public KilooSerializerMapping To<TTo>() where TTo : TFrom
			{
				return null;
			}
		}

		private Dictionary<Member, List<string>> _deserializeMemberMapping;

		private Dictionary<Member, string> _serializeMemberMapping;

		private Dictionary<Type, Type> _bindings;

		public KilooSerializerMapping Map<TSubject>(Expression<Func<TSubject, object>> memberExpression, string serializedPropertyName, bool useWhenSerializing = false)
		{
			return null;
		}

		public KilooSerializerMapping Map([NotNull] Type containingType, [NotNull] string memberName, [NotNull] string serializedPropertyName, bool useWhenSerializing = false)
		{
			return null;
		}

		private void Map(Member member, [NotNull] string serializedPropertyName, bool useWhenSerializing)
		{
		}

		public string GetSerializedNameForMember(Type containingType, string memberName, bool useMappingOfBaseTypes)
		{
			return null;
		}

		private bool TryGetMappedValueForMember(Type containingType, string memberName, IDictionary properties, out object value)
		{
			value = null;
			return false;
		}

		public bool TryGetValueForMember(Type containingType, string memberName, IDictionary properties, out object value, bool useMappingOfBaseTypes)
		{
			value = null;
			return false;
		}

		public Type GetConcreteType(Type abstractType)
		{
			return null;
		}

		public KilooSerializerMapping Map(Type fromAbstractType, Type toConcreteType)
		{
			return null;
		}

		public MapFrom<TFrom> Map<TFrom>()
		{
			return null;
		}
	}
}
