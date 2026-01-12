using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO.Enumeration;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x02000783 RID: 1923
	[Serializable]
	public class FileSystemInfo : MarshalByRefObject
	{
		// Token: 0x06005F29 RID: 24361 RVA: 0x002067F4 File Offset: 0x002049F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileSystemInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F2A RID: 24362 RVA: 0x00206840 File Offset: 0x00204A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1371065, RefRangeEnd = 1371066, XrefRangeStart = 1371017, XrefRangeEnd = 1371065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileSystemInfo Create(string fullPath, ref FileSystemEntry findData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(fullPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(findData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_Create_Internal_Static_FileSystemInfo_String_byref_FileSystemEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileSystemInfo>(intPtr3) : null;
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x002068B8 File Offset: 0x00204AB8
		[CallerCount(0)]
		public unsafe void Init(Interop.NtDll.FILE_FULL_DIR_INFORMATION* info)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_Init_Internal_Void_ptr_FILE_FULL_DIR_INFORMATION_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700181E RID: 6174
		// (get) Token: 0x06005F2C RID: 24364 RVA: 0x00206914 File Offset: 0x00204B14
		public unsafe FileAttributes Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371066, XrefRangeEnd = 1371067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700181F RID: 6175
		// (get) Token: 0x06005F2D RID: 24365 RVA: 0x00206964 File Offset: 0x00204B64
		public unsafe bool ExistsCore
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371067, XrefRangeEnd = 1371070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_ExistsCore_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001820 RID: 6176
		// (get) Token: 0x06005F2E RID: 24366 RVA: 0x002069B4 File Offset: 0x00204BB4
		public unsafe DateTimeOffset LastWriteTimeCore
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371070, XrefRangeEnd = 1371072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTimeCore_Internal_get_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001821 RID: 6177
		// (get) Token: 0x06005F2F RID: 24367 RVA: 0x00206A04 File Offset: 0x00204C04
		public unsafe long LengthCore
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371072, XrefRangeEnd = 1371073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_LengthCore_Internal_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F30 RID: 24368 RVA: 0x00206A54 File Offset: 0x00204C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371073, XrefRangeEnd = 1371074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureDataInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_EnsureDataInitialized_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F31 RID: 24369 RVA: 0x00206A98 File Offset: 0x00204C98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1371075, RefRangeEnd = 1371077, XrefRangeStart = 1371074, XrefRangeEnd = 1371075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Refresh()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_Refresh_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001822 RID: 6178
		// (get) Token: 0x06005F32 RID: 24370 RVA: 0x00206ADC File Offset: 0x00204CDC
		public unsafe string NormalizedPath
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1371085, RefRangeEnd = 1371090, XrefRangeStart = 1371077, XrefRangeEnd = 1371085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_NormalizedPath_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06005F33 RID: 24371 RVA: 0x00206B28 File Offset: 0x00204D28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1371114, RefRangeEnd = 1371116, XrefRangeStart = 1371090, XrefRangeEnd = 1371114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FileSystemInfo(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005F34 RID: 24372 RVA: 0x00206BA8 File Offset: 0x00204DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371116, XrefRangeEnd = 1371135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x06005F35 RID: 24373 RVA: 0x00206C2C File Offset: 0x00204E2C
		public unsafe virtual string FullName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_get_FullName_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001824 RID: 6180
		// (get) Token: 0x06005F36 RID: 24374 RVA: 0x00206C84 File Offset: 0x00204E84
		public unsafe string Extension
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1371145, RefRangeEnd = 1371146, XrefRangeStart = 1371135, XrefRangeEnd = 1371145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_Extension_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001825 RID: 6181
		// (get) Token: 0x06005F37 RID: 24375 RVA: 0x00206CD0 File Offset: 0x00204ED0
		public unsafe virtual string Name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001826 RID: 6182
		// (get) Token: 0x06005F38 RID: 24376 RVA: 0x00206D28 File Offset: 0x00204F28
		public unsafe virtual bool Exists
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371146, XrefRangeEnd = 1371151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_get_Exists_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x00206D84 File Offset: 0x00204F84
		[CallerCount(0)]
		public unsafe virtual void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001827 RID: 6183
		// (get) Token: 0x06005F3A RID: 24378 RVA: 0x00206DD4 File Offset: 0x00204FD4
		public unsafe DateTime LastWriteTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1371161, RefRangeEnd = 1371162, XrefRangeStart = 1371151, XrefRangeEnd = 1371161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTime_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001828 RID: 6184
		// (get) Token: 0x06005F3B RID: 24379 RVA: 0x00206E24 File Offset: 0x00205024
		public unsafe DateTime LastWriteTimeUtc
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371162, XrefRangeEnd = 1371168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTimeUtc_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005F3C RID: 24380 RVA: 0x00206E74 File Offset: 0x00205074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1371168, XrefRangeEnd = 1371170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), FileSystemInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06005F3D RID: 24381 RVA: 0x00206ECC File Offset: 0x002050CC
		// Note: this type is marked as 'beforefieldinit'.
		static FileSystemInfo()
		{
			Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "FileSystemInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr);
			FileSystemInfo.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, "_data");
			FileSystemInfo.NativeFieldInfoPtr__dataInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, "_dataInitialized");
			FileSystemInfo.NativeFieldInfoPtr_FullPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, "FullPath");
			FileSystemInfo.NativeFieldInfoPtr_OriginalPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, "OriginalPath");
			FileSystemInfo.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, "_name");
			FileSystemInfo.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676093);
			FileSystemInfo.NativeMethodInfoPtr_Create_Internal_Static_FileSystemInfo_String_byref_FileSystemEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676094);
			FileSystemInfo.NativeMethodInfoPtr_Init_Internal_Void_ptr_FILE_FULL_DIR_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676095);
			FileSystemInfo.NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676096);
			FileSystemInfo.NativeMethodInfoPtr_get_ExistsCore_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676097);
			FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTimeCore_Internal_get_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676098);
			FileSystemInfo.NativeMethodInfoPtr_get_LengthCore_Internal_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676099);
			FileSystemInfo.NativeMethodInfoPtr_EnsureDataInitialized_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676100);
			FileSystemInfo.NativeMethodInfoPtr_Refresh_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676101);
			FileSystemInfo.NativeMethodInfoPtr_get_NormalizedPath_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676102);
			FileSystemInfo.NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676103);
			FileSystemInfo.NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676104);
			FileSystemInfo.NativeMethodInfoPtr_get_FullName_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676105);
			FileSystemInfo.NativeMethodInfoPtr_get_Extension_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676106);
			FileSystemInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676107);
			FileSystemInfo.NativeMethodInfoPtr_get_Exists_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676108);
			FileSystemInfo.NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676109);
			FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTime_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676110);
			FileSystemInfo.NativeMethodInfoPtr_get_LastWriteTimeUtc_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676111);
			FileSystemInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileSystemInfo>.NativeClassPtr, 100676112);
		}

		// Token: 0x06005F3E RID: 24382 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public FileSystemInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001819 RID: 6169
		// (get) Token: 0x06005F3F RID: 24383 RVA: 0x002070F0 File Offset: 0x002052F0
		// (set) Token: 0x06005F40 RID: 24384 RVA: 0x00207118 File Offset: 0x00205318
		public unsafe Interop.Kernel32.WIN32_FILE_ATTRIBUTE_DATA _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__data);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__data)) = value;
			}
		}

		// Token: 0x1700181A RID: 6170
		// (get) Token: 0x06005F41 RID: 24385 RVA: 0x0020713C File Offset: 0x0020533C
		// (set) Token: 0x06005F42 RID: 24386 RVA: 0x00207164 File Offset: 0x00205364
		public unsafe int _dataInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__dataInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__dataInitialized)) = value;
			}
		}

		// Token: 0x1700181B RID: 6171
		// (get) Token: 0x06005F43 RID: 24387 RVA: 0x00207188 File Offset: 0x00205388
		// (set) Token: 0x06005F44 RID: 24388 RVA: 0x002071B1 File Offset: 0x002053B1
		public unsafe string FullPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr_FullPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr_FullPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700181C RID: 6172
		// (get) Token: 0x06005F45 RID: 24389 RVA: 0x002071D8 File Offset: 0x002053D8
		// (set) Token: 0x06005F46 RID: 24390 RVA: 0x00207201 File Offset: 0x00205401
		public unsafe string OriginalPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr_OriginalPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr_OriginalPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700181D RID: 6173
		// (get) Token: 0x06005F47 RID: 24391 RVA: 0x00207228 File Offset: 0x00205428
		// (set) Token: 0x06005F48 RID: 24392 RVA: 0x00207251 File Offset: 0x00205451
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileSystemInfo.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04004F40 RID: 20288
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04004F41 RID: 20289
		private static readonly IntPtr NativeFieldInfoPtr__dataInitialized;

		// Token: 0x04004F42 RID: 20290
		private static readonly IntPtr NativeFieldInfoPtr_FullPath;

		// Token: 0x04004F43 RID: 20291
		private static readonly IntPtr NativeFieldInfoPtr_OriginalPath;

		// Token: 0x04004F44 RID: 20292
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04004F45 RID: 20293
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04004F46 RID: 20294
		private static readonly IntPtr NativeMethodInfoPtr_Create_Internal_Static_FileSystemInfo_String_byref_FileSystemEntry_0;

		// Token: 0x04004F47 RID: 20295
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_ptr_FILE_FULL_DIR_INFORMATION_0;

		// Token: 0x04004F48 RID: 20296
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_FileAttributes_0;

		// Token: 0x04004F49 RID: 20297
		private static readonly IntPtr NativeMethodInfoPtr_get_ExistsCore_Internal_get_Boolean_0;

		// Token: 0x04004F4A RID: 20298
		private static readonly IntPtr NativeMethodInfoPtr_get_LastWriteTimeCore_Internal_get_DateTimeOffset_0;

		// Token: 0x04004F4B RID: 20299
		private static readonly IntPtr NativeMethodInfoPtr_get_LengthCore_Internal_get_Int64_0;

		// Token: 0x04004F4C RID: 20300
		private static readonly IntPtr NativeMethodInfoPtr_EnsureDataInitialized_Private_Void_0;

		// Token: 0x04004F4D RID: 20301
		private static readonly IntPtr NativeMethodInfoPtr_Refresh_Public_Void_0;

		// Token: 0x04004F4E RID: 20302
		private static readonly IntPtr NativeMethodInfoPtr_get_NormalizedPath_Internal_get_String_0;

		// Token: 0x04004F4F RID: 20303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04004F50 RID: 20304
		private static readonly IntPtr NativeMethodInfoPtr_GetObjectData_Public_Virtual_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x04004F51 RID: 20305
		private static readonly IntPtr NativeMethodInfoPtr_get_FullName_Public_Virtual_New_get_String_0;

		// Token: 0x04004F52 RID: 20306
		private static readonly IntPtr NativeMethodInfoPtr_get_Extension_Public_get_String_0;

		// Token: 0x04004F53 RID: 20307
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x04004F54 RID: 20308
		private static readonly IntPtr NativeMethodInfoPtr_get_Exists_Public_Virtual_New_get_Boolean_0;

		// Token: 0x04004F55 RID: 20309
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04004F56 RID: 20310
		private static readonly IntPtr NativeMethodInfoPtr_get_LastWriteTime_Public_get_DateTime_0;

		// Token: 0x04004F57 RID: 20311
		private static readonly IntPtr NativeMethodInfoPtr_get_LastWriteTimeUtc_Public_get_DateTime_0;

		// Token: 0x04004F58 RID: 20312
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
