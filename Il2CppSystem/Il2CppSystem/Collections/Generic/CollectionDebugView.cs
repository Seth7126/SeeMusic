using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000354 RID: 852
	public sealed class CollectionDebugView<T> : Object
	{
		// Token: 0x0600316F RID: 12655 RVA: 0x000FAB3C File Offset: 0x000F8D3C
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionDebugView()
		{
			Il2CppClassPointerStore<CollectionDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Collections.Generic", "CollectionDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06003170 RID: 12656 RVA: 0x0000257C File Offset: 0x0000077C
		public CollectionDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
