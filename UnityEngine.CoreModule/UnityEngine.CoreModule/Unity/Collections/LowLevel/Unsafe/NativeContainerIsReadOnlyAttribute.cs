using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000081 RID: 129
	public sealed class NativeContainerIsReadOnlyAttribute : Attribute
	{
		// Token: 0x0600028E RID: 654 RVA: 0x0000A0A8 File Offset: 0x000082A8
		// Note: this type is marked as 'beforefieldinit'.
		static NativeContainerIsReadOnlyAttribute()
		{
			Il2CppClassPointerStore<NativeContainerIsReadOnlyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeContainerIsReadOnlyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeContainerIsReadOnlyAttribute>.NativeClassPtr);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeContainerIsReadOnlyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
