using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Core.Configuration.Internal;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x02000013 RID: 19
	public class MetricsFactory : Object
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x000052FC File Offset: 0x000034FC
		public unsafe MetricsHandler Handler
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsFactory.NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetricsHandler>(intPtr3) : null;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00005354 File Offset: 0x00003554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168882, XrefRangeEnd = 1168897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetricsFactory(MetricsHandler handler, IProjectConfiguration projectConfig)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(projectConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsFactory.NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000053D0 File Offset: 0x000035D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1168897, XrefRangeEnd = 1168905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMetrics Create(string packageName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(packageName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetricsFactory.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IMetrics_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr3) : null;
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005440 File Offset: 0x00003640
		// Note: this type is marked as 'beforefieldinit'.
		static MetricsFactory()
		{
			Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "MetricsFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr);
			MetricsFactory.NativeFieldInfoPtr_m_ProjectConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, "m_ProjectConfig");
			MetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, "<CommonTags>k__BackingField");
			MetricsFactory.NativeFieldInfoPtr_field_Private_MetricsHandler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, "<Handler>k__BackingField");
			MetricsFactory.NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, 100663371);
			MetricsFactory.NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, 100663372);
			MetricsFactory.NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IMetrics_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetricsFactory>.NativeClassPtr, 100663373);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000022DB File Offset: 0x000004DB
		public MetricsFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000054E8 File Offset: 0x000036E8
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000551C File Offset: 0x0000371C
		public unsafe IProjectConfiguration m_ProjectConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_m_ProjectConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IProjectConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_m_ProjectConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005544 File Offset: 0x00003744
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005578 File Offset: 0x00003778
		public unsafe IReadOnlyDictionary<string, string> field_Private_IReadOnlyDictionary_2_String_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000055A0 File Offset: 0x000037A0
		// (set) Token: 0x060000AA RID: 170 RVA: 0x000055D4 File Offset: 0x000037D4
		public unsafe MetricsHandler field_Private_MetricsHandler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_field_Private_MetricsHandler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetricsHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetricsFactory.NativeFieldInfoPtr_field_Private_MetricsHandler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_m_ProjectConfig;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IReadOnlyDictionary_2_String_String_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MetricsHandler_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_get_Handler_Internal_get_MetricsHandler_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MetricsHandler_IProjectConfiguration_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Virtual_Final_New_IMetrics_String_0;
	}
}
