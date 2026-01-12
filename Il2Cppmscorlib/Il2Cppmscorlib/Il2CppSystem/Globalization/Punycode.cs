using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200069C RID: 1692
	public class Punycode : Bootstring
	{
		// Token: 0x06005287 RID: 21127 RVA: 0x001BDEE0 File Offset: 0x001BC0E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1355744, RefRangeEnd = 1355745, XrefRangeStart = 1355743, XrefRangeEnd = 1355744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Punycode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Punycode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Punycode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005288 RID: 21128 RVA: 0x001BDF2B File Offset: 0x001BC12B
		// Note: this type is marked as 'beforefieldinit'.
		static Punycode()
		{
			Il2CppClassPointerStore<Punycode>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "Punycode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Punycode>.NativeClassPtr);
			Punycode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Punycode>.NativeClassPtr, 100674279);
		}

		// Token: 0x06005289 RID: 21129 RVA: 0x001BDF64 File Offset: 0x001BC164
		public Punycode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040045DA RID: 17882
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
