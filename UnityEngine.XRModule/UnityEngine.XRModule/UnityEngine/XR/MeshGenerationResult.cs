using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.XR
{
	// Token: 0x0200006F RID: 111
	public sealed class MeshGenerationResult : ValueType
	{
		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00006BF4 File Offset: 0x00004DF4
		public unsafe MeshId MeshId
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_MeshId_Public_get_MeshId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00006C4C File Offset: 0x00004E4C
		public unsafe Mesh Mesh
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Mesh_Public_get_Mesh_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00006CA8 File Offset: 0x00004EA8
		public unsafe MeshCollider MeshCollider
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_MeshCollider_Public_get_MeshCollider_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MeshCollider>(intPtr3) : null;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000207 RID: 519 RVA: 0x00006D04 File Offset: 0x00004F04
		public unsafe MeshGenerationStatus Status
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Status_Public_get_MeshGenerationStatus_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00006D5C File Offset: 0x00004F5C
		public unsafe MeshVertexAttributes Attributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Attributes_Public_get_MeshVertexAttributes_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00006DB4 File Offset: 0x00004FB4
		public unsafe Vector3 Position
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600020A RID: 522 RVA: 0x00006E0C File Offset: 0x0000500C
		public unsafe Quaternion Rotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Rotation_Public_get_Quaternion_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00006E64 File Offset: 0x00005064
		public unsafe Vector3 Scale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_get_Scale_Public_get_Vector3_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00006EBC File Offset: 0x000050BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172273, XrefRangeEnd = 1172277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00006F28 File Offset: 0x00005128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1172284, RefRangeEnd = 1172285, XrefRangeStart = 1172277, XrefRangeEnd = 1172284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(MeshGenerationResult other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshGenerationResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00006F9C File Offset: 0x0000519C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1172285, XrefRangeEnd = 1172302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationResult.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00006FF4 File Offset: 0x000051F4
		// Note: this type is marked as 'beforefieldinit'.
		static MeshGenerationResult()
		{
			Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.XRModule.dll", "UnityEngine.XR", "MeshGenerationResult");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr);
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshId_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<MeshId>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_Mesh_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Mesh>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshCollider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<MeshCollider>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshGenerationStatus_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Status>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshVertexAttributes_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Attributes>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_UInt64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Timestamp>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Position>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_Quaternion_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Rotation>k__BackingField");
			MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, "<Scale>k__BackingField");
			MeshGenerationResult.NativeMethodInfoPtr_get_MeshId_Public_get_MeshId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663382);
			MeshGenerationResult.NativeMethodInfoPtr_get_Mesh_Public_get_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663383);
			MeshGenerationResult.NativeMethodInfoPtr_get_MeshCollider_Public_get_MeshCollider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663384);
			MeshGenerationResult.NativeMethodInfoPtr_get_Status_Public_get_MeshGenerationStatus_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663385);
			MeshGenerationResult.NativeMethodInfoPtr_get_Attributes_Public_get_MeshVertexAttributes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663386);
			MeshGenerationResult.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663387);
			MeshGenerationResult.NativeMethodInfoPtr_get_Rotation_Public_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663388);
			MeshGenerationResult.NativeMethodInfoPtr_get_Scale_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663389);
			MeshGenerationResult.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663390);
			MeshGenerationResult.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshGenerationResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663391);
			MeshGenerationResult.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr, 100663392);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00002C54 File Offset: 0x00000E54
		public MeshGenerationResult(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000211 RID: 529 RVA: 0x000071B4 File Offset: 0x000053B4
		public MeshGenerationResult()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGenerationResult>.NativeClassPtr))
		{
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000212 RID: 530 RVA: 0x000071C8 File Offset: 0x000053C8
		// (set) Token: 0x06000213 RID: 531 RVA: 0x000071F0 File Offset: 0x000053F0
		public unsafe MeshId field_Private_MeshId_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshId_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshId_0)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00007214 File Offset: 0x00005414
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00007248 File Offset: 0x00005448
		public unsafe Mesh field_Private_Mesh_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Mesh_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Mesh_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00007270 File Offset: 0x00005470
		// (set) Token: 0x06000217 RID: 535 RVA: 0x000072A4 File Offset: 0x000054A4
		public unsafe MeshCollider field_Private_MeshCollider_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshCollider_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshCollider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshCollider_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000072CC File Offset: 0x000054CC
		// (set) Token: 0x06000219 RID: 537 RVA: 0x000072F4 File Offset: 0x000054F4
		public unsafe MeshGenerationStatus field_Private_MeshGenerationStatus_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshGenerationStatus_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshGenerationStatus_0)) = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00007318 File Offset: 0x00005518
		// (set) Token: 0x0600021B RID: 539 RVA: 0x00007340 File Offset: 0x00005540
		public unsafe MeshVertexAttributes field_Private_MeshVertexAttributes_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshVertexAttributes_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_MeshVertexAttributes_0)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00007364 File Offset: 0x00005564
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000738C File Offset: 0x0000558C
		public unsafe ulong field_Private_UInt64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_UInt64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_UInt64_0)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000073B0 File Offset: 0x000055B0
		// (set) Token: 0x0600021F RID: 543 RVA: 0x000073D8 File Offset: 0x000055D8
		public unsafe Vector3 field_Private_Vector3_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_0)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000220 RID: 544 RVA: 0x000073FC File Offset: 0x000055FC
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00007424 File Offset: 0x00005624
		public unsafe Quaternion field_Private_Quaternion_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Quaternion_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Quaternion_0)) = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00007448 File Offset: 0x00005648
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00007470 File Offset: 0x00005670
		public unsafe Vector3 field_Private_Vector3_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationResult.NativeFieldInfoPtr_field_Private_Vector3_1)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00002541 File Offset: 0x00000741
		public ulong Timestamp
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00007494 File Offset: 0x00005694
		public static bool operator ==(MeshGenerationResult lhs, MeshGenerationResult rhs)
		{
			return lhs.Equals(rhs);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x000074B0 File Offset: 0x000056B0
		public static bool operator !=(MeshGenerationResult lhs, MeshGenerationResult rhs)
		{
			return !lhs.Equals(rhs);
		}

		// Token: 0x04000139 RID: 313
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshId_0;

		// Token: 0x0400013A RID: 314
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Mesh_0;

		// Token: 0x0400013B RID: 315
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshCollider_0;

		// Token: 0x0400013C RID: 316
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshGenerationStatus_0;

		// Token: 0x0400013D RID: 317
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_MeshVertexAttributes_0;

		// Token: 0x0400013E RID: 318
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_UInt64_0;

		// Token: 0x0400013F RID: 319
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_0;

		// Token: 0x04000140 RID: 320
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Quaternion_0;

		// Token: 0x04000141 RID: 321
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector3_1;

		// Token: 0x04000142 RID: 322
		private static readonly IntPtr NativeMethodInfoPtr_get_MeshId_Public_get_MeshId_0;

		// Token: 0x04000143 RID: 323
		private static readonly IntPtr NativeMethodInfoPtr_get_Mesh_Public_get_Mesh_0;

		// Token: 0x04000144 RID: 324
		private static readonly IntPtr NativeMethodInfoPtr_get_MeshCollider_Public_get_MeshCollider_0;

		// Token: 0x04000145 RID: 325
		private static readonly IntPtr NativeMethodInfoPtr_get_Status_Public_get_MeshGenerationStatus_0;

		// Token: 0x04000146 RID: 326
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_get_MeshVertexAttributes_0;

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeMethodInfoPtr_get_Rotation_Public_get_Quaternion_0;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeMethodInfoPtr_get_Scale_Public_get_Vector3_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_MeshGenerationResult_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;
	}
}
