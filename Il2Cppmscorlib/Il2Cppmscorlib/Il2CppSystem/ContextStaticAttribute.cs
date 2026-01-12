using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001D5 RID: 469
	[Serializable]
	public class ContextStaticAttribute : Attribute
	{
		// Token: 0x06001655 RID: 5717 RVA: 0x00089540 File Offset: 0x00087740
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextStaticAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextStaticAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextStaticAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0008958B File Offset: 0x0008778B
		// Note: this type is marked as 'beforefieldinit'.
		static ContextStaticAttribute()
		{
			Il2CppClassPointerStore<ContextStaticAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ContextStaticAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextStaticAttribute>.NativeClassPtr);
			ContextStaticAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextStaticAttribute>.NativeClassPtr, 100666828);
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ContextStaticAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400147F RID: 5247
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
