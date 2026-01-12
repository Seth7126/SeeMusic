using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace JetBrains.Annotations
{
	// Token: 0x020000C4 RID: 196
	public sealed class PureAttribute : Attribute
	{
		// Token: 0x06000356 RID: 854 RVA: 0x0000C75C File Offset: 0x0000A95C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PureAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PureAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PureAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000C7A7 File Offset: 0x0000A9A7
		// Note: this type is marked as 'beforefieldinit'.
		static PureAttribute()
		{
			Il2CppClassPointerStore<PureAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "JetBrains.Annotations", "PureAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PureAttribute>.NativeClassPtr);
			PureAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PureAttribute>.NativeClassPtr, 100663506);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x000020D4 File Offset: 0x000002D4
		public PureAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
