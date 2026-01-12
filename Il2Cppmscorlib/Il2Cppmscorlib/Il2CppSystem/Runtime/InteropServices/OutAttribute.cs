using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.InteropServices
{
	// Token: 0x02000539 RID: 1337
	public sealed class OutAttribute : Attribute
	{
		// Token: 0x0600419B RID: 16795 RVA: 0x00163FF4 File Offset: 0x001621F4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OutAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OutAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OutAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x0016403F File Offset: 0x0016223F
		// Note: this type is marked as 'beforefieldinit'.
		static OutAttribute()
		{
			Il2CppClassPointerStore<OutAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.InteropServices", "OutAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OutAttribute>.NativeClassPtr);
			OutAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OutAttribute>.NativeClassPtr, 100672041);
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public OutAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003731 RID: 14129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
