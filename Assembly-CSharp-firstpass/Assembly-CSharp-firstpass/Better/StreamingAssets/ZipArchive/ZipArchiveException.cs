using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Better.StreamingAssets.ZipArchive
{
	// Token: 0x020000B0 RID: 176
	public class ZipArchiveException : Exception
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x00036EF0 File Offset: 0x000350F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1041022, XrefRangeEnd = 1041026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZipArchiveException(string msg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipArchiveException.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00036F54 File Offset: 0x00035154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1041026, XrefRangeEnd = 1041030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZipArchiveException(string msg, Exception inner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(msg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZipArchiveException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00036FD0 File Offset: 0x000351D0
		// Note: this type is marked as 'beforefieldinit'.
		static ZipArchiveException()
		{
			Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets.ZipArchive", "ZipArchiveException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr);
			ZipArchiveException.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr, 100664498);
			ZipArchiveException.NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZipArchiveException>.NativeClassPtr, 100664499);
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00037028 File Offset: 0x00035228
		public ZipArchiveException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Exception_0;
	}
}
