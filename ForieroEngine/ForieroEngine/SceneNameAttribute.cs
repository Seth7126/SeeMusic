using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x0200002B RID: 43
public class SceneNameAttribute : PropertyAttribute
{
	// Token: 0x0600021C RID: 540 RVA: 0x0000AB1C File Offset: 0x00008D1C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115659, XrefRangeEnd = 1115660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe SceneNameAttribute(bool enableOnly = true)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref enableOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600021D RID: 541 RVA: 0x0000AB7C File Offset: 0x00008D7C
	// Note: this type is marked as 'beforefieldinit'.
	static SceneNameAttribute()
	{
		Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "SceneNameAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr);
		SceneNameAttribute.NativeFieldInfoPtr_selectedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr, "selectedValue");
		SceneNameAttribute.NativeFieldInfoPtr_enableOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr, "enableOnly");
		SceneNameAttribute.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneNameAttribute>.NativeClassPtr, 100663495);
	}

	// Token: 0x0600021E RID: 542 RVA: 0x00009324 File Offset: 0x00007524
	public SceneNameAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x0600021F RID: 543 RVA: 0x0000ABE8 File Offset: 0x00008DE8
	// (set) Token: 0x06000220 RID: 544 RVA: 0x0000AC10 File Offset: 0x00008E10
	public unsafe int selectedValue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameAttribute.NativeFieldInfoPtr_selectedValue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameAttribute.NativeFieldInfoPtr_selectedValue)) = value;
		}
	}

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x06000221 RID: 545 RVA: 0x0000AC34 File Offset: 0x00008E34
	// (set) Token: 0x06000222 RID: 546 RVA: 0x0000AC5C File Offset: 0x00008E5C
	public unsafe bool enableOnly
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameAttribute.NativeFieldInfoPtr_enableOnly);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneNameAttribute.NativeFieldInfoPtr_enableOnly)) = value;
		}
	}

	// Token: 0x04000163 RID: 355
	private static readonly IntPtr NativeFieldInfoPtr_selectedValue;

	// Token: 0x04000164 RID: 356
	private static readonly IntPtr NativeFieldInfoPtr_enableOnly;

	// Token: 0x04000165 RID: 357
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;
}
