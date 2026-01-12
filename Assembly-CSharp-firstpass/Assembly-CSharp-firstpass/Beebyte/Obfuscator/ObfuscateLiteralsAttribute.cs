using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Beebyte.Obfuscator
{
	// Token: 0x020000B4 RID: 180
	public class ObfuscateLiteralsAttribute : Attribute
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x00037188 File Offset: 0x00035388
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObfuscateLiteralsAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObfuscateLiteralsAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObfuscateLiteralsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000371D3 File Offset: 0x000353D3
		// Note: this type is marked as 'beforefieldinit'.
		static ObfuscateLiteralsAttribute()
		{
			Il2CppClassPointerStore<ObfuscateLiteralsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Beebyte.Obfuscator", "ObfuscateLiteralsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObfuscateLiteralsAttribute>.NativeClassPtr);
			ObfuscateLiteralsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObfuscateLiteralsAttribute>.NativeClassPtr, 100664502);
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x0003717C File Offset: 0x0003537C
		public ObfuscateLiteralsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
