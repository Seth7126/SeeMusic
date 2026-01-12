using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000087 RID: 135
	public sealed class NativeContainerNeedsThreadIndexAttribute : Attribute
	{
		// Token: 0x0600029D RID: 669 RVA: 0x0000A2A5 File Offset: 0x000084A5
		// Note: this type is marked as 'beforefieldinit'.
		static NativeContainerNeedsThreadIndexAttribute()
		{
			Il2CppClassPointerStore<NativeContainerNeedsThreadIndexAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "NativeContainerNeedsThreadIndexAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeContainerNeedsThreadIndexAttribute>.NativeClassPtr);
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeContainerNeedsThreadIndexAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
