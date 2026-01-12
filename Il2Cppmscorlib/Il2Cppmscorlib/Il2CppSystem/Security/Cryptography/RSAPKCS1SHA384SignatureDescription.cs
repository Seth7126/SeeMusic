using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003CD RID: 973
	public class RSAPKCS1SHA384SignatureDescription : RSAPKCS1SignatureDescription
	{
		// Token: 0x06002F47 RID: 12103 RVA: 0x0010AF24 File Offset: 0x00109124
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314344, XrefRangeEnd = 1314349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SHA384SignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SHA384SignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SHA384SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x0010AF6F File Offset: 0x0010916F
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SHA384SignatureDescription()
		{
			Il2CppClassPointerStore<RSAPKCS1SHA384SignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SHA384SignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SHA384SignatureDescription>.NativeClassPtr);
			RSAPKCS1SHA384SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SHA384SignatureDescription>.NativeClassPtr, 100669974);
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x0010AE94 File Offset: 0x00109094
		public RSAPKCS1SHA384SignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002959 RID: 10585
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
