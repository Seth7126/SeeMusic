using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Timeline
{
	// Token: 0x0200003F RID: 63
	public class HideInMenuAttribute : Attribute
	{
		// Token: 0x060003A4 RID: 932 RVA: 0x00014438 File Offset: 0x00012638
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HideInMenuAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HideInMenuAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HideInMenuAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00014483 File Offset: 0x00012683
		// Note: this type is marked as 'beforefieldinit'.
		static HideInMenuAttribute()
		{
			Il2CppClassPointerStore<HideInMenuAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Timeline.dll", "UnityEngine.Timeline", "HideInMenuAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HideInMenuAttribute>.NativeClassPtr);
			HideInMenuAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HideInMenuAttribute>.NativeClassPtr, 100663803);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000F988 File Offset: 0x0000DB88
		public HideInMenuAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
