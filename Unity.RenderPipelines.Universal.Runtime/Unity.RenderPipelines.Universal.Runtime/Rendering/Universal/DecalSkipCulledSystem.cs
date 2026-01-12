using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000C8 RID: 200
	public class DecalSkipCulledSystem : Object
	{
		// Token: 0x06000BC8 RID: 3016 RVA: 0x00036AB4 File Offset: 0x00034CB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730341, RefRangeEnd = 730342, XrefRangeStart = 730331, XrefRangeEnd = 730341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecalSkipCulledSystem(DecalEntityManager entityManager)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entityManager);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSkipCulledSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x00036B18 File Offset: 0x00034D18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 730357, RefRangeEnd = 730358, XrefRangeStart = 730342, XrefRangeEnd = 730357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSkipCulledSystem.NativeMethodInfoPtr_Execute_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00036B74 File Offset: 0x00034D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 730358, XrefRangeEnd = 730362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Execute(DecalCulledChunk culledChunk, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culledChunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSkipCulledSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalCulledChunk_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00036BE0 File Offset: 0x00034DE0
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong GetSceneCullingMaskFromCamera(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecalSkipCulledSystem.NativeMethodInfoPtr_GetSceneCullingMaskFromCamera_Internal_Static_UInt64_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00036C38 File Offset: 0x00034E38
		// Note: this type is marked as 'beforefieldinit'.
		static DecalSkipCulledSystem()
		{
			Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "DecalSkipCulledSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr);
			DecalSkipCulledSystem.NativeFieldInfoPtr_m_EntityManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, "m_EntityManager");
			DecalSkipCulledSystem.NativeFieldInfoPtr_m_Sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, "m_Sampler");
			DecalSkipCulledSystem.NativeFieldInfoPtr_m_Camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, "m_Camera");
			DecalSkipCulledSystem.NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, 100664496);
			DecalSkipCulledSystem.NativeMethodInfoPtr_Execute_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, 100664497);
			DecalSkipCulledSystem.NativeMethodInfoPtr_Execute_Private_Void_DecalCulledChunk_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, 100664498);
			DecalSkipCulledSystem.NativeMethodInfoPtr_GetSceneCullingMaskFromCamera_Internal_Static_UInt64_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecalSkipCulledSystem>.NativeClassPtr, 100664499);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public DecalSkipCulledSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x00036CF4 File Offset: 0x00034EF4
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x00036D28 File Offset: 0x00034F28
		public unsafe DecalEntityManager m_EntityManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_EntityManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecalEntityManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_EntityManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x00036D50 File Offset: 0x00034F50
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x00036D84 File Offset: 0x00034F84
		public unsafe ProfilingSampler m_Sampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_Sampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_Sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x00036DAC File Offset: 0x00034FAC
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x00036DE0 File Offset: 0x00034FE0
		public unsafe Camera m_Camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_Camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecalSkipCulledSystem.NativeFieldInfoPtr_m_Camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeFieldInfoPtr_m_EntityManager;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeFieldInfoPtr_m_Sampler;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeFieldInfoPtr_m_Camera;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DecalEntityManager_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Public_Void_Camera_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_Execute_Private_Void_DecalCulledChunk_Int32_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_GetSceneCullingMaskFromCamera_Internal_Static_UInt64_Camera_0;
	}
}
