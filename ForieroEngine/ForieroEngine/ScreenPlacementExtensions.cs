using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

// Token: 0x02000017 RID: 23
public static class ScreenPlacementExtensions : global::Il2CppSystem.Object
{
	// Token: 0x06000165 RID: 357 RVA: 0x00007BDC File Offset: 0x00005DDC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115128, XrefRangeEnd = 1115133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ScreenPlacement(this Transform target, TextAnchor aScreenPosition)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aScreenPosition;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000166 RID: 358 RVA: 0x00007C3C File Offset: 0x00005E3C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115133, XrefRangeEnd = 1115137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ScreenPlacement(this Transform target, TextAnchor aScreenPosition, Camera renderingCamera)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aScreenPosition;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderingCamera);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Camera_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000167 RID: 359 RVA: 0x00007CB4 File Offset: 0x00005EB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115137, XrefRangeEnd = 1115140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ScreenPlacement(this Transform target, TextAnchor aScreenPosition, Vector2 pixelsFromEdge)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aScreenPosition;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsFromEdge;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000168 RID: 360 RVA: 0x00007D24 File Offset: 0x00005F24
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1115140, XrefRangeEnd = 1115143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void ScreenPlacement(this Transform target, TextAnchor aScreenPosition, Vector2 pixelsFromEdge, Camera renderingCamera)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aScreenPosition;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsFromEdge;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderingCamera);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000169 RID: 361 RVA: 0x00007DAC File Offset: 0x00005FAC
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 1115176, RefRangeEnd = 1115181, XrefRangeStart = 1115143, XrefRangeEnd = 1115176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void DoScreenPlacement(this Transform target, TextAnchor aScreenPosition, Vector2 pixelsFromEdge, Camera renderingCamera)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aScreenPosition;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsFromEdge;
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderingCamera);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScreenPlacementExtensions.NativeMethodInfoPtr_DoScreenPlacement_Private_Static_Void_Transform_TextAnchor_Vector2_Camera_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600016A RID: 362 RVA: 0x00007E34 File Offset: 0x00006034
	// Note: this type is marked as 'beforefieldinit'.
	static ScreenPlacementExtensions()
	{
		Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "ScreenPlacementExtensions");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr);
		ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr, 100663432);
		ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr, 100663433);
		ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr, 100663434);
		ScreenPlacementExtensions.NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr, 100663435);
		ScreenPlacementExtensions.NativeMethodInfoPtr_DoScreenPlacement_Private_Static_Void_Transform_TextAnchor_Vector2_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScreenPlacementExtensions>.NativeClassPtr, 100663436);
	}

	// Token: 0x0600016B RID: 363 RVA: 0x00004557 File Offset: 0x00002757
	public ScreenPlacementExtensions(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000100 RID: 256
	private static readonly IntPtr NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_0;

	// Token: 0x04000101 RID: 257
	private static readonly IntPtr NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Camera_0;

	// Token: 0x04000102 RID: 258
	private static readonly IntPtr NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_0;

	// Token: 0x04000103 RID: 259
	private static readonly IntPtr NativeMethodInfoPtr_ScreenPlacement_Public_Static_Void_Transform_TextAnchor_Vector2_Camera_0;

	// Token: 0x04000104 RID: 260
	private static readonly IntPtr NativeMethodInfoPtr_DoScreenPlacement_Private_Static_Void_Transform_TextAnchor_Vector2_Camera_0;
}
