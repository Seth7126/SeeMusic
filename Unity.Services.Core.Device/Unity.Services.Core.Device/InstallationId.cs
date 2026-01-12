using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Services.Core.Device
{
	// Token: 0x02000002 RID: 2
	public class InstallationId : Object
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186080, RefRangeEnd = 1186082, XrefRangeStart = 1186068, XrefRangeEnd = 1186080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InstallationId()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InstallationId>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationId.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000209C File Offset: 0x0000029C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1186109, RefRangeEnd = 1186111, XrefRangeStart = 1186082, XrefRangeEnd = 1186109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateIdentifier()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationId.NativeMethodInfoPtr_CreateIdentifier_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020E0 File Offset: 0x000002E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186111, XrefRangeEnd = 1186114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ReadIdentifierFromFile()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationId.NativeMethodInfoPtr_ReadIdentifierFromFile_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000031C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186114, XrefRangeEnd = 1186118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteIdentifierToFile(string identifier)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationId.NativeMethodInfoPtr_WriteIdentifierToFile_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002168 File Offset: 0x00000368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186118, XrefRangeEnd = 1186120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenerateGuid()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InstallationId.NativeMethodInfoPtr_GenerateGuid_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021A4 File Offset: 0x000003A4
		// Note: this type is marked as 'beforefieldinit'.
		static InstallationId()
		{
			Il2CppClassPointerStore<InstallationId>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Device.dll", "Unity.Services.Core.Device", "InstallationId");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InstallationId>.NativeClassPtr);
			InstallationId.NativeFieldInfoPtr_Identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, "Identifier");
			InstallationId.NativeFieldInfoPtr_UnityAdsIdentifierProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, "UnityAdsIdentifierProvider");
			InstallationId.NativeFieldInfoPtr_UnityAnalyticsIdentifierProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, "UnityAnalyticsIdentifierProvider");
			InstallationId.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, 100663297);
			InstallationId.NativeMethodInfoPtr_CreateIdentifier_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, 100663298);
			InstallationId.NativeMethodInfoPtr_ReadIdentifierFromFile_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, 100663299);
			InstallationId.NativeMethodInfoPtr_WriteIdentifierToFile_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, 100663300);
			InstallationId.NativeMethodInfoPtr_GenerateGuid_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InstallationId>.NativeClassPtr, 100663301);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002274 File Offset: 0x00000474
		public InstallationId(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002280 File Offset: 0x00000480
		// (set) Token: 0x06000009 RID: 9 RVA: 0x000022A9 File Offset: 0x000004A9
		public unsafe string Identifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_Identifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_Identifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x000022D0 File Offset: 0x000004D0
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002304 File Offset: 0x00000504
		public unsafe IUserIdentifierProvider UnityAdsIdentifierProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_UnityAdsIdentifierProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUserIdentifierProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_UnityAdsIdentifierProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000232C File Offset: 0x0000052C
		// (set) Token: 0x0600000D RID: 13 RVA: 0x00002360 File Offset: 0x00000560
		public unsafe IUserIdentifierProvider UnityAnalyticsIdentifierProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_UnityAnalyticsIdentifierProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUserIdentifierProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InstallationId.NativeFieldInfoPtr_UnityAnalyticsIdentifierProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_Identifier;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_UnityAdsIdentifierProvider;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_UnityAnalyticsIdentifierProvider;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeMethodInfoPtr_CreateIdentifier_Public_Void_0;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeMethodInfoPtr_ReadIdentifierFromFile_Private_Static_String_0;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeMethodInfoPtr_WriteIdentifierToFile_Private_Static_Void_String_0;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr_GenerateGuid_Private_Static_String_0;
	}
}
