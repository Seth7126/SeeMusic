using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.UIR.Implementation
{
	// Token: 0x0200034B RID: 843
	public static class RenderEvents : Object
	{
		// Token: 0x06002D16 RID: 11542 RVA: 0x000D29AC File Offset: 0x000D0BAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671157, RefRangeEnd = 671158, XrefRangeStart = 671151, XrefRangeEnd = 671157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessOnClippingChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessOnClippingChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D17 RID: 11543 RVA: 0x000D2A38 File Offset: 0x000D0C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671165, RefRangeEnd = 671166, XrefRangeStart = 671158, XrefRangeEnd = 671165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessOnOpacityChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessOnOpacityChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D18 RID: 11544 RVA: 0x000D2AC4 File Offset: 0x000D0CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671170, RefRangeEnd = 671171, XrefRangeStart = 671166, XrefRangeEnd = 671170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessOnColorChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessOnColorChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D19 RID: 11545 RVA: 0x000D2B50 File Offset: 0x000D0D50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671176, RefRangeEnd = 671177, XrefRangeStart = 671171, XrefRangeEnd = 671176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessOnTransformOrSizeChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessOnTransformOrSizeChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1A RID: 11546 RVA: 0x000D2BDC File Offset: 0x000D0DDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671191, RefRangeEnd = 671192, XrefRangeStart = 671177, XrefRangeEnd = 671191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessOnVisualsChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessOnVisualsChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1B RID: 11547 RVA: 0x000D2C68 File Offset: 0x000D0E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671201, RefRangeEnd = 671202, XrefRangeStart = 671192, XrefRangeEnd = 671201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessRegenText(RenderChain renderChain, VisualElement ve, UIRTextUpdatePainter painter, UIRenderDevice device, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(painter);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_ProcessRegenText_Internal_Static_Void_RenderChain_VisualElement_UIRTextUpdatePainter_UIRenderDevice_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D1C RID: 11548 RVA: 0x000D2D10 File Offset: 0x000D0F10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671217, RefRangeEnd = 671219, XrefRangeStart = 671202, XrefRangeEnd = 671217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetTransformIDTransformInfo(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_GetTransformIDTransformInfo_Private_Static_Matrix4x4_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D1D RID: 11549 RVA: 0x000D2D68 File Offset: 0x000D0F68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671237, RefRangeEnd = 671238, XrefRangeStart = 671219, XrefRangeEnd = 671237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetClipRectIDClipInfo(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_GetClipRectIDClipInfo_Private_Static_Vector4_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D1E RID: 11550 RVA: 0x000D2DC0 File Offset: 0x000D0FC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 671330, RefRangeEnd = 671333, XrefRangeStart = 671238, XrefRangeEnd = 671330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint DepthFirstOnChildAdded(RenderChain renderChain, VisualElement parent, VisualElement ve, int index, bool resetState)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resetState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnChildAdded_Internal_Static_UInt32_RenderChain_VisualElement_VisualElement_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D1F RID: 11551 RVA: 0x000D2E70 File Offset: 0x000D1070
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 671419, RefRangeEnd = 671423, XrefRangeStart = 671333, XrefRangeEnd = 671419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint DepthFirstOnChildRemoving(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnChildRemoving_Internal_Static_UInt32_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D20 RID: 11552 RVA: 0x000D2EE0 File Offset: 0x000D10E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671482, RefRangeEnd = 671484, XrefRangeStart = 671423, XrefRangeEnd = 671482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DepthFirstOnClippingChanged(RenderChain renderChain, VisualElement parent, VisualElement ve, uint dirtyID, bool hierarchical, bool isRootOfChange, bool isPendingHierarchicalRepaint, bool inheritedClipRectIDChanged, bool inheritedMaskingChanged, UIRenderDevice device, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRootOfChange;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPendingHierarchicalRepaint;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritedClipRectIDChanged;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritedMaskingChanged;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnClippingChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_Boolean_Boolean_Boolean_Boolean_Boolean_UIRenderDevice_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D21 RID: 11553 RVA: 0x000D2FFC File Offset: 0x000D11FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671517, RefRangeEnd = 671519, XrefRangeStart = 671484, XrefRangeEnd = 671517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DepthFirstOnOpacityChanged(RenderChain renderChain, float parentCompositeOpacity, VisualElement ve, uint dirtyID, bool hierarchical, ref ChainBuilderStats stats, bool isDoingFullVertexRegeneration = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentCompositeOpacity;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isDoingFullVertexRegeneration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnOpacityChanged_Private_Static_Void_RenderChain_Single_VisualElement_UInt32_Boolean_byref_ChainBuilderStats_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D22 RID: 11554 RVA: 0x000D30C0 File Offset: 0x000D12C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671538, RefRangeEnd = 671539, XrefRangeStart = 671519, XrefRangeEnd = 671538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnColorChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_OnColorChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D23 RID: 11555 RVA: 0x000D314C File Offset: 0x000D134C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671587, RefRangeEnd = 671589, XrefRangeStart = 671539, XrefRangeEnd = 671587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DepthFirstOnTransformOrSizeChanged(RenderChain renderChain, VisualElement parent, VisualElement ve, uint dirtyID, UIRenderDevice device, bool isAncestorOfChangeSkinned, bool transformChanged, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(device);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAncestorOfChangeSkinned;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transformChanged;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnTransformOrSizeChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_UIRenderDevice_Boolean_Boolean_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D24 RID: 11556 RVA: 0x000D322C File Offset: 0x000D142C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671631, RefRangeEnd = 671633, XrefRangeStart = 671589, XrefRangeEnd = 671631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DepthFirstOnVisualsChanged(RenderChain renderChain, VisualElement ve, uint dirtyID, bool parentHierarchyHidden, bool hierarchical, ref ChainBuilderStats stats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyID;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentHierarchyHidden;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stats;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DepthFirstOnVisualsChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_Boolean_Boolean_byref_ChainBuilderStats_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D25 RID: 11557 RVA: 0x000D32DC File Offset: 0x000D14DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671665, RefRangeEnd = 671667, XrefRangeStart = 671633, XrefRangeEnd = 671665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UpdateTextCoreSettings(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_UpdateTextCoreSettings_Private_Static_Boolean_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D26 RID: 11558 RVA: 0x000D334C File Offset: 0x000D154C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671667, XrefRangeEnd = 671671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsElementHierarchyHidden(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_IsElementHierarchyHidden_Private_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D27 RID: 11559 RVA: 0x000D33A4 File Offset: 0x000D15A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671671, XrefRangeEnd = 671674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement GetLastDeepestChild(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_GetLastDeepestChild_Private_Static_VisualElement_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x06002D28 RID: 11560 RVA: 0x000D3404 File Offset: 0x000D1604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671674, XrefRangeEnd = 671684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ClipMethod DetermineSelfClipMethod(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_DetermineSelfClipMethod_Private_Static_ClipMethod_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D29 RID: 11561 RVA: 0x000D3474 File Offset: 0x000D1674
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671693, RefRangeEnd = 671695, XrefRangeStart = 671684, XrefRangeEnd = 671693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UpdateLocalFlipsWinding(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_UpdateLocalFlipsWinding_Private_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D2A RID: 11562 RVA: 0x000D34CC File Offset: 0x000D16CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671695, XrefRangeEnd = 671696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateWorldFlipsWinding(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_UpdateWorldFlipsWinding_Private_Static_Void_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D2B RID: 11563 RVA: 0x000D3518 File Offset: 0x000D1718
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 671706, RefRangeEnd = 671707, XrefRangeStart = 671696, XrefRangeEnd = 671706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateZeroScaling(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_UpdateZeroScaling_Private_Static_Void_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002D2C RID: 11564 RVA: 0x000D3564 File Offset: 0x000D1764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671707, XrefRangeEnd = 671708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NeedsTransformID(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_NeedsTransformID_Private_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D2D RID: 11565 RVA: 0x000D35BC File Offset: 0x000D17BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 671708, XrefRangeEnd = 671709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool NeedsColorID(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_NeedsColorID_Internal_Static_Boolean_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002D2E RID: 11566 RVA: 0x000D3614 File Offset: 0x000D1814
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671761, RefRangeEnd = 671763, XrefRangeStart = 671709, XrefRangeEnd = 671761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InitColorIDs(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_InitColorIDs_Private_Static_Boolean_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x000D3684 File Offset: 0x000D1884
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 671819, RefRangeEnd = 671821, XrefRangeStart = 671763, XrefRangeEnd = 671819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetColorValues(RenderChain renderChain, VisualElement ve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderEvents.NativeMethodInfoPtr_SetColorValues_Private_Static_Void_RenderChain_VisualElement_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x000D36E8 File Offset: 0x000D18E8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderEvents()
		{
			Il2CppClassPointerStore<RenderEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR.Implementation", "RenderEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr);
			RenderEvents.NativeFieldInfoPtr_VisibilityTreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, "VisibilityTreshold");
			RenderEvents.NativeMethodInfoPtr_ProcessOnClippingChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668339);
			RenderEvents.NativeMethodInfoPtr_ProcessOnOpacityChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668340);
			RenderEvents.NativeMethodInfoPtr_ProcessOnColorChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668341);
			RenderEvents.NativeMethodInfoPtr_ProcessOnTransformOrSizeChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668342);
			RenderEvents.NativeMethodInfoPtr_ProcessOnVisualsChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668343);
			RenderEvents.NativeMethodInfoPtr_ProcessRegenText_Internal_Static_Void_RenderChain_VisualElement_UIRTextUpdatePainter_UIRenderDevice_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668344);
			RenderEvents.NativeMethodInfoPtr_GetTransformIDTransformInfo_Private_Static_Matrix4x4_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668345);
			RenderEvents.NativeMethodInfoPtr_GetClipRectIDClipInfo_Private_Static_Vector4_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668346);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnChildAdded_Internal_Static_UInt32_RenderChain_VisualElement_VisualElement_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668347);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnChildRemoving_Internal_Static_UInt32_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668348);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnClippingChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_Boolean_Boolean_Boolean_Boolean_Boolean_UIRenderDevice_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668349);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnOpacityChanged_Private_Static_Void_RenderChain_Single_VisualElement_UInt32_Boolean_byref_ChainBuilderStats_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668350);
			RenderEvents.NativeMethodInfoPtr_OnColorChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668351);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnTransformOrSizeChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_UIRenderDevice_Boolean_Boolean_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668352);
			RenderEvents.NativeMethodInfoPtr_DepthFirstOnVisualsChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_Boolean_Boolean_byref_ChainBuilderStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668353);
			RenderEvents.NativeMethodInfoPtr_UpdateTextCoreSettings_Private_Static_Boolean_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668354);
			RenderEvents.NativeMethodInfoPtr_IsElementHierarchyHidden_Private_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668355);
			RenderEvents.NativeMethodInfoPtr_GetLastDeepestChild_Private_Static_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668356);
			RenderEvents.NativeMethodInfoPtr_DetermineSelfClipMethod_Private_Static_ClipMethod_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668357);
			RenderEvents.NativeMethodInfoPtr_UpdateLocalFlipsWinding_Private_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668358);
			RenderEvents.NativeMethodInfoPtr_UpdateWorldFlipsWinding_Private_Static_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668359);
			RenderEvents.NativeMethodInfoPtr_UpdateZeroScaling_Private_Static_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668360);
			RenderEvents.NativeMethodInfoPtr_NeedsTransformID_Private_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668361);
			RenderEvents.NativeMethodInfoPtr_NeedsColorID_Internal_Static_Boolean_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668362);
			RenderEvents.NativeMethodInfoPtr_InitColorIDs_Private_Static_Boolean_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668363);
			RenderEvents.NativeMethodInfoPtr_SetColorValues_Private_Static_Void_RenderChain_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderEvents>.NativeClassPtr, 100668364);
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x000022B4 File Offset: 0x000004B4
		public RenderEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x06002D32 RID: 11570 RVA: 0x000D3934 File Offset: 0x000D1B34
		// (set) Token: 0x06002D33 RID: 11571 RVA: 0x000D3952 File Offset: 0x000D1B52
		public unsafe static float VisibilityTreshold
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(RenderEvents.NativeFieldInfoPtr_VisibilityTreshold, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderEvents.NativeFieldInfoPtr_VisibilityTreshold, (void*)(&value));
			}
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x000D3964 File Offset: 0x000D1B64
		public static VisualElement GetNextDepthFirst(VisualElement ve)
		{
			VisualElement.Hierarchy hierarchy = ve.hierarchy;
			for (VisualElement visualElement = hierarchy.parent; visualElement != null; visualElement = hierarchy.parent)
			{
				hierarchy = visualElement.hierarchy;
				int num = hierarchy.IndexOf(ve);
				hierarchy = visualElement.hierarchy;
				int childCount = hierarchy.childCount;
				bool flag = num < childCount - 1;
				if (flag)
				{
					hierarchy = visualElement.hierarchy;
					return hierarchy[num + 1];
				}
				ve = visualElement;
				hierarchy = visualElement.hierarchy;
			}
			return null;
		}

		// Token: 0x06002D35 RID: 11573 RVA: 0x000D39E8 File Offset: 0x000D1BE8
		public static bool TransformIDHasChanged(Alloc before, Alloc after)
		{
			bool flag = before.size == 0U && after.size == 0U;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = before.size != after.size || before.start != after.start;
				flag2 = flag3;
			}
			return flag2;
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x00003789 File Offset: 0x00001989
		public static void ResetColorIDs(VisualElement ve)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001F79 RID: 8057
		private static readonly IntPtr NativeFieldInfoPtr_VisibilityTreshold;

		// Token: 0x04001F7A RID: 8058
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOnClippingChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F7B RID: 8059
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOnOpacityChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F7C RID: 8060
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOnColorChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F7D RID: 8061
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOnTransformOrSizeChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F7E RID: 8062
		private static readonly IntPtr NativeMethodInfoPtr_ProcessOnVisualsChanged_Internal_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F7F RID: 8063
		private static readonly IntPtr NativeMethodInfoPtr_ProcessRegenText_Internal_Static_Void_RenderChain_VisualElement_UIRTextUpdatePainter_UIRenderDevice_byref_ChainBuilderStats_0;

		// Token: 0x04001F80 RID: 8064
		private static readonly IntPtr NativeMethodInfoPtr_GetTransformIDTransformInfo_Private_Static_Matrix4x4_VisualElement_0;

		// Token: 0x04001F81 RID: 8065
		private static readonly IntPtr NativeMethodInfoPtr_GetClipRectIDClipInfo_Private_Static_Vector4_VisualElement_0;

		// Token: 0x04001F82 RID: 8066
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnChildAdded_Internal_Static_UInt32_RenderChain_VisualElement_VisualElement_Int32_Boolean_0;

		// Token: 0x04001F83 RID: 8067
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnChildRemoving_Internal_Static_UInt32_RenderChain_VisualElement_0;

		// Token: 0x04001F84 RID: 8068
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnClippingChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_Boolean_Boolean_Boolean_Boolean_Boolean_UIRenderDevice_byref_ChainBuilderStats_0;

		// Token: 0x04001F85 RID: 8069
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnOpacityChanged_Private_Static_Void_RenderChain_Single_VisualElement_UInt32_Boolean_byref_ChainBuilderStats_Boolean_0;

		// Token: 0x04001F86 RID: 8070
		private static readonly IntPtr NativeMethodInfoPtr_OnColorChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_byref_ChainBuilderStats_0;

		// Token: 0x04001F87 RID: 8071
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnTransformOrSizeChanged_Private_Static_Void_RenderChain_VisualElement_VisualElement_UInt32_UIRenderDevice_Boolean_Boolean_byref_ChainBuilderStats_0;

		// Token: 0x04001F88 RID: 8072
		private static readonly IntPtr NativeMethodInfoPtr_DepthFirstOnVisualsChanged_Private_Static_Void_RenderChain_VisualElement_UInt32_Boolean_Boolean_byref_ChainBuilderStats_0;

		// Token: 0x04001F89 RID: 8073
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTextCoreSettings_Private_Static_Boolean_RenderChain_VisualElement_0;

		// Token: 0x04001F8A RID: 8074
		private static readonly IntPtr NativeMethodInfoPtr_IsElementHierarchyHidden_Private_Static_Boolean_VisualElement_0;

		// Token: 0x04001F8B RID: 8075
		private static readonly IntPtr NativeMethodInfoPtr_GetLastDeepestChild_Private_Static_VisualElement_VisualElement_0;

		// Token: 0x04001F8C RID: 8076
		private static readonly IntPtr NativeMethodInfoPtr_DetermineSelfClipMethod_Private_Static_ClipMethod_RenderChain_VisualElement_0;

		// Token: 0x04001F8D RID: 8077
		private static readonly IntPtr NativeMethodInfoPtr_UpdateLocalFlipsWinding_Private_Static_Boolean_VisualElement_0;

		// Token: 0x04001F8E RID: 8078
		private static readonly IntPtr NativeMethodInfoPtr_UpdateWorldFlipsWinding_Private_Static_Void_VisualElement_0;

		// Token: 0x04001F8F RID: 8079
		private static readonly IntPtr NativeMethodInfoPtr_UpdateZeroScaling_Private_Static_Void_VisualElement_0;

		// Token: 0x04001F90 RID: 8080
		private static readonly IntPtr NativeMethodInfoPtr_NeedsTransformID_Private_Static_Boolean_VisualElement_0;

		// Token: 0x04001F91 RID: 8081
		private static readonly IntPtr NativeMethodInfoPtr_NeedsColorID_Internal_Static_Boolean_VisualElement_0;

		// Token: 0x04001F92 RID: 8082
		private static readonly IntPtr NativeMethodInfoPtr_InitColorIDs_Private_Static_Boolean_RenderChain_VisualElement_0;

		// Token: 0x04001F93 RID: 8083
		private static readonly IntPtr NativeMethodInfoPtr_SetColorValues_Private_Static_Void_RenderChain_VisualElement_0;
	}
}
