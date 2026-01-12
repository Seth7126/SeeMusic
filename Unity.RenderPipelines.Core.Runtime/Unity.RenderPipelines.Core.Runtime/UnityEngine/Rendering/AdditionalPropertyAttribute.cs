using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000090 RID: 144
	public class AdditionalPropertyAttribute : Attribute
	{
		// Token: 0x060007A4 RID: 1956 RVA: 0x00023EE8 File Offset: 0x000220E8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AdditionalPropertyAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AdditionalPropertyAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AdditionalPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00023F33 File Offset: 0x00022133
		// Note: this type is marked as 'beforefieldinit'.
		static AdditionalPropertyAttribute()
		{
			Il2CppClassPointerStore<AdditionalPropertyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "AdditionalPropertyAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AdditionalPropertyAttribute>.NativeClassPtr);
			AdditionalPropertyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AdditionalPropertyAttribute>.NativeClassPtr, 100664017);
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000020D4 File Offset: 0x000002D4
		public AdditionalPropertyAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
