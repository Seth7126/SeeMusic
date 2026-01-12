using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000006 RID: 6
	public class FileHelpers : Object
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002BB0 File Offset: 0x00000DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1184136, XrefRangeEnd = 1184142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetNameFromPath(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FileHelpers.NativeMethodInfoPtr_GetNameFromPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002C03 File Offset: 0x00000E03
		// Note: this type is marked as 'beforefieldinit'.
		static FileHelpers()
		{
			Il2CppClassPointerStore<FileHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "FileHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FileHelpers>.NativeClassPtr);
			FileHelpers.NativeMethodInfoPtr_GetNameFromPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FileHelpers>.NativeClassPtr, 100663315);
		}

		// Token: 0x0600002A RID: 42 RVA: 0x000022D4 File Offset: 0x000004D4
		public FileHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_GetNameFromPath_Public_Static_String_String_0;
	}
}
