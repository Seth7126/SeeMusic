using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000147 RID: 327
	[StructLayout(2)]
	public struct LightMinMaxZ
	{
		// Token: 0x060012A1 RID: 4769 RVA: 0x00054588 File Offset: 0x00052788
		// Note: this type is marked as 'beforefieldinit'.
		static LightMinMaxZ()
		{
			Il2CppClassPointerStore<LightMinMaxZ>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightMinMaxZ");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightMinMaxZ>.NativeClassPtr);
			LightMinMaxZ.NativeFieldInfoPtr_minZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightMinMaxZ>.NativeClassPtr, "minZ");
			LightMinMaxZ.NativeFieldInfoPtr_maxZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightMinMaxZ>.NativeClassPtr, "maxZ");
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x000545E0 File Offset: 0x000527E0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightMinMaxZ>.NativeClassPtr, ref this));
		}

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeFieldInfoPtr_minZ;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeFieldInfoPtr_maxZ;

		// Token: 0x04000D65 RID: 3429
		[FieldOffset(0)]
		public float minZ;

		// Token: 0x04000D66 RID: 3430
		[FieldOffset(4)]
		public float maxZ;
	}
}
