using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000010 RID: 16
	public class DisabledMetrics : Object
	{
		// Token: 0x06000087 RID: 135 RVA: 0x00004A2C File Offset: 0x00002C2C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric(string name, double value, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004AB0 File Offset: 0x00002CB0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric(string name, double time, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004B34 File Offset: 0x00002D34
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric(string name, double value, IDictionary<string, string> tags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tags);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004BB8 File Offset: 0x00002DB8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisabledMetrics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetrics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004C04 File Offset: 0x00002E04
		// Note: this type is marked as 'beforefieldinit'.
		static DisabledMetrics()
		{
			Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DisabledMetrics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr);
			DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr, 100663358);
			DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr, 100663359);
			DisabledMetrics.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr, 100663360);
			DisabledMetrics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetrics>.NativeClassPtr, 100663361);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000022DB File Offset: 0x000004DB
		public DisabledMetrics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendGaugeMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendHistogramMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetrics_SendSumMetric_Private_Virtual_Final_New_Void_String_Double_IDictionary_2_String_String_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
