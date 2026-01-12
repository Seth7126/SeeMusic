using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003CC RID: 972
	public class RSAPKCS1SHA256SignatureDescription : RSAPKCS1SignatureDescription
	{
		// Token: 0x06002F44 RID: 12100 RVA: 0x0010AEA0 File Offset: 0x001090A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314339, XrefRangeEnd = 1314344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SHA256SignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SHA256SignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SHA256SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x0010AEEB File Offset: 0x001090EB
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SHA256SignatureDescription()
		{
			Il2CppClassPointerStore<RSAPKCS1SHA256SignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SHA256SignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SHA256SignatureDescription>.NativeClassPtr);
			RSAPKCS1SHA256SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SHA256SignatureDescription>.NativeClassPtr, 100669973);
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x0010AE94 File Offset: 0x00109094
		public RSAPKCS1SHA256SignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002958 RID: 10584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
