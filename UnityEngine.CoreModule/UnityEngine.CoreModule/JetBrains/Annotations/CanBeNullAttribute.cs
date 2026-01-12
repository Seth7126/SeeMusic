using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace JetBrains.Annotations
{
	// Token: 0x020000C2 RID: 194
	public sealed class CanBeNullAttribute : Attribute
	{
		// Token: 0x06000350 RID: 848 RVA: 0x0000C654 File Offset: 0x0000A854
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CanBeNullAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CanBeNullAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CanBeNullAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0000C69F File Offset: 0x0000A89F
		// Note: this type is marked as 'beforefieldinit'.
		static CanBeNullAttribute()
		{
			Il2CppClassPointerStore<CanBeNullAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "JetBrains.Annotations", "CanBeNullAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CanBeNullAttribute>.NativeClassPtr);
			CanBeNullAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CanBeNullAttribute>.NativeClassPtr, 100663504);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000020D4 File Offset: 0x000002D4
		public CanBeNullAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
