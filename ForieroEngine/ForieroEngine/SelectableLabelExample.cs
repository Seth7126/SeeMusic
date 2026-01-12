using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class SelectableLabelExample : MonoBehaviour
{
	// Token: 0x0600027D RID: 637 RVA: 0x0000BDD4 File Offset: 0x00009FD4
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SelectableLabelExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectableLabelExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectableLabelExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0000BE20 File Offset: 0x0000A020
	// Note: this type is marked as 'beforefieldinit'.
	static SelectableLabelExample()
	{
		Il2CppClassPointerStore<SelectableLabelExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SelectableLabelExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SelectableLabelExample>.NativeClassPtr);
		SelectableLabelExample.NativeFieldInfoPtr_test = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectableLabelExample>.NativeClassPtr, "test");
		SelectableLabelExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectableLabelExample>.NativeClassPtr, 100663510);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x00002C74 File Offset: 0x00000E74
	public SelectableLabelExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000280 RID: 640 RVA: 0x0000BE78 File Offset: 0x0000A078
	// (set) Token: 0x06000281 RID: 641 RVA: 0x0000BEA1 File Offset: 0x0000A0A1
	public unsafe string test
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectableLabelExample.NativeFieldInfoPtr_test);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectableLabelExample.NativeFieldInfoPtr_test), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000198 RID: 408
	private static readonly IntPtr NativeFieldInfoPtr_test;

	// Token: 0x04000199 RID: 409
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
