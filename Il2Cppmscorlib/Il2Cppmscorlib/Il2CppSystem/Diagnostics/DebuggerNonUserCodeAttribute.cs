using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x020006A2 RID: 1698
	[Serializable]
	public sealed class DebuggerNonUserCodeAttribute : Attribute
	{
		// Token: 0x060052C7 RID: 21191 RVA: 0x001BF058 File Offset: 0x001BD258
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebuggerNonUserCodeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebuggerNonUserCodeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebuggerNonUserCodeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x001BF0A3 File Offset: 0x001BD2A3
		// Note: this type is marked as 'beforefieldinit'.
		static DebuggerNonUserCodeAttribute()
		{
			Il2CppClassPointerStore<DebuggerNonUserCodeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics", "DebuggerNonUserCodeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebuggerNonUserCodeAttribute>.NativeClassPtr);
			DebuggerNonUserCodeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebuggerNonUserCodeAttribute>.NativeClassPtr, 100674307);
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public DebuggerNonUserCodeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04004602 RID: 17922
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
