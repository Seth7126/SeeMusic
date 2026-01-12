using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000565 RID: 1381
	public sealed class CallerFilePathAttribute : Attribute
	{
		// Token: 0x060042EA RID: 17130 RVA: 0x0016A4A0 File Offset: 0x001686A0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallerFilePathAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallerFilePathAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallerFilePathAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042EB RID: 17131 RVA: 0x0016A4EB File Offset: 0x001686EB
		// Note: this type is marked as 'beforefieldinit'.
		static CallerFilePathAttribute()
		{
			Il2CppClassPointerStore<CallerFilePathAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "CallerFilePathAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallerFilePathAttribute>.NativeClassPtr);
			CallerFilePathAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallerFilePathAttribute>.NativeClassPtr, 100672200);
		}

		// Token: 0x060042EC RID: 17132 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CallerFilePathAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003822 RID: 14370
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
