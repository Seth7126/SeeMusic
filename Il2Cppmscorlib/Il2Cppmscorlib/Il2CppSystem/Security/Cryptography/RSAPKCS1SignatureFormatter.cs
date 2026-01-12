using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003DB RID: 987
	public class RSAPKCS1SignatureFormatter : AsymmetricSignatureFormatter
	{
		// Token: 0x06003034 RID: 12340 RVA: 0x0010F57C File Offset: 0x0010D77C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SignatureFormatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SignatureFormatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SignatureFormatter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0010F5C7 File Offset: 0x0010D7C7
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SignatureFormatter()
		{
			Il2CppClassPointerStore<RSAPKCS1SignatureFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SignatureFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SignatureFormatter>.NativeClassPtr);
			RSAPKCS1SignatureFormatter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SignatureFormatter>.NativeClassPtr, 100670086);
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x00102180 File Offset: 0x00100380
		public RSAPKCS1SignatureFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040029F6 RID: 10742
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
