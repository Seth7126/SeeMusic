using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Reflection.Emit
{
	// Token: 0x02000652 RID: 1618
	[Serializable]
	public sealed class UnmanagedMarshal : Object
	{
		// Token: 0x06004BF8 RID: 19448 RVA: 0x0019C71C File Offset: 0x0019A91C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnmanagedMarshal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnmanagedMarshal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnmanagedMarshal.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004BF9 RID: 19449 RVA: 0x0019C767 File Offset: 0x0019A967
		// Note: this type is marked as 'beforefieldinit'.
		static UnmanagedMarshal()
		{
			Il2CppClassPointerStore<UnmanagedMarshal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection.Emit", "UnmanagedMarshal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnmanagedMarshal>.NativeClassPtr);
			UnmanagedMarshal.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnmanagedMarshal>.NativeClassPtr, 100673529);
		}

		// Token: 0x06004BFA RID: 19450 RVA: 0x0000215C File Offset: 0x0000035C
		public UnmanagedMarshal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003FC6 RID: 16326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
