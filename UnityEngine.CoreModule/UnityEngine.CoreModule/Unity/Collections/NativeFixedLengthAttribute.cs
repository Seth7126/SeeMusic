using System;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections
{
	// Token: 0x0200006A RID: 106
	public sealed class NativeFixedLengthAttribute : Attribute
	{
		// Token: 0x060001FA RID: 506 RVA: 0x000070E9 File Offset: 0x000052E9
		// Note: this type is marked as 'beforefieldinit'.
		static NativeFixedLengthAttribute()
		{
			Il2CppClassPointerStore<NativeFixedLengthAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections", "NativeFixedLengthAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeFixedLengthAttribute>.NativeClassPtr);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x000020D4 File Offset: 0x000002D4
		public NativeFixedLengthAttribute(IntPtr pointer)
			: base(pointer)
		{
		}
	}
}
