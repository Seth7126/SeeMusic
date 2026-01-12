using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000044 RID: 68
	public static class Light2DLookupTexture : Object
	{
		// Token: 0x060003B5 RID: 949 RVA: 0x00013FE8 File Offset: 0x000121E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724129, XrefRangeEnd = 724140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture GetLightLookupTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DLookupTexture.NativeMethodInfoPtr_GetLightLookupTexture_Public_Static_Texture_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00014030 File Offset: 0x00012230
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724163, RefRangeEnd = 724165, XrefRangeStart = 724140, XrefRangeEnd = 724163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D CreatePointLightLookupTexture()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Light2DLookupTexture.NativeMethodInfoPtr_CreatePointLightLookupTexture_Private_Static_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00014078 File Offset: 0x00012278
		// Note: this type is marked as 'beforefieldinit'.
		static Light2DLookupTexture()
		{
			Il2CppClassPointerStore<Light2DLookupTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "Light2DLookupTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Light2DLookupTexture>.NativeClassPtr);
			Light2DLookupTexture.NativeFieldInfoPtr_s_PointLightLookupTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Light2DLookupTexture>.NativeClassPtr, "s_PointLightLookupTexture");
			Light2DLookupTexture.NativeMethodInfoPtr_GetLightLookupTexture_Public_Static_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DLookupTexture>.NativeClassPtr, 100663721);
			Light2DLookupTexture.NativeMethodInfoPtr_CreatePointLightLookupTexture_Private_Static_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Light2DLookupTexture>.NativeClassPtr, 100663722);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public Light2DLookupTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x000140E4 File Offset: 0x000122E4
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0001410F File Offset: 0x0001230F
		public unsafe static Texture2D s_PointLightLookupTexture
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Light2DLookupTexture.NativeFieldInfoPtr_s_PointLightLookupTexture, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Light2DLookupTexture.NativeFieldInfoPtr_s_PointLightLookupTexture, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeFieldInfoPtr_s_PointLightLookupTexture;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_GetLightLookupTexture_Public_Static_Texture_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_CreatePointLightLookupTexture_Private_Static_Texture2D_0;
	}
}
