using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x02000782 RID: 1922
	[Serializable]
	public sealed class FileInfo : FileSystemInfo
	{
		// Token: 0x06005F1A RID: 24346 RVA: 0x002061D0 File Offset: 0x002043D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1370900, XrefRangeEnd = 1370901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F1B RID: 24347 RVA: 0x0020621C File Offset: 0x0020441C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1370919, RefRangeEnd = 1370939, XrefRangeStart = 1370901, XrefRangeEnd = 1370919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileInfo(string fileName)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fileName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005F1C RID: 24348 RVA: 0x00206280 File Offset: 0x00204480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1370939, XrefRangeEnd = 1370958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(fileName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNormalized;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001817 RID: 6167
		// (get) Token: 0x06005F1D RID: 24349 RVA: 0x00206328 File Offset: 0x00204528
		public unsafe long Length
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 1370959, RefRangeEnd = 1370968, XrefRangeStart = 1370958, XrefRangeEnd = 1370959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_get_Length_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F1E RID: 24350 RVA: 0x00206378 File Offset: 0x00204578
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370973, RefRangeEnd = 1370974, XrefRangeStart = 1370968, XrefRangeEnd = 1370973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter CreateText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_CreateText_Public_StreamWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr3) : null;
		}

		// Token: 0x06005F1F RID: 24351 RVA: 0x002063D0 File Offset: 0x002045D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370979, RefRangeEnd = 1370980, XrefRangeStart = 1370974, XrefRangeEnd = 1370979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StreamWriter AppendText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_AppendText_Public_StreamWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamWriter>(intPtr3) : null;
		}

		// Token: 0x06005F20 RID: 24352 RVA: 0x00206428 File Offset: 0x00204628
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1370996, RefRangeEnd = 1370997, XrefRangeStart = 1370980, XrefRangeEnd = 1370996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileInfo CopyTo(string destFileName, bool overwrite)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(destFileName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overwrite;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_CopyTo_Public_FileInfo_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInfo>(intPtr3) : null;
		}

		// Token: 0x06005F21 RID: 24353 RVA: 0x002064A8 File Offset: 0x002046A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371002, RefRangeEnd = 1371003, XrefRangeStart = 1370997, XrefRangeEnd = 1371002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileStream Create()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_Create_Public_FileStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F22 RID: 24354 RVA: 0x00206500 File Offset: 0x00204700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371003, XrefRangeEnd = 1371004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F23 RID: 24355 RVA: 0x00206544 File Offset: 0x00204744
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1371009, RefRangeEnd = 1371011, XrefRangeStart = 1371004, XrefRangeEnd = 1371009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileStream OpenRead()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_OpenRead_Public_FileStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F24 RID: 24356 RVA: 0x0020659C File Offset: 0x0020479C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371016, RefRangeEnd = 1371017, XrefRangeStart = 1371011, XrefRangeEnd = 1371016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileStream OpenWrite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_OpenWrite_Public_FileStream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileStream>(intPtr3) : null;
		}

		// Token: 0x06005F25 RID: 24357 RVA: 0x002065F4 File Offset: 0x002047F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileInfo(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001818 RID: 6168
		// (get) Token: 0x06005F26 RID: 24358 RVA: 0x00206674 File Offset: 0x00204874
		public unsafe override string Name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005F27 RID: 24359 RVA: 0x002066C0 File Offset: 0x002048C0
		// Note: this type is marked as 'beforefieldinit'.
		static FileInfo()
		{
			Il2CppClassPointerStore<FileInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "FileInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileInfo>.NativeClassPtr);
			FileInfo.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676080);
			FileInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676081);
			FileInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676082);
			FileInfo.NativeMethodInfoPtr_get_Length_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676083);
			FileInfo.NativeMethodInfoPtr_CreateText_Public_StreamWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676084);
			FileInfo.NativeMethodInfoPtr_AppendText_Public_StreamWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676085);
			FileInfo.NativeMethodInfoPtr_CopyTo_Public_FileInfo_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676086);
			FileInfo.NativeMethodInfoPtr_Create_Public_FileStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676087);
			FileInfo.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676088);
			FileInfo.NativeMethodInfoPtr_OpenRead_Public_FileStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676089);
			FileInfo.NativeMethodInfoPtr_OpenWrite_Public_FileStream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676090);
			FileInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676091);
			FileInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileInfo>.NativeClassPtr, 100676092);
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x00204944 File Offset: 0x00202B44
		public FileInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004F33 RID: 20275
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04004F34 RID: 20276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004F35 RID: 20277
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0;

		// Token: 0x04004F36 RID: 20278
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Public_get_Int64_0;

		// Token: 0x04004F37 RID: 20279
		private static readonly IntPtr NativeMethodInfoPtr_CreateText_Public_StreamWriter_0;

		// Token: 0x04004F38 RID: 20280
		private static readonly IntPtr NativeMethodInfoPtr_AppendText_Public_StreamWriter_0;

		// Token: 0x04004F39 RID: 20281
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_FileInfo_String_Boolean_0;

		// Token: 0x04004F3A RID: 20282
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_FileStream_0;

		// Token: 0x04004F3B RID: 20283
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_Void_0;

		// Token: 0x04004F3C RID: 20284
		private static readonly IntPtr NativeMethodInfoPtr_OpenRead_Public_FileStream_0;

		// Token: 0x04004F3D RID: 20285
		private static readonly IntPtr NativeMethodInfoPtr_OpenWrite_Public_FileStream_0;

		// Token: 0x04004F3E RID: 20286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04004F3F RID: 20287
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_get_String_0;
	}
}
