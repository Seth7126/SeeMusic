using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008DD RID: 2269
	[StructLayout(2)]
	public struct CullingAllocationInfo
	{
		// Token: 0x06002EAC RID: 11948 RVA: 0x0009551C File Offset: 0x0009371C
		// Note: this type is marked as 'beforefieldinit'.
		static CullingAllocationInfo()
		{
			Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CullingAllocationInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr);
			CullingAllocationInfo.NativeFieldInfoPtr_visibleLightsPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleLightsPtr");
			CullingAllocationInfo.NativeFieldInfoPtr_visibleOffscreenVertexLightsPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleOffscreenVertexLightsPtr");
			CullingAllocationInfo.NativeFieldInfoPtr_visibleReflectionProbesPtr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleReflectionProbesPtr");
			CullingAllocationInfo.NativeFieldInfoPtr_visibleLightCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleLightCount");
			CullingAllocationInfo.NativeFieldInfoPtr_visibleOffscreenVertexLightCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleOffscreenVertexLightCount");
			CullingAllocationInfo.NativeFieldInfoPtr_visibleReflectionProbeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, "visibleReflectionProbeCount");
		}

		// Token: 0x06002EAD RID: 11949 RVA: 0x000955C4 File Offset: 0x000937C4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CullingAllocationInfo>.NativeClassPtr, ref this));
		}

		// Token: 0x04001CEE RID: 7406
		private static readonly IntPtr NativeFieldInfoPtr_visibleLightsPtr;

		// Token: 0x04001CEF RID: 7407
		private static readonly IntPtr NativeFieldInfoPtr_visibleOffscreenVertexLightsPtr;

		// Token: 0x04001CF0 RID: 7408
		private static readonly IntPtr NativeFieldInfoPtr_visibleReflectionProbesPtr;

		// Token: 0x04001CF1 RID: 7409
		private static readonly IntPtr NativeFieldInfoPtr_visibleLightCount;

		// Token: 0x04001CF2 RID: 7410
		private static readonly IntPtr NativeFieldInfoPtr_visibleOffscreenVertexLightCount;

		// Token: 0x04001CF3 RID: 7411
		private static readonly IntPtr NativeFieldInfoPtr_visibleReflectionProbeCount;

		// Token: 0x04001CF4 RID: 7412
		[FieldOffset(0)]
		public IntPtr visibleLightsPtr;

		// Token: 0x04001CF5 RID: 7413
		[FieldOffset(8)]
		public IntPtr visibleOffscreenVertexLightsPtr;

		// Token: 0x04001CF6 RID: 7414
		[FieldOffset(16)]
		public IntPtr visibleReflectionProbesPtr;

		// Token: 0x04001CF7 RID: 7415
		[FieldOffset(24)]
		public int visibleLightCount;

		// Token: 0x04001CF8 RID: 7416
		[FieldOffset(28)]
		public int visibleOffscreenVertexLightCount;

		// Token: 0x04001CF9 RID: 7417
		[FieldOffset(32)]
		public int visibleReflectionProbeCount;
	}
}
