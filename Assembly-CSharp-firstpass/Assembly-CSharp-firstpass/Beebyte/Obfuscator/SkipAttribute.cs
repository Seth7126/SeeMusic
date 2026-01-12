using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B7 RID: 183
	public class SkipAttribute : Attribute
	{
		// Token: 0x06000BF2 RID: 3058 RVA: 0x0003745C File Offset: 0x0003565C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SkipAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SkipAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SkipAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x000374A7 File Offset: 0x000356A7
		// Note: this type is marked as 'beforefieldinit'.
		static SkipAttribute()
		{
			Il2CppClassPointerStore<SkipAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "SkipAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SkipAttribute>.NativeClassPtr);
			SkipAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SkipAttribute>.NativeClassPtr, 100664507);
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0003717C File Offset: 0x0003537C
		public SkipAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
