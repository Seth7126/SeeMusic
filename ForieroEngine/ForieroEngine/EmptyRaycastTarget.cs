using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.UI;

// Token: 0x02000042 RID: 66
public class EmptyRaycastTarget : Graphic
{
	// Token: 0x060002F3 RID: 755 RVA: 0x0000DE20 File Offset: 0x0000C020
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetMaterialDirty()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EmptyRaycastTarget.NativeMethodInfoPtr_SetMaterialDirty_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0000DE70 File Offset: 0x0000C070
	[CallerCount(14744)]
	[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void SetVerticesDirty()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EmptyRaycastTarget.NativeMethodInfoPtr_SetVerticesDirty_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000DEC0 File Offset: 0x0000C0C0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115871, XrefRangeEnd = 1115873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe override void OnPopulateMesh(VertexHelper vh)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(vh);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EmptyRaycastTarget.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0000DF24 File Offset: 0x0000C124
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115873, XrefRangeEnd = 1115877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe EmptyRaycastTarget()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EmptyRaycastTarget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0000DF70 File Offset: 0x0000C170
	// Note: this type is marked as 'beforefieldinit'.
	static EmptyRaycastTarget()
	{
		Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "EmptyRaycastTarget");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr);
		EmptyRaycastTarget.NativeMethodInfoPtr_SetMaterialDirty_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr, 100663569);
		EmptyRaycastTarget.NativeMethodInfoPtr_SetVerticesDirty_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr, 100663570);
		EmptyRaycastTarget.NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr, 100663571);
		EmptyRaycastTarget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EmptyRaycastTarget>.NativeClassPtr, 100663572);
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
	public EmptyRaycastTarget(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x040001F0 RID: 496
	private static readonly IntPtr NativeMethodInfoPtr_SetMaterialDirty_Public_Virtual_Void_0;

	// Token: 0x040001F1 RID: 497
	private static readonly IntPtr NativeMethodInfoPtr_SetVerticesDirty_Public_Virtual_Void_0;

	// Token: 0x040001F2 RID: 498
	private static readonly IntPtr NativeMethodInfoPtr_OnPopulateMesh_Protected_Virtual_Void_VertexHelper_0;

	// Token: 0x040001F3 RID: 499
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
