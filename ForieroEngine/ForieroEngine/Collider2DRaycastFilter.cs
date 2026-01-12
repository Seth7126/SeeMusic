using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;

// Token: 0x02000041 RID: 65
public class Collider2DRaycastFilter : MonoBehaviour
{
	// Token: 0x060002E9 RID: 745 RVA: 0x0000DB58 File Offset: 0x0000BD58
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115852, XrefRangeEnd = 1115860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Awake()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2DRaycastFilter.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0000DB9C File Offset: 0x0000BD9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115860, XrefRangeEnd = 1115865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual bool IsRaycastLocationValid(Vector2 screenPos, Camera eventCamera)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref screenPos;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventCamera);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2DRaycastFilter.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060002EB RID: 747 RVA: 0x0000DC18 File Offset: 0x0000BE18
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115865, XrefRangeEnd = 1115871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void OnPointerClick(PointerEventData eventData)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2DRaycastFilter.NativeMethodInfoPtr_OnPointerClick_Public_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x0000DC74 File Offset: 0x0000BE74
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe Collider2DRaycastFilter()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Collider2DRaycastFilter.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
	// Note: this type is marked as 'beforefieldinit'.
	static Collider2DRaycastFilter()
	{
		Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "Collider2DRaycastFilter");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr);
		Collider2DRaycastFilter.NativeFieldInfoPtr__c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, "_c");
		Collider2DRaycastFilter.NativeFieldInfoPtr__rt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, "_rt");
		Collider2DRaycastFilter.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, 100663565);
		Collider2DRaycastFilter.NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, 100663566);
		Collider2DRaycastFilter.NativeMethodInfoPtr_OnPointerClick_Public_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, 100663567);
		Collider2DRaycastFilter.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Collider2DRaycastFilter>.NativeClassPtr, 100663568);
	}

	// Token: 0x060002EE RID: 750 RVA: 0x00002C74 File Offset: 0x00000E74
	public Collider2DRaycastFilter(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060002EF RID: 751 RVA: 0x0000DD68 File Offset: 0x0000BF68
	// (set) Token: 0x060002F0 RID: 752 RVA: 0x0000DD9C File Offset: 0x0000BF9C
	public unsafe Collider2D _c
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collider2DRaycastFilter.NativeFieldInfoPtr__c);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collider2DRaycastFilter.NativeFieldInfoPtr__c), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
	// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000DDF8 File Offset: 0x0000BFF8
	public unsafe RectTransform _rt
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collider2DRaycastFilter.NativeFieldInfoPtr__rt);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Collider2DRaycastFilter.NativeFieldInfoPtr__rt), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x040001EA RID: 490
	private static readonly IntPtr NativeFieldInfoPtr__c;

	// Token: 0x040001EB RID: 491
	private static readonly IntPtr NativeFieldInfoPtr__rt;

	// Token: 0x040001EC RID: 492
	private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

	// Token: 0x040001ED RID: 493
	private static readonly IntPtr NativeMethodInfoPtr_IsRaycastLocationValid_Public_Virtual_Final_New_Boolean_Vector2_Camera_0;

	// Token: 0x040001EE RID: 494
	private static readonly IntPtr NativeMethodInfoPtr_OnPointerClick_Public_Virtual_Final_New_Void_PointerEventData_0;

	// Token: 0x040001EF RID: 495
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
