using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000CA RID: 202
	public class DecalUpdateCachedSystem : Object
	{
		// Token: 0x06000C08 RID: 3080 RVA: 0x00037994 File Offset: 0x00035B94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730559, RefRangeEnd = 730560, XrefRangeStart = 730543, XrefRangeEnd = 730559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalUpdateCachedSystem(DecalEntityManager entityManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityManager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000379F8 File Offset: 0x00035BF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730574, RefRangeEnd = 730575, XrefRangeStart = 730560, XrefRangeEnd = 730574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.NativeMethodInfoPtr_Execute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00037A3C File Offset: 0x00035C3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730600, RefRangeEnd = 730601, XrefRangeStart = 730575, XrefRangeEnd = 730600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(DecalEntityChunk entityChunk, DecalCachedChunk cachedChunk, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityChunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedChunk);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalEntityChunk_DecalCachedChunk_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x00037AC0 File Offset: 0x00035CC0
		// Note: this type is marked as 'beforefieldinit'.
		static DecalUpdateCachedSystem()
		{
			Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalUpdateCachedSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr);
			DecalUpdateCachedSystem.NativeFieldInfoPtr_m_EntityManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, "m_EntityManager");
			DecalUpdateCachedSystem.NativeFieldInfoPtr_m_Sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, "m_Sampler");
			DecalUpdateCachedSystem.NativeFieldInfoPtr_m_SamplerJob = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, "m_SamplerJob");
			DecalUpdateCachedSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, 100664504);
			DecalUpdateCachedSystem.NativeMethodInfoPtr_Execute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, 100664505);
			DecalUpdateCachedSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalEntityChunk_DecalCachedChunk_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, 100664506);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalUpdateCachedSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000C0D RID: 3085 RVA: 0x00037B68 File Offset: 0x00035D68
		// (set) Token: 0x06000C0E RID: 3086 RVA: 0x00037B9C File Offset: 0x00035D9C
		public unsafe DecalEntityManager m_EntityManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_EntityManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_EntityManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000C0F RID: 3087 RVA: 0x00037BC4 File Offset: 0x00035DC4
		// (set) Token: 0x06000C10 RID: 3088 RVA: 0x00037BF8 File Offset: 0x00035DF8
		public unsafe ProfilingSampler m_Sampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_Sampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_Sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x00037C20 File Offset: 0x00035E20
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x00037C54 File Offset: 0x00035E54
		public unsafe ProfilingSampler m_SamplerJob
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_SamplerJob);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.NativeFieldInfoPtr_m_SamplerJob), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeFieldInfoPtr_m_EntityManager;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeFieldInfoPtr_m_Sampler;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeFieldInfoPtr_m_SamplerJob;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Void_DecalEntityChunk_DecalCachedChunk_Int32_0;

		// Token: 0x020000CB RID: 203
		public sealed class UpdateTransformsJob : ValueType
		{
			// Token: 0x06000C13 RID: 3091 RVA: 0x00037C7C File Offset: 0x00035E7C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 730491, RefRangeEnd = 730492, XrefRangeStart = 730491, XrefRangeEnd = 730491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float DistanceBetweenQuaternions(quaternion a, quaternion b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_DistanceBetweenQuaternions_Private_Single_quaternion_quaternion_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000C14 RID: 3092 RVA: 0x00037CF8 File Offset: 0x00035EF8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 730530, RefRangeEnd = 730532, XrefRangeStart = 730492, XrefRangeEnd = 730530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Execute(int index, TransformAccess transform)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_TransformAccess_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000C15 RID: 3093 RVA: 0x00037D64 File Offset: 0x00035F64
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 730542, RefRangeEnd = 730543, XrefRangeStart = 730532, XrefRangeEnd = 730542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe BoundingSphere GetDecalProjectBoundingSphere(Matrix4x4 decalToWorld)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref decalToWorld;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_GetDecalProjectBoundingSphere_Private_BoundingSphere_Matrix4x4_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000C16 RID: 3094 RVA: 0x00037DCC File Offset: 0x00035FCC
			// Note: this type is marked as 'beforefieldinit'.
			static UpdateTransformsJob()
			{
				Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecalUpdateCachedSystem>.NativeClassPtr, "UpdateTransformsJob");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr);
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_k_MinusYtoZRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "k_MinusYtoZRotation");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_positions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "positions");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_rotations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "rotations");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "scales");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_dirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "dirty");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scaleModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "scaleModes");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_sizeOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "sizeOffsets");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_decalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "decalToWorlds");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_normalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "normalToWorlds");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_boundingSpheres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "boundingSpheres");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_minDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, "minDistance");
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_DistanceBetweenQuaternions_Private_Single_quaternion_quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, 100664507);
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_TransformAccess_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, 100664508);
				DecalUpdateCachedSystem.UpdateTransformsJob.NativeMethodInfoPtr_GetDecalProjectBoundingSphere_Private_BoundingSphere_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr, 100664509);
			}

			// Token: 0x06000C17 RID: 3095 RVA: 0x0001105C File Offset: 0x0000F25C
			public UpdateTransformsJob(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000C18 RID: 3096 RVA: 0x00037F0F File Offset: 0x0003610F
			public UpdateTransformsJob()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalUpdateCachedSystem.UpdateTransformsJob>.NativeClassPtr))
			{
			}

			// Token: 0x17000442 RID: 1090
			// (get) Token: 0x06000C19 RID: 3097 RVA: 0x00037F24 File Offset: 0x00036124
			// (set) Token: 0x06000C1A RID: 3098 RVA: 0x00037F42 File Offset: 0x00036142
			public unsafe static quaternion k_MinusYtoZRotation
			{
				get
				{
					quaternion quaternion;
					IL2CPP.il2cpp_field_static_get_value(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_k_MinusYtoZRotation, (void*)(&quaternion));
					return quaternion;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_k_MinusYtoZRotation, (void*)(&value));
				}
			}

			// Token: 0x17000443 RID: 1091
			// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00037F54 File Offset: 0x00036154
			// (set) Token: 0x06000C1C RID: 3100 RVA: 0x00037F88 File Offset: 0x00036188
			public unsafe NativeArray<float3> positions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_positions);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_positions), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000444 RID: 1092
			// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00037FB0 File Offset: 0x000361B0
			// (set) Token: 0x06000C1E RID: 3102 RVA: 0x00037FE4 File Offset: 0x000361E4
			public unsafe NativeArray<quaternion> rotations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_rotations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<quaternion>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_rotations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000445 RID: 1093
			// (get) Token: 0x06000C1F RID: 3103 RVA: 0x0003800C File Offset: 0x0003620C
			// (set) Token: 0x06000C20 RID: 3104 RVA: 0x00038040 File Offset: 0x00036240
			public unsafe NativeArray<float3> scales
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scales);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float3>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scales), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000446 RID: 1094
			// (get) Token: 0x06000C21 RID: 3105 RVA: 0x00038068 File Offset: 0x00036268
			// (set) Token: 0x06000C22 RID: 3106 RVA: 0x0003809C File Offset: 0x0003629C
			public unsafe NativeArray<bool> dirty
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_dirty);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_dirty), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000447 RID: 1095
			// (get) Token: 0x06000C23 RID: 3107 RVA: 0x000380C4 File Offset: 0x000362C4
			// (set) Token: 0x06000C24 RID: 3108 RVA: 0x000380F8 File Offset: 0x000362F8
			public unsafe NativeArray<DecalScaleMode> scaleModes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scaleModes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<DecalScaleMode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_scaleModes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000448 RID: 1096
			// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00038120 File Offset: 0x00036320
			// (set) Token: 0x06000C26 RID: 3110 RVA: 0x00038154 File Offset: 0x00036354
			public unsafe NativeArray<float4x4> sizeOffsets
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_sizeOffsets);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_sizeOffsets), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000449 RID: 1097
			// (get) Token: 0x06000C27 RID: 3111 RVA: 0x0003817C File Offset: 0x0003637C
			// (set) Token: 0x06000C28 RID: 3112 RVA: 0x000381B0 File Offset: 0x000363B0
			public unsafe NativeArray<float4x4> decalToWorlds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_decalToWorlds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_decalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700044A RID: 1098
			// (get) Token: 0x06000C29 RID: 3113 RVA: 0x000381D8 File Offset: 0x000363D8
			// (set) Token: 0x06000C2A RID: 3114 RVA: 0x0003820C File Offset: 0x0003640C
			public unsafe NativeArray<float4x4> normalToWorlds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_normalToWorlds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_normalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700044B RID: 1099
			// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00038234 File Offset: 0x00036434
			// (set) Token: 0x06000C2C RID: 3116 RVA: 0x00038268 File Offset: 0x00036468
			public unsafe NativeArray<BoundingSphere> boundingSpheres
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_boundingSpheres);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<BoundingSphere>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_boundingSpheres), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700044C RID: 1100
			// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00038290 File Offset: 0x00036490
			// (set) Token: 0x06000C2E RID: 3118 RVA: 0x000382B8 File Offset: 0x000364B8
			public unsafe float minDistance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_minDistance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalUpdateCachedSystem.UpdateTransformsJob.NativeFieldInfoPtr_minDistance)) = value;
				}
			}

			// Token: 0x040008CC RID: 2252
			private static readonly IntPtr NativeFieldInfoPtr_k_MinusYtoZRotation;

			// Token: 0x040008CD RID: 2253
			private static readonly IntPtr NativeFieldInfoPtr_positions;

			// Token: 0x040008CE RID: 2254
			private static readonly IntPtr NativeFieldInfoPtr_rotations;

			// Token: 0x040008CF RID: 2255
			private static readonly IntPtr NativeFieldInfoPtr_scales;

			// Token: 0x040008D0 RID: 2256
			private static readonly IntPtr NativeFieldInfoPtr_dirty;

			// Token: 0x040008D1 RID: 2257
			private static readonly IntPtr NativeFieldInfoPtr_scaleModes;

			// Token: 0x040008D2 RID: 2258
			private static readonly IntPtr NativeFieldInfoPtr_sizeOffsets;

			// Token: 0x040008D3 RID: 2259
			private static readonly IntPtr NativeFieldInfoPtr_decalToWorlds;

			// Token: 0x040008D4 RID: 2260
			private static readonly IntPtr NativeFieldInfoPtr_normalToWorlds;

			// Token: 0x040008D5 RID: 2261
			private static readonly IntPtr NativeFieldInfoPtr_boundingSpheres;

			// Token: 0x040008D6 RID: 2262
			private static readonly IntPtr NativeFieldInfoPtr_minDistance;

			// Token: 0x040008D7 RID: 2263
			private static readonly IntPtr NativeMethodInfoPtr_DistanceBetweenQuaternions_Private_Single_quaternion_quaternion_0;

			// Token: 0x040008D8 RID: 2264
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_Int32_TransformAccess_0;

			// Token: 0x040008D9 RID: 2265
			private static readonly IntPtr NativeMethodInfoPtr_GetDecalProjectBoundingSphere_Private_BoundingSphere_Matrix4x4_0;
		}
	}
}
