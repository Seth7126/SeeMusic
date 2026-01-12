using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000E RID: 14
	public class CoreServicesEnvironmentSubject : Object
	{
		// Token: 0x06000053 RID: 83 RVA: 0x0000389C File Offset: 0x00001A9C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1158115, RefRangeEnd = 1158120, XrefRangeStart = 1158100, XrefRangeEnd = 1158115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CoreServicesEnvironmentSubject Instance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr_Instance_Internal_Static_CoreServicesEnvironmentSubject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CoreServicesEnvironmentSubject>(intPtr3) : null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000038E4 File Offset: 0x00001AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158120, XrefRangeEnd = 1158130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SubscribeToUpdatesAndGetCurrent(ICoreServicesEnvironmentObserver newObserver)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newObserver);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr_SubscribeToUpdatesAndGetCurrent_Public_Void_ICoreServicesEnvironmentObserver_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003940 File Offset: 0x00001B40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1158132, RefRangeEnd = 1158134, XrefRangeStart = 1158130, XrefRangeEnd = 1158132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCurrentEnvironment(string currentEnvironment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(currentEnvironment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr_UpdateCurrentEnvironment_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000399C File Offset: 0x00001B9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1158152, RefRangeEnd = 1158153, XrefRangeStart = 1158134, XrefRangeEnd = 1158152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyObservers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr_NotifyObservers_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x000039E0 File Offset: 0x00001BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158153, XrefRangeEnd = 1158156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDefaultLiveEnvironment(string environment)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(environment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr_IsDefaultLiveEnvironment_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00003A48 File Offset: 0x00001C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1158156, XrefRangeEnd = 1158165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CoreServicesEnvironmentSubject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CoreServicesEnvironmentSubject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003A94 File Offset: 0x00001C94
		// Note: this type is marked as 'beforefieldinit'.
		static CoreServicesEnvironmentSubject()
		{
			Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing", "CoreServicesEnvironmentSubject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr);
			CoreServicesEnvironmentSubject.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, "s_Instance");
			CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_LastKnownEnvironment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, "m_LastKnownEnvironment");
			CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_Observers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, "m_Observers");
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr_Instance_Internal_Static_CoreServicesEnvironmentSubject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663332);
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr_SubscribeToUpdatesAndGetCurrent_Public_Void_ICoreServicesEnvironmentObserver_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663333);
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr_UpdateCurrentEnvironment_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663334);
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr_NotifyObservers_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663335);
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr_IsDefaultLiveEnvironment_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663336);
			CoreServicesEnvironmentSubject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CoreServicesEnvironmentSubject>.NativeClassPtr, 100663337);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000027B0 File Offset: 0x000009B0
		public CoreServicesEnvironmentSubject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003B78 File Offset: 0x00001D78
		// (set) Token: 0x0600005C RID: 92 RVA: 0x00003BA3 File Offset: 0x00001DA3
		public unsafe static CoreServicesEnvironmentSubject s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreServicesEnvironmentSubject>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003BB8 File Offset: 0x00001DB8
		// (set) Token: 0x0600005E RID: 94 RVA: 0x00003BE1 File Offset: 0x00001DE1
		public unsafe string m_LastKnownEnvironment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_LastKnownEnvironment);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_LastKnownEnvironment), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003C08 File Offset: 0x00001E08
		// (set) Token: 0x06000060 RID: 96 RVA: 0x00003C3C File Offset: 0x00001E3C
		public unsafe List<ICoreServicesEnvironmentObserver> m_Observers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_Observers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ICoreServicesEnvironmentObserver>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CoreServicesEnvironmentSubject.NativeFieldInfoPtr_m_Observers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_m_LastKnownEnvironment;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_m_Observers;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_Instance_Internal_Static_CoreServicesEnvironmentSubject_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_SubscribeToUpdatesAndGetCurrent_Public_Void_ICoreServicesEnvironmentObserver_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCurrentEnvironment_Internal_Void_String_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_NotifyObservers_Private_Void_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_IsDefaultLiveEnvironment_Internal_Boolean_String_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
