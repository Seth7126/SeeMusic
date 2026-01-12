using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000AD RID: 173
	[Serializable]
	[StructLayout(2)]
	public struct GlobalDynamicResolutionSettings
	{
		// Token: 0x06000873 RID: 2163 RVA: 0x000283F0 File Offset: 0x000265F0
		[CallerCount(0)]
		public unsafe static GlobalDynamicResolutionSettings NewDefault()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GlobalDynamicResolutionSettings.NativeMethodInfoPtr_NewDefault_Public_Static_GlobalDynamicResolutionSettings_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00028434 File Offset: 0x00026634
		// Note: this type is marked as 'beforefieldinit'.
		static GlobalDynamicResolutionSettings()
		{
			Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "GlobalDynamicResolutionSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr);
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "enabled");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_useMipBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "useMipBias");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_enableDLSS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "enableDLSS");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_DLSSPerfQualitySetting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "DLSSPerfQualitySetting");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_DLSSUseOptimalSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "DLSSUseOptimalSettings");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_DLSSSharpness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "DLSSSharpness");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_maxPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "maxPercentage");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_minPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "minPercentage");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_dynResType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "dynResType");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_upsampleFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "upsampleFilter");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_forceResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "forceResolution");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_forcedPercentage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "forcedPercentage");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_lowResTransparencyMinimumThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "lowResTransparencyMinimumThreshold");
			GlobalDynamicResolutionSettings.NativeFieldInfoPtr_rayTracingHalfResThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, "rayTracingHalfResThreshold");
			GlobalDynamicResolutionSettings.NativeMethodInfoPtr_NewDefault_Public_Static_GlobalDynamicResolutionSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, 100664116);
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00028590 File Offset: 0x00026790
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GlobalDynamicResolutionSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeFieldInfoPtr_enabled;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeFieldInfoPtr_useMipBias;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeFieldInfoPtr_enableDLSS;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeFieldInfoPtr_DLSSPerfQualitySetting;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeFieldInfoPtr_DLSSUseOptimalSettings;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeFieldInfoPtr_DLSSSharpness;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeFieldInfoPtr_maxPercentage;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeFieldInfoPtr_minPercentage;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeFieldInfoPtr_dynResType;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeFieldInfoPtr_upsampleFilter;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeFieldInfoPtr_forceResolution;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeFieldInfoPtr_forcedPercentage;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeFieldInfoPtr_lowResTransparencyMinimumThreshold;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeFieldInfoPtr_rayTracingHalfResThreshold;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_NewDefault_Public_Static_GlobalDynamicResolutionSettings_0;

		// Token: 0x04000627 RID: 1575
		[FieldOffset(0)]
		[MarshalAs(4)]
		public bool enabled;

		// Token: 0x04000628 RID: 1576
		[FieldOffset(1)]
		[MarshalAs(4)]
		public bool useMipBias;

		// Token: 0x04000629 RID: 1577
		[FieldOffset(2)]
		[MarshalAs(4)]
		public bool enableDLSS;

		// Token: 0x0400062A RID: 1578
		[FieldOffset(4)]
		public uint DLSSPerfQualitySetting;

		// Token: 0x0400062B RID: 1579
		[FieldOffset(8)]
		[MarshalAs(4)]
		public bool DLSSUseOptimalSettings;

		// Token: 0x0400062C RID: 1580
		[FieldOffset(12)]
		public float DLSSSharpness;

		// Token: 0x0400062D RID: 1581
		[FieldOffset(16)]
		public float maxPercentage;

		// Token: 0x0400062E RID: 1582
		[FieldOffset(20)]
		public float minPercentage;

		// Token: 0x0400062F RID: 1583
		[FieldOffset(24)]
		public DynamicResolutionType dynResType;

		// Token: 0x04000630 RID: 1584
		[FieldOffset(25)]
		public DynamicResUpscaleFilter upsampleFilter;

		// Token: 0x04000631 RID: 1585
		[FieldOffset(26)]
		[MarshalAs(4)]
		public bool forceResolution;

		// Token: 0x04000632 RID: 1586
		[FieldOffset(28)]
		public float forcedPercentage;

		// Token: 0x04000633 RID: 1587
		[FieldOffset(32)]
		public float lowResTransparencyMinimumThreshold;

		// Token: 0x04000634 RID: 1588
		[FieldOffset(36)]
		public float rayTracingHalfResThreshold;
	}
}
