using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000086 RID: 134
	public sealed class NativeSetThreadIndexAttribute : Attribute
	{
		// Token: 0x0600029B RID: 667 RVA: 0x0000A280 File Offset: 0x00008480
		// Note: this type is marked as 'beforefieldinit'.
		static NativeSetThreadIndexAttribute()
		{
			Il2CppClassPointerStore<NativeSetThreadIndexAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeSetThreadIndexAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeSetThreadIndexAttribute>.NativeClassPtr);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeSetThreadIndexAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
