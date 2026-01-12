using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Threading
{
	// Token: 0x02000282 RID: 642
	public sealed class SystemThreading_ThreadLocalDebugView<T> : Object
	{
		// Token: 0x06001F48 RID: 8008 RVA: 0x000B8014 File Offset: 0x000B6214
		// Note: this type is marked as 'beforefieldinit'.
		static SystemThreading_ThreadLocalDebugView()
		{
			Il2CppClassPointerStore<SystemThreading_ThreadLocalDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SystemThreading_ThreadLocalDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SystemThreading_ThreadLocalDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x0000215C File Offset: 0x0000035C
		public SystemThreading_ThreadLocalDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
