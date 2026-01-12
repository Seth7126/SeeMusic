using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000538 RID: 1336
	public sealed class InAttribute : Attribute
	{
		// Token: 0x06004198 RID: 16792 RVA: 0x00163F70 File Offset: 0x00162170
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x00163FBB File Offset: 0x001621BB
		// Note: this type is marked as 'beforefieldinit'.
		static InAttribute()
		{
			Il2CppClassPointerStore<InAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "InAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InAttribute>.NativeClassPtr);
			InAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InAttribute>.NativeClassPtr, 100672040);
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public InAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003730 RID: 14128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
