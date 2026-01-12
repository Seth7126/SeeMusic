using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x02000069 RID: 105
	public sealed class DeallocateOnJobCompletionAttribute : Attribute
	{
		// Token: 0x060001F8 RID: 504 RVA: 0x000070C4 File Offset: 0x000052C4
		// Note: this type is marked as 'beforefieldinit'.
		static DeallocateOnJobCompletionAttribute()
		{
			Il2CppClassPointerStore<DeallocateOnJobCompletionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "DeallocateOnJobCompletionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DeallocateOnJobCompletionAttribute>.NativeClassPtr);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000020D4 File Offset: 0x000002D4
		public DeallocateOnJobCompletionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
