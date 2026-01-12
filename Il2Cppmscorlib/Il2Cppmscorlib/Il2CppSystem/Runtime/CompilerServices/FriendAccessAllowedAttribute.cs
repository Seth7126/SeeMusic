using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x020005A6 RID: 1446
	public sealed class FriendAccessAllowedAttribute : Attribute
	{
		// Token: 0x0600447E RID: 17534 RVA: 0x00170FB0 File Offset: 0x0016F1B0
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FriendAccessAllowedAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FriendAccessAllowedAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FriendAccessAllowedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600447F RID: 17535 RVA: 0x00170FFB File Offset: 0x0016F1FB
		// Note: this type is marked as 'beforefieldinit'.
		static FriendAccessAllowedAttribute()
		{
			Il2CppClassPointerStore<FriendAccessAllowedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "FriendAccessAllowedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FriendAccessAllowedAttribute>.NativeClassPtr);
			FriendAccessAllowedAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FriendAccessAllowedAttribute>.NativeClassPtr, 100672357);
		}

		// Token: 0x06004480 RID: 17536 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public FriendAccessAllowedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003900 RID: 14592
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
