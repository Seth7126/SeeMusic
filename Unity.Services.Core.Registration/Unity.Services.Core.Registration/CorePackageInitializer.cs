using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using Unity.Services.Core.Configuration;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Device;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Internal;
using Unity.Services.Core.Internal.Serialization;
using Unity.Services.Core.Scheduler.Internal;
using Unity.Services.Core.Telemetry.Internal;
using Unity.Services.Core.Threading.Internal;

namespace Unity.Services.Core.Registration
{
	// Token: 0x02000002 RID: 2
	public class CorePackageInitializer : Object
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
		public unsafe ActionScheduler ActionScheduler
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_ActionScheduler_Internal_get_ActionScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActionScheduler>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_ActionScheduler_Private_set_Void_ActionScheduler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002104 File Offset: 0x00000304
		// (set) Token: 0x06000004 RID: 4 RVA: 0x0000215C File Offset: 0x0000035C
		public unsafe InstallationId InstallationId
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_InstallationId_Internal_get_InstallationId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<InstallationId>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_InstallationId_Private_set_Void_InstallationId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021B8 File Offset: 0x000003B8
		// (set) Token: 0x06000006 RID: 6 RVA: 0x00002210 File Offset: 0x00000410
		public unsafe ProjectConfiguration ProjectConfig
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_ProjectConfig_Internal_get_ProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ProjectConfiguration>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_ProjectConfig_Private_set_Void_ProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000007 RID: 7 RVA: 0x0000226C File Offset: 0x0000046C
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000022C4 File Offset: 0x000004C4
		public unsafe Environments Environments
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_Environments_Internal_get_Environments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Environments>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_Environments_Private_set_Void_Environments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002320 File Offset: 0x00000520
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002378 File Offset: 0x00000578
		public unsafe ExternalUserId ExternalUserId
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_ExternalUserId_Internal_get_ExternalUserId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExternalUserId>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_ExternalUserId_Private_set_Void_ExternalUserId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000023D4 File Offset: 0x000005D4
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000242C File Offset: 0x0000062C
		public unsafe ICloudProjectId CloudProjectId
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_CloudProjectId_Internal_get_ICloudProjectId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICloudProjectId>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_CloudProjectId_Private_set_Void_ICloudProjectId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002488 File Offset: 0x00000688
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000024E0 File Offset: 0x000006E0
		public unsafe IDiagnosticsFactory DiagnosticsFactory
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_DiagnosticsFactory_Internal_get_IDiagnosticsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnosticsFactory>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_DiagnosticsFactory_Private_set_Void_IDiagnosticsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600000F RID: 15 RVA: 0x0000253C File Offset: 0x0000073C
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002594 File Offset: 0x00000794
		public unsafe IMetricsFactory MetricsFactory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_MetricsFactory_Internal_get_IMetricsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetricsFactory>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_MetricsFactory_Private_set_Void_IMetricsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000025F0 File Offset: 0x000007F0
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002648 File Offset: 0x00000848
		public unsafe UnityThreadUtilsInternal UnityThreadUtils
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_get_UnityThreadUtils_Internal_get_UnityThreadUtilsInternal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityThreadUtilsInternal>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_set_UnityThreadUtils_Private_set_Void_UnityThreadUtilsInternal_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000026A4 File Offset: 0x000008A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181506, XrefRangeEnd = 1181550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_Register_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000026D8 File Offset: 0x000008D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181550, XrefRangeEnd = 1181552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CorePackageInitializer(IJsonSerializer serializer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serializer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000273C File Offset: 0x0000093C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181552, XrefRangeEnd = 1181563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task Initialize(CoreRegistry registry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(registry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000027AC File Offset: 0x000009AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1181566, RefRangeEnd = 1181568, XrefRangeStart = 1181563, XrefRangeEnd = 1181566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HaveInitOptionsChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_HaveInitOptionsChanged_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000027FC File Offset: 0x000009FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181568, XrefRangeEnd = 1181572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeOptionsDependantComponents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_FreeOptionsDependantComponents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002840 File Offset: 0x00000A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181572, XrefRangeEnd = 1181578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeInstallationId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeInstallationId_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002884 File Offset: 0x00000A84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1181584, RefRangeEnd = 1181586, XrefRangeStart = 1181578, XrefRangeEnd = 1181584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeActionScheduler()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeActionScheduler_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000028C8 File Offset: 0x00000AC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1181597, RefRangeEnd = 1181600, XrefRangeStart = 1181586, XrefRangeEnd = 1181597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task InitializeProjectConfigAsync(InitializationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeProjectConfigAsync_Internal_Task_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002938 File Offset: 0x00000B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181600, XrefRangeEnd = 1181615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ProjectConfiguration> GenerateProjectConfigurationAsync(InitializationOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_GenerateProjectConfigurationAsync_Internal_Task_1_ProjectConfiguration_InitializationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ProjectConfiguration>>(intPtr3) : null;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000029A8 File Offset: 0x00000BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181615, XrefRangeEnd = 1181628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<SerializableProjectConfiguration> GetSerializedConfigOrEmptyAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_GetSerializedConfigOrEmptyAsync_Internal_Static_Task_1_SerializableProjectConfiguration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<SerializableProjectConfiguration>>(intPtr3) : null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000029F0 File Offset: 0x00000BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181628, XrefRangeEnd = 1181646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeExternalUserId(IProjectConfiguration projectConfiguration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeExternalUserId_Internal_Void_IProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A4C File Offset: 0x00000C4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1181659, RefRangeEnd = 1181661, XrefRangeStart = 1181646, XrefRangeEnd = 1181659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeEnvironments(IProjectConfiguration projectConfiguration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeEnvironments_Internal_Void_IProjectConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181661, XrefRangeEnd = 1181666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeCloudProjectId(ICloudProjectId cloudProjectId = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudProjectId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeCloudProjectId_Internal_Void_ICloudProjectId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002B04 File Offset: 0x00000D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181666, XrefRangeEnd = 1181668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeDiagnostics(IActionScheduler scheduler, IProjectConfiguration projectConfiguration, ICloudProjectId cloudProjectId, IEnvironments environments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cloudProjectId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(environments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeDiagnostics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002BA8 File Offset: 0x00000DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181668, XrefRangeEnd = 1181670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeMetrics(IActionScheduler scheduler, IProjectConfiguration projectConfiguration, ICloudProjectId cloudProjectId, IEnvironments environments)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scheduler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cloudProjectId);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(environments);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeMetrics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002C4C File Offset: 0x00000E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181670, XrefRangeEnd = 1181675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeUnityThreadUtils()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_InitializeUnityThreadUtils_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002C90 File Offset: 0x00000E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181675, XrefRangeEnd = 1181689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<IDiagnosticsFactory> CreateDiagnosticsComponents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Virtual_Final_New_Task_1_IDiagnosticsFactory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IDiagnosticsFactory>>(intPtr3) : null;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002CE8 File Offset: 0x00000EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181689, XrefRangeEnd = 1181703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<string> GetSerializedProjectConfigurationAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Virtual_Final_New_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002D40 File Offset: 0x00000F40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181703, XrefRangeEnd = 1181731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _Initialize_g__RegisterProvidedComponents_42_0(ref CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique A_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr__Initialize_g__RegisterProvidedComponents_42_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D9C File Offset: 0x00000F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1181734, RefRangeEnd = 1181735, XrefRangeStart = 1181731, XrefRangeEnd = 1181734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool _Initialize_g__SendFailedInitDiagnostic_42_1(Exception reason)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reason);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer.NativeMethodInfoPtr__Initialize_g__SendFailedInitDiagnostic_42_1_Internal_Static_Boolean_Exception_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DF4 File Offset: 0x00000FF4
		// Note: this type is marked as 'beforefieldinit'.
		static CorePackageInitializer()
		{
			Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Registration.dll", "Unity.Services.Core.Registration", "CorePackageInitializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr);
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_ActionScheduler_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<ActionScheduler>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_InstallationId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<InstallationId>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_ProjectConfiguration_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<ProjectConfig>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_Environments_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<Environments>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_ExternalUserId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<ExternalUserId>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_ICloudProjectId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<CloudProjectId>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_IDiagnosticsFactory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<DiagnosticsFactory>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_IMetricsFactory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<MetricsFactory>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_field_Private_UnityThreadUtilsInternal_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<UnityThreadUtils>k__BackingField");
			CorePackageInitializer.NativeFieldInfoPtr_m_Serializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "m_Serializer");
			CorePackageInitializer.NativeFieldInfoPtr_m_CurrentInitializationOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "m_CurrentInitializationOptions");
			CorePackageInitializer.NativeMethodInfoPtr_get_ActionScheduler_Internal_get_ActionScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663297);
			CorePackageInitializer.NativeMethodInfoPtr_set_ActionScheduler_Private_set_Void_ActionScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663298);
			CorePackageInitializer.NativeMethodInfoPtr_get_InstallationId_Internal_get_InstallationId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663299);
			CorePackageInitializer.NativeMethodInfoPtr_set_InstallationId_Private_set_Void_InstallationId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663300);
			CorePackageInitializer.NativeMethodInfoPtr_get_ProjectConfig_Internal_get_ProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663301);
			CorePackageInitializer.NativeMethodInfoPtr_set_ProjectConfig_Private_set_Void_ProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663302);
			CorePackageInitializer.NativeMethodInfoPtr_get_Environments_Internal_get_Environments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663303);
			CorePackageInitializer.NativeMethodInfoPtr_set_Environments_Private_set_Void_Environments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663304);
			CorePackageInitializer.NativeMethodInfoPtr_get_ExternalUserId_Internal_get_ExternalUserId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663305);
			CorePackageInitializer.NativeMethodInfoPtr_set_ExternalUserId_Private_set_Void_ExternalUserId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663306);
			CorePackageInitializer.NativeMethodInfoPtr_get_CloudProjectId_Internal_get_ICloudProjectId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663307);
			CorePackageInitializer.NativeMethodInfoPtr_set_CloudProjectId_Private_set_Void_ICloudProjectId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663308);
			CorePackageInitializer.NativeMethodInfoPtr_get_DiagnosticsFactory_Internal_get_IDiagnosticsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663309);
			CorePackageInitializer.NativeMethodInfoPtr_set_DiagnosticsFactory_Private_set_Void_IDiagnosticsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663310);
			CorePackageInitializer.NativeMethodInfoPtr_get_MetricsFactory_Internal_get_IMetricsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663311);
			CorePackageInitializer.NativeMethodInfoPtr_set_MetricsFactory_Private_set_Void_IMetricsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663312);
			CorePackageInitializer.NativeMethodInfoPtr_get_UnityThreadUtils_Internal_get_UnityThreadUtilsInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663313);
			CorePackageInitializer.NativeMethodInfoPtr_set_UnityThreadUtils_Private_set_Void_UnityThreadUtilsInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663314);
			CorePackageInitializer.NativeMethodInfoPtr_Register_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663315);
			CorePackageInitializer.NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663316);
			CorePackageInitializer.NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663317);
			CorePackageInitializer.NativeMethodInfoPtr_HaveInitOptionsChanged_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663318);
			CorePackageInitializer.NativeMethodInfoPtr_FreeOptionsDependantComponents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663319);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeInstallationId_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663320);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeActionScheduler_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663321);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeProjectConfigAsync_Internal_Task_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663322);
			CorePackageInitializer.NativeMethodInfoPtr_GenerateProjectConfigurationAsync_Internal_Task_1_ProjectConfiguration_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663323);
			CorePackageInitializer.NativeMethodInfoPtr_GetSerializedConfigOrEmptyAsync_Internal_Static_Task_1_SerializableProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663324);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeExternalUserId_Internal_Void_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663325);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeEnvironments_Internal_Void_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663326);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeCloudProjectId_Internal_Void_ICloudProjectId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663327);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeDiagnostics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663328);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeMetrics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663329);
			CorePackageInitializer.NativeMethodInfoPtr_InitializeUnityThreadUtils_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663330);
			CorePackageInitializer.NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Virtual_Final_New_Task_1_IDiagnosticsFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663331);
			CorePackageInitializer.NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Virtual_Final_New_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663332);
			CorePackageInitializer.NativeMethodInfoPtr__Initialize_g__RegisterProvidedComponents_42_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663333);
			CorePackageInitializer.NativeMethodInfoPtr__Initialize_g__SendFailedInitDiagnostic_42_1_Internal_Static_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, 100663334);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000031F8 File Offset: 0x000013F8
		public CorePackageInitializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00003204 File Offset: 0x00001404
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00003238 File Offset: 0x00001438
		public unsafe ActionScheduler field_Private_ActionScheduler_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ActionScheduler_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActionScheduler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ActionScheduler_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00003260 File Offset: 0x00001460
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00003294 File Offset: 0x00001494
		public unsafe InstallationId field_Private_InstallationId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_InstallationId_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InstallationId>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_InstallationId_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000032BC File Offset: 0x000014BC
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000032F0 File Offset: 0x000014F0
		public unsafe ProjectConfiguration field_Private_ProjectConfiguration_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ProjectConfiguration_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProjectConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ProjectConfiguration_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00003318 File Offset: 0x00001518
		// (set) Token: 0x06000030 RID: 48 RVA: 0x0000334C File Offset: 0x0000154C
		public unsafe Environments field_Private_Environments_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_Environments_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Environments>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_Environments_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003374 File Offset: 0x00001574
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000033A8 File Offset: 0x000015A8
		public unsafe ExternalUserId field_Private_ExternalUserId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ExternalUserId_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExternalUserId>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ExternalUserId_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000033D0 File Offset: 0x000015D0
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00003404 File Offset: 0x00001604
		public unsafe ICloudProjectId field_Private_ICloudProjectId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ICloudProjectId_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICloudProjectId>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_ICloudProjectId_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000342C File Offset: 0x0000162C
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00003460 File Offset: 0x00001660
		public unsafe IDiagnosticsFactory field_Private_IDiagnosticsFactory_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_IDiagnosticsFactory_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDiagnosticsFactory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_IDiagnosticsFactory_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003488 File Offset: 0x00001688
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000034BC File Offset: 0x000016BC
		public unsafe IMetricsFactory field_Private_IMetricsFactory_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_IMetricsFactory_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMetricsFactory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_IMetricsFactory_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000034E4 File Offset: 0x000016E4
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00003518 File Offset: 0x00001718
		public unsafe UnityThreadUtilsInternal field_Private_UnityThreadUtilsInternal_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_UnityThreadUtilsInternal_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityThreadUtilsInternal>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_field_Private_UnityThreadUtilsInternal_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003540 File Offset: 0x00001740
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003574 File Offset: 0x00001774
		public unsafe IJsonSerializer m_Serializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_m_Serializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IJsonSerializer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_m_Serializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000359C File Offset: 0x0000179C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000035D0 File Offset: 0x000017D0
		public unsafe InitializationOptions m_CurrentInitializationOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_m_CurrentInitializationOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.NativeFieldInfoPtr_m_CurrentInitializationOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ActionScheduler_0;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_InstallationId_0;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ProjectConfiguration_0;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Environments_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExternalUserId_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICloudProjectId_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IDiagnosticsFactory_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IMetricsFactory_0;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UnityThreadUtilsInternal_0;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_m_Serializer;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentInitializationOptions;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionScheduler_Internal_get_ActionScheduler_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_set_ActionScheduler_Private_set_Void_ActionScheduler_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_get_InstallationId_Internal_get_InstallationId_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_set_InstallationId_Private_set_Void_InstallationId_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_get_ProjectConfig_Internal_get_ProjectConfiguration_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_set_ProjectConfig_Private_set_Void_ProjectConfiguration_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_Environments_Internal_get_Environments_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_set_Environments_Private_set_Void_Environments_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_ExternalUserId_Internal_get_ExternalUserId_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_set_ExternalUserId_Private_set_Void_ExternalUserId_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudProjectId_Internal_get_ICloudProjectId_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_set_CloudProjectId_Private_set_Void_ICloudProjectId_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_get_DiagnosticsFactory_Internal_get_IDiagnosticsFactory_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_set_DiagnosticsFactory_Private_set_Void_IDiagnosticsFactory_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_get_MetricsFactory_Internal_get_IMetricsFactory_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_set_MetricsFactory_Private_set_Void_IMetricsFactory_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_get_UnityThreadUtils_Internal_get_UnityThreadUtilsInternal_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityThreadUtils_Private_set_Void_UnityThreadUtilsInternal_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_Register_Private_Static_Void_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IJsonSerializer_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Final_New_Task_CoreRegistry_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_HaveInitOptionsChanged_Private_Boolean_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_FreeOptionsDependantComponents_Private_Void_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_InitializeInstallationId_Internal_Void_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_InitializeActionScheduler_Internal_Void_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_InitializeProjectConfigAsync_Internal_Task_InitializationOptions_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_GenerateProjectConfigurationAsync_Internal_Task_1_ProjectConfiguration_InitializationOptions_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedConfigOrEmptyAsync_Internal_Static_Task_1_SerializableProjectConfiguration_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_InitializeExternalUserId_Internal_Void_IProjectConfiguration_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_InitializeEnvironments_Internal_Void_IProjectConfiguration_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_InitializeCloudProjectId_Internal_Void_ICloudProjectId_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDiagnostics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_InitializeMetrics_Internal_Void_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_InitializeUnityThreadUtils_Internal_Void_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_CreateDiagnosticsComponents_Public_Virtual_Final_New_Task_1_IDiagnosticsFactory_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_GetSerializedProjectConfigurationAsync_Public_Virtual_Final_New_Task_1_String_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__RegisterProvidedComponents_42_0_Private_Void_byref_ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr__Initialize_g__SendFailedInitDiagnostic_42_1_Internal_Static_Boolean_Exception_0;

		// Token: 0x02000003 RID: 3
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<>c__DisplayClass42_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique : ValueType
		{
			// Token: 0x0600003F RID: 63 RVA: 0x000035F8 File Offset: 0x000017F8
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique()
			{
				Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr);
				CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr, "registry");
				CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr, "<>4__this");
			}

			// Token: 0x06000040 RID: 64 RVA: 0x0000364B File Offset: 0x0000184B
			public ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000041 RID: 65 RVA: 0x00003654 File Offset: 0x00001854
			public ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000042 RID: 66 RVA: 0x00003668 File Offset: 0x00001868
			// (set) Token: 0x06000043 RID: 67 RVA: 0x0000369C File Offset: 0x0000189C
			public unsafe CoreRegistry registry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_registry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_registry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000044 RID: 68 RVA: 0x000036C4 File Offset: 0x000018C4
			// (set) Token: 0x06000045 RID: 69 RVA: 0x000036F8 File Offset: 0x000018F8
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeFieldInfoPtr_registry;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;
		}

		// Token: 0x02000004 RID: 4
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<Initialize>d__42")]
		public sealed class _Initialize_d__42 : ValueType
		{
			// Token: 0x06000046 RID: 70 RVA: 0x00003720 File Offset: 0x00001920
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181163, XrefRangeEnd = 1181289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._Initialize_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000047 RID: 71 RVA: 0x00003768 File Offset: 0x00001968
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181289, XrefRangeEnd = 1181293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._Initialize_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000048 RID: 72 RVA: 0x000037C8 File Offset: 0x000019C8
			// Note: this type is marked as 'beforefieldinit'.
			static _Initialize_d__42()
			{
				Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<Initialize>d__42");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr);
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_registry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "registry");
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "<>4__this");
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "<>8__1");
				CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._Initialize_d__42.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, 100663335);
				CorePackageInitializer._Initialize_d__42.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr, 100663336);
			}

			// Token: 0x06000049 RID: 73 RVA: 0x0000364B File Offset: 0x0000184B
			public _Initialize_d__42(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600004A RID: 74 RVA: 0x00003893 File Offset: 0x00001A93
			public _Initialize_d__42()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._Initialize_d__42>.NativeClassPtr))
			{
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600004B RID: 75 RVA: 0x000038A8 File Offset: 0x00001AA8
			// (set) Token: 0x0600004C RID: 76 RVA: 0x000038D0 File Offset: 0x00001AD0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600004D RID: 77 RVA: 0x000038F4 File Offset: 0x00001AF4
			// (set) Token: 0x0600004E RID: 78 RVA: 0x00003926 File Offset: 0x00001B26
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600004F RID: 79 RVA: 0x0000395C File Offset: 0x00001B5C
			// (set) Token: 0x06000050 RID: 80 RVA: 0x00003990 File Offset: 0x00001B90
			public unsafe CoreRegistry registry
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_registry);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRegistry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_registry), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000051 RID: 81 RVA: 0x000039B8 File Offset: 0x00001BB8
			// (set) Token: 0x06000052 RID: 82 RVA: 0x000039EC File Offset: 0x00001BEC
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700001B RID: 27
			// (get) Token: 0x06000053 RID: 83 RVA: 0x00003A14 File Offset: 0x00001C14
			// (set) Token: 0x06000054 RID: 84 RVA: 0x00003A46 File Offset: 0x00001C46
			public CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___8__1);
					return new CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___8__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CorePackageInitializer.ValueTypeCompilerGeneratedNPrivateSealedCoreCoUnique>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700001C RID: 28
			// (get) Token: 0x06000055 RID: 85 RVA: 0x00003A7C File Offset: 0x00001C7C
			// (set) Token: 0x06000056 RID: 86 RVA: 0x00003AAE File Offset: 0x00001CAE
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._Initialize_d__42.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeFieldInfoPtr_registry;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000005 RID: 5
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<InitializeProjectConfigAsync>d__47")]
		public sealed class _InitializeProjectConfigAsync_d__47 : ValueType
		{
			// Token: 0x06000057 RID: 87 RVA: 0x00003AE4 File Offset: 0x00001CE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181293, XrefRangeEnd = 1181336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000058 RID: 88 RVA: 0x00003B2C File Offset: 0x00001D2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181336, XrefRangeEnd = 1181340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000059 RID: 89 RVA: 0x00003B8C File Offset: 0x00001D8C
			// Note: this type is marked as 'beforefieldinit'.
			static _InitializeProjectConfigAsync_d__47()
			{
				Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<InitializeProjectConfigAsync>d__47");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr);
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, "<>4__this");
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, "options");
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, 100663337);
				CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr, 100663338);
			}

			// Token: 0x0600005A RID: 90 RVA: 0x0000364B File Offset: 0x0000184B
			public _InitializeProjectConfigAsync_d__47(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00003C43 File Offset: 0x00001E43
			public _InitializeProjectConfigAsync_d__47()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._InitializeProjectConfigAsync_d__47>.NativeClassPtr))
			{
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x0600005C RID: 92 RVA: 0x00003C58 File Offset: 0x00001E58
			// (set) Token: 0x0600005D RID: 93 RVA: 0x00003C80 File Offset: 0x00001E80
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x0600005E RID: 94 RVA: 0x00003CA4 File Offset: 0x00001EA4
			// (set) Token: 0x0600005F RID: 95 RVA: 0x00003CD6 File Offset: 0x00001ED6
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x06000060 RID: 96 RVA: 0x00003D0C File Offset: 0x00001F0C
			// (set) Token: 0x06000061 RID: 97 RVA: 0x00003D40 File Offset: 0x00001F40
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x06000062 RID: 98 RVA: 0x00003D68 File Offset: 0x00001F68
			// (set) Token: 0x06000063 RID: 99 RVA: 0x00003D9C File Offset: 0x00001F9C
			public unsafe InitializationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x06000064 RID: 100 RVA: 0x00003DC4 File Offset: 0x00001FC4
			// (set) Token: 0x06000065 RID: 101 RVA: 0x00003DF8 File Offset: 0x00001FF8
			public unsafe TaskAwaiter<ProjectConfiguration> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<ProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._InitializeProjectConfigAsync_d__47.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000042 RID: 66
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000006 RID: 6
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<GenerateProjectConfigurationAsync>d__48")]
		public sealed class _GenerateProjectConfigurationAsync_d__48 : ValueType
		{
			// Token: 0x06000066 RID: 102 RVA: 0x00003E20 File Offset: 0x00002020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181340, XrefRangeEnd = 1181383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000067 RID: 103 RVA: 0x00003E68 File Offset: 0x00002068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181383, XrefRangeEnd = 1181389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000068 RID: 104 RVA: 0x00003EC8 File Offset: 0x000020C8
			// Note: this type is marked as 'beforefieldinit'.
			static _GenerateProjectConfigurationAsync_d__48()
			{
				Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<GenerateProjectConfigurationAsync>d__48");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr);
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, "options");
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, "<>4__this");
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, 100663339);
				CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr, 100663340);
			}

			// Token: 0x06000069 RID: 105 RVA: 0x0000364B File Offset: 0x0000184B
			public _GenerateProjectConfigurationAsync_d__48(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600006A RID: 106 RVA: 0x00003F7F File Offset: 0x0000217F
			public _GenerateProjectConfigurationAsync_d__48()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._GenerateProjectConfigurationAsync_d__48>.NativeClassPtr))
			{
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x0600006B RID: 107 RVA: 0x00003F94 File Offset: 0x00002194
			// (set) Token: 0x0600006C RID: 108 RVA: 0x00003FBC File Offset: 0x000021BC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x0600006D RID: 109 RVA: 0x00003FE0 File Offset: 0x000021E0
			// (set) Token: 0x0600006E RID: 110 RVA: 0x00004014 File Offset: 0x00002214
			public unsafe AsyncTaskMethodBuilder<ProjectConfiguration> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<ProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x0600006F RID: 111 RVA: 0x0000403C File Offset: 0x0000223C
			// (set) Token: 0x06000070 RID: 112 RVA: 0x00004070 File Offset: 0x00002270
			public unsafe InitializationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000071 RID: 113 RVA: 0x00004098 File Offset: 0x00002298
			// (set) Token: 0x06000072 RID: 114 RVA: 0x000040CC File Offset: 0x000022CC
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x06000073 RID: 115 RVA: 0x000040F4 File Offset: 0x000022F4
			// (set) Token: 0x06000074 RID: 116 RVA: 0x00004128 File Offset: 0x00002328
			public unsafe TaskAwaiter<SerializableProjectConfiguration> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<SerializableProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GenerateProjectConfigurationAsync_d__48.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000043 RID: 67
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000044 RID: 68
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000045 RID: 69
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04000046 RID: 70
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;

			// Token: 0x04000047 RID: 71
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000048 RID: 72
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000049 RID: 73
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<GetSerializedConfigOrEmptyAsync>d__49")]
		public sealed class _GetSerializedConfigOrEmptyAsync_d__49 : ValueType
		{
			// Token: 0x06000075 RID: 117 RVA: 0x00004150 File Offset: 0x00002350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181389, XrefRangeEnd = 1181429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000076 RID: 118 RVA: 0x00004198 File Offset: 0x00002398
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181429, XrefRangeEnd = 1181435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000077 RID: 119 RVA: 0x000041F8 File Offset: 0x000023F8
			// Note: this type is marked as 'beforefieldinit'.
			static _GetSerializedConfigOrEmptyAsync_d__49()
			{
				Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<GetSerializedConfigOrEmptyAsync>d__49");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr);
				CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr, 100663341);
				CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr, 100663342);
			}

			// Token: 0x06000078 RID: 120 RVA: 0x0000364B File Offset: 0x0000184B
			public _GetSerializedConfigOrEmptyAsync_d__49(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00004287 File Offset: 0x00002487
			public _GetSerializedConfigOrEmptyAsync_d__49()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49>.NativeClassPtr))
			{
			}

			// Token: 0x17000027 RID: 39
			// (get) Token: 0x0600007A RID: 122 RVA: 0x0000429C File Offset: 0x0000249C
			// (set) Token: 0x0600007B RID: 123 RVA: 0x000042C4 File Offset: 0x000024C4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000028 RID: 40
			// (get) Token: 0x0600007C RID: 124 RVA: 0x000042E8 File Offset: 0x000024E8
			// (set) Token: 0x0600007D RID: 125 RVA: 0x0000431C File Offset: 0x0000251C
			public unsafe AsyncTaskMethodBuilder<SerializableProjectConfiguration> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<SerializableProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600007E RID: 126 RVA: 0x00004344 File Offset: 0x00002544
			// (set) Token: 0x0600007F RID: 127 RVA: 0x00004378 File Offset: 0x00002578
			public unsafe TaskAwaiter<SerializableProjectConfiguration> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<SerializableProjectConfiguration>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedConfigOrEmptyAsync_d__49.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400004A RID: 74
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400004B RID: 75
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400004C RID: 76
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400004D RID: 77
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400004E RID: 78
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000008 RID: 8
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<CreateDiagnosticsComponents>d__56")]
		public sealed class _CreateDiagnosticsComponents_d__56 : ValueType
		{
			// Token: 0x06000080 RID: 128 RVA: 0x000043A0 File Offset: 0x000025A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181435, XrefRangeEnd = 1181471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000081 RID: 129 RVA: 0x000043E8 File Offset: 0x000025E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181471, XrefRangeEnd = 1181477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00004448 File Offset: 0x00002648
			// Note: this type is marked as 'beforefieldinit'.
			static _CreateDiagnosticsComponents_d__56()
			{
				Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<CreateDiagnosticsComponents>d__56");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr);
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, "<>4__this");
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, 100663343);
				CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr, 100663344);
			}

			// Token: 0x06000083 RID: 131 RVA: 0x0000364B File Offset: 0x0000184B
			public _CreateDiagnosticsComponents_d__56(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000084 RID: 132 RVA: 0x000044EB File Offset: 0x000026EB
			public _CreateDiagnosticsComponents_d__56()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._CreateDiagnosticsComponents_d__56>.NativeClassPtr))
			{
			}

			// Token: 0x1700002A RID: 42
			// (get) Token: 0x06000085 RID: 133 RVA: 0x00004500 File Offset: 0x00002700
			// (set) Token: 0x06000086 RID: 134 RVA: 0x00004528 File Offset: 0x00002728
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700002B RID: 43
			// (get) Token: 0x06000087 RID: 135 RVA: 0x0000454C File Offset: 0x0000274C
			// (set) Token: 0x06000088 RID: 136 RVA: 0x00004580 File Offset: 0x00002780
			public unsafe AsyncTaskMethodBuilder<IDiagnosticsFactory> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<IDiagnosticsFactory>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002C RID: 44
			// (get) Token: 0x06000089 RID: 137 RVA: 0x000045A8 File Offset: 0x000027A8
			// (set) Token: 0x0600008A RID: 138 RVA: 0x000045DC File Offset: 0x000027DC
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700002D RID: 45
			// (get) Token: 0x0600008B RID: 139 RVA: 0x00004604 File Offset: 0x00002804
			// (set) Token: 0x0600008C RID: 140 RVA: 0x00004636 File Offset: 0x00002836
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._CreateDiagnosticsComponents_d__56.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400004F RID: 79
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000050 RID: 80
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000051 RID: 81
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;

			// Token: 0x04000052 RID: 82
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000053 RID: 83
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000054 RID: 84
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000009 RID: 9
		[ObfuscatedName("Unity.Services.Core.Registration.CorePackageInitializer/<GetSerializedProjectConfigurationAsync>d__58")]
		public sealed class _GetSerializedProjectConfigurationAsync_d__58 : ValueType
		{
			// Token: 0x0600008D RID: 141 RVA: 0x0000466C File Offset: 0x0000286C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181477, XrefRangeEnd = 1181500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600008E RID: 142 RVA: 0x000046B4 File Offset: 0x000028B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181500, XrefRangeEnd = 1181506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600008F RID: 143 RVA: 0x00004714 File Offset: 0x00002914
			// Note: this type is marked as 'beforefieldinit'.
			static _GetSerializedProjectConfigurationAsync_d__58()
			{
				Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CorePackageInitializer>.NativeClassPtr, "<GetSerializedProjectConfigurationAsync>d__58");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr);
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, "<>1__state");
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, "<>t__builder");
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, "<>4__this");
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, "<>u__1");
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, 100663345);
				CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr, 100663346);
			}

			// Token: 0x06000090 RID: 144 RVA: 0x0000364B File Offset: 0x0000184B
			public _GetSerializedProjectConfigurationAsync_d__58(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000091 RID: 145 RVA: 0x000047B7 File Offset: 0x000029B7
			public _GetSerializedProjectConfigurationAsync_d__58()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58>.NativeClassPtr))
			{
			}

			// Token: 0x1700002E RID: 46
			// (get) Token: 0x06000092 RID: 146 RVA: 0x000047CC File Offset: 0x000029CC
			// (set) Token: 0x06000093 RID: 147 RVA: 0x000047F4 File Offset: 0x000029F4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700002F RID: 47
			// (get) Token: 0x06000094 RID: 148 RVA: 0x00004818 File Offset: 0x00002A18
			// (set) Token: 0x06000095 RID: 149 RVA: 0x0000484C File Offset: 0x00002A4C
			public unsafe AsyncTaskMethodBuilder<string> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000030 RID: 48
			// (get) Token: 0x06000096 RID: 150 RVA: 0x00004874 File Offset: 0x00002A74
			// (set) Token: 0x06000097 RID: 151 RVA: 0x000048A8 File Offset: 0x00002AA8
			public unsafe CorePackageInitializer field_Public_CorePackageInitializer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CorePackageInitializer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr_field_Public_CorePackageInitializer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000031 RID: 49
			// (get) Token: 0x06000098 RID: 152 RVA: 0x000048D0 File Offset: 0x00002AD0
			// (set) Token: 0x06000099 RID: 153 RVA: 0x00004902 File Offset: 0x00002B02
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CorePackageInitializer._GetSerializedProjectConfigurationAsync_d__58.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000055 RID: 85
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000056 RID: 86
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000057 RID: 87
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CorePackageInitializer_0;

			// Token: 0x04000058 RID: 88
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
