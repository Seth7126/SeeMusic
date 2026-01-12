using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x020003CF RID: 975
	public class DSASignatureDescription : SignatureDescription
	{
		// Token: 0x06002F4D RID: 12109 RVA: 0x0010B02C File Offset: 0x0010922C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1314354, XrefRangeEnd = 1314367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DSASignatureDescription()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DSASignatureDescription>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DSASignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x0010B077 File Offset: 0x00109277
		// Note: this type is marked as 'beforefieldinit'.
		static DSASignatureDescription()
		{
			Il2CppClassPointerStore<DSASignatureDescription>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "DSASignatureDescription");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DSASignatureDescription>.NativeClassPtr);
			DSASignatureDescription.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DSASignatureDescription>.NativeClassPtr, 100669976);
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x0010ADB4 File Offset: 0x00108FB4
		public DSASignatureDescription(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400295B RID: 10587
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
