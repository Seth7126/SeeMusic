using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000B1 RID: 177
	public static class ZipArchiveUtils : Object
	{
		// Token: 0x06000BDF RID: 3039 RVA: 0x00037034 File Offset: 0x00035234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1041030, XrefRangeEnd = 1041034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReadEndOfCentralDirectory(Stream stream, BinaryReader reader, out long expectedNumberOfEntries, out long centralDirectoryStart)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(reader);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &expectedNumberOfEntries;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &centralDirectoryStart;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipArchiveUtils.NativeMethodInfoPtr_ReadEndOfCentralDirectory_Public_Static_Void_Stream_BinaryReader_byref_Int64_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x000370BE File Offset: 0x000352BE
		// Note: this type is marked as 'beforefieldinit'.
		static ZipArchiveUtils()
		{
			Il2CppClassPointerStore<ZipArchiveUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipArchiveUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipArchiveUtils>.NativeClassPtr);
			ZipArchiveUtils.NativeMethodInfoPtr_ReadEndOfCentralDirectory_Public_Static_Void_Stream_BinaryReader_byref_Int64_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipArchiveUtils>.NativeClassPtr, 100664500);
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x000027A0 File Offset: 0x000009A0
		public ZipArchiveUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeMethodInfoPtr_ReadEndOfCentralDirectory_Public_Static_Void_Stream_BinaryReader_byref_Int64_byref_Int64_0;
	}
}
