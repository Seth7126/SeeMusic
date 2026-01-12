using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000576 RID: 1398
	public sealed class IntrinsicAttribute : Attribute
	{
		// Token: 0x06004348 RID: 17224 RVA: 0x0016BC40 File Offset: 0x00169E40
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntrinsicAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntrinsicAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x0016BC8B File Offset: 0x00169E8B
		// Note: this type is marked as 'beforefieldinit'.
		static IntrinsicAttribute()
		{
			Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "IntrinsicAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr);
			IntrinsicAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr, 100672235);
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public IntrinsicAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400384F RID: 14415
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
