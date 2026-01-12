using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UI
{
	// Token: 0x02000058 RID: 88
	public class MaskUtilities : Object
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0001FFFC File Offset: 0x0001E1FC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 999006, RefRangeEnd = 999010, XrefRangeStart = 998968, XrefRangeEnd = 999006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Notify2DMaskStateChanged(Component mask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_Notify2DMaskStateChanged_Public_Static_Void_Component_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00020048 File Offset: 0x0001E248
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 999048, RefRangeEnd = 999052, XrefRangeStart = 999010, XrefRangeEnd = 999048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NotifyStencilStateChanged(Component mask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mask);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_NotifyStencilStateChanged_Public_Static_Void_Component_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00020094 File Offset: 0x0001E294
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 999077, RefRangeEnd = 999081, XrefRangeStart = 999052, XrefRangeEnd = 999077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Transform FindRootSortOverrideCanvas(Transform start)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(start);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_FindRootSortOverrideCanvas_Public_Static_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x000200F4 File Offset: 0x0001E2F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 999121, RefRangeEnd = 999125, XrefRangeStart = 999081, XrefRangeEnd = 999121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetStencilDepth(Transform transform, Transform stopAfter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stopAfter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_GetStencilDepth_Public_Static_Int32_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00020164 File Offset: 0x0001E364
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 999145, RefRangeEnd = 999147, XrefRangeStart = 999125, XrefRangeEnd = 999145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDescendantOrSelf(Transform father, Transform child)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(father);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(child);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_IsDescendantOrSelf_Public_Static_Boolean_Transform_Transform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x000201D4 File Offset: 0x0001E3D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 999204, RefRangeEnd = 999205, XrefRangeStart = 999147, XrefRangeEnd = 999204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RectMask2D GetRectMaskForClippable(IClippable clippable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clippable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_GetRectMaskForClippable_Public_Static_RectMask2D_IClippable_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RectMask2D>(intPtr3) : null;
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x00020234 File Offset: 0x0001E434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 999259, RefRangeEnd = 999260, XrefRangeStart = 999205, XrefRangeEnd = 999259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetRectMasksForClip(RectMask2D clipper, List<RectMask2D> masks)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clipper);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(masks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr_GetRectMasksForClip_Public_Static_Void_RectMask2D_List_1_RectMask2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x00020298 File Offset: 0x0001E498
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MaskUtilities()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MaskUtilities.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x000202E4 File Offset: 0x0001E4E4
		// Note: this type is marked as 'beforefieldinit'.
		static MaskUtilities()
		{
			Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "MaskUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr);
			MaskUtilities.NativeMethodInfoPtr_Notify2DMaskStateChanged_Public_Static_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664146);
			MaskUtilities.NativeMethodInfoPtr_NotifyStencilStateChanged_Public_Static_Void_Component_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664147);
			MaskUtilities.NativeMethodInfoPtr_FindRootSortOverrideCanvas_Public_Static_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664148);
			MaskUtilities.NativeMethodInfoPtr_GetStencilDepth_Public_Static_Int32_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664149);
			MaskUtilities.NativeMethodInfoPtr_IsDescendantOrSelf_Public_Static_Boolean_Transform_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664150);
			MaskUtilities.NativeMethodInfoPtr_GetRectMaskForClippable_Public_Static_RectMask2D_IClippable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664151);
			MaskUtilities.NativeMethodInfoPtr_GetRectMasksForClip_Public_Static_Void_RectMask2D_List_1_RectMask2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664152);
			MaskUtilities.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MaskUtilities>.NativeClassPtr, 100664153);
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x000025B8 File Offset: 0x000007B8
		public MaskUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_Notify2DMaskStateChanged_Public_Static_Void_Component_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_NotifyStencilStateChanged_Public_Static_Void_Component_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_FindRootSortOverrideCanvas_Public_Static_Transform_Transform_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_GetStencilDepth_Public_Static_Int32_Transform_Transform_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_IsDescendantOrSelf_Public_Static_Boolean_Transform_Transform_0;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeMethodInfoPtr_GetRectMaskForClippable_Public_Static_RectMask2D_IClippable_0;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeMethodInfoPtr_GetRectMasksForClip_Public_Static_Void_RectMask2D_List_1_RectMask2D_0;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
