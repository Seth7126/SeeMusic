using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200057F RID: 1407
	[Serializable]
	public sealed class StringFreezingAttribute : Attribute
	{
		// Token: 0x0600436E RID: 17262 RVA: 0x0016C4EC File Offset: 0x0016A6EC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringFreezingAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringFreezingAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringFreezingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600436F RID: 17263 RVA: 0x0016C537 File Offset: 0x0016A737
		// Note: this type is marked as 'beforefieldinit'.
		static StringFreezingAttribute()
		{
			Il2CppClassPointerStore<StringFreezingAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "StringFreezingAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringFreezingAttribute>.NativeClassPtr);
			StringFreezingAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringFreezingAttribute>.NativeClassPtr, 100672249);
		}

		// Token: 0x06004370 RID: 17264 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public StringFreezingAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003860 RID: 14432
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
