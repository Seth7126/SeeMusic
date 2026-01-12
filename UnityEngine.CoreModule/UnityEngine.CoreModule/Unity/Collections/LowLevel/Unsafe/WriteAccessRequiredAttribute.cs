using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Unity.Collections.LowLevel.Unsafe
{
	// Token: 0x02000088 RID: 136
	public class WriteAccessRequiredAttribute : Attribute
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000A2CC File Offset: 0x000084CC
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WriteAccessRequiredAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WriteAccessRequiredAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WriteAccessRequiredAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000A317 File Offset: 0x00008517
		// Note: this type is marked as 'beforefieldinit'.
		static WriteAccessRequiredAttribute()
		{
			Il2CppClassPointerStore<WriteAccessRequiredAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "Unity.Collections.LowLevel.Unsafe", "WriteAccessRequiredAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WriteAccessRequiredAttribute>.NativeClassPtr);
			WriteAccessRequiredAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WriteAccessRequiredAttribute>.NativeClassPtr, 100663467);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000020D4 File Offset: 0x000002D4
		public WriteAccessRequiredAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
