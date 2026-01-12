using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Genuine.CodeHash
{
	// Token: 0x0200002E RID: 46
	public class FileFilter : Object
	{
		// Token: 0x0600042E RID: 1070 RVA: 0x0001A620 File Offset: 0x00018820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1098289, RefRangeEnd = 1098290, XrefRangeStart = 1098274, XrefRangeEnd = 1098289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesPath(string filePath, string root = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(root);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileFilter.NativeMethodInfoPtr_MatchesPath_Public_Boolean_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600042F RID: 1071 RVA: 0x0001A6A0 File Offset: 0x000188A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098290, XrefRangeEnd = 1098368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileFilter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000430 RID: 1072 RVA: 0x0001A6F8 File Offset: 0x000188F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileFilter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileFilter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileFilter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x0001A744 File Offset: 0x00018944
		// Note: this type is marked as 'beforefieldinit'.
		static FileFilter()
		{
			Il2CppClassPointerStore<FileFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Genuine.CodeHash", "FileFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileFilter>.NativeClassPtr);
			FileFilter.NativeFieldInfoPtr_caseSensitive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "caseSensitive");
			FileFilter.NativeFieldInfoPtr_folderRecursive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "folderRecursive");
			FileFilter.NativeFieldInfoPtr_exactFileNameMatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "exactFileNameMatch");
			FileFilter.NativeFieldInfoPtr_exactFolderMatch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "exactFolderMatch");
			FileFilter.NativeFieldInfoPtr_filterPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "filterPath");
			FileFilter.NativeFieldInfoPtr_filterExtension = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "filterExtension");
			FileFilter.NativeFieldInfoPtr_filterFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, "filterFileName");
			FileFilter.NativeMethodInfoPtr_MatchesPath_Public_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, 100664149);
			FileFilter.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, 100664150);
			FileFilter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileFilter>.NativeClassPtr, 100664151);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x0000222C File Offset: 0x0000042C
		public FileFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0001A83C File Offset: 0x00018A3C
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x0001A864 File Offset: 0x00018A64
		public unsafe bool caseSensitive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_caseSensitive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_caseSensitive)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001A888 File Offset: 0x00018A88
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x0001A8B0 File Offset: 0x00018AB0
		public unsafe bool folderRecursive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_folderRecursive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_folderRecursive)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x0001A8D4 File Offset: 0x00018AD4
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001A8FC File Offset: 0x00018AFC
		public unsafe bool exactFileNameMatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_exactFileNameMatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_exactFileNameMatch)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x0001A920 File Offset: 0x00018B20
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x0001A948 File Offset: 0x00018B48
		public unsafe bool exactFolderMatch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_exactFolderMatch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_exactFolderMatch)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001A96C File Offset: 0x00018B6C
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x0001A995 File Offset: 0x00018B95
		public unsafe string filterPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x0001A9BC File Offset: 0x00018BBC
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x0001A9E5 File Offset: 0x00018BE5
		public unsafe string filterExtension
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterExtension);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterExtension), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x0001AA0C File Offset: 0x00018C0C
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x0001AA35 File Offset: 0x00018C35
		public unsafe string filterFileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterFileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileFilter.NativeFieldInfoPtr_filterFileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeFieldInfoPtr_caseSensitive;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeFieldInfoPtr_folderRecursive;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeFieldInfoPtr_exactFileNameMatch;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeFieldInfoPtr_exactFolderMatch;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeFieldInfoPtr_filterPath;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeFieldInfoPtr_filterExtension;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeFieldInfoPtr_filterFileName;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_MatchesPath_Public_Boolean_String_String_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
