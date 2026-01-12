using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200015E RID: 350
	public static class LightExtensions : Object
	{
		// Token: 0x0600138A RID: 5002 RVA: 0x000580FC File Offset: 0x000562FC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 736923, RefRangeEnd = 736931, XrefRangeStart = 736916, XrefRangeEnd = 736923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UniversalAdditionalLightData GetUniversalAdditionalLightData(this Light light)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightExtensions.NativeMethodInfoPtr_GetUniversalAdditionalLightData_Public_Static_UniversalAdditionalLightData_Light_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniversalAdditionalLightData>(intPtr3) : null;
			}
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x0005815A File Offset: 0x0005635A
		// Note: this type is marked as 'beforefieldinit'.
		static LightExtensions()
		{
			Il2CppClassPointerStore<LightExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightExtensions>.NativeClassPtr);
			LightExtensions.NativeMethodInfoPtr_GetUniversalAdditionalLightData_Public_Static_UniversalAdditionalLightData_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightExtensions>.NativeClassPtr, 100665141);
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public LightExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E22 RID: 3618
		private static readonly IntPtr NativeMethodInfoPtr_GetUniversalAdditionalLightData_Public_Static_UniversalAdditionalLightData_Light_0;
	}
}
