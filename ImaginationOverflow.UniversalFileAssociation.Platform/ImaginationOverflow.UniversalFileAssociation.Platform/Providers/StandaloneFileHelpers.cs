using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using ImaginationOverflow.UniversalFileAssociation.Data;

namespace ImaginationOverflow.UniversalFileAssociation.Providers
{
	// Token: 0x02000005 RID: 5
	public static class StandaloneFileHelpers : Object
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002CD4 File Offset: 0x00000ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1183360, XrefRangeEnd = 1183372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static FileInformation GetFileInformation(string filePath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StandaloneFileHelpers.NativeMethodInfoPtr_GetFileInformation_Public_Static_FileInformation_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FileInformation>(intPtr3) : null;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002D32 File Offset: 0x00000F32
		// Note: this type is marked as 'beforefieldinit'.
		static StandaloneFileHelpers()
		{
			Il2CppClassPointerStore<StandaloneFileHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Platform.dll", "ImaginationOverflow.UniversalFileAssociation.Providers", "StandaloneFileHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StandaloneFileHelpers>.NativeClassPtr);
			StandaloneFileHelpers.NativeMethodInfoPtr_GetFileInformation_Public_Static_FileInformation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StandaloneFileHelpers>.NativeClassPtr, 100663319);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002170 File Offset: 0x00000370
		public StandaloneFileHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_GetFileInformation_Public_Static_FileInformation_String_0;
	}
}
