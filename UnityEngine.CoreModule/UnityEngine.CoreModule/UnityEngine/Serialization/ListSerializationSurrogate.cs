using System;
using System.Runtime.Serialization;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.Serialization;

namespace UnityEngine.Serialization
{
	// Token: 0x02000C8A RID: 3210
	public class ListSerializationSurrogate
	{
		// Token: 0x06003CDB RID: 15579 RVA: 0x000B5580 File Offset: 0x000B3780
		public void GetObjectData(Object obj, SerializationInfo info, StreamingContext context)
		{
			IList list = obj.Cast<IList>();
			info.AddValue("_size", list.Count);
			info.AddValue("_items", ListSerializationSurrogate.ArrayFromGenericList(list));
			info.AddValue("_version", 0);
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x000B55C8 File Offset: 0x000B37C8
		public Object SetObjectData(Object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			IList list = Activator.CreateInstance(obj.GetType()).Cast<IList>();
			int @int = info.GetInt32("_size");
			bool flag = @int == 0;
			Object @object;
			if (flag)
			{
				@object = list;
			}
			else
			{
				IEnumerator enumerator = info.GetValue("_items", Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<IEnumerable>())).Cast<IEnumerable>().GetEnumerator();
				for (int i = 0; i < @int; i++)
				{
					bool flag2 = !enumerator.MoveNext();
					if (flag2)
					{
						throw new InvalidOperationException();
					}
					list.Add(enumerator.Current);
				}
				@object = list;
			}
			return @object;
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x000B5664 File Offset: 0x000B3864
		public static Array ArrayFromGenericList(IList list)
		{
			Array array = Array.CreateInstance(list.GetType().GetGenericArguments()[0], list.Count);
			list.CopyTo(array, 0);
			return array;
		}
	}
}
