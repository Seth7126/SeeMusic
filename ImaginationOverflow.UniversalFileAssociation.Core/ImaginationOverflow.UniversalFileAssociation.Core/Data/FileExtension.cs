using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ImaginationOverflow.UniversalFileAssociation.Data
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public class FileExtension : Object
	{
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000031C4 File Offset: 0x000013C4
		public unsafe string MimeType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileExtension.NativeMethodInfoPtr_get_MimeType_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00003210 File Offset: 0x00001410
		public unsafe string Extension
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileExtension.NativeMethodInfoPtr_get_Extension_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000047 RID: 71 RVA: 0x0000325C File Offset: 0x0000145C
		public unsafe bool IsCustomMimeType
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1184227, RefRangeEnd = 1184234, XrefRangeStart = 1184224, XrefRangeEnd = 1184227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileExtension.NativeMethodInfoPtr_get_IsCustomMimeType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000032AC File Offset: 0x000014AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184234, XrefRangeEnd = 1184244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileExtension()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileExtension>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileExtension.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000032F8 File Offset: 0x000014F8
		// Note: this type is marked as 'beforefieldinit'.
		static FileExtension()
		{
			Il2CppClassPointerStore<FileExtension>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation.Data", "FileExtension");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileExtension>.NativeClassPtr);
			FileExtension.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, "name");
			FileExtension.NativeFieldInfoPtr_mimetype = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, "mimetype");
			FileExtension.NativeFieldInfoPtr_uti = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, "uti");
			FileExtension.NativeFieldInfoPtr_extension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, "extension");
			FileExtension.NativeMethodInfoPtr_get_MimeType_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, 100663326);
			FileExtension.NativeMethodInfoPtr_get_Extension_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, 100663327);
			FileExtension.NativeMethodInfoPtr_get_IsCustomMimeType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, 100663328);
			FileExtension.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileExtension>.NativeClassPtr, 100663329);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000022D4 File Offset: 0x000004D4
		public FileExtension(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000033C8 File Offset: 0x000015C8
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000033F1 File Offset: 0x000015F1
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00003418 File Offset: 0x00001618
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00003441 File Offset: 0x00001641
		public unsafe string mimetype
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_mimetype);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_mimetype), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003468 File Offset: 0x00001668
		// (set) Token: 0x06000050 RID: 80 RVA: 0x00003491 File Offset: 0x00001691
		public unsafe string uti
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_uti);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_uti), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000051 RID: 81 RVA: 0x000034B8 File Offset: 0x000016B8
		// (set) Token: 0x06000052 RID: 82 RVA: 0x000034E1 File Offset: 0x000016E1
		public unsafe string extension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_extension);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileExtension.NativeFieldInfoPtr_extension), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeFieldInfoPtr_mimetype;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_uti;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_extension;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_get_MimeType_Public_get_String_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_get_Extension_Public_get_String_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCustomMimeType_Public_get_Boolean_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
