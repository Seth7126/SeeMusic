using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000004 RID: 4
	public sealed class __Il2CppComDelegate : __Il2CppComObject
	{
		// Token: 0x06000007 RID: 7 RVA: 0x0000217C File Offset: 0x0000037C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1186308, RefRangeEnd = 1186309, XrefRangeStart = 1186308, XrefRangeEnd = 1186309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(__Il2CppComDelegate.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x000021BE File Offset: 0x000003BE
		// Note: this type is marked as 'beforefieldinit'.
		static __Il2CppComDelegate()
		{
			Il2CppClassPointerStore<__Il2CppComDelegate>.NativeClassPtr = IL2CPP.GetIl2CppClass("__Generated.dll", "System", "__Il2CppComDelegate");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<__Il2CppComDelegate>.NativeClassPtr);
			__Il2CppComDelegate.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<__Il2CppComDelegate>.NativeClassPtr, 100663299);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021F7 File Offset: 0x000003F7
		public __Il2CppComDelegate(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
