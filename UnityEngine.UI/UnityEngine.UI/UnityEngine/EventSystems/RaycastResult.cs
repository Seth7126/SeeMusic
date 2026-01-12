using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000D2 RID: 210
	public sealed class RaycastResult : ValueType
	{
		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00044B74 File Offset: 0x00042D74
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x00044BD0 File Offset: 0x00042DD0
		public unsafe GameObject gameObject
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastResult.NativeMethodInfoPtr_get_gameObject_Public_get_GameObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastResult.NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00044C30 File Offset: 0x00042E30
		public unsafe bool isValid
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1007832, RefRangeEnd = 1007833, XrefRangeStart = 1007828, XrefRangeEnd = 1007832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastResult.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x00044C88 File Offset: 0x00042E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007833, XrefRangeEnd = 1007841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastResult.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x00044CD0 File Offset: 0x00042ED0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1007942, RefRangeEnd = 1007944, XrefRangeStart = 1007841, XrefRangeEnd = 1007942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RaycastResult.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00044D20 File Offset: 0x00042F20
		// Note: this type is marked as 'beforefieldinit'.
		static RaycastResult()
		{
			Il2CppClassPointerStore<RaycastResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "RaycastResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr);
			RaycastResult.NativeFieldInfoPtr_m_GameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "m_GameObject");
			RaycastResult.NativeFieldInfoPtr_module = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "module");
			RaycastResult.NativeFieldInfoPtr_distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "distance");
			RaycastResult.NativeFieldInfoPtr_index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "index");
			RaycastResult.NativeFieldInfoPtr_depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "depth");
			RaycastResult.NativeFieldInfoPtr_sortingGroupID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "sortingGroupID");
			RaycastResult.NativeFieldInfoPtr_sortingGroupOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "sortingGroupOrder");
			RaycastResult.NativeFieldInfoPtr_sortingLayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "sortingLayer");
			RaycastResult.NativeFieldInfoPtr_sortingOrder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "sortingOrder");
			RaycastResult.NativeFieldInfoPtr_worldPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "worldPosition");
			RaycastResult.NativeFieldInfoPtr_worldNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "worldNormal");
			RaycastResult.NativeFieldInfoPtr_screenPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "screenPosition");
			RaycastResult.NativeFieldInfoPtr_displayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, "displayIndex");
			RaycastResult.NativeMethodInfoPtr_get_gameObject_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, 100665157);
			RaycastResult.NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, 100665158);
			RaycastResult.NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, 100665159);
			RaycastResult.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, 100665160);
			RaycastResult.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr, 100665161);
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00005F97 File Offset: 0x00004197
		public RaycastResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00044EB8 File Offset: 0x000430B8
		public RaycastResult()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RaycastResult>.NativeClassPtr))
		{
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00044ECC File Offset: 0x000430CC
		// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00044F00 File Offset: 0x00043100
		public unsafe GameObject m_GameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_m_GameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_m_GameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00044F28 File Offset: 0x00043128
		// (set) Token: 0x06000D7E RID: 3454 RVA: 0x00044F5C File Offset: 0x0004315C
		public unsafe BaseRaycaster module
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_module);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseRaycaster>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_module), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x00044F84 File Offset: 0x00043184
		// (set) Token: 0x06000D80 RID: 3456 RVA: 0x00044FAC File Offset: 0x000431AC
		public unsafe float distance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_distance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_distance)) = value;
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x00044FD0 File Offset: 0x000431D0
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x00044FF8 File Offset: 0x000431F8
		public unsafe float index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_index)) = value;
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x0004501C File Offset: 0x0004321C
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00045044 File Offset: 0x00043244
		public unsafe int depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_depth)) = value;
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00045068 File Offset: 0x00043268
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x00045090 File Offset: 0x00043290
		public unsafe int sortingGroupID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingGroupID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingGroupID)) = value;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000D87 RID: 3463 RVA: 0x000450B4 File Offset: 0x000432B4
		// (set) Token: 0x06000D88 RID: 3464 RVA: 0x000450DC File Offset: 0x000432DC
		public unsafe int sortingGroupOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingGroupOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingGroupOrder)) = value;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000D89 RID: 3465 RVA: 0x00045100 File Offset: 0x00043300
		// (set) Token: 0x06000D8A RID: 3466 RVA: 0x00045128 File Offset: 0x00043328
		public unsafe int sortingLayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingLayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingLayer)) = value;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0004514C File Offset: 0x0004334C
		// (set) Token: 0x06000D8C RID: 3468 RVA: 0x00045174 File Offset: 0x00043374
		public unsafe int sortingOrder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingOrder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_sortingOrder)) = value;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x00045198 File Offset: 0x00043398
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x000451C0 File Offset: 0x000433C0
		public unsafe Vector3 worldPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_worldPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_worldPosition)) = value;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x000451E4 File Offset: 0x000433E4
		// (set) Token: 0x06000D90 RID: 3472 RVA: 0x0004520C File Offset: 0x0004340C
		public unsafe Vector3 worldNormal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_worldNormal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_worldNormal)) = value;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x00045230 File Offset: 0x00043430
		// (set) Token: 0x06000D92 RID: 3474 RVA: 0x00045258 File Offset: 0x00043458
		public unsafe Vector2 screenPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_screenPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_screenPosition)) = value;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x0004527C File Offset: 0x0004347C
		// (set) Token: 0x06000D94 RID: 3476 RVA: 0x000452A4 File Offset: 0x000434A4
		public unsafe int displayIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_displayIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RaycastResult.NativeFieldInfoPtr_displayIndex)) = value;
			}
		}

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeFieldInfoPtr_m_GameObject;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeFieldInfoPtr_module;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeFieldInfoPtr_distance;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeFieldInfoPtr_index;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeFieldInfoPtr_depth;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeFieldInfoPtr_sortingGroupID;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeFieldInfoPtr_sortingGroupOrder;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeFieldInfoPtr_sortingLayer;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeFieldInfoPtr_sortingOrder;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeFieldInfoPtr_worldPosition;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeFieldInfoPtr_worldNormal;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeFieldInfoPtr_screenPosition;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeFieldInfoPtr_displayIndex;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_get_gameObject_Public_get_GameObject_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_set_gameObject_Public_set_Void_GameObject_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_get_isValid_Public_get_Boolean_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000A94 RID: 2708
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
