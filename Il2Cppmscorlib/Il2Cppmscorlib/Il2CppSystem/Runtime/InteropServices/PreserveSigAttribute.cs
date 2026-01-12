using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000537 RID: 1335
	public sealed class PreserveSigAttribute : Attribute
	{
		// Token: 0x06004195 RID: 16789 RVA: 0x00163EEC File Offset: 0x001620EC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PreserveSigAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PreserveSigAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PreserveSigAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004196 RID: 16790 RVA: 0x00163F37 File Offset: 0x00162137
		// Note: this type is marked as 'beforefieldinit'.
		static PreserveSigAttribute()
		{
			Il2CppClassPointerStore<PreserveSigAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "PreserveSigAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PreserveSigAttribute>.NativeClassPtr);
			PreserveSigAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PreserveSigAttribute>.NativeClassPtr, 100672039);
		}

		// Token: 0x06004197 RID: 16791 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public PreserveSigAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400372F RID: 14127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
