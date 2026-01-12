using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000C5 RID: 197
	public class DecalEntityManager : Object
	{
		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x00035BA0 File Offset: 0x00033DA0
		public unsafe Material errorMaterial
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 729881, RefRangeEnd = 729884, XrefRangeStart = 729869, XrefRangeEnd = 729881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_get_errorMaterial_Public_get_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Material>(intPtr3) : null;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x00035BF8 File Offset: 0x00033DF8
		public unsafe Mesh decalProjectorMesh
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 729893, RefRangeEnd = 729897, XrefRangeStart = 729884, XrefRangeEnd = 729893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_get_decalProjectorMesh_Public_get_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00035C50 File Offset: 0x00033E50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 729972, RefRangeEnd = 729973, XrefRangeStart = 729897, XrefRangeEnd = 729972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntityManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x00035C9C File Offset: 0x00033E9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 729975, RefRangeEnd = 729979, XrefRangeStart = 729973, XrefRangeEnd = 729975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid(DecalEntity decalEntity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00035D00 File Offset: 0x00033F00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 730021, RefRangeEnd = 730024, XrefRangeStart = 729979, XrefRangeEnd = 730021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalEntity CreateDecalEntity(DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x00035D68 File Offset: 0x00033F68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730042, RefRangeEnd = 730043, XrefRangeStart = 730024, XrefRangeEnd = 730042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CreateChunkIndex(Material material)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(material);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_CreateChunkIndex_Private_Int32_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x00035DD0 File Offset: 0x00033FD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 730071, RefRangeEnd = 730073, XrefRangeStart = 730043, XrefRangeEnd = 730071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDecalEntityData(DecalEntity decalEntity, DecalProjector decalProjector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decalProjector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_UpdateDecalEntityData_Public_Void_DecalEntity_DecalProjector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00035E3C File Offset: 0x0003403C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 730089, RefRangeEnd = 730091, XrefRangeStart = 730073, XrefRangeEnd = 730089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyDecalEntity(DecalEntity decalEntity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref decalEntity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x00035E90 File Offset: 0x00034090
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730208, RefRangeEnd = 730209, XrefRangeStart = 730091, XrefRangeEnd = 730208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00035ED4 File Offset: 0x000340D4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 730328, RefRangeEnd = 730331, XrefRangeStart = 730209, XrefRangeEnd = 730328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00035F18 File Offset: 0x00034118
		// Note: this type is marked as 'beforefieldinit'.
		static DecalEntityManager()
		{
			Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalEntityManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr);
			DecalEntityManager.NativeFieldInfoPtr_entityChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "entityChunks");
			DecalEntityManager.NativeFieldInfoPtr_cachedChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "cachedChunks");
			DecalEntityManager.NativeFieldInfoPtr_culledChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "culledChunks");
			DecalEntityManager.NativeFieldInfoPtr_drawCallChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "drawCallChunks");
			DecalEntityManager.NativeFieldInfoPtr_chunkCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "chunkCount");
			DecalEntityManager.NativeFieldInfoPtr_m_AddDecalSampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_AddDecalSampler");
			DecalEntityManager.NativeFieldInfoPtr_m_ResizeChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_ResizeChunks");
			DecalEntityManager.NativeFieldInfoPtr_m_SortChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_SortChunks");
			DecalEntityManager.NativeFieldInfoPtr_m_DecalEntityIndexer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_DecalEntityIndexer");
			DecalEntityManager.NativeFieldInfoPtr_m_MaterialToChunkIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_MaterialToChunkIndex");
			DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_CombinedChunks");
			DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunkRemmap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_CombinedChunkRemmap");
			DecalEntityManager.NativeFieldInfoPtr_m_ErrorMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_ErrorMaterial");
			DecalEntityManager.NativeFieldInfoPtr_m_DecalProjectorMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "m_DecalProjectorMesh");
			DecalEntityManager.NativeMethodInfoPtr_get_errorMaterial_Public_get_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664483);
			DecalEntityManager.NativeMethodInfoPtr_get_decalProjectorMesh_Public_get_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664484);
			DecalEntityManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664485);
			DecalEntityManager.NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664486);
			DecalEntityManager.NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664487);
			DecalEntityManager.NativeMethodInfoPtr_CreateChunkIndex_Private_Int32_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664488);
			DecalEntityManager.NativeMethodInfoPtr_UpdateDecalEntityData_Public_Void_DecalEntity_DecalProjector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664489);
			DecalEntityManager.NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664490);
			DecalEntityManager.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664491);
			DecalEntityManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, 100664492);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalEntityManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x00036128 File Offset: 0x00034328
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x0003615C File Offset: 0x0003435C
		public unsafe List<DecalEntityChunk> entityChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_entityChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalEntityChunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_entityChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00036184 File Offset: 0x00034384
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x000361B8 File Offset: 0x000343B8
		public unsafe List<DecalCachedChunk> cachedChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_cachedChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalCachedChunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_cachedChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x000361E0 File Offset: 0x000343E0
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x00036214 File Offset: 0x00034414
		public unsafe List<DecalCulledChunk> culledChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_culledChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalCulledChunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_culledChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x0003623C File Offset: 0x0003443C
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00036270 File Offset: 0x00034470
		public unsafe List<DecalDrawCallChunk> drawCallChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_drawCallChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalDrawCallChunk>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_drawCallChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00036298 File Offset: 0x00034498
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x000362C0 File Offset: 0x000344C0
		public unsafe int chunkCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_chunkCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_chunkCount)) = value;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000362E4 File Offset: 0x000344E4
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x00036318 File Offset: 0x00034518
		public unsafe ProfilingSampler m_AddDecalSampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_AddDecalSampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_AddDecalSampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00036340 File Offset: 0x00034540
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x00036374 File Offset: 0x00034574
		public unsafe ProfilingSampler m_ResizeChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_ResizeChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_ResizeChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x0003639C File Offset: 0x0003459C
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x000363D0 File Offset: 0x000345D0
		public unsafe ProfilingSampler m_SortChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_SortChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_SortChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x000363F8 File Offset: 0x000345F8
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0003642C File Offset: 0x0003462C
		public unsafe DecalEntityIndexer m_DecalEntityIndexer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_DecalEntityIndexer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityIndexer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_DecalEntityIndexer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00036454 File Offset: 0x00034654
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x00036488 File Offset: 0x00034688
		public unsafe Dictionary<Material, int> m_MaterialToChunkIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_MaterialToChunkIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Material, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_MaterialToChunkIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x000364B0 File Offset: 0x000346B0
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x000364E4 File Offset: 0x000346E4
		public unsafe List<DecalEntityManager.CombinedChunks> m_CombinedChunks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DecalEntityManager.CombinedChunks>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0003650C File Offset: 0x0003470C
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00036540 File Offset: 0x00034740
		public unsafe List<int> m_CombinedChunkRemmap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunkRemmap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_CombinedChunkRemmap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00036568 File Offset: 0x00034768
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x0003659C File Offset: 0x0003479C
		public unsafe Material m_ErrorMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_ErrorMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_ErrorMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000365C4 File Offset: 0x000347C4
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x000365F8 File Offset: 0x000347F8
		public unsafe Mesh m_DecalProjectorMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_DecalProjectorMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.NativeFieldInfoPtr_m_DecalProjectorMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeFieldInfoPtr_entityChunks;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeFieldInfoPtr_cachedChunks;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeFieldInfoPtr_culledChunks;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeFieldInfoPtr_drawCallChunks;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeFieldInfoPtr_chunkCount;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeFieldInfoPtr_m_AddDecalSampler;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeFieldInfoPtr_m_ResizeChunks;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeFieldInfoPtr_m_SortChunks;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalEntityIndexer;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeFieldInfoPtr_m_MaterialToChunkIndex;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeFieldInfoPtr_m_CombinedChunks;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr_m_CombinedChunkRemmap;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_m_ErrorMaterial;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr_m_DecalProjectorMesh;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeMethodInfoPtr_get_errorMaterial_Public_get_Material_0;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeMethodInfoPtr_get_decalProjectorMesh_Public_get_Mesh_0;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_DecalEntity_0;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeMethodInfoPtr_CreateDecalEntity_Public_DecalEntity_DecalProjector_0;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeMethodInfoPtr_CreateChunkIndex_Private_Int32_Material_0;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDecalEntityData_Public_Void_DecalEntity_DecalProjector_0;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeMethodInfoPtr_DestroyDecalEntity_Public_Void_DecalEntity_0;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x020000C6 RID: 198
		public sealed class CombinedChunks : ValueType
		{
			// Token: 0x06000BB1 RID: 2993 RVA: 0x00036620 File Offset: 0x00034820
			// Note: this type is marked as 'beforefieldinit'.
			static CombinedChunks()
			{
				Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "CombinedChunks");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr);
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_entityChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "entityChunk");
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_cachedChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "cachedChunk");
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_culledChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "culledChunk");
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_drawCallChunk = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "drawCallChunk");
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_previousChunkIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "previousChunkIndex");
				DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_valid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr, "valid");
			}

			// Token: 0x06000BB2 RID: 2994 RVA: 0x0001105C File Offset: 0x0000F25C
			public CombinedChunks(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000BB3 RID: 2995 RVA: 0x000366C3 File Offset: 0x000348C3
			public CombinedChunks()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalEntityManager.CombinedChunks>.NativeClassPtr))
			{
			}

			// Token: 0x1700041D RID: 1053
			// (get) Token: 0x06000BB4 RID: 2996 RVA: 0x000366D8 File Offset: 0x000348D8
			// (set) Token: 0x06000BB5 RID: 2997 RVA: 0x0003670C File Offset: 0x0003490C
			public unsafe DecalEntityChunk entityChunk
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_entityChunk);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityChunk>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_entityChunk), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700041E RID: 1054
			// (get) Token: 0x06000BB6 RID: 2998 RVA: 0x00036734 File Offset: 0x00034934
			// (set) Token: 0x06000BB7 RID: 2999 RVA: 0x00036768 File Offset: 0x00034968
			public unsafe DecalCachedChunk cachedChunk
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_cachedChunk);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalCachedChunk>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_cachedChunk), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700041F RID: 1055
			// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x00036790 File Offset: 0x00034990
			// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000367C4 File Offset: 0x000349C4
			public unsafe DecalCulledChunk culledChunk
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_culledChunk);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalCulledChunk>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_culledChunk), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000420 RID: 1056
			// (get) Token: 0x06000BBA RID: 3002 RVA: 0x000367EC File Offset: 0x000349EC
			// (set) Token: 0x06000BBB RID: 3003 RVA: 0x00036820 File Offset: 0x00034A20
			public unsafe DecalDrawCallChunk drawCallChunk
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_drawCallChunk);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalDrawCallChunk>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_drawCallChunk), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000421 RID: 1057
			// (get) Token: 0x06000BBC RID: 3004 RVA: 0x00036848 File Offset: 0x00034A48
			// (set) Token: 0x06000BBD RID: 3005 RVA: 0x00036870 File Offset: 0x00034A70
			public unsafe int previousChunkIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_previousChunkIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_previousChunkIndex)) = value;
				}
			}

			// Token: 0x17000422 RID: 1058
			// (get) Token: 0x06000BBE RID: 3006 RVA: 0x00036894 File Offset: 0x00034A94
			// (set) Token: 0x06000BBF RID: 3007 RVA: 0x000368BC File Offset: 0x00034ABC
			public unsafe bool valid
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_valid);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalEntityManager.CombinedChunks.NativeFieldInfoPtr_valid)) = value;
				}
			}

			// Token: 0x0400089A RID: 2202
			private static readonly IntPtr NativeFieldInfoPtr_entityChunk;

			// Token: 0x0400089B RID: 2203
			private static readonly IntPtr NativeFieldInfoPtr_cachedChunk;

			// Token: 0x0400089C RID: 2204
			private static readonly IntPtr NativeFieldInfoPtr_culledChunk;

			// Token: 0x0400089D RID: 2205
			private static readonly IntPtr NativeFieldInfoPtr_drawCallChunk;

			// Token: 0x0400089E RID: 2206
			private static readonly IntPtr NativeFieldInfoPtr_previousChunkIndex;

			// Token: 0x0400089F RID: 2207
			private static readonly IntPtr NativeFieldInfoPtr_valid;
		}

		// Token: 0x020000C7 RID: 199
		[ObfuscatedName("UnityEngine.Rendering.Universal.DecalEntityManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique : Object
		{
			// Token: 0x06000BC0 RID: 3008 RVA: 0x000368E0 File Offset: 0x00034AE0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000BC1 RID: 3009 RVA: 0x0003692C File Offset: 0x00034B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 729868, XrefRangeEnd = 729869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Update_b__25_0(DecalEntityManager.CombinedChunks a, DecalEntityManager.CombinedChunks b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeMethodInfoPtr__Update_b__25_0_Internal_Int32_CombinedChunks_CombinedChunks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000BC2 RID: 3010 RVA: 0x000369B8 File Offset: 0x00034BB8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique()
			{
				Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecalEntityManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr);
				DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr, "<>9");
				DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr, "<>9__25_0");
				DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr, 100664494);
				DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeMethodInfoPtr__Update_b__25_0_Internal_Int32_CombinedChunks_CombinedChunks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>.NativeClassPtr, 100664495);
			}

			// Token: 0x06000BC3 RID: 3011 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000423 RID: 1059
			// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x00036A34 File Offset: 0x00034C34
			// (set) Token: 0x06000BC5 RID: 3013 RVA: 0x00036A5F File Offset: 0x00034C5F
			public unsafe static DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000424 RID: 1060
			// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00036A74 File Offset: 0x00034C74
			// (set) Token: 0x06000BC7 RID: 3015 RVA: 0x00036A9F File Offset: 0x00034C9F
			public unsafe static Comparison<DecalEntityManager.CombinedChunks> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<DecalEntityManager.CombinedChunks>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecalEntityManager.ObjectCompilerGeneratedNPrivateSealedObCo1CoUnique.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008A0 RID: 2208
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040008A1 RID: 2209
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x040008A2 RID: 2210
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040008A3 RID: 2211
			private static readonly IntPtr NativeMethodInfoPtr__Update_b__25_0_Internal_Int32_CombinedChunks_CombinedChunks_0;
		}
	}
}
