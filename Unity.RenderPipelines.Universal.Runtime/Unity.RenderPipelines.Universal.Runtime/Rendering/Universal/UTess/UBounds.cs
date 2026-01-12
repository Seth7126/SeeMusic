using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal.UTess
{
	// Token: 0x020001E0 RID: 480
	[StructLayout(2)]
	public struct UBounds
	{
		// Token: 0x0600200F RID: 8207 RVA: 0x0008AF98 File Offset: 0x00089198
		// Note: this type is marked as 'beforefieldinit'.
		static UBounds()
		{
			Il2CppClassPointerStore<UBounds>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal.UTess", "UBounds");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UBounds>.NativeClassPtr);
			UBounds.NativeFieldInfoPtr_min = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UBounds>.NativeClassPtr, "min");
			UBounds.NativeFieldInfoPtr_max = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UBounds>.NativeClassPtr, "max");
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x0008AFF0 File Offset: 0x000891F0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UBounds>.NativeClassPtr, ref this));
		}

		// Token: 0x04001651 RID: 5713
		private static readonly IntPtr NativeFieldInfoPtr_min;

		// Token: 0x04001652 RID: 5714
		private static readonly IntPtr NativeFieldInfoPtr_max;

		// Token: 0x04001653 RID: 5715
		[FieldOffset(0)]
		public double2 min;

		// Token: 0x04001654 RID: 5716
		[FieldOffset(16)]
		public double2 max;
	}
}
