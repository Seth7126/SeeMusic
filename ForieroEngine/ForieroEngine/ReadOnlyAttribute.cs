using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class ReadOnlyAttribute : PropertyAttribute
{
	// Token: 0x0600020F RID: 527 RVA: 0x0000A820 File Offset: 0x00008A20
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 606438, RefRangeEnd = 606439, XrefRangeStart = 606438, XrefRangeEnd = 606439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ReadOnlyAttribute()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReadOnlyAttribute>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReadOnlyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000210 RID: 528 RVA: 0x0000A86B File Offset: 0x00008A6B
	// Note: this type is marked as 'beforefieldinit'.
	static ReadOnlyAttribute()
	{
		Il2CppClassPointerStore<ReadOnlyAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ReadOnlyAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReadOnlyAttribute>.NativeClassPtr);
		ReadOnlyAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReadOnlyAttribute>.NativeClassPtr, 100663490);
	}

	// Token: 0x06000211 RID: 529 RVA: 0x00009324 File Offset: 0x00007524
	public ReadOnlyAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x0400015D RID: 349
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
