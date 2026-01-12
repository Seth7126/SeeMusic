using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000161 RID: 353
	public class CullingGroup : Object
	{
		// Token: 0x0600064E RID: 1614 RVA: 0x000146C8 File Offset: 0x000128C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755187, RefRangeEnd = 755188, XrefRangeStart = 755183, XrefRangeEnd = 755187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CullingGroup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x00014714 File Offset: 0x00012914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755188, XrefRangeEnd = 755196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CullingGroup.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x00014764 File Offset: 0x00012964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755196, XrefRangeEnd = 755198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisposeInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_DisposeInternal_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x000147A8 File Offset: 0x000129A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 755202, RefRangeEnd = 755203, XrefRangeStart = 755198, XrefRangeEnd = 755202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x00014F9C File Offset: 0x0001319C
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x000147EC File Offset: 0x000129EC
		public unsafe Camera targetCamera
		{
			get
			{
				IntPtr intPtr = CullingGroup.get_targetCameraDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 755205, RefRangeEnd = 755207, XrefRangeStart = 755203, XrefRangeEnd = 755205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_set_targetCamera_Public_set_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x00014848 File Offset: 0x00012A48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755209, RefRangeEnd = 755211, XrefRangeStart = 755207, XrefRangeEnd = 755209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBoundingSpheres(Il2CppStructArray<BoundingSphere> array)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetBoundingSpheres_Public_Void_Il2CppStructArray_1_BoundingSphere_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000654 RID: 1620 RVA: 0x000148A4 File Offset: 0x00012AA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755213, RefRangeEnd = 755215, XrefRangeStart = 755211, XrefRangeEnd = 755213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBoundingSphereCount(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref count;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetBoundingSphereCount_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x000148F8 File Offset: 0x00012AF8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755217, RefRangeEnd = 755219, XrefRangeStart = 755215, XrefRangeEnd = 755217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int QueryIndices(bool visible, Il2CppStructArray<int> result, int firstIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visible;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_QueryIndices_Public_Int32_Boolean_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00014988 File Offset: 0x00012B88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755219, XrefRangeEnd = 755221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int QueryIndices(bool visible, int distanceIndex, CullingQueryOptions options, Il2CppStructArray<int> result, int firstIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visible;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distanceIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(result);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_QueryIndices_Private_Int32_Boolean_Int32_CullingQueryOptions_Il2CppStructArray_1_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000657 RID: 1623 RVA: 0x00014A3C File Offset: 0x00012C3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755223, RefRangeEnd = 755225, XrefRangeStart = 755221, XrefRangeEnd = 755223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetBoundingDistances(Il2CppStructArray<float> distances)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(distances);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetBoundingDistances_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000658 RID: 1624 RVA: 0x00014A98 File Offset: 0x00012C98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755225, XrefRangeEnd = 755227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDistanceReferencePoint_InternalVector3(Vector3 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Private_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00014AEC File Offset: 0x00012CEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 755229, RefRangeEnd = 755231, XrefRangeStart = 755227, XrefRangeEnd = 755229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDistanceReferencePoint(Vector3 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00014B40 File Offset: 0x00012D40
		[CallerCount(0)]
		public unsafe static void SendEvents(CullingGroup cullingGroup, IntPtr eventsPtr, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cullingGroup);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref eventsPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SendEvents_Private_Static_Void_CullingGroup_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00014BB0 File Offset: 0x00012DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755231, XrefRangeEnd = 755233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr Init(Object scripting)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scripting);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_Init_Private_Static_IntPtr_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00014C08 File Offset: 0x00012E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755233, XrefRangeEnd = 755235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinalizerFailure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_FinalizerFailure_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00014C4C File Offset: 0x00012E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755235, XrefRangeEnd = 755237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDistanceReferencePoint_InternalVector3_Injected(ref Vector3 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Injected_Private_Void_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x00014CA4 File Offset: 0x00012EA4
		// Note: this type is marked as 'beforefieldinit'.
		static CullingGroup()
		{
			Il2CppClassPointerStore<CullingGroup>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "CullingGroup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr);
			CullingGroup.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, "m_Ptr");
			CullingGroup.NativeFieldInfoPtr_m_OnStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, "m_OnStateChanged");
			CullingGroup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663713);
			CullingGroup.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663714);
			CullingGroup.NativeMethodInfoPtr_DisposeInternal_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663715);
			CullingGroup.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663716);
			CullingGroup.NativeMethodInfoPtr_set_targetCamera_Public_set_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663717);
			CullingGroup.NativeMethodInfoPtr_SetBoundingSpheres_Public_Void_Il2CppStructArray_1_BoundingSphere_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663718);
			CullingGroup.NativeMethodInfoPtr_SetBoundingSphereCount_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663719);
			CullingGroup.NativeMethodInfoPtr_QueryIndices_Public_Int32_Boolean_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663720);
			CullingGroup.NativeMethodInfoPtr_QueryIndices_Private_Int32_Boolean_Int32_CullingQueryOptions_Il2CppStructArray_1_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663721);
			CullingGroup.NativeMethodInfoPtr_SetBoundingDistances_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663722);
			CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Private_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663723);
			CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663724);
			CullingGroup.NativeMethodInfoPtr_SendEvents_Private_Static_Void_CullingGroup_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663725);
			CullingGroup.NativeMethodInfoPtr_Init_Private_Static_IntPtr_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663726);
			CullingGroup.NativeMethodInfoPtr_FinalizerFailure_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663727);
			CullingGroup.NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Injected_Private_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, 100663728);
			CullingGroup.get_enabledDelegateField = IL2CPP.ResolveICall<CullingGroup.get_enabledDelegate>("UnityEngine.CullingGroup::get_enabled");
			CullingGroup.set_enabledDelegateField = IL2CPP.ResolveICall<CullingGroup.set_enabledDelegate>("UnityEngine.CullingGroup::set_enabled");
			CullingGroup.get_targetCameraDelegateField = IL2CPP.ResolveICall<CullingGroup.get_targetCameraDelegate>("UnityEngine.CullingGroup::get_targetCamera");
			CullingGroup.EraseSwapBackDelegateField = IL2CPP.ResolveICall<CullingGroup.EraseSwapBackDelegate>("UnityEngine.CullingGroup::EraseSwapBack");
			CullingGroup.IsVisibleDelegateField = IL2CPP.ResolveICall<CullingGroup.IsVisibleDelegate>("UnityEngine.CullingGroup::IsVisible");
			CullingGroup.GetDistanceDelegateField = IL2CPP.ResolveICall<CullingGroup.GetDistanceDelegate>("UnityEngine.CullingGroup::GetDistance");
			CullingGroup.SetDistanceReferencePoint_InternalTransformDelegateField = IL2CPP.ResolveICall<CullingGroup.SetDistanceReferencePoint_InternalTransformDelegate>("UnityEngine.CullingGroup::SetDistanceReferencePoint_InternalTransform");
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x000039F2 File Offset: 0x00001BF2
		public CullingGroup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x00014EA8 File Offset: 0x000130A8
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x00014ED0 File Offset: 0x000130D0
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CullingGroup.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CullingGroup.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00014EF4 File Offset: 0x000130F4
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00014F28 File Offset: 0x00013128
		public unsafe CullingGroup.StateChanged m_OnStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CullingGroup.NativeFieldInfoPtr_m_OnStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CullingGroup.StateChanged>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CullingGroup.NativeFieldInfoPtr_m_OnStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00014F50 File Offset: 0x00013150
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00014F68 File Offset: 0x00013168
		public CullingGroup.StateChanged onStateChanged
		{
			get
			{
				return this.m_OnStateChanged;
			}
			set
			{
				this.m_OnStateChanged = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x00014F72 File Offset: 0x00013172
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x00014F84 File Offset: 0x00013184
		public bool enabled
		{
			get
			{
				return CullingGroup.get_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				CullingGroup.set_enabledDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00014FD1 File Offset: 0x000131D1
		public void EraseSwapBack(int index)
		{
			CullingGroup.EraseSwapBackDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00014FE8 File Offset: 0x000131E8
		public int QueryIndices(int distanceIndex, Il2CppStructArray<int> result, int firstIndex)
		{
			return this.QueryIndices(false, distanceIndex, CullingQueryOptions.IgnoreVisibility, result, firstIndex);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00015008 File Offset: 0x00013208
		public int QueryIndices(bool visible, int distanceIndex, Il2CppStructArray<int> result, int firstIndex)
		{
			return this.QueryIndices(visible, distanceIndex, CullingQueryOptions.Normal, result, firstIndex);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00015026 File Offset: 0x00013226
		public bool IsVisible(int index)
		{
			return CullingGroup.IsVisibleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001503C File Offset: 0x0001323C
		public int GetDistance(int index)
		{
			return CullingGroup.GetDistanceDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), index);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00015052 File Offset: 0x00013252
		public void SetDistanceReferencePoint_InternalTransform(Transform transform)
		{
			CullingGroup.SetDistanceReferencePoint_InternalTransformDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(transform));
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001506D File Offset: 0x0001326D
		public void SetDistanceReferencePoint(Transform transform)
		{
			this.SetDistanceReferencePoint_InternalTransform(transform);
		}

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeFieldInfoPtr_m_OnStateChanged;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_DisposeInternal_Private_Void_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_set_targetCamera_Public_set_Void_Camera_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_SetBoundingSpheres_Public_Void_Il2CppStructArray_1_BoundingSphere_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_SetBoundingSphereCount_Public_Void_Int32_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_QueryIndices_Public_Int32_Boolean_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_QueryIndices_Private_Int32_Boolean_Int32_CullingQueryOptions_Il2CppStructArray_1_Int32_Int32_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_SetBoundingDistances_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Private_Void_Vector3_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_SetDistanceReferencePoint_Public_Void_Vector3_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_SendEvents_Private_Static_Void_CullingGroup_IntPtr_Int32_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_IntPtr_Object_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_FinalizerFailure_Private_Void_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_SetDistanceReferencePoint_InternalVector3_Injected_Private_Void_byref_Vector3_0;

		// Token: 0x0400045A RID: 1114
		private static readonly CullingGroup.get_enabledDelegate get_enabledDelegateField;

		// Token: 0x0400045B RID: 1115
		private static readonly CullingGroup.set_enabledDelegate set_enabledDelegateField;

		// Token: 0x0400045C RID: 1116
		private static readonly CullingGroup.get_targetCameraDelegate get_targetCameraDelegateField;

		// Token: 0x0400045D RID: 1117
		private static readonly CullingGroup.EraseSwapBackDelegate EraseSwapBackDelegateField;

		// Token: 0x0400045E RID: 1118
		private static readonly CullingGroup.IsVisibleDelegate IsVisibleDelegateField;

		// Token: 0x0400045F RID: 1119
		private static readonly CullingGroup.GetDistanceDelegate GetDistanceDelegateField;

		// Token: 0x04000460 RID: 1120
		private static readonly CullingGroup.SetDistanceReferencePoint_InternalTransformDelegate SetDistanceReferencePoint_InternalTransformDelegateField;

		// Token: 0x02000162 RID: 354
		public sealed class StateChanged : MulticastDelegate
		{
			// Token: 0x06000670 RID: 1648 RVA: 0x00015078 File Offset: 0x00013278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 755177, XrefRangeEnd = 755183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StateChanged(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CullingGroup.StateChanged>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.StateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000671 RID: 1649 RVA: 0x000150F0 File Offset: 0x000132F0
			[CallerCount(0)]
			public unsafe void Invoke(CullingGroupEvent sphere)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sphere;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CullingGroup.StateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CullingGroupEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000672 RID: 1650 RVA: 0x00015144 File Offset: 0x00013344
			// Note: this type is marked as 'beforefieldinit'.
			static StateChanged()
			{
				Il2CppClassPointerStore<CullingGroup.StateChanged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CullingGroup>.NativeClassPtr, "StateChanged");
				CullingGroup.StateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup.StateChanged>.NativeClassPtr, 100663729);
				CullingGroup.StateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CullingGroupEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CullingGroup.StateChanged>.NativeClassPtr, 100663730);
			}

			// Token: 0x06000673 RID: 1651 RVA: 0x00004D24 File Offset: 0x00002F24
			public StateChanged(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000674 RID: 1652 RVA: 0x00015182 File Offset: 0x00013382
			public static implicit operator CullingGroup.StateChanged(Action<CullingGroupEvent> A_0)
			{
				return DelegateSupport.ConvertDelegate<CullingGroup.StateChanged>(A_0);
			}

			// Token: 0x06000675 RID: 1653 RVA: 0x0001518A File Offset: 0x0001338A
			public static CullingGroup.StateChanged operator +(CullingGroup.StateChanged A_0, CullingGroup.StateChanged A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<CullingGroup.StateChanged>();
			}

			// Token: 0x06000676 RID: 1654 RVA: 0x00015198 File Offset: 0x00013398
			public static CullingGroup.StateChanged operator -(CullingGroup.StateChanged A_0, CullingGroup.StateChanged A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<CullingGroup.StateChanged>();
				}
				return delegate2;
			}

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CullingGroupEvent_0;
		}

		// Token: 0x02000163 RID: 355
		// (Invoke) Token: 0x06000678 RID: 1656
		private delegate bool get_enabledDelegate(IntPtr @this);

		// Token: 0x02000164 RID: 356
		// (Invoke) Token: 0x0600067A RID: 1658
		private delegate void set_enabledDelegate(IntPtr @this, bool value);

		// Token: 0x02000165 RID: 357
		// (Invoke) Token: 0x0600067C RID: 1660
		private delegate IntPtr get_targetCameraDelegate(IntPtr @this);

		// Token: 0x02000166 RID: 358
		// (Invoke) Token: 0x0600067E RID: 1662
		private delegate void EraseSwapBackDelegate(IntPtr @this, int index);

		// Token: 0x02000167 RID: 359
		// (Invoke) Token: 0x06000680 RID: 1664
		private delegate bool IsVisibleDelegate(IntPtr @this, int index);

		// Token: 0x02000168 RID: 360
		// (Invoke) Token: 0x06000682 RID: 1666
		private delegate int GetDistanceDelegate(IntPtr @this, int index);

		// Token: 0x02000169 RID: 361
		// (Invoke) Token: 0x06000684 RID: 1668
		private delegate void SetDistanceReferencePoint_InternalTransformDelegate(IntPtr @this, IntPtr transform);
	}
}
