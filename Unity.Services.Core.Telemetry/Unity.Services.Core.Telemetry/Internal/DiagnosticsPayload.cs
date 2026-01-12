using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000016 RID: 22
	[Serializable]
	public sealed class DiagnosticsPayload : ValueType
	{
		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000058CC File Offset: 0x00003ACC
		public unsafe Dictionary<string, string> Unity.Services.Core.Telemetry.Internal.ITelemetryPayload.CommonTags
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr3) : null;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00005928 File Offset: 0x00003B28
		public unsafe int Unity.Services.Core.Telemetry.Internal.ITelemetryPayload.Count
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1168906, RefRangeEnd = 1168909, XrefRangeStart = 1168905, XrefRangeEnd = 1168906, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005980 File Offset: 0x00003B80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1168932, RefRangeEnd = 1168933, XrefRangeStart = 1168909, XrefRangeEnd = 1168932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add(ITelemetryEvent telemetryEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(telemetryEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x000059E0 File Offset: 0x00003BE0
		// Note: this type is marked as 'beforefieldinit'.
		static DiagnosticsPayload()
		{
			Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DiagnosticsPayload");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr);
			DiagnosticsPayload.NativeFieldInfoPtr_Diagnostics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, "Diagnostics");
			DiagnosticsPayload.NativeFieldInfoPtr_CommonTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, "CommonTags");
			DiagnosticsPayload.NativeFieldInfoPtr_DiagnosticsCommonTags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, "DiagnosticsCommonTags");
			DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, 100663375);
			DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, 100663376);
			DiagnosticsPayload.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr, 100663377);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00003C67 File Offset: 0x00001E67
		public DiagnosticsPayload(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005A88 File Offset: 0x00003C88
		public DiagnosticsPayload()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiagnosticsPayload>.NativeClassPtr))
		{
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005A9C File Offset: 0x00003C9C
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005AD0 File Offset: 0x00003CD0
		public unsafe List<Diagnostic> Diagnostics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_Diagnostics);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Diagnostic>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_Diagnostics), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005AF8 File Offset: 0x00003CF8
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005B2C File Offset: 0x00003D2C
		public unsafe Dictionary<string, string> CommonTags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_CommonTags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_CommonTags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005B54 File Offset: 0x00003D54
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005B88 File Offset: 0x00003D88
		public unsafe Dictionary<string, string> DiagnosticsCommonTags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_DiagnosticsCommonTags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiagnosticsPayload.NativeFieldInfoPtr_DiagnosticsCommonTags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_Diagnostics;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr_CommonTags;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_DiagnosticsCommonTags;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_CommonTags_Private_Virtual_Final_New_get_Dictionary_2_String_String_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_get_Count_Private_Virtual_Final_New_get_Int32_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_ITelemetryPayload_Add_Private_Virtual_Final_New_Void_ITelemetryEvent_0;
	}
}
