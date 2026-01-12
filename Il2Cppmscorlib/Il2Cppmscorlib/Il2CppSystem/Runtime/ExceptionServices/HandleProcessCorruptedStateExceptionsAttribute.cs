using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.ExceptionServices
{
	// Token: 0x02000558 RID: 1368
	public sealed class HandleProcessCorruptedStateExceptionsAttribute : Attribute
	{
		// Token: 0x060042A8 RID: 17064 RVA: 0x00169348 File Offset: 0x00167548
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HandleProcessCorruptedStateExceptionsAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HandleProcessCorruptedStateExceptionsAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HandleProcessCorruptedStateExceptionsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x00169393 File Offset: 0x00167593
		// Note: this type is marked as 'beforefieldinit'.
		static HandleProcessCorruptedStateExceptionsAttribute()
		{
			Il2CppClassPointerStore<HandleProcessCorruptedStateExceptionsAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ExceptionServices", "HandleProcessCorruptedStateExceptionsAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HandleProcessCorruptedStateExceptionsAttribute>.NativeClassPtr);
			HandleProcessCorruptedStateExceptionsAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HandleProcessCorruptedStateExceptionsAttribute>.NativeClassPtr, 100672180);
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public HandleProcessCorruptedStateExceptionsAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040037F7 RID: 14327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
