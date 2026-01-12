using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x02000730 RID: 1840
	public sealed class StackDebugView<T> : Object
	{
		// Token: 0x06005AAD RID: 23213 RVA: 0x001ECDAC File Offset: 0x001EAFAC
		// Note: this type is marked as 'beforefieldinit'.
		static StackDebugView()
		{
			Il2CppClassPointerStore<StackDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "StackDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06005AAE RID: 23214 RVA: 0x0000215C File Offset: 0x0000035C
		public StackDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
