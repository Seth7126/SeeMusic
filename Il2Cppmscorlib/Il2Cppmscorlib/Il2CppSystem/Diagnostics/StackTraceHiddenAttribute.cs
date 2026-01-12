using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x0200069F RID: 1695
	public sealed class StackTraceHiddenAttribute : Attribute
	{
		// Token: 0x060052BE RID: 21182 RVA: 0x001BEECC File Offset: 0x001BD0CC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackTraceHiddenAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackTraceHiddenAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackTraceHiddenAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052BF RID: 21183 RVA: 0x001BEF17 File Offset: 0x001BD117
		// Note: this type is marked as 'beforefieldinit'.
		static StackTraceHiddenAttribute()
		{
			Il2CppClassPointerStore<StackTraceHiddenAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "StackTraceHiddenAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackTraceHiddenAttribute>.NativeClassPtr);
			StackTraceHiddenAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackTraceHiddenAttribute>.NativeClassPtr, 100674304);
		}

		// Token: 0x060052C0 RID: 21184 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public StackTraceHiddenAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040045FF RID: 17919
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
