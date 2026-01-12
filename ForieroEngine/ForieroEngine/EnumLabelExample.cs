using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000031 RID: 49
public class EnumLabelExample : MonoBehaviour
{
	// Token: 0x06000248 RID: 584 RVA: 0x0000B3A0 File Offset: 0x000095A0
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumLabelExample()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumLabelExample>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumLabelExample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000249 RID: 585 RVA: 0x0000B3EC File Offset: 0x000095EC
	// Note: this type is marked as 'beforefieldinit'.
	static EnumLabelExample()
	{
		Il2CppClassPointerStore<EnumLabelExample>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EnumLabelExample");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumLabelExample>.NativeClassPtr);
		EnumLabelExample.NativeFieldInfoPtr_test = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumLabelExample>.NativeClassPtr, "test");
		EnumLabelExample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumLabelExample>.NativeClassPtr, 100663501);
	}

	// Token: 0x0600024A RID: 586 RVA: 0x00002C74 File Offset: 0x00000E74
	public EnumLabelExample(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x0600024B RID: 587 RVA: 0x0000B444 File Offset: 0x00009644
	// (set) Token: 0x0600024C RID: 588 RVA: 0x0000B46C File Offset: 0x0000966C
	public unsafe EnumLabelExample.Example test
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumLabelExample.NativeFieldInfoPtr_test);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumLabelExample.NativeFieldInfoPtr_test)) = value;
		}
	}

	// Token: 0x04000176 RID: 374
	private static readonly IntPtr NativeFieldInfoPtr_test;

	// Token: 0x04000177 RID: 375
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x02000032 RID: 50
	public enum Example
	{
		// Token: 0x04000179 RID: 377
		EnumValue0,
		// Token: 0x0400017A RID: 378
		EnumValue1
	}
}
