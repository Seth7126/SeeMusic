using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000D0 RID: 208
	public class PhysicsRaycaster : BaseRaycaster
	{
		// Token: 0x06000D55 RID: 3413 RVA: 0x00044308 File Offset: 0x00042508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PhysicsRaycaster()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00044354 File Offset: 0x00042554
		public unsafe override Camera eventCamera
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007751, XrefRangeEnd = 1007760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PhysicsRaycaster.NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x000443B8 File Offset: 0x000425B8
		public unsafe virtual int depth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007760, XrefRangeEnd = 1007765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PhysicsRaycaster.NativeMethodInfoPtr_get_depth_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x00044414 File Offset: 0x00042614
		public unsafe int finalEventMask
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1007771, RefRangeEnd = 1007775, XrefRangeStart = 1007765, XrefRangeEnd = 1007771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_get_finalEventMask_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x00044464 File Offset: 0x00042664
		// (set) Token: 0x06000D5A RID: 3418 RVA: 0x000444B4 File Offset: 0x000426B4
		public unsafe LayerMask eventMask
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_get_eventMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_set_eventMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x00044508 File Offset: 0x00042708
		// (set) Token: 0x06000D5C RID: 3420 RVA: 0x00044558 File Offset: 0x00042758
		public unsafe int maxRayIntersections
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_get_maxRayIntersections_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_set_maxRayIntersections_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000445AC File Offset: 0x000427AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1007793, RefRangeEnd = 1007795, XrefRangeStart = 1007775, XrefRangeEnd = 1007793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ComputeRayAndDistance(PointerEventData eventData, ref Ray ray, ref int eventDisplayIndex, ref float distanceToClipPlane)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &eventDisplayIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &distanceToClipPlane;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.NativeMethodInfoPtr_ComputeRayAndDistance_Protected_Boolean_PointerEventData_byref_Ray_byref_Int32_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00044650 File Offset: 0x00042850
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007795, XrefRangeEnd = 1007828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PhysicsRaycaster.NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x000446CC File Offset: 0x000428CC
		// Note: this type is marked as 'beforefieldinit'.
		static PhysicsRaycaster()
		{
			Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "PhysicsRaycaster");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr);
			PhysicsRaycaster.NativeFieldInfoPtr_kNoEventMaskSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "kNoEventMaskSet");
			PhysicsRaycaster.NativeFieldInfoPtr_m_EventCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "m_EventCamera");
			PhysicsRaycaster.NativeFieldInfoPtr_m_EventMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "m_EventMask");
			PhysicsRaycaster.NativeFieldInfoPtr_m_MaxRayIntersections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "m_MaxRayIntersections");
			PhysicsRaycaster.NativeFieldInfoPtr_m_LastMaxRayIntersections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "m_LastMaxRayIntersections");
			PhysicsRaycaster.NativeFieldInfoPtr_m_Hits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "m_Hits");
			PhysicsRaycaster.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665144);
			PhysicsRaycaster.NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665145);
			PhysicsRaycaster.NativeMethodInfoPtr_get_depth_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665146);
			PhysicsRaycaster.NativeMethodInfoPtr_get_finalEventMask_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665147);
			PhysicsRaycaster.NativeMethodInfoPtr_get_eventMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665148);
			PhysicsRaycaster.NativeMethodInfoPtr_set_eventMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665149);
			PhysicsRaycaster.NativeMethodInfoPtr_get_maxRayIntersections_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665150);
			PhysicsRaycaster.NativeMethodInfoPtr_set_maxRayIntersections_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665151);
			PhysicsRaycaster.NativeMethodInfoPtr_ComputeRayAndDistance_Protected_Boolean_PointerEventData_byref_Ray_byref_Int32_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665152);
			PhysicsRaycaster.NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, 100665153);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x0000CD68 File Offset: 0x0000AF68
		public PhysicsRaycaster(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000D61 RID: 3425 RVA: 0x0004483C File Offset: 0x00042A3C
		// (set) Token: 0x06000D62 RID: 3426 RVA: 0x0004485A File Offset: 0x00042A5A
		public unsafe static int kNoEventMaskSet
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PhysicsRaycaster.NativeFieldInfoPtr_kNoEventMaskSet, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PhysicsRaycaster.NativeFieldInfoPtr_kNoEventMaskSet, (void*)(&value));
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000D63 RID: 3427 RVA: 0x0004486C File Offset: 0x00042A6C
		// (set) Token: 0x06000D64 RID: 3428 RVA: 0x000448A0 File Offset: 0x00042AA0
		public unsafe Camera m_EventCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_EventCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_EventCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000D65 RID: 3429 RVA: 0x000448C8 File Offset: 0x00042AC8
		// (set) Token: 0x06000D66 RID: 3430 RVA: 0x000448F0 File Offset: 0x00042AF0
		public unsafe LayerMask m_EventMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_EventMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_EventMask)) = value;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000D67 RID: 3431 RVA: 0x00044914 File Offset: 0x00042B14
		// (set) Token: 0x06000D68 RID: 3432 RVA: 0x0004493C File Offset: 0x00042B3C
		public unsafe int m_MaxRayIntersections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_MaxRayIntersections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_MaxRayIntersections)) = value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00044960 File Offset: 0x00042B60
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x00044988 File Offset: 0x00042B88
		public unsafe int m_LastMaxRayIntersections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_LastMaxRayIntersections);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_LastMaxRayIntersections)) = value;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x000449AC File Offset: 0x00042BAC
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x000449E0 File Offset: 0x00042BE0
		public unsafe Il2CppStructArray<RaycastHit> m_Hits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_Hits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PhysicsRaycaster.NativeFieldInfoPtr_m_Hits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeFieldInfoPtr_kNoEventMaskSet;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeFieldInfoPtr_m_EventCamera;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeFieldInfoPtr_m_EventMask;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxRayIntersections;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr_m_LastMaxRayIntersections;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeFieldInfoPtr_m_Hits;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_get_eventCamera_Public_Virtual_get_Camera_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_get_depth_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_get_finalEventMask_Public_get_Int32_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_get_eventMask_Public_get_LayerMask_0;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeMethodInfoPtr_set_eventMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeMethodInfoPtr_get_maxRayIntersections_Public_get_Int32_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_set_maxRayIntersections_Public_set_Void_Int32_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_ComputeRayAndDistance_Protected_Boolean_PointerEventData_byref_Ray_byref_Int32_byref_Single_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Virtual_Void_PointerEventData_List_1_RaycastResult_0;

		// Token: 0x020000D1 RID: 209
		public class RaycastHitComparer : Object
		{
			// Token: 0x06000D6D RID: 3437 RVA: 0x00044A08 File Offset: 0x00042C08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1007748, XrefRangeEnd = 1007751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Compare(RaycastHit x, RaycastHit y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref x;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.RaycastHitComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_RaycastHit_RaycastHit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000D6E RID: 3438 RVA: 0x00044A80 File Offset: 0x00042C80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RaycastHitComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsRaycaster.RaycastHitComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000D6F RID: 3439 RVA: 0x00044ACC File Offset: 0x00042CCC
			// Note: this type is marked as 'beforefieldinit'.
			static RaycastHitComparer()
			{
				Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PhysicsRaycaster>.NativeClassPtr, "RaycastHitComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr);
				PhysicsRaycaster.RaycastHitComparer.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr, "instance");
				PhysicsRaycaster.RaycastHitComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_RaycastHit_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr, 100665154);
				PhysicsRaycaster.RaycastHitComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsRaycaster.RaycastHitComparer>.NativeClassPtr, 100665155);
			}

			// Token: 0x06000D70 RID: 3440 RVA: 0x000025B8 File Offset: 0x000007B8
			public RaycastHitComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000460 RID: 1120
			// (get) Token: 0x06000D71 RID: 3441 RVA: 0x00044B34 File Offset: 0x00042D34
			// (set) Token: 0x06000D72 RID: 3442 RVA: 0x00044B5F File Offset: 0x00042D5F
			public unsafe static PhysicsRaycaster.RaycastHitComparer instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PhysicsRaycaster.RaycastHitComparer.NativeFieldInfoPtr_instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PhysicsRaycaster.RaycastHitComparer>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PhysicsRaycaster.RaycastHitComparer.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A80 RID: 2688
			private static readonly IntPtr NativeFieldInfoPtr_instance;

			// Token: 0x04000A81 RID: 2689
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_RaycastHit_RaycastHit_0;

			// Token: 0x04000A82 RID: 2690
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
