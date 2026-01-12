using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

// Token: 0x02000065 RID: 101
public class Song : Object
{
	// Token: 0x17000353 RID: 851
	// (get) Token: 0x06000A58 RID: 2648 RVA: 0x0002FB88 File Offset: 0x0002DD88
	// (set) Token: 0x06000A59 RID: 2649 RVA: 0x0002FBD4 File Offset: 0x0002DDD4
	public unsafe string title
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_get_title_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_set_title_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x06000A5A RID: 2650 RVA: 0x0002FC30 File Offset: 0x0002DE30
	// (set) Token: 0x06000A5B RID: 2651 RVA: 0x0002FC7C File Offset: 0x0002DE7C
	public unsafe string artist
	{
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_get_artist_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_set_artist_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x06000A5C RID: 2652 RVA: 0x0002FCD8 File Offset: 0x0002DED8
	// (set) Token: 0x06000A5D RID: 2653 RVA: 0x0002FD24 File Offset: 0x0002DF24
	public unsafe string album
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_get_album_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_set_album_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000A5E RID: 2654 RVA: 0x0002FD80 File Offset: 0x0002DF80
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 949040, RefRangeEnd = 949042, XrefRangeStart = 949035, XrefRangeEnd = 949040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Song(string filePath, string title, string artist, string album)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Song>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(title);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(artist);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(album);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000A5F RID: 2655 RVA: 0x0002FE2C File Offset: 0x0002E02C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 949042, XrefRangeEnd = 949043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Il2CppStructArray<byte> GetBytes()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Song.NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x0002FE84 File Offset: 0x0002E084
	// Note: this type is marked as 'beforefieldinit'.
	static Song()
	{
		Il2CppClassPointerStore<Song>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "Song");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Song>.NativeClassPtr);
		Song.NativeFieldInfoPtr_filePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Song>.NativeClassPtr, "filePath");
		Song.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Song>.NativeClassPtr, "<title>k__BackingField");
		Song.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Song>.NativeClassPtr, "<artist>k__BackingField");
		Song.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Song>.NativeClassPtr, "<album>k__BackingField");
		Song.NativeMethodInfoPtr_get_title_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664394);
		Song.NativeMethodInfoPtr_set_title_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664395);
		Song.NativeMethodInfoPtr_get_artist_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664396);
		Song.NativeMethodInfoPtr_set_artist_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664397);
		Song.NativeMethodInfoPtr_get_album_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664398);
		Song.NativeMethodInfoPtr_set_album_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664399);
		Song.NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664400);
		Song.NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Song>.NativeClassPtr, 100664401);
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x000024BB File Offset: 0x000006BB
	public Song(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06000A62 RID: 2658 RVA: 0x0002FFA4 File Offset: 0x0002E1A4
	// (set) Token: 0x06000A63 RID: 2659 RVA: 0x0002FFCD File Offset: 0x0002E1CD
	public unsafe string filePath
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_filePath);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_filePath), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0002FFF4 File Offset: 0x0002E1F4
	// (set) Token: 0x06000A65 RID: 2661 RVA: 0x0003001D File Offset: 0x0002E21D
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000351 RID: 849
	// (get) Token: 0x06000A66 RID: 2662 RVA: 0x00030044 File Offset: 0x0002E244
	// (set) Token: 0x06000A67 RID: 2663 RVA: 0x0003006D File Offset: 0x0002E26D
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x06000A68 RID: 2664 RVA: 0x00030094 File Offset: 0x0002E294
	// (set) Token: 0x06000A69 RID: 2665 RVA: 0x000300BD File Offset: 0x0002E2BD
	public unsafe string field_Private_String_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Song.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000725 RID: 1829
	private static readonly IntPtr NativeFieldInfoPtr_filePath;

	// Token: 0x04000726 RID: 1830
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x04000727 RID: 1831
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x04000728 RID: 1832
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

	// Token: 0x04000729 RID: 1833
	private static readonly IntPtr NativeMethodInfoPtr_get_title_Public_get_String_0;

	// Token: 0x0400072A RID: 1834
	private static readonly IntPtr NativeMethodInfoPtr_set_title_Private_set_Void_String_0;

	// Token: 0x0400072B RID: 1835
	private static readonly IntPtr NativeMethodInfoPtr_get_artist_Public_get_String_0;

	// Token: 0x0400072C RID: 1836
	private static readonly IntPtr NativeMethodInfoPtr_set_artist_Private_set_Void_String_0;

	// Token: 0x0400072D RID: 1837
	private static readonly IntPtr NativeMethodInfoPtr_get_album_Public_get_String_0;

	// Token: 0x0400072E RID: 1838
	private static readonly IntPtr NativeMethodInfoPtr_set_album_Private_set_Void_String_0;

	// Token: 0x0400072F RID: 1839
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_String_String_0;

	// Token: 0x04000730 RID: 1840
	private static readonly IntPtr NativeMethodInfoPtr_GetBytes_Public_Il2CppStructArray_1_Byte_0;
}
