using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Concurrent
{
	// Token: 0x020006FA RID: 1786
	public sealed class IProducerConsumerCollectionDebugView<T> : Object
	{
		// Token: 0x060057B3 RID: 22451 RVA: 0x001DA208 File Offset: 0x001D8408
		// Note: this type is marked as 'beforefieldinit'.
		static IProducerConsumerCollectionDebugView()
		{
			Il2CppClassPointerStore<IProducerConsumerCollectionDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Concurrent", "IProducerConsumerCollectionDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IProducerConsumerCollectionDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x060057B4 RID: 22452 RVA: 0x0000215C File Offset: 0x0000035C
		public IProducerConsumerCollectionDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
