using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001D4 RID: 468
	[Serializable]
	public class ContextBoundObject : MarshalByRefObject
	{
		// Token: 0x06001652 RID: 5714 RVA: 0x000894BC File Offset: 0x000876BC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextBoundObject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextBoundObject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextBoundObject.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00089507 File Offset: 0x00087707
		// Note: this type is marked as 'beforefieldinit'.
		static ContextBoundObject()
		{
			Il2CppClassPointerStore<ContextBoundObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ContextBoundObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextBoundObject>.NativeClassPtr);
			ContextBoundObject.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextBoundObject>.NativeClassPtr, 100666827);
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public ContextBoundObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400147E RID: 5246
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
