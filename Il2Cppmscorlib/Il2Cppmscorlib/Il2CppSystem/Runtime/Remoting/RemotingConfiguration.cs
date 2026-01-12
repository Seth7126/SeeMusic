using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Runtime.Remoting
{
	// Token: 0x0200042B RID: 1067
	public static class RemotingConfiguration : Object
	{
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060033DF RID: 13279 RVA: 0x001231C0 File Offset: 0x001213C0
		// (set) Token: 0x060033E0 RID: 13280 RVA: 0x001231FC File Offset: 0x001213FC
		public unsafe static string ApplicationName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319019, XrefRangeEnd = 1319023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_get_ApplicationName_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319023, XrefRangeEnd = 1319029, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_set_ApplicationName_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060033E1 RID: 13281 RVA: 0x00123248 File Offset: 0x00121448
		public unsafe static string ProcessId
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1319042, RefRangeEnd = 1319045, XrefRangeStart = 1319029, XrefRangeEnd = 1319042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_get_ProcessId_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060033E2 RID: 13282 RVA: 0x00123284 File Offset: 0x00121484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319083, RefRangeEnd = 1319084, XrefRangeStart = 1319045, XrefRangeEnd = 1319083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadDefaultDelayedChannels()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_LoadDefaultDelayedChannels_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033E3 RID: 13283 RVA: 0x001232B8 File Offset: 0x001214B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319095, RefRangeEnd = 1319096, XrefRangeStart = 1319084, XrefRangeEnd = 1319095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsActivationAllowed(Type svrType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(svrType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_IsActivationAllowed_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033E4 RID: 13284 RVA: 0x00123310 File Offset: 0x00121510
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319110, RefRangeEnd = 1319111, XrefRangeStart = 1319096, XrefRangeEnd = 1319110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ActivatedClientTypeEntry IsRemotelyActivatedClientType(Type svrType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(svrType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_IsRemotelyActivatedClientType_Public_Static_ActivatedClientTypeEntry_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActivatedClientTypeEntry>(intPtr3) : null;
			}
		}

		// Token: 0x060033E5 RID: 13285 RVA: 0x00123370 File Offset: 0x00121570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319125, RefRangeEnd = 1319126, XrefRangeStart = 1319111, XrefRangeEnd = 1319125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WellKnownClientTypeEntry IsWellKnownClientType(Type svrType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(svrType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_IsWellKnownClientType_Public_Static_WellKnownClientTypeEntry_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WellKnownClientTypeEntry>(intPtr3) : null;
			}
		}

		// Token: 0x060033E6 RID: 13286 RVA: 0x001233D0 File Offset: 0x001215D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319144, RefRangeEnd = 1319145, XrefRangeStart = 1319126, XrefRangeEnd = 1319144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterActivatedClientType(ActivatedClientTypeEntry entry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterActivatedClientType_Public_Static_Void_ActivatedClientTypeEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033E7 RID: 13287 RVA: 0x0012341C File Offset: 0x0012161C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319156, RefRangeEnd = 1319157, XrefRangeStart = 1319145, XrefRangeEnd = 1319156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterActivatedServiceType(ActivatedServiceTypeEntry entry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterActivatedServiceType_Public_Static_Void_ActivatedServiceTypeEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033E8 RID: 13288 RVA: 0x00123468 File Offset: 0x00121668
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319175, RefRangeEnd = 1319176, XrefRangeStart = 1319157, XrefRangeEnd = 1319175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterWellKnownClientType(WellKnownClientTypeEntry entry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterWellKnownClientType_Public_Static_Void_WellKnownClientTypeEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033E9 RID: 13289 RVA: 0x001234B4 File Offset: 0x001216B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319191, RefRangeEnd = 1319192, XrefRangeStart = 1319176, XrefRangeEnd = 1319191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterWellKnownServiceType(WellKnownServiceTypeEntry entry)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterWellKnownServiceType_Public_Static_Void_WellKnownServiceTypeEntry_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033EA RID: 13290 RVA: 0x00123500 File Offset: 0x00121700
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319197, RefRangeEnd = 1319198, XrefRangeStart = 1319192, XrefRangeEnd = 1319197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterChannelTemplate(ChannelData channel)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterChannelTemplate_Internal_Static_Void_ChannelData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033EB RID: 13291 RVA: 0x0012354C File Offset: 0x0012174C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319198, XrefRangeEnd = 1319203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterClientProviderTemplate(ProviderData prov)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prov);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterClientProviderTemplate_Internal_Static_Void_ProviderData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033EC RID: 13292 RVA: 0x00123598 File Offset: 0x00121798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319203, XrefRangeEnd = 1319208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterServerProviderTemplate(ProviderData prov)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prov);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterServerProviderTemplate_Internal_Static_Void_ProviderData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033ED RID: 13293 RVA: 0x001235E4 File Offset: 0x001217E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319288, RefRangeEnd = 1319289, XrefRangeStart = 1319208, XrefRangeEnd = 1319288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterChannels(ArrayList channels, bool onlyDelayed)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(channels);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref onlyDelayed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterChannels_Internal_Static_Void_ArrayList_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060033EE RID: 13294 RVA: 0x00123644 File Offset: 0x00121844
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319336, RefRangeEnd = 1319337, XrefRangeStart = 1319289, XrefRangeEnd = 1319336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterTypes(ArrayList types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_RegisterTypes_Internal_Static_Void_ArrayList_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x00123690 File Offset: 0x00121890
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1319343, RefRangeEnd = 1319344, XrefRangeStart = 1319337, XrefRangeEnd = 1319343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CustomErrorsEnabled(bool isLocalRequest)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isLocalRequest;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_CustomErrorsEnabled_Public_Static_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060033F0 RID: 13296 RVA: 0x001236E4 File Offset: 0x001218E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1319344, XrefRangeEnd = 1319371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCustomErrorsMode(string mode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(mode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemotingConfiguration.NativeMethodInfoPtr_SetCustomErrorsMode_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060033F1 RID: 13297 RVA: 0x00123730 File Offset: 0x00121930
		// Note: this type is marked as 'beforefieldinit'.
		static RemotingConfiguration()
		{
			Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting", "RemotingConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr);
			RemotingConfiguration.NativeFieldInfoPtr_applicationID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "applicationID");
			RemotingConfiguration.NativeFieldInfoPtr_applicationName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "applicationName");
			RemotingConfiguration.NativeFieldInfoPtr_processGuid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "processGuid");
			RemotingConfiguration.NativeFieldInfoPtr_defaultConfigRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "defaultConfigRead");
			RemotingConfiguration.NativeFieldInfoPtr_defaultDelayedConfigRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "defaultDelayedConfigRead");
			RemotingConfiguration.NativeFieldInfoPtr__errorMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "_errorMode");
			RemotingConfiguration.NativeFieldInfoPtr_wellKnownClientEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "wellKnownClientEntries");
			RemotingConfiguration.NativeFieldInfoPtr_activatedClientEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "activatedClientEntries");
			RemotingConfiguration.NativeFieldInfoPtr_wellKnownServiceEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "wellKnownServiceEntries");
			RemotingConfiguration.NativeFieldInfoPtr_activatedServiceEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "activatedServiceEntries");
			RemotingConfiguration.NativeFieldInfoPtr_channelTemplates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "channelTemplates");
			RemotingConfiguration.NativeFieldInfoPtr_clientProviderTemplates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "clientProviderTemplates");
			RemotingConfiguration.NativeFieldInfoPtr_serverProviderTemplates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, "serverProviderTemplates");
			RemotingConfiguration.NativeMethodInfoPtr_get_ApplicationName_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670611);
			RemotingConfiguration.NativeMethodInfoPtr_set_ApplicationName_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670612);
			RemotingConfiguration.NativeMethodInfoPtr_get_ProcessId_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670613);
			RemotingConfiguration.NativeMethodInfoPtr_LoadDefaultDelayedChannels_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670614);
			RemotingConfiguration.NativeMethodInfoPtr_IsActivationAllowed_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670615);
			RemotingConfiguration.NativeMethodInfoPtr_IsRemotelyActivatedClientType_Public_Static_ActivatedClientTypeEntry_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670616);
			RemotingConfiguration.NativeMethodInfoPtr_IsWellKnownClientType_Public_Static_WellKnownClientTypeEntry_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670617);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterActivatedClientType_Public_Static_Void_ActivatedClientTypeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670618);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterActivatedServiceType_Public_Static_Void_ActivatedServiceTypeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670619);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterWellKnownClientType_Public_Static_Void_WellKnownClientTypeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670620);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterWellKnownServiceType_Public_Static_Void_WellKnownServiceTypeEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670621);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterChannelTemplate_Internal_Static_Void_ChannelData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670622);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterClientProviderTemplate_Internal_Static_Void_ProviderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670623);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterServerProviderTemplate_Internal_Static_Void_ProviderData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670624);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterChannels_Internal_Static_Void_ArrayList_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670625);
			RemotingConfiguration.NativeMethodInfoPtr_RegisterTypes_Internal_Static_Void_ArrayList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670626);
			RemotingConfiguration.NativeMethodInfoPtr_CustomErrorsEnabled_Public_Static_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670627);
			RemotingConfiguration.NativeMethodInfoPtr_SetCustomErrorsMode_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemotingConfiguration>.NativeClassPtr, 100670628);
		}

		// Token: 0x060033F2 RID: 13298 RVA: 0x0000215C File Offset: 0x0000035C
		public RemotingConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060033F3 RID: 13299 RVA: 0x001239CC File Offset: 0x00121BCC
		// (set) Token: 0x060033F4 RID: 13300 RVA: 0x001239EC File Offset: 0x00121BEC
		public unsafe static string applicationID
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_applicationID, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_applicationID, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060033F5 RID: 13301 RVA: 0x00123A04 File Offset: 0x00121C04
		// (set) Token: 0x060033F6 RID: 13302 RVA: 0x00123A24 File Offset: 0x00121C24
		public unsafe static string applicationName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_applicationName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_applicationName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060033F7 RID: 13303 RVA: 0x00123A3C File Offset: 0x00121C3C
		// (set) Token: 0x060033F8 RID: 13304 RVA: 0x00123A5C File Offset: 0x00121C5C
		public unsafe static string processGuid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_processGuid, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_processGuid, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060033F9 RID: 13305 RVA: 0x00123A74 File Offset: 0x00121C74
		// (set) Token: 0x060033FA RID: 13306 RVA: 0x00123A92 File Offset: 0x00121C92
		public unsafe static bool defaultConfigRead
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_defaultConfigRead, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_defaultConfigRead, (void*)(&value));
			}
		}

		// Token: 0x17000B63 RID: 2915
		// (get) Token: 0x060033FB RID: 13307 RVA: 0x00123AA4 File Offset: 0x00121CA4
		// (set) Token: 0x060033FC RID: 13308 RVA: 0x00123AC2 File Offset: 0x00121CC2
		public unsafe static bool defaultDelayedConfigRead
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_defaultDelayedConfigRead, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_defaultDelayedConfigRead, (void*)(&value));
			}
		}

		// Token: 0x17000B64 RID: 2916
		// (get) Token: 0x060033FD RID: 13309 RVA: 0x00123AD4 File Offset: 0x00121CD4
		// (set) Token: 0x060033FE RID: 13310 RVA: 0x00123AF2 File Offset: 0x00121CF2
		public unsafe static CustomErrorsModes _errorMode
		{
			get
			{
				CustomErrorsModes customErrorsModes;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr__errorMode, (void*)(&customErrorsModes));
				return customErrorsModes;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr__errorMode, (void*)(&value));
			}
		}

		// Token: 0x17000B65 RID: 2917
		// (get) Token: 0x060033FF RID: 13311 RVA: 0x00123B04 File Offset: 0x00121D04
		// (set) Token: 0x06003400 RID: 13312 RVA: 0x00123B2F File Offset: 0x00121D2F
		public unsafe static Hashtable wellKnownClientEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_wellKnownClientEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_wellKnownClientEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x06003401 RID: 13313 RVA: 0x00123B44 File Offset: 0x00121D44
		// (set) Token: 0x06003402 RID: 13314 RVA: 0x00123B6F File Offset: 0x00121D6F
		public unsafe static Hashtable activatedClientEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_activatedClientEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_activatedClientEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06003403 RID: 13315 RVA: 0x00123B84 File Offset: 0x00121D84
		// (set) Token: 0x06003404 RID: 13316 RVA: 0x00123BAF File Offset: 0x00121DAF
		public unsafe static Hashtable wellKnownServiceEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_wellKnownServiceEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_wellKnownServiceEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06003405 RID: 13317 RVA: 0x00123BC4 File Offset: 0x00121DC4
		// (set) Token: 0x06003406 RID: 13318 RVA: 0x00123BEF File Offset: 0x00121DEF
		public unsafe static Hashtable activatedServiceEntries
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_activatedServiceEntries, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_activatedServiceEntries, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06003407 RID: 13319 RVA: 0x00123C04 File Offset: 0x00121E04
		// (set) Token: 0x06003408 RID: 13320 RVA: 0x00123C2F File Offset: 0x00121E2F
		public unsafe static Hashtable channelTemplates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_channelTemplates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_channelTemplates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003409 RID: 13321 RVA: 0x00123C44 File Offset: 0x00121E44
		// (set) Token: 0x0600340A RID: 13322 RVA: 0x00123C6F File Offset: 0x00121E6F
		public unsafe static Hashtable clientProviderTemplates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_clientProviderTemplates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_clientProviderTemplates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x0600340B RID: 13323 RVA: 0x00123C84 File Offset: 0x00121E84
		// (set) Token: 0x0600340C RID: 13324 RVA: 0x00123CAF File Offset: 0x00121EAF
		public unsafe static Hashtable serverProviderTemplates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RemotingConfiguration.NativeFieldInfoPtr_serverProviderTemplates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RemotingConfiguration.NativeFieldInfoPtr_serverProviderTemplates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002D7A RID: 11642
		private static readonly IntPtr NativeFieldInfoPtr_applicationID;

		// Token: 0x04002D7B RID: 11643
		private static readonly IntPtr NativeFieldInfoPtr_applicationName;

		// Token: 0x04002D7C RID: 11644
		private static readonly IntPtr NativeFieldInfoPtr_processGuid;

		// Token: 0x04002D7D RID: 11645
		private static readonly IntPtr NativeFieldInfoPtr_defaultConfigRead;

		// Token: 0x04002D7E RID: 11646
		private static readonly IntPtr NativeFieldInfoPtr_defaultDelayedConfigRead;

		// Token: 0x04002D7F RID: 11647
		private static readonly IntPtr NativeFieldInfoPtr__errorMode;

		// Token: 0x04002D80 RID: 11648
		private static readonly IntPtr NativeFieldInfoPtr_wellKnownClientEntries;

		// Token: 0x04002D81 RID: 11649
		private static readonly IntPtr NativeFieldInfoPtr_activatedClientEntries;

		// Token: 0x04002D82 RID: 11650
		private static readonly IntPtr NativeFieldInfoPtr_wellKnownServiceEntries;

		// Token: 0x04002D83 RID: 11651
		private static readonly IntPtr NativeFieldInfoPtr_activatedServiceEntries;

		// Token: 0x04002D84 RID: 11652
		private static readonly IntPtr NativeFieldInfoPtr_channelTemplates;

		// Token: 0x04002D85 RID: 11653
		private static readonly IntPtr NativeFieldInfoPtr_clientProviderTemplates;

		// Token: 0x04002D86 RID: 11654
		private static readonly IntPtr NativeFieldInfoPtr_serverProviderTemplates;

		// Token: 0x04002D87 RID: 11655
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplicationName_Public_Static_get_String_0;

		// Token: 0x04002D88 RID: 11656
		private static readonly IntPtr NativeMethodInfoPtr_set_ApplicationName_Public_Static_set_Void_String_0;

		// Token: 0x04002D89 RID: 11657
		private static readonly IntPtr NativeMethodInfoPtr_get_ProcessId_Public_Static_get_String_0;

		// Token: 0x04002D8A RID: 11658
		private static readonly IntPtr NativeMethodInfoPtr_LoadDefaultDelayedChannels_Internal_Static_Void_0;

		// Token: 0x04002D8B RID: 11659
		private static readonly IntPtr NativeMethodInfoPtr_IsActivationAllowed_Public_Static_Boolean_Type_0;

		// Token: 0x04002D8C RID: 11660
		private static readonly IntPtr NativeMethodInfoPtr_IsRemotelyActivatedClientType_Public_Static_ActivatedClientTypeEntry_Type_0;

		// Token: 0x04002D8D RID: 11661
		private static readonly IntPtr NativeMethodInfoPtr_IsWellKnownClientType_Public_Static_WellKnownClientTypeEntry_Type_0;

		// Token: 0x04002D8E RID: 11662
		private static readonly IntPtr NativeMethodInfoPtr_RegisterActivatedClientType_Public_Static_Void_ActivatedClientTypeEntry_0;

		// Token: 0x04002D8F RID: 11663
		private static readonly IntPtr NativeMethodInfoPtr_RegisterActivatedServiceType_Public_Static_Void_ActivatedServiceTypeEntry_0;

		// Token: 0x04002D90 RID: 11664
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWellKnownClientType_Public_Static_Void_WellKnownClientTypeEntry_0;

		// Token: 0x04002D91 RID: 11665
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWellKnownServiceType_Public_Static_Void_WellKnownServiceTypeEntry_0;

		// Token: 0x04002D92 RID: 11666
		private static readonly IntPtr NativeMethodInfoPtr_RegisterChannelTemplate_Internal_Static_Void_ChannelData_0;

		// Token: 0x04002D93 RID: 11667
		private static readonly IntPtr NativeMethodInfoPtr_RegisterClientProviderTemplate_Internal_Static_Void_ProviderData_0;

		// Token: 0x04002D94 RID: 11668
		private static readonly IntPtr NativeMethodInfoPtr_RegisterServerProviderTemplate_Internal_Static_Void_ProviderData_0;

		// Token: 0x04002D95 RID: 11669
		private static readonly IntPtr NativeMethodInfoPtr_RegisterChannels_Internal_Static_Void_ArrayList_Boolean_0;

		// Token: 0x04002D96 RID: 11670
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTypes_Internal_Static_Void_ArrayList_0;

		// Token: 0x04002D97 RID: 11671
		private static readonly IntPtr NativeMethodInfoPtr_CustomErrorsEnabled_Public_Static_Boolean_Boolean_0;

		// Token: 0x04002D98 RID: 11672
		private static readonly IntPtr NativeMethodInfoPtr_SetCustomErrorsMode_Internal_Static_Void_String_0;
	}
}
