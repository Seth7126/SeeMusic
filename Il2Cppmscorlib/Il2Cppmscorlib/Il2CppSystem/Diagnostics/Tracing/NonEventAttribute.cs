using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics.Tracing
{
	// Token: 0x020006B7 RID: 1719
	public sealed class NonEventAttribute : Attribute
	{
		// Token: 0x0600536E RID: 21358 RVA: 0x001C2250 File Offset: 0x001C0450
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NonEventAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonEventAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonEventAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600536F RID: 21359 RVA: 0x001C229B File Offset: 0x001C049B
		// Note: this type is marked as 'beforefieldinit'.
		static NonEventAttribute()
		{
			Il2CppClassPointerStore<NonEventAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics.Tracing", "NonEventAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonEventAttribute>.NativeClassPtr);
			NonEventAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonEventAttribute>.NativeClassPtr, 100674381);
		}

		// Token: 0x06005370 RID: 21360 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public NonEventAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040046A1 RID: 18081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
