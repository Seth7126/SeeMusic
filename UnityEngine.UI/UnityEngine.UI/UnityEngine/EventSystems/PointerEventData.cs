using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x0200009C RID: 156
	public class PointerEventData : BaseEventData
	{
		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000AD7 RID: 2775 RVA: 0x00038108 File Offset: 0x00036308
		// (set) Token: 0x06000AD8 RID: 2776 RVA: 0x00038160 File Offset: 0x00036360
		public unsafe GameObject pointerEnter
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerEnter_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerEnter_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000AD9 RID: 2777 RVA: 0x000381BC File Offset: 0x000363BC
		// (set) Token: 0x06000ADA RID: 2778 RVA: 0x00038214 File Offset: 0x00036414
		public unsafe GameObject lastPress
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_lastPress_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_lastPress_Private_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x00038270 File Offset: 0x00036470
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x000382C8 File Offset: 0x000364C8
		public unsafe GameObject rawPointerPress
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_rawPointerPress_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_rawPointerPress_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x00038324 File Offset: 0x00036524
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x0003837C File Offset: 0x0003657C
		public unsafe GameObject pointerDrag
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerDrag_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerDrag_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x000383D8 File Offset: 0x000365D8
		// (set) Token: 0x06000AE0 RID: 2784 RVA: 0x00038430 File Offset: 0x00036630
		public unsafe GameObject pointerClick
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerClick_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerClick_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x0003848C File Offset: 0x0003668C
		// (set) Token: 0x06000AE2 RID: 2786 RVA: 0x000384D8 File Offset: 0x000366D8
		public unsafe RaycastResult pointerCurrentRaycast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerCurrentRaycast_Public_get_RaycastResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RaycastResult(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005044, XrefRangeEnd = 1005045, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerCurrentRaycast_Public_set_Void_RaycastResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00038538 File Offset: 0x00036738
		// (set) Token: 0x06000AE4 RID: 2788 RVA: 0x00038584 File Offset: 0x00036784
		public unsafe RaycastResult pointerPressRaycast
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerPressRaycast_Public_get_RaycastResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RaycastResult(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005045, XrefRangeEnd = 1005046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerPressRaycast_Public_set_Void_RaycastResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x000385E4 File Offset: 0x000367E4
		// (set) Token: 0x06000AE6 RID: 2790 RVA: 0x00038634 File Offset: 0x00036834
		public unsafe bool eligibleForClick
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_eligibleForClick_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_eligibleForClick_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000AE7 RID: 2791 RVA: 0x00038688 File Offset: 0x00036888
		// (set) Token: 0x06000AE8 RID: 2792 RVA: 0x000386D8 File Offset: 0x000368D8
		public unsafe int pointerId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerId_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000AE9 RID: 2793 RVA: 0x0003872C File Offset: 0x0003692C
		// (set) Token: 0x06000AEA RID: 2794 RVA: 0x0003877C File Offset: 0x0003697C
		public unsafe Vector2 position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_position_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_position_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000AEB RID: 2795 RVA: 0x000387D0 File Offset: 0x000369D0
		// (set) Token: 0x06000AEC RID: 2796 RVA: 0x00038820 File Offset: 0x00036A20
		public unsafe Vector2 delta
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_delta_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_delta_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000AED RID: 2797 RVA: 0x00038874 File Offset: 0x00036A74
		// (set) Token: 0x06000AEE RID: 2798 RVA: 0x000388C4 File Offset: 0x00036AC4
		public unsafe Vector2 pressPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pressPosition_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pressPosition_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000AEF RID: 2799 RVA: 0x00038918 File Offset: 0x00036B18
		// (set) Token: 0x06000AF0 RID: 2800 RVA: 0x00038968 File Offset: 0x00036B68
		public unsafe Vector3 worldPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_worldPosition_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_worldPosition_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x000389BC File Offset: 0x00036BBC
		// (set) Token: 0x06000AF2 RID: 2802 RVA: 0x00038A0C File Offset: 0x00036C0C
		public unsafe Vector3 worldNormal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_worldNormal_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_worldNormal_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000AF3 RID: 2803 RVA: 0x00038A60 File Offset: 0x00036C60
		// (set) Token: 0x06000AF4 RID: 2804 RVA: 0x00038AB0 File Offset: 0x00036CB0
		public unsafe float clickTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_clickTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_clickTime_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00038B04 File Offset: 0x00036D04
		// (set) Token: 0x06000AF6 RID: 2806 RVA: 0x00038B54 File Offset: 0x00036D54
		public unsafe int clickCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624158, RefRangeEnd = 624159, XrefRangeStart = 624158, XrefRangeEnd = 624159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_clickCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00038BA8 File Offset: 0x00036DA8
		// (set) Token: 0x06000AF8 RID: 2808 RVA: 0x00038BF8 File Offset: 0x00036DF8
		public unsafe Vector2 scrollDelta
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_scrollDelta_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_scrollDelta_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x00038C4C File Offset: 0x00036E4C
		// (set) Token: 0x06000AFA RID: 2810 RVA: 0x00038C9C File Offset: 0x00036E9C
		public unsafe bool useDragThreshold
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_useDragThreshold_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_useDragThreshold_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00038CF0 File Offset: 0x00036EF0
		// (set) Token: 0x06000AFC RID: 2812 RVA: 0x00038D40 File Offset: 0x00036F40
		public unsafe bool dragging
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_dragging_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_dragging_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00038D94 File Offset: 0x00036F94
		// (set) Token: 0x06000AFE RID: 2814 RVA: 0x00038DE4 File Offset: 0x00036FE4
		public unsafe PointerEventData.InputButton button
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_button_Public_get_InputButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00038E38 File Offset: 0x00037038
		// (set) Token: 0x06000B00 RID: 2816 RVA: 0x00038E88 File Offset: 0x00037088
		public unsafe float pressure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pressure_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pressure_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000B01 RID: 2817 RVA: 0x00038EDC File Offset: 0x000370DC
		// (set) Token: 0x06000B02 RID: 2818 RVA: 0x00038F2C File Offset: 0x0003712C
		public unsafe float tangentialPressure
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_tangentialPressure_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_tangentialPressure_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000B03 RID: 2819 RVA: 0x00038F80 File Offset: 0x00037180
		// (set) Token: 0x06000B04 RID: 2820 RVA: 0x00038FD0 File Offset: 0x000371D0
		public unsafe float altitudeAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_altitudeAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_altitudeAngle_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000B05 RID: 2821 RVA: 0x00039024 File Offset: 0x00037224
		// (set) Token: 0x06000B06 RID: 2822 RVA: 0x00039074 File Offset: 0x00037274
		public unsafe float azimuthAngle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_azimuthAngle_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_azimuthAngle_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x000390C8 File Offset: 0x000372C8
		// (set) Token: 0x06000B08 RID: 2824 RVA: 0x00039118 File Offset: 0x00037318
		public unsafe float twist
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_twist_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_twist_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x0003916C File Offset: 0x0003736C
		// (set) Token: 0x06000B0A RID: 2826 RVA: 0x000391BC File Offset: 0x000373BC
		public unsafe Vector2 radius
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_radius_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_radius_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00039210 File Offset: 0x00037410
		// (set) Token: 0x06000B0C RID: 2828 RVA: 0x00039260 File Offset: 0x00037460
		public unsafe Vector2 radiusVariance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_radiusVariance_Public_get_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_radiusVariance_Public_set_Void_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000B0D RID: 2829 RVA: 0x000392B4 File Offset: 0x000374B4
		// (set) Token: 0x06000B0E RID: 2830 RVA: 0x00039304 File Offset: 0x00037504
		public unsafe bool fullyExited
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_fullyExited_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_fullyExited_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00039358 File Offset: 0x00037558
		// (set) Token: 0x06000B10 RID: 2832 RVA: 0x000393A8 File Offset: 0x000375A8
		public unsafe bool reentered
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_reentered_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_reentered_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x000393FC File Offset: 0x000375FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1005067, RefRangeEnd = 1005069, XrefRangeStart = 1005046, XrefRangeEnd = 1005067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerEventData(EventSystem eventSystem)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventSystem);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00039460 File Offset: 0x00037660
		[CallerCount(0)]
		public unsafe bool IsPointerMoving()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_IsPointerMoving_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x000394B0 File Offset: 0x000376B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1005069, RefRangeEnd = 1005070, XrefRangeStart = 1005069, XrefRangeEnd = 1005069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsScrolling()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_IsScrolling_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00039500 File Offset: 0x00037700
		public unsafe Camera enterEventCamera
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1005074, RefRangeEnd = 1005080, XrefRangeStart = 1005070, XrefRangeEnd = 1005074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_enterEventCamera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x00039558 File Offset: 0x00037758
		public unsafe Camera pressEventCamera
		{
			[CallerCount(56)]
			[CachedScanResults(RefRangeStart = 1005084, RefRangeEnd = 1005140, XrefRangeStart = 1005080, XrefRangeEnd = 1005084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pressEventCamera_Public_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x000395B0 File Offset: 0x000377B0
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00039608 File Offset: 0x00037808
		public unsafe GameObject pointerPress
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_get_pointerPress_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1005146, RefRangeEnd = 1005157, XrefRangeStart = 1005140, XrefRangeEnd = 1005146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerEventData.NativeMethodInfoPtr_set_pointerPress_Public_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00039664 File Offset: 0x00037864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1005157, XrefRangeEnd = 1005250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerEventData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x000396BC File Offset: 0x000378BC
		// Note: this type is marked as 'beforefieldinit'.
		static PointerEventData()
		{
			Il2CppClassPointerStore<PointerEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "PointerEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr);
			PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerEnter>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_m_PointerPress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "m_PointerPress");
			PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<lastPress>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<rawPointerPress>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerDrag>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerClick>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerCurrentRaycast>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerPressRaycast>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_hovered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "hovered");
			PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<eligibleForClick>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pointerId>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<position>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<delta>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pressPosition>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<worldPosition>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<worldNormal>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<clickTime>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<clickCount>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<scrollDelta>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<useDragThreshold>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<dragging>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_InputButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<button>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<pressure>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<tangentialPressure>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<altitudeAngle>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<azimuthAngle>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<twist>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<radius>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<radiusVariance>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<fullyExited>k__BackingField");
			PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, "<reentered>k__BackingField");
			PointerEventData.NativeMethodInfoPtr_get_pointerEnter_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664808);
			PointerEventData.NativeMethodInfoPtr_set_pointerEnter_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664809);
			PointerEventData.NativeMethodInfoPtr_get_lastPress_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664810);
			PointerEventData.NativeMethodInfoPtr_set_lastPress_Private_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664811);
			PointerEventData.NativeMethodInfoPtr_get_rawPointerPress_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664812);
			PointerEventData.NativeMethodInfoPtr_set_rawPointerPress_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664813);
			PointerEventData.NativeMethodInfoPtr_get_pointerDrag_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664814);
			PointerEventData.NativeMethodInfoPtr_set_pointerDrag_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664815);
			PointerEventData.NativeMethodInfoPtr_get_pointerClick_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664816);
			PointerEventData.NativeMethodInfoPtr_set_pointerClick_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664817);
			PointerEventData.NativeMethodInfoPtr_get_pointerCurrentRaycast_Public_get_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664818);
			PointerEventData.NativeMethodInfoPtr_set_pointerCurrentRaycast_Public_set_Void_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664819);
			PointerEventData.NativeMethodInfoPtr_get_pointerPressRaycast_Public_get_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664820);
			PointerEventData.NativeMethodInfoPtr_set_pointerPressRaycast_Public_set_Void_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664821);
			PointerEventData.NativeMethodInfoPtr_get_eligibleForClick_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664822);
			PointerEventData.NativeMethodInfoPtr_set_eligibleForClick_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664823);
			PointerEventData.NativeMethodInfoPtr_get_pointerId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664824);
			PointerEventData.NativeMethodInfoPtr_set_pointerId_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664825);
			PointerEventData.NativeMethodInfoPtr_get_position_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664826);
			PointerEventData.NativeMethodInfoPtr_set_position_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664827);
			PointerEventData.NativeMethodInfoPtr_get_delta_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664828);
			PointerEventData.NativeMethodInfoPtr_set_delta_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664829);
			PointerEventData.NativeMethodInfoPtr_get_pressPosition_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664830);
			PointerEventData.NativeMethodInfoPtr_set_pressPosition_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664831);
			PointerEventData.NativeMethodInfoPtr_get_worldPosition_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664832);
			PointerEventData.NativeMethodInfoPtr_set_worldPosition_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664833);
			PointerEventData.NativeMethodInfoPtr_get_worldNormal_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664834);
			PointerEventData.NativeMethodInfoPtr_set_worldNormal_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664835);
			PointerEventData.NativeMethodInfoPtr_get_clickTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664836);
			PointerEventData.NativeMethodInfoPtr_set_clickTime_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664837);
			PointerEventData.NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664838);
			PointerEventData.NativeMethodInfoPtr_set_clickCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664839);
			PointerEventData.NativeMethodInfoPtr_get_scrollDelta_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664840);
			PointerEventData.NativeMethodInfoPtr_set_scrollDelta_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664841);
			PointerEventData.NativeMethodInfoPtr_get_useDragThreshold_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664842);
			PointerEventData.NativeMethodInfoPtr_set_useDragThreshold_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664843);
			PointerEventData.NativeMethodInfoPtr_get_dragging_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664844);
			PointerEventData.NativeMethodInfoPtr_set_dragging_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664845);
			PointerEventData.NativeMethodInfoPtr_get_button_Public_get_InputButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664846);
			PointerEventData.NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664847);
			PointerEventData.NativeMethodInfoPtr_get_pressure_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664848);
			PointerEventData.NativeMethodInfoPtr_set_pressure_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664849);
			PointerEventData.NativeMethodInfoPtr_get_tangentialPressure_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664850);
			PointerEventData.NativeMethodInfoPtr_set_tangentialPressure_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664851);
			PointerEventData.NativeMethodInfoPtr_get_altitudeAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664852);
			PointerEventData.NativeMethodInfoPtr_set_altitudeAngle_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664853);
			PointerEventData.NativeMethodInfoPtr_get_azimuthAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664854);
			PointerEventData.NativeMethodInfoPtr_set_azimuthAngle_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664855);
			PointerEventData.NativeMethodInfoPtr_get_twist_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664856);
			PointerEventData.NativeMethodInfoPtr_set_twist_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664857);
			PointerEventData.NativeMethodInfoPtr_get_radius_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664858);
			PointerEventData.NativeMethodInfoPtr_set_radius_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664859);
			PointerEventData.NativeMethodInfoPtr_get_radiusVariance_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664860);
			PointerEventData.NativeMethodInfoPtr_set_radiusVariance_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664861);
			PointerEventData.NativeMethodInfoPtr_get_fullyExited_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664862);
			PointerEventData.NativeMethodInfoPtr_set_fullyExited_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664863);
			PointerEventData.NativeMethodInfoPtr_get_reentered_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664864);
			PointerEventData.NativeMethodInfoPtr_set_reentered_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664865);
			PointerEventData.NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664866);
			PointerEventData.NativeMethodInfoPtr_IsPointerMoving_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664867);
			PointerEventData.NativeMethodInfoPtr_IsScrolling_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664868);
			PointerEventData.NativeMethodInfoPtr_get_enterEventCamera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664869);
			PointerEventData.NativeMethodInfoPtr_get_pressEventCamera_Public_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664870);
			PointerEventData.NativeMethodInfoPtr_get_pointerPress_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664871);
			PointerEventData.NativeMethodInfoPtr_set_pointerPress_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664872);
			PointerEventData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerEventData>.NativeClassPtr, 100664873);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00037BD0 File Offset: 0x00035DD0
		public PointerEventData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00039E80 File Offset: 0x00038080
		// (set) Token: 0x06000B1C RID: 2844 RVA: 0x00039EB4 File Offset: 0x000380B4
		public unsafe GameObject field_Private_GameObject_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00039EDC File Offset: 0x000380DC
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00039F10 File Offset: 0x00038110
		public unsafe GameObject m_PointerPress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_m_PointerPress);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_m_PointerPress), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00039F38 File Offset: 0x00038138
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00039F6C File Offset: 0x0003816C
		public unsafe GameObject field_Private_GameObject_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00039F94 File Offset: 0x00038194
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00039FC8 File Offset: 0x000381C8
		public unsafe GameObject field_Private_GameObject_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x00039FF0 File Offset: 0x000381F0
		// (set) Token: 0x06000B24 RID: 2852 RVA: 0x0003A024 File Offset: 0x00038224
		public unsafe GameObject field_Private_GameObject_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_3);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_3), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0003A04C File Offset: 0x0003824C
		// (set) Token: 0x06000B26 RID: 2854 RVA: 0x0003A080 File Offset: 0x00038280
		public unsafe GameObject field_Private_GameObject_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_4);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_GameObject_4), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000B27 RID: 2855 RVA: 0x0003A0A8 File Offset: 0x000382A8
		// (set) Token: 0x06000B28 RID: 2856 RVA: 0x0003A0DA File Offset: 0x000382DA
		public RaycastResult field_Private_RaycastResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_0);
				return new RaycastResult(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x0003A110 File Offset: 0x00038310
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x0003A142 File Offset: 0x00038342
		public RaycastResult field_Private_RaycastResult_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_1);
				return new RaycastResult(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_RaycastResult_1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x0003A178 File Offset: 0x00038378
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x0003A1AC File Offset: 0x000383AC
		public unsafe List<GameObject> hovered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_hovered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_hovered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x0003A1D4 File Offset: 0x000383D4
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x0003A1FC File Offset: 0x000383FC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0003A220 File Offset: 0x00038420
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x0003A248 File Offset: 0x00038448
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x0003A26C File Offset: 0x0003846C
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x0003A294 File Offset: 0x00038494
		public unsafe Vector2 field_Private_Vector2_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_0)) = value;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x0003A2B8 File Offset: 0x000384B8
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x0003A2E0 File Offset: 0x000384E0
		public unsafe Vector2 field_Private_Vector2_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_1)) = value;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x0003A304 File Offset: 0x00038504
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x0003A32C File Offset: 0x0003852C
		public unsafe Vector2 field_Private_Vector2_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_2)) = value;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x0003A350 File Offset: 0x00038550
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x0003A378 File Offset: 0x00038578
		public unsafe Vector3 field_Private_Vector3_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000B39 RID: 2873 RVA: 0x0003A39C File Offset: 0x0003859C
		// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0003A3C4 File Offset: 0x000385C4
		public unsafe Vector3 field_Private_Vector3_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector3_1)) = value;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000B3B RID: 2875 RVA: 0x0003A3E8 File Offset: 0x000385E8
		// (set) Token: 0x06000B3C RID: 2876 RVA: 0x0003A410 File Offset: 0x00038610
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0003A434 File Offset: 0x00038634
		// (set) Token: 0x06000B3E RID: 2878 RVA: 0x0003A45C File Offset: 0x0003865C
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0003A480 File Offset: 0x00038680
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x0003A4A8 File Offset: 0x000386A8
		public unsafe Vector2 field_Private_Vector2_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_3)) = value;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000B41 RID: 2881 RVA: 0x0003A4CC File Offset: 0x000386CC
		// (set) Token: 0x06000B42 RID: 2882 RVA: 0x0003A4F4 File Offset: 0x000386F4
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x0003A518 File Offset: 0x00038718
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x0003A540 File Offset: 0x00038740
		public unsafe bool field_Private_Boolean_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x0003A564 File Offset: 0x00038764
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x0003A58C File Offset: 0x0003878C
		public unsafe PointerEventData.InputButton field_Private_InputButton_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_InputButton_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_InputButton_0)) = value;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0003A5B0 File Offset: 0x000387B0
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x0003A5D8 File Offset: 0x000387D8
		public unsafe float field_Private_Single_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_1)) = value;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0003A5FC File Offset: 0x000387FC
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x0003A624 File Offset: 0x00038824
		public unsafe float field_Private_Single_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_2)) = value;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0003A648 File Offset: 0x00038848
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x0003A670 File Offset: 0x00038870
		public unsafe float field_Private_Single_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_3)) = value;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0003A694 File Offset: 0x00038894
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x0003A6BC File Offset: 0x000388BC
		public unsafe float field_Private_Single_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_4)) = value;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0003A6E0 File Offset: 0x000388E0
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x0003A708 File Offset: 0x00038908
		public unsafe float field_Private_Single_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Single_5)) = value;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0003A72C File Offset: 0x0003892C
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x0003A754 File Offset: 0x00038954
		public unsafe Vector2 field_Private_Vector2_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_4)) = value;
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x0003A778 File Offset: 0x00038978
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x0003A7A0 File Offset: 0x000389A0
		public unsafe Vector2 field_Private_Vector2_5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Vector2_5)) = value;
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x0003A7C4 File Offset: 0x000389C4
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x0003A7EC File Offset: 0x000389EC
		public unsafe bool field_Private_Boolean_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0003A810 File Offset: 0x00038A10
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x0003A838 File Offset: 0x00038A38
		public unsafe bool field_Private_Boolean_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerEventData.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
			}
		}

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeFieldInfoPtr_m_PointerPress;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_1;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_2;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_3;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_GameObject_4;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RaycastResult_0;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RaycastResult_1;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeFieldInfoPtr_hovered;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_1;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_2;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_1;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_3;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_InputButton_0;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_4;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2_5;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerEnter_Public_get_GameObject_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerEnter_Public_set_Void_GameObject_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_get_lastPress_Public_get_GameObject_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_set_lastPress_Private_set_Void_GameObject_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_get_rawPointerPress_Public_get_GameObject_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_set_rawPointerPress_Public_set_Void_GameObject_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerDrag_Public_get_GameObject_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerDrag_Public_set_Void_GameObject_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerClick_Public_get_GameObject_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerClick_Public_set_Void_GameObject_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerCurrentRaycast_Public_get_RaycastResult_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerCurrentRaycast_Public_set_Void_RaycastResult_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerPressRaycast_Public_get_RaycastResult_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerPressRaycast_Public_set_Void_RaycastResult_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_get_eligibleForClick_Public_get_Boolean_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_set_eligibleForClick_Public_set_Void_Boolean_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerId_Public_get_Int32_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerId_Public_set_Void_Int32_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Vector2_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_set_position_Public_set_Void_Vector2_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_get_delta_Public_get_Vector2_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_set_delta_Public_set_Void_Vector2_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_get_pressPosition_Public_get_Vector2_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_set_pressPosition_Public_set_Void_Vector2_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_get_worldPosition_Public_get_Vector3_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_set_worldPosition_Public_set_Void_Vector3_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_get_worldNormal_Public_get_Vector3_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_set_worldNormal_Public_set_Void_Vector3_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_get_clickTime_Public_get_Single_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_set_clickTime_Public_set_Void_Single_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_get_clickCount_Public_get_Int32_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_set_clickCount_Public_set_Void_Int32_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_get_scrollDelta_Public_get_Vector2_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_set_scrollDelta_Public_set_Void_Vector2_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_get_useDragThreshold_Public_get_Boolean_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_set_useDragThreshold_Public_set_Void_Boolean_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_get_dragging_Public_get_Boolean_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_set_dragging_Public_set_Void_Boolean_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_get_InputButton_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_get_pressure_Public_get_Single_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_set_pressure_Public_set_Void_Single_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_get_tangentialPressure_Public_get_Single_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_set_tangentialPressure_Public_set_Void_Single_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_get_altitudeAngle_Public_get_Single_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_set_altitudeAngle_Public_set_Void_Single_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_get_azimuthAngle_Public_get_Single_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_set_azimuthAngle_Public_set_Void_Single_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_get_twist_Public_get_Single_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_set_twist_Public_set_Void_Single_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr_get_radius_Public_get_Vector2_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_set_radius_Public_set_Void_Vector2_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_get_radiusVariance_Public_get_Vector2_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_set_radiusVariance_Public_set_Void_Vector2_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_get_fullyExited_Public_get_Boolean_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_set_fullyExited_Public_set_Void_Boolean_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_get_reentered_Public_get_Boolean_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_set_reentered_Public_set_Void_Boolean_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_EventSystem_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_IsPointerMoving_Public_Boolean_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_IsScrolling_Public_Boolean_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_get_enterEventCamera_Public_get_Camera_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_get_pressEventCamera_Public_get_Camera_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_get_pointerPress_Public_get_GameObject_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_set_pointerPress_Public_set_Void_GameObject_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0200009D RID: 157
		public enum InputButton
		{
			// Token: 0x040008EB RID: 2283
			Left,
			// Token: 0x040008EC RID: 2284
			Right,
			// Token: 0x040008ED RID: 2285
			Middle
		}

		// Token: 0x0200009E RID: 158
		public enum FramePressState
		{
			// Token: 0x040008EF RID: 2287
			Pressed,
			// Token: 0x040008F0 RID: 2288
			Released,
			// Token: 0x040008F1 RID: 2289
			PressedAndReleased,
			// Token: 0x040008F2 RID: 2290
			NotChanged
		}
	}
}
