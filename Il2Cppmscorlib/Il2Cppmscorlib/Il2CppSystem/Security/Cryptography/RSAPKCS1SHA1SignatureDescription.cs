using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003CB RID: 971
	public class RSAPKCS1SHA1SignatureDescription : RSAPKCS1SignatureDescription
	{
		// Token: 0x06002F41 RID: 12097 RVA: 0x0010AE10 File Offset: 0x00109010
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314334, XrefRangeEnd = 1314339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SHA1SignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SHA1SignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SHA1SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x0010AE5B File Offset: 0x0010905B
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SHA1SignatureDescription()
		{
			Il2CppClassPointerStore<RSAPKCS1SHA1SignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SHA1SignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SHA1SignatureDescription>.NativeClassPtr);
			RSAPKCS1SHA1SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SHA1SignatureDescription>.NativeClassPtr, 100669972);
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x0010AE94 File Offset: 0x00109094
		public RSAPKCS1SHA1SignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002957 RID: 10583
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
