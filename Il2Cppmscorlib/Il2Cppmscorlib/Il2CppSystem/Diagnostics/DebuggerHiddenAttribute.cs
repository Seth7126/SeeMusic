using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A1 RID: 1697
	[Serializable]
	public sealed class DebuggerHiddenAttribute : Attribute
	{
		// Token: 0x060052C4 RID: 21188 RVA: 0x001BEFD4 File Offset: 0x001BD1D4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerHiddenAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerHiddenAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerHiddenAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052C5 RID: 21189 RVA: 0x001BF01F File Offset: 0x001BD21F
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerHiddenAttribute()
		{
			Il2CppClassPointerStore<DebuggerHiddenAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerHiddenAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerHiddenAttribute>.NativeClassPtr);
			DebuggerHiddenAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerHiddenAttribute>.NativeClassPtr, 100674306);
		}

		// Token: 0x060052C6 RID: 21190 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerHiddenAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004601 RID: 17921
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
