using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using UnityEngine;

// Token: 0x02000002 RID: 2
public static class BetterStreamingAssets : global::Il2CppSystem.Object
{
	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public unsafe static string Root
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029607, XrefRangeEnd = 1029611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_get_Root_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x06000002 RID: 2 RVA: 0x0000208C File Offset: 0x0000028C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1029629, RefRangeEnd = 1029630, XrefRangeStart = 1029611, XrefRangeEnd = 1029629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Initialize()
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_Initialize_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000002C0
	[CallerCount(6)]
	[CachedScanResults(RefRangeStart = 1029634, RefRangeEnd = 1029640, XrefRangeStart = 1029630, XrefRangeEnd = 1029634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool FileExists(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000004 RID: 4 RVA: 0x00002118 File Offset: 0x00000318
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029640, XrefRangeEnd = 1029650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool DirectoryExists(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000005 RID: 5 RVA: 0x00002170 File Offset: 0x00000370
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029650, XrefRangeEnd = 1029656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AssetBundleCreateRequest LoadAssetBundleAsync(string path, uint crc = 0U)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_LoadAssetBundleAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundleCreateRequest>(intPtr3) : null;
	}

	// Token: 0x06000006 RID: 6 RVA: 0x000021E4 File Offset: 0x000003E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029656, XrefRangeEnd = 1029662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static AssetBundle LoadAssetBundle(string path, uint crc = 0U)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref crc;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_LoadAssetBundle_Public_Static_AssetBundle_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetBundle>(intPtr3) : null;
	}

	// Token: 0x06000007 RID: 7 RVA: 0x00002258 File Offset: 0x00000458
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029662, XrefRangeEnd = 1029681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Stream OpenRead(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
		}
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000022B8 File Offset: 0x000004B8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1029689, RefRangeEnd = 1029691, XrefRangeStart = 1029681, XrefRangeEnd = 1029689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static StreamReader OpenText(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StreamReader>(intPtr3) : null;
		}
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002318 File Offset: 0x00000518
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029691, XrefRangeEnd = 1029698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static string ReadAllText(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x0600000A RID: 10 RVA: 0x0000236C File Offset: 0x0000056C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029698, XrefRangeEnd = 1029719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray ReadAllLines(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}
	}

	// Token: 0x0600000B RID: 11 RVA: 0x000023CC File Offset: 0x000005CC
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 1029727, RefRangeEnd = 1029734, XrefRangeStart = 1029719, XrefRangeEnd = 1029727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStructArray<byte> ReadAllBytes(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}
	}

	// Token: 0x0600000C RID: 12 RVA: 0x0000242C File Offset: 0x0000062C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 1029738, RefRangeEnd = 1029739, XrefRangeStart = 1029734, XrefRangeEnd = 1029738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern, SearchOption searchOption)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchOption;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
	}

