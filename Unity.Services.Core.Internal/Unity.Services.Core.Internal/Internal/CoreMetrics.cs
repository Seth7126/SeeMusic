using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Telemetry.Internal;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000046 RID: 70
	public class CoreMetrics : Object
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000865C File Offset: 0x0000685C
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000086A4 File Offset: 0x000068A4
		public unsafe static CoreMetrics Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160629, XrefRangeEnd = 1160631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreMetrics_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreMetrics>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160631, XrefRangeEnd = 1160635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreMetrics_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600016B RID: 363 RVA: 0x000086F0 File Offset: 0x000068F0
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00008748 File Offset: 0x00006948
		public unsafe IMetrics Metrics
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_get_Metrics_Internal_get_IMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr3) : null;
			}
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_set_Metrics_Internal_set_Void_IMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000087A4 File Offset: 0x000069A4
		public unsafe IDictionary<Type, IMetrics> AllPackageMetrics
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_get_AllPackageMetrics_Internal_get_IDictionary_2_Type_IMetrics_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<Type, IMetrics>>(intPtr3) : null;
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x000087FC File Offset: 0x000069FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160635, XrefRangeEnd = 1160640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendAllPackagesInitSuccessMetric()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_SendAllPackagesInitSuccessMetric_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00008840 File Offset: 0x00006A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160640, XrefRangeEnd = 1160645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendAllPackagesInitTimeMetric(double initTimeSeconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref initTimeSeconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_SendAllPackagesInitTimeMetric_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00008894 File Offset: 0x00006A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160645, XrefRangeEnd = 1160653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendInitTimeMetricForPackage(Type packageType, double initTimeSeconds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(packageType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref initTimeSeconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_SendInitTimeMetricForPackage_Public_Void_Type_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00008900 File Offset: 0x00006B00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160661, RefRangeEnd = 1160662, XrefRangeStart = 1160653, XrefRangeEnd = 1160661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(IProjectConfiguration configuration, IMetricsFactory factory, Type corePackageType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(factory);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(corePackageType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_Initialize_Public_Void_IProjectConfiguration_IMetricsFactory_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000898C File Offset: 0x00006B8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1160700, RefRangeEnd = 1160701, XrefRangeStart = 1160662, XrefRangeEnd = 1160700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FindAndCacheAllPackageMetrics(IProjectConfiguration configuration, IMetricsFactory factory)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(configuration);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(factory);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr_FindAndCacheAllPackageMetrics_Internal_Void_IProjectConfiguration_IMetricsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00008A00 File Offset: 0x00006C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160701, XrefRangeEnd = 1160710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreMetrics()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreMetrics.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00008A4C File Offset: 0x00006C4C
		// Note: this type is marked as 'beforefieldinit'.
		static CoreMetrics()
		{
			Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "CoreMetrics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr);
			CoreMetrics.NativeFieldInfoPtr_field_Private_Static_CoreMetrics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, "<Instance>k__BackingField");
			CoreMetrics.NativeFieldInfoPtr_field_Private_IMetrics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, "<Metrics>k__BackingField");
			CoreMetrics.NativeFieldInfoPtr_field_Private_IDictionary_2_Type_IMetrics_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, "<AllPackageMetrics>k__BackingField");
			CoreMetrics.NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663431);
			CoreMetrics.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663432);
			CoreMetrics.NativeMethodInfoPtr_get_Metrics_Internal_get_IMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663433);
			CoreMetrics.NativeMethodInfoPtr_set_Metrics_Internal_set_Void_IMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663434);
			CoreMetrics.NativeMethodInfoPtr_get_AllPackageMetrics_Internal_get_IDictionary_2_Type_IMetrics_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663435);
			CoreMetrics.NativeMethodInfoPtr_SendAllPackagesInitSuccessMetric_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663436);
			CoreMetrics.NativeMethodInfoPtr_SendAllPackagesInitTimeMetric_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663437);
			CoreMetrics.NativeMethodInfoPtr_SendInitTimeMetricForPackage_Public_Void_Type_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663438);
			CoreMetrics.NativeMethodInfoPtr_Initialize_Public_Void_IProjectConfiguration_IMetricsFactory_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663439);
			CoreMetrics.NativeMethodInfoPtr_FindAndCacheAllPackageMetrics_Internal_Void_IProjectConfiguration_IMetricsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663440);
			CoreMetrics.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreMetrics>.NativeClassPtr, 100663441);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00002E68 File Offset: 0x00001068
		public CoreMetrics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00008B94 File Offset: 0x00006D94
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00008BBF File Offset: 0x00006DBF
		public unsafe static CoreMetrics field_Private_Static_CoreMetrics_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreMetrics.NativeFieldInfoPtr_field_Private_Static_CoreMetrics_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreMetrics>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreMetrics.NativeFieldInfoPtr_field_Private_Static_CoreMetrics_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00008BD4 File Offset: 0x00006DD4
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00008C08 File Offset: 0x00006E08
		public unsafe IMetrics field_Private_IMetrics_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreMetrics.NativeFieldInfoPtr_field_Private_IMetrics_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMetrics>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreMetrics.NativeFieldInfoPtr_field_Private_IMetrics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00008C30 File Offset: 0x00006E30
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00008C64 File Offset: 0x00006E64
		public unsafe IDictionary<Type, IMetrics> field_Private_IDictionary_2_Type_IMetrics_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreMetrics.NativeFieldInfoPtr_field_Private_IDictionary_2_Type_IMetrics_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<Type, IMetrics>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreMetrics.NativeFieldInfoPtr_field_Private_IDictionary_2_Type_IMetrics_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_CoreMetrics_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMetrics_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDictionary_2_Type_IMetrics_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_CoreMetrics_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_CoreMetrics_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_get_Metrics_Internal_get_IMetrics_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_set_Metrics_Internal_set_Void_IMetrics_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_get_AllPackageMetrics_Internal_get_IDictionary_2_Type_IMetrics_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_SendAllPackagesInitSuccessMetric_Public_Void_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_SendAllPackagesInitTimeMetric_Public_Void_Double_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_SendInitTimeMetricForPackage_Public_Void_Type_Double_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_IProjectConfiguration_IMetricsFactory_Type_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_FindAndCacheAllPackageMetrics_Internal_Void_IProjectConfiguration_IMetricsFactory_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
