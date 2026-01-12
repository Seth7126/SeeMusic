using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Net
{
	// Token: 0x0200019A RID: 410
	public class InternalException : SystemException
	{
		// Token: 0x060017C2 RID: 6082 RVA: 0x0007AA94 File Offset: 0x00078C94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 591823, RefRangeEnd = 591824, XrefRangeStart = 591796, XrefRangeEnd = 591823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalException()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalException>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalException.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0007AADF File Offset: 0x00078CDF
		// Note: this type is marked as 'beforefieldinit'.
		static InternalException()
		{
			Il2CppClassPointerStore<InternalException>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "InternalException");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalException>.NativeClassPtr);
			InternalException.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalException>.NativeClassPtr, 100666367);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0005E654 File Offset: 0x0005C854
		public InternalException(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013BE RID: 5054
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
