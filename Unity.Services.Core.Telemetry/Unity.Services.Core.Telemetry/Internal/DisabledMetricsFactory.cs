using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000011 RID: 17
	public class DisabledMetricsFactory : Object
	{
		// Token: 0x0600008D RID: 141 RVA: 0x00004C84 File Offset: 0x00002E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168840, XrefRangeEnd = 1168844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMetrics Unity_Services_Core_Telemetry_Internal_IMetricsFactory_Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetricsFactory.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetricsFactory_Create_Private_Virtual_Final_New_IMetrics_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr3) : null;
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004CF4 File Offset: 0x00002EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168844, XrefRangeEnd = 1168853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisabledMetricsFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisabledMetricsFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004D40 File Offset: 0x00002F40
		// Note: this type is marked as 'beforefieldinit'.
		static DisabledMetricsFactory()
		{
			Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "DisabledMetricsFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr);
			DisabledMetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr, "<Unity.Services.Core.Telemetry.Internal.IMetricsFactory.CommonTags>k__BackingField");
			DisabledMetricsFactory.NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetricsFactory_Create_Private_Virtual_Final_New_IMetrics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr, 100663362);
			DisabledMetricsFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisabledMetricsFactory>.NativeClassPtr, 100663363);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000022DB File Offset: 0x000004DB
		public DisabledMetricsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00004DAC File Offset: 0x00002FAC
		// (set) Token: 0x06000092 RID: 146 RVA: 0x00004DE0 File Offset: 0x00002FE0
		public unsafe IReadOnlyDictionary<string, string> field_Private_IReadOnlyDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisabledMetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisabledMetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_Unity_Services_Core_Telemetry_Internal_IMetricsFactory_Create_Private_Virtual_Final_New_IMetrics_String_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
