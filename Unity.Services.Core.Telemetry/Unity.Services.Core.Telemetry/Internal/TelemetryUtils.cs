using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Unity.Services.Core.Configuration.Internal;
using Unity.Services.Core.Environments.Internal;
using Unity.Services.Core.Scheduler.Internal;
using UnityEngine;

namespace Unity.Services.Core.Telemetry.Internal
{
	// Token: 0x0200002B RID: 43
	public static class TelemetryUtils : global::Il2CppSystem.Object
	{
		// Token: 0x06000142 RID: 322 RVA: 0x00007B98 File Offset: 0x00005D98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169222, RefRangeEnd = 1169224, XrefRangeStart = 1169139, XrefRangeEnd = 1169222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMetricsFactory CreateMetricsFactory(IActionScheduler scheduler, IProjectConfiguration projectConfiguration, ICloudProjectId cloudProjectId, IEnvironments environments)
		{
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.NativeMethodInfoPtr_CreateMetricsFactory_Public_Static_IMetricsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMetricsFactory>(intPtr3) : null;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007C40 File Offset: 0x00005E40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1169301, RefRangeEnd = 1169304, XrefRangeStart = 1169224, XrefRangeEnd = 1169301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IDiagnosticsFactory CreateDiagnosticsFactory(IActionScheduler scheduler, IProjectConfiguration projectConfiguration, ICloudProjectId cloudProjectId, IEnvironments environments)
		{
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.NativeMethodInfoPtr_CreateDiagnosticsFactory_Public_Static_IDiagnosticsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDiagnosticsFactory>(intPtr3) : null;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007CE8 File Offset: 0x00005EE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169311, RefRangeEnd = 1169313, XrefRangeStart = 1169304, XrefRangeEnd = 1169311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTelemetryDisabled(IProjectConfiguration projectConfiguration)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.NativeMethodInfoPtr_IsTelemetryDisabled_Private_Static_Boolean_IProjectConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00007D40 File Offset: 0x00005F40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1169321, RefRangeEnd = 1169322, XrefRangeStart = 1169313, XrefRangeEnd = 1169321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICachePersister<TPayload> CreateCachePersister<TPayload>(string fileName, RuntimePlatform platform)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref platform;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.MethodInfoStoreGeneric_CreateCachePersister_Internal_Static_ICachePersister_1_TPayload_String_RuntimePlatform_0<TPayload>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICachePersister<TPayload>>(intPtr3) : null;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00007DB4 File Offset: 0x00005FB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1169361, RefRangeEnd = 1169363, XrefRangeStart = 1169322, XrefRangeEnd = 1169361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TelemetryConfig CreateTelemetryConfig(IProjectConfiguration projectConfiguration)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(projectConfiguration);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.NativeMethodInfoPtr_CreateTelemetryConfig_Internal_Static_TelemetryConfig_IProjectConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TelemetryConfig>(intPtr3) : null;
			}
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00007E14 File Offset: 0x00006014
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool LogTelemetryException(Exception e, bool predicateValue = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref predicateValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TelemetryUtils.NativeMethodInfoPtr_LogTelemetryException_Public_Static_Boolean_Exception_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00007E80 File Offset: 0x00006080
		// Note: this type is marked as 'beforefieldinit'.
		static TelemetryUtils()
		{
			Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Telemetry.dll", "Unity.Services.Core.Telemetry.Internal", "TelemetryUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr);
			TelemetryUtils.NativeMethodInfoPtr_CreateMetricsFactory_Public_Static_IMetricsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663412);
			TelemetryUtils.NativeMethodInfoPtr_CreateDiagnosticsFactory_Public_Static_IDiagnosticsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663413);
			TelemetryUtils.NativeMethodInfoPtr_IsTelemetryDisabled_Private_Static_Boolean_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663414);
			TelemetryUtils.NativeMethodInfoPtr_CreateCachePersister_Internal_Static_ICachePersister_1_TPayload_String_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663415);
			TelemetryUtils.NativeMethodInfoPtr_CreateTelemetryConfig_Internal_Static_TelemetryConfig_IProjectConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663416);
			TelemetryUtils.NativeMethodInfoPtr_LogTelemetryException_Public_Static_Boolean_Exception_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr, 100663417);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000022DB File Offset: 0x000004DB
		public TelemetryUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_CreateMetricsFactory_Public_Static_IMetricsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_CreateDiagnosticsFactory_Public_Static_IDiagnosticsFactory_IActionScheduler_IProjectConfiguration_ICloudProjectId_IEnvironments_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_IsTelemetryDisabled_Private_Static_Boolean_IProjectConfiguration_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_CreateCachePersister_Internal_Static_ICachePersister_1_TPayload_String_RuntimePlatform_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_CreateTelemetryConfig_Internal_Static_TelemetryConfig_IProjectConfiguration_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_LogTelemetryException_Public_Static_Boolean_Exception_Boolean_0;

		// Token: 0x0200002C RID: 44
		private sealed class MethodInfoStoreGeneric_CreateCachePersister_Internal_Static_ICachePersister_1_TPayload_String_RuntimePlatform_0<TPayload>
		{
			// Token: 0x040000C6 RID: 198
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(TelemetryUtils.NativeMethodInfoPtr_CreateCachePersister_Internal_Static_ICachePersister_1_TPayload_String_RuntimePlatform_0, Il2CppClassPointerStore<TelemetryUtils>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TPayload>.NativeClassPtr)) }))));
		}
	}
}
