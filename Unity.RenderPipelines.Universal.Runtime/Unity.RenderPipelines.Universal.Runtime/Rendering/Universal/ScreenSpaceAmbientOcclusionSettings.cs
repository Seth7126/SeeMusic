using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200012D RID: 301
	[Serializable]
	public class ScreenSpaceAmbientOcclusionSettings : Object
	{
		// Token: 0x06001126 RID: 4390 RVA: 0x0004DF64 File Offset: 0x0004C164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 734935, XrefRangeEnd = 734936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScreenSpaceAmbientOcclusionSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenSpaceAmbientOcclusionSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0004DFB0 File Offset: 0x0004C1B0
		// Note: this type is marked as 'beforefieldinit'.
		static ScreenSpaceAmbientOcclusionSettings()
		{
			Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ScreenSpaceAmbientOcclusionSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr);
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Downsample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "Downsample");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_AfterOpaque = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "AfterOpaque");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "Source");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_NormalSamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "NormalSamples");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Intensity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "Intensity");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_DirectLightingStrength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "DirectLightingStrength");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Radius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "Radius");
			ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_SampleCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, "SampleCount");
			ScreenSpaceAmbientOcclusionSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenSpaceAmbientOcclusionSettings>.NativeClassPtr, 100664941);
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public ScreenSpaceAmbientOcclusionSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0004E094 File Offset: 0x0004C294
		// (set) Token: 0x0600112A RID: 4394 RVA: 0x0004E0BC File Offset: 0x0004C2BC
		public unsafe bool Downsample
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Downsample);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Downsample)) = value;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0004E0E0 File Offset: 0x0004C2E0
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x0004E108 File Offset: 0x0004C308
		public unsafe bool AfterOpaque
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_AfterOpaque);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_AfterOpaque)) = value;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0004E12C File Offset: 0x0004C32C
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0004E154 File Offset: 0x0004C354
		public unsafe ScreenSpaceAmbientOcclusionSettings.DepthSource Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Source);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Source)) = value;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0004E178 File Offset: 0x0004C378
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0004E1A0 File Offset: 0x0004C3A0
		public unsafe ScreenSpaceAmbientOcclusionSettings.NormalQuality NormalSamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_NormalSamples);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_NormalSamples)) = value;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0004E1C4 File Offset: 0x0004C3C4
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x0004E1EC File Offset: 0x0004C3EC
		public unsafe float Intensity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Intensity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Intensity)) = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x06001133 RID: 4403 RVA: 0x0004E210 File Offset: 0x0004C410
		// (set) Token: 0x06001134 RID: 4404 RVA: 0x0004E238 File Offset: 0x0004C438
		public unsafe float DirectLightingStrength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_DirectLightingStrength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_DirectLightingStrength)) = value;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x06001135 RID: 4405 RVA: 0x0004E25C File Offset: 0x0004C45C
		// (set) Token: 0x06001136 RID: 4406 RVA: 0x0004E284 File Offset: 0x0004C484
		public unsafe float Radius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Radius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_Radius)) = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x06001137 RID: 4407 RVA: 0x0004E2A8 File Offset: 0x0004C4A8
		// (set) Token: 0x06001138 RID: 4408 RVA: 0x0004E2D0 File Offset: 0x0004C4D0
		public unsafe int SampleCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_SampleCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScreenSpaceAmbientOcclusionSettings.NativeFieldInfoPtr_SampleCount)) = value;
			}
		}

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeFieldInfoPtr_Downsample;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeFieldInfoPtr_AfterOpaque;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeFieldInfoPtr_NormalSamples;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeFieldInfoPtr_Intensity;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeFieldInfoPtr_DirectLightingStrength;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeFieldInfoPtr_Radius;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeFieldInfoPtr_SampleCount;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200012E RID: 302
		public enum DepthSource
		{
			// Token: 0x04000C57 RID: 3159
			Depth,
			// Token: 0x04000C58 RID: 3160
			DepthNormals
		}

		// Token: 0x0200012F RID: 303
		public enum NormalQuality
		{
			// Token: 0x04000C5A RID: 3162
			Low,
			// Token: 0x04000C5B RID: 3163
			Medium,
			// Token: 0x04000C5C RID: 3164
			High
		}
	}
}
