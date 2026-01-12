using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.IO.Enumeration
{
	// Token: 0x020007B0 RID: 1968
	public sealed class FileSystemEntry : ValueType
	{
		// Token: 0x060062D5 RID: 25301 RVA: 0x0021A6A8 File Offset: 0x002188A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1376279, RefRangeEnd = 1376280, XrefRangeStart = 1376279, XrefRangeEnd = 1376279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(ref FileSystemEntry entry, Interop.NtDll.FILE_FULL_DIR_INFORMATION* info, ReadOnlySpan<char> directory, ReadOnlySpan<char> rootDirectory, ReadOnlySpan<char> originalRootDirectory)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(entry);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(directory));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rootDirectory));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(originalRootDirectory));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_Initialize_Internal_Static_Void_byref_FileSystemEntry_ptr_FILE_FULL_DIR_INFORMATION_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x060062D6 RID: 25302 RVA: 0x0021A764 File Offset: 0x00218964
		// (set) Token: 0x060062D7 RID: 25303 RVA: 0x0021A7B4 File Offset: 0x002189B4
		public unsafe ReadOnlySpan<char> Directory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_Directory_Public_get_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_set_Directory_Private_set_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x060062D8 RID: 25304 RVA: 0x0021A818 File Offset: 0x00218A18
		// (set) Token: 0x060062D9 RID: 25305 RVA: 0x0021A868 File Offset: 0x00218A68
		public unsafe ReadOnlySpan<char> RootDirectory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_RootDirectory_Public_get_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_set_RootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x060062DA RID: 25306 RVA: 0x0021A8CC File Offset: 0x00218ACC
		// (set) Token: 0x060062DB RID: 25307 RVA: 0x0021A91C File Offset: 0x00218B1C
		public unsafe ReadOnlySpan<char> OriginalRootDirectory
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_OriginalRootDirectory_Public_get_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 722833, RefRangeEnd = 722838, XrefRangeStart = 722833, XrefRangeEnd = 722838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_set_OriginalRootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x060062DC RID: 25308 RVA: 0x0021A980 File Offset: 0x00218B80
		public unsafe ReadOnlySpan<char> FileName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1376281, RefRangeEnd = 1376283, XrefRangeStart = 1376280, XrefRangeEnd = 1376281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ReadOnlySpan<char>(intPtr);
			}
		}

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x060062DD RID: 25309 RVA: 0x0021A9D0 File Offset: 0x00218BD0
		public unsafe FileAttributes Attributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x060062DE RID: 25310 RVA: 0x0021AA28 File Offset: 0x00218C28
		public unsafe bool IsDirectory
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1376283, RefRangeEnd = 1376284, XrefRangeStart = 1376283, XrefRangeEnd = 1376283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_get_IsDirectory_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060062DF RID: 25311 RVA: 0x0021AA80 File Offset: 0x00218C80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1376297, RefRangeEnd = 1376300, XrefRangeStart = 1376284, XrefRangeEnd = 1376297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileSystemInfo ToFileSystemInfo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_ToFileSystemInfo_Public_FileSystemInfo_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileSystemInfo>(intPtr3) : null;
		}

		// Token: 0x060062E0 RID: 25312 RVA: 0x0021AADC File Offset: 0x00218CDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1376320, RefRangeEnd = 1376323, XrefRangeStart = 1376300, XrefRangeEnd = 1376320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToSpecifiedFullPath()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemEntry.NativeMethodInfoPtr_ToSpecifiedFullPath_Public_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060062E1 RID: 25313 RVA: 0x0021AB2C File Offset: 0x00218D2C
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemEntry()
		{
			Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO.Enumeration", "FileSystemEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr);
			FileSystemEntry.NativeFieldInfoPtr__info = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, "_info");
			FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, "<Directory>k__BackingField");
			FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, "<RootDirectory>k__BackingField");
			FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, "<OriginalRootDirectory>k__BackingField");
			FileSystemEntry.NativeMethodInfoPtr_Initialize_Internal_Static_Void_byref_FileSystemEntry_ptr_FILE_FULL_DIR_INFORMATION_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676573);
			FileSystemEntry.NativeMethodInfoPtr_get_Directory_Public_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676574);
			FileSystemEntry.NativeMethodInfoPtr_set_Directory_Private_set_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676575);
			FileSystemEntry.NativeMethodInfoPtr_get_RootDirectory_Public_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676576);
			FileSystemEntry.NativeMethodInfoPtr_set_RootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676577);
			FileSystemEntry.NativeMethodInfoPtr_get_OriginalRootDirectory_Public_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676578);
			FileSystemEntry.NativeMethodInfoPtr_set_OriginalRootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676579);
			FileSystemEntry.NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676580);
			FileSystemEntry.NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676581);
			FileSystemEntry.NativeMethodInfoPtr_get_IsDirectory_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676582);
			FileSystemEntry.NativeMethodInfoPtr_ToFileSystemInfo_Public_FileSystemInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676583);
			FileSystemEntry.NativeMethodInfoPtr_ToSpecifiedFullPath_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr, 100676584);
		}

		// Token: 0x060062E2 RID: 25314 RVA: 0x00007B0B File Offset: 0x00005D0B
		public FileSystemEntry(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060062E3 RID: 25315 RVA: 0x0021AC9C File Offset: 0x00218E9C
		public FileSystemEntry()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemEntry>.NativeClassPtr))
		{
		}

		// Token: 0x17001910 RID: 6416
		// (get) Token: 0x060062E4 RID: 25316 RVA: 0x0021ACB0 File Offset: 0x00218EB0
		// (set) Token: 0x060062E5 RID: 25317 RVA: 0x0021ACE4 File Offset: 0x00218EE4
		public unsafe Interop.NtDll.FILE_FULL_DIR_INFORMATION* _info
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr__info);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Interop.NtDll.FILE_FULL_DIR_INFORMATION*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr__info), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001911 RID: 6417
		// (get) Token: 0x060062E6 RID: 25318 RVA: 0x0021AD0C File Offset: 0x00218F0C
		// (set) Token: 0x060062E7 RID: 25319 RVA: 0x0021AD3E File Offset: 0x00218F3E
		public ReadOnlySpan<char> field_Private_ReadOnlySpan_1_Char_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_0);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001912 RID: 6418
		// (get) Token: 0x060062E8 RID: 25320 RVA: 0x0021AD74 File Offset: 0x00218F74
		// (set) Token: 0x060062E9 RID: 25321 RVA: 0x0021ADA6 File Offset: 0x00218FA6
		public ReadOnlySpan<char> field_Private_ReadOnlySpan_1_Char_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_1);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17001913 RID: 6419
		// (get) Token: 0x060062EA RID: 25322 RVA: 0x0021ADDC File Offset: 0x00218FDC
		// (set) Token: 0x060062EB RID: 25323 RVA: 0x0021AE0E File Offset: 0x0021900E
		public ReadOnlySpan<char> field_Private_ReadOnlySpan_1_Char_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_2);
				return new ReadOnlySpan<char>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemEntry.NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ReadOnlySpan<char>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400521F RID: 21023
		private static readonly IntPtr NativeFieldInfoPtr__info;

		// Token: 0x04005220 RID: 21024
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_0;

		// Token: 0x04005221 RID: 21025
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_1;

		// Token: 0x04005222 RID: 21026
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ReadOnlySpan_1_Char_2;

		// Token: 0x04005223 RID: 21027
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Static_Void_byref_FileSystemEntry_ptr_FILE_FULL_DIR_INFORMATION_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x04005224 RID: 21028
		private static readonly IntPtr NativeMethodInfoPtr_get_Directory_Public_get_ReadOnlySpan_1_Char_0;

		// Token: 0x04005225 RID: 21029
		private static readonly IntPtr NativeMethodInfoPtr_set_Directory_Private_set_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x04005226 RID: 21030
		private static readonly IntPtr NativeMethodInfoPtr_get_RootDirectory_Public_get_ReadOnlySpan_1_Char_0;

		// Token: 0x04005227 RID: 21031
		private static readonly IntPtr NativeMethodInfoPtr_set_RootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x04005228 RID: 21032
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalRootDirectory_Public_get_ReadOnlySpan_1_Char_0;

		// Token: 0x04005229 RID: 21033
		private static readonly IntPtr NativeMethodInfoPtr_set_OriginalRootDirectory_Private_set_Void_ReadOnlySpan_1_Char_0;

		// Token: 0x0400522A RID: 21034
		private static readonly IntPtr NativeMethodInfoPtr_get_FileName_Public_get_ReadOnlySpan_1_Char_0;

		// Token: 0x0400522B RID: 21035
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0;

		// Token: 0x0400522C RID: 21036
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDirectory_Public_get_Boolean_0;

		// Token: 0x0400522D RID: 21037
		private static readonly IntPtr NativeMethodInfoPtr_ToFileSystemInfo_Public_FileSystemInfo_0;

		// Token: 0x0400522E RID: 21038
		private static readonly IntPtr NativeMethodInfoPtr_ToSpecifiedFullPath_Public_String_0;
	}
}
