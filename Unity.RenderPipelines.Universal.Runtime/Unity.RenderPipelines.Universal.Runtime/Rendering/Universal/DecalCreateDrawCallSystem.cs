using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;
using Unity.Mathematics;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000BE RID: 190
	public class DecalCreateDrawCallSystem : Object
	{
		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00033B00 File Offset: 0x00031D00
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00033B50 File Offset: 0x00031D50
		public unsafe float maxDrawDistance
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.NativeMethodInfoPtr_get_maxDrawDistance_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.NativeMethodInfoPtr_set_maxDrawDistance_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00033BA4 File Offset: 0x00031DA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729586, RefRangeEnd = 729587, XrefRangeStart = 729577, XrefRangeEnd = 729586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalCreateDrawCallSystem(DecalEntityManager entityManager, float maxDrawDistance)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityManager);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxDrawDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00033C1C File Offset: 0x00031E1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 729606, RefRangeEnd = 729608, XrefRangeStart = 729587, XrefRangeEnd = 729606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.NativeMethodInfoPtr_Execute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00033C60 File Offset: 0x00031E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729608, XrefRangeEnd = 729611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(DecalCachedChunk cachedChunk, DecalCulledChunk culledChunk, DecalDrawCallChunk drawCallChunk, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedChunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culledChunk);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drawCallChunk);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalCachedChunk_DecalCulledChunk_DecalDrawCallChunk_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00033CFC File Offset: 0x00031EFC
		// Note: this type is marked as 'beforefieldinit'.
		static DecalCreateDrawCallSystem()
		{
			Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalCreateDrawCallSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr);
			DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_EntityManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, "m_EntityManager");
			DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_Sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, "m_Sampler");
			DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_MaxDrawDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, "m_MaxDrawDistance");
			DecalCreateDrawCallSystem.NativeMethodInfoPtr_get_maxDrawDistance_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, 100664451);
			DecalCreateDrawCallSystem.NativeMethodInfoPtr_set_maxDrawDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, 100664452);
			DecalCreateDrawCallSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, 100664453);
			DecalCreateDrawCallSystem.NativeMethodInfoPtr_Execute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, 100664454);
			DecalCreateDrawCallSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalCachedChunk_DecalCulledChunk_DecalDrawCallChunk_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, 100664455);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalCreateDrawCallSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00033DCC File Offset: 0x00031FCC
		// (set) Token: 0x06000B1E RID: 2846 RVA: 0x00033E00 File Offset: 0x00032000
		public unsafe DecalEntityManager m_EntityManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_EntityManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_EntityManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000B1F RID: 2847 RVA: 0x00033E28 File Offset: 0x00032028
		// (set) Token: 0x06000B20 RID: 2848 RVA: 0x00033E5C File Offset: 0x0003205C
		public unsafe ProfilingSampler m_Sampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_Sampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_Sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000B21 RID: 2849 RVA: 0x00033E84 File Offset: 0x00032084
		// (set) Token: 0x06000B22 RID: 2850 RVA: 0x00033EAC File Offset: 0x000320AC
		public unsafe float m_MaxDrawDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_MaxDrawDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.NativeFieldInfoPtr_m_MaxDrawDistance)) = value;
			}
		}

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeFieldInfoPtr_m_EntityManager;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeFieldInfoPtr_m_Sampler;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxDrawDistance;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_get_maxDrawDistance_Public_get_Single_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_set_maxDrawDistance_Public_set_Void_Single_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_Single_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Void_DecalCachedChunk_DecalCulledChunk_DecalDrawCallChunk_Int32_0;

		// Token: 0x020000BF RID: 191
		public sealed class DrawCallJob : ValueType
		{
			// Token: 0x06000B23 RID: 2851 RVA: 0x00033ED0 File Offset: 0x000320D0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 729576, RefRangeEnd = 729577, XrefRangeStart = 729573, XrefRangeEnd = 729576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Execute()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalCreateDrawCallSystem.DrawCallJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B24 RID: 2852 RVA: 0x00033F18 File Offset: 0x00032118
			// Note: this type is marked as 'beforefieldinit'.
			static DrawCallJob()
			{
				Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecalCreateDrawCallSystem>.NativeClassPtr, "DrawCallJob");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr);
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "decalToWorlds");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToWorlds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "normalToWorlds");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sizeOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "sizeOffsets");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_drawDistances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "drawDistances");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_angleFades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "angleFades");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_uvScaleBiases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "uvScaleBiases");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_layerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "layerMasks");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneLayerMasks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "sceneLayerMasks");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_fadeFactors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "fadeFactors");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_boundingSpheres = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "boundingSpheres");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "cameraPosition");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneCullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "sceneCullingMask");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "cullingMask");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "visibleDecalIndices");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "visibleDecalCount");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_maxDrawDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "maxDrawDistance");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorldsDraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "decalToWorldsDraw");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToDecalsDraw = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "normalToDecalsDraw");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCalls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "subCalls");
				DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCallCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, "subCallCount");
				DecalCreateDrawCallSystem.DrawCallJob.NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr, 100664456);
			}

			// Token: 0x06000B25 RID: 2853 RVA: 0x0001105C File Offset: 0x0000F25C
			public DrawCallJob(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000B26 RID: 2854 RVA: 0x000340E7 File Offset: 0x000322E7
			public DrawCallJob()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalCreateDrawCallSystem.DrawCallJob>.NativeClassPtr))
			{
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06000B27 RID: 2855 RVA: 0x000340FC File Offset: 0x000322FC
			// (set) Token: 0x06000B28 RID: 2856 RVA: 0x00034130 File Offset: 0x00032330
			public unsafe NativeArray<float4x4> decalToWorlds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorlds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00034158 File Offset: 0x00032358
			// (set) Token: 0x06000B2A RID: 2858 RVA: 0x0003418C File Offset: 0x0003238C
			public unsafe NativeArray<float4x4> normalToWorlds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToWorlds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToWorlds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06000B2B RID: 2859 RVA: 0x000341B4 File Offset: 0x000323B4
			// (set) Token: 0x06000B2C RID: 2860 RVA: 0x000341E8 File Offset: 0x000323E8
			public unsafe NativeArray<float4x4> sizeOffsets
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sizeOffsets);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sizeOffsets), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00034210 File Offset: 0x00032410
			// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00034244 File Offset: 0x00032444
			public unsafe NativeArray<float2> drawDistances
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_drawDistances);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float2>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_drawDistances), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x06000B2F RID: 2863 RVA: 0x0003426C File Offset: 0x0003246C
			// (set) Token: 0x06000B30 RID: 2864 RVA: 0x000342A0 File Offset: 0x000324A0
			public unsafe NativeArray<float2> angleFades
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_angleFades);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float2>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_angleFades), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06000B31 RID: 2865 RVA: 0x000342C8 File Offset: 0x000324C8
			// (set) Token: 0x06000B32 RID: 2866 RVA: 0x000342FC File Offset: 0x000324FC
			public unsafe NativeArray<float4> uvScaleBiases
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_uvScaleBiases);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_uvScaleBiases), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00034324 File Offset: 0x00032524
			// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00034358 File Offset: 0x00032558
			public unsafe NativeArray<int> layerMasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_layerMasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_layerMasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00034380 File Offset: 0x00032580
			// (set) Token: 0x06000B36 RID: 2870 RVA: 0x000343B4 File Offset: 0x000325B4
			public unsafe NativeArray<ulong> sceneLayerMasks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneLayerMasks);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneLayerMasks), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F5 RID: 1013
			// (get) Token: 0x06000B37 RID: 2871 RVA: 0x000343DC File Offset: 0x000325DC
			// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00034410 File Offset: 0x00032610
			public unsafe NativeArray<float> fadeFactors
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_fadeFactors);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_fadeFactors), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F6 RID: 1014
			// (get) Token: 0x06000B39 RID: 2873 RVA: 0x00034438 File Offset: 0x00032638
			// (set) Token: 0x06000B3A RID: 2874 RVA: 0x0003446C File Offset: 0x0003266C
			public unsafe NativeArray<BoundingSphere> boundingSpheres
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_boundingSpheres);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<BoundingSphere>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_boundingSpheres), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003F7 RID: 1015
			// (get) Token: 0x06000B3B RID: 2875 RVA: 0x00034494 File Offset: 0x00032694
			// (set) Token: 0x06000B3C RID: 2876 RVA: 0x000344BC File Offset: 0x000326BC
			public unsafe Vector3 cameraPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cameraPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cameraPosition)) = value;
				}
			}

			// Token: 0x170003F8 RID: 1016
			// (get) Token: 0x06000B3D RID: 2877 RVA: 0x000344E0 File Offset: 0x000326E0
			// (set) Token: 0x06000B3E RID: 2878 RVA: 0x00034508 File Offset: 0x00032708
			public unsafe ulong sceneCullingMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneCullingMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_sceneCullingMask)) = value;
				}
			}

			// Token: 0x170003F9 RID: 1017
			// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0003452C File Offset: 0x0003272C
			// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00034554 File Offset: 0x00032754
			public unsafe int cullingMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cullingMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_cullingMask)) = value;
				}
			}

			// Token: 0x170003FA RID: 1018
			// (get) Token: 0x06000B41 RID: 2881 RVA: 0x00034578 File Offset: 0x00032778
			// (set) Token: 0x06000B42 RID: 2882 RVA: 0x000345AC File Offset: 0x000327AC
			public unsafe NativeArray<int> visibleDecalIndices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalIndices);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003FB RID: 1019
			// (get) Token: 0x06000B43 RID: 2883 RVA: 0x000345D4 File Offset: 0x000327D4
			// (set) Token: 0x06000B44 RID: 2884 RVA: 0x000345FC File Offset: 0x000327FC
			public unsafe int visibleDecalCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_visibleDecalCount)) = value;
				}
			}

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00034620 File Offset: 0x00032820
			// (set) Token: 0x06000B46 RID: 2886 RVA: 0x00034648 File Offset: 0x00032848
			public unsafe float maxDrawDistance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_maxDrawDistance);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_maxDrawDistance)) = value;
				}
			}

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0003466C File Offset: 0x0003286C
			// (set) Token: 0x06000B48 RID: 2888 RVA: 0x000346A0 File Offset: 0x000328A0
			public unsafe NativeArray<float4x4> decalToWorldsDraw
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorldsDraw);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_decalToWorldsDraw), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06000B49 RID: 2889 RVA: 0x000346C8 File Offset: 0x000328C8
			// (set) Token: 0x06000B4A RID: 2890 RVA: 0x000346FC File Offset: 0x000328FC
			public unsafe NativeArray<float4x4> normalToDecalsDraw
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToDecalsDraw);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<float4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_normalToDecalsDraw), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00034724 File Offset: 0x00032924
			// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00034758 File Offset: 0x00032958
			public unsafe NativeArray<DecalSubDrawCall> subCalls
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCalls);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<DecalSubDrawCall>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCalls), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000400 RID: 1024
			// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00034780 File Offset: 0x00032980
			// (set) Token: 0x06000B4E RID: 2894 RVA: 0x000347B4 File Offset: 0x000329B4
			public unsafe NativeArray<int> subCallCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCallCount);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<NativeArray<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalCreateDrawCallSystem.DrawCallJob.NativeFieldInfoPtr_subCallCount), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400083E RID: 2110
			private static readonly IntPtr NativeFieldInfoPtr_decalToWorlds;

			// Token: 0x0400083F RID: 2111
			private static readonly IntPtr NativeFieldInfoPtr_normalToWorlds;

			// Token: 0x04000840 RID: 2112
			private static readonly IntPtr NativeFieldInfoPtr_sizeOffsets;

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeFieldInfoPtr_drawDistances;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeFieldInfoPtr_angleFades;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeFieldInfoPtr_uvScaleBiases;

			// Token: 0x04000844 RID: 2116
			private static readonly IntPtr NativeFieldInfoPtr_layerMasks;

			// Token: 0x04000845 RID: 2117
			private static readonly IntPtr NativeFieldInfoPtr_sceneLayerMasks;

			// Token: 0x04000846 RID: 2118
			private static readonly IntPtr NativeFieldInfoPtr_fadeFactors;

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeFieldInfoPtr_boundingSpheres;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeFieldInfoPtr_cameraPosition;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeFieldInfoPtr_sceneCullingMask;

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeFieldInfoPtr_cullingMask;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeFieldInfoPtr_visibleDecalIndices;

			// Token: 0x0400084C RID: 2124
			private static readonly IntPtr NativeFieldInfoPtr_visibleDecalCount;

			// Token: 0x0400084D RID: 2125
			private static readonly IntPtr NativeFieldInfoPtr_maxDrawDistance;

			// Token: 0x0400084E RID: 2126
			private static readonly IntPtr NativeFieldInfoPtr_decalToWorldsDraw;

			// Token: 0x0400084F RID: 2127
			private static readonly IntPtr NativeFieldInfoPtr_normalToDecalsDraw;

			// Token: 0x04000850 RID: 2128
			private static readonly IntPtr NativeFieldInfoPtr_subCalls;

			// Token: 0x04000851 RID: 2129
			private static readonly IntPtr NativeFieldInfoPtr_subCallCount;

			// Token: 0x04000852 RID: 2130
			private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Virtual_Final_New_Void_0;
		}
	}
}
