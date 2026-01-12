using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	public class Physics : Object
	{
		// Token: 0x0600003E RID: 62 RVA: 0x00002A5C File Offset: 0x00000C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175345, XrefRangeEnd = 1175351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnSceneContactModify(PhysicsScene scene, IntPtr buffer, int count, bool isCCD)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref buffer;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCCD;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_OnSceneContactModify_Private_Static_Void_PhysicsScene_IntPtr_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002ADC File Offset: 0x00000CDC
		public unsafe static PhysicsScene defaultPhysicsScene
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175351, XrefRangeEnd = 1175353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_get_defaultPhysicsScene_Public_Static_get_PhysicsScene_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002B20 File Offset: 0x00000D20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175353, XrefRangeEnd = 1175364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00002BC0 File Offset: 0x00000DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175364, XrefRangeEnd = 1175375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00002C4C File Offset: 0x00000E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175375, XrefRangeEnd = 1175386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000043 RID: 67 RVA: 0x00002CC8 File Offset: 0x00000EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175386, XrefRangeEnd = 1175397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002D30 File Offset: 0x00000F30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175397, XrefRangeEnd = 1175400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002DE4 File Offset: 0x00000FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175400, XrefRangeEnd = 1175403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002E84 File Offset: 0x00001084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175403, XrefRangeEnd = 1175414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00002F14 File Offset: 0x00001114
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1175425, RefRangeEnd = 1175434, XrefRangeStart = 1175414, XrefRangeEnd = 1175425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002F90 File Offset: 0x00001190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175434, XrefRangeEnd = 1175447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000301C File Offset: 0x0000121C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175447, XrefRangeEnd = 1175460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003098 File Offset: 0x00001298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175460, XrefRangeEnd = 1175473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003100 File Offset: 0x00001300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175473, XrefRangeEnd = 1175486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00003154 File Offset: 0x00001354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175486, XrefRangeEnd = 1175491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000031F4 File Offset: 0x000013F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175496, RefRangeEnd = 1175497, XrefRangeStart = 1175491, XrefRangeEnd = 1175496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003284 File Offset: 0x00001484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175510, RefRangeEnd = 1175511, XrefRangeStart = 1175497, XrefRangeEnd = 1175510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600004F RID: 79 RVA: 0x00003300 File Offset: 0x00001500
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1175524, RefRangeEnd = 1175528, XrefRangeStart = 1175511, XrefRangeEnd = 1175524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Raycast(Ray ray, out RaycastHit hitInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &hitInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003368 File Offset: 0x00001568
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175528, XrefRangeEnd = 1175530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> Internal_RaycastAll(PhysicsScene physicsScene, Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Internal_RaycastAll_Private_Static_Il2CppStructArray_1_RaycastHit_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003410 File Offset: 0x00001610
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1175540, RefRangeEnd = 1175548, XrefRangeStart = 1175530, XrefRangeEnd = 1175540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x000034B8 File Offset: 0x000016B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175548, XrefRangeEnd = 1175549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x0000354C File Offset: 0x0000174C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175549, XrefRangeEnd = 1175550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000035CC File Offset: 0x000017CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175550, XrefRangeEnd = 1175551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Vector3 origin, Vector3 direction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003638 File Offset: 0x00001838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175551, XrefRangeEnd = 1175554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Ray ray, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000036CC File Offset: 0x000018CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175554, XrefRangeEnd = 1175557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Ray ray, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000374C File Offset: 0x0000194C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175557, XrefRangeEnd = 1175560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Ray ray, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000058 RID: 88 RVA: 0x000037B8 File Offset: 0x000019B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175560, XrefRangeEnd = 1175563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> RaycastAll(Ray ray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00003814 File Offset: 0x00001A14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175563, XrefRangeEnd = 1175568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Ray ray, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005A RID: 90 RVA: 0x000038B8 File Offset: 0x00001AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175568, XrefRangeEnd = 1175573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Ray ray, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005B RID: 91 RVA: 0x0000394C File Offset: 0x00001B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175573, XrefRangeEnd = 1175578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Ray ray, Il2CppStructArray<RaycastHit> results, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000039CC File Offset: 0x00001BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175578, XrefRangeEnd = 1175583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Ray ray, Il2CppStructArray<RaycastHit> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ray;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003A38 File Offset: 0x00001C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175583, XrefRangeEnd = 1175586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Vector3 origin, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003AF0 File Offset: 0x00001CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1175589, RefRangeEnd = 1175590, XrefRangeStart = 1175586, XrefRangeEnd = 1175589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Vector3 origin, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003B94 File Offset: 0x00001D94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175590, XrefRangeEnd = 1175593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Vector3 origin, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00003C28 File Offset: 0x00001E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175593, XrefRangeEnd = 1175596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RaycastNonAlloc(Vector3 origin, Vector3 direction, Il2CppStructArray<RaycastHit> results)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref origin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00003CA8 File Offset: 0x00001EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175596, XrefRangeEnd = 1175598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_defaultPhysicsScene_Injected(out PhysicsScene ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_get_defaultPhysicsScene_Injected_Private_Static_Void_byref_PhysicsScene_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00003CF0 File Offset: 0x00001EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1175598, XrefRangeEnd = 1175600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<RaycastHit> Internal_RaycastAll_Injected(ref PhysicsScene physicsScene, ref Ray ray, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &physicsScene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ray;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDistance;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref queryTriggerInteraction;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Physics.NativeMethodInfoPtr_Internal_RaycastAll_Injected_Private_Static_Il2CppStructArray_1_RaycastHit_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr3) : null;
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003D98 File Offset: 0x00001F98
		// Note: this type is marked as 'beforefieldinit'.
		static Physics()
		{
			Il2CppClassPointerStore<Physics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.PhysicsModule.dll", "UnityEngine", "Physics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Physics>.NativeClassPtr);
			Physics.NativeFieldInfoPtr_ContactModifyEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Physics>.NativeClassPtr, "ContactModifyEvent");
			Physics.NativeFieldInfoPtr_ContactModifyEventCCD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Physics>.NativeClassPtr, "ContactModifyEventCCD");
			Physics.NativeMethodInfoPtr_OnSceneContactModify_Private_Static_Void_PhysicsScene_IntPtr_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663298);
			Physics.NativeMethodInfoPtr_get_defaultPhysicsScene_Public_Static_get_PhysicsScene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663299);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663300);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663301);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663302);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663303);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663304);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663305);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663306);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663307);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663308);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663309);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663310);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663311);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663312);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663313);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663314);
			Physics.NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663315);
			Physics.NativeMethodInfoPtr_Internal_RaycastAll_Private_Static_Il2CppStructArray_1_RaycastHit_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663316);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663317);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663318);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663319);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663320);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663321);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663322);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663323);
			Physics.NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663324);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663325);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663326);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663327);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663328);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663329);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663330);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663331);
			Physics.NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663332);
			Physics.NativeMethodInfoPtr_get_defaultPhysicsScene_Injected_Private_Static_Void_byref_PhysicsScene_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663333);
			Physics.NativeMethodInfoPtr_Internal_RaycastAll_Injected_Private_Static_Il2CppStructArray_1_RaycastHit_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Physics>.NativeClassPtr, 100663334);
			Physics.get_defaultContactOffsetDelegateField = IL2CPP.ResolveICall<Physics.get_defaultContactOffsetDelegate>("UnityEngine.Physics::get_defaultContactOffset");
			Physics.set_defaultContactOffsetDelegateField = IL2CPP.ResolveICall<Physics.set_defaultContactOffsetDelegate>("UnityEngine.Physics::set_defaultContactOffset");
			Physics.get_sleepThresholdDelegateField = IL2CPP.ResolveICall<Physics.get_sleepThresholdDelegate>("UnityEngine.Physics::get_sleepThreshold");
			Physics.set_sleepThresholdDelegateField = IL2CPP.ResolveICall<Physics.set_sleepThresholdDelegate>("UnityEngine.Physics::set_sleepThreshold");
			Physics.get_queriesHitTriggersDelegateField = IL2CPP.ResolveICall<Physics.get_queriesHitTriggersDelegate>("UnityEngine.Physics::get_queriesHitTriggers");
			Physics.set_queriesHitTriggersDelegateField = IL2CPP.ResolveICall<Physics.set_queriesHitTriggersDelegate>("UnityEngine.Physics::set_queriesHitTriggers");
			Physics.get_queriesHitBackfacesDelegateField = IL2CPP.ResolveICall<Physics.get_queriesHitBackfacesDelegate>("UnityEngine.Physics::get_queriesHitBackfaces");
			Physics.set_queriesHitBackfacesDelegateField = IL2CPP.ResolveICall<Physics.set_queriesHitBackfacesDelegate>("UnityEngine.Physics::set_queriesHitBackfaces");
			Physics.get_bounceThresholdDelegateField = IL2CPP.ResolveICall<Physics.get_bounceThresholdDelegate>("UnityEngine.Physics::get_bounceThreshold");
			Physics.set_bounceThresholdDelegateField = IL2CPP.ResolveICall<Physics.set_bounceThresholdDelegate>("UnityEngine.Physics::set_bounceThreshold");
			Physics.get_defaultMaxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<Physics.get_defaultMaxDepenetrationVelocityDelegate>("UnityEngine.Physics::get_defaultMaxDepenetrationVelocity");
			Physics.set_defaultMaxDepenetrationVelocityDelegateField = IL2CPP.ResolveICall<Physics.set_defaultMaxDepenetrationVelocityDelegate>("UnityEngine.Physics::set_defaultMaxDepenetrationVelocity");
			Physics.get_defaultSolverIterationsDelegateField = IL2CPP.ResolveICall<Physics.get_defaultSolverIterationsDelegate>("UnityEngine.Physics::get_defaultSolverIterations");
			Physics.set_defaultSolverIterationsDelegateField = IL2CPP.ResolveICall<Physics.set_defaultSolverIterationsDelegate>("UnityEngine.Physics::set_defaultSolverIterations");
			Physics.get_defaultSolverVelocityIterationsDelegateField = IL2CPP.ResolveICall<Physics.get_defaultSolverVelocityIterationsDelegate>("UnityEngine.Physics::get_defaultSolverVelocityIterations");
			Physics.set_defaultSolverVelocityIterationsDelegateField = IL2CPP.ResolveICall<Physics.set_defaultSolverVelocityIterationsDelegate>("UnityEngine.Physics::set_defaultSolverVelocityIterations");
			Physics.get_defaultMaxAngularSpeedDelegateField = IL2CPP.ResolveICall<Physics.get_defaultMaxAngularSpeedDelegate>("UnityEngine.Physics::get_defaultMaxAngularSpeed");
			Physics.set_defaultMaxAngularSpeedDelegateField = IL2CPP.ResolveICall<Physics.set_defaultMaxAngularSpeedDelegate>("UnityEngine.Physics::set_defaultMaxAngularSpeed");
			Physics.get_improvedPatchFrictionDelegateField = IL2CPP.ResolveICall<Physics.get_improvedPatchFrictionDelegate>("UnityEngine.Physics::get_improvedPatchFriction");
			Physics.set_improvedPatchFrictionDelegateField = IL2CPP.ResolveICall<Physics.set_improvedPatchFrictionDelegate>("UnityEngine.Physics::set_improvedPatchFriction");
			Physics.IgnoreCollisionDelegateField = IL2CPP.ResolveICall<Physics.IgnoreCollisionDelegate>("UnityEngine.Physics::IgnoreCollision");
			Physics.IgnoreLayerCollisionDelegateField = IL2CPP.ResolveICall<Physics.IgnoreLayerCollisionDelegate>("UnityEngine.Physics::IgnoreLayerCollision");
			Physics.GetIgnoreLayerCollisionDelegateField = IL2CPP.ResolveICall<Physics.GetIgnoreLayerCollisionDelegate>("UnityEngine.Physics::GetIgnoreLayerCollision");
			Physics.GetIgnoreCollisionDelegateField = IL2CPP.ResolveICall<Physics.GetIgnoreCollisionDelegate>("UnityEngine.Physics::GetIgnoreCollision");
			Physics.get_autoSimulationDelegateField = IL2CPP.ResolveICall<Physics.get_autoSimulationDelegate>("UnityEngine.Physics::get_autoSimulation");
			Physics.set_autoSimulationDelegateField = IL2CPP.ResolveICall<Physics.set_autoSimulationDelegate>("UnityEngine.Physics::set_autoSimulation");
			Physics.SyncTransformsDelegateField = IL2CPP.ResolveICall<Physics.SyncTransformsDelegate>("UnityEngine.Physics::SyncTransforms");
			Physics.get_autoSyncTransformsDelegateField = IL2CPP.ResolveICall<Physics.get_autoSyncTransformsDelegate>("UnityEngine.Physics::get_autoSyncTransforms");
			Physics.set_autoSyncTransformsDelegateField = IL2CPP.ResolveICall<Physics.set_autoSyncTransformsDelegate>("UnityEngine.Physics::set_autoSyncTransforms");
			Physics.get_reuseCollisionCallbacksDelegateField = IL2CPP.ResolveICall<Physics.get_reuseCollisionCallbacksDelegate>("UnityEngine.Physics::get_reuseCollisionCallbacks");
			Physics.set_reuseCollisionCallbacksDelegateField = IL2CPP.ResolveICall<Physics.set_reuseCollisionCallbacksDelegate>("UnityEngine.Physics::set_reuseCollisionCallbacks");
			Physics.get_interCollisionDistanceDelegateField = IL2CPP.ResolveICall<Physics.get_interCollisionDistanceDelegate>("UnityEngine.Physics::get_interCollisionDistance");
			Physics.set_interCollisionDistanceDelegateField = IL2CPP.ResolveICall<Physics.set_interCollisionDistanceDelegate>("UnityEngine.Physics::set_interCollisionDistance");
			Physics.get_interCollisionStiffnessDelegateField = IL2CPP.ResolveICall<Physics.get_interCollisionStiffnessDelegate>("UnityEngine.Physics::get_interCollisionStiffness");
			Physics.set_interCollisionStiffnessDelegateField = IL2CPP.ResolveICall<Physics.set_interCollisionStiffnessDelegate>("UnityEngine.Physics::set_interCollisionStiffness");
			Physics.get_interCollisionSettingsToggleDelegateField = IL2CPP.ResolveICall<Physics.get_interCollisionSettingsToggleDelegate>("UnityEngine.Physics::get_interCollisionSettingsToggle");
			Physics.set_interCollisionSettingsToggleDelegateField = IL2CPP.ResolveICall<Physics.set_interCollisionSettingsToggleDelegate>("UnityEngine.Physics::set_interCollisionSettingsToggle");
			Physics.BakeMeshDelegateField = IL2CPP.ResolveICall<Physics.BakeMeshDelegate>("UnityEngine.Physics::BakeMesh");
			Physics.get_gravity_InjectedDelegateField = IL2CPP.ResolveICall<Physics.get_gravity_InjectedDelegate>("UnityEngine.Physics::get_gravity_Injected");
			Physics.set_gravity_InjectedDelegateField = IL2CPP.ResolveICall<Physics.set_gravity_InjectedDelegate>("UnityEngine.Physics::set_gravity_Injected");
			Physics.Query_CapsuleCastAll_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Query_CapsuleCastAll_InjectedDelegate>("UnityEngine.Physics::Query_CapsuleCastAll_Injected");
			Physics.Query_SphereCastAll_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Query_SphereCastAll_InjectedDelegate>("UnityEngine.Physics::Query_SphereCastAll_Injected");
			Physics.OverlapCapsule_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.OverlapCapsule_Internal_InjectedDelegate>("UnityEngine.Physics::OverlapCapsule_Internal_Injected");
			Physics.OverlapSphere_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.OverlapSphere_Internal_InjectedDelegate>("UnityEngine.Physics::OverlapSphere_Internal_Injected");
			Physics.Simulate_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Simulate_Internal_InjectedDelegate>("UnityEngine.Physics::Simulate_Internal_Injected");
			Physics.Query_ComputePenetration_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Query_ComputePenetration_InjectedDelegate>("UnityEngine.Physics::Query_ComputePenetration_Injected");
			Physics.Query_ClosestPoint_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Query_ClosestPoint_InjectedDelegate>("UnityEngine.Physics::Query_ClosestPoint_Injected");
			Physics.get_clothGravity_InjectedDelegateField = IL2CPP.ResolveICall<Physics.get_clothGravity_InjectedDelegate>("UnityEngine.Physics::get_clothGravity_Injected");
			Physics.set_clothGravity_InjectedDelegateField = IL2CPP.ResolveICall<Physics.set_clothGravity_InjectedDelegate>("UnityEngine.Physics::set_clothGravity_Injected");
			Physics.CheckSphere_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.CheckSphere_Internal_InjectedDelegate>("UnityEngine.Physics::CheckSphere_Internal_Injected");
			Physics.CheckCapsule_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.CheckCapsule_Internal_InjectedDelegate>("UnityEngine.Physics::CheckCapsule_Internal_Injected");
			Physics.CheckBox_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.CheckBox_Internal_InjectedDelegate>("UnityEngine.Physics::CheckBox_Internal_Injected");
			Physics.OverlapBox_Internal_InjectedDelegateField = IL2CPP.ResolveICall<Physics.OverlapBox_Internal_InjectedDelegate>("UnityEngine.Physics::OverlapBox_Internal_Injected");
			Physics.Internal_BoxCastAll_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Internal_BoxCastAll_InjectedDelegate>("UnityEngine.Physics::Internal_BoxCastAll_Injected");
			Physics.Internal_RebuildBroadphaseRegions_InjectedDelegateField = IL2CPP.ResolveICall<Physics.Internal_RebuildBroadphaseRegions_InjectedDelegate>("UnityEngine.Physics::Internal_RebuildBroadphaseRegions_Injected");
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000210C File Offset: 0x0000030C
		public Physics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000065 RID: 101 RVA: 0x00004410 File Offset: 0x00002610
		// (set) Token: 0x06000066 RID: 102 RVA: 0x0000443B File Offset: 0x0000263B
		public unsafe static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Physics.NativeFieldInfoPtr_ContactModifyEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PhysicsScene, NativeArray<ModifiableContactPair>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Physics.NativeFieldInfoPtr_ContactModifyEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00004450 File Offset: 0x00002650
		// (set) Token: 0x06000068 RID: 104 RVA: 0x0000447B File Offset: 0x0000267B
		public unsafe static Action<PhysicsScene, NativeArray<ModifiableContactPair>> ContactModifyEventCCD
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Physics.NativeFieldInfoPtr_ContactModifyEventCCD, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PhysicsScene, NativeArray<ModifiableContactPair>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Physics.NativeFieldInfoPtr_ContactModifyEventCCD, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00004490 File Offset: 0x00002690
		// (set) Token: 0x0600006A RID: 106 RVA: 0x000044A7 File Offset: 0x000026A7
		public static float minPenetrationForPenalty
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600006B RID: 107 RVA: 0x000044AC File Offset: 0x000026AC
		// (set) Token: 0x0600006C RID: 108 RVA: 0x000044C3 File Offset: 0x000026C3
		public static float bounceTreshold
		{
			get
			{
				return Physics.bounceThreshold;
			}
			set
			{
				Physics.bounceThreshold = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600006D RID: 109 RVA: 0x000044D0 File Offset: 0x000026D0
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000044A7 File Offset: 0x000026A7
		public static float sleepVelocity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000044E8 File Offset: 0x000026E8
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000044A7 File Offset: 0x000026A7
		public static float sleepAngularVelocity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00004500 File Offset: 0x00002700
		// (set) Token: 0x06000072 RID: 114 RVA: 0x000044A7 File Offset: 0x000026A7
		public static float maxAngularVelocity
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00004518 File Offset: 0x00002718
		// (set) Token: 0x06000074 RID: 116 RVA: 0x0000452F File Offset: 0x0000272F
		public static int solverIterationCount
		{
			get
			{
				return Physics.defaultSolverIterations;
			}
			set
			{
				Physics.defaultSolverIterations = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000075 RID: 117 RVA: 0x0000453C File Offset: 0x0000273C
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00004553 File Offset: 0x00002753
		public static int solverVelocityIterationCount
		{
			get
			{
				return Physics.defaultSolverVelocityIterations;
			}
			set
			{
				Physics.defaultSolverVelocityIterations = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00004560 File Offset: 0x00002760
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000044A7 File Offset: 0x000026A7
		public static float penetrationPenaltyForce
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00004578 File Offset: 0x00002778
		// (set) Token: 0x0600007A RID: 122 RVA: 0x0000458D File Offset: 0x0000278D
		public static Vector3 gravity
		{
			get
			{
				Vector3 vector;
				Physics.get_gravity_Injected(out vector);
				return vector;
			}
			set
			{
				Physics.set_gravity_Injected(ref value);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00004596 File Offset: 0x00002796
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000045A2 File Offset: 0x000027A2
		public static float defaultContactOffset
		{
			get
			{
				return Physics.get_defaultContactOffsetDelegateField();
			}
			set
			{
				Physics.set_defaultContactOffsetDelegateField(value);
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000045B2 File Offset: 0x000027B2
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000045BE File Offset: 0x000027BE
		public static float sleepThreshold
		{
			get
			{
				return Physics.get_sleepThresholdDelegateField();
			}
			set
			{
				Physics.set_sleepThresholdDelegateField(value);
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600007F RID: 127 RVA: 0x000045CE File Offset: 0x000027CE
		// (set) Token: 0x06000080 RID: 128 RVA: 0x000045DA File Offset: 0x000027DA
		public static bool queriesHitTriggers
		{
			get
			{
				return Physics.get_queriesHitTriggersDelegateField();
			}
			set
			{
				Physics.set_queriesHitTriggersDelegateField(value);
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000081 RID: 129 RVA: 0x000045EA File Offset: 0x000027EA
		// (set) Token: 0x06000082 RID: 130 RVA: 0x000045F6 File Offset: 0x000027F6
		public static bool queriesHitBackfaces
		{
			get
			{
				return Physics.get_queriesHitBackfacesDelegateField();
			}
			set
			{
				Physics.set_queriesHitBackfacesDelegateField(value);
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00004606 File Offset: 0x00002806
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00004612 File Offset: 0x00002812
		public static float bounceThreshold
		{
			get
			{
				return Physics.get_bounceThresholdDelegateField();
			}
			set
			{
				Physics.set_bounceThresholdDelegateField(value);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00004622 File Offset: 0x00002822
		// (set) Token: 0x06000086 RID: 134 RVA: 0x0000462E File Offset: 0x0000282E
		public static float defaultMaxDepenetrationVelocity
		{
			get
			{
				return Physics.get_defaultMaxDepenetrationVelocityDelegateField();
			}
			set
			{
				Physics.set_defaultMaxDepenetrationVelocityDelegateField(value);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000087 RID: 135 RVA: 0x0000463E File Offset: 0x0000283E
		// (set) Token: 0x06000088 RID: 136 RVA: 0x0000464A File Offset: 0x0000284A
		public static int defaultSolverIterations
		{
			get
			{
				return Physics.get_defaultSolverIterationsDelegateField();
			}
			set
			{
				Physics.set_defaultSolverIterationsDelegateField(value);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000089 RID: 137 RVA: 0x0000465A File Offset: 0x0000285A
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00004666 File Offset: 0x00002866
		public static int defaultSolverVelocityIterations
		{
			get
			{
				return Physics.get_defaultSolverVelocityIterationsDelegateField();
			}
			set
			{
				Physics.set_defaultSolverVelocityIterationsDelegateField(value);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00004676 File Offset: 0x00002876
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00004682 File Offset: 0x00002882
		public static float defaultMaxAngularSpeed
		{
			get
			{
				return Physics.get_defaultMaxAngularSpeedDelegateField();
			}
			set
			{
				Physics.set_defaultMaxAngularSpeedDelegateField(value);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00004692 File Offset: 0x00002892
		// (set) Token: 0x0600008E RID: 142 RVA: 0x0000469E File Offset: 0x0000289E
		public static bool improvedPatchFriction
		{
			get
			{
				return Physics.get_improvedPatchFrictionDelegateField();
			}
			set
			{
				Physics.set_improvedPatchFrictionDelegateField(value);
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000046AE File Offset: 0x000028AE
		public static void IgnoreCollision(Collider collider1, Collider collider2, bool ignore)
		{
			Physics.IgnoreCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider1), IL2CPP.Il2CppObjectBaseToPtr(collider2), ignore);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x000046D0 File Offset: 0x000028D0
		public static void IgnoreCollision(Collider collider1, Collider collider2)
		{
			Physics.IgnoreCollision(collider1, collider2, true);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000046DC File Offset: 0x000028DC
		public static void IgnoreLayerCollision(int layer1, int layer2, bool ignore)
		{
			Physics.IgnoreLayerCollisionDelegateField(layer1, layer2, ignore);
		}

		// Token: 0x06000092 RID: 146 RVA: 0x000046F4 File Offset: 0x000028F4
		public static void IgnoreLayerCollision(int layer1, int layer2)
		{
			Physics.IgnoreLayerCollision(layer1, layer2, true);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004700 File Offset: 0x00002900
		public static bool GetIgnoreLayerCollision(int layer1, int layer2)
		{
			return Physics.GetIgnoreLayerCollisionDelegateField(layer1, layer2);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004714 File Offset: 0x00002914
		public static bool GetIgnoreCollision(Collider collider1, Collider collider2)
		{
			return Physics.GetIgnoreCollisionDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider1), IL2CPP.Il2CppObjectBaseToPtr(collider2));
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004734 File Offset: 0x00002934
		public static bool Linecast(Vector3 start, Vector3 end, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			Vector3 vector = end - start;
			return Physics.defaultPhysicsScene.Raycast(start, vector, vector.magnitude, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004768 File Offset: 0x00002968
		public static bool Linecast(Vector3 start, Vector3 end, int layerMask)
		{
			return Physics.Linecast(start, end, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004784 File Offset: 0x00002984
		public static bool Linecast(Vector3 start, Vector3 end)
		{
			return Physics.Linecast(start, end, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000047A0 File Offset: 0x000029A0
		public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			Vector3 vector = end - start;
			return Physics.defaultPhysicsScene.Raycast(start, vector, out hitInfo, vector.magnitude, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000047D4 File Offset: 0x000029D4
		public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo, int layerMask)
		{
			return Physics.Linecast(start, end, out hitInfo, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000047F0 File Offset: 0x000029F0
		public static bool Linecast(Vector3 start, Vector3 end, out RaycastHit hitInfo)
		{
			return Physics.Linecast(start, end, out hitInfo, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004810 File Offset: 0x00002A10
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			RaycastHit raycastHit;
			return Physics.defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, out raycastHit, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000483C File Offset: 0x00002A3C
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0000485C File Offset: 0x00002A5C
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000487C File Offset: 0x00002A7C
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000048A0 File Offset: 0x00002AA0
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000048CC File Offset: 0x00002ACC
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000048F0 File Offset: 0x00002AF0
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, out hitInfo, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004914 File Offset: 0x00002B14
		public static bool CapsuleCast(Vector3 point1, Vector3 point2, float radius, Vector3 direction, out RaycastHit hitInfo)
		{
			return Physics.CapsuleCast(point1, point2, radius, direction, out hitInfo, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x0000493C File Offset: 0x00002B3C
		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004968 File Offset: 0x00002B68
		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			return Physics.SphereCast(origin, radius, direction, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004988 File Offset: 0x00002B88
		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
		{
			return Physics.SphereCast(origin, radius, direction, out hitInfo, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000049A8 File Offset: 0x00002BA8
		public static bool SphereCast(Vector3 origin, float radius, Vector3 direction, out RaycastHit hitInfo)
		{
			return Physics.SphereCast(origin, radius, direction, out hitInfo, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000049CC File Offset: 0x00002BCC
		public static bool SphereCast(Ray ray, float radius, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			RaycastHit raycastHit;
			return Physics.SphereCast(ray.origin, radius, ray.direction, out raycastHit, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000049F8 File Offset: 0x00002BF8
		public static bool SphereCast(Ray ray, float radius, float maxDistance, int layerMask)
		{
			return Physics.SphereCast(ray, radius, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004A14 File Offset: 0x00002C14
		public static bool SphereCast(Ray ray, float radius, float maxDistance)
		{
			return Physics.SphereCast(ray, radius, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004A34 File Offset: 0x00002C34
		public static bool SphereCast(Ray ray, float radius)
		{
			return Physics.SphereCast(ray, radius, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004A58 File Offset: 0x00002C58
		public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.SphereCast(ray.origin, radius, ray.direction, out hitInfo, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004A84 File Offset: 0x00002C84
		public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance, int layerMask)
		{
			return Physics.SphereCast(ray, radius, out hitInfo, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004AA4 File Offset: 0x00002CA4
		public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo, float maxDistance)
		{
			return Physics.SphereCast(ray, radius, out hitInfo, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00004AC4 File Offset: 0x00002CC4
		public static bool SphereCast(Ray ray, float radius, out RaycastHit hitInfo)
		{
			return Physics.SphereCast(ray, radius, out hitInfo, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			RaycastHit raycastHit;
			return Physics.defaultPhysicsScene.BoxCast(center, halfExtents, direction, out raycastHit, orientation, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004B14 File Offset: 0x00002D14
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask)
		{
			return Physics.BoxCast(center, halfExtents, direction, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00004B34 File Offset: 0x00002D34
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance)
		{
			return Physics.BoxCast(center, halfExtents, direction, orientation, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004B54 File Offset: 0x00002D54
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation)
		{
			return Physics.BoxCast(center, halfExtents, direction, orientation, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004B78 File Offset: 0x00002D78
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction)
		{
			return Physics.BoxCast(center, halfExtents, direction, Quaternion.identity, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004BA0 File Offset: 0x00002DA0
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004BCC File Offset: 0x00002DCC
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance, int layerMask)
		{
			return Physics.BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004BF0 File Offset: 0x00002DF0
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation, float maxDistance)
		{
			return Physics.BoxCast(center, halfExtents, direction, out hitInfo, orientation, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004C14 File Offset: 0x00002E14
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo, Quaternion orientation)
		{
			return Physics.BoxCast(center, halfExtents, direction, out hitInfo, orientation, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004C3C File Offset: 0x00002E3C
		public static bool BoxCast(Vector3 center, Vector3 halfExtents, Vector3 direction, out RaycastHit hitInfo)
		{
			return Physics.BoxCast(center, halfExtents, direction, out hitInfo, Quaternion.identity, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004C64 File Offset: 0x00002E64
		public static Il2CppStructArray<RaycastHit> Query_CapsuleCastAll(PhysicsScene physicsScene, Vector3 p0, Vector3 p1, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.Query_CapsuleCastAll_Injected(ref physicsScene, ref p0, ref p1, radius, ref direction, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004C7C File Offset: 0x00002E7C
		public static Il2CppStructArray<RaycastHit> CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			Il2CppStructArray<RaycastHit> il2CppStructArray;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				il2CppStructArray = Physics.Query_CapsuleCastAll(Physics.defaultPhysicsScene, point1, point2, radius, vector, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				il2CppStructArray = new RaycastHit[0];
			}
			return il2CppStructArray;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004CCC File Offset: 0x00002ECC
		public static Il2CppStructArray<RaycastHit> CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance, int layerMask)
		{
			return Physics.CapsuleCastAll(point1, point2, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004CEC File Offset: 0x00002EEC
		public static Il2CppStructArray<RaycastHit> CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction, float maxDistance)
		{
			return Physics.CapsuleCastAll(point1, point2, radius, direction, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004D0C File Offset: 0x00002F0C
		public static Il2CppStructArray<RaycastHit> CapsuleCastAll(Vector3 point1, Vector3 point2, float radius, Vector3 direction)
		{
			return Physics.CapsuleCastAll(point1, point2, radius, direction, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004D2F File Offset: 0x00002F2F
		public static Il2CppStructArray<RaycastHit> Query_SphereCastAll(PhysicsScene physicsScene, Vector3 origin, float radius, Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.Query_SphereCastAll_Injected(ref physicsScene, ref origin, radius, ref direction, maxDistance, mask, queryTriggerInteraction);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004D44 File Offset: 0x00002F44
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			Il2CppStructArray<RaycastHit> il2CppStructArray;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				il2CppStructArray = Physics.Query_SphereCastAll(Physics.defaultPhysicsScene, origin, radius, vector, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				il2CppStructArray = new RaycastHit[0];
			}
			return il2CppStructArray;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004D90 File Offset: 0x00002F90
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance, int layerMask)
		{
			return Physics.SphereCastAll(origin, radius, direction, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004DB0 File Offset: 0x00002FB0
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Vector3 origin, float radius, Vector3 direction, float maxDistance)
		{
			return Physics.SphereCastAll(origin, radius, direction, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Vector3 origin, float radius, Vector3 direction)
		{
			return Physics.SphereCastAll(origin, radius, direction, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004DF4 File Offset: 0x00002FF4
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Ray ray, float radius, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.SphereCastAll(ray.origin, radius, ray.direction, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004E20 File Offset: 0x00003020
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Ray ray, float radius, float maxDistance, int layerMask)
		{
			return Physics.SphereCastAll(ray, radius, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004E3C File Offset: 0x0000303C
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Ray ray, float radius, float maxDistance)
		{
			return Physics.SphereCastAll(ray, radius, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004E5C File Offset: 0x0000305C
		public static Il2CppStructArray<RaycastHit> SphereCastAll(Ray ray, float radius)
		{
			return Physics.SphereCastAll(ray, radius, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004E7D File Offset: 0x0000307D
		public static Il2CppReferenceArray<Collider> OverlapCapsule_Internal(PhysicsScene physicsScene, Vector3 point0, Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapCapsule_Internal_Injected(ref physicsScene, ref point0, ref point1, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004E90 File Offset: 0x00003090
		public static Il2CppReferenceArray<Collider> OverlapCapsule(Vector3 point0, Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapCapsule_Internal(Physics.defaultPhysicsScene, point0, point1, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004EB4 File Offset: 0x000030B4
		public static Il2CppReferenceArray<Collider> OverlapCapsule(Vector3 point0, Vector3 point1, float radius, int layerMask)
		{
			return Physics.OverlapCapsule(point0, point1, radius, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004ED0 File Offset: 0x000030D0
		public static Il2CppReferenceArray<Collider> OverlapCapsule(Vector3 point0, Vector3 point1, float radius)
		{
			return Physics.OverlapCapsule(point0, point1, radius, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004EEC File Offset: 0x000030EC
		public static Il2CppReferenceArray<Collider> OverlapSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapSphere_Internal_Injected(ref physicsScene, ref position, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004EFC File Offset: 0x000030FC
		public static Il2CppReferenceArray<Collider> OverlapSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapSphere_Internal(Physics.defaultPhysicsScene, position, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004F1C File Offset: 0x0000311C
		public static Il2CppReferenceArray<Collider> OverlapSphere(Vector3 position, float radius, int layerMask)
		{
			return Physics.OverlapSphere(position, radius, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004F38 File Offset: 0x00003138
		public static Il2CppReferenceArray<Collider> OverlapSphere(Vector3 position, float radius)
		{
			return Physics.OverlapSphere(position, radius, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00004F53 File Offset: 0x00003153
		public static void Simulate_Internal(PhysicsScene physicsScene, float step)
		{
			Physics.Simulate_Internal_Injected(ref physicsScene, step);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004F60 File Offset: 0x00003160
		public static void Simulate(float step)
		{
			bool autoSimulation = Physics.autoSimulation;
			if (autoSimulation)
			{
				Debug.LogWarning("Physics.Simulate(...) was called but auto simulation is active. You should disable auto simulation first before calling this function therefore the simulation was not run.");
			}
			else
			{
				Physics.Simulate_Internal(Physics.defaultPhysicsScene, step);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00004F91 File Offset: 0x00003191
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00004F9D File Offset: 0x0000319D
		public static bool autoSimulation
		{
			get
			{
				return Physics.get_autoSimulationDelegateField();
			}
			set
			{
				Physics.set_autoSimulationDelegateField(value);
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004FAD File Offset: 0x000031AD
		public static void SyncTransforms()
		{
			Physics.SyncTransformsDelegateField();
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004FB9 File Offset: 0x000031B9
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004FC5 File Offset: 0x000031C5
		public static bool autoSyncTransforms
		{
			get
			{
				return Physics.get_autoSyncTransformsDelegateField();
			}
			set
			{
				Physics.set_autoSyncTransformsDelegateField(value);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004FD5 File Offset: 0x000031D5
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00004FE1 File Offset: 0x000031E1
		public static bool reuseCollisionCallbacks
		{
			get
			{
				return Physics.get_reuseCollisionCallbacksDelegateField();
			}
			set
			{
				Physics.set_reuseCollisionCallbacksDelegateField(value);
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004FF1 File Offset: 0x000031F1
		public static bool Query_ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, ref Vector3 direction, ref float distance)
		{
			return Physics.Query_ComputePenetration_Injected(colliderA, ref positionA, ref rotationA, colliderB, ref positionB, ref rotationB, ref direction, ref distance);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005008 File Offset: 0x00003208
		public static bool ComputePenetration(Collider colliderA, Vector3 positionA, Quaternion rotationA, Collider colliderB, Vector3 positionB, Quaternion rotationB, out Vector3 direction, out float distance)
		{
			direction = Vector3.zero;
			distance = 0f;
			return Physics.Query_ComputePenetration(colliderA, positionA, rotationA, colliderB, positionB, rotationB, ref direction, ref distance);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005040 File Offset: 0x00003240
		public static Vector3 Query_ClosestPoint(Collider collider, Vector3 position, Quaternion rotation, Vector3 point)
		{
			Vector3 vector;
			Physics.Query_ClosestPoint_Injected(collider, ref position, ref rotation, ref point, out vector);
			return vector;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000505C File Offset: 0x0000325C
		public static Vector3 ClosestPoint(Vector3 point, Collider collider, Vector3 position, Quaternion rotation)
		{
			return Physics.Query_ClosestPoint(collider, position, rotation, point);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00005077 File Offset: 0x00003277
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00005083 File Offset: 0x00003283
		public static float interCollisionDistance
		{
			get
			{
				return Physics.get_interCollisionDistanceDelegateField();
			}
			set
			{
				Physics.set_interCollisionDistanceDelegateField(value);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00005093 File Offset: 0x00003293
		// (set) Token: 0x060000DF RID: 223 RVA: 0x0000509F File Offset: 0x0000329F
		public static float interCollisionStiffness
		{
			get
			{
				return Physics.get_interCollisionStiffnessDelegateField();
			}
			set
			{
				Physics.set_interCollisionStiffnessDelegateField(value);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000050AF File Offset: 0x000032AF
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x000050BB File Offset: 0x000032BB
		public static bool interCollisionSettingsToggle
		{
			get
			{
				return Physics.get_interCollisionSettingsToggleDelegateField();
			}
			set
			{
				Physics.set_interCollisionSettingsToggleDelegateField(value);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000050CC File Offset: 0x000032CC
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000050E1 File Offset: 0x000032E1
		public static Vector3 clothGravity
		{
			get
			{
				Vector3 vector;
				Physics.get_clothGravity_Injected(out vector);
				return vector;
			}
			set
			{
				Physics.set_clothGravity_Injected(ref value);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000050EC File Offset: 0x000032EC
		public static int OverlapSphereNonAlloc(Vector3 position, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.OverlapSphere(position, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005114 File Offset: 0x00003314
		public static int OverlapSphereNonAlloc(Vector3 position, float radius, Il2CppReferenceArray<Collider> results, int layerMask)
		{
			return Physics.OverlapSphereNonAlloc(position, radius, results, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005130 File Offset: 0x00003330
		public static int OverlapSphereNonAlloc(Vector3 position, float radius, Il2CppReferenceArray<Collider> results)
		{
			return Physics.OverlapSphereNonAlloc(position, radius, results, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000514C File Offset: 0x0000334C
		public static bool CheckSphere_Internal(PhysicsScene physicsScene, Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckSphere_Internal_Injected(ref physicsScene, ref position, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000515C File Offset: 0x0000335C
		public static bool CheckSphere(Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckSphere_Internal(Physics.defaultPhysicsScene, position, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000517C File Offset: 0x0000337C
		public static bool CheckSphere(Vector3 position, float radius, int layerMask)
		{
			return Physics.CheckSphere(position, radius, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005198 File Offset: 0x00003398
		public static bool CheckSphere(Vector3 position, float radius)
		{
			return Physics.CheckSphere(position, radius, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000051B4 File Offset: 0x000033B4
		public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.CapsuleCast(point1, point2, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000051E0 File Offset: 0x000033E0
		public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask)
		{
			return Physics.CapsuleCastNonAlloc(point1, point2, radius, direction, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005204 File Offset: 0x00003404
		public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance)
		{
			return Physics.CapsuleCastNonAlloc(point1, point2, radius, direction, results, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005228 File Offset: 0x00003428
		public static int CapsuleCastNonAlloc(Vector3 point1, Vector3 point2, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results)
		{
			return Physics.CapsuleCastNonAlloc(point1, point2, radius, direction, results, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005250 File Offset: 0x00003450
		public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.SphereCast(origin, radius, direction, results, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000527C File Offset: 0x0000347C
		public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask)
		{
			return Physics.SphereCastNonAlloc(origin, radius, direction, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000529C File Offset: 0x0000349C
		public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results, float maxDistance)
		{
			return Physics.SphereCastNonAlloc(origin, radius, direction, results, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000052BC File Offset: 0x000034BC
		public static int SphereCastNonAlloc(Vector3 origin, float radius, Vector3 direction, Il2CppStructArray<RaycastHit> results)
		{
			return Physics.SphereCastNonAlloc(origin, radius, direction, results, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x000052E0 File Offset: 0x000034E0
		public static int SphereCastNonAlloc(Ray ray, float radius, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.SphereCastNonAlloc(ray.origin, radius, ray.direction, results, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000530C File Offset: 0x0000350C
		public static int SphereCastNonAlloc(Ray ray, float radius, Il2CppStructArray<RaycastHit> results, float maxDistance, int layerMask)
		{
			return Physics.SphereCastNonAlloc(ray, radius, results, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x0000532C File Offset: 0x0000352C
		public static int SphereCastNonAlloc(Ray ray, float radius, Il2CppStructArray<RaycastHit> results, float maxDistance)
		{
			return Physics.SphereCastNonAlloc(ray, radius, results, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000534C File Offset: 0x0000354C
		public static int SphereCastNonAlloc(Ray ray, float radius, Il2CppStructArray<RaycastHit> results)
		{
			return Physics.SphereCastNonAlloc(ray, radius, results, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000536E File Offset: 0x0000356E
		public static bool CheckCapsule_Internal(PhysicsScene physicsScene, Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckCapsule_Internal_Injected(ref physicsScene, ref start, ref end, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005380 File Offset: 0x00003580
		public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckCapsule_Internal(Physics.defaultPhysicsScene, start, end, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000053A4 File Offset: 0x000035A4
		public static bool CheckCapsule(Vector3 start, Vector3 end, float radius, int layerMask)
		{
			return Physics.CheckCapsule(start, end, radius, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x000053C0 File Offset: 0x000035C0
		public static bool CheckCapsule(Vector3 start, Vector3 end, float radius)
		{
			return Physics.CheckCapsule(start, end, radius, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000053DD File Offset: 0x000035DD
		public static bool CheckBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckBox_Internal_Injected(ref physicsScene, ref center, ref halfExtents, ref orientation, layermask, queryTriggerInteraction);
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000053F0 File Offset: 0x000035F0
		public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckBox_Internal(Physics.defaultPhysicsScene, center, halfExtents, orientation, layermask, queryTriggerInteraction);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005414 File Offset: 0x00003614
		public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask)
		{
			return Physics.CheckBox(center, halfExtents, orientation, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005430 File Offset: 0x00003630
		public static bool CheckBox(Vector3 center, Vector3 halfExtents, Quaternion orientation)
		{
			return Physics.CheckBox(center, halfExtents, orientation, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005450 File Offset: 0x00003650
		public static bool CheckBox(Vector3 center, Vector3 halfExtents)
		{
			return Physics.CheckBox(center, halfExtents, Quaternion.identity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005471 File Offset: 0x00003671
		public static Il2CppReferenceArray<Collider> OverlapBox_Internal(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapBox_Internal_Injected(ref physicsScene, ref center, ref halfExtents, ref orientation, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005484 File Offset: 0x00003684
		public static Il2CppReferenceArray<Collider> OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.OverlapBox_Internal(Physics.defaultPhysicsScene, center, halfExtents, orientation, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000054A8 File Offset: 0x000036A8
		public static Il2CppReferenceArray<Collider> OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation, int layerMask)
		{
			return Physics.OverlapBox(center, halfExtents, orientation, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000054C4 File Offset: 0x000036C4
		public static Il2CppReferenceArray<Collider> OverlapBox(Vector3 center, Vector3 halfExtents, Quaternion orientation)
		{
			return Physics.OverlapBox(center, halfExtents, orientation, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000054E0 File Offset: 0x000036E0
		public static Il2CppReferenceArray<Collider> OverlapBox(Vector3 center, Vector3 halfExtents)
		{
			return Physics.OverlapBox(center, halfExtents, Quaternion.identity, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005500 File Offset: 0x00003700
		public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results, Quaternion orientation, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.OverlapBox(center, halfExtents, results, orientation, mask, queryTriggerInteraction);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00005528 File Offset: 0x00003728
		public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results, Quaternion orientation, int mask)
		{
			return Physics.OverlapBoxNonAlloc(center, halfExtents, results, orientation, mask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00005548 File Offset: 0x00003748
		public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results, Quaternion orientation)
		{
			return Physics.OverlapBoxNonAlloc(center, halfExtents, results, orientation, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00005568 File Offset: 0x00003768
		public static int OverlapBoxNonAlloc(Vector3 center, Vector3 halfExtents, Il2CppReferenceArray<Collider> results)
		{
			return Physics.OverlapBoxNonAlloc(center, halfExtents, results, Quaternion.identity, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000558C File Offset: 0x0000378C
		public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.BoxCast(center, halfExtents, direction, results, orientation, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000055B8 File Offset: 0x000037B8
		public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results, Quaternion orientation)
		{
			return Physics.BoxCastNonAlloc(center, halfExtents, direction, results, orientation, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000055E0 File Offset: 0x000037E0
		public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results, Quaternion orientation, float maxDistance)
		{
			return Physics.BoxCastNonAlloc(center, halfExtents, direction, results, orientation, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00005604 File Offset: 0x00003804
		public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results, Quaternion orientation, float maxDistance, int layerMask)
		{
			return Physics.BoxCastNonAlloc(center, halfExtents, direction, results, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00005628 File Offset: 0x00003828
		public static int BoxCastNonAlloc(Vector3 center, Vector3 halfExtents, Vector3 direction, Il2CppStructArray<RaycastHit> results)
		{
			return Physics.BoxCastNonAlloc(center, halfExtents, direction, results, Quaternion.identity, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00005650 File Offset: 0x00003850
		public static Il2CppStructArray<RaycastHit> Internal_BoxCastAll(PhysicsScene physicsScene, Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.Internal_BoxCastAll_Injected(ref physicsScene, ref center, ref halfExtents, ref direction, ref orientation, maxDistance, layerMask, queryTriggerInteraction);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00005668 File Offset: 0x00003868
		public static Il2CppStructArray<RaycastHit> BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			float magnitude = direction.magnitude;
			bool flag = magnitude > float.Epsilon;
			Il2CppStructArray<RaycastHit> il2CppStructArray;
			if (flag)
			{
				Vector3 vector = direction / magnitude;
				il2CppStructArray = Physics.Internal_BoxCastAll(Physics.defaultPhysicsScene, center, halfExtents, vector, orientation, maxDistance, layerMask, queryTriggerInteraction);
			}
			else
			{
				il2CppStructArray = new RaycastHit[0];
			}
			return il2CppStructArray;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000056B8 File Offset: 0x000038B8
		public static Il2CppStructArray<RaycastHit> BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance, int layerMask)
		{
			return Physics.BoxCastAll(center, halfExtents, direction, orientation, maxDistance, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000056D8 File Offset: 0x000038D8
		public static Il2CppStructArray<RaycastHit> BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation, float maxDistance)
		{
			return Physics.BoxCastAll(center, halfExtents, direction, orientation, maxDistance, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x000056F8 File Offset: 0x000038F8
		public static Il2CppStructArray<RaycastHit> BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction, Quaternion orientation)
		{
			return Physics.BoxCastAll(center, halfExtents, direction, orientation, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000571C File Offset: 0x0000391C
		public static Il2CppStructArray<RaycastHit> BoxCastAll(Vector3 center, Vector3 halfExtents, Vector3 direction)
		{
			return Physics.BoxCastAll(center, halfExtents, direction, Quaternion.identity, float.PositiveInfinity, -5, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00005744 File Offset: 0x00003944
		public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Il2CppReferenceArray<Collider> results, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.defaultPhysicsScene.OverlapCapsule(point0, point1, radius, results, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000576C File Offset: 0x0000396C
		public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Il2CppReferenceArray<Collider> results, int layerMask)
		{
			return Physics.OverlapCapsuleNonAlloc(point0, point1, radius, results, layerMask, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x0000578C File Offset: 0x0000398C
		public static int OverlapCapsuleNonAlloc(Vector3 point0, Vector3 point1, float radius, Il2CppReferenceArray<Collider> results)
		{
			return Physics.OverlapCapsuleNonAlloc(point0, point1, radius, results, -1, QueryTriggerInteraction.UseGlobal);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000057A9 File Offset: 0x000039A9
		public static void Internal_RebuildBroadphaseRegions(Bounds bounds, int subdivisions)
		{
			Physics.Internal_RebuildBroadphaseRegions_Injected(ref bounds, subdivisions);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000057B4 File Offset: 0x000039B4
		public static void RebuildBroadphaseRegions(Bounds worldBounds, int subdivisions)
		{
			bool flag = subdivisions < 1 || subdivisions > 16;
			if (flag)
			{
				throw new ArgumentException("Physics.RebuildBroadphaseRegions requires the subdivisions to be greater than zero and less than 17.");
			}
			bool flag2 = worldBounds.extents.x <= 0f || worldBounds.extents.y <= 0f || worldBounds.extents.z <= 0f;
			if (flag2)
			{
				throw new ArgumentException("Physics.RebuildBroadphaseRegions requires the world bounds to be non-empty, and have positive extents.");
			}
			Physics.Internal_RebuildBroadphaseRegions(worldBounds, subdivisions);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005835 File Offset: 0x00003A35
		public static void BakeMesh(int meshID, bool convex)
		{
			Physics.BakeMeshDelegateField(meshID, convex);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005849 File Offset: 0x00003A49
		public static void get_gravity_Injected(out Vector3 ret)
		{
			Physics.get_gravity_InjectedDelegateField(out ret);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005859 File Offset: 0x00003A59
		public static void set_gravity_Injected(ref Vector3 value)
		{
			Physics.set_gravity_InjectedDelegateField(ref value);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x0000586C File Offset: 0x00003A6C
		public static Il2CppStructArray<RaycastHit> Query_CapsuleCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 p0, ref Vector3 p1, float radius, ref Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.Query_CapsuleCastAll_InjectedDelegateField(ref physicsScene, ref p0, ref p1, radius, ref direction, maxDistance, mask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000058BC File Offset: 0x00003ABC
		public static Il2CppStructArray<RaycastHit> Query_SphereCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 origin, float radius, ref Vector3 direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.Query_SphereCastAll_InjectedDelegateField(ref physicsScene, ref origin, radius, ref direction, maxDistance, mask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005908 File Offset: 0x00003B08
		public static Il2CppReferenceArray<Collider> OverlapCapsule_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 point0, ref Vector3 point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.OverlapCapsule_Internal_InjectedDelegateField(ref physicsScene, ref point0, ref point1, radius, layerMask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005950 File Offset: 0x00003B50
		public static Il2CppReferenceArray<Collider> OverlapSphere_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.OverlapSphere_Internal_InjectedDelegateField(ref physicsScene, ref position, radius, layerMask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005993 File Offset: 0x00003B93
		public static void Simulate_Internal_Injected(ref PhysicsScene physicsScene, float step)
		{
			Physics.Simulate_Internal_InjectedDelegateField(ref physicsScene, step);
		}

		// Token: 0x06000121 RID: 289 RVA: 0x000059A8 File Offset: 0x00003BA8
		public static bool Query_ComputePenetration_Injected(Collider colliderA, ref Vector3 positionA, ref Quaternion rotationA, Collider colliderB, ref Vector3 positionB, ref Quaternion rotationB, ref Vector3 direction, ref float distance)
		{
			return Physics.Query_ComputePenetration_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(colliderA), ref positionA, ref rotationA, IL2CPP.Il2CppObjectBaseToPtr(colliderB), ref positionB, ref rotationB, ref direction, ref distance);
		}

		// Token: 0x06000122 RID: 290 RVA: 0x000059E9 File Offset: 0x00003BE9
		public static void Query_ClosestPoint_Injected(Collider collider, ref Vector3 position, ref Quaternion rotation, ref Vector3 point, out Vector3 ret)
		{
			Physics.Query_ClosestPoint_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtr(collider), ref position, ref rotation, ref point, out ret);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00005A0E File Offset: 0x00003C0E
		public static void get_clothGravity_Injected(out Vector3 ret)
		{
			Physics.get_clothGravity_InjectedDelegateField(out ret);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005A1E File Offset: 0x00003C1E
		public static void set_clothGravity_Injected(ref Vector3 value)
		{
			Physics.set_clothGravity_InjectedDelegateField(ref value);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005A2E File Offset: 0x00003C2E
		public static bool CheckSphere_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckSphere_Internal_InjectedDelegateField(ref physicsScene, ref position, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005A4E File Offset: 0x00003C4E
		public static bool CheckCapsule_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 start, ref Vector3 end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckCapsule_Internal_InjectedDelegateField(ref physicsScene, ref start, ref end, radius, layerMask, queryTriggerInteraction);
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005A72 File Offset: 0x00003C72
		public static bool CheckBox_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Quaternion orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return Physics.CheckBox_Internal_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, ref orientation, layermask, queryTriggerInteraction);
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005A98 File Offset: 0x00003C98
		public static Il2CppReferenceArray<Collider> OverlapBox_Internal_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Quaternion orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.OverlapBox_Internal_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, ref orientation, layerMask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x00005AE0 File Offset: 0x00003CE0
		public static Il2CppStructArray<RaycastHit> Internal_BoxCastAll_Injected(ref PhysicsScene physicsScene, ref Vector3 center, ref Vector3 halfExtents, ref Vector3 direction, ref Quaternion orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			IntPtr intPtr = Physics.Internal_BoxCastAll_InjectedDelegateField(ref physicsScene, ref center, ref halfExtents, ref direction, ref orientation, maxDistance, layerMask, queryTriggerInteraction);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00005B2F File Offset: 0x00003D2F
		public static void Internal_RebuildBroadphaseRegions_Injected(ref Bounds bounds, int subdivisions)
		{
			Physics.Internal_RebuildBroadphaseRegions_InjectedDelegateField(ref bounds, subdivisions);
		}

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeFieldInfoPtr_ContactModifyEvent;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeFieldInfoPtr_ContactModifyEventCCD;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneContactModify_Private_Static_Void_PhysicsScene_IntPtr_Int32_Boolean_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultPhysicsScene_Public_Static_get_PhysicsScene_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_Int32_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_Single_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_0;

		// Token: 0x04000029 RID: 41
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400002A RID: 42
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_Int32_0;

		// Token: 0x0400002B RID: 43
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_Single_0;

		// Token: 0x0400002C RID: 44
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Vector3_Vector3_byref_RaycastHit_0;

		// Token: 0x0400002D RID: 45
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400002E RID: 46
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_Int32_0;

		// Token: 0x0400002F RID: 47
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_Single_0;

		// Token: 0x04000030 RID: 48
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_0;

		// Token: 0x04000031 RID: 49
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000032 RID: 50
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_Int32_0;

		// Token: 0x04000033 RID: 51
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_Single_0;

		// Token: 0x04000034 RID: 52
		private static readonly IntPtr NativeMethodInfoPtr_Raycast_Public_Static_Boolean_Ray_byref_RaycastHit_0;

		// Token: 0x04000035 RID: 53
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastAll_Private_Static_Il2CppStructArray_1_RaycastHit_PhysicsScene_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000036 RID: 54
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000037 RID: 55
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_Int32_0;

		// Token: 0x04000038 RID: 56
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_Single_0;

		// Token: 0x04000039 RID: 57
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Vector3_Vector3_0;

		// Token: 0x0400003A RID: 58
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_Int32_0;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_Single_0;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeMethodInfoPtr_RaycastAll_Public_Static_Il2CppStructArray_1_RaycastHit_Ray_0;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_Int32_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_Single_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Ray_Il2CppStructArray_1_RaycastHit_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_Int32_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_Single_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_RaycastNonAlloc_Public_Static_Int32_Vector3_Vector3_Il2CppStructArray_1_RaycastHit_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultPhysicsScene_Injected_Private_Static_Void_byref_PhysicsScene_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_Internal_RaycastAll_Injected_Private_Static_Il2CppStructArray_1_RaycastHit_byref_PhysicsScene_byref_Ray_Single_Int32_QueryTriggerInteraction_0;

		// Token: 0x04000048 RID: 72
		private static readonly Physics.get_defaultContactOffsetDelegate get_defaultContactOffsetDelegateField;

		// Token: 0x04000049 RID: 73
		private static readonly Physics.set_defaultContactOffsetDelegate set_defaultContactOffsetDelegateField;

		// Token: 0x0400004A RID: 74
		private static readonly Physics.get_sleepThresholdDelegate get_sleepThresholdDelegateField;

		// Token: 0x0400004B RID: 75
		private static readonly Physics.set_sleepThresholdDelegate set_sleepThresholdDelegateField;

		// Token: 0x0400004C RID: 76
		private static readonly Physics.get_queriesHitTriggersDelegate get_queriesHitTriggersDelegateField;

		// Token: 0x0400004D RID: 77
		private static readonly Physics.set_queriesHitTriggersDelegate set_queriesHitTriggersDelegateField;

		// Token: 0x0400004E RID: 78
		private static readonly Physics.get_queriesHitBackfacesDelegate get_queriesHitBackfacesDelegateField;

		// Token: 0x0400004F RID: 79
		private static readonly Physics.set_queriesHitBackfacesDelegate set_queriesHitBackfacesDelegateField;

		// Token: 0x04000050 RID: 80
		private static readonly Physics.get_bounceThresholdDelegate get_bounceThresholdDelegateField;

		// Token: 0x04000051 RID: 81
		private static readonly Physics.set_bounceThresholdDelegate set_bounceThresholdDelegateField;

		// Token: 0x04000052 RID: 82
		private static readonly Physics.get_defaultMaxDepenetrationVelocityDelegate get_defaultMaxDepenetrationVelocityDelegateField;

		// Token: 0x04000053 RID: 83
		private static readonly Physics.set_defaultMaxDepenetrationVelocityDelegate set_defaultMaxDepenetrationVelocityDelegateField;

		// Token: 0x04000054 RID: 84
		private static readonly Physics.get_defaultSolverIterationsDelegate get_defaultSolverIterationsDelegateField;

		// Token: 0x04000055 RID: 85
		private static readonly Physics.set_defaultSolverIterationsDelegate set_defaultSolverIterationsDelegateField;

		// Token: 0x04000056 RID: 86
		private static readonly Physics.get_defaultSolverVelocityIterationsDelegate get_defaultSolverVelocityIterationsDelegateField;

		// Token: 0x04000057 RID: 87
		private static readonly Physics.set_defaultSolverVelocityIterationsDelegate set_defaultSolverVelocityIterationsDelegateField;

		// Token: 0x04000058 RID: 88
		private static readonly Physics.get_defaultMaxAngularSpeedDelegate get_defaultMaxAngularSpeedDelegateField;

		// Token: 0x04000059 RID: 89
		private static readonly Physics.set_defaultMaxAngularSpeedDelegate set_defaultMaxAngularSpeedDelegateField;

		// Token: 0x0400005A RID: 90
		private static readonly Physics.get_improvedPatchFrictionDelegate get_improvedPatchFrictionDelegateField;

		// Token: 0x0400005B RID: 91
		private static readonly Physics.set_improvedPatchFrictionDelegate set_improvedPatchFrictionDelegateField;

		// Token: 0x0400005C RID: 92
		private static readonly Physics.IgnoreCollisionDelegate IgnoreCollisionDelegateField;

		// Token: 0x0400005D RID: 93
		private static readonly Physics.IgnoreLayerCollisionDelegate IgnoreLayerCollisionDelegateField;

		// Token: 0x0400005E RID: 94
		private static readonly Physics.GetIgnoreLayerCollisionDelegate GetIgnoreLayerCollisionDelegateField;

		// Token: 0x0400005F RID: 95
		private static readonly Physics.GetIgnoreCollisionDelegate GetIgnoreCollisionDelegateField;

		// Token: 0x04000060 RID: 96
		private static readonly Physics.get_autoSimulationDelegate get_autoSimulationDelegateField;

		// Token: 0x04000061 RID: 97
		private static readonly Physics.set_autoSimulationDelegate set_autoSimulationDelegateField;

		// Token: 0x04000062 RID: 98
		private static readonly Physics.SyncTransformsDelegate SyncTransformsDelegateField;

		// Token: 0x04000063 RID: 99
		private static readonly Physics.get_autoSyncTransformsDelegate get_autoSyncTransformsDelegateField;

		// Token: 0x04000064 RID: 100
		private static readonly Physics.set_autoSyncTransformsDelegate set_autoSyncTransformsDelegateField;

		// Token: 0x04000065 RID: 101
		private static readonly Physics.get_reuseCollisionCallbacksDelegate get_reuseCollisionCallbacksDelegateField;

		// Token: 0x04000066 RID: 102
		private static readonly Physics.set_reuseCollisionCallbacksDelegate set_reuseCollisionCallbacksDelegateField;

		// Token: 0x04000067 RID: 103
		private static readonly Physics.get_interCollisionDistanceDelegate get_interCollisionDistanceDelegateField;

		// Token: 0x04000068 RID: 104
		private static readonly Physics.set_interCollisionDistanceDelegate set_interCollisionDistanceDelegateField;

		// Token: 0x04000069 RID: 105
		private static readonly Physics.get_interCollisionStiffnessDelegate get_interCollisionStiffnessDelegateField;

		// Token: 0x0400006A RID: 106
		private static readonly Physics.set_interCollisionStiffnessDelegate set_interCollisionStiffnessDelegateField;

		// Token: 0x0400006B RID: 107
		private static readonly Physics.get_interCollisionSettingsToggleDelegate get_interCollisionSettingsToggleDelegateField;

		// Token: 0x0400006C RID: 108
		private static readonly Physics.set_interCollisionSettingsToggleDelegate set_interCollisionSettingsToggleDelegateField;

		// Token: 0x0400006D RID: 109
		private static readonly Physics.BakeMeshDelegate BakeMeshDelegateField;

		// Token: 0x0400006E RID: 110
		private static readonly Physics.get_gravity_InjectedDelegate get_gravity_InjectedDelegateField;

		// Token: 0x0400006F RID: 111
		private static readonly Physics.set_gravity_InjectedDelegate set_gravity_InjectedDelegateField;

		// Token: 0x04000070 RID: 112
		private static readonly Physics.Query_CapsuleCastAll_InjectedDelegate Query_CapsuleCastAll_InjectedDelegateField;

		// Token: 0x04000071 RID: 113
		private static readonly Physics.Query_SphereCastAll_InjectedDelegate Query_SphereCastAll_InjectedDelegateField;

		// Token: 0x04000072 RID: 114
		private static readonly Physics.OverlapCapsule_Internal_InjectedDelegate OverlapCapsule_Internal_InjectedDelegateField;

		// Token: 0x04000073 RID: 115
		private static readonly Physics.OverlapSphere_Internal_InjectedDelegate OverlapSphere_Internal_InjectedDelegateField;

		// Token: 0x04000074 RID: 116
		private static readonly Physics.Simulate_Internal_InjectedDelegate Simulate_Internal_InjectedDelegateField;

		// Token: 0x04000075 RID: 117
		private static readonly Physics.Query_ComputePenetration_InjectedDelegate Query_ComputePenetration_InjectedDelegateField;

		// Token: 0x04000076 RID: 118
		private static readonly Physics.Query_ClosestPoint_InjectedDelegate Query_ClosestPoint_InjectedDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly Physics.get_clothGravity_InjectedDelegate get_clothGravity_InjectedDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly Physics.set_clothGravity_InjectedDelegate set_clothGravity_InjectedDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly Physics.CheckSphere_Internal_InjectedDelegate CheckSphere_Internal_InjectedDelegateField;

		// Token: 0x0400007A RID: 122
		private static readonly Physics.CheckCapsule_Internal_InjectedDelegate CheckCapsule_Internal_InjectedDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly Physics.CheckBox_Internal_InjectedDelegate CheckBox_Internal_InjectedDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly Physics.OverlapBox_Internal_InjectedDelegate OverlapBox_Internal_InjectedDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly Physics.Internal_BoxCastAll_InjectedDelegate Internal_BoxCastAll_InjectedDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly Physics.Internal_RebuildBroadphaseRegions_InjectedDelegate Internal_RebuildBroadphaseRegions_InjectedDelegateField;

		// Token: 0x02000008 RID: 8
		// (Invoke) Token: 0x0600012C RID: 300
		private delegate float get_defaultContactOffsetDelegate();

		// Token: 0x02000009 RID: 9
		// (Invoke) Token: 0x0600012E RID: 302
		private delegate void set_defaultContactOffsetDelegate(float value);

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000130 RID: 304
		private delegate float get_sleepThresholdDelegate();

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x06000132 RID: 306
		private delegate void set_sleepThresholdDelegate(float value);

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000134 RID: 308
		private delegate bool get_queriesHitTriggersDelegate();

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000136 RID: 310
		private delegate void set_queriesHitTriggersDelegate(bool value);

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000138 RID: 312
		private delegate bool get_queriesHitBackfacesDelegate();

		// Token: 0x0200000F RID: 15
		// (Invoke) Token: 0x0600013A RID: 314
		private delegate void set_queriesHitBackfacesDelegate(bool value);

		// Token: 0x02000010 RID: 16
		// (Invoke) Token: 0x0600013C RID: 316
		private delegate float get_bounceThresholdDelegate();

		// Token: 0x02000011 RID: 17
		// (Invoke) Token: 0x0600013E RID: 318
		private delegate void set_bounceThresholdDelegate(float value);

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000140 RID: 320
		private delegate float get_defaultMaxDepenetrationVelocityDelegate();

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000142 RID: 322
		private delegate void set_defaultMaxDepenetrationVelocityDelegate(float value);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000144 RID: 324
		private delegate int get_defaultSolverIterationsDelegate();

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000146 RID: 326
		private delegate void set_defaultSolverIterationsDelegate(int value);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000148 RID: 328
		private delegate int get_defaultSolverVelocityIterationsDelegate();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x0600014A RID: 330
		private delegate void set_defaultSolverVelocityIterationsDelegate(int value);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x0600014C RID: 332
		private delegate float get_defaultMaxAngularSpeedDelegate();

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600014E RID: 334
		private delegate void set_defaultMaxAngularSpeedDelegate(float value);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000150 RID: 336
		private delegate bool get_improvedPatchFrictionDelegate();

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000152 RID: 338
		private delegate void set_improvedPatchFrictionDelegate(bool value);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000154 RID: 340
		private delegate void IgnoreCollisionDelegate(IntPtr collider1, IntPtr collider2, bool ignore);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000156 RID: 342
		private delegate void IgnoreLayerCollisionDelegate(int layer1, int layer2, bool ignore);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000158 RID: 344
		private delegate bool GetIgnoreLayerCollisionDelegate(int layer1, int layer2);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x0600015A RID: 346
		private delegate bool GetIgnoreCollisionDelegate(IntPtr collider1, IntPtr collider2);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600015C RID: 348
		private delegate bool get_autoSimulationDelegate();

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x0600015E RID: 350
		private delegate void set_autoSimulationDelegate(bool value);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x06000160 RID: 352
		private delegate void SyncTransformsDelegate();

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x06000162 RID: 354
		private delegate bool get_autoSyncTransformsDelegate();

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x06000164 RID: 356
		private delegate void set_autoSyncTransformsDelegate(bool value);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x06000166 RID: 358
		private delegate bool get_reuseCollisionCallbacksDelegate();

		// Token: 0x02000026 RID: 38
		// (Invoke) Token: 0x06000168 RID: 360
		private delegate void set_reuseCollisionCallbacksDelegate(bool value);

		// Token: 0x02000027 RID: 39
		// (Invoke) Token: 0x0600016A RID: 362
		private delegate float get_interCollisionDistanceDelegate();

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x0600016C RID: 364
		private delegate void set_interCollisionDistanceDelegate(float value);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x0600016E RID: 366
		private delegate float get_interCollisionStiffnessDelegate();

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x06000170 RID: 368
		private delegate void set_interCollisionStiffnessDelegate(float value);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x06000172 RID: 370
		private delegate bool get_interCollisionSettingsToggleDelegate();

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x06000174 RID: 372
		private delegate void set_interCollisionSettingsToggleDelegate(bool value);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x06000176 RID: 374
		private delegate void BakeMeshDelegate(int meshID, bool convex);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x06000178 RID: 376
		private delegate void get_gravity_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x0600017A RID: 378
		private delegate void set_gravity_InjectedDelegate(IntPtr value);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x0600017C RID: 380
		private delegate IntPtr Query_CapsuleCastAll_InjectedDelegate(IntPtr physicsScene, IntPtr p0, IntPtr p1, float radius, IntPtr direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x0600017E RID: 382
		private delegate IntPtr Query_SphereCastAll_InjectedDelegate(IntPtr physicsScene, IntPtr origin, float radius, IntPtr direction, float maxDistance, int mask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x06000180 RID: 384
		private delegate IntPtr OverlapCapsule_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr point0, IntPtr point1, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x06000182 RID: 386
		private delegate IntPtr OverlapSphere_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x06000184 RID: 388
		private delegate void Simulate_Internal_InjectedDelegate(IntPtr physicsScene, float step);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x06000186 RID: 390
		private delegate bool Query_ComputePenetration_InjectedDelegate(IntPtr colliderA, IntPtr positionA, IntPtr rotationA, IntPtr colliderB, IntPtr positionB, IntPtr rotationB, IntPtr direction, IntPtr distance);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x06000188 RID: 392
		private delegate void Query_ClosestPoint_InjectedDelegate(IntPtr collider, IntPtr position, IntPtr rotation, IntPtr point, [Out] IntPtr ret);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x0600018A RID: 394
		private delegate void get_clothGravity_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000038 RID: 56
		// (Invoke) Token: 0x0600018C RID: 396
		private delegate void set_clothGravity_InjectedDelegate(IntPtr value);

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x0600018E RID: 398
		private delegate bool CheckSphere_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr position, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x06000190 RID: 400
		private delegate bool CheckCapsule_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr start, IntPtr end, float radius, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x06000192 RID: 402
		private delegate bool CheckBox_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr orientation, int layermask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate IntPtr OverlapBox_Internal_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr orientation, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate IntPtr Internal_BoxCastAll_InjectedDelegate(IntPtr physicsScene, IntPtr center, IntPtr halfExtents, IntPtr direction, IntPtr orientation, float maxDistance, int layerMask, QueryTriggerInteraction queryTriggerInteraction);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate void Internal_RebuildBroadphaseRegions_InjectedDelegate(IntPtr bounds, int subdivisions);
	}
}
