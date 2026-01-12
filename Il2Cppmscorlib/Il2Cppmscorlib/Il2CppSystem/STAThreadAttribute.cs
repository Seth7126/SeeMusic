using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000154 RID: 340
	public sealed class STAThreadAttribute : Attribute
	{
		// Token: 0x06001127 RID: 4391 RVA: 0x000679F8 File Offset: 0x00065BF8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe STAThreadAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<STAThreadAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(STAThreadAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x00067A43 File Offset: 0x00065C43
		// Note: this type is marked as 'beforefieldinit'.
		static STAThreadAttribute()
		{
			Il2CppClassPointerStore<STAThreadAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "STAThreadAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<STAThreadAttribute>.NativeClassPtr);
			STAThreadAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<STAThreadAttribute>.NativeClassPtr, 100665958);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public STAThreadAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F9A RID: 3994
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
