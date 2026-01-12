using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000004 RID: 4
	[Serializable]
	public class AppFileAssociationConfiguration : Object
	{
		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000023D4 File Offset: 0x000005D4
		public unsafe string SteamId
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_get_SteamId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002420 File Offset: 0x00000620
		public unsafe List<FileExtension> Extensions
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 345234, RefRangeEnd = 345240, XrefRangeStart = 345234, XrefRangeEnd = 345240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_get_Extensions_Public_get_List_1_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr3) : null;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00002478 File Offset: 0x00000678
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000024D0 File Offset: 0x000006D0
		public unsafe Il2CppReferenceArray<PlatformFileAssociationConfiguration> CustomFileAssociationExtensions
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_get_CustomFileAssociationExtensions_Public_get_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlatformFileAssociationConfiguration>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184049, XrefRangeEnd = 1184052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_set_CustomFileAssociationExtensions_Public_set_Void_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000252C File Offset: 0x0000072C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184052, XrefRangeEnd = 1184088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppFileAssociationConfiguration()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002578 File Offset: 0x00000778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184088, XrefRangeEnd = 1184091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureAllPlats()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_EnsureAllPlats_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025BC File Offset: 0x000007BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184107, RefRangeEnd = 1184109, XrefRangeStart = 1184091, XrefRangeEnd = 1184107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<FileExtension> GetPlatformFileAssociation(SupportedPlatforms plat, bool includeDefault = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref plat;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeDefault;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_GetPlatformFileAssociation_Public_List_1_FileExtension_SupportedPlatforms_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr3) : null;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002638 File Offset: 0x00000838
		[CallerCount(0)]
		public unsafe List<FileExtension> GetCustomOrDefault(SupportedPlatforms plat, Func<PlatformFileAssociationConfiguration, List<FileExtension>> func, bool includeDefault, List<FileExtension> global)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref plat;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(func);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref includeDefault;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(global);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_GetCustomOrDefault_Private_List_1_FileExtension_SupportedPlatforms_Func_2_PlatformFileAssociationConfiguration_List_1_FileExtension_Boolean_List_1_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr3) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000026E4 File Offset: 0x000008E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 960434, RefRangeEnd = 960436, XrefRangeStart = 960434, XrefRangeEnd = 960436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformFileAssociationConfiguration GetPlatConfiguration(SupportedPlatforms value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_GetPlatConfiguration_Public_PlatformFileAssociationConfiguration_SupportedPlatforms_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlatformFileAssociationConfiguration>(intPtr3) : null;
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000274C File Offset: 0x0000094C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1184132, RefRangeEnd = 1184136, XrefRangeStart = 1184109, XrefRangeEnd = 1184132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<PlatformFileAssociationConfiguration> EnsureAllPlats(Il2CppReferenceArray<PlatformFileAssociationConfiguration> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.NativeMethodInfoPtr_EnsureAllPlats_Private_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlatformFileAssociationConfiguration>>(intPtr3) : null;
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000027BC File Offset: 0x000009BC
		// Note: this type is marked as 'beforefieldinit'.
		static AppFileAssociationConfiguration()
		{
			Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "AppFileAssociationConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr);
			AppFileAssociationConfiguration.NativeFieldInfoPtr__steamId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, "_steamId");
			AppFileAssociationConfiguration.NativeFieldInfoPtr__globalConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, "_globalConfiguration");
			AppFileAssociationConfiguration.NativeFieldInfoPtr_customFileAssociationExtensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, "customFileAssociationExtensions");
			AppFileAssociationConfiguration.NativeMethodInfoPtr_get_SteamId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663302);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_get_Extensions_Public_get_List_1_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663303);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_get_CustomFileAssociationExtensions_Public_get_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663304);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_set_CustomFileAssociationExtensions_Public_set_Void_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663305);
			AppFileAssociationConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663306);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_EnsureAllPlats_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663307);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_GetPlatformFileAssociation_Public_List_1_FileExtension_SupportedPlatforms_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663308);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_GetCustomOrDefault_Private_List_1_FileExtension_SupportedPlatforms_Func_2_PlatformFileAssociationConfiguration_List_1_FileExtension_Boolean_List_1_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663309);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_GetPlatConfiguration_Public_PlatformFileAssociationConfiguration_SupportedPlatforms_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663310);
			AppFileAssociationConfiguration.NativeMethodInfoPtr_EnsureAllPlats_Private_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000022D4 File Offset: 0x000004D4
		public AppFileAssociationConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028F0 File Offset: 0x00000AF0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002919 File Offset: 0x00000B19
		public unsafe string _steamId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr__steamId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr__steamId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002940 File Offset: 0x00000B40
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002974 File Offset: 0x00000B74
		public unsafe PlatformFileAssociationConfiguration _globalConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr__globalConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlatformFileAssociationConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr__globalConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000299C File Offset: 0x00000B9C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x000029D0 File Offset: 0x00000BD0
		public unsafe Il2CppReferenceArray<PlatformFileAssociationConfiguration> customFileAssociationExtensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr_customFileAssociationExtensions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<PlatformFileAssociationConfiguration>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppFileAssociationConfiguration.NativeFieldInfoPtr_customFileAssociationExtensions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr__steamId;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr__globalConfiguration;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_customFileAssociationExtensions;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_SteamId_Public_get_String_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_Extensions_Public_get_List_1_FileExtension_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_CustomFileAssociationExtensions_Public_get_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_set_CustomFileAssociationExtensions_Public_set_Void_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAllPlats_Internal_Void_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformFileAssociation_Public_List_1_FileExtension_SupportedPlatforms_Boolean_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomOrDefault_Private_List_1_FileExtension_SupportedPlatforms_Func_2_PlatformFileAssociationConfiguration_List_1_FileExtension_Boolean_List_1_FileExtension_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatConfiguration_Public_PlatformFileAssociationConfiguration_SupportedPlatforms_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_EnsureAllPlats_Private_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_Il2CppReferenceArray_1_PlatformFileAssociationConfiguration_0;

		// Token: 0x02000005 RID: 5
		[ObfuscatedName("ImaginationOverflow.UniversalFileAssociation.AppFileAssociationConfiguration/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique : Object
		{
			// Token: 0x06000020 RID: 32 RVA: 0x000029F8 File Offset: 0x00000BF8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000021 RID: 33 RVA: 0x00002A44 File Offset: 0x00000C44
			[CallerCount(0)]
			public unsafe List<FileExtension> _GetPlatformFileAssociation_b__19_0(PlatformFileAssociationConfiguration c)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(c);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeMethodInfoPtr__GetPlatformFileAssociation_b__19_0_Internal_List_1_FileExtension_PlatformFileAssociationConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr3) : null;
				}
			}

			// Token: 0x06000022 RID: 34 RVA: 0x00002AB4 File Offset: 0x00000CB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique()
			{
				Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppFileAssociationConfiguration>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr);
				AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr, "<>9");
				AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr, "<>9__19_0");
				AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr, 100663313);
				AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeMethodInfoPtr__GetPlatformFileAssociation_b__19_0_Internal_List_1_FileExtension_PlatformFileAssociationConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>.NativeClassPtr, 100663314);
			}

			// Token: 0x06000023 RID: 35 RVA: 0x000022D4 File Offset: 0x000004D4
			public ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000024 RID: 36 RVA: 0x00002B30 File Offset: 0x00000D30
			// (set) Token: 0x06000025 RID: 37 RVA: 0x00002B5B File Offset: 0x00000D5B
			public unsafe static AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000026 RID: 38 RVA: 0x00002B70 File Offset: 0x00000D70
			// (set) Token: 0x06000027 RID: 39 RVA: 0x00002B9B File Offset: 0x00000D9B
			public unsafe static Func<PlatformFileAssociationConfiguration, List<FileExtension>> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PlatformFileAssociationConfiguration, List<FileExtension>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppFileAssociationConfiguration.ObjectCompilerGeneratedNPrivateSealedObFu2PlLi1FiUnique.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeMethodInfoPtr__GetPlatformFileAssociation_b__19_0_Internal_List_1_FileExtension_PlatformFileAssociationConfiguration_0;
		}
	}
}
