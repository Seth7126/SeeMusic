using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.IO
{
	// Token: 0x0200077F RID: 1919
	[Serializable]
	public sealed class DirectoryInfo : FileSystemInfo
	{
		// Token: 0x06005EC3 RID: 24259 RVA: 0x00204098 File Offset: 0x00202298
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1369575, RefRangeEnd = 1369613, XrefRangeStart = 1369569, XrefRangeEnd = 1369575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectoryInfo(string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005EC4 RID: 24260 RVA: 0x002040FC File Offset: 0x002022FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369648, RefRangeEnd = 1369650, XrefRangeStart = 1369613, XrefRangeEnd = 1369648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectoryInfo(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr))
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EC5 RID: 24261 RVA: 0x002041A4 File Offset: 0x002023A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369684, RefRangeEnd = 1369685, XrefRangeStart = 1369650, XrefRangeEnd = 1369684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(string originalPath, string fullPath = null, string fileName = null, bool isNormalized = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_Init_Private_Void_String_String_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001802 RID: 6146
		// (get) Token: 0x06005EC6 RID: 24262 RVA: 0x00204240 File Offset: 0x00202440
		public unsafe DirectoryInfo Parent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1369707, RefRangeEnd = 1369708, XrefRangeStart = 1369685, XrefRangeEnd = 1369707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_get_Parent_Public_get_DirectoryInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectoryInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06005EC7 RID: 24263 RVA: 0x00204298 File Offset: 0x00202498
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369747, RefRangeEnd = 1369748, XrefRangeStart = 1369708, XrefRangeEnd = 1369747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectoryInfo CreateSubdirectory(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_CreateSubdirectory_Public_DirectoryInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectoryInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06005EC8 RID: 24264 RVA: 0x00204308 File Offset: 0x00202508
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1369758, RefRangeEnd = 1369764, XrefRangeStart = 1369748, XrefRangeEnd = 1369758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<FileInfo> GetFiles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileInfo>>(intPtr3) : null;
		}

		// Token: 0x06005EC9 RID: 24265 RVA: 0x00204360 File Offset: 0x00202560
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1369772, RefRangeEnd = 1369783, XrefRangeStart = 1369764, XrefRangeEnd = 1369772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<FileInfo> GetFiles(string searchPattern)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x06005ECA RID: 24266 RVA: 0x002043D0 File Offset: 0x002025D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369791, RefRangeEnd = 1369793, XrefRangeStart = 1369783, XrefRangeEnd = 1369791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<FileInfo> GetFiles(string searchPattern, EnumerationOptions enumerationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FileInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ECB RID: 24267 RVA: 0x00204458 File Offset: 0x00202658
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1369810, RefRangeEnd = 1369812, XrefRangeStart = 1369793, XrefRangeEnd = 1369810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DirectoryInfo> GetDirectories()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DirectoryInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ECC RID: 24268 RVA: 0x002044B0 File Offset: 0x002026B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369812, XrefRangeEnd = 1369820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<DirectoryInfo> GetDirectories(string searchPattern, EnumerationOptions enumerationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_String_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DirectoryInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ECD RID: 24269 RVA: 0x00204538 File Offset: 0x00202738
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369833, RefRangeEnd = 1369834, XrefRangeStart = 1369820, XrefRangeEnd = 1369833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<FileInfo> EnumerateFiles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ECE RID: 24270 RVA: 0x00204590 File Offset: 0x00202790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369834, XrefRangeEnd = 1369838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<FileInfo> EnumerateFiles(string searchPattern, EnumerationOptions enumerationOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(enumerationOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_String_EnumerationOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ECF RID: 24271 RVA: 0x00204618 File Offset: 0x00202818
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1369845, RefRangeEnd = 1369850, XrefRangeStart = 1369838, XrefRangeEnd = 1369845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<FileSystemInfo> InternalEnumerateInfos(string path, string searchPattern, SearchTarget searchTarget, EnumerationOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchTarget;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_InternalEnumerateInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_SearchTarget_EnumerationOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<FileSystemInfo>>(intPtr3) : null;
		}

		// Token: 0x06005ED0 RID: 24272 RVA: 0x002046BC File Offset: 0x002028BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369850, XrefRangeEnd = 1369851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Delete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED1 RID: 24273 RVA: 0x00204700 File Offset: 0x00202900
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1369852, RefRangeEnd = 1369853, XrefRangeStart = 1369851, XrefRangeEnd = 1369852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Delete(bool recursive)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recursive;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr_Delete_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06005ED2 RID: 24274 RVA: 0x00204754 File Offset: 0x00202954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1369853, XrefRangeEnd = 1369854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectoryInfo(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DirectoryInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005ED3 RID: 24275 RVA: 0x002047D4 File Offset: 0x002029D4
		// Note: this type is marked as 'beforefieldinit'.
		static DirectoryInfo()
		{
			Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.IO", "DirectoryInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr);
			DirectoryInfo.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676018);
			DirectoryInfo.NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676019);
			DirectoryInfo.NativeMethodInfoPtr_Init_Private_Void_String_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676020);
			DirectoryInfo.NativeMethodInfoPtr_get_Parent_Public_get_DirectoryInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676021);
			DirectoryInfo.NativeMethodInfoPtr_CreateSubdirectory_Public_DirectoryInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676022);
			DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676023);
			DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676024);
			DirectoryInfo.NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676025);
			DirectoryInfo.NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676026);
			DirectoryInfo.NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676027);
			DirectoryInfo.NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676028);
			DirectoryInfo.NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_String_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676029);
			DirectoryInfo.NativeMethodInfoPtr_InternalEnumerateInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_SearchTarget_EnumerationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676030);
			DirectoryInfo.NativeMethodInfoPtr_Delete_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676031);
			DirectoryInfo.NativeMethodInfoPtr_Delete_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676032);
			DirectoryInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DirectoryInfo>.NativeClassPtr, 100676033);
		}

		// Token: 0x06005ED4 RID: 24276 RVA: 0x00204944 File Offset: 0x00202B44
		public DirectoryInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004EEC RID: 20204
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04004EED RID: 20205
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_String_String_Boolean_0;

		// Token: 0x04004EEE RID: 20206
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_String_String_String_Boolean_0;

		// Token: 0x04004EEF RID: 20207
		private static readonly IntPtr NativeMethodInfoPtr_get_Parent_Public_get_DirectoryInfo_0;

		// Token: 0x04004EF0 RID: 20208
		private static readonly IntPtr NativeMethodInfoPtr_CreateSubdirectory_Public_DirectoryInfo_String_0;

		// Token: 0x04004EF1 RID: 20209
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_0;

		// Token: 0x04004EF2 RID: 20210
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_0;

		// Token: 0x04004EF3 RID: 20211
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Il2CppReferenceArray_1_FileInfo_String_EnumerationOptions_0;

		// Token: 0x04004EF4 RID: 20212
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_0;

		// Token: 0x04004EF5 RID: 20213
		private static readonly IntPtr NativeMethodInfoPtr_GetDirectories_Public_Il2CppReferenceArray_1_DirectoryInfo_String_EnumerationOptions_0;

		// Token: 0x04004EF6 RID: 20214
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_0;

		// Token: 0x04004EF7 RID: 20215
		private static readonly IntPtr NativeMethodInfoPtr_EnumerateFiles_Public_IEnumerable_1_FileInfo_String_EnumerationOptions_0;

		// Token: 0x04004EF8 RID: 20216
		private static readonly IntPtr NativeMethodInfoPtr_InternalEnumerateInfos_Internal_Static_IEnumerable_1_FileSystemInfo_String_String_SearchTarget_EnumerationOptions_0;

		// Token: 0x04004EF9 RID: 20217
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Virtual_Void_0;

		// Token: 0x04004EFA RID: 20218
		private static readonly IntPtr NativeMethodInfoPtr_Delete_Public_Void_Boolean_0;

		// Token: 0x04004EFB RID: 20219
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;
	}
}
