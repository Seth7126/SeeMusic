using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace VLB
{
	// Token: 0x0200000D RID: 13
	public class DynamicOcclusion : MonoBehaviour
	{
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00006F00 File Offset: 0x00005100
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00006F58 File Offset: 0x00005158
		public unsafe DynamicOcclusion.HitResult currentHit
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_get_currentHit_Public_get_HitResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicOcclusion.HitResult>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_set_currentHit_Private_set_Void_HitResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00006FB4 File Offset: 0x000051B4
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00007004 File Offset: 0x00005204
		public unsafe Plane planeEquationWS
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_get_planeEquationWS_Public_get_Plane_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_set_planeEquationWS_Private_set_Void_Plane_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00007058 File Offset: 0x00005258
		[CallerCount(0)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000709C File Offset: 0x0000529C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030551, XrefRangeEnd = 1030556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x000070E0 File Offset: 0x000052E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030556, XrefRangeEnd = 1030559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007124 File Offset: 0x00005324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030559, XrefRangeEnd = 1030567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00007168 File Offset: 0x00005368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030567, XrefRangeEnd = 1030568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000071AC File Offset: 0x000053AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030568, XrefRangeEnd = 1030573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetRandomVectorAround(Vector3 direction, float angleDiff)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref direction;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref angleDiff;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_GetRandomVectorAround_Private_Vector3_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00007224 File Offset: 0x00005424
		public unsafe QueryTriggerInteraction queryTriggerInteraction
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_get_queryTriggerInteraction_Private_get_QueryTriggerInteraction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00007274 File Offset: 0x00005474
		public unsafe float raycastMaxDistance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030573, XrefRangeEnd = 1030575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_get_raycastMaxDistance_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000072C4 File Offset: 0x000054C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030575, XrefRangeEnd = 1030576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicOcclusion.HitResult GetBestHit(Vector3 rayPos, Vector3 rayDir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rayPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayDir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_GetBestHit_Private_HitResult_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicOcclusion.HitResult>(intPtr3) : null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00007340 File Offset: 0x00005540
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030595, RefRangeEnd = 1030596, XrefRangeStart = 1030576, XrefRangeEnd = 1030595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicOcclusion.HitResult GetBestHit3D(Vector3 rayPos, Vector3 rayDir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rayPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayDir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_GetBestHit3D_Private_HitResult_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicOcclusion.HitResult>(intPtr3) : null;
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000073BC File Offset: 0x000055BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1030615, RefRangeEnd = 1030617, XrefRangeStart = 1030596, XrefRangeEnd = 1030615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicOcclusion.HitResult GetBestHit2D(Vector3 rayPos, Vector3 rayDir)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rayPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayDir;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_GetBestHit2D_Private_HitResult_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicOcclusion.HitResult>(intPtr3) : null;
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00007438 File Offset: 0x00005638
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030617, XrefRangeEnd = 1030642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetDirection(uint dirInt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dirInt;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_GetDirection_Private_Vector3_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000749C File Offset: 0x0000569C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030649, RefRangeEnd = 1030650, XrefRangeStart = 1030642, XrefRangeEnd = 1030649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsHitValid(DynamicOcclusion.HitResult hit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hit);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_IsHitValid_Private_Boolean_HitResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00007504 File Offset: 0x00005704
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030663, RefRangeEnd = 1030664, XrefRangeStart = 1030650, XrefRangeEnd = 1030663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessRaycasts()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_ProcessRaycasts_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00007548 File Offset: 0x00005748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030664, XrefRangeEnd = 1030672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHit(DynamicOcclusion.HitResult hit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(hit);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_SetHit_Private_Void_HitResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x000075A4 File Offset: 0x000057A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetHitNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_SetHitNull_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x000075E8 File Offset: 0x000057E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1030683, RefRangeEnd = 1030684, XrefRangeStart = 1030672, XrefRangeEnd = 1030683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClippingPlane(Plane planeWS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref planeWS;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_SetClippingPlane_Private_Void_Plane_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000763C File Offset: 0x0000583C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030684, XrefRangeEnd = 1030686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClippingPlaneOff()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_SetClippingPlaneOff_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007680 File Offset: 0x00005880
		[CallerCount(0)]
		public unsafe void SetPlaneWS(Plane planeWS)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref planeWS;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr_SetPlaneWS_Private_Void_Plane_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000076D4 File Offset: 0x000058D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030686, XrefRangeEnd = 1030691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicOcclusion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00007720 File Offset: 0x00005920
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicOcclusion()
		{
			Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB", "DynamicOcclusion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr);
			DynamicOcclusion.NativeFieldInfoPtr_dimensions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "dimensions");
			DynamicOcclusion.NativeFieldInfoPtr_layerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "layerMask");
			DynamicOcclusion.NativeFieldInfoPtr_considerTriggers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "considerTriggers");
			DynamicOcclusion.NativeFieldInfoPtr_minOccluderArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "minOccluderArea");
			DynamicOcclusion.NativeFieldInfoPtr_waitFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "waitFrameCount");
			DynamicOcclusion.NativeFieldInfoPtr_minSurfaceRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "minSurfaceRatio");
			DynamicOcclusion.NativeFieldInfoPtr_maxSurfaceDot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "maxSurfaceDot");
			DynamicOcclusion.NativeFieldInfoPtr_planeAlignment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "planeAlignment");
			DynamicOcclusion.NativeFieldInfoPtr_planeOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "planeOffset");
			DynamicOcclusion.NativeFieldInfoPtr_fadeDistanceToPlane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "fadeDistanceToPlane");
			DynamicOcclusion.NativeFieldInfoPtr_field_Private_HitResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "<currentHit>k__BackingField");
			DynamicOcclusion.NativeFieldInfoPtr_m_Master = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "m_Master");
			DynamicOcclusion.NativeFieldInfoPtr_m_FrameCountToWait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "m_FrameCountToWait");
			DynamicOcclusion.NativeFieldInfoPtr_m_RangeMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "m_RangeMultiplier");
			DynamicOcclusion.NativeFieldInfoPtr_field_Private_Plane_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "<planeEquationWS>k__BackingField");
			DynamicOcclusion.NativeFieldInfoPtr_m_PrevNonSubHitDirectionId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "m_PrevNonSubHitDirectionId");
			DynamicOcclusion.NativeMethodInfoPtr_get_currentHit_Public_get_HitResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663398);
			DynamicOcclusion.NativeMethodInfoPtr_set_currentHit_Private_set_Void_HitResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663399);
			DynamicOcclusion.NativeMethodInfoPtr_get_planeEquationWS_Public_get_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663400);
			DynamicOcclusion.NativeMethodInfoPtr_set_planeEquationWS_Private_set_Void_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663401);
			DynamicOcclusion.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663402);
			DynamicOcclusion.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663403);
			DynamicOcclusion.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663404);
			DynamicOcclusion.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663405);
			DynamicOcclusion.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663406);
			DynamicOcclusion.NativeMethodInfoPtr_GetRandomVectorAround_Private_Vector3_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663407);
			DynamicOcclusion.NativeMethodInfoPtr_get_queryTriggerInteraction_Private_get_QueryTriggerInteraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663408);
			DynamicOcclusion.NativeMethodInfoPtr_get_raycastMaxDistance_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663409);
			DynamicOcclusion.NativeMethodInfoPtr_GetBestHit_Private_HitResult_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663410);
			DynamicOcclusion.NativeMethodInfoPtr_GetBestHit3D_Private_HitResult_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663411);
			DynamicOcclusion.NativeMethodInfoPtr_GetBestHit2D_Private_HitResult_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663412);
			DynamicOcclusion.NativeMethodInfoPtr_GetDirection_Private_Vector3_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663413);
			DynamicOcclusion.NativeMethodInfoPtr_IsHitValid_Private_Boolean_HitResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663414);
			DynamicOcclusion.NativeMethodInfoPtr_ProcessRaycasts_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663415);
			DynamicOcclusion.NativeMethodInfoPtr_SetHit_Private_Void_HitResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663416);
			DynamicOcclusion.NativeMethodInfoPtr_SetHitNull_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663417);
			DynamicOcclusion.NativeMethodInfoPtr_SetClippingPlane_Private_Void_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663418);
			DynamicOcclusion.NativeMethodInfoPtr_SetClippingPlaneOff_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663419);
			DynamicOcclusion.NativeMethodInfoPtr_SetPlaneWS_Private_Void_Plane_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663420);
			DynamicOcclusion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, 100663421);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002F80 File Offset: 0x00001180
		public DynamicOcclusion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000177 RID: 375 RVA: 0x00007A70 File Offset: 0x00005C70
		// (set) Token: 0x06000178 RID: 376 RVA: 0x00007A98 File Offset: 0x00005C98
		public unsafe OccluderDimensions dimensions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_dimensions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_dimensions)) = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000179 RID: 377 RVA: 0x00007ABC File Offset: 0x00005CBC
		// (set) Token: 0x0600017A RID: 378 RVA: 0x00007AE4 File Offset: 0x00005CE4
		public unsafe LayerMask layerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_layerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_layerMask)) = value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600017B RID: 379 RVA: 0x00007B08 File Offset: 0x00005D08
		// (set) Token: 0x0600017C RID: 380 RVA: 0x00007B30 File Offset: 0x00005D30
		public unsafe bool considerTriggers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_considerTriggers);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_considerTriggers)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600017D RID: 381 RVA: 0x00007B54 File Offset: 0x00005D54
		// (set) Token: 0x0600017E RID: 382 RVA: 0x00007B7C File Offset: 0x00005D7C
		public unsafe float minOccluderArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_minOccluderArea);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_minOccluderArea)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00007BA0 File Offset: 0x00005DA0
		// (set) Token: 0x06000180 RID: 384 RVA: 0x00007BC8 File Offset: 0x00005DC8
		public unsafe int waitFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_waitFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_waitFrameCount)) = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00007BEC File Offset: 0x00005DEC
		// (set) Token: 0x06000182 RID: 386 RVA: 0x00007C14 File Offset: 0x00005E14
		public unsafe float minSurfaceRatio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_minSurfaceRatio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_minSurfaceRatio)) = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00007C38 File Offset: 0x00005E38
		// (set) Token: 0x06000184 RID: 388 RVA: 0x00007C60 File Offset: 0x00005E60
		public unsafe float maxSurfaceDot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_maxSurfaceDot);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_maxSurfaceDot)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00007C84 File Offset: 0x00005E84
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00007CAC File Offset: 0x00005EAC
		public unsafe PlaneAlignment planeAlignment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_planeAlignment);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_planeAlignment)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00007CD0 File Offset: 0x00005ED0
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00007CF8 File Offset: 0x00005EF8
		public unsafe float planeOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_planeOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_planeOffset)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00007D1C File Offset: 0x00005F1C
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00007D44 File Offset: 0x00005F44
		public unsafe float fadeDistanceToPlane
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_fadeDistanceToPlane);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_fadeDistanceToPlane)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007D68 File Offset: 0x00005F68
		// (set) Token: 0x0600018C RID: 396 RVA: 0x00007D9C File Offset: 0x00005F9C
		public unsafe DynamicOcclusion.HitResult field_Private_HitResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_field_Private_HitResult_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicOcclusion.HitResult>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_field_Private_HitResult_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600018D RID: 397 RVA: 0x00007DC4 File Offset: 0x00005FC4
		// (set) Token: 0x0600018E RID: 398 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public unsafe VolumetricLightBeam m_Master
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_Master);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumetricLightBeam>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_Master), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007E20 File Offset: 0x00006020
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00007E48 File Offset: 0x00006048
		public unsafe int m_FrameCountToWait
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_FrameCountToWait);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_FrameCountToWait)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000191 RID: 401 RVA: 0x00007E6C File Offset: 0x0000606C
		// (set) Token: 0x06000192 RID: 402 RVA: 0x00007E94 File Offset: 0x00006094
		public unsafe float m_RangeMultiplier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_RangeMultiplier);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_RangeMultiplier)) = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00007EB8 File Offset: 0x000060B8
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00007EE0 File Offset: 0x000060E0
		public unsafe Plane field_Private_Plane_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_field_Private_Plane_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_field_Private_Plane_0)) = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007F04 File Offset: 0x00006104
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00007F2C File Offset: 0x0000612C
		public unsafe uint m_PrevNonSubHitDirectionId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_PrevNonSubHitDirectionId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.NativeFieldInfoPtr_m_PrevNonSubHitDirectionId)) = value;
			}
		}

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeFieldInfoPtr_dimensions;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeFieldInfoPtr_layerMask;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeFieldInfoPtr_considerTriggers;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeFieldInfoPtr_minOccluderArea;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeFieldInfoPtr_waitFrameCount;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr_minSurfaceRatio;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_maxSurfaceDot;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_planeAlignment;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_planeOffset;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_fadeDistanceToPlane;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_HitResult_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr_m_Master;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameCountToWait;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr_m_RangeMultiplier;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Plane_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevNonSubHitDirectionId;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_get_currentHit_Public_get_HitResult_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_set_currentHit_Private_set_Void_HitResult_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_get_planeEquationWS_Public_get_Plane_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_set_planeEquationWS_Private_set_Void_Plane_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_GetRandomVectorAround_Private_Vector3_Vector3_Single_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_get_queryTriggerInteraction_Private_get_QueryTriggerInteraction_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_get_raycastMaxDistance_Private_get_Single_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_GetBestHit_Private_HitResult_Vector3_Vector3_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_GetBestHit3D_Private_HitResult_Vector3_Vector3_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_GetBestHit2D_Private_HitResult_Vector3_Vector3_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_GetDirection_Private_Vector3_UInt32_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_IsHitValid_Private_Boolean_HitResult_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_ProcessRaycasts_Private_Void_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_SetHit_Private_Void_HitResult_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_SetHitNull_Private_Void_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_SetClippingPlane_Private_Void_Plane_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_SetClippingPlaneOff_Private_Void_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaneWS_Private_Void_Plane_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200000E RID: 14
		public class HitResult : global::Il2CppSystem.Object
		{
			// Token: 0x06000197 RID: 407 RVA: 0x00007F50 File Offset: 0x00006150
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030508, XrefRangeEnd = 1030515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HitResult(RaycastHit hit3D)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hit3D;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_RaycastHit_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000198 RID: 408 RVA: 0x00007FB0 File Offset: 0x000061B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030515, XrefRangeEnd = 1030522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HitResult(RaycastHit2D hit2D)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref hit2D;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_RaycastHit2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000199 RID: 409 RVA: 0x00008010 File Offset: 0x00006210
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1030529, RefRangeEnd = 1030531, XrefRangeStart = 1030522, XrefRangeEnd = 1030529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HitResult()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x0600019A RID: 410 RVA: 0x0000805C File Offset: 0x0000625C
			public unsafe bool hasCollider
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030531, XrefRangeEnd = 1030535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_hasCollider_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x0600019B RID: 411 RVA: 0x000080AC File Offset: 0x000062AC
			public unsafe string name
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030535, XrefRangeEnd = 1030544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x0600019C RID: 412 RVA: 0x000080F8 File Offset: 0x000062F8
			public unsafe Bounds bounds
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1030544, XrefRangeEnd = 1030551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600019D RID: 413 RVA: 0x00008148 File Offset: 0x00006348
			// Note: this type is marked as 'beforefieldinit'.
			static HitResult()
			{
				Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicOcclusion>.NativeClassPtr, "HitResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr);
				DynamicOcclusion.HitResult.NativeFieldInfoPtr_point = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, "point");
				DynamicOcclusion.HitResult.NativeFieldInfoPtr_normal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, "normal");
				DynamicOcclusion.HitResult.NativeFieldInfoPtr_distance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, "distance");
				DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider2D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, "collider2D");
				DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider3D = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, "collider3D");
				DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_RaycastHit_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663422);
				DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_RaycastHit2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663423);
				DynamicOcclusion.HitResult.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663424);
				DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_hasCollider_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663425);
				DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663426);
				DynamicOcclusion.HitResult.NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicOcclusion.HitResult>.NativeClassPtr, 100663427);
			}

			// Token: 0x0600019E RID: 414 RVA: 0x000027A0 File Offset: 0x000009A0
			public HitResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600019F RID: 415 RVA: 0x00008250 File Offset: 0x00006450
			// (set) Token: 0x060001A0 RID: 416 RVA: 0x00008278 File Offset: 0x00006478
			public unsafe Vector3 point
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_point);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_point)) = value;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060001A1 RID: 417 RVA: 0x0000829C File Offset: 0x0000649C
			// (set) Token: 0x060001A2 RID: 418 RVA: 0x000082C4 File Offset: 0x000064C4
			public unsafe Vector3 normal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_normal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_normal)) = value;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060001A3 RID: 419 RVA: 0x000082E8 File Offset: 0x000064E8
			// (set) Token: 0x060001A4 RID: 420 RVA: 0x00008310 File Offset: 0x00006510
			public unsafe float distance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_distance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_distance)) = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x060001A5 RID: 421 RVA: 0x00008334 File Offset: 0x00006534
			// (set) Token: 0x060001A6 RID: 422 RVA: 0x00008368 File Offset: 0x00006568
			public unsafe Collider2D collider2D
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider2D);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider2D), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x060001A7 RID: 423 RVA: 0x00008390 File Offset: 0x00006590
			// (set) Token: 0x060001A8 RID: 424 RVA: 0x000083C4 File Offset: 0x000065C4
			public unsafe Collider collider3D
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider3D);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicOcclusion.HitResult.NativeFieldInfoPtr_collider3D), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000FD RID: 253
			private static readonly IntPtr NativeFieldInfoPtr_point;

			// Token: 0x040000FE RID: 254
			private static readonly IntPtr NativeFieldInfoPtr_normal;

			// Token: 0x040000FF RID: 255
			private static readonly IntPtr NativeFieldInfoPtr_distance;

			// Token: 0x04000100 RID: 256
			private static readonly IntPtr NativeFieldInfoPtr_collider2D;

			// Token: 0x04000101 RID: 257
			private static readonly IntPtr NativeFieldInfoPtr_collider3D;

			// Token: 0x04000102 RID: 258
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RaycastHit_0;

			// Token: 0x04000103 RID: 259
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RaycastHit2D_0;

			// Token: 0x04000104 RID: 260
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000105 RID: 261
			private static readonly IntPtr NativeMethodInfoPtr_get_hasCollider_Public_get_Boolean_0;

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeMethodInfoPtr_get_name_Public_get_String_0;

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeMethodInfoPtr_get_bounds_Public_get_Bounds_0;
		}

		// Token: 0x0200000F RID: 15
		public enum Direction
		{
			// Token: 0x04000109 RID: 265
			Up,
			// Token: 0x0400010A RID: 266
			Right,
			// Token: 0x0400010B RID: 267
			Down,
			// Token: 0x0400010C RID: 268
			Left
		}
	}
}
