using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200001A RID: 26
	[Serializable]
	public sealed class MetricsPayload : ValueType
	{
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00005F28 File Offset: 0x00004128
		public unsafe Dictionary<string, string> Unity.Services.Core.Telemetry.Internal.ITelemetryPayload.CommonTags
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005F84 File Offset: 0x00004184
		public unsafe int Unity.Services.Core.Telemetry.Internal.ITelemetryPayload.Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168933, XrefRangeEnd = 1168934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00005FDC File Offset: 0x000041DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168934, XrefRangeEnd = 1168946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add(ITelemetryEvent telemetryEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000603C File Offset: 0x0000423C
		// Note: this type is marked as 'beforefieldinit'.
		static MetricsPayload()
		{
			Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "MetricsPayload");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr);
			MetricsPayload.NativeFieldInfoPtr_Metrics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, "Metrics");
			MetricsPayload.NativeFieldInfoPtr_CommonTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, "CommonTags");
			MetricsPayload.NativeFieldInfoPtr_MetricsCommonTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, "MetricsCommonTags");
			MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, 100663381);
			MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, 100663382);
			MetricsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr, 100663383);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003C67 File Offset: 0x00001E67
		public MetricsPayload(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000060E4 File Offset: 0x000042E4
		public MetricsPayload()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricsPayload>.NativeClassPtr))
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000DB RID: 219 RVA: 0x000060F8 File Offset: 0x000042F8
		// (set) Token: 0x060000DC RID: 220 RVA: 0x0000612C File Offset: 0x0000432C
		public unsafe List<Metric> Metrics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_Metrics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Metric>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_Metrics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00006154 File Offset: 0x00004354
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00006188 File Offset: 0x00004388
		public unsafe Dictionary<string, string> CommonTags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_CommonTags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_CommonTags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000DF RID: 223 RVA: 0x000061B0 File Offset: 0x000043B0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x000061E4 File Offset: 0x000043E4
		public unsafe Dictionary<string, string> MetricsCommonTags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_MetricsCommonTags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsPayload.NativeFieldInfoPtr_MetricsCommonTags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_Metrics;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_CommonTags;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_MetricsCommonTags;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0;
	}
}
