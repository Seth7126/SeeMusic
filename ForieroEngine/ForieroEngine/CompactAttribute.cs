using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class CompactAttribute : PropertyAttribute
{
	// Token: 0x060001B4 RID: 436 RVA: 0x000092A0 File Offset: 0x000074A0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe CompactAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompactAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompactAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060001B5 RID: 437 RVA: 0x000092EB File Offset: 0x000074EB
	// Note: this type is marked as 'beforefieldinit'.
	static CompactAttribute()
	{
		Il2CppClassPointerStore<CompactAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "CompactAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompactAttribute>.NativeClassPtr);
		CompactAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompactAttribute>.NativeClassPtr, 100663463);
	}

	// Token: 0x060001B6 RID: 438 RVA: 0x00009324 File Offset: 0x00007524
	public CompactAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000133 RID: 307
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
