using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem
{
	// Token: 0x0200011A RID: 282
	public sealed class MemoryDebugView<T> : Object
	{
		// Token: 0x06000EB7 RID: 3767 RVA: 0x00058434 File Offset: 0x00056634
		// Note: this type is marked as 'beforefieldinit'.
		static MemoryDebugView()
		{
			Il2CppClassPointerStore<MemoryDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MemoryDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MemoryDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06000EB8 RID: 3768 RVA: 0x0000215C File Offset: 0x0000035C
		public MemoryDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
