using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200001E RID: 30
public class EnumLabelAttribute : PropertyAttribute
{
	// Token: 0x060001C0 RID: 448 RVA: 0x00009520 File Offset: 0x00007720
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EnumLabelAttribute(string label)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumLabelAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(label);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumLabelAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x00009584 File Offset: 0x00007784
	// Note: this type is marked as 'beforefieldinit'.
	static EnumLabelAttribute()
	{
		Il2CppClassPointerStore<EnumLabelAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EnumLabelAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumLabelAttribute>.NativeClassPtr);
		EnumLabelAttribute.NativeFieldInfoPtr_label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnumLabelAttribute>.NativeClassPtr, "label");
		EnumLabelAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumLabelAttribute>.NativeClassPtr, 100663467);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x00009324 File Offset: 0x00007524
	public EnumLabelAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x060001C3 RID: 451 RVA: 0x000095DC File Offset: 0x000077DC
	// (set) Token: 0x060001C4 RID: 452 RVA: 0x00009605 File Offset: 0x00007805
	public unsafe string label
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumLabelAttribute.NativeFieldInfoPtr_label);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnumLabelAttribute.NativeFieldInfoPtr_label), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000138 RID: 312
	private static readonly IntPtr NativeFieldInfoPtr_label;

	// Token: 0x04000139 RID: 313
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
}
