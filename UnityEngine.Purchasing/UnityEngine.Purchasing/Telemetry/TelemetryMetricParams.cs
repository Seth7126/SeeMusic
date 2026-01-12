using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing.Telemetry
{
	// Token: 0x02000043 RID: 67
	public sealed class TelemetryMetricParams : ValueType
	{
		// Token: 0x06000227 RID: 551 RVA: 0x0000BF34 File Offset: 0x0000A134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159280, XrefRangeEnd = 1159281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TelemetryMetricParams(TelemetryMetricTypes metricType, string metricName, double metricTimeSeconds)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref metricType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(metricName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref metricTimeSeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryMetricParams.NativeMethodInfoPtr__ctor_Internal_Void_TelemetryMetricTypes_String_Double_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000BFC4 File Offset: 0x0000A1C4
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryMetricParams()
		{
			Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Telemetry", "TelemetryMetricParams");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr);
			TelemetryMetricParams.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, "type");
			TelemetryMetricParams.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, "name");
			TelemetryMetricParams.NativeFieldInfoPtr_timeSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, "timeSeconds");
			TelemetryMetricParams.NativeMethodInfoPtr__ctor_Internal_Void_TelemetryMetricTypes_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr, 100663517);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000A630 File Offset: 0x00008830
		public TelemetryMetricParams(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000C044 File Offset: 0x0000A244
		public TelemetryMetricParams()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TelemetryMetricParams>.NativeClassPtr))
		{
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600022B RID: 555 RVA: 0x0000C058 File Offset: 0x0000A258
		// (set) Token: 0x0600022C RID: 556 RVA: 0x0000C080 File Offset: 0x0000A280
		public unsafe TelemetryMetricTypes type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600022D RID: 557 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		// (set) Token: 0x0600022E RID: 558 RVA: 0x0000C0CD File Offset: 0x0000A2CD
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600022F RID: 559 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		// (set) Token: 0x06000230 RID: 560 RVA: 0x0000C11C File Offset: 0x0000A31C
		public unsafe double timeSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_timeSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TelemetryMetricParams.NativeFieldInfoPtr_timeSeconds)) = value;
			}
		}

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeFieldInfoPtr_timeSeconds;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_TelemetryMetricTypes_String_Double_0;
	}
}
