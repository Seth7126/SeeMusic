using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class NativeShare : global::Il2CppSystem.Object
{
	// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185579, XrefRangeEnd = 1185589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare Clear()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_Clear_Public_NativeShare_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
	}

	// Token: 0x06000002 RID: 2 RVA: 0x000020A8 File Offset: 0x000002A8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185589, XrefRangeEnd = 1185592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare SetSubject(string subject)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(subject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_SetSubject_Public_NativeShare_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x06000003 RID: 3 RVA: 0x00002118 File Offset: 0x00000318
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185592, XrefRangeEnd = 1185595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare SetText(string text)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_SetText_Public_NativeShare_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002188 File Offset: 0x00000388
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185595, XrefRangeEnd = 1185598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare SetUrl(string url)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_SetUrl_Public_NativeShare_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x000021F8 File Offset: 0x000003F8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185598, XrefRangeEnd = 1185601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare SetTitle(string title)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(title);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_SetTitle_Public_NativeShare_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x06000006 RID: 6 RVA: 0x00002268 File Offset: 0x00000468
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185601, XrefRangeEnd = 1185602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare SetCallback(NativeShare.ShareResultCallback callback)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_SetCallback_Public_NativeShare_ShareResultCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x000022D8 File Offset: 0x000004D8
	[CallerCount(941)]
	[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare AddTarget(string androidPackageName, string androidClassName = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(androidPackageName);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(androidClassName);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_AddTarget_Public_NativeShare_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x00002360 File Offset: 0x00000560
	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 1185613, RefRangeEnd = 1185627, XrefRangeStart = 1185602, XrefRangeEnd = 1185613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare AddFile(string filePath, string mime = null)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mime);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_AddFile_Public_NativeShare_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
	}

	// Token: 0x06000009 RID: 9 RVA: 0x000023E8 File Offset: 0x000005E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185627, XrefRangeEnd = 1185670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare AddFile(Texture2D texture, string createdFileName = "Image.png")
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(createdFileName);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_AddFile_Public_NativeShare_Texture2D_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
	}

	// Token: 0x0600000A RID: 10 RVA: 0x00002470 File Offset: 0x00000670
	[CallerCount(941)]
	[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare AddEmailRecipient(string emailAddress)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(emailAddress);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_AddEmailRecipient_Public_NativeShare_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<NativeShare>(intPtr3) : null;
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000024E0 File Offset: 0x000006E0
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 1185683, RefRangeEnd = 1185695, XrefRangeStart = 1185670, XrefRangeEnd = 1185683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Share()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_Share_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600000C RID: 12 RVA: 0x00002524 File Offset: 0x00000724
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool TargetExists(string androidPackageName, string androidClassName = null)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(androidPackageName);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(androidClassName);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_TargetExists_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600000D RID: 13 RVA: 0x00002594 File Offset: 0x00000794
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185695, XrefRangeEnd = 1185697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool FindTarget(out string androidPackageName, out string androidClassName, string packageNameRegex, string classNameRegex = null)
	{
		IntPtr* ptr;
		IntPtr intPtr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			ref IntPtr ptr2 = ref *ptr;
			intPtr = 0;
			ptr2 = &intPtr;
		}
		ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
		IntPtr intPtr2 = 0;
		ptr3 = &intPtr2;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(packageNameRegex);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(classNameRegex);
		IntPtr intPtr4;
		IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_FindTarget_Public_Static_Boolean_byref_String_byref_String_String_String_0, 0, (void**)ptr, ref intPtr4);
		Il2CppException.RaiseExceptionIfNecessary(intPtr4);
		androidPackageName = IL2CPP.Il2CppStringToManaged(intPtr);
		androidClassName = IL2CPP.Il2CppStringToManaged(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr3);
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002654 File Offset: 0x00000854
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1185703, RefRangeEnd = 1185704, XrefRangeStart = 1185697, XrefRangeEnd = 1185703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetURLWithScheme()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_GetURLWithScheme_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000026A0 File Offset: 0x000008A0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185704, XrefRangeEnd = 1185715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string CombineURLWithText()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_CombineURLWithText_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return IL2CPP.Il2CppStringToManaged(intPtr);
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000026EC File Offset: 0x000008EC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1185720, RefRangeEnd = 1185721, XrefRangeStart = 1185715, XrefRangeEnd = 1185720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetTextureBytes(Texture2D texture, bool isJpeg)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isJpeg;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_GetTextureBytes_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06000011 RID: 17 RVA: 0x0000276C File Offset: 0x0000096C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1185773, RefRangeEnd = 1185774, XrefRangeStart = 1185721, XrefRangeEnd = 1185773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetTextureBytesFromCopy(Texture2D texture, bool isJpeg)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isJpeg;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000027EC File Offset: 0x000009EC
	[CallerCount(12)]
	[CachedScanResults(RefRangeStart = 1185797, RefRangeEnd = 1185809, XrefRangeStart = 1185774, XrefRangeEnd = 1185797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe NativeShare()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeShare>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002838 File Offset: 0x00000A38
	// Note: this type is marked as 'beforefieldinit'.
	static NativeShare()
	{
		Il2CppClassPointerStore<NativeShare>.NativeClassPtr = IL2CPP.GetIl2CppClass("NativeShare.Runtime.dll", "", "NativeShare");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeShare>.NativeClassPtr);
		NativeShare.NativeFieldInfoPtr_subject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "subject");
		NativeShare.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "text");
		NativeShare.NativeFieldInfoPtr_title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "title");
		NativeShare.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "url");
		NativeShare.NativeFieldInfoPtr_files = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "files");
		NativeShare.NativeFieldInfoPtr_mimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "mimes");
		NativeShare.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "callback");
		NativeShare.NativeMethodInfoPtr_Clear_Public_NativeShare_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663297);
		NativeShare.NativeMethodInfoPtr_SetSubject_Public_NativeShare_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663298);
		NativeShare.NativeMethodInfoPtr_SetText_Public_NativeShare_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663299);
		NativeShare.NativeMethodInfoPtr_SetUrl_Public_NativeShare_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663300);
		NativeShare.NativeMethodInfoPtr_SetTitle_Public_NativeShare_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663301);
		NativeShare.NativeMethodInfoPtr_SetCallback_Public_NativeShare_ShareResultCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663302);
		NativeShare.NativeMethodInfoPtr_AddTarget_Public_NativeShare_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663303);
		NativeShare.NativeMethodInfoPtr_AddFile_Public_NativeShare_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663304);
		NativeShare.NativeMethodInfoPtr_AddFile_Public_NativeShare_Texture2D_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663305);
		NativeShare.NativeMethodInfoPtr_AddEmailRecipient_Public_NativeShare_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663306);
		NativeShare.NativeMethodInfoPtr_Share_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663307);
		NativeShare.NativeMethodInfoPtr_TargetExists_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663308);
		NativeShare.NativeMethodInfoPtr_FindTarget_Public_Static_Boolean_byref_String_byref_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663309);
		NativeShare.NativeMethodInfoPtr_GetURLWithScheme_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663310);
		NativeShare.NativeMethodInfoPtr_CombineURLWithText_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663311);
		NativeShare.NativeMethodInfoPtr_GetTextureBytes_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663312);
		NativeShare.NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663313);
		NativeShare.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, 100663314);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002A5C File Offset: 0x00000C5C
	public NativeShare(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000015 RID: 21 RVA: 0x00002A68 File Offset: 0x00000C68
	// (set) Token: 0x06000016 RID: 22 RVA: 0x00002A91 File Offset: 0x00000C91
	public unsafe string subject
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_subject);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_subject), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000017 RID: 23 RVA: 0x00002AB8 File Offset: 0x00000CB8
	// (set) Token: 0x06000018 RID: 24 RVA: 0x00002AE1 File Offset: 0x00000CE1
	public unsafe string text
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_text);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000019 RID: 25 RVA: 0x00002B08 File Offset: 0x00000D08
	// (set) Token: 0x0600001A RID: 26 RVA: 0x00002B31 File Offset: 0x00000D31
	public unsafe string title
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_title);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_title), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x0600001B RID: 27 RVA: 0x00002B58 File Offset: 0x00000D58
	// (set) Token: 0x0600001C RID: 28 RVA: 0x00002B81 File Offset: 0x00000D81
	public unsafe string url
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_url);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x0600001D RID: 29 RVA: 0x00002BA8 File Offset: 0x00000DA8
	// (set) Token: 0x0600001E RID: 30 RVA: 0x00002BDC File Offset: 0x00000DDC
	public unsafe List<string> files
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_files);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_files), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x0600001F RID: 31 RVA: 0x00002C04 File Offset: 0x00000E04
	// (set) Token: 0x06000020 RID: 32 RVA: 0x00002C38 File Offset: 0x00000E38
	public unsafe List<string> mimes
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_mimes);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_mimes), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x06000021 RID: 33 RVA: 0x00002C60 File Offset: 0x00000E60
	// (set) Token: 0x06000022 RID: 34 RVA: 0x00002C94 File Offset: 0x00000E94
	public unsafe NativeShare.ShareResultCallback callback
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_callback);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeShare.ShareResultCallback>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NativeShare.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_subject;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeFieldInfoPtr_text;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeFieldInfoPtr_title;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeFieldInfoPtr_url;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeFieldInfoPtr_files;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeFieldInfoPtr_mimes;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeFieldInfoPtr_callback;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_NativeShare_0;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeMethodInfoPtr_SetSubject_Public_NativeShare_String_0;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeMethodInfoPtr_SetText_Public_NativeShare_String_0;

	// Token: 0x0400000B RID: 11
	private static readonly IntPtr NativeMethodInfoPtr_SetUrl_Public_NativeShare_String_0;

	// Token: 0x0400000C RID: 12
	private static readonly IntPtr NativeMethodInfoPtr_SetTitle_Public_NativeShare_String_0;

	// Token: 0x0400000D RID: 13
	private static readonly IntPtr NativeMethodInfoPtr_SetCallback_Public_NativeShare_ShareResultCallback_0;

	// Token: 0x0400000E RID: 14
	private static readonly IntPtr NativeMethodInfoPtr_AddTarget_Public_NativeShare_String_String_0;

	// Token: 0x0400000F RID: 15
	private static readonly IntPtr NativeMethodInfoPtr_AddFile_Public_NativeShare_String_String_0;

	// Token: 0x04000010 RID: 16
	private static readonly IntPtr NativeMethodInfoPtr_AddFile_Public_NativeShare_Texture2D_String_0;

	// Token: 0x04000011 RID: 17
	private static readonly IntPtr NativeMethodInfoPtr_AddEmailRecipient_Public_NativeShare_String_0;

	// Token: 0x04000012 RID: 18
	private static readonly IntPtr NativeMethodInfoPtr_Share_Public_Void_0;

	// Token: 0x04000013 RID: 19
	private static readonly IntPtr NativeMethodInfoPtr_TargetExists_Public_Static_Boolean_String_String_0;

	// Token: 0x04000014 RID: 20
	private static readonly IntPtr NativeMethodInfoPtr_FindTarget_Public_Static_Boolean_byref_String_byref_String_String_String_0;

	// Token: 0x04000015 RID: 21
	private static readonly IntPtr NativeMethodInfoPtr_GetURLWithScheme_Private_String_0;

	// Token: 0x04000016 RID: 22
	private static readonly IntPtr NativeMethodInfoPtr_CombineURLWithText_Private_String_0;

	// Token: 0x04000017 RID: 23
	private static readonly IntPtr NativeMethodInfoPtr_GetTextureBytes_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0;

	// Token: 0x04000018 RID: 24
	private static readonly IntPtr NativeMethodInfoPtr_GetTextureBytesFromCopy_Private_Il2CppStructArray_1_Byte_Texture2D_Boolean_0;

	// Token: 0x04000019 RID: 25
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000003 RID: 3
	public enum ShareResult
	{
		// Token: 0x0400001B RID: 27
		Unknown,
		// Token: 0x0400001C RID: 28
		Shared,
		// Token: 0x0400001D RID: 29
		NotShared
	}

	// Token: 0x02000004 RID: 4
	public sealed class ShareResultCallback : MulticastDelegate
	{
		// Token: 0x06000023 RID: 35 RVA: 0x00002CBC File Offset: 0x00000EBC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 592022, RefRangeEnd = 592038, XrefRangeStart = 592022, XrefRangeEnd = 592038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShareResultCallback(global::Il2CppSystem.Object @object, IntPtr method)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.ShareResultCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002D34 File Offset: 0x00000F34
		[CallerCount(0)]
		public unsafe void Invoke(NativeShare.ShareResult result, string shareTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(shareTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.ShareResultCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ShareResult_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002DA0 File Offset: 0x00000FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185575, XrefRangeEnd = 1185579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IAsyncResult BeginInvoke(NativeShare.ShareResult result, string shareTarget, AsyncCallback callback, global::Il2CppSystem.Object @object)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref result;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(shareTarget);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.ShareResultCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ShareResult_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002E50 File Offset: 0x00001050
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeShare.ShareResultCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002EAC File Offset: 0x000010AC
		// Note: this type is marked as 'beforefieldinit'.
		static ShareResultCallback()
		{
			Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativeShare>.NativeClassPtr, "ShareResultCallback");
			NativeShare.ShareResultCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr, 100663315);
			NativeShare.ShareResultCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ShareResult_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr, 100663316);
			NativeShare.ShareResultCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ShareResult_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr, 100663317);
			NativeShare.ShareResultCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeShare.ShareResultCallback>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002F1D File Offset: 0x0000111D
		public ShareResultCallback(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002F26 File Offset: 0x00001126
		public static implicit operator NativeShare.ShareResultCallback(Action<NativeShare.ShareResult, string> A_0)
		{
			return DelegateSupport.ConvertDelegate<NativeShare.ShareResultCallback>(A_0);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002F2E File Offset: 0x0000112E
		public static NativeShare.ShareResultCallback operator +(NativeShare.ShareResultCallback A_0, NativeShare.ShareResultCallback A_1)
		{
			return Delegate.Combine(A_0, A_1).Cast<NativeShare.ShareResultCallback>();
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002F3C File Offset: 0x0000113C
		public static NativeShare.ShareResultCallback operator -(NativeShare.ShareResultCallback A_0, NativeShare.ShareResultCallback A_1)
		{
			Delegate delegate2;
			Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
			if (@delegate != null)
			{
				delegate2 = @delegate.Cast<NativeShare.ShareResultCallback>();
			}
			return delegate2;
		}

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ShareResult_String_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ShareResult_String_AsyncCallback_Object_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
	}
}
