using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x0200003B RID: 59
	public sealed class ParticleSystemRenderer : Renderer
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00006E48 File Offset: 0x00005048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174274, XrefRangeEnd = 1174276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetMeshes([Out] Il2CppReferenceArray<Mesh> meshes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ParticleSystemRenderer.NativeMethodInfoPtr_GetMeshes_Public_Int32_Il2CppReferenceArray_1_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				*meshes = ((intPtr4 == 0) ? null : new Il2CppReferenceArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00006EC8 File Offset: 0x000050C8
		// Note: this type is marked as 'beforefieldinit'.
		static ParticleSystemRenderer()
		{
			Il2CppClassPointerStore<ParticleSystemRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.ParticleSystemModule.dll", "UnityEngine", "ParticleSystemRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParticleSystemRenderer>.NativeClassPtr);
			ParticleSystemRenderer.NativeMethodInfoPtr_GetMeshes_Public_Int32_Il2CppReferenceArray_1_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParticleSystemRenderer>.NativeClassPtr, 100663424);
			ParticleSystemRenderer.get_alignmentDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_alignmentDelegate>("UnityEngine.ParticleSystemRenderer::get_alignment");
			ParticleSystemRenderer.set_alignmentDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_alignmentDelegate>("UnityEngine.ParticleSystemRenderer::set_alignment");
			ParticleSystemRenderer.get_renderModeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_renderModeDelegate>("UnityEngine.ParticleSystemRenderer::get_renderMode");
			ParticleSystemRenderer.set_renderModeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_renderModeDelegate>("UnityEngine.ParticleSystemRenderer::set_renderMode");
			ParticleSystemRenderer.get_meshDistributionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_meshDistributionDelegate>("UnityEngine.ParticleSystemRenderer::get_meshDistribution");
			ParticleSystemRenderer.set_meshDistributionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_meshDistributionDelegate>("UnityEngine.ParticleSystemRenderer::set_meshDistribution");
			ParticleSystemRenderer.get_sortModeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_sortModeDelegate>("UnityEngine.ParticleSystemRenderer::get_sortMode");
			ParticleSystemRenderer.set_sortModeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_sortModeDelegate>("UnityEngine.ParticleSystemRenderer::set_sortMode");
			ParticleSystemRenderer.get_lengthScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_lengthScaleDelegate>("UnityEngine.ParticleSystemRenderer::get_lengthScale");
			ParticleSystemRenderer.set_lengthScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_lengthScaleDelegate>("UnityEngine.ParticleSystemRenderer::set_lengthScale");
			ParticleSystemRenderer.get_velocityScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_velocityScaleDelegate>("UnityEngine.ParticleSystemRenderer::get_velocityScale");
			ParticleSystemRenderer.set_velocityScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_velocityScaleDelegate>("UnityEngine.ParticleSystemRenderer::set_velocityScale");
			ParticleSystemRenderer.get_cameraVelocityScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_cameraVelocityScaleDelegate>("UnityEngine.ParticleSystemRenderer::get_cameraVelocityScale");
			ParticleSystemRenderer.set_cameraVelocityScaleDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_cameraVelocityScaleDelegate>("UnityEngine.ParticleSystemRenderer::set_cameraVelocityScale");
			ParticleSystemRenderer.get_normalDirectionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_normalDirectionDelegate>("UnityEngine.ParticleSystemRenderer::get_normalDirection");
			ParticleSystemRenderer.set_normalDirectionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_normalDirectionDelegate>("UnityEngine.ParticleSystemRenderer::set_normalDirection");
			ParticleSystemRenderer.get_shadowBiasDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_shadowBiasDelegate>("UnityEngine.ParticleSystemRenderer::get_shadowBias");
			ParticleSystemRenderer.set_shadowBiasDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_shadowBiasDelegate>("UnityEngine.ParticleSystemRenderer::set_shadowBias");
			ParticleSystemRenderer.get_sortingFudgeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_sortingFudgeDelegate>("UnityEngine.ParticleSystemRenderer::get_sortingFudge");
			ParticleSystemRenderer.set_sortingFudgeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_sortingFudgeDelegate>("UnityEngine.ParticleSystemRenderer::set_sortingFudge");
			ParticleSystemRenderer.get_minParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_minParticleSizeDelegate>("UnityEngine.ParticleSystemRenderer::get_minParticleSize");
			ParticleSystemRenderer.set_minParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_minParticleSizeDelegate>("UnityEngine.ParticleSystemRenderer::set_minParticleSize");
			ParticleSystemRenderer.get_maxParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_maxParticleSizeDelegate>("UnityEngine.ParticleSystemRenderer::get_maxParticleSize");
			ParticleSystemRenderer.set_maxParticleSizeDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_maxParticleSizeDelegate>("UnityEngine.ParticleSystemRenderer::set_maxParticleSize");
			ParticleSystemRenderer.get_maskInteractionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_maskInteractionDelegate>("UnityEngine.ParticleSystemRenderer::get_maskInteraction");
			ParticleSystemRenderer.set_maskInteractionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_maskInteractionDelegate>("UnityEngine.ParticleSystemRenderer::set_maskInteraction");
			ParticleSystemRenderer.get_trailMaterialDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_trailMaterialDelegate>("UnityEngine.ParticleSystemRenderer::get_trailMaterial");
			ParticleSystemRenderer.set_trailMaterialDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_trailMaterialDelegate>("UnityEngine.ParticleSystemRenderer::set_trailMaterial");
			ParticleSystemRenderer.set_oldTrailMaterialDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_oldTrailMaterialDelegate>("UnityEngine.ParticleSystemRenderer::set_oldTrailMaterial");
			ParticleSystemRenderer.get_enableGPUInstancingDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_enableGPUInstancingDelegate>("UnityEngine.ParticleSystemRenderer::get_enableGPUInstancing");
			ParticleSystemRenderer.set_enableGPUInstancingDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_enableGPUInstancingDelegate>("UnityEngine.ParticleSystemRenderer::set_enableGPUInstancing");
			ParticleSystemRenderer.get_allowRollDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_allowRollDelegate>("UnityEngine.ParticleSystemRenderer::get_allowRoll");
			ParticleSystemRenderer.set_allowRollDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_allowRollDelegate>("UnityEngine.ParticleSystemRenderer::set_allowRoll");
			ParticleSystemRenderer.get_freeformStretchingDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_freeformStretchingDelegate>("UnityEngine.ParticleSystemRenderer::get_freeformStretching");
			ParticleSystemRenderer.set_freeformStretchingDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_freeformStretchingDelegate>("UnityEngine.ParticleSystemRenderer::set_freeformStretching");
			ParticleSystemRenderer.get_rotateWithStretchDirectionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_rotateWithStretchDirectionDelegate>("UnityEngine.ParticleSystemRenderer::get_rotateWithStretchDirection");
			ParticleSystemRenderer.set_rotateWithStretchDirectionDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_rotateWithStretchDirectionDelegate>("UnityEngine.ParticleSystemRenderer::set_rotateWithStretchDirection");
			ParticleSystemRenderer.get_meshDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_meshDelegate>("UnityEngine.ParticleSystemRenderer::get_mesh");
			ParticleSystemRenderer.set_meshDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_meshDelegate>("UnityEngine.ParticleSystemRenderer::set_mesh");
			ParticleSystemRenderer.SetMeshesDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.SetMeshesDelegate>("UnityEngine.ParticleSystemRenderer::SetMeshes");
			ParticleSystemRenderer.GetMeshWeightingsDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.GetMeshWeightingsDelegate>("UnityEngine.ParticleSystemRenderer::GetMeshWeightings");
			ParticleSystemRenderer.SetMeshWeightingsDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.SetMeshWeightingsDelegate>("UnityEngine.ParticleSystemRenderer::SetMeshWeightings");
			ParticleSystemRenderer.get_meshCountDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_meshCountDelegate>("UnityEngine.ParticleSystemRenderer::get_meshCount");
			ParticleSystemRenderer.BakeMeshDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.BakeMeshDelegate>("UnityEngine.ParticleSystemRenderer::BakeMesh");
			ParticleSystemRenderer.BakeTrailsMeshDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.BakeTrailsMeshDelegate>("UnityEngine.ParticleSystemRenderer::BakeTrailsMesh");
			ParticleSystemRenderer.get_activeVertexStreamsCountDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_activeVertexStreamsCountDelegate>("UnityEngine.ParticleSystemRenderer::get_activeVertexStreamsCount");
			ParticleSystemRenderer.SetActiveVertexStreamsDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.SetActiveVertexStreamsDelegate>("UnityEngine.ParticleSystemRenderer::SetActiveVertexStreams");
			ParticleSystemRenderer.GetActiveVertexStreamsDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.GetActiveVertexStreamsDelegate>("UnityEngine.ParticleSystemRenderer::GetActiveVertexStreams");
			ParticleSystemRenderer.get_pivot_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_pivot_InjectedDelegate>("UnityEngine.ParticleSystemRenderer::get_pivot_Injected");
			ParticleSystemRenderer.set_pivot_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_pivot_InjectedDelegate>("UnityEngine.ParticleSystemRenderer::set_pivot_Injected");
			ParticleSystemRenderer.get_flip_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.get_flip_InjectedDelegate>("UnityEngine.ParticleSystemRenderer::get_flip_Injected");
			ParticleSystemRenderer.set_flip_InjectedDelegateField = IL2CPP.ResolveICall<ParticleSystemRenderer.set_flip_InjectedDelegate>("UnityEngine.ParticleSystemRenderer::set_flip_Injected");
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00007218 File Offset: 0x00005418
		public ParticleSystemRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000151 RID: 337 RVA: 0x00007221 File Offset: 0x00005421
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00007233 File Offset: 0x00005433
		public ParticleSystemRenderSpace alignment
		{
			get
			{
				return ParticleSystemRenderer.get_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_alignmentDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00007249 File Offset: 0x00005449
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000725B File Offset: 0x0000545B
		public ParticleSystemRenderMode renderMode
		{
			get
			{
				return ParticleSystemRenderer.get_renderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_renderModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000155 RID: 341 RVA: 0x00007271 File Offset: 0x00005471
		// (set) Token: 0x06000156 RID: 342 RVA: 0x00007283 File Offset: 0x00005483
		public ParticleSystemMeshDistribution meshDistribution
		{
			get
			{
				return ParticleSystemRenderer.get_meshDistributionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_meshDistributionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00007299 File Offset: 0x00005499
		// (set) Token: 0x06000158 RID: 344 RVA: 0x000072AB File Offset: 0x000054AB
		public ParticleSystemSortMode sortMode
		{
			get
			{
				return ParticleSystemRenderer.get_sortModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_sortModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000072C1 File Offset: 0x000054C1
		// (set) Token: 0x0600015A RID: 346 RVA: 0x000072D3 File Offset: 0x000054D3
		public float lengthScale
		{
			get
			{
				return ParticleSystemRenderer.get_lengthScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_lengthScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600015B RID: 347 RVA: 0x000072E9 File Offset: 0x000054E9
		// (set) Token: 0x0600015C RID: 348 RVA: 0x000072FB File Offset: 0x000054FB
		public float velocityScale
		{
			get
			{
				return ParticleSystemRenderer.get_velocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_velocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00007311 File Offset: 0x00005511
		// (set) Token: 0x0600015E RID: 350 RVA: 0x00007323 File Offset: 0x00005523
		public float cameraVelocityScale
		{
			get
			{
				return ParticleSystemRenderer.get_cameraVelocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_cameraVelocityScaleDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00007339 File Offset: 0x00005539
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000734B File Offset: 0x0000554B
		public float normalDirection
		{
			get
			{
				return ParticleSystemRenderer.get_normalDirectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_normalDirectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00007361 File Offset: 0x00005561
		// (set) Token: 0x06000162 RID: 354 RVA: 0x00007373 File Offset: 0x00005573
		public float shadowBias
		{
			get
			{
				return ParticleSystemRenderer.get_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_shadowBiasDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00007389 File Offset: 0x00005589
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000739B File Offset: 0x0000559B
		public float sortingFudge
		{
			get
			{
				return ParticleSystemRenderer.get_sortingFudgeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_sortingFudgeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000073B1 File Offset: 0x000055B1
		// (set) Token: 0x06000166 RID: 358 RVA: 0x000073C3 File Offset: 0x000055C3
		public float minParticleSize
		{
			get
			{
				return ParticleSystemRenderer.get_minParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_minParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000073D9 File Offset: 0x000055D9
		// (set) Token: 0x06000168 RID: 360 RVA: 0x000073EB File Offset: 0x000055EB
		public float maxParticleSize
		{
			get
			{
				return ParticleSystemRenderer.get_maxParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_maxParticleSizeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00007404 File Offset: 0x00005604
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000741A File Offset: 0x0000561A
		public Vector3 pivot
		{
			get
			{
				Vector3 vector;
				this.get_pivot_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_pivot_Injected(ref value);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00007424 File Offset: 0x00005624
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000743A File Offset: 0x0000563A
		public Vector3 flip
		{
			get
			{
				Vector3 vector;
				this.get_flip_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_flip_Injected(ref value);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00007444 File Offset: 0x00005644
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00007456 File Offset: 0x00005656
		public SpriteMaskInteraction maskInteraction
		{
			get
			{
				return ParticleSystemRenderer.get_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_maskInteractionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000746C File Offset: 0x0000566C
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000074A1 File Offset: 0x000056A1
		public Material trailMaterial
		{
			get
			{
				IntPtr intPtr = ParticleSystemRenderer.get_trailMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				ParticleSystemRenderer.set_trailMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (set) Token: 0x06000171 RID: 369 RVA: 0x000074BC File Offset: 0x000056BC
		public Material oldTrailMaterial
		{
			set
			{
				ParticleSystemRenderer.set_oldTrailMaterialDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000172 RID: 370 RVA: 0x000074D7 File Offset: 0x000056D7
		// (set) Token: 0x06000173 RID: 371 RVA: 0x000074E9 File Offset: 0x000056E9
		public bool enableGPUInstancing
		{
			get
			{
				return ParticleSystemRenderer.get_enableGPUInstancingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_enableGPUInstancingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000174 RID: 372 RVA: 0x000074FF File Offset: 0x000056FF
		// (set) Token: 0x06000175 RID: 373 RVA: 0x00007511 File Offset: 0x00005711
		public bool allowRoll
		{
			get
			{
				return ParticleSystemRenderer.get_allowRollDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_allowRollDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000176 RID: 374 RVA: 0x00007527 File Offset: 0x00005727
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00007539 File Offset: 0x00005739
		public bool freeformStretching
		{
			get
			{
				return ParticleSystemRenderer.get_freeformStretchingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_freeformStretchingDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000754F File Offset: 0x0000574F
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00007561 File Offset: 0x00005761
		public bool rotateWithStretchDirection
		{
			get
			{
				return ParticleSystemRenderer.get_rotateWithStretchDirectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				ParticleSystemRenderer.set_rotateWithStretchDirectionDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007578 File Offset: 0x00005778
		// (set) Token: 0x0600017B RID: 379 RVA: 0x000075AD File Offset: 0x000057AD
		public Mesh mesh
		{
			get
			{
				IntPtr intPtr = ParticleSystemRenderer.get_meshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				ParticleSystemRenderer.set_meshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x000075C8 File Offset: 0x000057C8
		public void SetMeshes(Il2CppReferenceArray<Mesh> meshes, int size)
		{
			ParticleSystemRenderer.SetMeshesDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(meshes), size);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000075E7 File Offset: 0x000057E7
		public void SetMeshes(Il2CppReferenceArray<Mesh> meshes)
		{
			this.SetMeshes(meshes, meshes.Length);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000075F5 File Offset: 0x000057F5
		public int GetMeshWeightings([Out] Il2CppStructArray<float> weightings)
		{
			return ParticleSystemRenderer.GetMeshWeightingsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(weightings));
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00007610 File Offset: 0x00005810
		public void SetMeshWeightings(Il2CppStructArray<float> weightings, int size)
		{
			ParticleSystemRenderer.SetMeshWeightingsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(weightings), size);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000762F File Offset: 0x0000582F
		public void SetMeshWeightings(Il2CppStructArray<float> weightings)
		{
			this.SetMeshWeightings(weightings, weightings.Length);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000763D File Offset: 0x0000583D
		public int meshCount
		{
			get
			{
				return ParticleSystemRenderer.get_meshCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x0000764F File Offset: 0x0000584F
		public void BakeMesh(Mesh mesh, [Optional] bool useTransform)
		{
			this.BakeMesh(mesh, Camera.main, useTransform);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007660 File Offset: 0x00005860
		public void BakeMesh(Mesh mesh, Camera camera, [Optional] bool useTransform)
		{
			ParticleSystemRenderer.BakeMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), IL2CPP.Il2CppObjectBaseToPtr(camera), useTransform);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007688 File Offset: 0x00005888
		public void BakeTrailsMesh(Mesh mesh, [Optional] bool useTransform)
		{
			this.BakeTrailsMesh(mesh, Camera.main, useTransform);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00007699 File Offset: 0x00005899
		public void BakeTrailsMesh(Mesh mesh, Camera camera, [Optional] bool useTransform)
		{
			ParticleSystemRenderer.BakeTrailsMeshDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(mesh), IL2CPP.Il2CppObjectBaseToPtr(camera), useTransform);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000076C1 File Offset: 0x000058C1
		public int activeVertexStreamsCount
		{
			get
			{
				return ParticleSystemRenderer.get_activeVertexStreamsCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000076D3 File Offset: 0x000058D3
		public void SetActiveVertexStreams(List<ParticleSystemVertexStream> streams)
		{
			ParticleSystemRenderer.SetActiveVertexStreamsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(streams));
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000076EE File Offset: 0x000058EE
		public void GetActiveVertexStreams(List<ParticleSystemVertexStream> streams)
		{
			ParticleSystemRenderer.GetActiveVertexStreamsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(streams));
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00007709 File Offset: 0x00005909
		public void EnableVertexStreams(ParticleSystemVertexStreams streams)
		{
			this.Internal_SetVertexStreams(streams, true);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00007715 File Offset: 0x00005915
		public void DisableVertexStreams(ParticleSystemVertexStreams streams)
		{
			this.Internal_SetVertexStreams(streams, false);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00007724 File Offset: 0x00005924
		public bool AreVertexStreamsEnabled(ParticleSystemVertexStreams streams)
		{
			return this.Internal_GetEnabledVertexStreams(streams) == streams;
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007740 File Offset: 0x00005940
		public ParticleSystemVertexStreams GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
		{
			return this.Internal_GetEnabledVertexStreams(streams);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000310B File Offset: 0x0000130B
		public void Internal_SetVertexStreams(ParticleSystemVertexStreams streams, bool enabled)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000310B File Offset: 0x0000130B
		public ParticleSystemVertexStreams Internal_GetEnabledVertexStreams(ParticleSystemVertexStreams streams)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00007759 File Offset: 0x00005959
		public void get_pivot_Injected(out Vector3 ret)
		{
			ParticleSystemRenderer.get_pivot_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000776F File Offset: 0x0000596F
		public void set_pivot_Injected(ref Vector3 value)
		{
			ParticleSystemRenderer.set_pivot_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00007785 File Offset: 0x00005985
		public void get_flip_Injected(out Vector3 ret)
		{
			ParticleSystemRenderer.get_flip_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000779B File Offset: 0x0000599B
		public void set_flip_Injected(ref Vector3 value)
		{
			ParticleSystemRenderer.set_flip_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_GetMeshes_Public_Int32_Il2CppReferenceArray_1_Mesh_0;

		// Token: 0x04000111 RID: 273
		private static readonly ParticleSystemRenderer.get_alignmentDelegate get_alignmentDelegateField;

		// Token: 0x04000112 RID: 274
		private static readonly ParticleSystemRenderer.set_alignmentDelegate set_alignmentDelegateField;

		// Token: 0x04000113 RID: 275
		private static readonly ParticleSystemRenderer.get_renderModeDelegate get_renderModeDelegateField;

		// Token: 0x04000114 RID: 276
		private static readonly ParticleSystemRenderer.set_renderModeDelegate set_renderModeDelegateField;

		// Token: 0x04000115 RID: 277
		private static readonly ParticleSystemRenderer.get_meshDistributionDelegate get_meshDistributionDelegateField;

		// Token: 0x04000116 RID: 278
		private static readonly ParticleSystemRenderer.set_meshDistributionDelegate set_meshDistributionDelegateField;

		// Token: 0x04000117 RID: 279
		private static readonly ParticleSystemRenderer.get_sortModeDelegate get_sortModeDelegateField;

		// Token: 0x04000118 RID: 280
		private static readonly ParticleSystemRenderer.set_sortModeDelegate set_sortModeDelegateField;

		// Token: 0x04000119 RID: 281
		private static readonly ParticleSystemRenderer.get_lengthScaleDelegate get_lengthScaleDelegateField;

		// Token: 0x0400011A RID: 282
		private static readonly ParticleSystemRenderer.set_lengthScaleDelegate set_lengthScaleDelegateField;

		// Token: 0x0400011B RID: 283
		private static readonly ParticleSystemRenderer.get_velocityScaleDelegate get_velocityScaleDelegateField;

		// Token: 0x0400011C RID: 284
		private static readonly ParticleSystemRenderer.set_velocityScaleDelegate set_velocityScaleDelegateField;

		// Token: 0x0400011D RID: 285
		private static readonly ParticleSystemRenderer.get_cameraVelocityScaleDelegate get_cameraVelocityScaleDelegateField;

		// Token: 0x0400011E RID: 286
		private static readonly ParticleSystemRenderer.set_cameraVelocityScaleDelegate set_cameraVelocityScaleDelegateField;

		// Token: 0x0400011F RID: 287
		private static readonly ParticleSystemRenderer.get_normalDirectionDelegate get_normalDirectionDelegateField;

		// Token: 0x04000120 RID: 288
		private static readonly ParticleSystemRenderer.set_normalDirectionDelegate set_normalDirectionDelegateField;

		// Token: 0x04000121 RID: 289
		private static readonly ParticleSystemRenderer.get_shadowBiasDelegate get_shadowBiasDelegateField;

		// Token: 0x04000122 RID: 290
		private static readonly ParticleSystemRenderer.set_shadowBiasDelegate set_shadowBiasDelegateField;

		// Token: 0x04000123 RID: 291
		private static readonly ParticleSystemRenderer.get_sortingFudgeDelegate get_sortingFudgeDelegateField;

		// Token: 0x04000124 RID: 292
		private static readonly ParticleSystemRenderer.set_sortingFudgeDelegate set_sortingFudgeDelegateField;

		// Token: 0x04000125 RID: 293
		private static readonly ParticleSystemRenderer.get_minParticleSizeDelegate get_minParticleSizeDelegateField;

		// Token: 0x04000126 RID: 294
		private static readonly ParticleSystemRenderer.set_minParticleSizeDelegate set_minParticleSizeDelegateField;

		// Token: 0x04000127 RID: 295
		private static readonly ParticleSystemRenderer.get_maxParticleSizeDelegate get_maxParticleSizeDelegateField;

		// Token: 0x04000128 RID: 296
		private static readonly ParticleSystemRenderer.set_maxParticleSizeDelegate set_maxParticleSizeDelegateField;

		// Token: 0x04000129 RID: 297
		private static readonly ParticleSystemRenderer.get_maskInteractionDelegate get_maskInteractionDelegateField;

		// Token: 0x0400012A RID: 298
		private static readonly ParticleSystemRenderer.set_maskInteractionDelegate set_maskInteractionDelegateField;

		// Token: 0x0400012B RID: 299
		private static readonly ParticleSystemRenderer.get_trailMaterialDelegate get_trailMaterialDelegateField;

		// Token: 0x0400012C RID: 300
		private static readonly ParticleSystemRenderer.set_trailMaterialDelegate set_trailMaterialDelegateField;

		// Token: 0x0400012D RID: 301
		private static readonly ParticleSystemRenderer.set_oldTrailMaterialDelegate set_oldTrailMaterialDelegateField;

		// Token: 0x0400012E RID: 302
		private static readonly ParticleSystemRenderer.get_enableGPUInstancingDelegate get_enableGPUInstancingDelegateField;

		// Token: 0x0400012F RID: 303
		private static readonly ParticleSystemRenderer.set_enableGPUInstancingDelegate set_enableGPUInstancingDelegateField;

		// Token: 0x04000130 RID: 304
		private static readonly ParticleSystemRenderer.get_allowRollDelegate get_allowRollDelegateField;

		// Token: 0x04000131 RID: 305
		private static readonly ParticleSystemRenderer.set_allowRollDelegate set_allowRollDelegateField;

		// Token: 0x04000132 RID: 306
		private static readonly ParticleSystemRenderer.get_freeformStretchingDelegate get_freeformStretchingDelegateField;

		// Token: 0x04000133 RID: 307
		private static readonly ParticleSystemRenderer.set_freeformStretchingDelegate set_freeformStretchingDelegateField;

		// Token: 0x04000134 RID: 308
		private static readonly ParticleSystemRenderer.get_rotateWithStretchDirectionDelegate get_rotateWithStretchDirectionDelegateField;

		// Token: 0x04000135 RID: 309
		private static readonly ParticleSystemRenderer.set_rotateWithStretchDirectionDelegate set_rotateWithStretchDirectionDelegateField;

		// Token: 0x04000136 RID: 310
		private static readonly ParticleSystemRenderer.get_meshDelegate get_meshDelegateField;

		// Token: 0x04000137 RID: 311
		private static readonly ParticleSystemRenderer.set_meshDelegate set_meshDelegateField;

		// Token: 0x04000138 RID: 312
		private static readonly ParticleSystemRenderer.SetMeshesDelegate SetMeshesDelegateField;

		// Token: 0x04000139 RID: 313
		private static readonly ParticleSystemRenderer.GetMeshWeightingsDelegate GetMeshWeightingsDelegateField;

		// Token: 0x0400013A RID: 314
		private static readonly ParticleSystemRenderer.SetMeshWeightingsDelegate SetMeshWeightingsDelegateField;

		// Token: 0x0400013B RID: 315
		private static readonly ParticleSystemRenderer.get_meshCountDelegate get_meshCountDelegateField;

		// Token: 0x0400013C RID: 316
		private static readonly ParticleSystemRenderer.BakeMeshDelegate BakeMeshDelegateField;

		// Token: 0x0400013D RID: 317
		private static readonly ParticleSystemRenderer.BakeTrailsMeshDelegate BakeTrailsMeshDelegateField;

		// Token: 0x0400013E RID: 318
		private static readonly ParticleSystemRenderer.get_activeVertexStreamsCountDelegate get_activeVertexStreamsCountDelegateField;

		// Token: 0x0400013F RID: 319
		private static readonly ParticleSystemRenderer.SetActiveVertexStreamsDelegate SetActiveVertexStreamsDelegateField;

		// Token: 0x04000140 RID: 320
		private static readonly ParticleSystemRenderer.GetActiveVertexStreamsDelegate GetActiveVertexStreamsDelegateField;

		// Token: 0x04000141 RID: 321
		private static readonly ParticleSystemRenderer.get_pivot_InjectedDelegate get_pivot_InjectedDelegateField;

		// Token: 0x04000142 RID: 322
		private static readonly ParticleSystemRenderer.set_pivot_InjectedDelegate set_pivot_InjectedDelegateField;

		// Token: 0x04000143 RID: 323
		private static readonly ParticleSystemRenderer.get_flip_InjectedDelegate get_flip_InjectedDelegateField;

		// Token: 0x04000144 RID: 324
		private static readonly ParticleSystemRenderer.set_flip_InjectedDelegate set_flip_InjectedDelegateField;

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x06000194 RID: 404
		private delegate ParticleSystemRenderSpace get_alignmentDelegate(IntPtr @this);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x06000196 RID: 406
		private delegate void set_alignmentDelegate(IntPtr @this, ParticleSystemRenderSpace value);

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000198 RID: 408
		private delegate ParticleSystemRenderMode get_renderModeDelegate(IntPtr @this);

		// Token: 0x0200003F RID: 63
		// (Invoke) Token: 0x0600019A RID: 410
		private delegate void set_renderModeDelegate(IntPtr @this, ParticleSystemRenderMode value);

		// Token: 0x02000040 RID: 64
		// (Invoke) Token: 0x0600019C RID: 412
		private delegate ParticleSystemMeshDistribution get_meshDistributionDelegate(IntPtr @this);

		// Token: 0x02000041 RID: 65
		// (Invoke) Token: 0x0600019E RID: 414
		private delegate void set_meshDistributionDelegate(IntPtr @this, ParticleSystemMeshDistribution value);

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x060001A0 RID: 416
		private delegate ParticleSystemSortMode get_sortModeDelegate(IntPtr @this);

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x060001A2 RID: 418
		private delegate void set_sortModeDelegate(IntPtr @this, ParticleSystemSortMode value);

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x060001A4 RID: 420
		private delegate float get_lengthScaleDelegate(IntPtr @this);

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x060001A6 RID: 422
		private delegate void set_lengthScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x060001A8 RID: 424
		private delegate float get_velocityScaleDelegate(IntPtr @this);

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x060001AA RID: 426
		private delegate void set_velocityScaleDelegate(IntPtr @this, float value);

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x060001AC RID: 428
		private delegate float get_cameraVelocityScaleDelegate(IntPtr @this);

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x060001AE RID: 430
		private delegate void set_cameraVelocityScaleDelegate(IntPtr @this, float value);

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x060001B0 RID: 432
		private delegate float get_normalDirectionDelegate(IntPtr @this);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x060001B2 RID: 434
		private delegate void set_normalDirectionDelegate(IntPtr @this, float value);

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x060001B4 RID: 436
		private delegate float get_shadowBiasDelegate(IntPtr @this);

		// Token: 0x0200004D RID: 77
		// (Invoke) Token: 0x060001B6 RID: 438
		private delegate void set_shadowBiasDelegate(IntPtr @this, float value);

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x060001B8 RID: 440
		private delegate float get_sortingFudgeDelegate(IntPtr @this);

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x060001BA RID: 442
		private delegate void set_sortingFudgeDelegate(IntPtr @this, float value);

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x060001BC RID: 444
		private delegate float get_minParticleSizeDelegate(IntPtr @this);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x060001BE RID: 446
		private delegate void set_minParticleSizeDelegate(IntPtr @this, float value);

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x060001C0 RID: 448
		private delegate float get_maxParticleSizeDelegate(IntPtr @this);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x060001C2 RID: 450
		private delegate void set_maxParticleSizeDelegate(IntPtr @this, float value);

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x060001C4 RID: 452
		private delegate SpriteMaskInteraction get_maskInteractionDelegate(IntPtr @this);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x060001C6 RID: 454
		private delegate void set_maskInteractionDelegate(IntPtr @this, SpriteMaskInteraction value);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x060001C8 RID: 456
		private delegate IntPtr get_trailMaterialDelegate(IntPtr @this);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x060001CA RID: 458
		private delegate void set_trailMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x060001CC RID: 460
		private delegate void set_oldTrailMaterialDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x060001CE RID: 462
		private delegate bool get_enableGPUInstancingDelegate(IntPtr @this);

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x060001D0 RID: 464
		private delegate void set_enableGPUInstancingDelegate(IntPtr @this, bool value);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x060001D2 RID: 466
		private delegate bool get_allowRollDelegate(IntPtr @this);

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x060001D4 RID: 468
		private delegate void set_allowRollDelegate(IntPtr @this, bool value);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x060001D6 RID: 470
		private delegate bool get_freeformStretchingDelegate(IntPtr @this);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x060001D8 RID: 472
		private delegate void set_freeformStretchingDelegate(IntPtr @this, bool value);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x060001DA RID: 474
		private delegate bool get_rotateWithStretchDirectionDelegate(IntPtr @this);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x060001DC RID: 476
		private delegate void set_rotateWithStretchDirectionDelegate(IntPtr @this, bool value);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x060001DE RID: 478
		private delegate IntPtr get_meshDelegate(IntPtr @this);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x060001E0 RID: 480
		private delegate void set_meshDelegate(IntPtr @this, IntPtr value);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x060001E2 RID: 482
		private delegate void SetMeshesDelegate(IntPtr @this, IntPtr meshes, int size);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x060001E4 RID: 484
		private delegate int GetMeshWeightingsDelegate(IntPtr @this, [Out] IntPtr weightings);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x060001E6 RID: 486
		private delegate void SetMeshWeightingsDelegate(IntPtr @this, IntPtr weightings, int size);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x060001E8 RID: 488
		private delegate int get_meshCountDelegate(IntPtr @this);

		// Token: 0x02000067 RID: 103
		// (Invoke) Token: 0x060001EA RID: 490
		private delegate void BakeMeshDelegate(IntPtr @this, IntPtr mesh, IntPtr camera, bool useTransform);

		// Token: 0x02000068 RID: 104
		// (Invoke) Token: 0x060001EC RID: 492
		private delegate void BakeTrailsMeshDelegate(IntPtr @this, IntPtr mesh, IntPtr camera, bool useTransform);

		// Token: 0x02000069 RID: 105
		// (Invoke) Token: 0x060001EE RID: 494
		private delegate int get_activeVertexStreamsCountDelegate(IntPtr @this);

		// Token: 0x0200006A RID: 106
		// (Invoke) Token: 0x060001F0 RID: 496
		private delegate void SetActiveVertexStreamsDelegate(IntPtr @this, IntPtr streams);

		// Token: 0x0200006B RID: 107
		// (Invoke) Token: 0x060001F2 RID: 498
		private delegate void GetActiveVertexStreamsDelegate(IntPtr @this, IntPtr streams);

		// Token: 0x0200006C RID: 108
		// (Invoke) Token: 0x060001F4 RID: 500
		private delegate void get_pivot_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006D RID: 109
		// (Invoke) Token: 0x060001F6 RID: 502
		private delegate void set_pivot_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x0200006E RID: 110
		// (Invoke) Token: 0x060001F8 RID: 504
		private delegate void get_flip_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x0200006F RID: 111
		// (Invoke) Token: 0x060001FA RID: 506
		private delegate void set_flip_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