	// Token: 0x0600000D RID: 13 RVA: 0x000024B8 File Offset: 0x000006B8
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1029743, RefRangeEnd = 1029745, XrefRangeStart = 1029739, XrefRangeEnd = 1029743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray GetFiles(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}
	}

	// Token: 0x0600000E RID: 14 RVA: 0x00002518 File Offset: 0x00000718
	[CallerCount(14)]
	[CachedScanResults(RefRangeStart = 1029749, RefRangeEnd = 1029763, XrefRangeStart = 1029745, XrefRangeEnd = 1029749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		IntPtr intPtr3 = intPtr;
		return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
	}

	// Token: 0x0600000F RID: 15 RVA: 0x00002590 File Offset: 0x00000790
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029763, XrefRangeEnd = 1029767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static BetterStreamingAssets.ReadInfo GetInfoOrThrow(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_GetInfoOrThrow_Private_Static_ReadInfo_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new BetterStreamingAssets.ReadInfo(intPtr);
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x000025E4 File Offset: 0x000007E4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 1029774, RefRangeEnd = 1029776, XrefRangeStart = 1029767, XrefRangeEnd = 1029774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ThrowFileNotFound(string path)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.NativeMethodInfoPtr_ThrowFileNotFound_Private_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002630 File Offset: 0x00000830
	// Note: this type is marked as 'beforefieldinit'.
	static BetterStreamingAssets()
	{
		Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "", "BetterStreamingAssets");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr);
		BetterStreamingAssets.NativeMethodInfoPtr_get_Root_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663297);
		BetterStreamingAssets.NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663298);
		BetterStreamingAssets.NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663299);
		BetterStreamingAssets.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663300);
		BetterStreamingAssets.NativeMethodInfoPtr_LoadAssetBundleAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663301);
		BetterStreamingAssets.NativeMethodInfoPtr_LoadAssetBundle_Public_Static_AssetBundle_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663302);
		BetterStreamingAssets.NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663303);
		BetterStreamingAssets.NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663304);
		BetterStreamingAssets.NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663305);
		BetterStreamingAssets.NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663306);
		BetterStreamingAssets.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663307);
		BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663308);
		BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663309);
		BetterStreamingAssets.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663310);
		BetterStreamingAssets.NativeMethodInfoPtr_GetInfoOrThrow_Private_Static_ReadInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663311);
		BetterStreamingAssets.NativeMethodInfoPtr_ThrowFileNotFound_Private_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, 100663312);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000027A0 File Offset: 0x000009A0
	public BetterStreamingAssets(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeMethodInfoPtr_get_Root_Public_Static_get_String_0;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeMethodInfoPtr_FileExists_Public_Static_Boolean_String_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeMethodInfoPtr_LoadAssetBundleAsync_Public_Static_AssetBundleCreateRequest_String_UInt32_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeMethodInfoPtr_LoadAssetBundle_Public_Static_AssetBundle_String_UInt32_0;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeMethodInfoPtr_OpenText_Public_Static_StreamReader_String_0;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeMethodInfoPtr_ReadAllText_Public_Static_String_String_0;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeMethodInfoPtr_ReadAllLines_Public_Static_Il2CppStringArray_String_0;

	// Token: 0x0400000B RID: 11
	private static readonly IntPtr NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0;

	// Token: 0x0400000C RID: 12
	private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0;

	// Token: 0x0400000D RID: 13
	private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_0;

	// Token: 0x0400000E RID: 14
	private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_0;

	// Token: 0x0400000F RID: 15
	private static readonly IntPtr NativeMethodInfoPtr_GetInfoOrThrow_Private_Static_ReadInfo_String_0;

	// Token: 0x04000010 RID: 16
	private static readonly IntPtr NativeMethodInfoPtr_ThrowFileNotFound_Private_Static_Void_String_0;

	// Token: 0x02000003 RID: 3
	public sealed class ReadInfo : ValueType
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000027AC File Offset: 0x000009AC
		// Note: this type is marked as 'beforefieldinit'.
		static ReadInfo()
		{
			Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, "ReadInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr);
			BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_readPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr, "readPath");
			BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr, "size");
			BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr, "offset");
			BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_crc32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr, "crc32");
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002827 File Offset: 0x00000A27
		public ReadInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002830 File Offset: 0x00000A30
		public ReadInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BetterStreamingAssets.ReadInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000286D File Offset: 0x00000A6D
		public unsafe string readPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_readPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_readPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002894 File Offset: 0x00000A94
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000028BC File Offset: 0x00000ABC
		public unsafe long size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_size)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028E0 File Offset: 0x00000AE0
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002908 File Offset: 0x00000B08
		public unsafe long offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_offset)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001C RID: 28 RVA: 0x0000292C File Offset: 0x00000B2C
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002954 File Offset: 0x00000B54
		public unsafe uint crc32
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_crc32);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BetterStreamingAssets.ReadInfo.NativeFieldInfoPtr_crc32)) = value;
			}
		}

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_readPath;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_size;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeFieldInfoPtr_offset;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeFieldInfoPtr_crc32;
	}

	// Token: 0x02000004 RID: 4
	public static class LooseFilesImpl : global::Il2CppSystem.Object
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00002978 File Offset: 0x00000B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029532, XrefRangeEnd = 1029545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize(string dataPath, string streamingAssetsPath)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dataPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(streamingAssetsPath);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000029DC File Offset: 0x00000BDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1029566, RefRangeEnd = 1029569, XrefRangeStart = 1029545, XrefRangeEnd = 1029566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetFiles(string path, string searchPattern, SearchOption searchOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(searchPattern);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref searchOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002A68 File Offset: 0x00000C68
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1029577, RefRangeEnd = 1029584, XrefRangeStart = 1029569, XrefRangeEnd = 1029577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetInfo(string path, out BetterStreamingAssets.ReadInfo info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_TryGetInfo_Public_Static_Boolean_String_byref_ReadInfo_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			info = ((intPtr4 == 0) ? null : new BetterStreamingAssets.ReadInfo(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029584, XrefRangeEnd = 1029591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DirectoryExists(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002B48 File Offset: 0x00000D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029591, XrefRangeEnd = 1029596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ReadAllBytes(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002BA8 File Offset: 0x00000DA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1029605, RefRangeEnd = 1029607, XrefRangeStart = 1029596, XrefRangeEnd = 1029605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Stream OpenRead(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Stream>(intPtr3) : null;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C08 File Offset: 0x00000E08
		// Note: this type is marked as 'beforefieldinit'.
		static LooseFilesImpl()
		{
			Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BetterStreamingAssets>.NativeClassPtr, "LooseFilesImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr);
			BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, "s_root");
			BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_emptyArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, "s_emptyArray");
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663313);
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663314);
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_TryGetInfo_Public_Static_Boolean_String_byref_ReadInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663315);
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663316);
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663317);
			BetterStreamingAssets.LooseFilesImpl.NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BetterStreamingAssets.LooseFilesImpl>.NativeClassPtr, 100663318);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027A0 File Offset: 0x000009A0
		public LooseFilesImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002CD4 File Offset: 0x00000ED4
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002CF4 File Offset: 0x00000EF4
		public unsafe static string s_root
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_root, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_root, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002D0C File Offset: 0x00000F0C
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002D37 File Offset: 0x00000F37
		public unsafe static Il2CppStringArray s_emptyArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_emptyArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BetterStreamingAssets.LooseFilesImpl.NativeFieldInfoPtr_s_emptyArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeFieldInfoPtr_s_root;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_s_emptyArray;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_String_String_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_GetFiles_Public_Static_Il2CppStringArray_String_String_SearchOption_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInfo_Public_Static_Boolean_String_byref_ReadInfo_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_DirectoryExists_Public_Static_Boolean_String_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_ReadAllBytes_Public_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_OpenRead_Public_Static_Stream_String_0;
	}
}
