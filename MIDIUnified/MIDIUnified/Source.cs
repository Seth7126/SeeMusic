using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

// Token: 0x02000066 RID: 102
public class Source : Object
{
	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06000A6A RID: 2666 RVA: 0x000300E4 File Offset: 0x0002E2E4
	// (set) Token: 0x06000A6B RID: 2667 RVA: 0x00030130 File Offset: 0x0002E330
	public unsafe string name
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Source.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Source.NativeMethodInfoPtr_set_name_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000A6C RID: 2668 RVA: 0x0003018C File Offset: 0x0002E38C
	[CallerCount(45)]
	[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Source(string name, List<Song> songs)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Source>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(songs);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Source.NativeMethodInfoPtr__ctor_Public_Void_String_List_1_Song_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A6D RID: 2669 RVA: 0x00030208 File Offset: 0x0002E408
	[CallerCount(11)]
	[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe List<Song> GetSongs()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Source.NativeMethodInfoPtr_GetSongs_Public_List_1_Song_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Song>>(intPtr3) : null;
	}

	// Token: 0x06000A6E RID: 2670 RVA: 0x00030260 File Offset: 0x0002E460
	// Note: this type is marked as 'beforefieldinit'.
	static Source()
	{
		Il2CppClassPointerStore<Source>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "Source");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Source>.NativeClassPtr);
		Source.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Source>.NativeClassPtr, "<name>k__BackingField");
		Source.NativeFieldInfoPtr_songs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Source>.NativeClassPtr, "songs");
		Source.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Source>.NativeClassPtr, 100664402);
		Source.NativeMethodInfoPtr_set_name_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Source>.NativeClassPtr, 100664403);
		Source.NativeMethodInfoPtr__ctor_Public_Void_String_List_1_Song_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Source>.NativeClassPtr, 100664404);
		Source.NativeMethodInfoPtr_GetSongs_Public_List_1_Song_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Source>.NativeClassPtr, 100664405);
	}

	// Token: 0x06000A6F RID: 2671 RVA: 0x000024BB File Offset: 0x000006BB
	public Source(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00030308 File Offset: 0x0002E508
	// (set) Token: 0x06000A71 RID: 2673 RVA: 0x00030331 File Offset: 0x0002E531
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Source.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Source.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06000A72 RID: 2674 RVA: 0x00030358 File Offset: 0x0002E558
	// (set) Token: 0x06000A73 RID: 2675 RVA: 0x0003038C File Offset: 0x0002E58C
	public unsafe List<Song> songs
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Source.NativeFieldInfoPtr_songs);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Song>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Source.NativeFieldInfoPtr_songs), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000731 RID: 1841
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04000732 RID: 1842
	private static readonly IntPtr NativeFieldInfoPtr_songs;

	// Token: 0x04000733 RID: 1843
	private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

	// Token: 0x04000734 RID: 1844
	private static readonly IntPtr NativeMethodInfoPtr_set_name_Private_set_Void_String_0;

	// Token: 0x04000735 RID: 1845
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_List_1_Song_0;

	// Token: 0x04000736 RID: 1846
	private static readonly IntPtr NativeMethodInfoPtr_GetSongs_Public_List_1_Song_0;
}
