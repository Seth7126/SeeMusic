using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200001D RID: 29
	public sealed class HighlightNullAttribute : PropertyAttribute
	{
		// Token: 0x060001BA RID: 442 RVA: 0x00008878 File Offset: 0x00006A78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HighlightNullAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HighlightNullAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HighlightNullAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000088C3 File Offset: 0x00006AC3
		// Note: this type is marked as 'beforefieldinit'.
		static HighlightNullAttribute()
		{
			Il2CppClassPointerStore<HighlightNullAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "HighlightNullAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HighlightNullAttribute>.NativeClassPtr);
			HighlightNullAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HighlightNullAttribute>.NativeClassPtr, 100663435);
		}

		// Token: 0x060001BC RID: 444 RVA: 0x000088FC File Offset: 0x00006AFC
		public HighlightNullAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
