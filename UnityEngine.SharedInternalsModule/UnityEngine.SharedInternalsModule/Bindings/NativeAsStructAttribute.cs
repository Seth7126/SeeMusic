using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Bindings
{
	// Token: 0x02000011 RID: 17
	public class NativeAsStructAttribute : Attribute
	{
		// Token: 0x06000074 RID: 116 RVA: 0x000039D8 File Offset: 0x00001BD8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativeAsStructAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativeAsStructAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativeAsStructAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003A23 File Offset: 0x00001C23
		// Note: this type is marked as 'beforefieldinit'.
		static NativeAsStructAttribute()
		{
			Il2CppClassPointerStore<NativeAsStructAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.SharedInternalsModule.dll", "UnityEngine.Bindings", "NativeAsStructAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativeAsStructAttribute>.NativeClassPtr);
			NativeAsStructAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativeAsStructAttribute>.NativeClassPtr, 100663333);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002160 File Offset: 0x00000360
		public NativeAsStructAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
