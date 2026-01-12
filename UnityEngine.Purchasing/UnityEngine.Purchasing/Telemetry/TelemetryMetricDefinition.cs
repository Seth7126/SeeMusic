using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000040 RID: 64
	public sealed class TelemetryMetricDefinition : ValueType
	{
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001EF RID: 495 RVA: 0x0000B240 File Offset: 0x00009440
		public unsafe TelemetryMetricTypes MetricType
		{
			[CallerCount(132)]
			[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricDefinition.NativeMethodInfoPtr_get_MetricType_Public_get_TelemetryMetricTypes_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000B298 File Offset: 0x00009498
		public unsafe string MetricName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricDefinition.NativeMethodInfoPtr_get_MetricName_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000B2E8 File Offset: 0x000094E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159245, XrefRangeEnd = 1159246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryMetricDefinition(string metricName, TelemetryMetricTypes metricType = TelemetryMetricTypes.Histogram)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(metricName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metricType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricDefinition.NativeMethodInfoPtr__ctor_Public_Void_String_TelemetryMetricTypes_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000B364 File Offset: 0x00009564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159246, XrefRangeEnd = 1159247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static implicit operator TelemetryMetricDefinition(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricDefinition.NativeMethodInfoPtr_op_Implicit_Public_Static_TelemetryMetricDefinition_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TelemetryMetricDefinition(intPtr);
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000B3B8 File Offset: 0x000095B8
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricDefinition()
		{
			Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr);
			TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_TelemetryMetricTypes_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, "<MetricType>k__BackingField");
			TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, "<MetricName>k__BackingField");
			TelemetryMetricDefinition.NativeMethodInfoPtr_get_MetricType_Public_get_TelemetryMetricTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, 100663509);
			TelemetryMetricDefinition.NativeMethodInfoPtr_get_MetricName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, 100663510);
			TelemetryMetricDefinition.NativeMethodInfoPtr__ctor_Public_Void_String_TelemetryMetricTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, 100663511);
			TelemetryMetricDefinition.NativeMethodInfoPtr_op_Implicit_Public_Static_TelemetryMetricDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr, 100663512);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000A630 File Offset: 0x00008830
		public TelemetryMetricDefinition(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000B460 File Offset: 0x00009660
		public TelemetryMetricDefinition()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricDefinition>.NativeClassPtr))
		{
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000B474 File Offset: 0x00009674
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000B49C File Offset: 0x0000969C
		public unsafe TelemetryMetricTypes field_Private_TelemetryMetricTypes_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_TelemetryMetricTypes_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_TelemetryMetricTypes_0)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000B4C0 File Offset: 0x000096C0
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000B4E9 File Offset: 0x000096E9
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricDefinition.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_TelemetryMetricTypes_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_get_MetricType_Public_get_TelemetryMetricTypes_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_get_MetricName_Public_get_String_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_TelemetryMetricTypes_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_TelemetryMetricDefinition_String_0;
	}
}
