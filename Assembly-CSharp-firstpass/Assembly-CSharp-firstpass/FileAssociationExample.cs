using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;
using ImaginationOverflow.UniversalFileAssociation.Data;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000005 RID: 5
public class FileAssociationExample : MonoBehaviour
{
	// Token: 0x0600002A RID: 42 RVA: 0x00002D4C File Offset: 0x00000F4C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029776, XrefRangeEnd = 1029791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationExample.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600002B RID: 43 RVA: 0x00002D90 File Offset: 0x00000F90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029791, XrefRangeEnd = 1029801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void FileActivatedHandler(FileInformation fileActivated)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(fileActivated);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationExample.NativeMethodInfoPtr_FileActivatedHandler_Private_Void_FileInformation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600002C RID: 44 RVA: 0x00002DEC File Offset: 0x00000FEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029801, XrefRangeEnd = 1029805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe string GetFirstBytes(Stream s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationExample.NativeMethodInfoPtr_GetFirstBytes_Private_String_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600002D RID: 45 RVA: 0x00002E50 File Offset: 0x00001050
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029805, XrefRangeEnd = 1029806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe FileAssociationExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileAssociationExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600002E RID: 46 RVA: 0x00002E9C File Offset: 0x0000109C
	// Note: this type is marked as 'beforefieldinit'.
	static FileAssociationExample()
	{
		Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "", "FileAssociationExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr);
		FileAssociationExample.NativeFieldInfoPtr_MaxFileContentOnUi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, "MaxFileContentOnUi");
		FileAssociationExample.NativeFieldInfoPtr_FileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, "FileName");
		FileAssociationExample.NativeFieldInfoPtr_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, "Size");
		FileAssociationExample.NativeFieldInfoPtr_Path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, "Path");
		FileAssociationExample.NativeFieldInfoPtr_Content = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, "Content");
		FileAssociationExample.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, 100663320);
		FileAssociationExample.NativeMethodInfoPtr_FileActivatedHandler_Private_Void_FileInformation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, 100663321);
		FileAssociationExample.NativeMethodInfoPtr_GetFirstBytes_Private_String_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, 100663322);
		FileAssociationExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileAssociationExample>.NativeClassPtr, 100663323);
	}

	// Token: 0x0600002F RID: 47 RVA: 0x00002F80 File Offset: 0x00001180
	public FileAssociationExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x06000030 RID: 48 RVA: 0x00002F8C File Offset: 0x0000118C
	// (set) Token: 0x06000031 RID: 49 RVA: 0x00002FB4 File Offset: 0x000011B4
	public unsafe int MaxFileContentOnUi
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_MaxFileContentOnUi);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_MaxFileContentOnUi)) = value;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x06000032 RID: 50 RVA: 0x00002FD8 File Offset: 0x000011D8
	// (set) Token: 0x06000033 RID: 51 RVA: 0x0000300C File Offset: 0x0000120C
	public unsafe Text FileName
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_FileName);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_FileName), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000034 RID: 52 RVA: 0x00003034 File Offset: 0x00001234
	// (set) Token: 0x06000035 RID: 53 RVA: 0x00003068 File Offset: 0x00001268
	public unsafe Text Size
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Size);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Size), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000036 RID: 54 RVA: 0x00003090 File Offset: 0x00001290
	// (set) Token: 0x06000037 RID: 55 RVA: 0x000030C4 File Offset: 0x000012C4
	public unsafe Text Path
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Path);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Path), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000038 RID: 56 RVA: 0x000030EC File Offset: 0x000012EC
	// (set) Token: 0x06000039 RID: 57 RVA: 0x00003120 File Offset: 0x00001320
	public unsafe Text Content
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Content);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(FileAssociationExample.NativeFieldInfoPtr_Content), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeFieldInfoPtr_MaxFileContentOnUi;

	// Token: 0x0400001E RID: 30
	private static readonly IntPtr NativeFieldInfoPtr_FileName;

	// Token: 0x0400001F RID: 31
	private static readonly IntPtr NativeFieldInfoPtr_Size;

	// Token: 0x04000020 RID: 32
	private static readonly IntPtr NativeFieldInfoPtr_Path;

	// Token: 0x04000021 RID: 33
	private static readonly IntPtr NativeFieldInfoPtr_Content;

	// Token: 0x04000022 RID: 34
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000023 RID: 35
	private static readonly IntPtr NativeMethodInfoPtr_FileActivatedHandler_Private_Void_FileInformation_0;

	// Token: 0x04000024 RID: 36
	private static readonly IntPtr NativeMethodInfoPtr_GetFirstBytes_Private_String_Stream_0;

	// Token: 0x04000025 RID: 37
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
