using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class DisableAttribute : PropertyAttribute
{
	// Token: 0x060001B7 RID: 439 RVA: 0x00009330 File Offset: 0x00007530
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe DisableAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisableAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001B8 RID: 440 RVA: 0x0000937B File Offset: 0x0000757B
	// Note: this type is marked as 'beforefieldinit'.
	static DisableAttribute()
	{
		Il2CppClassPointerStore<DisableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "DisableAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisableAttribute>.NativeClassPtr);
		DisableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisableAttribute>.NativeClassPtr, 100663464);
	}

	// Token: 0x060001B9 RID: 441 RVA: 0x00009324 File Offset: 0x00007524
	public DisableAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000134 RID: 308
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
