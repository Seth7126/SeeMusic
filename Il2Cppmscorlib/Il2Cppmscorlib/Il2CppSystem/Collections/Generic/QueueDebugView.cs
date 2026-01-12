using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Collections.Generic
{
	// Token: 0x0200072D RID: 1837
	public sealed class QueueDebugView<T> : Object
	{
		// Token: 0x06005A7C RID: 23164 RVA: 0x001EBDC0 File Offset: 0x001E9FC0
		// Note: this type is marked as 'beforefieldinit'.
		static QueueDebugView()
		{
			Il2CppClassPointerStore<QueueDebugView<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Collections.Generic", "QueueDebugView`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QueueDebugView<T>>.NativeClassPtr);
		}

		// Token: 0x06005A7D RID: 23165 RVA: 0x0000215C File Offset: 0x0000035C
		public QueueDebugView(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
