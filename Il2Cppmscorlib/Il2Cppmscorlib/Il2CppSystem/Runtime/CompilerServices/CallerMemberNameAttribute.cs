using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000566 RID: 1382
	public sealed class CallerMemberNameAttribute : Attribute
	{
		// Token: 0x060042ED RID: 17133 RVA: 0x0016A524 File Offset: 0x00168724
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallerMemberNameAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallerMemberNameAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallerMemberNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042EE RID: 17134 RVA: 0x0016A56F File Offset: 0x0016876F
		// Note: this type is marked as 'beforefieldinit'.
		static CallerMemberNameAttribute()
		{
			Il2CppClassPointerStore<CallerMemberNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "CallerMemberNameAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallerMemberNameAttribute>.NativeClassPtr);
			CallerMemberNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallerMemberNameAttribute>.NativeClassPtr, 100672201);
		}

		// Token: 0x060042EF RID: 17135 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CallerMemberNameAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003823 RID: 14371
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
