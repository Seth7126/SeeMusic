using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Security.Cryptography
{
	// Token: 0x0200039B RID: 923
	public class AsymmetricSignatureFormatter : Object
	{
		// Token: 0x06002D02 RID: 11522 RVA: 0x001000F8 File Offset: 0x000FE2F8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsymmetricSignatureFormatter()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsymmetricSignatureFormatter>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsymmetricSignatureFormatter.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x00100143 File Offset: 0x000FE343
		// Note: this type is marked as 'beforefieldinit'.
		static AsymmetricSignatureFormatter()
		{
			Il2CppClassPointerStore<AsymmetricSignatureFormatter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Security.Cryptography", "AsymmetricSignatureFormatter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsymmetricSignatureFormatter>.NativeClassPtr);
			AsymmetricSignatureFormatter.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsymmetricSignatureFormatter>.NativeClassPtr, 100669707);
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x0000215C File Offset: 0x0000035C
		public AsymmetricSignatureFormatter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027CB RID: 10187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
