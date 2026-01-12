using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000012 RID: 18
	public sealed class IntrinsicAttribute : Attribute
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00008F9C File Offset: 0x0000719C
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

		// Token: 0x0600010F RID: 271 RVA: 0x00008FE7 File Offset: 0x000071E7
		// Note: this type is marked as 'beforefieldinit'.
		static IntrinsicAttribute()
		{
			Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Numerics.dll", "System.Runtime.CompilerServices", "IntrinsicAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr);
			IntrinsicAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntrinsicAttribute>.NativeClassPtr, 100663487);
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00009020 File Offset: 0x00007220
		public IntrinsicAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
