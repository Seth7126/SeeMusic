using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000002 RID: 2
public static class NativeGallery : global::Il2CppSystem.Object
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission CheckPermission(NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaTypes)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref permissionType;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_PermissionType_MediaType_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020B8 File Offset: 0x000002B8
	[CallerCount(16)]
	[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission RequestPermission(NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaTypes)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref permissionType;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_PermissionType_MediaType_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002120 File Offset: 0x00000320
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178844, XrefRangeEnd = 1178845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void RequestPermissionAsync(NativeGallery.PermissionCallback callback, NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaTypes)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref permissionType;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_PermissionType_MediaType_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002190 File Offset: 0x00000390
	[CallerCount(9)]
	[CachedScanResults(RefRangeStart = 1178869, RefRangeEnd = 1178878, XrefRangeStart = 1178845, XrefRangeEnd = 1178869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Task<NativeGallery.Permission> RequestPermissionAsync(NativeGallery.PermissionType permissionType, NativeGallery.MediaType mediaTypes)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref permissionType;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_PermissionType_MediaType_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<NativeGallery.Permission>>(intPtr3) : null;
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000021FC File Offset: 0x000003FC
	[CallerCount(0)]
	public unsafe static NativeGallery.Permission ProcessPermission(NativeGallery.Permission permission)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref permission;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_ProcessPermission_Private_Static_Permission_Permission_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002250 File Offset: 0x00000450
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void TryExtendLimitedAccessPermission()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_TryExtendLimitedAccessPermission_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002284 File Offset: 0x00000484
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanOpenSettings()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_CanOpenSettings_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000022C8 File Offset: 0x000004C8
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void OpenSettings()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000022FC File Offset: 0x000004FC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178878, XrefRangeEnd = 1178879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveImageToGallery(Il2CppStructArray<byte> mediaBytes, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000239C File Offset: 0x0000059C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178879, XrefRangeEnd = 1178880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveImageToGallery(string existingMediaPath, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(existingMediaPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000B RID: 11 RVA: 0x0000243C File Offset: 0x0000063C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178880, XrefRangeEnd = 1178897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveImageToGallery(Texture2D image, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(image);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Texture2D_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x000024DC File Offset: 0x000006DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178897, XrefRangeEnd = 1178898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveVideoToGallery(Il2CppStructArray<byte> mediaBytes, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x0000257C File Offset: 0x0000077C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178898, XrefRangeEnd = 1178899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveVideoToGallery(string existingMediaPath, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(existingMediaPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000E RID: 14 RVA: 0x0000261C File Offset: 0x0000081C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178899, XrefRangeEnd = 1178900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveAudioToGallery(Il2CppStructArray<byte> mediaBytes, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000026BC File Offset: 0x000008BC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178900, XrefRangeEnd = 1178901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveAudioToGallery(string existingMediaPath, string album, string filename, NativeGallery.MediaSaveCallback callback = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(existingMediaPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_String_String_String_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0000275C File Offset: 0x0000095C
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanSelectMultipleFilesFromGallery()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_CanSelectMultipleFilesFromGallery_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000027A0 File Offset: 0x000009A0
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool CanSelectMultipleMediaTypesFromGallery()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_CanSelectMultipleMediaTypesFromGallery_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000027E4 File Offset: 0x000009E4
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetImageFromGallery(NativeGallery.MediaPickCallback callback, string title = "", string mime = "image/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetImageFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x0000286C File Offset: 0x00000A6C
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetVideoFromGallery(NativeGallery.MediaPickCallback callback, string title = "", string mime = "video/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetVideoFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x000028F4 File Offset: 0x00000AF4
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetAudioFromGallery(NativeGallery.MediaPickCallback callback, string title = "", string mime = "audio/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetAudioFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000015 RID: 21 RVA: 0x0000297C File Offset: 0x00000B7C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1178909, RefRangeEnd = 1178910, XrefRangeStart = 1178908, XrefRangeEnd = 1178909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetMixedMediaFromGallery(NativeGallery.MediaPickCallback callback, NativeGallery.MediaType mediaTypes, string title = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetMixedMediaFromGallery_Public_Static_Permission_MediaPickCallback_MediaType_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000016 RID: 22 RVA: 0x00002A00 File Offset: 0x00000C00
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetImagesFromGallery(NativeGallery.MediaPickMultipleCallback callback, string title = "", string mime = "image/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetImagesFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00002A88 File Offset: 0x00000C88
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetVideosFromGallery(NativeGallery.MediaPickMultipleCallback callback, string title = "", string mime = "video/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetVideosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002B10 File Offset: 0x00000D10
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetAudiosFromGallery(NativeGallery.MediaPickMultipleCallback callback, string title = "", string mime = "audio/*")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetAudiosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x00002B98 File Offset: 0x00000D98
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178910, XrefRangeEnd = 1178911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetMixedMediasFromGallery(NativeGallery.MediaPickMultipleCallback callback, NativeGallery.MediaType mediaTypes, string title = "")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaTypes;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetMixedMediasFromGallery_Public_Static_Permission_MediaPickMultipleCallback_MediaType_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002C1C File Offset: 0x00000E1C
	[CallerCount(256)]
	[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsMediaPickerBusy()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_IsMediaPickerBusy_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00002C60 File Offset: 0x00000E60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178911, XrefRangeEnd = 1178919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.MediaType GetMediaTypeOfFile(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetMediaTypeOfFile_Public_Static_MediaType_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002CB8 File Offset: 0x00000EB8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 1178932, RefRangeEnd = 1178936, XrefRangeStart = 1178919, XrefRangeEnd = 1178932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveToGallery(Il2CppStructArray<byte> mediaBytes, string album, string filename, NativeGallery.MediaType mediaType, NativeGallery.MediaSaveCallback callback)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(mediaBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaType;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaType_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x00002D6C File Offset: 0x00000F6C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 1178956, RefRangeEnd = 1178959, XrefRangeStart = 1178936, XrefRangeEnd = 1178956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission SaveToGallery(string existingMediaPath, string album, string filename, NativeGallery.MediaType mediaType, NativeGallery.MediaSaveCallback callback)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(existingMediaPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaType;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_String_String_String_MediaType_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002E20 File Offset: 0x00001020
	[CallerCount(0)]
	public unsafe static void SaveToGalleryInternal(string path, string album, NativeGallery.MediaType mediaType, NativeGallery.MediaSaveCallback callback)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaType;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_SaveToGalleryInternal_Private_Static_Void_String_String_MediaType_MediaSaveCallback_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001F RID: 31 RVA: 0x00002EB0 File Offset: 0x000010B0
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1178968, RefRangeEnd = 1178970, XrefRangeStart = 1178959, XrefRangeEnd = 1178968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string GetTemporarySavePath(string filename)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetTemporarySavePath_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000020 RID: 32 RVA: 0x00002F04 File Offset: 0x00001104
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetMediaFromGallery(NativeGallery.MediaPickCallback callback, NativeGallery.MediaType mediaType, string mime, string title)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaType;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetMediaFromGallery_Private_Static_Permission_MediaPickCallback_MediaType_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000021 RID: 33 RVA: 0x00002FA0 File Offset: 0x000011A0
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1178901, RefRangeEnd = 1178908, XrefRangeStart = 1178901, XrefRangeEnd = 1178908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.Permission GetMultipleMediaFromGallery(NativeGallery.MediaPickMultipleCallback callback, NativeGallery.MediaType mediaType, string mime, string title)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaType;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetMultipleMediaFromGallery_Private_Static_Permission_MediaPickMultipleCallback_MediaType_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000022 RID: 34 RVA: 0x0000303C File Offset: 0x0000123C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1178975, RefRangeEnd = 1178976, XrefRangeStart = 1178970, XrefRangeEnd = 1178975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> GetTextureBytes(Texture2D texture, bool isJpeg)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isJpeg;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetTextureBytes_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06000023 RID: 35 RVA: 0x000030B0 File Offset: 0x000012B0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1179028, RefRangeEnd = 1179029, XrefRangeStart = 1178976, XrefRangeEnd = 1179028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> GetTextureBytesFromCopy(Texture2D texture, bool isJpeg)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isJpeg;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06000024 RID: 36 RVA: 0x00003124 File Offset: 0x00001324
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179029, XrefRangeEnd = 1179035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Task<T> TryCallNativeAndroidFunctionOnSeparateThread<T>(Func<T> function)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(function);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MethodInfoStoreGeneric_TryCallNativeAndroidFunctionOnSeparateThread_Private_Static_Task_1_T_Func_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00003184 File Offset: 0x00001384
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179035, XrefRangeEnd = 1179077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Texture2D LoadImageAtPath(string imagePath, int maxSize = -1, bool markTextureNonReadable = true, bool generateMipmaps = true, bool linearColorSpace = false)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(imagePath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markTextureNonReadable;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateMipmaps;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linearColorSpace;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_LoadImageAtPath_Public_Static_Texture2D_String_Int32_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003230 File Offset: 0x00001430
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179077, XrefRangeEnd = 1179091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Task<Texture2D> LoadImageAtPathAsync(string imagePath, int maxSize = -1, bool markTextureNonReadable = true)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(imagePath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markTextureNonReadable;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_LoadImageAtPathAsync_Public_Static_Task_1_Texture2D_String_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
	}

	// Token: 0x06000027 RID: 39 RVA: 0x000032B4 File Offset: 0x000014B4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179091, XrefRangeEnd = 1179093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Texture2D GetVideoThumbnail(string videoPath, int maxSize = -1, double captureTimeInSeconds = -1.0, bool markTextureNonReadable = true, bool generateMipmaps = true, bool linearColorSpace = false)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(videoPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref captureTimeInSeconds;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markTextureNonReadable;
		ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateMipmaps;
		ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linearColorSpace;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetVideoThumbnail_Public_Static_Texture2D_String_Int32_Double_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
	}

	// Token: 0x06000028 RID: 40 RVA: 0x00003374 File Offset: 0x00001574
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179093, XrefRangeEnd = 1179106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Task<Texture2D> GetVideoThumbnailAsync(string videoPath, int maxSize = -1, double captureTimeInSeconds = -1.0, bool markTextureNonReadable = true)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(videoPath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSize;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref captureTimeInSeconds;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markTextureNonReadable;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetVideoThumbnailAsync_Public_Static_Task_1_Texture2D_String_Int32_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Texture2D>>(intPtr3) : null;
	}

	// Token: 0x06000029 RID: 41 RVA: 0x0000340C File Offset: 0x0000160C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179106, XrefRangeEnd = 1179119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.ImageProperties GetImageProperties(string imagePath)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(imagePath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetImageProperties_Public_Static_ImageProperties_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new NativeGallery.ImageProperties(intPtr);
		}
	}

	// Token: 0x0600002A RID: 42 RVA: 0x00003460 File Offset: 0x00001660
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179119, XrefRangeEnd = 1179122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static NativeGallery.VideoProperties GetVideoProperties(string videoPath)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(videoPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.NativeMethodInfoPtr_GetVideoProperties_Public_Static_VideoProperties_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600002B RID: 43 RVA: 0x000034B8 File Offset: 0x000016B8
	// Note: this type is marked as 'beforefieldinit'.
	static NativeGallery()
	{
		Il2CppClassPointerStore<NativeGallery>.NativeClassPtr = IL2CPP.GetIl2CppClass("NativeGallery.Runtime.dll", "", "NativeGallery");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr);
		NativeGallery.NativeFieldInfoPtr_PermissionFreeMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "PermissionFreeMode");
		NativeGallery.NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_PermissionType_MediaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663297);
		NativeGallery.NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_PermissionType_MediaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663298);
		NativeGallery.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_PermissionType_MediaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663299);
		NativeGallery.NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_PermissionType_MediaType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663300);
		NativeGallery.NativeMethodInfoPtr_ProcessPermission_Private_Static_Permission_Permission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663301);
		NativeGallery.NativeMethodInfoPtr_TryExtendLimitedAccessPermission_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663302);
		NativeGallery.NativeMethodInfoPtr_CanOpenSettings_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663303);
		NativeGallery.NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663304);
		NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663305);
		NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663306);
		NativeGallery.NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Texture2D_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663307);
		NativeGallery.NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663308);
		NativeGallery.NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663309);
		NativeGallery.NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663310);
		NativeGallery.NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_String_String_String_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663311);
		NativeGallery.NativeMethodInfoPtr_CanSelectMultipleFilesFromGallery_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663312);
		NativeGallery.NativeMethodInfoPtr_CanSelectMultipleMediaTypesFromGallery_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663313);
		NativeGallery.NativeMethodInfoPtr_GetImageFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663314);
		NativeGallery.NativeMethodInfoPtr_GetVideoFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663315);
		NativeGallery.NativeMethodInfoPtr_GetAudioFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663316);
		NativeGallery.NativeMethodInfoPtr_GetMixedMediaFromGallery_Public_Static_Permission_MediaPickCallback_MediaType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663317);
		NativeGallery.NativeMethodInfoPtr_GetImagesFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663318);
		NativeGallery.NativeMethodInfoPtr_GetVideosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663319);
		NativeGallery.NativeMethodInfoPtr_GetAudiosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663320);
		NativeGallery.NativeMethodInfoPtr_GetMixedMediasFromGallery_Public_Static_Permission_MediaPickMultipleCallback_MediaType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663321);
		NativeGallery.NativeMethodInfoPtr_IsMediaPickerBusy_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663322);
		NativeGallery.NativeMethodInfoPtr_GetMediaTypeOfFile_Public_Static_MediaType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663323);
		NativeGallery.NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaType_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663324);
		NativeGallery.NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_String_String_String_MediaType_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663325);
		NativeGallery.NativeMethodInfoPtr_SaveToGalleryInternal_Private_Static_Void_String_String_MediaType_MediaSaveCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663326);
		NativeGallery.NativeMethodInfoPtr_GetTemporarySavePath_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663327);
		NativeGallery.NativeMethodInfoPtr_GetMediaFromGallery_Private_Static_Permission_MediaPickCallback_MediaType_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663328);
		NativeGallery.NativeMethodInfoPtr_GetMultipleMediaFromGallery_Private_Static_Permission_MediaPickMultipleCallback_MediaType_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663329);
		NativeGallery.NativeMethodInfoPtr_GetTextureBytes_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663330);
		NativeGallery.NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663331);
		NativeGallery.NativeMethodInfoPtr_TryCallNativeAndroidFunctionOnSeparateThread_Private_Static_Task_1_T_Func_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663332);
		NativeGallery.NativeMethodInfoPtr_LoadImageAtPath_Public_Static_Texture2D_String_Int32_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663333);
		NativeGallery.NativeMethodInfoPtr_LoadImageAtPathAsync_Public_Static_Task_1_Texture2D_String_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663334);
		NativeGallery.NativeMethodInfoPtr_GetVideoThumbnail_Public_Static_Texture2D_String_Int32_Double_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663335);
		NativeGallery.NativeMethodInfoPtr_GetVideoThumbnailAsync_Public_Static_Task_1_Texture2D_String_Int32_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663336);
		NativeGallery.NativeMethodInfoPtr_GetImageProperties_Public_Static_ImageProperties_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663337);
		NativeGallery.NativeMethodInfoPtr_GetVideoProperties_Public_Static_VideoProperties_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, 100663338);
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00003844 File Offset: 0x00001A44
	public NativeGallery(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600002D RID: 45 RVA: 0x00003850 File Offset: 0x00001A50
	// (set) Token: 0x0600002E RID: 46 RVA: 0x0000386E File Offset: 0x00001A6E
	public unsafe static bool PermissionFreeMode
	{
		get
		{
			bool flag;
			IL2CPP.il2cpp_field_static_get_value(NativeGallery.NativeFieldInfoPtr_PermissionFreeMode, (void*)(&flag));
			return flag;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(NativeGallery.NativeFieldInfoPtr_PermissionFreeMode, (void*)(&value));
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_PermissionFreeMode;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeMethodInfoPtr_CheckPermission_Public_Static_Permission_PermissionType_MediaType_0;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermission_Public_Static_Permission_PermissionType_MediaType_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Void_PermissionCallback_PermissionType_MediaType_0;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr_RequestPermissionAsync_Public_Static_Task_1_Permission_PermissionType_MediaType_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr_ProcessPermission_Private_Static_Permission_Permission_0;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeMethodInfoPtr_TryExtendLimitedAccessPermission_Private_Static_Void_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_CanOpenSettings_Public_Static_Boolean_0;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeMethodInfoPtr_OpenSettings_Public_Static_Void_0;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0;

	// Token: 0x0400000B RID: 11
	private static readonly IntPtr NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0;

	// Token: 0x0400000C RID: 12
	private static readonly IntPtr NativeMethodInfoPtr_SaveImageToGallery_Public_Static_Permission_Texture2D_String_String_MediaSaveCallback_0;

	// Token: 0x0400000D RID: 13
	private static readonly IntPtr NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0;

	// Token: 0x0400000E RID: 14
	private static readonly IntPtr NativeMethodInfoPtr_SaveVideoToGallery_Public_Static_Permission_String_String_String_MediaSaveCallback_0;

	// Token: 0x0400000F RID: 15
	private static readonly IntPtr NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaSaveCallback_0;

	// Token: 0x04000010 RID: 16
	private static readonly IntPtr NativeMethodInfoPtr_SaveAudioToGallery_Private_Static_Permission_String_String_String_MediaSaveCallback_0;

	// Token: 0x04000011 RID: 17
	private static readonly IntPtr NativeMethodInfoPtr_CanSelectMultipleFilesFromGallery_Public_Static_Boolean_0;

	// Token: 0x04000012 RID: 18
	private static readonly IntPtr NativeMethodInfoPtr_CanSelectMultipleMediaTypesFromGallery_Public_Static_Boolean_0;

	// Token: 0x04000013 RID: 19
	private static readonly IntPtr NativeMethodInfoPtr_GetImageFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0;

	// Token: 0x04000014 RID: 20
	private static readonly IntPtr NativeMethodInfoPtr_GetVideoFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0;

	// Token: 0x04000015 RID: 21
	private static readonly IntPtr NativeMethodInfoPtr_GetAudioFromGallery_Public_Static_Permission_MediaPickCallback_String_String_0;

	// Token: 0x04000016 RID: 22
	private static readonly IntPtr NativeMethodInfoPtr_GetMixedMediaFromGallery_Public_Static_Permission_MediaPickCallback_MediaType_String_0;

	// Token: 0x04000017 RID: 23
	private static readonly IntPtr NativeMethodInfoPtr_GetImagesFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0;

	// Token: 0x04000018 RID: 24
	private static readonly IntPtr NativeMethodInfoPtr_GetVideosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0;

	// Token: 0x04000019 RID: 25
	private static readonly IntPtr NativeMethodInfoPtr_GetAudiosFromGallery_Public_Static_Permission_MediaPickMultipleCallback_String_String_0;

	// Token: 0x0400001A RID: 26
	private static readonly IntPtr NativeMethodInfoPtr_GetMixedMediasFromGallery_Public_Static_Permission_MediaPickMultipleCallback_MediaType_String_0;

	// Token: 0x0400001B RID: 27
	private static readonly IntPtr NativeMethodInfoPtr_IsMediaPickerBusy_Public_Static_Boolean_0;

	// Token: 0x0400001C RID: 28
	private static readonly IntPtr NativeMethodInfoPtr_GetMediaTypeOfFile_Public_Static_MediaType_String_0;

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_Il2CppStructArray_1_Byte_String_String_MediaType_MediaSaveCallback_0;

	// Token: 0x0400001E RID: 30
	private static readonly IntPtr NativeMethodInfoPtr_SaveToGallery_Private_Static_Permission_String_String_String_MediaType_MediaSaveCallback_0;

	// Token: 0x0400001F RID: 31
	private static readonly IntPtr NativeMethodInfoPtr_SaveToGalleryInternal_Private_Static_Void_String_String_MediaType_MediaSaveCallback_0;

	// Token: 0x04000020 RID: 32
	private static readonly IntPtr NativeMethodInfoPtr_GetTemporarySavePath_Private_Static_String_String_0;

	// Token: 0x04000021 RID: 33
	private static readonly IntPtr NativeMethodInfoPtr_GetMediaFromGallery_Private_Static_Permission_MediaPickCallback_MediaType_String_String_0;

	// Token: 0x04000022 RID: 34
	private static readonly IntPtr NativeMethodInfoPtr_GetMultipleMediaFromGallery_Private_Static_Permission_MediaPickMultipleCallback_MediaType_String_String_0;

	// Token: 0x04000023 RID: 35
	private static readonly IntPtr NativeMethodInfoPtr_GetTextureBytes_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0;

	// Token: 0x04000024 RID: 36
	private static readonly IntPtr NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Static_Il2CppStructArray_1_Byte_Texture2D_Boolean_0;

	// Token: 0x04000025 RID: 37
	private static readonly IntPtr NativeMethodInfoPtr_TryCallNativeAndroidFunctionOnSeparateThread_Private_Static_Task_1_T_Func_1_T_0;

	// Token: 0x04000026 RID: 38
	private static readonly IntPtr NativeMethodInfoPtr_LoadImageAtPath_Public_Static_Texture2D_String_Int32_Boolean_Boolean_Boolean_0;

	// Token: 0x04000027 RID: 39
	private static readonly IntPtr NativeMethodInfoPtr_LoadImageAtPathAsync_Public_Static_Task_1_Texture2D_String_Int32_Boolean_0;

	// Token: 0x04000028 RID: 40
	private static readonly IntPtr NativeMethodInfoPtr_GetVideoThumbnail_Public_Static_Texture2D_String_Int32_Double_Boolean_Boolean_Boolean_0;

	// Token: 0x04000029 RID: 41
	private static readonly IntPtr NativeMethodInfoPtr_GetVideoThumbnailAsync_Public_Static_Task_1_Texture2D_String_Int32_Double_Boolean_0;

	// Token: 0x0400002A RID: 42
	private static readonly IntPtr NativeMethodInfoPtr_GetImageProperties_Public_Static_ImageProperties_String_0;

	// Token: 0x0400002B RID: 43
	private static readonly IntPtr NativeMethodInfoPtr_GetVideoProperties_Public_Static_VideoProperties_String_0;

	// Token: 0x02000003 RID: 3
	public sealed class ImageProperties : ValueType
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00003880 File Offset: 0x00001A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178627, XrefRangeEnd = 1178628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ImageProperties(int width, int height, string mimeType, NativeGallery.ImageOrientation orientation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mimeType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orientation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.ImageProperties.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_String_ImageOrientation_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00003920 File Offset: 0x00001B20
		// Note: this type is marked as 'beforefieldinit'.
		static ImageProperties()
		{
			Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "ImageProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr);
			NativeGallery.ImageProperties.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr, "width");
			NativeGallery.ImageProperties.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr, "height");
			NativeGallery.ImageProperties.NativeFieldInfoPtr_mimeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr, "mimeType");
			NativeGallery.ImageProperties.NativeFieldInfoPtr_orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr, "orientation");
			NativeGallery.ImageProperties.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_String_ImageOrientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr, 100663339);
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000039AF File Offset: 0x00001BAF
		public ImageProperties(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000039B8 File Offset: 0x00001BB8
		public ImageProperties()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.ImageProperties>.NativeClassPtr))
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000039CC File Offset: 0x00001BCC
		// (set) Token: 0x06000034 RID: 52 RVA: 0x000039F4 File Offset: 0x00001BF4
		public unsafe int width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_width)) = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003A18 File Offset: 0x00001C18
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00003A40 File Offset: 0x00001C40
		public unsafe int height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_height)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000037 RID: 55 RVA: 0x00003A64 File Offset: 0x00001C64
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003A8D File Offset: 0x00001C8D
		public unsafe string mimeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_mimeType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_mimeType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003AB4 File Offset: 0x00001CB4
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00003ADC File Offset: 0x00001CDC
		public unsafe NativeGallery.ImageOrientation orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ImageProperties.NativeFieldInfoPtr_orientation)) = value;
			}
		}

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeFieldInfoPtr_mimeType;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeFieldInfoPtr_orientation;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_String_ImageOrientation_0;
	}

	// Token: 0x02000004 RID: 4
	[StructLayout(2)]
	public struct VideoProperties
	{
		// Token: 0x0600003B RID: 59 RVA: 0x00003B00 File Offset: 0x00001D00
		[CallerCount(0)]
		public unsafe VideoProperties(int width, int height, long duration, float rotation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.VideoProperties.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00003B80 File Offset: 0x00001D80
		// Note: this type is marked as 'beforefieldinit'.
		static VideoProperties()
		{
			Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "VideoProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr);
			NativeGallery.VideoProperties.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, "width");
			NativeGallery.VideoProperties.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, "height");
			NativeGallery.VideoProperties.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, "duration");
			NativeGallery.VideoProperties.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, "rotation");
			NativeGallery.VideoProperties.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, 100663340);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003C0F File Offset: 0x00001E0F
		public global::Il2CppSystem.Object BoxIl2CppObject()
		{
			return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<NativeGallery.VideoProperties>.NativeClassPtr, ref this));
		}

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeFieldInfoPtr_width;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeFieldInfoPtr_height;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeFieldInfoPtr_duration;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeFieldInfoPtr_rotation;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int64_Single_0;

		// Token: 0x04000036 RID: 54
		[FieldOffset(0)]
		public readonly int width;

		// Token: 0x04000037 RID: 55
		[FieldOffset(4)]
		public readonly int height;

		// Token: 0x04000038 RID: 56
		[FieldOffset(8)]
		public readonly long duration;

		// Token: 0x04000039 RID: 57
		[FieldOffset(16)]
		public readonly float rotation;
	}

	// Token: 0x02000005 RID: 5
	public enum PermissionType
	{
		// Token: 0x0400003B RID: 59
		Read,
		// Token: 0x0400003C RID: 60
		Write
	}

	// Token: 0x02000006 RID: 6
	public enum Permission
	{
		// Token: 0x0400003E RID: 62
		Denied,
		// Token: 0x0400003F RID: 63
		Granted,
		// Token: 0x04000040 RID: 64
		ShouldAsk
	}

	// Token: 0x02000007 RID: 7
	[Flags]
	public enum MediaType
	{
		// Token: 0x04000042 RID: 66
		Image = 1,
		// Token: 0x04000043 RID: 67
		Video = 2,
		// Token: 0x04000044 RID: 68
		Audio = 4
	}

	// Token: 0x02000008 RID: 8
	public enum ImageOrientation
	{
		// Token: 0x04000046 RID: 70
		Unknown = -1,
		// Token: 0x04000047 RID: 71
		Normal,
		// Token: 0x04000048 RID: 72
		Rotate90,
		// Token: 0x04000049 RID: 73
		Rotate180,
		// Token: 0x0400004A RID: 74
		Rotate270,
		// Token: 0x0400004B RID: 75
		FlipHorizontal,
		// Token: 0x0400004C RID: 76
		Transpose,
		// Token: 0x0400004D RID: 77
		FlipVertical,
		// Token: 0x0400004E RID: 78
		Transverse
	}

	// Token: 0x02000009 RID: 9
	public sealed class PermissionCallback : MulticastDelegate
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00003C24 File Offset: 0x00001E24
		[CallerCount(188)]
		[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PermissionCallback(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.PermissionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003C9C File Offset: 0x00001E9C
		[CallerCount(0)]
		public unsafe void Invoke(NativeGallery.Permission permission)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permission;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.PermissionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178628, XrefRangeEnd = 1178632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(NativeGallery.Permission permission, AsyncCallback callback, global::Il2CppSystem.Object @object)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.PermissionCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003D88 File Offset: 0x00001F88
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.PermissionCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003DE4 File Offset: 0x00001FE4
		// Note: this type is marked as 'beforefieldinit'.
		static PermissionCallback()
		{
			Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "PermissionCallback");
			NativeGallery.PermissionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr, 100663341);
			NativeGallery.PermissionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr, 100663342);
			NativeGallery.PermissionCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr, 100663343);
			NativeGallery.PermissionCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.PermissionCallback>.NativeClassPtr, 100663344);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00003E55 File Offset: 0x00002055
		public PermissionCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00003E5E File Offset: 0x0000205E
		public static implicit operator NativeGallery.PermissionCallback(Action<NativeGallery.Permission> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeGallery.PermissionCallback>(A_0);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003E66 File Offset: 0x00002066
		public static NativeGallery.PermissionCallback operator +(NativeGallery.PermissionCallback A_0, NativeGallery.PermissionCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeGallery.PermissionCallback>();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003E74 File Offset: 0x00002074
		public static NativeGallery.PermissionCallback operator -(NativeGallery.PermissionCallback A_0, NativeGallery.PermissionCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeGallery.PermissionCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Permission_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Permission_AsyncCallback_Object_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x0200000A RID: 10
	public sealed class MediaSaveCallback : MulticastDelegate
	{
		// Token: 0x06000047 RID: 71 RVA: 0x00003E88 File Offset: 0x00002088
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 839685, RefRangeEnd = 839705, XrefRangeStart = 839685, XrefRangeEnd = 839705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaSaveCallback(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaSaveCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003F00 File Offset: 0x00002100
		[CallerCount(0)]
		public unsafe void Invoke(bool success, string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00003F6C File Offset: 0x0000216C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178632, XrefRangeEnd = 1178636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(bool success, string path, AsyncCallback callback, global::Il2CppSystem.Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref success;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600004A RID: 74 RVA: 0x0000401C File Offset: 0x0000221C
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00004078 File Offset: 0x00002278
		// Note: this type is marked as 'beforefieldinit'.
		static MediaSaveCallback()
		{
			Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "MediaSaveCallback");
			NativeGallery.MediaSaveCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr, 100663345);
			NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr, 100663346);
			NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr, 100663347);
			NativeGallery.MediaSaveCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaSaveCallback>.NativeClassPtr, 100663348);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003E55 File Offset: 0x00002055
		public MediaSaveCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000040E9 File Offset: 0x000022E9
		public static implicit operator NativeGallery.MediaSaveCallback(Action<bool, string> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeGallery.MediaSaveCallback>(A_0);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000040F1 File Offset: 0x000022F1
		public static NativeGallery.MediaSaveCallback operator +(NativeGallery.MediaSaveCallback A_0, NativeGallery.MediaSaveCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeGallery.MediaSaveCallback>();
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000040FF File Offset: 0x000022FF
		public static NativeGallery.MediaSaveCallback operator -(NativeGallery.MediaSaveCallback A_0, NativeGallery.MediaSaveCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeGallery.MediaSaveCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_String_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Boolean_String_AsyncCallback_Object_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x0200000B RID: 11
	public sealed class MediaPickCallback : MulticastDelegate
	{
		// Token: 0x06000050 RID: 80 RVA: 0x00004110 File Offset: 0x00002310
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPickCallback(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004188 File Offset: 0x00002388
		[CallerCount(0)]
		public unsafe void Invoke(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000041E4 File Offset: 0x000023E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(string path, AsyncCallback callback, global::Il2CppSystem.Object @object)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004284 File Offset: 0x00002484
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000042E0 File Offset: 0x000024E0
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPickCallback()
		{
			Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "MediaPickCallback");
			NativeGallery.MediaPickCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr, 100663349);
			NativeGallery.MediaPickCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr, 100663350);
			NativeGallery.MediaPickCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr, 100663351);
			NativeGallery.MediaPickCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickCallback>.NativeClassPtr, 100663352);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003E55 File Offset: 0x00002055
		public MediaPickCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00004351 File Offset: 0x00002551
		public static implicit operator NativeGallery.MediaPickCallback(Action<string> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeGallery.MediaPickCallback>(A_0);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00004359 File Offset: 0x00002559
		public static NativeGallery.MediaPickCallback operator +(NativeGallery.MediaPickCallback A_0, NativeGallery.MediaPickCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeGallery.MediaPickCallback>();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00004367 File Offset: 0x00002567
		public static NativeGallery.MediaPickCallback operator -(NativeGallery.MediaPickCallback A_0, NativeGallery.MediaPickCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeGallery.MediaPickCallback>();
			}
			return delegate2;
		}

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_String_AsyncCallback_Object_0;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x0200000C RID: 12
	public sealed class MediaPickMultipleCallback : MulticastDelegate
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00004378 File Offset: 0x00002578
		[CallerCount(34)]
		[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaPickMultipleCallback(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000043F0 File Offset: 0x000025F0
		[CallerCount(0)]
		public unsafe void Invoke(Il2CppStringArray paths)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000444C File Offset: 0x0000264C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 20733, RefRangeEnd = 20734, XrefRangeStart = 20733, XrefRangeEnd = 20734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(Il2CppStringArray paths, AsyncCallback callback, global::Il2CppSystem.Object @object)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000044EC File Offset: 0x000026EC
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00004548 File Offset: 0x00002748
		// Note: this type is marked as 'beforefieldinit'.
		static MediaPickMultipleCallback()
		{
			Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "MediaPickMultipleCallback");
			NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr, 100663353);
			NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr, 100663354);
			NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr, 100663355);
			NativeGallery.MediaPickMultipleCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.MediaPickMultipleCallback>.NativeClassPtr, 100663356);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003E55 File Offset: 0x00002055
		public MediaPickMultipleCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000045B9 File Offset: 0x000027B9
		public static implicit operator NativeGallery.MediaPickMultipleCallback(Action<Il2CppStringArray> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeGallery.MediaPickMultipleCallback>(A_0);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000045C1 File Offset: 0x000027C1
		public static NativeGallery.MediaPickMultipleCallback operator +(NativeGallery.MediaPickMultipleCallback A_0, NativeGallery.MediaPickMultipleCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeGallery.MediaPickMultipleCallback>();
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000045CF File Offset: 0x000027CF
		public static NativeGallery.MediaPickMultipleCallback operator -(NativeGallery.MediaPickMultipleCallback A_0, NativeGallery.MediaPickMultipleCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeGallery.MediaPickMultipleCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStringArray_0;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Il2CppStringArray_AsyncCallback_Object_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}

	// Token: 0x0200000D RID: 13
	[ObfuscatedName("NativeGallery/<>c__DisplayClass14_0")]
	public sealed class ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique : global::Il2CppSystem.Object
	{
		// Token: 0x06000062 RID: 98 RVA: 0x000045E0 File Offset: 0x000027E0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x0000462C File Offset: 0x0000282C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178636, XrefRangeEnd = 1178640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _RequestPermissionAsync_b__0(NativeGallery.Permission permission)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref permission;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00004680 File Offset: 0x00002880
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique()
		{
			Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "<>c__DisplayClass14_0");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr);
			NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, "tcs");
			NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, 100663357);
			NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique>.NativeClassPtr, 100663358);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003844 File Offset: 0x00001A44
		public ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000066 RID: 102 RVA: 0x000046E8 File Offset: 0x000028E8
		// (set) Token: 0x06000067 RID: 103 RVA: 0x0000471C File Offset: 0x0000291C
		public unsafe TaskCompletionSource<NativeGallery.Permission> tcs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<NativeGallery.Permission>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.ObjectCompilerGeneratedNPrivateSealedTa1PetcUnique.NativeFieldInfoPtr_tcs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_tcs;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr__RequestPermissionAsync_b__0_Internal_Void_Permission_0;
	}

	// Token: 0x0200000E RID: 14
	[ObfuscatedName("NativeGallery/<>c__DisplayClass46_0`1")]
	public sealed class __c__DisplayClass46_0<T> : global::Il2CppSystem.Object
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00004744 File Offset: 0x00002944
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe __c__DisplayClass46_0()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.__c__DisplayClass46_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004790 File Offset: 0x00002990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178640, XrefRangeEnd = 1178652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _TryCallNativeAndroidFunctionOnSeparateThread_b__0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery.__c__DisplayClass46_0<T>.NativeMethodInfoPtr__TryCallNativeAndroidFunctionOnSeparateThread_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000047D4 File Offset: 0x000029D4
		// Note: this type is marked as 'beforefieldinit'.
		static __c__DisplayClass46_0()
		{
			Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "<>c__DisplayClass46_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr);
			NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr, "result");
			NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_function = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr, "function");
			NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_hasResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr, "hasResult");
			NativeGallery.__c__DisplayClass46_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr, 100663359);
			NativeGallery.__c__DisplayClass46_0<T>.NativeMethodInfoPtr__TryCallNativeAndroidFunctionOnSeparateThread_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery.__c__DisplayClass46_0<T>>.NativeClassPtr, 100663360);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00003844 File Offset: 0x00001A44
		public __c__DisplayClass46_0(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000048A0 File Offset: 0x00002AA0
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000048CC File Offset: 0x00002ACC
		public unsafe T result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_result);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_result);
				Type typeFromHandle = typeof(T);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00004988 File Offset: 0x00002B88
		// (set) Token: 0x0600006F RID: 111 RVA: 0x000049BC File Offset: 0x00002BBC
		public unsafe Func<T> function
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_function);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_function), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000049E4 File Offset: 0x00002BE4
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00004A0C File Offset: 0x00002C0C
		public unsafe bool hasResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_hasResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery.__c__DisplayClass46_0<T>.NativeFieldInfoPtr_hasResult)) = value;
			}
		}

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_result;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_function;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_hasResult;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr__TryCallNativeAndroidFunctionOnSeparateThread_b__0_Internal_Void_0;
	}

	// Token: 0x0200000F RID: 15
	[ObfuscatedName("NativeGallery/<TryCallNativeAndroidFunctionOnSeparateThread>d__46`1")]
	public sealed class _TryCallNativeAndroidFunctionOnSeparateThread_d__46<T> : ValueType
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00004A30 File Offset: 0x00002C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178652, XrefRangeEnd = 1178681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00004A78 File Offset: 0x00002C78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178681, XrefRangeEnd = 1178714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00004AD8 File Offset: 0x00002CD8
		// Note: this type is marked as 'beforefieldinit'.
		static _TryCallNativeAndroidFunctionOnSeparateThread_d__46()
		{
			Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "<TryCallNativeAndroidFunctionOnSeparateThread>d__46`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr);
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, "<>1__state");
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, "<>t__builder");
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_function = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, "function");
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, "<>8__1");
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, "<>u__1");
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, 100663361);
			NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr, 100663362);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000039AF File Offset: 0x00001BAF
		public _TryCallNativeAndroidFunctionOnSeparateThread_d__46(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00004BCA File Offset: 0x00002DCA
		public _TryCallNativeAndroidFunctionOnSeparateThread_d__46()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>>.NativeClassPtr))
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004BDC File Offset: 0x00002DDC
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00004C04 File Offset: 0x00002E04
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004C28 File Offset: 0x00002E28
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00004C5C File Offset: 0x00002E5C
		public unsafe AsyncTaskMethodBuilder<T> __t__builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___t__builder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004C84 File Offset: 0x00002E84
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00004CB8 File Offset: 0x00002EB8
		public unsafe Func<T> function
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_function);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr_function), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00004CE0 File Offset: 0x00002EE0
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00004D14 File Offset: 0x00002F14
		public unsafe NativeGallery.__c__DisplayClass46_0<T> __8__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___8__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeGallery.__c__DisplayClass46_0<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00004D3C File Offset: 0x00002F3C
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00004D6E File Offset: 0x00002F6E
		public TaskAwaiter __u__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___u__1);
				return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._TryCallNativeAndroidFunctionOnSeparateThread_d__46<T>.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeFieldInfoPtr___t__builder;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeFieldInfoPtr_function;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeFieldInfoPtr___8__1;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr___u__1;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
	}

	// Token: 0x02000010 RID: 16
	[ObfuscatedName("NativeGallery/<LoadImageAtPathAsync>d__48")]
	public sealed class _LoadImageAtPathAsync_d__48 : ValueType
	{
		// Token: 0x06000081 RID: 129 RVA: 0x00004DA4 File Offset: 0x00002FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178714, XrefRangeEnd = 1178798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._LoadImageAtPathAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004DEC File Offset: 0x00002FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178798, XrefRangeEnd = 1178804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._LoadImageAtPathAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00004E4C File Offset: 0x0000304C
		// Note: this type is marked as 'beforefieldinit'.
		static _LoadImageAtPathAsync_d__48()
		{
			Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "<LoadImageAtPathAsync>d__48");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr);
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<>1__state");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<>t__builder");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_imagePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "imagePath");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_maxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "maxSize");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_markTextureNonReadable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "markTextureNonReadable");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__loadPath_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<loadPath>5__2");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__result_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<result>5__3");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__www_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<www>5__4");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__asyncOperation_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<asyncOperation>5__5");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, "<>u__1");
			NativeGallery._LoadImageAtPathAsync_d__48.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, 100663363);
			NativeGallery._LoadImageAtPathAsync_d__48.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr, 100663364);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x000039AF File Offset: 0x00001BAF
		public _LoadImageAtPathAsync_d__48(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00004F67 File Offset: 0x00003167
		public _LoadImageAtPathAsync_d__48()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery._LoadImageAtPathAsync_d__48>.NativeClassPtr))
		{
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00004F7C File Offset: 0x0000317C
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00004FA4 File Offset: 0x000031A4
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00004FC8 File Offset: 0x000031C8
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00004FFC File Offset: 0x000031FC
		public unsafe AsyncTaskMethodBuilder<Texture2D> __t__builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___t__builder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Texture2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00005024 File Offset: 0x00003224
		// (set) Token: 0x0600008B RID: 139 RVA: 0x0000504D File Offset: 0x0000324D
		public unsafe string imagePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_imagePath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_imagePath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00005074 File Offset: 0x00003274
		// (set) Token: 0x0600008D RID: 141 RVA: 0x0000509C File Offset: 0x0000329C
		public unsafe int maxSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_maxSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_maxSize)) = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000050C0 File Offset: 0x000032C0
		// (set) Token: 0x0600008F RID: 143 RVA: 0x000050E8 File Offset: 0x000032E8
		public unsafe bool markTextureNonReadable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_markTextureNonReadable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr_markTextureNonReadable)) = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000090 RID: 144 RVA: 0x0000510C File Offset: 0x0000330C
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00005135 File Offset: 0x00003335
		public unsafe string _loadPath_5__2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__loadPath_5__2);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__loadPath_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000092 RID: 146 RVA: 0x0000515C File Offset: 0x0000335C
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00005190 File Offset: 0x00003390
		public unsafe Texture2D _result_5__3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__result_5__3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__result_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000094 RID: 148 RVA: 0x000051B8 File Offset: 0x000033B8
		// (set) Token: 0x06000095 RID: 149 RVA: 0x000051EC File Offset: 0x000033EC
		public unsafe UnityWebRequest _www_5__4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__www_5__4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__www_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00005214 File Offset: 0x00003414
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00005248 File Offset: 0x00003448
		public unsafe UnityWebRequestAsyncOperation _asyncOperation_5__5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__asyncOperation_5__5);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequestAsyncOperation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr__asyncOperation_5__5), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00005270 File Offset: 0x00003470
		// (set) Token: 0x06000099 RID: 153 RVA: 0x00005298 File Offset: 0x00003498
		public unsafe YieldAwaitable.YieldAwaiter __u__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___u__1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._LoadImageAtPathAsync_d__48.NativeFieldInfoPtr___u__1)) = value;
			}
		}

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr___t__builder;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_imagePath;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_maxSize;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_markTextureNonReadable;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr__loadPath_5__2;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr__result_5__3;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr__www_5__4;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr__asyncOperation_5__5;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr___u__1;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
	}

	// Token: 0x02000011 RID: 17
	[ObfuscatedName("NativeGallery/<GetVideoThumbnailAsync>d__50")]
	public sealed class _GetVideoThumbnailAsync_d__50 : ValueType
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000052BC File Offset: 0x000034BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178804, XrefRangeEnd = 1178838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._GetVideoThumbnailAsync_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00005304 File Offset: 0x00003504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1178838, XrefRangeEnd = 1178844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeGallery._GetVideoThumbnailAsync_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005364 File Offset: 0x00003564
		// Note: this type is marked as 'beforefieldinit'.
		static _GetVideoThumbnailAsync_d__50()
		{
			Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeGallery>.NativeClassPtr, "<GetVideoThumbnailAsync>d__50");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr);
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, "<>1__state");
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, "<>t__builder");
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_maxSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, "maxSize");
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_markTextureNonReadable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, "markTextureNonReadable");
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, "<>u__1");
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, 100663365);
			NativeGallery._GetVideoThumbnailAsync_d__50.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr, 100663366);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000039AF File Offset: 0x00001BAF
		public _GetVideoThumbnailAsync_d__50(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000541B File Offset: 0x0000361B
		public _GetVideoThumbnailAsync_d__50()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeGallery._GetVideoThumbnailAsync_d__50>.NativeClassPtr))
		{
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00005430 File Offset: 0x00003630
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00005458 File Offset: 0x00003658
		public unsafe int field_Public_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x0000547C File Offset: 0x0000367C
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x000054B0 File Offset: 0x000036B0
		public unsafe AsyncTaskMethodBuilder<Texture2D> __t__builder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___t__builder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Texture2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000054D8 File Offset: 0x000036D8
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005500 File Offset: 0x00003700
		public unsafe int maxSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_maxSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_maxSize)) = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00005524 File Offset: 0x00003724
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000554C File Offset: 0x0000374C
		public unsafe bool markTextureNonReadable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_markTextureNonReadable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr_markTextureNonReadable)) = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005570 File Offset: 0x00003770
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000055A4 File Offset: 0x000037A4
		public unsafe TaskAwaiter<Texture2D> __u__1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___u__1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Texture2D>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeGallery._GetVideoThumbnailAsync_d__50.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr___t__builder;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_maxSize;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_markTextureNonReadable;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr___u__1;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
	}

	// Token: 0x02000012 RID: 18
	private sealed class MethodInfoStoreGeneric_TryCallNativeAndroidFunctionOnSeparateThread_Private_Static_Task_1_T_Func_1_T_0<T>
	{
		// Token: 0x04000081 RID: 129
		internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(NativeGallery.NativeMethodInfoPtr_TryCallNativeAndroidFunctionOnSeparateThread_Private_Static_Task_1_T_Func_1_T_0, Il2CppClassPointerStore<NativeGallery>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
	}
}
