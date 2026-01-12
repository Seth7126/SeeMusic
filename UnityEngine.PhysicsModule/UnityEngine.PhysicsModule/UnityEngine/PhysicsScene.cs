using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000BB RID: 187
	[StructLayout(2)]
	public struct PhysicsScene
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00008C84 File Offset: 0x00006E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175749, XrefRangeEnd = 1175760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00008CC0 File Offset: 0x00006EC0
		[CallerCount(217)]
		[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00008D04 File Offset: 0x00006F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175760, XrefRangeEnd = 1175763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00008D5C File Offset: 0x00006F5C
		[CallerCount(0)]
		public unsafe bool Equals(PhysicsScene other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00008DB0 File Offset: 0x00006FB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175763, XrefRangeEnd = 1175768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Raycast(Vector3 origin, Vector3 direction, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00008E50 File Offset: 0x00007050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175768, XrefRangeEnd = 1175770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_RaycastTest(PhysicsScene physicsScene, Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_RaycastTest_Private_Static_Boolean_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00008EF0 File Offset: 0x000070F0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1175775, RefRangeEnd = 1175779, XrefRangeStart = 1175770, XrefRangeEnd = 1175775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00008FA4 File Offset: 0x000071A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175779, XrefRangeEnd = 1175781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_Raycast(PhysicsScene physicsScene, Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hit;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_Raycast_Private_Static_Boolean_PhysicsScene_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009058 File Offset: 0x00007258
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1175794, RefRangeEnd = 1175802, XrefRangeStart = 1175781, XrefRangeEnd = 1175794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Raycast(Vector3 origin, Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance = float.PositiveInfinity, int layerMask = -5, QueryTriggerInteraction queryTriggerInteraction = QueryTriggerInteraction.UseGlobal)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(raycastHits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00009110 File Offset: 0x00007310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175802, XrefRangeEnd = 1175804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_RaycastNonAlloc(PhysicsScene physicsScene, Ray ray, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(raycastHits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_RaycastNonAlloc_Private_Static_Int32_PhysicsScene_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000091C8 File Offset: 0x000073C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175804, XrefRangeEnd = 1175806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_RaycastTest_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_RaycastTest_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0000926C File Offset: 0x0000746C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175806, XrefRangeEnd = 1175808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Internal_Raycast_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, ref RaycastHit hit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hit;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_Raycast_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00009324 File Offset: 0x00007524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175808, XrefRangeEnd = 1175810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Internal_RaycastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Ray ray, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(raycastHits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PhysicsScene.NativeMethodInfoPtr_Internal_RaycastNonAlloc_Injected_Private_Static_Int32_byref_PhysicsScene_byref_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000093E0 File Offset: 0x000075E0
		// Note: this type is marked as 'beforefieldinit'.
		static PhysicsScene()
		{
			Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "PhysicsScene");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr);
			PhysicsScene.NativeFieldInfoPtr_m_Handle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, "m_Handle");
			PhysicsScene.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663376);
			PhysicsScene.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663377);
			PhysicsScene.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663378);
			PhysicsScene.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663379);
			PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663380);
			PhysicsScene.NativeMethodInfoPtr_Internal_RaycastTest_Private_Static_Boolean_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663381);
			PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663382);
			PhysicsScene.NativeMethodInfoPtr_Internal_Raycast_Private_Static_Boolean_PhysicsScene_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663383);
			PhysicsScene.NativeMethodInfoPtr_Raycast_Public_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663384);
			PhysicsScene.NativeMethodInfoPtr_Internal_RaycastNonAlloc_Private_Static_Int32_PhysicsScene_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663385);
			PhysicsScene.NativeMethodInfoPtr_Internal_RaycastTest_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663386);
			PhysicsScene.NativeMethodInfoPtr_Internal_Raycast_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663387);
			PhysicsScene.NativeMethodInfoPtr_Internal_RaycastNonAlloc_Injected_Private_Static_Int32_byref_PhysicsScene_byref_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, 100663388);
			PhysicsScene.IsValid_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.IsValid_Internal_InjectedDelegate>("UnityEngine.PhysicsScene::IsValid_Internal_Injected");
			PhysicsScene.IsEmpty_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.IsEmpty_Internal_InjectedDelegate>("UnityEngine.PhysicsScene::IsEmpty_Internal_Injected");
			PhysicsScene.Query_CapsuleCast_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Query_CapsuleCast_InjectedDelegate>("UnityEngine.PhysicsScene::Query_CapsuleCast_Injected");
			PhysicsScene.Internal_CapsuleCastNonAlloc_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Internal_CapsuleCastNonAlloc_InjectedDelegate>("UnityEngine.PhysicsScene::Internal_CapsuleCastNonAlloc_Injected");
			PhysicsScene.OverlapCapsuleNonAlloc_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.OverlapCapsuleNonAlloc_Internal_InjectedDelegate>("UnityEngine.PhysicsScene::OverlapCapsuleNonAlloc_Internal_Injected");
			PhysicsScene.Query_SphereCast_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Query_SphereCast_InjectedDelegate>("UnityEngine.PhysicsScene::Query_SphereCast_Injected");
			PhysicsScene.Internal_SphereCastNonAlloc_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Internal_SphereCastNonAlloc_InjectedDelegate>("UnityEngine.PhysicsScene::Internal_SphereCastNonAlloc_Injected");
			PhysicsScene.OverlapSphereNonAlloc_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.OverlapSphereNonAlloc_Internal_InjectedDelegate>("UnityEngine.PhysicsScene::OverlapSphereNonAlloc_Internal_Injected");
			PhysicsScene.Query_BoxCast_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Query_BoxCast_InjectedDelegate>("UnityEngine.PhysicsScene::Query_BoxCast_Injected");
			PhysicsScene.OverlapBoxNonAlloc_Internal_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.OverlapBoxNonAlloc_Internal_InjectedDelegate>("UnityEngine.PhysicsScene::OverlapBoxNonAlloc_Internal_Injected");
			PhysicsScene.Internal_BoxCastNonAlloc_InjectedDelegateField = IL2CPP.ResolveICall<PhysicsScene.Internal_BoxCastNonAlloc_InjectedDelegate>("UnityEngine.PhysicsScene::Internal_BoxCastNonAlloc_Injected");
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000095CD File Offset: 0x000077CD
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PhysicsScene>.NativeClassPtr, ref this));
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000095E0 File Offset: 0x000077E0
		public static bool operator ==(PhysicsScene lhs, PhysicsScene rhs)
		{
			return lhs.m_Handle == rhs.m_Handle;
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00009600 File Offset: 0x00007800
		public static bool operator !=(PhysicsScene lhs, PhysicsScene rhs)
		{
			return lhs.m_Handle != rhs.m_Handle;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00009624 File Offset: 0x00007824
		public bool IsValid()
		{
			return PhysicsScene.IsValid_Internal(this);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00009641 File Offset: 0x00007841
		public static bool IsValid_Internal(PhysicsScene physicsScene)
		{
			return PhysicsScene.IsValid_Internal_Injected(ref physicsScene);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0000964C File Offset: 0x0000784C
		public bool IsEmpty()
		{
			bool flag = this.IsValid();
			if (flag)
			{
				return PhysicsScene.IsEmpty_Internal(this);
			}
			throw new InvalidOperationException("Cannot check if physics scene is empty as it is invalid.");
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x0000967E File Offset: 0x0000787E
		public static bool IsEmpty_Internal(PhysicsScene physicsScene)
		{
			return PhysicsScene.IsEmpty_Internal_Injected(ref physicsScene);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00009688 File Offset: 0x00007888
		public void Simulate(float step)
		{
			bool flag = this.IsValid();
			if (flag)
			{
				bool flag2 = this == Physics.defaultPhysicsScene && Physics.autoSimulation;
				if (flag2)
				{
					Debug.LogWarning("PhysicsScene.Simulate(...) was called but auto simulation is active. You should disable auto simulation first before calling this function therefore the simulation was not run.");
				}
				else
				{
					Physics.Simulate_Internal(this, step);
				}
				return;
			}
			throw new InvalidOperationException("Cannot simulate the physics scene as it is invalid.");
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000096E8 File Offset: 0x000078E8
		public static bool Query_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_CapsuleCast_Injected(ref physicsScene, ref point1, ref point2, radius, ref direction, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x0000970C File Offset: 0x0000790C
		public static bool Internal_CapsuleCast(PhysicsScene physicsScene, Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			hitInfo = default(RaycastHit);
			bool flag = magnitude > float.Epsilon;
			bool flag2;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				flag2 = PhysicsScene.Query_CapsuleCast(physicsScene, point1, point2, radius, vector, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x0000975C File Offset: 0x0000795C
		public bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_CapsuleCast(this, point1, point2, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00009788 File Offset: 0x00007988
		public static int Internal_CapsuleCastNonAlloc(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_CapsuleCastNonAlloc_Injected(ref physicsScene, ref p0, ref p1, radius, ref direction, raycastHits, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000097AC File Offset: 0x000079AC
		public int CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			int num;
			if (flag)
			{
				num = PhysicsScene.Internal_CapsuleCastNonAlloc(this, point1, point2, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000097F0 File Offset: 0x000079F0
		public static int OverlapCapsuleNonAlloc_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapCapsuleNonAlloc_Internal_Injected(ref physicsScene, ref point0, ref point1, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00009804 File Offset: 0x00007A04
		public int OverlapCapsule(Vector3 point0, Vector3 point1, float radius, Il2CppReferenceArray<Collider> results, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapCapsuleNonAlloc_Internal(this, point0, point1, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x0000982A File Offset: 0x00007A2A
		public static bool Query_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_SphereCast_Injected(ref physicsScene, ref origin, radius, ref direction, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00009840 File Offset: 0x00007A40
		public static bool Internal_SphereCast(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			hitInfo = default(RaycastHit);
			bool flag = magnitude > float.Epsilon;
			bool flag2;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				flag2 = PhysicsScene.Query_SphereCast(physicsScene, origin, radius, vector, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x0000988C File Offset: 0x00007A8C
		public bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_SphereCast(this, origin, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x000098B4 File Offset: 0x00007AB4
		public static int Internal_SphereCastNonAlloc(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_SphereCastNonAlloc_Injected(ref physicsScene, ref origin, radius, ref direction, raycastHits, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000098CC File Offset: 0x00007ACC
		public int SphereCast(Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			int num;
			if (flag)
			{
				num = PhysicsScene.Internal_SphereCastNonAlloc(this, origin, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x0000990E File Offset: 0x00007B0E
		public static int OverlapSphereNonAlloc_Internal(PhysicsScene physicsScene, Vector3 position, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapSphereNonAlloc_Internal_Injected(ref physicsScene, ref position, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00009920 File Offset: 0x00007B20
		public int OverlapSphere(Vector3 position, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapSphereNonAlloc_Internal(this, position, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00009944 File Offset: 0x00007B44
		public static bool Query_BoxCast(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, ref RaycastHit outHit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_BoxCast_Injected(ref physicsScene, ref center, ref halfExtents, ref direction, ref orientation, maxDistance, ref outHit, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00009968 File Offset: 0x00007B68
		public static bool Internal_BoxCast(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			hitInfo = default(RaycastHit);
			bool flag = magnitude > float.Epsilon;
			bool flag2;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				flag2 = PhysicsScene.Query_BoxCast(physicsScene, center, halfExtents, vector, orientation, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
			}
			else
			{
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000099B8 File Offset: 0x00007BB8
		public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_BoxCast(this, center, halfExtents, orientation, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000099E4 File Offset: 0x00007BE4
		public bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo)
		{
			return PhysicsScene.Internal_BoxCast(this, center, halfExtents, Quaternion.identity, direction, out hitInfo, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00009A13 File Offset: 0x00007C13
		public static int OverlapBoxNonAlloc_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapBoxNonAlloc_Internal_Injected(ref physicsScene, ref center, ref halfExtents, results, ref orientation, mask, queryTriggerInteraction);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00009A28 File Offset: 0x00007C28
		public int OverlapBox(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results, Quaternion orientation, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapBoxNonAlloc_Internal(this, center, halfExtents, results, orientation, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00009A50 File Offset: 0x00007C50
		public int OverlapBox(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results)
		{
			return PhysicsScene.OverlapBoxNonAlloc_Internal(this, center, halfExtents, results, Quaternion.identity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x00009A78 File Offset: 0x00007C78
		public static int Internal_BoxCastNonAlloc(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, Quaternion orientation, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_BoxCastNonAlloc_Injected(ref physicsScene, ref center, ref halfExtents, ref direction, raycastHits, ref orientation, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x00009A9C File Offset: 0x00007C9C
		public int BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results, Quaternion orientation, [Optional] float maxDistance, [Optional] int layerMask, [Optional] QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			int num;
			if (flag)
			{
				num = PhysicsScene.Internal_BoxCastNonAlloc(this, center, halfExtents, direction, results, orientation, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				num = 0;
			}
			return num;
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00009AE0 File Offset: 0x00007CE0
		public int BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results)
		{
			return this.BoxCast(center, halfExtents, direction, results, Quaternion.identity, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00009B0A File Offset: 0x00007D0A
		public static bool IsValid_Internal_Injected(ref PhysicsScene physicsScene)
		{
			return PhysicsScene.IsValid_Internal_InjectedDelegateField(ref physicsScene);
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00009B1A File Offset: 0x00007D1A
		public static bool IsEmpty_Internal_Injected(ref PhysicsScene physicsScene)
		{
			return PhysicsScene.IsEmpty_Internal_InjectedDelegateField(ref physicsScene);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00009B2C File Offset: 0x00007D2C
		public static bool Query_CapsuleCast_Injected(ref PhysicsScene physicsScene, ref Vector3 point1, ref Vector3 point2, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_CapsuleCast_InjectedDelegateField(ref physicsScene, ref point1, ref point2, radius, ref direction, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00009B68 File Offset: 0x00007D68
		public static int Internal_CapsuleCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 p0, ref Vector3 p1, float radius, ref Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_CapsuleCastNonAlloc_InjectedDelegateField(ref physicsScene, ref p0, ref p1, radius, ref direction, IL2CPP.Il2CppObjectBaseToPtr(raycastHits), maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00009BA8 File Offset: 0x00007DA8
		public static int OverlapCapsuleNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapCapsuleNonAlloc_Internal_InjectedDelegateField(ref physicsScene, ref point0, ref point1, radius, IL2CPP.Il2CppObjectBaseToPtr(results), layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00009BD8 File Offset: 0x00007DD8
		public static bool Query_SphereCast_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, ref RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_SphereCast_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, maxDistance, ref hitInfo, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00009C10 File Offset: 0x00007E10
		public static int Internal_SphereCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_SphereCastNonAlloc_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, IL2CPP.Il2CppObjectBaseToPtr(raycastHits), maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060003DA RID: 986 RVA: 0x00009C4C File Offset: 0x00007E4C
		public static int OverlapSphereNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapSphereNonAlloc_Internal_InjectedDelegateField(ref physicsScene, ref position, radius, IL2CPP.Il2CppObjectBaseToPtr(results), layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x00009C78 File Offset: 0x00007E78
		public static bool Query_BoxCast_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, ref Quaternion orientation, float maxDistance, ref RaycastHit outHit, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Query_BoxCast_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, ref direction, ref orientation, maxDistance, ref outHit, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00009CB3 File Offset: 0x00007EB3
		public static int OverlapBoxNonAlloc_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, Il2CppReferenceArray<Collider> results, ref Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.OverlapBoxNonAlloc_Internal_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, IL2CPP.Il2CppObjectBaseToPtr(results), ref orientation, mask, queryTriggerInteraction);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x00009CE0 File Offset: 0x00007EE0
		public static int Internal_BoxCastNonAlloc_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, Il2CppStructArray<RaycastHit> raycastHits, ref Quaternion orientation, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return PhysicsScene.Internal_BoxCastNonAlloc_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, ref direction, IL2CPP.Il2CppObjectBaseToPtr(raycastHits), ref orientation, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeFieldInfoPtr_m_Handle;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_PhysicsScene_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastTest_Private_Static_Boolean_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Raycast_Private_Static_Boolean_PhysicsScene_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastNonAlloc_Private_Static_Int32_PhysicsScene_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastTest_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_Internal_Raycast_Injected_Private_Static_Boolean_byref_PhysicsScene_byref_Ray_Single_byref_RaycastHit_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastNonAlloc_Injected_Private_Static_Int32_byref_PhysicsScene_byref_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000152 RID: 338
		[FieldOffset(0)]
		public int m_Handle;

		// Token: 0x04000153 RID: 339
		private static readonly PhysicsScene.IsValid_Internal_InjectedDelegate IsValid_Internal_InjectedDelegateField;

		// Token: 0x04000154 RID: 340
		private static readonly PhysicsScene.IsEmpty_Internal_InjectedDelegate IsEmpty_Internal_InjectedDelegateField;

		// Token: 0x04000155 RID: 341
		private static readonly PhysicsScene.Query_CapsuleCast_InjectedDelegate Query_CapsuleCast_InjectedDelegateField;

		// Token: 0x04000156 RID: 342
		private static readonly PhysicsScene.Internal_CapsuleCastNonAlloc_InjectedDelegate Internal_CapsuleCastNonAlloc_InjectedDelegateField;

		// Token: 0x04000157 RID: 343
		private static readonly PhysicsScene.OverlapCapsuleNonAlloc_Internal_InjectedDelegate OverlapCapsuleNonAlloc_Internal_InjectedDelegateField;

		// Token: 0x04000158 RID: 344
		private static readonly PhysicsScene.Query_SphereCast_InjectedDelegate Query_SphereCast_InjectedDelegateField;

		// Token: 0x04000159 RID: 345
		private static readonly PhysicsScene.Internal_SphereCastNonAlloc_InjectedDelegate Internal_SphereCastNonAlloc_InjectedDelegateField;

		// Token: 0x0400015A RID: 346
		private static readonly PhysicsScene.OverlapSphereNonAlloc_Internal_InjectedDelegate OverlapSphereNonAlloc_Internal_InjectedDelegateField;

		// Token: 0x0400015B RID: 347
		private static readonly PhysicsScene.Query_BoxCast_InjectedDelegate Query_BoxCast_InjectedDelegateField;

		// Token: 0x0400015C RID: 348
		private static readonly PhysicsScene.OverlapBoxNonAlloc_Internal_InjectedDelegate OverlapBoxNonAlloc_Internal_InjectedDelegateField;

		// Token: 0x0400015D RID: 349
		private static readonly PhysicsScene.Internal_BoxCastNonAlloc_InjectedDelegate Internal_BoxCastNonAlloc_InjectedDelegateField;

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x060003DF RID: 991
		private delegate bool IsValid_Internal_InjectedDelegate(IntPtr physicsScene);

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x060003E1 RID: 993
		private delegate bool IsEmpty_Internal_InjectedDelegate(IntPtr physicsScene);

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x060003E3 RID: 995
		private delegate bool Query_CapsuleCast_InjectedDelegate(IntPtr physicsScene, IntPtr point1, IntPtr point2, float radius, IntPtr direction, float maxDistance, IntPtr hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x060003E5 RID: 997
		private delegate int Internal_CapsuleCastNonAlloc_InjectedDelegate(IntPtr physicsScene, IntPtr p0, IntPtr p1, float radius, IntPtr direction, IntPtr raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x060003E7 RID: 999
		private delegate int OverlapCapsuleNonAlloc_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point0, IntPtr point1, float radius, IntPtr results, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x060003E9 RID: 1001
		private delegate bool Query_SphereCast_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, float maxDistance, IntPtr hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x060003EB RID: 1003
		private delegate int Internal_SphereCastNonAlloc_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, IntPtr raycastHits, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x060003ED RID: 1005
		private delegate int OverlapSphereNonAlloc_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr position, float radius, IntPtr results, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x060003EF RID: 1007
		private delegate bool Query_BoxCast_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr direction, IntPtr orientation, float maxDistance, IntPtr outHit, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C5 RID: 197
		// (Invoke) Token: 0x060003F1 RID: 1009
		private delegate int OverlapBoxNonAlloc_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr results, IntPtr orientation, int mask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x020000C6 RID: 198
		// (Invoke) Token: 0x060003F3 RID: 1011
		private delegate int Internal_BoxCastNonAlloc_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr direction, IntPtr raycastHits, IntPtr orientation, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);
	}
}
