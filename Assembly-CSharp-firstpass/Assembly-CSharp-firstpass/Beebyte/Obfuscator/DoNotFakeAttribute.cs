using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B2 RID: 178
	public class DoNotFakeAttribute : Attribute
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x000370F8 File Offset: 0x000352F8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DoNotFakeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DoNotFakeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DoNotFakeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x00037143 File Offset: 0x00035343
		// Note: this type is marked as 'beforefieldinit'.
		static DoNotFakeAttribute()
		{
			Il2CppClassPointerStore<DoNotFakeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "DoNotFakeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DoNotFakeAttribute>.NativeClassPtr);
			DoNotFakeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DoNotFakeAttribute>.NativeClassPtr, 100664501);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x0003717C File Offset: 0x0003537C
		public DoNotFakeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
