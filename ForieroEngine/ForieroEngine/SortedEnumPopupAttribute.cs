using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200002D RID: 45
public class SortedEnumPopupAttribute : PropertyAttribute
{
	// Token: 0x06000228 RID: 552 RVA: 0x0000AD8C File Offset: 0x00008F8C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SortedEnumPopupAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortedEnumPopupAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortedEnumPopupAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000ADD7 File Offset: 0x00008FD7
	// Note: this type is marked as 'beforefieldinit'.
	static SortedEnumPopupAttribute()
	{
		Il2CppClassPointerStore<SortedEnumPopupAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SortedEnumPopupAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortedEnumPopupAttribute>.NativeClassPtr);
		SortedEnumPopupAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortedEnumPopupAttribute>.NativeClassPtr, 100663497);
	}

	// Token: 0x0600022A RID: 554 RVA: 0x00009324 File Offset: 0x00007524
	public SortedEnumPopupAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000168 RID: 360
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
