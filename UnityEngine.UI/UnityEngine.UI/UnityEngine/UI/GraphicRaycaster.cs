using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200001E RID: 30
	public class GraphicRaycaster : BaseRaycaster
	{
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000231 RID: 561 RVA: 0x0000C6D8 File Offset: 0x0000A8D8
		public unsafe override int sortOrderPriority
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991285, XrefRangeEnd = 991291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicRaycaster.NativeMethodInfoPtr_get_sortOrderPriority_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000232 RID: 562 RVA: 0x0000C734 File Offset: 0x0000A934
		public unsafe override int renderOrderPriority
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991291, XrefRangeEnd = 991298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicRaycaster.NativeMethodInfoPtr_get_renderOrderPriority_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000C790 File Offset: 0x0000A990
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000C7E0 File Offset: 0x0000A9E0
		public unsafe bool ignoreReversedGraphics
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_get_ignoreReversedGraphics_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_set_ignoreReversedGraphics_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000235 RID: 565 RVA: 0x0000C834 File Offset: 0x0000AA34
		// (set) Token: 0x06000236 RID: 566 RVA: 0x0000C884 File Offset: 0x0000AA84
		public unsafe GraphicRaycaster.BlockingObjects blockingObjects
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_get_blockingObjects_Public_get_BlockingObjects_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_set_blockingObjects_Public_set_Void_BlockingObjects_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000237 RID: 567 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
		// (set) Token: 0x06000238 RID: 568 RVA: 0x0000C928 File Offset: 0x0000AB28
		public unsafe LayerMask blockingMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_get_blockingMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_set_blockingMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C97C File Offset: 0x0000AB7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991298, XrefRangeEnd = 991308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicRaycaster()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000C9C8 File Offset: 0x0000ABC8
		public unsafe Canvas canvas
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 991316, RefRangeEnd = 991330, XrefRangeStart = 991308, XrefRangeEnd = 991316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_get_canvas_Private_get_Canvas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr3) : null;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000CA20 File Offset: 0x0000AC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991330, XrefRangeEnd = 991466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resultAppendList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicRaycaster.NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000CA9C File Offset: 0x0000AC9C
		public unsafe override Camera eventCamera
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991466, XrefRangeEnd = 991475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicRaycaster.NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000CB00 File Offset: 0x0000AD00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 991542, RefRangeEnd = 991543, XrefRangeStart = 991475, XrefRangeEnd = 991542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(canvas);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventCamera);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(foundGraphics);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.NativeMethodInfoPtr_Raycast_Private_Static_Void_Canvas_Camera_Vector2_IList_1_Graphic_List_1_Graphic_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000CBA8 File Offset: 0x0000ADA8
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicRaycaster()
		{
			Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "GraphicRaycaster");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr);
			GraphicRaycaster.NativeFieldInfoPtr_kNoEventMaskSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "kNoEventMaskSet");
			GraphicRaycaster.NativeFieldInfoPtr_m_IgnoreReversedGraphics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "m_IgnoreReversedGraphics");
			GraphicRaycaster.NativeFieldInfoPtr_m_BlockingObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "m_BlockingObjects");
			GraphicRaycaster.NativeFieldInfoPtr_m_BlockingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "m_BlockingMask");
			GraphicRaycaster.NativeFieldInfoPtr_m_Canvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "m_Canvas");
			GraphicRaycaster.NativeFieldInfoPtr_m_RaycastResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "m_RaycastResults");
			GraphicRaycaster.NativeFieldInfoPtr_s_SortedGraphics = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "s_SortedGraphics");
			GraphicRaycaster.NativeMethodInfoPtr_get_sortOrderPriority_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663582);
			GraphicRaycaster.NativeMethodInfoPtr_get_renderOrderPriority_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663583);
			GraphicRaycaster.NativeMethodInfoPtr_get_ignoreReversedGraphics_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663584);
			GraphicRaycaster.NativeMethodInfoPtr_set_ignoreReversedGraphics_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663585);
			GraphicRaycaster.NativeMethodInfoPtr_get_blockingObjects_Public_get_BlockingObjects_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663586);
			GraphicRaycaster.NativeMethodInfoPtr_set_blockingObjects_Public_set_Void_BlockingObjects_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663587);
			GraphicRaycaster.NativeMethodInfoPtr_get_blockingMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663588);
			GraphicRaycaster.NativeMethodInfoPtr_set_blockingMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663589);
			GraphicRaycaster.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663590);
			GraphicRaycaster.NativeMethodInfoPtr_get_canvas_Private_get_Canvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663591);
			GraphicRaycaster.NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663592);
			GraphicRaycaster.NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663593);
			GraphicRaycaster.NativeMethodInfoPtr_Raycast_Private_Static_Void_Canvas_Camera_Vector2_IList_1_Graphic_List_1_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, 100663594);
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000CD68 File Offset: 0x0000AF68
		public GraphicRaycaster(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000CD74 File Offset: 0x0000AF74
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000CD92 File Offset: 0x0000AF92
		public unsafe static int kNoEventMaskSet
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(GraphicRaycaster.NativeFieldInfoPtr_kNoEventMaskSet, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicRaycaster.NativeFieldInfoPtr_kNoEventMaskSet, (void*)(&value));
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CDA4 File Offset: 0x0000AFA4
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CDCC File Offset: 0x0000AFCC
		public unsafe bool m_IgnoreReversedGraphics
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_IgnoreReversedGraphics);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_IgnoreReversedGraphics)) = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000CDF0 File Offset: 0x0000AFF0
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000CE18 File Offset: 0x0000B018
		public unsafe GraphicRaycaster.BlockingObjects m_BlockingObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_BlockingObjects);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_BlockingObjects)) = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0000CE3C File Offset: 0x0000B03C
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0000CE64 File Offset: 0x0000B064
		public unsafe LayerMask m_BlockingMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_BlockingMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_BlockingMask)) = value;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0000CE88 File Offset: 0x0000B088
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public unsafe Canvas m_Canvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_Canvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Canvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_Canvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000CF18 File Offset: 0x0000B118
		public unsafe List<Graphic> m_RaycastResults
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_RaycastResults);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Graphic>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicRaycaster.NativeFieldInfoPtr_m_RaycastResults), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000CF40 File Offset: 0x0000B140
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000CF6B File Offset: 0x0000B16B
		public unsafe static List<Graphic> s_SortedGraphics
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GraphicRaycaster.NativeFieldInfoPtr_s_SortedGraphics, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Graphic>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GraphicRaycaster.NativeFieldInfoPtr_s_SortedGraphics, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_kNoEventMaskSet;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_m_IgnoreReversedGraphics;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_m_BlockingObjects;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeFieldInfoPtr_m_BlockingMask;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeFieldInfoPtr_m_Canvas;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_m_RaycastResults;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_s_SortedGraphics;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_get_sortOrderPriority_Public_Virtual_get_Int32_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_get_renderOrderPriority_Public_Virtual_get_Int32_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_get_ignoreReversedGraphics_Public_get_Boolean_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_set_ignoreReversedGraphics_Public_set_Void_Boolean_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_get_blockingObjects_Public_get_BlockingObjects_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_set_blockingObjects_Public_set_Void_BlockingObjects_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_get_blockingMask_Public_get_LayerMask_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_set_blockingMask_Public_set_Void_LayerMask_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_get_canvas_Private_get_Canvas_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Private_Static_Void_Canvas_Camera_Vector2_IList_1_Graphic_List_1_Graphic_0;

		// Token: 0x0200001F RID: 31
		public enum BlockingObjects
		{
			// Token: 0x040001B2 RID: 434
			None,
			// Token: 0x040001B3 RID: 435
			TwoD,
			// Token: 0x040001B4 RID: 436
			ThreeD,
			// Token: 0x040001B5 RID: 437
			All
		}

		// Token: 0x02000020 RID: 32
		[ObfuscatedName("UnityEngine.UI.GraphicRaycaster/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique : Object
		{
			// Token: 0x0600024E RID: 590 RVA: 0x0000CF80 File Offset: 0x0000B180
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600024F RID: 591 RVA: 0x0000CFCC File Offset: 0x0000B1CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 991280, XrefRangeEnd = 991285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Raycast_b__27_0(Graphic g1, Graphic g2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(g1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(g2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeMethodInfoPtr__Raycast_b__27_0_Internal_Int32_Graphic_Graphic_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000250 RID: 592 RVA: 0x0000D04C File Offset: 0x0000B24C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique()
			{
				Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GraphicRaycaster>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr);
				GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr, "<>9");
				GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr, "<>9__27_0");
				GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr, 100663597);
				GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeMethodInfoPtr__Raycast_b__27_0_Internal_Int32_Graphic_Graphic_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>.NativeClassPtr, 100663598);
			}

			// Token: 0x06000251 RID: 593 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000C1 RID: 193
			// (get) Token: 0x06000252 RID: 594 RVA: 0x0000D0C8 File Offset: 0x0000B2C8
			// (set) Token: 0x06000253 RID: 595 RVA: 0x0000D0F3 File Offset: 0x0000B2F3
			public unsafe static GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000C2 RID: 194
			// (get) Token: 0x06000254 RID: 596 RVA: 0x0000D108 File Offset: 0x0000B308
			// (set) Token: 0x06000255 RID: 597 RVA: 0x0000D133 File Offset: 0x0000B333
			public unsafe static Comparison<Graphic> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Graphic>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GraphicRaycaster.ObjectCompilerGeneratedNPrivateSealedObCo1GrUnique.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040001B6 RID: 438
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040001B7 RID: 439
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x040001B8 RID: 440
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040001B9 RID: 441
			private static readonly IntPtr NativeMethodInfoPtr__Raycast_b__27_0_Internal_Int32_Graphic_Graphic_0;
		}
	}
}
