using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200056F RID: 1391
	public sealed class ExtensionAttribute : Attribute
	{
		// Token: 0x06004322 RID: 17186 RVA: 0x0016B2A8 File Offset: 0x001694A8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExtensionAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExtensionAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExtensionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004323 RID: 17187 RVA: 0x0016B2F3 File Offset: 0x001694F3
		// Note: this type is marked as 'beforefieldinit'.
		static ExtensionAttribute()
		{
			Il2CppClassPointerStore<ExtensionAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ExtensionAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExtensionAttribute>.NativeClassPtr);
			ExtensionAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExtensionAttribute>.NativeClassPtr, 100672220);
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ExtensionAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400383C RID: 14396
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
