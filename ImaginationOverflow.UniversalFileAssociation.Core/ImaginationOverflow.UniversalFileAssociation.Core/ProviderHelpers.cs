using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ImaginationOverflow.UniversalFileAssociation
{
	// Token: 0x02000009 RID: 9
	public static class ProviderHelpers : Object
	{
		// Token: 0x06000038 RID: 56 RVA: 0x00002F84 File Offset: 0x00001184
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1184146, RefRangeEnd = 1184148, XrefRangeStart = 1184142, XrefRangeEnd = 1184146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetExecutingPath()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProviderHelpers.NativeMethodInfoPtr_GetExecutingPath_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002FC0 File Offset: 0x000011C0
		// Note: this type is marked as 'beforefieldinit'.
		static ProviderHelpers()
		{
			Il2CppClassPointerStore<ProviderHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("ImaginationOverflow.UniversalFileAssociation.Core.dll", "ImaginationOverflow.UniversalFileAssociation", "ProviderHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProviderHelpers>.NativeClassPtr);
			ProviderHelpers.NativeMethodInfoPtr_GetExecutingPath_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProviderHelpers>.NativeClassPtr, 100663322);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x000022D4 File Offset: 0x000004D4
		public ProviderHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_GetExecutingPath_Public_Static_String_0;
	}
}
