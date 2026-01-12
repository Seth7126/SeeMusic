using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.SubsystemsImplementation;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	public static class SubsystemManager : Object
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00002AD0 File Offset: 0x00000CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182753, XrefRangeEnd = 1182764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReloadSubsystemsStarted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_ReloadSubsystemsStarted_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002B04 File Offset: 0x00000D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182764, XrefRangeEnd = 1182775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReloadSubsystemsCompleted()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_ReloadSubsystemsCompleted_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002B38 File Offset: 0x00000D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182775, XrefRangeEnd = 1182785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeIntegratedSubsystem(IntPtr ptr, IntegratedSubsystem subsystem)
		{
			IntPtr* ptr2;
			checked
			{
				ptr2 = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
			}
			ptr2[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(subsystem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_InitializeIntegratedSubsystem_Private_Static_Void_IntPtr_IntegratedSubsystem_0, 0, (void**)ptr2, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002B98 File Offset: 0x00000D98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182785, XrefRangeEnd = 1182816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearSubsystems()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_ClearSubsystems_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002BCC File Offset: 0x00000DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182816, XrefRangeEnd = 1182849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StaticConstructScriptingClassMap()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_StaticConstructScriptingClassMap_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002C00 File Offset: 0x00000E00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182849, XrefRangeEnd = 1182856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSubsystems<T>(List<T> subsystems)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subsystems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.MethodInfoStoreGeneric_GetSubsystems_Public_Static_Void_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002C4C File Offset: 0x00000E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1182856, XrefRangeEnd = 1182868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddSubsystemSubset<TBaseTypeInList, TQueryType>(List<TBaseTypeInList> copyFrom, List<TQueryType> copyTo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(copyFrom);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(copyTo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.MethodInfoStoreGeneric_AddSubsystemSubset_Private_Static_Void_List_1_TBaseTypeInList_List_1_TQueryType_0<TBaseTypeInList, TQueryType>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002CB0 File Offset: 0x00000EB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1182889, RefRangeEnd = 1182891, XrefRangeStart = 1182868, XrefRangeEnd = 1182889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntegratedSubsystem GetIntegratedSubsystemByPtr(IntPtr ptr)
		{
			checked
			{
				IntPtr* ptr2 = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr2 = ref ptr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.NativeMethodInfoPtr_GetIntegratedSubsystemByPtr_Internal_Static_IntegratedSubsystem_IntPtr_0, 0, (void**)ptr2, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IntegratedSubsystem>(intPtr3) : null;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002D0C File Offset: 0x00000F0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1182894, RefRangeEnd = 1182895, XrefRangeStart = 1182891, XrefRangeEnd = 1182894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetInstances<T>(List<T> subsystems)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(subsystems);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SubsystemManager.MethodInfoStoreGeneric_GetInstances_Public_Static_Void_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002D58 File Offset: 0x00000F58
		// Note: this type is marked as 'beforefieldinit'.
		static SubsystemManager()
		{
			Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SubsystemsModule.dll", "UnityEngine", "SubsystemManager");
			SubsystemManager.NativeFieldInfoPtr_beforeReloadSubsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "beforeReloadSubsystems");
			SubsystemManager.NativeFieldInfoPtr_afterReloadSubsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "afterReloadSubsystems");
			SubsystemManager.NativeFieldInfoPtr_s_IntegratedSubsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "s_IntegratedSubsystems");
			SubsystemManager.NativeFieldInfoPtr_s_StandaloneSubsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "s_StandaloneSubsystems");
			SubsystemManager.NativeFieldInfoPtr_s_DeprecatedSubsystems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "s_DeprecatedSubsystems");
			SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "reloadSubsytemsStarted");
			SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsCompleted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, "reloadSubsytemsCompleted");
			SubsystemManager.NativeMethodInfoPtr_ReloadSubsystemsStarted_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663312);
			SubsystemManager.NativeMethodInfoPtr_ReloadSubsystemsCompleted_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663313);
			SubsystemManager.NativeMethodInfoPtr_InitializeIntegratedSubsystem_Private_Static_Void_IntPtr_IntegratedSubsystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663314);
			SubsystemManager.NativeMethodInfoPtr_ClearSubsystems_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663315);
			SubsystemManager.NativeMethodInfoPtr_StaticConstructScriptingClassMap_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663316);
			SubsystemManager.NativeMethodInfoPtr_GetSubsystems_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663318);
			SubsystemManager.NativeMethodInfoPtr_AddSubsystemSubset_Private_Static_Void_List_1_TBaseTypeInList_List_1_TQueryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663319);
			SubsystemManager.NativeMethodInfoPtr_GetIntegratedSubsystemByPtr_Internal_Static_IntegratedSubsystem_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663320);
			SubsystemManager.NativeMethodInfoPtr_GetInstances_Public_Static_Void_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr, 100663321);
			SubsystemManager.ReportSingleSubsystemAnalyticsDelegateField = IL2CPP.ResolveICall<SubsystemManager.ReportSingleSubsystemAnalyticsDelegate>("UnityEngine.SubsystemManager::ReportSingleSubsystemAnalytics");
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000022C2 File Offset: 0x000004C2
		public SubsystemManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002ED0 File Offset: 0x000010D0
		// (set) Token: 0x0600004B RID: 75 RVA: 0x00002EFB File Offset: 0x000010FB
		public unsafe static Action beforeReloadSubsystems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_beforeReloadSubsystems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_beforeReloadSubsystems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002F10 File Offset: 0x00001110
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00002F3B File Offset: 0x0000113B
		public unsafe static Action afterReloadSubsystems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_afterReloadSubsystems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_afterReloadSubsystems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002F50 File Offset: 0x00001150
		// (set) Token: 0x0600004F RID: 79 RVA: 0x00002F7B File Offset: 0x0000117B
		public unsafe static List<IntegratedSubsystem> s_IntegratedSubsystems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_s_IntegratedSubsystems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IntegratedSubsystem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_s_IntegratedSubsystems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000050 RID: 80 RVA: 0x00002F90 File Offset: 0x00001190
		// (set) Token: 0x06000051 RID: 81 RVA: 0x00002FBB File Offset: 0x000011BB
		public unsafe static List<UnityEngine.SubsystemsImplementation.SubsystemWithProvider> s_StandaloneSubsystems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_s_StandaloneSubsystems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.SubsystemsImplementation.SubsystemWithProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_s_StandaloneSubsystems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002FD0 File Offset: 0x000011D0
		// (set) Token: 0x06000053 RID: 83 RVA: 0x00002FFB File Offset: 0x000011FB
		public unsafe static List<Subsystem> s_DeprecatedSubsystems
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_s_DeprecatedSubsystems, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Subsystem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_s_DeprecatedSubsystems, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003010 File Offset: 0x00001210
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000303B File Offset: 0x0000123B
		public unsafe static Action reloadSubsytemsStarted
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsStarted, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsStarted, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003050 File Offset: 0x00001250
		// (set) Token: 0x06000057 RID: 87 RVA: 0x0000307B File Offset: 0x0000127B
		public unsafe static Action reloadSubsytemsCompleted
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsCompleted, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SubsystemManager.NativeFieldInfoPtr_reloadSubsytemsCompleted, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000026DC File Offset: 0x000008DC
		public static void AddDeprecatedSubsystem(Subsystem subsystem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000059 RID: 89 RVA: 0x000026DC File Offset: 0x000008DC
		public static bool RemoveDeprecatedSubsystem(Subsystem subsystem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000026DC File Offset: 0x000008DC
		public static Subsystem FindDeprecatedSubsystemByDescriptor(SubsystemDescriptor descriptor)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003090 File Offset: 0x00001290
		public static void GetAllSubsystemDescriptors(List<ISubsystemDescriptor> descriptors)
		{
			UnityEngine.SubsystemsImplementation.SubsystemDescriptorStore.GetAllSubsystemDescriptors(descriptors);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000026DC File Offset: 0x000008DC
		public static void RemoveIntegratedSubsystemByPtr(IntPtr ptr)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000026DC File Offset: 0x000008DC
		public static void AddStandaloneSubsystem(UnityEngine.SubsystemsImplementation.SubsystemWithProvider subsystem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600005E RID: 94 RVA: 0x000026DC File Offset: 0x000008DC
		public static bool RemoveStandaloneSubsystem(UnityEngine.SubsystemsImplementation.SubsystemWithProvider subsystem)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000026DC File Offset: 0x000008DC
		public static UnityEngine.SubsystemsImplementation.SubsystemWithProvider FindStandaloneSubsystemByDescriptor(UnityEngine.SubsystemsImplementation.SubsystemDescriptorWithProvider descriptor)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000060 RID: 96 RVA: 0x0000309A File Offset: 0x0000129A
		public static void ReportSingleSubsystemAnalytics(string id)
		{
			SubsystemManager.ReportSingleSubsystemAnalyticsDelegateField(IL2CPP.ManagedStringToIl2Cpp(id));
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_beforeReloadSubsystems;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_afterReloadSubsystems;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr_s_IntegratedSubsystems;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr_s_StandaloneSubsystems;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeFieldInfoPtr_s_DeprecatedSubsystems;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeFieldInfoPtr_reloadSubsytemsStarted;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeFieldInfoPtr_reloadSubsytemsCompleted;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_ReloadSubsystemsStarted_Private_Static_Void_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_ReloadSubsystemsCompleted_Private_Static_Void_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_InitializeIntegratedSubsystem_Private_Static_Void_IntPtr_IntegratedSubsystem_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_ClearSubsystems_Private_Static_Void_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_StaticConstructScriptingClassMap_Private_Static_Void_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_GetSubsystems_Public_Static_Void_List_1_T_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_AddSubsystemSubset_Private_Static_Void_List_1_TBaseTypeInList_List_1_TQueryType_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_GetIntegratedSubsystemByPtr_Internal_Static_IntegratedSubsystem_IntPtr_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_GetInstances_Public_Static_Void_List_1_T_0;

		// Token: 0x04000027 RID: 39
		private static readonly SubsystemManager.ReportSingleSubsystemAnalyticsDelegate ReportSingleSubsystemAnalyticsDelegateField;

		// Token: 0x02000010 RID: 16
		private sealed class MethodInfoStoreGeneric_GetSubsystems_Public_Static_Void_List_1_T_0<T>
		{
			// Token: 0x04000028 RID: 40
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SubsystemManager.NativeMethodInfoPtr_GetSubsystems_Public_Static_Void_List_1_T_0, Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000011 RID: 17
		private sealed class MethodInfoStoreGeneric_AddSubsystemSubset_Private_Static_Void_List_1_TBaseTypeInList_List_1_TQueryType_0<TBaseTypeInList, TQueryType>
		{
			// Token: 0x04000029 RID: 41
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SubsystemManager.NativeMethodInfoPtr_AddSubsystemSubset_Private_Static_Void_List_1_TBaseTypeInList_List_1_TQueryType_0, Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TBaseTypeInList>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TQueryType>.NativeClassPtr))
			}))));
		}

		// Token: 0x02000012 RID: 18
		private sealed class MethodInfoStoreGeneric_GetInstances_Public_Static_Void_List_1_T_0<T>
		{
			// Token: 0x0400002A RID: 42
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(SubsystemManager.NativeMethodInfoPtr_GetInstances_Public_Static_Void_List_1_T_0, Il2CppClassPointerStore<SubsystemManager>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000065 RID: 101
		private delegate void ReportSingleSubsystemAnalyticsDelegate(IntPtr id);
	}
}
