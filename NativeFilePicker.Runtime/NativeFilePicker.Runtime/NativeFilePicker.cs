using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading.Tasks;

// Token: 0x02000002 RID: 2
public static class NativeFilePicker : Object
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeFilePicker.Permission CheckPermission(bool readPermissionOnly = false)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref readPermissionOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020A4 File Offset: 0x000002A4
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeFilePicker.Permission RequestPermission(bool readPermissionOnly = false)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref readPermissionOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RequestPermissionAsync(NativeFilePicker.PermissionCallback callback, bool readPermissionOnly = false)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readPermissionOnly;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002158 File Offset: 0x00000358
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 1185973, RefRangeEnd = 1185978, XrefRangeStart = 1185949, XrefRangeEnd = 1185973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Task<NativeFilePicker.Permission> RequestPermissionAsync(bool readPermissionOnly = false)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref readPermissionOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<NativeFilePicker.Permission>>(intPtr3) : null;
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000021B4 File Offset: 0x000003B4
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void OpenSettings()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000021E8 File Offset: 0x000003E8
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanPickMultipleFiles()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_CanPickMultipleFiles_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x0000222C File Offset: 0x0000042C
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanExportFiles()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_CanExportFiles_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002270 File Offset: 0x00000470
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanExportMultipleFiles()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_CanExportMultipleFiles_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000022B4 File Offset: 0x000004B4
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsFilePickerBusy()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_IsFilePickerBusy_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x000022F8 File Offset: 0x000004F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185978, XrefRangeEnd = 1185980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ConvertExtensionToFileType(string extension)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_ConvertExtensionToFileType_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000234C File Offset: 0x0000054C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185980, XrefRangeEnd = 1185993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeFilePicker.Permission PickFile(NativeFilePicker.FilePickedCallback callback, Il2CppStringArray allowedFileTypes = null)
	{
		if (allowedFileTypes == null)
		{
			allowedFileTypes = new Il2CppStringArray(0L);
		}
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(allowedFileTypes);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_PickFile_Public_Static_Permission_FilePickedCallback_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000023D4 File Offset: 0x000005D4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185993, XrefRangeEnd = 1186006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeFilePicker.Permission PickMultipleFiles(NativeFilePicker.MultipleFilesPickedCallback callback, Il2CppStringArray allowedFileTypes = null)
	{
		if (allowedFileTypes == null)
		{
			allowedFileTypes = new Il2CppStringArray(0L);
		}
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(allowedFileTypes);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_PickMultipleFiles_Public_Static_Permission_MultipleFilesPickedCallback_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000245C File Offset: 0x0000065C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1186006, XrefRangeEnd = 1186007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeFilePicker.Permission ExportFile(string filePath, NativeFilePicker.FilesExportedCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_ExportFile_Public_Static_Permission_String_FilesExportedCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000E RID: 14 RVA: 0x000024CC File Offset: 0x000006CC
	[CallerCount(0)]
	public unsafe static NativeFilePicker.Permission ExportMultipleFiles(Il2CppStringArray filePaths, NativeFilePicker.FilesExportedCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(filePaths);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.NativeMethodInfoPtr_ExportMultipleFiles_Public_Static_Permission_Il2CppStringArray_FilesExportedCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x0000253C File Offset: 0x0000073C
	public static NativeFilePicker.Permission PickFile(NativeFilePicker.FilePickedCallback callback, params string[] allowedFileTypes)
	{
		return NativeFilePicker.PickFile(callback, new Il2CppStringArray(allowedFileTypes));
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00002550 File Offset: 0x00000750
	public static NativeFilePicker.Permission PickMultipleFiles(NativeFilePicker.MultipleFilesPickedCallback callback, params string[] allowedFileTypes)
	{
		return NativeFilePicker.PickMultipleFiles(callback, new Il2CppStringArray(allowedFileTypes));
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002564 File Offset: 0x00000764
	// Note: this type is marked as 'beforefieldinit'.
	static NativeFilePicker()
	{
		Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr = IL2CPP.GetIl2CppClass("NativeFilePicker.Runtime.dll", "", "NativeFilePicker");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr);
		NativeFilePicker.NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663297);
		NativeFilePicker.NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663298);
		NativeFilePicker.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663299);
		NativeFilePicker.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663300);
		NativeFilePicker.NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663301);
		NativeFilePicker.NativeMethodInfoPtr_CanPickMultipleFiles_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663302);
		NativeFilePicker.NativeMethodInfoPtr_CanExportFiles_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663303);
		NativeFilePicker.NativeMethodInfoPtr_CanExportMultipleFiles_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663304);
		NativeFilePicker.NativeMethodInfoPtr_IsFilePickerBusy_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663305);
		NativeFilePicker.NativeMethodInfoPtr_ConvertExtensionToFileType_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663306);
		NativeFilePicker.NativeMethodInfoPtr_PickFile_Public_Static_Permission_FilePickedCallback_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663307);
		NativeFilePicker.NativeMethodInfoPtr_PickMultipleFiles_Public_Static_Permission_MultipleFilesPickedCallback_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663308);
		NativeFilePicker.NativeMethodInfoPtr_ExportFile_Public_Static_Permission_String_FilesExportedCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663309);
		NativeFilePicker.NativeMethodInfoPtr_ExportMultipleFiles_Public_Static_Permission_Il2CppStringArray_FilesExportedCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, 100663310);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000026AC File Offset: 0x000008AC
	public NativeFilePicker(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_Boolean_0;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_Boolean_0;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_Boolean_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_Boolean_0;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr_CanPickMultipleFiles_Public_Static_Boolean_0;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeMethodInfoPtr_CanExportFiles_Public_Static_Boolean_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_CanExportMultipleFiles_Public_Static_Boolean_0;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeMethodInfoPtr_IsFilePickerBusy_Public_Static_Boolean_0;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeMethodInfoPtr_ConvertExtensionToFileType_Public_Static_String_String_0;

	// Token: 0x0400000B RID: 11
	private static readonly IntPtr NativeMethodInfoPtr_PickFile_Public_Static_Permission_FilePickedCallback_Il2CppStringArray_0;

	// Token: 0x0400000C RID: 12
	private static readonly IntPtr NativeMethodInfoPtr_PickMultipleFiles_Public_Static_Permission_MultipleFilesPickedCallback_Il2CppStringArray_0;

	// Token: 0x0400000D RID: 13
	private static readonly IntPtr NativeMethodInfoPtr_ExportFile_Public_Static_Permission_String_FilesExportedCallback_0;

	// Token: 0x0400000E RID: 14
	private static readonly IntPtr NativeMethodInfoPtr_ExportMultipleFiles_Public_Static_Permission_Il2CppStringArray_FilesExportedCallback_0;

	// Token: 0x02000003 RID: 3
	public sealed class PermissionCallback : MulticastDelegate
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000026B8 File Offset: 0x000008B8
		[CallerCount(188)]
		[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PermissionCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.PermissionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002730 File Offset: 0x00000930
		[CallerCount(0)]
		public unsafe void Invoke(NativeFilePicker.Permission permission)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permission;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002784 File Offset: 0x00000984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185934, XrefRangeEnd = 1185938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(NativeFilePicker.Permission permission, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permission;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000281C File Offset: 0x00000A1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002878 File Offset: 0x00000A78
		// Note: this type is marked as 'beforefieldinit'.
		static PermissionCallback()
		{
			Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, "PermissionCallback");
			NativeFilePicker.PermissionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr, 100663311);
			NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr, 100663312);
			NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr, 100663313);
			NativeFilePicker.PermissionCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.PermissionCallback>.NativeClassPtr, 100663314);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000028E9 File Offset: 0x00000AE9
		public PermissionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000028F2 File Offset: 0x00000AF2
		public static implicit operator NativeFilePicker.PermissionCallback(Action<NativeFilePicker.Permission> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeFilePicker.PermissionCallback>(A_0);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000028FA File Offset: 0x00000AFA
		public static NativeFilePicker.PermissionCallback operator +(NativeFilePicker.PermissionCallback A_0, NativeFilePicker.PermissionCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeFilePicker.PermissionCallback>();
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002908 File Offset: 0x00000B08
		public static NativeFilePicker.PermissionCallback operator -(NativeFilePicker.PermissionCallback A_0, NativeFilePicker.PermissionCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeFilePicker.PermissionCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x02000004 RID: 4
	public sealed class FilePickedCallback : MulticastDelegate
	{
		// Token: 0x0600001C RID: 28 RVA: 0x0000291C File Offset: 0x00000B1C
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FilePickedCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002994 File Offset: 0x00000B94
		[CallerCount(0)]
		public unsafe void Invoke(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000029F0 File Offset: 0x00000BF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(string path, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002A90 File Offset: 0x00000C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002AEC File Offset: 0x00000CEC
		// Note: this type is marked as 'beforefieldinit'.
		static FilePickedCallback()
		{
			Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, "FilePickedCallback");
			NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr, 100663315);
			NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr, 100663316);
			NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr, 100663317);
			NativeFilePicker.FilePickedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilePickedCallback>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000028E9 File Offset: 0x00000AE9
		public FilePickedCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B5D File Offset: 0x00000D5D
		public static implicit operator NativeFilePicker.FilePickedCallback(Action<string> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeFilePicker.FilePickedCallback>(A_0);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002B65 File Offset: 0x00000D65
		public static NativeFilePicker.FilePickedCallback operator +(NativeFilePicker.FilePickedCallback A_0, NativeFilePicker.FilePickedCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeFilePicker.FilePickedCallback>();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002B73 File Offset: 0x00000D73
		public static NativeFilePicker.FilePickedCallback operator -(NativeFilePicker.FilePickedCallback A_0, NativeFilePicker.FilePickedCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeFilePicker.FilePickedCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x02000005 RID: 5
	public sealed class MultipleFilesPickedCallback : MulticastDelegate
	{
		// Token: 0x06000025 RID: 37 RVA: 0x00002B84 File Offset: 0x00000D84
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MultipleFilesPickedCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002BFC File Offset: 0x00000DFC
		[CallerCount(0)]
		public unsafe void Invoke(Il2CppStringArray paths)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002C58 File Offset: 0x00000E58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(Il2CppStringArray paths, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002CF8 File Offset: 0x00000EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002D54 File Offset: 0x00000F54
		// Note: this type is marked as 'beforefieldinit'.
		static MultipleFilesPickedCallback()
		{
			Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, "MultipleFilesPickedCallback");
			NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr, 100663319);
			NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr, 100663320);
			NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr, 100663321);
			NativeFilePicker.MultipleFilesPickedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.MultipleFilesPickedCallback>.NativeClassPtr, 100663322);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000028E9 File Offset: 0x00000AE9
		public MultipleFilesPickedCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002DC5 File Offset: 0x00000FC5
		public static implicit operator NativeFilePicker.MultipleFilesPickedCallback(Action<Il2CppStringArray> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeFilePicker.MultipleFilesPickedCallback>(A_0);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002DCD File Offset: 0x00000FCD
		public static NativeFilePicker.MultipleFilesPickedCallback operator +(NativeFilePicker.MultipleFilesPickedCallback A_0, NativeFilePicker.MultipleFilesPickedCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeFilePicker.MultipleFilesPickedCallback>();
		}

		// Token: 0x0600002D RID: 45 RVA: 0x00002DDB File Offset: 0x00000FDB
		public static NativeFilePicker.MultipleFilesPickedCallback operator -(NativeFilePicker.MultipleFilesPickedCallback A_0, NativeFilePicker.MultipleFilesPickedCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeFilePicker.MultipleFilesPickedCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x02000006 RID: 6
	public sealed class FilesExportedCallback : MulticastDelegate
	{
		// Token: 0x0600002E RID: 46 RVA: 0x00002DEC File Offset: 0x00000FEC
		[CallerCount(104)]
		[CachedScanResults(RefRangeStart = 187585, RefRangeEnd = 187689, XrefRangeStart = 187585, XrefRangeEnd = 187689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FilesExportedCallback(Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002E64 File Offset: 0x00001064
		[CallerCount(0)]
		public unsafe void Invoke(bool success)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002EB8 File Offset: 0x000010B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185938, XrefRangeEnd = 1185942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(bool success, AsyncCallback callback, Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002F50 File Offset: 0x00001150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EndInvoke(IAsyncResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002FAC File Offset: 0x000011AC
		// Note: this type is marked as 'beforefieldinit'.
		static FilesExportedCallback()
		{
			Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, "FilesExportedCallback");
			NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr, 100663323);
			NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr, 100663324);
			NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr, 100663325);
			NativeFilePicker.FilesExportedCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.FilesExportedCallback>.NativeClassPtr, 100663326);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000028E9 File Offset: 0x00000AE9
		public FilesExportedCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000034 RID: 52 RVA: 0x0000301D File Offset: 0x0000121D
		public static implicit operator NativeFilePicker.FilesExportedCallback(Action<bool> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeFilePicker.FilesExportedCallback>(A_0);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00003025 File Offset: 0x00001225
		public static NativeFilePicker.FilesExportedCallback operator +(NativeFilePicker.FilesExportedCallback A_0, NativeFilePicker.FilesExportedCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeFilePicker.FilesExportedCallback>();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003033 File Offset: 0x00001233
		public static NativeFilePicker.FilesExportedCallback operator -(NativeFilePicker.FilesExportedCallback A_0, NativeFilePicker.FilesExportedCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeFilePicker.FilesExportedCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_AsyncCallback_Object_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x02000007 RID: 7
	public enum Permission
	{
		// Token: 0x04000020 RID: 32
		Denied,
		// Token: 0x04000021 RID: 33
		Granted,
		// Token: 0x04000022 RID: 34
		ShouldAsk
	}

	// Token: 0x02000008 RID: 8
	[ObfuscatedName("NativeFilePicker/<>c__DisplayClass8_0")]
	public sealed class ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique : Object
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00003044 File Offset: 0x00001244
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003090 File Offset: 0x00001290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185942, XrefRangeEnd = 1185949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RequestPermissionAsync_b__0(NativeFilePicker.Permission permission)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permission;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000039 RID: 57 RVA: 0x000030E4 File Offset: 0x000012E4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique()
		{
			Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeFilePicker>.NativeClassPtr, "<>c__DisplayClass8_0");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr);
			NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, "tcs");
			NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, 100663327);
			NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, 100663328);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000026AC File Offset: 0x000008AC
		public ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000314C File Offset: 0x0000134C
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003180 File Offset: 0x00001380
		public unsafe TaskCompletionSource<NativeFilePicker.Permission> tcs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<NativeFilePicker.Permission>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeFilePicker.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_tcs;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0;
	}
}
