using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A0 RID: 1696
	[Serializable]
	public sealed class DebuggerStepThroughAttribute : Attribute
	{
		// Token: 0x060052C1 RID: 21185 RVA: 0x001BEF50 File Offset: 0x001BD150
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerStepThroughAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerStepThroughAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerStepThroughAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052C2 RID: 21186 RVA: 0x001BEF9B File Offset: 0x001BD19B
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerStepThroughAttribute()
		{
			Il2CppClassPointerStore<DebuggerStepThroughAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerStepThroughAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerStepThroughAttribute>.NativeClassPtr);
			DebuggerStepThroughAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerStepThroughAttribute>.NativeClassPtr, 100674305);
		}

		// Token: 0x060052C3 RID: 21187 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerStepThroughAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004600 RID: 17920
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
