using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200001F RID: 31
public class EnumMaskAttribute : PropertyAttribute
{
	// Token: 0x060001C5 RID: 453 RVA: 0x0000962C File Offset: 0x0000782C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumMaskAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumMaskAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumMaskAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x00009677 File Offset: 0x00007877
	// Note: this type is marked as 'beforefieldinit'.
	static EnumMaskAttribute()
	{
		Il2CppClassPointerStore<EnumMaskAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EnumMaskAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumMaskAttribute>.NativeClassPtr);
		EnumMaskAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumMaskAttribute>.NativeClassPtr, 100663468);
	}

	// Token: 0x060001C7 RID: 455 RVA: 0x00009324 File Offset: 0x00007524
	public EnumMaskAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400013A RID: 314
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
