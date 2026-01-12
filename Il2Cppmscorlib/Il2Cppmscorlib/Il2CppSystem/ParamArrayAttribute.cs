using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000136 RID: 310
	public sealed class ParamArrayAttribute : Attribute
	{
		// Token: 0x06000FB0 RID: 4016 RVA: 0x0005F138 File Offset: 0x0005D338
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParamArrayAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParamArrayAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParamArrayAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0005F183 File Offset: 0x0005D383
		// Note: this type is marked as 'beforefieldinit'.
		static ParamArrayAttribute()
		{
			Il2CppClassPointerStore<ParamArrayAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ParamArrayAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParamArrayAttribute>.NativeClassPtr);
			ParamArrayAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParamArrayAttribute>.NativeClassPtr, 100665723);
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public ParamArrayAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
