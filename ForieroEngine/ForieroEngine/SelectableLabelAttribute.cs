using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class SelectableLabelAttribute : PropertyAttribute
{
	// Token: 0x06000223 RID: 547 RVA: 0x0000AC80 File Offset: 0x00008E80
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SelectableLabelAttribute(string text)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SelectableLabelAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SelectableLabelAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000224 RID: 548 RVA: 0x0000ACE4 File Offset: 0x00008EE4
	// Note: this type is marked as 'beforefieldinit'.
	static SelectableLabelAttribute()
	{
		Il2CppClassPointerStore<SelectableLabelAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SelectableLabelAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SelectableLabelAttribute>.NativeClassPtr);
		SelectableLabelAttribute.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SelectableLabelAttribute>.NativeClassPtr, "text");
		SelectableLabelAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SelectableLabelAttribute>.NativeClassPtr, 100663496);
	}

	// Token: 0x06000225 RID: 549 RVA: 0x00009324 File Offset: 0x00007524
	public SelectableLabelAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000226 RID: 550 RVA: 0x0000AD3C File Offset: 0x00008F3C
	// (set) Token: 0x06000227 RID: 551 RVA: 0x0000AD65 File Offset: 0x00008F65
	public unsafe string text
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectableLabelAttribute.NativeFieldInfoPtr_text);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SelectableLabelAttribute.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x04000166 RID: 358
	private static readonly IntPtr NativeFieldInfoPtr_text;

	// Token: 0x04000167 RID: 359
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
}
