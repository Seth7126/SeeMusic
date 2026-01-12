using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Parse.Common.Internal
{
	// Token: 0x02000105 RID: 261
	public class LinkerSafeAttribute : Attribute
	{
		// Token: 0x060009BE RID: 2494 RVA: 0x00033758 File Offset: 0x00031958
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LinkerSafeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LinkerSafeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LinkerSafeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x000337A3 File Offset: 0x000319A3
		// Note: this type is marked as 'beforefieldinit'.
		static LinkerSafeAttribute()
		{
			Il2CppClassPointerStore<LinkerSafeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Common.Internal", "LinkerSafeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LinkerSafeAttribute>.NativeClassPtr);
			LinkerSafeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LinkerSafeAttribute>.NativeClassPtr, 100664467);
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x000047B0 File Offset: 0x000029B0
		public LinkerSafeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
