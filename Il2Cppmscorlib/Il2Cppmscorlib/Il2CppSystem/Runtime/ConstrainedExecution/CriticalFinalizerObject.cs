using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.ConstrainedExecution
{
	// Token: 0x0200055E RID: 1374
	public class CriticalFinalizerObject : Object
	{
		// Token: 0x060042C1 RID: 17089 RVA: 0x00169950 File Offset: 0x00167B50
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CriticalFinalizerObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CriticalFinalizerObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CriticalFinalizerObject.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042C2 RID: 17090 RVA: 0x0016999C File Offset: 0x00167B9C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 937225, RefRangeEnd = 937239, XrefRangeStart = 937225, XrefRangeEnd = 937239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CriticalFinalizerObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060042C3 RID: 17091 RVA: 0x001699EC File Offset: 0x00167BEC
		// Note: this type is marked as 'beforefieldinit'.
		static CriticalFinalizerObject()
		{
			Il2CppClassPointerStore<CriticalFinalizerObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.ConstrainedExecution", "CriticalFinalizerObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CriticalFinalizerObject>.NativeClassPtr);
			CriticalFinalizerObject.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CriticalFinalizerObject>.NativeClassPtr, 100672189);
			CriticalFinalizerObject.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CriticalFinalizerObject>.NativeClassPtr, 100672190);
		}

		// Token: 0x060042C4 RID: 17092 RVA: 0x0000215C File Offset: 0x0000035C
		public CriticalFinalizerObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400380D RID: 14349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400380E RID: 14350
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;
	}
}
