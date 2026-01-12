using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Collections;
using Unity.Profiling;
using UnityEngine.UIElements.UIR.Implementation;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x02000309 RID: 777
	public class RenderChain : Object
	{
		// Token: 0x06002892 RID: 10386 RVA: 0x000BF420 File Offset: 0x000BD620
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666059, RefRangeEnd = 666060, XrefRangeStart = 665984, XrefRangeEnd = 666059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderChain(BaseVisualElementPanel panel)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChain>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002893 RID: 10387 RVA: 0x000BF484 File Offset: 0x000BD684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666136, RefRangeEnd = 666137, XrefRangeStart = 666060, XrefRangeEnd = 666136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Constructor(BaseVisualElementPanel panelObj, UIRenderDevice deviceObj, AtlasBase atlas, VectorImageManager vectorImageMan)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panelObj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(deviceObj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atlas);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vectorImageMan);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_Constructor_Private_Void_BaseVisualElementPanel_UIRenderDevice_AtlasBase_VectorImageManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002894 RID: 10388 RVA: 0x000BF528 File Offset: 0x000BD728
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666190, RefRangeEnd = 666192, XrefRangeStart = 666137, XrefRangeEnd = 666190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Destructor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_Destructor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x06002895 RID: 10389 RVA: 0x000BF56C File Offset: 0x000BD76C
		// (set) Token: 0x06002896 RID: 10390 RVA: 0x000BF5BC File Offset: 0x000BD7BC
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x000BF610 File Offset: 0x000BD810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666197, RefRangeEnd = 666198, XrefRangeStart = 666192, XrefRangeEnd = 666197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000BF654 File Offset: 0x000BD854
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666198, XrefRangeEnd = 666199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000BF6A8 File Offset: 0x000BD8A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666246, RefRangeEnd = 666247, XrefRangeStart = 666199, XrefRangeEnd = 666246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessChanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_ProcessChanges_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000BF6EC File Offset: 0x000BD8EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666289, RefRangeEnd = 666290, XrefRangeStart = 666247, XrefRangeEnd = 666289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_Render_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000BF730 File Offset: 0x000BD930
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666308, RefRangeEnd = 666310, XrefRangeStart = 666290, XrefRangeEnd = 666308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessTextRegen(bool timeSliced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSliced;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_ProcessTextRegen_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x000BF784 File Offset: 0x000BD984
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 666327, RefRangeEnd = 666330, XrefRangeStart = 666310, XrefRangeEnd = 666327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnChildAdded(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnChildAdded_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x000BF7E0 File Offset: 0x000BD9E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666343, RefRangeEnd = 666344, XrefRangeStart = 666330, XrefRangeEnd = 666343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnChildrenReordered(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnChildrenReordered_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x000BF83C File Offset: 0x000BDA3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666360, RefRangeEnd = 666361, XrefRangeStart = 666344, XrefRangeEnd = 666360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnChildRemoving(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnChildRemoving_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x000BF898 File Offset: 0x000BDA98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666365, RefRangeEnd = 666366, XrefRangeStart = 666361, XrefRangeEnd = 666365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopTrackingGroupTransformElement(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_StopTrackingGroupTransformElement_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x000BF8F4 File Offset: 0x000BDAF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666375, RefRangeEnd = 666376, XrefRangeStart = 666366, XrefRangeEnd = 666375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnRenderHintsChanged(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnRenderHintsChanged_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x000BF950 File Offset: 0x000BDB50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666377, RefRangeEnd = 666378, XrefRangeStart = 666376, XrefRangeEnd = 666377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnClippingChanged(VisualElement ve, bool hierarchical)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnClippingChanged_Public_Void_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000BF9BC File Offset: 0x000BDBBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666379, RefRangeEnd = 666380, XrefRangeStart = 666378, XrefRangeEnd = 666379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnOpacityChanged(VisualElement ve, bool hierarchical = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnOpacityChanged_Public_Void_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000BFA28 File Offset: 0x000BDC28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666381, RefRangeEnd = 666382, XrefRangeStart = 666380, XrefRangeEnd = 666381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnColorChanged(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnColorChanged_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000BFA84 File Offset: 0x000BDC84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666383, RefRangeEnd = 666385, XrefRangeStart = 666382, XrefRangeEnd = 666383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnTransformOrSizeChanged(VisualElement ve, bool transformChanged, bool clipRectSizeChanged)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transformChanged;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clipRectSizeChanged;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnTransformOrSizeChanged_Public_Void_VisualElement_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000BFB04 File Offset: 0x000BDD04
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 666386, RefRangeEnd = 666393, XrefRangeStart = 666385, XrefRangeEnd = 666386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UIEOnVisualsChanged(VisualElement ve, bool hierarchical)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hierarchical;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_UIEOnVisualsChanged_Public_Void_VisualElement_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x000BFB70 File Offset: 0x000BDD70
		// (set) Token: 0x060028A7 RID: 10407 RVA: 0x000BFBC8 File Offset: 0x000BDDC8
		public unsafe BaseVisualElementPanel panel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_panel_Internal_get_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_panel_Private_set_Void_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x000BFC24 File Offset: 0x000BDE24
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x000BFC7C File Offset: 0x000BDE7C
		public unsafe UIRenderDevice device
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_device_Internal_get_UIRenderDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UIRenderDevice>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666393, XrefRangeEnd = 666394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_device_Private_set_Void_UIRenderDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060028AA RID: 10410 RVA: 0x000BFCD8 File Offset: 0x000BDED8
		// (set) Token: 0x060028AB RID: 10411 RVA: 0x000BFD30 File Offset: 0x000BDF30
		public unsafe AtlasBase atlas
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_atlas_Internal_get_AtlasBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666394, XrefRangeEnd = 666395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_atlas_Private_set_Void_AtlasBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060028AC RID: 10412 RVA: 0x000BFD8C File Offset: 0x000BDF8C
		// (set) Token: 0x060028AD RID: 10413 RVA: 0x000BFDE4 File Offset: 0x000BDFE4
		public unsafe VectorImageManager vectorImageManager
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_vectorImageManager_Internal_get_VectorImageManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VectorImageManager>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666395, XrefRangeEnd = 666396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_vectorImageManager_Private_set_Void_VectorImageManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060028AE RID: 10414 RVA: 0x000BFE40 File Offset: 0x000BE040
		// (set) Token: 0x060028AF RID: 10415 RVA: 0x000BFE98 File Offset: 0x000BE098
		public unsafe UnityEngine.UIElements.UIR.Implementation.UIRStylePainter painter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_painter_Internal_get_UIRStylePainter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.Implementation.UIRStylePainter>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666396, XrefRangeEnd = 666397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_painter_Private_set_Void_UIRStylePainter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000BFEF4 File Offset: 0x000BE0F4
		// (set) Token: 0x060028B1 RID: 10417 RVA: 0x000BFF44 File Offset: 0x000BE144
		public unsafe bool drawStats
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_drawStats_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_drawStats_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000BFF98 File Offset: 0x000BE198
		// (set) Token: 0x060028B3 RID: 10419 RVA: 0x000BFFE8 File Offset: 0x000BE1E8
		public unsafe bool drawInCameras
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_get_drawInCameras_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_drawInCameras_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x06002921 RID: 10529 RVA: 0x000C1D54 File Offset: 0x000BFF54
		// (set) Token: 0x060028B4 RID: 10420 RVA: 0x000C003C File Offset: 0x000BE23C
		public unsafe Shader defaultShader
		{
			get
			{
				return this.m_DefaultShader;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 666407, RefRangeEnd = 666409, XrefRangeStart = 666397, XrefRangeEnd = 666407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_defaultShader_Internal_set_Void_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x06002922 RID: 10530 RVA: 0x000C1D6C File Offset: 0x000BFF6C
		// (set) Token: 0x060028B5 RID: 10421 RVA: 0x000C0098 File Offset: 0x000BE298
		public unsafe Shader defaultWorldSpaceShader
		{
			get
			{
				return this.m_DefaultWorldSpaceShader;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 666419, RefRangeEnd = 666421, XrefRangeStart = 666409, XrefRangeEnd = 666419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_set_defaultWorldSpaceShader_Internal_set_Void_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000C00F4 File Offset: 0x000BE2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666421, XrefRangeEnd = 666435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetStandardMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_GetStandardMaterial_Internal_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000C014C File Offset: 0x000BE34C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666449, RefRangeEnd = 666450, XrefRangeStart = 666435, XrefRangeEnd = 666449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Material GetStandardWorldSpaceMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_GetStandardWorldSpaceMaterial_Internal_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x000C01A4 File Offset: 0x000BE3A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666451, RefRangeEnd = 666452, XrefRangeStart = 666450, XrefRangeEnd = 666451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureFitsDepth(int depth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref depth;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_EnsureFitsDepth_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028B9 RID: 10425 RVA: 0x000C01F8 File Offset: 0x000BE3F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666460, RefRangeEnd = 666461, XrefRangeStart = 666452, XrefRangeEnd = 666460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChildWillBeRemoved(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_ChildWillBeRemoved_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x000C0254 File Offset: 0x000BE454
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 666465, RefRangeEnd = 666478, XrefRangeStart = 666461, XrefRangeEnd = 666465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderChainCommand AllocCommand()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_AllocCommand_Internal_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr3) : null;
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000C02AC File Offset: 0x000BE4AC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 666487, RefRangeEnd = 666491, XrefRangeStart = 666478, XrefRangeEnd = 666487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeCommand(RenderChainCommand cmd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_FreeCommand_Internal_Void_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000C0308 File Offset: 0x000BE508
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 666496, RefRangeEnd = 666500, XrefRangeStart = 666491, XrefRangeEnd = 666496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRenderCommandAdded(RenderChainCommand command)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(command);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnRenderCommandAdded_Internal_Void_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000C0364 File Offset: 0x000BE564
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666501, RefRangeEnd = 666503, XrefRangeStart = 666500, XrefRangeEnd = 666501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnRenderCommandsRemoved(RenderChainCommand firstCommand, RenderChainCommand lastCommand)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(firstCommand);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lastCommand);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnRenderCommandsRemoved_Internal_Void_RenderChainCommand_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028BE RID: 10430 RVA: 0x000C03D8 File Offset: 0x000BE5D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666506, RefRangeEnd = 666507, XrefRangeStart = 666503, XrefRangeEnd = 666506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddTextElement(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_AddTextElement_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028BF RID: 10431 RVA: 0x000C0434 File Offset: 0x000BE634
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666512, RefRangeEnd = 666513, XrefRangeStart = 666507, XrefRangeEnd = 666512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTextElement(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_RemoveTextElement_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x000C0490 File Offset: 0x000BE690
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666524, RefRangeEnd = 666525, XrefRangeStart = 666513, XrefRangeEnd = 666524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGroupTransformElementChangedTransform(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnGroupTransformElementChangedTransform_Internal_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x000C04EC File Offset: 0x000BE6EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666525, XrefRangeEnd = 666538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderChain.RenderNodeData AccessRenderNodeData(IntPtr obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_AccessRenderNodeData_Private_Static_RenderNodeData_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RenderChain.RenderNodeData(intPtr);
			}
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x000C053C File Offset: 0x000BE73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666538, XrefRangeEnd = 666555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnRenderNodeExecute(IntPtr obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnRenderNodeExecute_Private_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x000C0584 File Offset: 0x000BE784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666555, XrefRangeEnd = 666611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnRegisterIntermediateRenderers(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnRegisterIntermediateRenderers_Private_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x000C05D0 File Offset: 0x000BE7D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666636, RefRangeEnd = 666638, XrefRangeStart = 666611, XrefRangeEnd = 666636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnRegisterIntermediateRendererMat(BaseRuntimePanel rtp, RenderChain renderChain, ref RenderChain.RenderNodeData rnd, Camera camera, int sameDistanceSortPriority)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rtp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rnd);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(camera);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sameDistanceSortPriority;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnRegisterIntermediateRendererMat_Private_Static_Void_BaseRuntimePanel_RenderChain_byref_RenderNodeData_Camera_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x000C0678 File Offset: 0x000BE878
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 666644, RefRangeEnd = 666646, XrefRangeStart = 666638, XrefRangeEnd = 666644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RepaintTexturedElements()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_RepaintTexturedElements_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x000C06BC File Offset: 0x000BE8BC
		[CallerCount(0)]
		public unsafe void OnFontReset(Font font)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(font);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_OnFontReset_Private_Void_Font_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x000C0718 File Offset: 0x000BE918
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 666654, RefRangeEnd = 666658, XrefRangeStart = 666646, XrefRangeEnd = 666654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendTexture(VisualElement ve, Texture src, TextureId id, bool isAtlas)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(src);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAtlas;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_AppendTexture_Public_Void_VisualElement_Texture_TextureId_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x000C07B0 File Offset: 0x000BE9B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 666667, RefRangeEnd = 666670, XrefRangeStart = 666658, XrefRangeEnd = 666667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetTextures(VisualElement ve)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_ResetTextures_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000C080C File Offset: 0x000BEA0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 666886, RefRangeEnd = 666887, XrefRangeStart = 666670, XrefRangeEnd = 666886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawStats()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_DrawStats_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x000C0850 File Offset: 0x000BEA50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 666887, XrefRangeEnd = 666888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VisualElement GetFirstElementInPanel(VisualElement ve)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.NativeMethodInfoPtr_GetFirstElementInPanel_Private_Static_VisualElement_VisualElement_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x000C08B0 File Offset: 0x000BEAB0
		// Note: this type is marked as 'beforefieldinit'.
		static RenderChain()
		{
			Il2CppClassPointerStore<RenderChain>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.UIR", "RenderChain");
			RenderChain.NativeFieldInfoPtr_m_FirstCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_FirstCommand");
			RenderChain.NativeFieldInfoPtr_m_DirtyTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DirtyTracker");
			RenderChain.NativeFieldInfoPtr_m_CommandPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_CommandPool");
			RenderChain.NativeFieldInfoPtr_m_TexturePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_TexturePool");
			RenderChain.NativeFieldInfoPtr_m_RenderNodesData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_RenderNodesData");
			RenderChain.NativeFieldInfoPtr_m_DefaultShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DefaultShader");
			RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DefaultWorldSpaceShader");
			RenderChain.NativeFieldInfoPtr_m_DefaultMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DefaultMat");
			RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DefaultWorldSpaceMat");
			RenderChain.NativeFieldInfoPtr_m_BlockDirtyRegistration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_BlockDirtyRegistration");
			RenderChain.NativeFieldInfoPtr_m_StaticIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_StaticIndex");
			RenderChain.NativeFieldInfoPtr_m_ActiveRenderNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_ActiveRenderNodes");
			RenderChain.NativeFieldInfoPtr_m_CustomMaterialCommands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_CustomMaterialCommands");
			RenderChain.NativeFieldInfoPtr_m_Stats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_Stats");
			RenderChain.NativeFieldInfoPtr_m_StatsElementsAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_StatsElementsAdded");
			RenderChain.NativeFieldInfoPtr_m_StatsElementsRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_StatsElementsRemoved");
			RenderChain.NativeFieldInfoPtr_m_FirstTextElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_FirstTextElement");
			RenderChain.NativeFieldInfoPtr_m_TextUpdatePainter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_TextUpdatePainter");
			RenderChain.NativeFieldInfoPtr_m_TextElementCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_TextElementCount");
			RenderChain.NativeFieldInfoPtr_m_DirtyTextStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DirtyTextStartIndex");
			RenderChain.NativeFieldInfoPtr_m_DirtyTextRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_DirtyTextRemaining");
			RenderChain.NativeFieldInfoPtr_m_FontWasReset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_FontWasReset");
			RenderChain.NativeFieldInfoPtr_m_LastGroupTransformElementScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_LastGroupTransformElementScale");
			RenderChain.NativeFieldInfoPtr_m_TextureRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "m_TextureRegistry");
			RenderChain.NativeFieldInfoPtr_s_MarkerProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerProcess");
			RenderChain.NativeFieldInfoPtr_s_MarkerClipProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerClipProcessing");
			RenderChain.NativeFieldInfoPtr_s_MarkerOpacityProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerOpacityProcessing");
			RenderChain.NativeFieldInfoPtr_s_MarkerColorsProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerColorsProcessing");
			RenderChain.NativeFieldInfoPtr_s_MarkerTransformProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerTransformProcessing");
			RenderChain.NativeFieldInfoPtr_s_MarkerVisualsProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerVisualsProcessing");
			RenderChain.NativeFieldInfoPtr_s_MarkerTextRegen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "s_MarkerTextRegen");
			RenderChain.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<disposed>k__BackingField");
			RenderChain.NativeFieldInfoPtr_OnPreRender = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "OnPreRender");
			RenderChain.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<panel>k__BackingField");
			RenderChain.NativeFieldInfoPtr_field_Private_UIRenderDevice_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<device>k__BackingField");
			RenderChain.NativeFieldInfoPtr_field_Private_AtlasBase_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<atlas>k__BackingField");
			RenderChain.NativeFieldInfoPtr_field_Private_VectorImageManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<vectorImageManager>k__BackingField");
			RenderChain.NativeFieldInfoPtr_shaderInfoAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "shaderInfoAllocator");
			RenderChain.NativeFieldInfoPtr_field_Private_UIRStylePainter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<painter>k__BackingField");
			RenderChain.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<drawStats>k__BackingField");
			RenderChain.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<drawInCameras>k__BackingField");
			RenderChain.NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668000);
			RenderChain.NativeMethodInfoPtr_Constructor_Private_Void_BaseVisualElementPanel_UIRenderDevice_AtlasBase_VectorImageManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668001);
			RenderChain.NativeMethodInfoPtr_Destructor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668002);
			RenderChain.NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668003);
			RenderChain.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668004);
			RenderChain.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668005);
			RenderChain.NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668006);
			RenderChain.NativeMethodInfoPtr_ProcessChanges_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668007);
			RenderChain.NativeMethodInfoPtr_Render_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668008);
			RenderChain.NativeMethodInfoPtr_ProcessTextRegen_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668009);
			RenderChain.NativeMethodInfoPtr_UIEOnChildAdded_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668010);
			RenderChain.NativeMethodInfoPtr_UIEOnChildrenReordered_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668011);
			RenderChain.NativeMethodInfoPtr_UIEOnChildRemoving_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668012);
			RenderChain.NativeMethodInfoPtr_StopTrackingGroupTransformElement_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668013);
			RenderChain.NativeMethodInfoPtr_UIEOnRenderHintsChanged_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668014);
			RenderChain.NativeMethodInfoPtr_UIEOnClippingChanged_Public_Void_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668015);
			RenderChain.NativeMethodInfoPtr_UIEOnOpacityChanged_Public_Void_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668016);
			RenderChain.NativeMethodInfoPtr_UIEOnColorChanged_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668017);
			RenderChain.NativeMethodInfoPtr_UIEOnTransformOrSizeChanged_Public_Void_VisualElement_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668018);
			RenderChain.NativeMethodInfoPtr_UIEOnVisualsChanged_Public_Void_VisualElement_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668019);
			RenderChain.NativeMethodInfoPtr_get_panel_Internal_get_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668020);
			RenderChain.NativeMethodInfoPtr_set_panel_Private_set_Void_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668021);
			RenderChain.NativeMethodInfoPtr_get_device_Internal_get_UIRenderDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668022);
			RenderChain.NativeMethodInfoPtr_set_device_Private_set_Void_UIRenderDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668023);
			RenderChain.NativeMethodInfoPtr_get_atlas_Internal_get_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668024);
			RenderChain.NativeMethodInfoPtr_set_atlas_Private_set_Void_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668025);
			RenderChain.NativeMethodInfoPtr_get_vectorImageManager_Internal_get_VectorImageManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668026);
			RenderChain.NativeMethodInfoPtr_set_vectorImageManager_Private_set_Void_VectorImageManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668027);
			RenderChain.NativeMethodInfoPtr_get_painter_Internal_get_UIRStylePainter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668028);
			RenderChain.NativeMethodInfoPtr_set_painter_Private_set_Void_UIRStylePainter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668029);
			RenderChain.NativeMethodInfoPtr_get_drawStats_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668030);
			RenderChain.NativeMethodInfoPtr_set_drawStats_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668031);
			RenderChain.NativeMethodInfoPtr_get_drawInCameras_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668032);
			RenderChain.NativeMethodInfoPtr_set_drawInCameras_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668033);
			RenderChain.NativeMethodInfoPtr_set_defaultShader_Internal_set_Void_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668034);
			RenderChain.NativeMethodInfoPtr_set_defaultWorldSpaceShader_Internal_set_Void_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668035);
			RenderChain.NativeMethodInfoPtr_GetStandardMaterial_Internal_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668036);
			RenderChain.NativeMethodInfoPtr_GetStandardWorldSpaceMaterial_Internal_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668037);
			RenderChain.NativeMethodInfoPtr_EnsureFitsDepth_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668038);
			RenderChain.NativeMethodInfoPtr_ChildWillBeRemoved_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668039);
			RenderChain.NativeMethodInfoPtr_AllocCommand_Internal_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668040);
			RenderChain.NativeMethodInfoPtr_FreeCommand_Internal_Void_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668041);
			RenderChain.NativeMethodInfoPtr_OnRenderCommandAdded_Internal_Void_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668042);
			RenderChain.NativeMethodInfoPtr_OnRenderCommandsRemoved_Internal_Void_RenderChainCommand_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668043);
			RenderChain.NativeMethodInfoPtr_AddTextElement_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668044);
			RenderChain.NativeMethodInfoPtr_RemoveTextElement_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668045);
			RenderChain.NativeMethodInfoPtr_OnGroupTransformElementChangedTransform_Internal_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668046);
			RenderChain.NativeMethodInfoPtr_AccessRenderNodeData_Private_Static_RenderNodeData_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668047);
			RenderChain.NativeMethodInfoPtr_OnRenderNodeExecute_Private_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668048);
			RenderChain.NativeMethodInfoPtr_OnRegisterIntermediateRenderers_Private_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668049);
			RenderChain.NativeMethodInfoPtr_OnRegisterIntermediateRendererMat_Private_Static_Void_BaseRuntimePanel_RenderChain_byref_RenderNodeData_Camera_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668050);
			RenderChain.NativeMethodInfoPtr_RepaintTexturedElements_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668051);
			RenderChain.NativeMethodInfoPtr_OnFontReset_Private_Void_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668052);
			RenderChain.NativeMethodInfoPtr_AppendTexture_Public_Void_VisualElement_Texture_TextureId_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668053);
			RenderChain.NativeMethodInfoPtr_ResetTextures_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668054);
			RenderChain.NativeMethodInfoPtr_DrawStats_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668055);
			RenderChain.NativeMethodInfoPtr_GetFirstElementInPanel_Private_Static_VisualElement_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, 100668056);
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000022B4 File Offset: 0x000004B4
		public RenderChain(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x060028CD RID: 10445 RVA: 0x000C1080 File Offset: 0x000BF280
		// (set) Token: 0x060028CE RID: 10446 RVA: 0x000C10B4 File Offset: 0x000BF2B4
		public unsafe RenderChainCommand m_FirstCommand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FirstCommand);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FirstCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x060028CF RID: 10447 RVA: 0x000C10DC File Offset: 0x000BF2DC
		// (set) Token: 0x060028D0 RID: 10448 RVA: 0x000C110E File Offset: 0x000BF30E
		public RenderChain.DepthOrderedDirtyTracking m_DirtyTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTracker);
				return new RenderChain.DepthOrderedDirtyTracking(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTracker), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x060028D1 RID: 10449 RVA: 0x000C1144 File Offset: 0x000BF344
		// (set) Token: 0x060028D2 RID: 10450 RVA: 0x000C1178 File Offset: 0x000BF378
		public unsafe LinkedPool<RenderChainCommand> m_CommandPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_CommandPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LinkedPool<RenderChainCommand>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_CommandPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x060028D3 RID: 10451 RVA: 0x000C11A0 File Offset: 0x000BF3A0
		// (set) Token: 0x060028D4 RID: 10452 RVA: 0x000C11D4 File Offset: 0x000BF3D4
		public unsafe BasicNodePool<TextureEntry> m_TexturePool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TexturePool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BasicNodePool<TextureEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TexturePool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x060028D5 RID: 10453 RVA: 0x000C11FC File Offset: 0x000BF3FC
		// (set) Token: 0x060028D6 RID: 10454 RVA: 0x000C1230 File Offset: 0x000BF430
		public unsafe List<RenderChain.RenderNodeData> m_RenderNodesData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_RenderNodesData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderChain.RenderNodeData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_RenderNodesData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x060028D7 RID: 10455 RVA: 0x000C1258 File Offset: 0x000BF458
		// (set) Token: 0x060028D8 RID: 10456 RVA: 0x000C128C File Offset: 0x000BF48C
		public unsafe Shader m_DefaultShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060028D9 RID: 10457 RVA: 0x000C12B4 File Offset: 0x000BF4B4
		// (set) Token: 0x060028DA RID: 10458 RVA: 0x000C12E8 File Offset: 0x000BF4E8
		public unsafe Shader m_DefaultWorldSpaceShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060028DB RID: 10459 RVA: 0x000C1310 File Offset: 0x000BF510
		// (set) Token: 0x060028DC RID: 10460 RVA: 0x000C1344 File Offset: 0x000BF544
		public unsafe Material m_DefaultMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x000C136C File Offset: 0x000BF56C
		// (set) Token: 0x060028DE RID: 10462 RVA: 0x000C13A0 File Offset: 0x000BF5A0
		public unsafe Material m_DefaultWorldSpaceMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DefaultWorldSpaceMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060028DF RID: 10463 RVA: 0x000C13C8 File Offset: 0x000BF5C8
		// (set) Token: 0x060028E0 RID: 10464 RVA: 0x000C13F0 File Offset: 0x000BF5F0
		public unsafe bool m_BlockDirtyRegistration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_BlockDirtyRegistration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_BlockDirtyRegistration)) = value;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x000C1414 File Offset: 0x000BF614
		// (set) Token: 0x060028E2 RID: 10466 RVA: 0x000C143C File Offset: 0x000BF63C
		public unsafe int m_StaticIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StaticIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StaticIndex)) = value;
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x060028E3 RID: 10467 RVA: 0x000C1460 File Offset: 0x000BF660
		// (set) Token: 0x060028E4 RID: 10468 RVA: 0x000C1488 File Offset: 0x000BF688
		public unsafe int m_ActiveRenderNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_ActiveRenderNodes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_ActiveRenderNodes)) = value;
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x000C14AC File Offset: 0x000BF6AC
		// (set) Token: 0x060028E6 RID: 10470 RVA: 0x000C14D4 File Offset: 0x000BF6D4
		public unsafe int m_CustomMaterialCommands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_CustomMaterialCommands);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_CustomMaterialCommands)) = value;
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x000C14F8 File Offset: 0x000BF6F8
		// (set) Token: 0x060028E8 RID: 10472 RVA: 0x000C1520 File Offset: 0x000BF720
		public unsafe ChainBuilderStats m_Stats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_Stats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_Stats)) = value;
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x000C1544 File Offset: 0x000BF744
		// (set) Token: 0x060028EA RID: 10474 RVA: 0x000C156C File Offset: 0x000BF76C
		public unsafe uint m_StatsElementsAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StatsElementsAdded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StatsElementsAdded)) = value;
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060028EB RID: 10475 RVA: 0x000C1590 File Offset: 0x000BF790
		// (set) Token: 0x060028EC RID: 10476 RVA: 0x000C15B8 File Offset: 0x000BF7B8
		public unsafe uint m_StatsElementsRemoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StatsElementsRemoved);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_StatsElementsRemoved)) = value;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060028ED RID: 10477 RVA: 0x000C15DC File Offset: 0x000BF7DC
		// (set) Token: 0x060028EE RID: 10478 RVA: 0x000C1610 File Offset: 0x000BF810
		public unsafe VisualElement m_FirstTextElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FirstTextElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FirstTextElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060028EF RID: 10479 RVA: 0x000C1638 File Offset: 0x000BF838
		// (set) Token: 0x060028F0 RID: 10480 RVA: 0x000C166C File Offset: 0x000BF86C
		public unsafe UnityEngine.UIElements.UIR.Implementation.UIRTextUpdatePainter m_TextUpdatePainter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextUpdatePainter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.Implementation.UIRTextUpdatePainter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextUpdatePainter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060028F1 RID: 10481 RVA: 0x000C1694 File Offset: 0x000BF894
		// (set) Token: 0x060028F2 RID: 10482 RVA: 0x000C16BC File Offset: 0x000BF8BC
		public unsafe int m_TextElementCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextElementCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextElementCount)) = value;
			}
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060028F3 RID: 10483 RVA: 0x000C16E0 File Offset: 0x000BF8E0
		// (set) Token: 0x060028F4 RID: 10484 RVA: 0x000C1708 File Offset: 0x000BF908
		public unsafe int m_DirtyTextStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTextStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTextStartIndex)) = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060028F5 RID: 10485 RVA: 0x000C172C File Offset: 0x000BF92C
		// (set) Token: 0x060028F6 RID: 10486 RVA: 0x000C1754 File Offset: 0x000BF954
		public unsafe int m_DirtyTextRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTextRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_DirtyTextRemaining)) = value;
			}
		}

		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060028F7 RID: 10487 RVA: 0x000C1778 File Offset: 0x000BF978
		// (set) Token: 0x060028F8 RID: 10488 RVA: 0x000C17A0 File Offset: 0x000BF9A0
		public unsafe bool m_FontWasReset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FontWasReset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_FontWasReset)) = value;
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060028F9 RID: 10489 RVA: 0x000C17C4 File Offset: 0x000BF9C4
		// (set) Token: 0x060028FA RID: 10490 RVA: 0x000C17F8 File Offset: 0x000BF9F8
		public unsafe Dictionary<VisualElement, Vector2> m_LastGroupTransformElementScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_LastGroupTransformElementScale);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<VisualElement, Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_LastGroupTransformElementScale), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x000C1820 File Offset: 0x000BFA20
		// (set) Token: 0x060028FC RID: 10492 RVA: 0x000C1854 File Offset: 0x000BFA54
		public unsafe TextureRegistry m_TextureRegistry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextureRegistry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_m_TextureRegistry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x000C187C File Offset: 0x000BFA7C
		// (set) Token: 0x060028FE RID: 10494 RVA: 0x000C189A File Offset: 0x000BFA9A
		public unsafe static ProfilerMarker s_MarkerProcess
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerProcess, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerProcess, (void*)(&value));
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060028FF RID: 10495 RVA: 0x000C18AC File Offset: 0x000BFAAC
		// (set) Token: 0x06002900 RID: 10496 RVA: 0x000C18CA File Offset: 0x000BFACA
		public unsafe static ProfilerMarker s_MarkerClipProcessing
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerClipProcessing, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerClipProcessing, (void*)(&value));
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x06002901 RID: 10497 RVA: 0x000C18DC File Offset: 0x000BFADC
		// (set) Token: 0x06002902 RID: 10498 RVA: 0x000C18FA File Offset: 0x000BFAFA
		public unsafe static ProfilerMarker s_MarkerOpacityProcessing
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerOpacityProcessing, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerOpacityProcessing, (void*)(&value));
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x06002903 RID: 10499 RVA: 0x000C190C File Offset: 0x000BFB0C
		// (set) Token: 0x06002904 RID: 10500 RVA: 0x000C192A File Offset: 0x000BFB2A
		public unsafe static ProfilerMarker s_MarkerColorsProcessing
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerColorsProcessing, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerColorsProcessing, (void*)(&value));
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x000C193C File Offset: 0x000BFB3C
		// (set) Token: 0x06002906 RID: 10502 RVA: 0x000C195A File Offset: 0x000BFB5A
		public unsafe static ProfilerMarker s_MarkerTransformProcessing
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerTransformProcessing, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerTransformProcessing, (void*)(&value));
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x000C196C File Offset: 0x000BFB6C
		// (set) Token: 0x06002908 RID: 10504 RVA: 0x000C198A File Offset: 0x000BFB8A
		public unsafe static ProfilerMarker s_MarkerVisualsProcessing
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerVisualsProcessing, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerVisualsProcessing, (void*)(&value));
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x000C199C File Offset: 0x000BFB9C
		// (set) Token: 0x0600290A RID: 10506 RVA: 0x000C19BA File Offset: 0x000BFBBA
		public unsafe static ProfilerMarker s_MarkerTextRegen
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_s_MarkerTextRegen, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_s_MarkerTextRegen, (void*)(&value));
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x000C19CC File Offset: 0x000BFBCC
		// (set) Token: 0x0600290C RID: 10508 RVA: 0x000C19F4 File Offset: 0x000BFBF4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x0600290D RID: 10509 RVA: 0x000C1A18 File Offset: 0x000BFC18
		// (set) Token: 0x0600290E RID: 10510 RVA: 0x000C1A43 File Offset: 0x000BFC43
		public unsafe static Action OnPreRender
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RenderChain.NativeFieldInfoPtr_OnPreRender, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderChain.NativeFieldInfoPtr_OnPreRender, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x0600290F RID: 10511 RVA: 0x000C1A58 File Offset: 0x000BFC58
		// (set) Token: 0x06002910 RID: 10512 RVA: 0x000C1A8C File Offset: 0x000BFC8C
		public unsafe BaseVisualElementPanel field_Private_BaseVisualElementPanel_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseVisualElementPanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x06002911 RID: 10513 RVA: 0x000C1AB4 File Offset: 0x000BFCB4
		// (set) Token: 0x06002912 RID: 10514 RVA: 0x000C1AE8 File Offset: 0x000BFCE8
		public unsafe UIRenderDevice field_Private_UIRenderDevice_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_UIRenderDevice_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRenderDevice>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_UIRenderDevice_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x06002913 RID: 10515 RVA: 0x000C1B10 File Offset: 0x000BFD10
		// (set) Token: 0x06002914 RID: 10516 RVA: 0x000C1B44 File Offset: 0x000BFD44
		public unsafe AtlasBase field_Private_AtlasBase_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_AtlasBase_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_AtlasBase_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x000C1B6C File Offset: 0x000BFD6C
		// (set) Token: 0x06002916 RID: 10518 RVA: 0x000C1BA0 File Offset: 0x000BFDA0
		public unsafe VectorImageManager field_Private_VectorImageManager_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_VectorImageManager_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImageManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_VectorImageManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x000C1BC8 File Offset: 0x000BFDC8
		// (set) Token: 0x06002918 RID: 10520 RVA: 0x000C1BFA File Offset: 0x000BFDFA
		public UIRVEShaderInfoAllocator shaderInfoAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_shaderInfoAllocator);
				return new UIRVEShaderInfoAllocator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_shaderInfoAllocator), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIRVEShaderInfoAllocator>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x000C1C30 File Offset: 0x000BFE30
		// (set) Token: 0x0600291A RID: 10522 RVA: 0x000C1C64 File Offset: 0x000BFE64
		public unsafe UnityEngine.UIElements.UIR.Implementation.UIRStylePainter field_Private_UIRStylePainter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_UIRStylePainter_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.UIR.Implementation.UIRStylePainter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_UIRStylePainter_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x000C1C8C File Offset: 0x000BFE8C
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x000C1CB4 File Offset: 0x000BFEB4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x0600291D RID: 10525 RVA: 0x000C1CD8 File Offset: 0x000BFED8
		// (set) Token: 0x0600291E RID: 10526 RVA: 0x000C1D00 File Offset: 0x000BFF00
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x0600291F RID: 10527 RVA: 0x000C1D24 File Offset: 0x000BFF24
		public RenderChainCommand firstCommand
		{
			get
			{
				return this.m_FirstCommand;
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x06002920 RID: 10528 RVA: 0x000C1D3C File Offset: 0x000BFF3C
		public ChainBuilderStats stats
		{
			get
			{
				return this.m_Stats;
			}
		}

		// Token: 0x04001C6E RID: 7278
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstCommand;

		// Token: 0x04001C6F RID: 7279
		private static readonly IntPtr NativeFieldInfoPtr_m_DirtyTracker;

		// Token: 0x04001C70 RID: 7280
		private static readonly IntPtr NativeFieldInfoPtr_m_CommandPool;

		// Token: 0x04001C71 RID: 7281
		private static readonly IntPtr NativeFieldInfoPtr_m_TexturePool;

		// Token: 0x04001C72 RID: 7282
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderNodesData;

		// Token: 0x04001C73 RID: 7283
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultShader;

		// Token: 0x04001C74 RID: 7284
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultWorldSpaceShader;

		// Token: 0x04001C75 RID: 7285
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultMat;

		// Token: 0x04001C76 RID: 7286
		private static readonly IntPtr NativeFieldInfoPtr_m_DefaultWorldSpaceMat;

		// Token: 0x04001C77 RID: 7287
		private static readonly IntPtr NativeFieldInfoPtr_m_BlockDirtyRegistration;

		// Token: 0x04001C78 RID: 7288
		private static readonly IntPtr NativeFieldInfoPtr_m_StaticIndex;

		// Token: 0x04001C79 RID: 7289
		private static readonly IntPtr NativeFieldInfoPtr_m_ActiveRenderNodes;

		// Token: 0x04001C7A RID: 7290
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomMaterialCommands;

		// Token: 0x04001C7B RID: 7291
		private static readonly IntPtr NativeFieldInfoPtr_m_Stats;

		// Token: 0x04001C7C RID: 7292
		private static readonly IntPtr NativeFieldInfoPtr_m_StatsElementsAdded;

		// Token: 0x04001C7D RID: 7293
		private static readonly IntPtr NativeFieldInfoPtr_m_StatsElementsRemoved;

		// Token: 0x04001C7E RID: 7294
		private static readonly IntPtr NativeFieldInfoPtr_m_FirstTextElement;

		// Token: 0x04001C7F RID: 7295
		private static readonly IntPtr NativeFieldInfoPtr_m_TextUpdatePainter;

		// Token: 0x04001C80 RID: 7296
		private static readonly IntPtr NativeFieldInfoPtr_m_TextElementCount;

		// Token: 0x04001C81 RID: 7297
		private static readonly IntPtr NativeFieldInfoPtr_m_DirtyTextStartIndex;

		// Token: 0x04001C82 RID: 7298
		private static readonly IntPtr NativeFieldInfoPtr_m_DirtyTextRemaining;

		// Token: 0x04001C83 RID: 7299
		private static readonly IntPtr NativeFieldInfoPtr_m_FontWasReset;

		// Token: 0x04001C84 RID: 7300
		private static readonly IntPtr NativeFieldInfoPtr_m_LastGroupTransformElementScale;

		// Token: 0x04001C85 RID: 7301
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureRegistry;

		// Token: 0x04001C86 RID: 7302
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerProcess;

		// Token: 0x04001C87 RID: 7303
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerClipProcessing;

		// Token: 0x04001C88 RID: 7304
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerOpacityProcessing;

		// Token: 0x04001C89 RID: 7305
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerColorsProcessing;

		// Token: 0x04001C8A RID: 7306
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerTransformProcessing;

		// Token: 0x04001C8B RID: 7307
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerVisualsProcessing;

		// Token: 0x04001C8C RID: 7308
		private static readonly IntPtr NativeFieldInfoPtr_s_MarkerTextRegen;

		// Token: 0x04001C8D RID: 7309
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04001C8E RID: 7310
		private static readonly IntPtr NativeFieldInfoPtr_OnPreRender;

		// Token: 0x04001C8F RID: 7311
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BaseVisualElementPanel_0;

		// Token: 0x04001C90 RID: 7312
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UIRenderDevice_0;

		// Token: 0x04001C91 RID: 7313
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_AtlasBase_0;

		// Token: 0x04001C92 RID: 7314
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VectorImageManager_0;

		// Token: 0x04001C93 RID: 7315
		private static readonly IntPtr NativeFieldInfoPtr_shaderInfoAllocator;

		// Token: 0x04001C94 RID: 7316
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UIRStylePainter_0;

		// Token: 0x04001C95 RID: 7317
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04001C96 RID: 7318
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x04001C97 RID: 7319
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BaseVisualElementPanel_0;

		// Token: 0x04001C98 RID: 7320
		private static readonly IntPtr NativeMethodInfoPtr_Constructor_Private_Void_BaseVisualElementPanel_UIRenderDevice_AtlasBase_VectorImageManager_0;

		// Token: 0x04001C99 RID: 7321
		private static readonly IntPtr NativeMethodInfoPtr_Destructor_Private_Void_0;

		// Token: 0x04001C9A RID: 7322
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Protected_get_Boolean_0;

		// Token: 0x04001C9B RID: 7323
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x04001C9C RID: 7324
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04001C9D RID: 7325
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Void_Boolean_0;

		// Token: 0x04001C9E RID: 7326
		private static readonly IntPtr NativeMethodInfoPtr_ProcessChanges_Public_Void_0;

		// Token: 0x04001C9F RID: 7327
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Void_0;

		// Token: 0x04001CA0 RID: 7328
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTextRegen_Private_Void_Boolean_0;

		// Token: 0x04001CA1 RID: 7329
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnChildAdded_Public_Void_VisualElement_0;

		// Token: 0x04001CA2 RID: 7330
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnChildrenReordered_Public_Void_VisualElement_0;

		// Token: 0x04001CA3 RID: 7331
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnChildRemoving_Public_Void_VisualElement_0;

		// Token: 0x04001CA4 RID: 7332
		private static readonly IntPtr NativeMethodInfoPtr_StopTrackingGroupTransformElement_Public_Void_VisualElement_0;

		// Token: 0x04001CA5 RID: 7333
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnRenderHintsChanged_Public_Void_VisualElement_0;

		// Token: 0x04001CA6 RID: 7334
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnClippingChanged_Public_Void_VisualElement_Boolean_0;

		// Token: 0x04001CA7 RID: 7335
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnOpacityChanged_Public_Void_VisualElement_Boolean_0;

		// Token: 0x04001CA8 RID: 7336
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnColorChanged_Public_Void_VisualElement_0;

		// Token: 0x04001CA9 RID: 7337
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnTransformOrSizeChanged_Public_Void_VisualElement_Boolean_Boolean_0;

		// Token: 0x04001CAA RID: 7338
		private static readonly IntPtr NativeMethodInfoPtr_UIEOnVisualsChanged_Public_Void_VisualElement_Boolean_0;

		// Token: 0x04001CAB RID: 7339
		private static readonly IntPtr NativeMethodInfoPtr_get_panel_Internal_get_BaseVisualElementPanel_0;

		// Token: 0x04001CAC RID: 7340
		private static readonly IntPtr NativeMethodInfoPtr_set_panel_Private_set_Void_BaseVisualElementPanel_0;

		// Token: 0x04001CAD RID: 7341
		private static readonly IntPtr NativeMethodInfoPtr_get_device_Internal_get_UIRenderDevice_0;

		// Token: 0x04001CAE RID: 7342
		private static readonly IntPtr NativeMethodInfoPtr_set_device_Private_set_Void_UIRenderDevice_0;

		// Token: 0x04001CAF RID: 7343
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Internal_get_AtlasBase_0;

		// Token: 0x04001CB0 RID: 7344
		private static readonly IntPtr NativeMethodInfoPtr_set_atlas_Private_set_Void_AtlasBase_0;

		// Token: 0x04001CB1 RID: 7345
		private static readonly IntPtr NativeMethodInfoPtr_get_vectorImageManager_Internal_get_VectorImageManager_0;

		// Token: 0x04001CB2 RID: 7346
		private static readonly IntPtr NativeMethodInfoPtr_set_vectorImageManager_Private_set_Void_VectorImageManager_0;

		// Token: 0x04001CB3 RID: 7347
		private static readonly IntPtr NativeMethodInfoPtr_get_painter_Internal_get_UIRStylePainter_0;

		// Token: 0x04001CB4 RID: 7348
		private static readonly IntPtr NativeMethodInfoPtr_set_painter_Private_set_Void_UIRStylePainter_0;

		// Token: 0x04001CB5 RID: 7349
		private static readonly IntPtr NativeMethodInfoPtr_get_drawStats_Internal_get_Boolean_0;

		// Token: 0x04001CB6 RID: 7350
		private static readonly IntPtr NativeMethodInfoPtr_set_drawStats_Internal_set_Void_Boolean_0;

		// Token: 0x04001CB7 RID: 7351
		private static readonly IntPtr NativeMethodInfoPtr_get_drawInCameras_Internal_get_Boolean_0;

		// Token: 0x04001CB8 RID: 7352
		private static readonly IntPtr NativeMethodInfoPtr_set_drawInCameras_Private_set_Void_Boolean_0;

		// Token: 0x04001CB9 RID: 7353
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultShader_Internal_set_Void_Shader_0;

		// Token: 0x04001CBA RID: 7354
		private static readonly IntPtr NativeMethodInfoPtr_set_defaultWorldSpaceShader_Internal_set_Void_Shader_0;

		// Token: 0x04001CBB RID: 7355
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardMaterial_Internal_Material_0;

		// Token: 0x04001CBC RID: 7356
		private static readonly IntPtr NativeMethodInfoPtr_GetStandardWorldSpaceMaterial_Internal_Material_0;

		// Token: 0x04001CBD RID: 7357
		private static readonly IntPtr NativeMethodInfoPtr_EnsureFitsDepth_Internal_Void_Int32_0;

		// Token: 0x04001CBE RID: 7358
		private static readonly IntPtr NativeMethodInfoPtr_ChildWillBeRemoved_Internal_Void_VisualElement_0;

		// Token: 0x04001CBF RID: 7359
		private static readonly IntPtr NativeMethodInfoPtr_AllocCommand_Internal_RenderChainCommand_0;

		// Token: 0x04001CC0 RID: 7360
		private static readonly IntPtr NativeMethodInfoPtr_FreeCommand_Internal_Void_RenderChainCommand_0;

		// Token: 0x04001CC1 RID: 7361
		private static readonly IntPtr NativeMethodInfoPtr_OnRenderCommandAdded_Internal_Void_RenderChainCommand_0;

		// Token: 0x04001CC2 RID: 7362
		private static readonly IntPtr NativeMethodInfoPtr_OnRenderCommandsRemoved_Internal_Void_RenderChainCommand_RenderChainCommand_0;

		// Token: 0x04001CC3 RID: 7363
		private static readonly IntPtr NativeMethodInfoPtr_AddTextElement_Internal_Void_VisualElement_0;

		// Token: 0x04001CC4 RID: 7364
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTextElement_Internal_Void_VisualElement_0;

		// Token: 0x04001CC5 RID: 7365
		private static readonly IntPtr NativeMethodInfoPtr_OnGroupTransformElementChangedTransform_Internal_Void_VisualElement_0;

		// Token: 0x04001CC6 RID: 7366
		private static readonly IntPtr NativeMethodInfoPtr_AccessRenderNodeData_Private_Static_RenderNodeData_IntPtr_0;

		// Token: 0x04001CC7 RID: 7367
		private static readonly IntPtr NativeMethodInfoPtr_OnRenderNodeExecute_Private_Static_Void_IntPtr_0;

		// Token: 0x04001CC8 RID: 7368
		private static readonly IntPtr NativeMethodInfoPtr_OnRegisterIntermediateRenderers_Private_Static_Void_Camera_0;

		// Token: 0x04001CC9 RID: 7369
		private static readonly IntPtr NativeMethodInfoPtr_OnRegisterIntermediateRendererMat_Private_Static_Void_BaseRuntimePanel_RenderChain_byref_RenderNodeData_Camera_Int32_0;

		// Token: 0x04001CCA RID: 7370
		private static readonly IntPtr NativeMethodInfoPtr_RepaintTexturedElements_Internal_Void_0;

		// Token: 0x04001CCB RID: 7371
		private static readonly IntPtr NativeMethodInfoPtr_OnFontReset_Private_Void_Font_0;

		// Token: 0x04001CCC RID: 7372
		private static readonly IntPtr NativeMethodInfoPtr_AppendTexture_Public_Void_VisualElement_Texture_TextureId_Boolean_0;

		// Token: 0x04001CCD RID: 7373
		private static readonly IntPtr NativeMethodInfoPtr_ResetTextures_Public_Void_VisualElement_0;

		// Token: 0x04001CCE RID: 7374
		private static readonly IntPtr NativeMethodInfoPtr_DrawStats_Private_Void_0;

		// Token: 0x04001CCF RID: 7375
		private static readonly IntPtr NativeMethodInfoPtr_GetFirstElementInPanel_Private_Static_VisualElement_VisualElement_0;

		// Token: 0x0200030A RID: 778
		public sealed class DepthOrderedDirtyTracking : ValueType
		{
			// Token: 0x06002923 RID: 10531 RVA: 0x000C1D84 File Offset: 0x000BFF84
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 665878, RefRangeEnd = 665879, XrefRangeStart = 665869, XrefRangeEnd = 665878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EnsureFits(int maxDepth)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref maxDepth;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_EnsureFits_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002924 RID: 10532 RVA: 0x000C1DE0 File Offset: 0x000BFFE0
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 665893, RefRangeEnd = 665905, XrefRangeStart = 665879, XrefRangeEnd = 665893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RegisterDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypes, RenderDataDirtyTypeClasses dirtyTypeClass)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyTypes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyTypeClass;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_RegisterDirty_Public_Void_VisualElement_RenderDataDirtyTypes_RenderDataDirtyTypeClasses_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002925 RID: 10533 RVA: 0x000C1E64 File Offset: 0x000C0064
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 665929, RefRangeEnd = 665935, XrefRangeStart = 665905, XrefRangeEnd = 665929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ClearDirty(VisualElement ve, RenderDataDirtyTypes dirtyTypesInverse)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dirtyTypesInverse;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_ClearDirty_Public_Void_VisualElement_RenderDataDirtyTypes_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002926 RID: 10534 RVA: 0x000C1ED8 File Offset: 0x000C00D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 665936, RefRangeEnd = 665938, XrefRangeStart = 665935, XrefRangeEnd = 665936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002927 RID: 10535 RVA: 0x000C1F20 File Offset: 0x000C0120
			// Note: this type is marked as 'beforefieldinit'.
			static DepthOrderedDirtyTracking()
			{
				Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "DepthOrderedDirtyTracking");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr);
				RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_heads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, "heads");
				RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_tails = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, "tails");
				RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_minDepths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, "minDepths");
				RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_maxDepths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, "maxDepths");
				RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_dirtyID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, "dirtyID");
				RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_EnsureFits_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, 100668057);
				RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_RegisterDirty_Public_Void_VisualElement_RenderDataDirtyTypes_RenderDataDirtyTypeClasses_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, 100668058);
				RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_ClearDirty_Public_Void_VisualElement_RenderDataDirtyTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, 100668059);
				RenderChain.DepthOrderedDirtyTracking.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr, 100668060);
			}

			// Token: 0x06002928 RID: 10536 RVA: 0x0000679C File Offset: 0x0000499C
			public DepthOrderedDirtyTracking(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06002929 RID: 10537 RVA: 0x000C1FFF File Offset: 0x000C01FF
			public DepthOrderedDirtyTracking()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChain.DepthOrderedDirtyTracking>.NativeClassPtr))
			{
			}

			// Token: 0x17000CCF RID: 3279
			// (get) Token: 0x0600292A RID: 10538 RVA: 0x000C2014 File Offset: 0x000C0214
			// (set) Token: 0x0600292B RID: 10539 RVA: 0x000C2048 File Offset: 0x000C0248
			public unsafe List<VisualElement> heads
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_heads);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_heads), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD0 RID: 3280
			// (get) Token: 0x0600292C RID: 10540 RVA: 0x000C2070 File Offset: 0x000C0270
			// (set) Token: 0x0600292D RID: 10541 RVA: 0x000C20A4 File Offset: 0x000C02A4
			public unsafe List<VisualElement> tails
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_tails);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VisualElement>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_tails), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD1 RID: 3281
			// (get) Token: 0x0600292E RID: 10542 RVA: 0x000C20CC File Offset: 0x000C02CC
			// (set) Token: 0x0600292F RID: 10543 RVA: 0x000C2100 File Offset: 0x000C0300
			public unsafe Il2CppStructArray<int> minDepths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_minDepths);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_minDepths), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD2 RID: 3282
			// (get) Token: 0x06002930 RID: 10544 RVA: 0x000C2128 File Offset: 0x000C0328
			// (set) Token: 0x06002931 RID: 10545 RVA: 0x000C215C File Offset: 0x000C035C
			public unsafe Il2CppStructArray<int> maxDepths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_maxDepths);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_maxDepths), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD3 RID: 3283
			// (get) Token: 0x06002932 RID: 10546 RVA: 0x000C2184 File Offset: 0x000C0384
			// (set) Token: 0x06002933 RID: 10547 RVA: 0x000C21AC File Offset: 0x000C03AC
			public unsafe uint dirtyID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_dirtyID);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.DepthOrderedDirtyTracking.NativeFieldInfoPtr_dirtyID)) = value;
				}
			}

			// Token: 0x04001CD0 RID: 7376
			private static readonly IntPtr NativeFieldInfoPtr_heads;

			// Token: 0x04001CD1 RID: 7377
			private static readonly IntPtr NativeFieldInfoPtr_tails;

			// Token: 0x04001CD2 RID: 7378
			private static readonly IntPtr NativeFieldInfoPtr_minDepths;

			// Token: 0x04001CD3 RID: 7379
			private static readonly IntPtr NativeFieldInfoPtr_maxDepths;

			// Token: 0x04001CD4 RID: 7380
			private static readonly IntPtr NativeFieldInfoPtr_dirtyID;

			// Token: 0x04001CD5 RID: 7381
			private static readonly IntPtr NativeMethodInfoPtr_EnsureFits_Public_Void_Int32_0;

			// Token: 0x04001CD6 RID: 7382
			private static readonly IntPtr NativeMethodInfoPtr_RegisterDirty_Public_Void_VisualElement_RenderDataDirtyTypes_RenderDataDirtyTypeClasses_0;

			// Token: 0x04001CD7 RID: 7383
			private static readonly IntPtr NativeMethodInfoPtr_ClearDirty_Public_Void_VisualElement_RenderDataDirtyTypes_0;

			// Token: 0x04001CD8 RID: 7384
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;
		}

		// Token: 0x0200030B RID: 779
		[StructLayout(2)]
		public struct RenderChainStaticIndexAllocator
		{
			// Token: 0x06002934 RID: 10548 RVA: 0x000C21D0 File Offset: 0x000C03D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665938, XrefRangeEnd = 665953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int AllocateIndex(RenderChain renderChain)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderChain);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_AllocateIndex_Public_Static_Int32_RenderChain_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002935 RID: 10549 RVA: 0x000C2228 File Offset: 0x000C0428
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665953, XrefRangeEnd = 665972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FreeIndex(int index)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_FreeIndex_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002936 RID: 10550 RVA: 0x000C2270 File Offset: 0x000C0470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665972, XrefRangeEnd = 665980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static RenderChain AccessIndex(int index)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_AccessIndex_Public_Static_RenderChain_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderChain>(intPtr3) : null;
				}
			}

			// Token: 0x06002937 RID: 10551 RVA: 0x000C22CC File Offset: 0x000C04CC
			// Note: this type is marked as 'beforefieldinit'.
			static RenderChainStaticIndexAllocator()
			{
				Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "RenderChainStaticIndexAllocator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr);
				RenderChain.RenderChainStaticIndexAllocator.NativeFieldInfoPtr_renderChains = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr, "renderChains");
				RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_AllocateIndex_Public_Static_Int32_RenderChain_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr, 100668061);
				RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_FreeIndex_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr, 100668062);
				RenderChain.RenderChainStaticIndexAllocator.NativeMethodInfoPtr_AccessIndex_Public_Static_RenderChain_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr, 100668063);
			}

			// Token: 0x06002938 RID: 10552 RVA: 0x000C2347 File Offset: 0x000C0547
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderChain.RenderChainStaticIndexAllocator>.NativeClassPtr, ref this));
			}

			// Token: 0x17000CD4 RID: 3284
			// (get) Token: 0x06002939 RID: 10553 RVA: 0x000C235C File Offset: 0x000C055C
			// (set) Token: 0x0600293A RID: 10554 RVA: 0x000C2387 File Offset: 0x000C0587
			public unsafe static List<RenderChain> renderChains
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderChain.RenderChainStaticIndexAllocator.NativeFieldInfoPtr_renderChains, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RenderChain>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderChain.RenderChainStaticIndexAllocator.NativeFieldInfoPtr_renderChains, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001CD9 RID: 7385
			private static readonly IntPtr NativeFieldInfoPtr_renderChains;

			// Token: 0x04001CDA RID: 7386
			private static readonly IntPtr NativeMethodInfoPtr_AllocateIndex_Public_Static_Int32_RenderChain_0;

			// Token: 0x04001CDB RID: 7387
			private static readonly IntPtr NativeMethodInfoPtr_FreeIndex_Public_Static_Void_Int32_0;

			// Token: 0x04001CDC RID: 7388
			private static readonly IntPtr NativeMethodInfoPtr_AccessIndex_Public_Static_RenderChain_Int32_0;
		}

		// Token: 0x0200030C RID: 780
		public sealed class RenderNodeData : ValueType
		{
			// Token: 0x0600293B RID: 10555 RVA: 0x000C239C File Offset: 0x000C059C
			// Note: this type is marked as 'beforefieldinit'.
			static RenderNodeData()
			{
				Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "RenderNodeData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr);
				RenderChain.RenderNodeData.NativeFieldInfoPtr_standardMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "standardMaterial");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_initialMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "initialMaterial");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_matPropBlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "matPropBlock");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_firstCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "firstCommand");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "device");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_vectorAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "vectorAtlas");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_shaderInfoAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "shaderInfoAtlas");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_dpiScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "dpiScale");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_transformConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "transformConstants");
				RenderChain.RenderNodeData.NativeFieldInfoPtr_clipRectConstants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr, "clipRectConstants");
			}

			// Token: 0x0600293C RID: 10556 RVA: 0x0000679C File Offset: 0x0000499C
			public RenderNodeData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600293D RID: 10557 RVA: 0x000C248F File Offset: 0x000C068F
			public RenderNodeData()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChain.RenderNodeData>.NativeClassPtr))
			{
			}

			// Token: 0x17000CD5 RID: 3285
			// (get) Token: 0x0600293E RID: 10558 RVA: 0x000C24A4 File Offset: 0x000C06A4
			// (set) Token: 0x0600293F RID: 10559 RVA: 0x000C24D8 File Offset: 0x000C06D8
			public unsafe Material standardMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_standardMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_standardMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD6 RID: 3286
			// (get) Token: 0x06002940 RID: 10560 RVA: 0x000C2500 File Offset: 0x000C0700
			// (set) Token: 0x06002941 RID: 10561 RVA: 0x000C2534 File Offset: 0x000C0734
			public unsafe Material initialMaterial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_initialMaterial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_initialMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD7 RID: 3287
			// (get) Token: 0x06002942 RID: 10562 RVA: 0x000C255C File Offset: 0x000C075C
			// (set) Token: 0x06002943 RID: 10563 RVA: 0x000C2590 File Offset: 0x000C0790
			public unsafe MaterialPropertyBlock matPropBlock
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_matPropBlock);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MaterialPropertyBlock>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_matPropBlock), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD8 RID: 3288
			// (get) Token: 0x06002944 RID: 10564 RVA: 0x000C25B8 File Offset: 0x000C07B8
			// (set) Token: 0x06002945 RID: 10565 RVA: 0x000C25EC File Offset: 0x000C07EC
			public unsafe RenderChainCommand firstCommand
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_firstCommand);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_firstCommand), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CD9 RID: 3289
			// (get) Token: 0x06002946 RID: 10566 RVA: 0x000C2614 File Offset: 0x000C0814
			// (set) Token: 0x06002947 RID: 10567 RVA: 0x000C2648 File Offset: 0x000C0848
			public unsafe UIRenderDevice device
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_device);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIRenderDevice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_device), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CDA RID: 3290
			// (get) Token: 0x06002948 RID: 10568 RVA: 0x000C2670 File Offset: 0x000C0870
			// (set) Token: 0x06002949 RID: 10569 RVA: 0x000C26A4 File Offset: 0x000C08A4
			public unsafe Texture vectorAtlas
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_vectorAtlas);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_vectorAtlas), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CDB RID: 3291
			// (get) Token: 0x0600294A RID: 10570 RVA: 0x000C26CC File Offset: 0x000C08CC
			// (set) Token: 0x0600294B RID: 10571 RVA: 0x000C2700 File Offset: 0x000C0900
			public unsafe Texture shaderInfoAtlas
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_shaderInfoAtlas);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_shaderInfoAtlas), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CDC RID: 3292
			// (get) Token: 0x0600294C RID: 10572 RVA: 0x000C2728 File Offset: 0x000C0928
			// (set) Token: 0x0600294D RID: 10573 RVA: 0x000C2750 File Offset: 0x000C0950
			public unsafe float dpiScale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_dpiScale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_dpiScale)) = value;
				}
			}

			// Token: 0x17000CDD RID: 3293
			// (get) Token: 0x0600294E RID: 10574 RVA: 0x000C2774 File Offset: 0x000C0974
			// (set) Token: 0x0600294F RID: 10575 RVA: 0x000C27A8 File Offset: 0x000C09A8
			public unsafe NativeSlice<Transform3x4> transformConstants
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_transformConstants);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeSlice<Transform3x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_transformConstants), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CDE RID: 3294
			// (get) Token: 0x06002950 RID: 10576 RVA: 0x000C27D0 File Offset: 0x000C09D0
			// (set) Token: 0x06002951 RID: 10577 RVA: 0x000C2804 File Offset: 0x000C0A04
			public unsafe NativeSlice<Vector4> clipRectConstants
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_clipRectConstants);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeSlice<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderChain.RenderNodeData.NativeFieldInfoPtr_clipRectConstants), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001CDD RID: 7389
			private static readonly IntPtr NativeFieldInfoPtr_standardMaterial;

			// Token: 0x04001CDE RID: 7390
			private static readonly IntPtr NativeFieldInfoPtr_initialMaterial;

			// Token: 0x04001CDF RID: 7391
			private static readonly IntPtr NativeFieldInfoPtr_matPropBlock;

			// Token: 0x04001CE0 RID: 7392
			private static readonly IntPtr NativeFieldInfoPtr_firstCommand;

			// Token: 0x04001CE1 RID: 7393
			private static readonly IntPtr NativeFieldInfoPtr_device;

			// Token: 0x04001CE2 RID: 7394
			private static readonly IntPtr NativeFieldInfoPtr_vectorAtlas;

			// Token: 0x04001CE3 RID: 7395
			private static readonly IntPtr NativeFieldInfoPtr_shaderInfoAtlas;

			// Token: 0x04001CE4 RID: 7396
			private static readonly IntPtr NativeFieldInfoPtr_dpiScale;

			// Token: 0x04001CE5 RID: 7397
			private static readonly IntPtr NativeFieldInfoPtr_transformConstants;

			// Token: 0x04001CE6 RID: 7398
			private static readonly IntPtr NativeFieldInfoPtr_clipRectConstants;
		}

		// Token: 0x0200030D RID: 781
		[ObfuscatedName("UnityEngine.UIElements.UIR.RenderChain/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique : Object
		{
			// Token: 0x06002952 RID: 10578 RVA: 0x000C282C File Offset: 0x000C0A2C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002953 RID: 10579 RVA: 0x000C2878 File Offset: 0x000C0A78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 665980, XrefRangeEnd = 665984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RenderChainCommand __ctor_b__37_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr___ctor_b__37_0_Internal_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RenderChainCommand>(intPtr3) : null;
			}

			// Token: 0x06002954 RID: 10580 RVA: 0x000C28D0 File Offset: 0x000C0AD0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__37_1(RenderChainCommand cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr___ctor_b__37_1_Internal_Void_RenderChainCommand_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06002955 RID: 10581 RVA: 0x000C292C File Offset: 0x000C0B2C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique()
			{
				Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderChain>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr);
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, "<>9");
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, "<>9__37_0");
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, "<>9__37_1");
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, 100668066);
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr___ctor_b__37_0_Internal_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, 100668067);
				RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeMethodInfoPtr___ctor_b__37_1_Internal_Void_RenderChainCommand_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>.NativeClassPtr, 100668068);
			}

			// Token: 0x06002956 RID: 10582 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000CDF RID: 3295
			// (get) Token: 0x06002957 RID: 10583 RVA: 0x000C29D0 File Offset: 0x000C0BD0
			// (set) Token: 0x06002958 RID: 10584 RVA: 0x000C29FB File Offset: 0x000C0BFB
			public unsafe static RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CE0 RID: 3296
			// (get) Token: 0x06002959 RID: 10585 RVA: 0x000C2A10 File Offset: 0x000C0C10
			// (set) Token: 0x0600295A RID: 10586 RVA: 0x000C2A3B File Offset: 0x000C0C3B
			public unsafe static Func<RenderChainCommand> __9__37_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RenderChainCommand>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000CE1 RID: 3297
			// (get) Token: 0x0600295B RID: 10587 RVA: 0x000C2A50 File Offset: 0x000C0C50
			// (set) Token: 0x0600295C RID: 10588 RVA: 0x000C2A7B File Offset: 0x000C0C7B
			public unsafe static Action<RenderChainCommand> __9__37_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<RenderChainCommand>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderChain.ObjectCompilerGeneratedNPrivateSealedObFu1ReAc1ReUnique.NativeFieldInfoPtr___9__37_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001CE7 RID: 7399
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001CE8 RID: 7400
			private static readonly IntPtr NativeFieldInfoPtr___9__37_0;

			// Token: 0x04001CE9 RID: 7401
			private static readonly IntPtr NativeFieldInfoPtr___9__37_1;

			// Token: 0x04001CEA RID: 7402
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001CEB RID: 7403
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__37_0_Internal_RenderChainCommand_0;

			// Token: 0x04001CEC RID: 7404
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__37_1_Internal_Void_RenderChainCommand_0;
		}

		// Token: 0x0200030E RID: 782
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
