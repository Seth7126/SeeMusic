using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Versioning
{
	// Token: 0x020004AA RID: 1194
	public sealed class NonVersionableAttribute : Attribute
	{
		// Token: 0x06003A04 RID: 14852 RVA: 0x00140C34 File Offset: 0x0013EE34
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NonVersionableAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NonVersionableAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NonVersionableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x00140C7F File Offset: 0x0013EE7F
		// Note: this type is marked as 'beforefieldinit'.
		static NonVersionableAttribute()
		{
			Il2CppClassPointerStore<NonVersionableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Versioning", "NonVersionableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NonVersionableAttribute>.NativeClassPtr);
			NonVersionableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NonVersionableAttribute>.NativeClassPtr, 100671334);
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public NonVersionableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400317E RID: 12670
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
