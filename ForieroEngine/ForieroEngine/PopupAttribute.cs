using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class PopupAttribute : PropertyAttribute
{
	// Token: 0x060001E7 RID: 487 RVA: 0x00009DD0 File Offset: 0x00007FD0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe PopupAttribute(Il2CppReferenceArray<global::Il2CppSystem.Object> list = null)
	{
		if (list == null)
		{
			list = new Il2CppReferenceArray<global::Il2CppSystem.Object>(0L);
		}
		this..ctor(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PopupAttribute>.NativeClassPtr));
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PopupAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x00009E47 File Offset: 0x00008047
	public PopupAttribute(params global::Il2CppSystem.Object[] list)
		: this(new Il2CppReferenceArray<global::Il2CppSystem.Object>(list))
	{
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x00009E58 File Offset: 0x00008058
	// Note: this type is marked as 'beforefieldinit'.
	static PopupAttribute()
	{
		Il2CppClassPointerStore<PopupAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "PopupAttribute");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PopupAttribute>.NativeClassPtr);
		PopupAttribute.NativeFieldInfoPtr_list = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PopupAttribute>.NativeClassPtr, "list");
		PopupAttribute.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PopupAttribute>.NativeClassPtr, 100663475);
	}

	// Token: 0x060001EA RID: 490 RVA: 0x00009324 File Offset: 0x00007524
	public PopupAttribute(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x060001EB RID: 491 RVA: 0x00009EB0 File Offset: 0x000080B0
	// (set) Token: 0x060001EC RID: 492 RVA: 0x00009EE4 File Offset: 0x000080E4
	public unsafe Il2CppReferenceArray<global::Il2CppSystem.Object> list
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupAttribute.NativeFieldInfoPtr_list);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<global::Il2CppSystem.Object>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PopupAttribute.NativeFieldInfoPtr_list), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x0400014A RID: 330
	private static readonly IntPtr NativeFieldInfoPtr_list;

	// Token: 0x0400014B RID: 331
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Object_0;
}
