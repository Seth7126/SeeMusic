using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000003 RID: 3
	[Serializable]
	public class PlatformFileAssociationConfiguration : Object
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public unsafe bool IsInitialized
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_IsInitialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		public unsafe List<FileExtension> FileAssociationExtension
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_FileAssociationExtension_Public_get_List_1_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformFileAssociationConfiguration.NativeMethodInfoPtr_set_FileAssociationExtension_Public_set_Void_List_1_FileExtension_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002154 File Offset: 0x00000354
		public unsafe bool Disable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_Disable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021A4 File Offset: 0x000003A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184047, RefRangeEnd = 1184049, XrefRangeStart = 1184038, XrefRangeEnd = 1184047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformFileAssociationConfiguration(bool init = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref init;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformFileAssociationConfiguration.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002204 File Offset: 0x00000404
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformFileAssociationConfiguration()
		{
			Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "PlatformFileAssociationConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr);
			PlatformFileAssociationConfiguration.NativeFieldInfoPtr__fileAssociationExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, "_fileAssociationExtension");
			PlatformFileAssociationConfiguration.NativeFieldInfoPtr__initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, "_initialized");
			PlatformFileAssociationConfiguration.NativeFieldInfoPtr__disable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, "_disable");
			PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_IsInitialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, 100663297);
			PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_FileAssociationExtension_Public_get_List_1_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, 100663298);
			PlatformFileAssociationConfiguration.NativeMethodInfoPtr_set_FileAssociationExtension_Public_set_Void_List_1_FileExtension_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, 100663299);
			PlatformFileAssociationConfiguration.NativeMethodInfoPtr_get_Disable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, 100663300);
			PlatformFileAssociationConfiguration.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformFileAssociationConfiguration>.NativeClassPtr, 100663301);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022D4 File Offset: 0x000004D4
		public PlatformFileAssociationConfiguration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002314 File Offset: 0x00000514
		public unsafe List<FileExtension> _fileAssociationExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__fileAssociationExtension);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<FileExtension>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__fileAssociationExtension), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000233C File Offset: 0x0000053C
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002364 File Offset: 0x00000564
		public unsafe bool _initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__initialized)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000C RID: 12 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000023B0 File Offset: 0x000005B0
		public unsafe bool _disable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__disable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlatformFileAssociationConfiguration.NativeFieldInfoPtr__disable)) = value;
			}
		}

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr__fileAssociationExtension;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr__initialized;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr__disable;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeMethodInfoPtr_get_IsInitialized_Public_get_Boolean_0;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_get_FileAssociationExtension_Public_get_List_1_FileExtension_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_set_FileAssociationExtension_Public_set_Void_List_1_FileExtension_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_get_Disable_Public_get_Boolean_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
	}
}
