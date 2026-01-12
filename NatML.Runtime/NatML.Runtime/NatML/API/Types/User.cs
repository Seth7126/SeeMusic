using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace NatML.API.Types
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public sealed class User : Profile
	{
		// Token: 0x060003AB RID: 939 RVA: 0x00012428 File Offset: 0x00010628
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe User()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<User>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(User.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00012473 File Offset: 0x00010673
		// Note: this type is marked as 'beforefieldinit'.
		static User()
		{
			Il2CppClassPointerStore<User>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "User");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<User>.NativeClassPtr);
			User.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<User>.NativeClassPtr, 100663623);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x000124AC File Offset: 0x000106AC
		public User(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
