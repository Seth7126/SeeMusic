using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003CE RID: 974
	public class RSAPKCS1SHA512SignatureDescription : RSAPKCS1SignatureDescription
	{
		// Token: 0x06002F4A RID: 12106 RVA: 0x0010AFA8 File Offset: 0x001091A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314349, XrefRangeEnd = 1314354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RSAPKCS1SHA512SignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RSAPKCS1SHA512SignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RSAPKCS1SHA512SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x0010AFF3 File Offset: 0x001091F3
		// Note: this type is marked as 'beforefieldinit'.
		static RSAPKCS1SHA512SignatureDescription()
		{
			Il2CppClassPointerStore<RSAPKCS1SHA512SignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "RSAPKCS1SHA512SignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RSAPKCS1SHA512SignatureDescription>.NativeClassPtr);
			RSAPKCS1SHA512SignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RSAPKCS1SHA512SignatureDescription>.NativeClassPtr, 100669975);
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x0010AE94 File Offset: 0x00109094
		public RSAPKCS1SHA512SignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400295A RID: 10586
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
