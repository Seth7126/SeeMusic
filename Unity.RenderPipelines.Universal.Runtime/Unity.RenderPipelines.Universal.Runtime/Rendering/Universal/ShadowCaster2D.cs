using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200004D RID: 77
	public class ShadowCaster2D : ShadowCasterGroup2D
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00019AE0 File Offset: 0x00017CE0
		public unsafe Mesh mesh
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_mesh_Public_get_Mesh_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr3) : null;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00019B38 File Offset: 0x00017D38
		public unsafe Il2CppStructArray<Vector3> shapePath
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_shapePath_Public_get_Il2CppStructArray_1_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00019B90 File Offset: 0x00017D90
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x00019BE0 File Offset: 0x00017DE0
		public unsafe int shapePathHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_shapePathHash_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_set_shapePathHash_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00019C34 File Offset: 0x00017E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725117, XrefRangeEnd = 725129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CacheValues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ShadowCaster2D.NativeMethodInfoPtr_CacheValues_Internal_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x00019CD8 File Offset: 0x00017ED8
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x00019C84 File Offset: 0x00017E84
		public unsafe bool useRendererSilhouette
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 725129, RefRangeEnd = 725130, XrefRangeStart = 725129, XrefRangeEnd = 725129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_useRendererSilhouette_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_set_useRendererSilhouette_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x00019D7C File Offset: 0x00017F7C
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x00019D28 File Offset: 0x00017F28
		public unsafe bool selfShadows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_selfShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_set_selfShadows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00019E20 File Offset: 0x00018020
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x00019DCC File Offset: 0x00017FCC
		public unsafe bool castsShadows
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_get_castsShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_set_castsShadows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x00019E70 File Offset: 0x00018070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725130, XrefRangeEnd = 725136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> SetDefaultSortingLayers()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_SetDefaultSortingLayers_Private_Static_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x00019EB8 File Offset: 0x000180B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 725136, RefRangeEnd = 725140, XrefRangeStart = 725136, XrefRangeEnd = 725136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLit(Light2D light)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(light);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_IsLit_Internal_Boolean_Light2D_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x00019F20 File Offset: 0x00018120
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 725143, RefRangeEnd = 725147, XrefRangeStart = 725140, XrefRangeEnd = 725143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsShadowedLayer(int layer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_IsShadowedLayer_Internal_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x00019F84 File Offset: 0x00018184
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725147, XrefRangeEnd = 725204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00019FC8 File Offset: 0x000181C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725204, XrefRangeEnd = 725218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001A00C File Offset: 0x0001820C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725218, XrefRangeEnd = 725219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001A050 File Offset: 0x00018250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725219, XrefRangeEnd = 725242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001A094 File Offset: 0x00018294
		[CallerCount(0)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001A0D8 File Offset: 0x000182D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725242, XrefRangeEnd = 725243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001A11C File Offset: 0x0001831C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 725255, RefRangeEnd = 725256, XrefRangeStart = 725243, XrefRangeEnd = 725255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateBoundingSphere()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr_UpdateBoundingSphere_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001A160 File Offset: 0x00018360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 725256, XrefRangeEnd = 725257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowCaster2D()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowCaster2D.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001A1AC File Offset: 0x000183AC
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowCaster2D()
		{
			Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowCaster2D");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr);
			ShadowCaster2D.NativeFieldInfoPtr_k_CurrentComponentVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "k_CurrentComponentVersion");
			ShadowCaster2D.NativeFieldInfoPtr_m_ComponentVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_ComponentVersion");
			ShadowCaster2D.NativeFieldInfoPtr_m_HasRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_HasRenderer");
			ShadowCaster2D.NativeFieldInfoPtr_m_UseRendererSilhouette = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_UseRendererSilhouette");
			ShadowCaster2D.NativeFieldInfoPtr_m_CastsShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CastsShadows");
			ShadowCaster2D.NativeFieldInfoPtr_m_SelfShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_SelfShadows");
			ShadowCaster2D.NativeFieldInfoPtr_m_ApplyToSortingLayers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_ApplyToSortingLayers");
			ShadowCaster2D.NativeFieldInfoPtr_m_ShapePath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_ShapePath");
			ShadowCaster2D.NativeFieldInfoPtr_m_ShapePathHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_ShapePathHash");
			ShadowCaster2D.NativeFieldInfoPtr_m_Mesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_Mesh");
			ShadowCaster2D.NativeFieldInfoPtr_m_InstanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_InstanceId");
			ShadowCaster2D.NativeFieldInfoPtr_m_ShadowCasterGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_ShadowCasterGroup");
			ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowCasterGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_PreviousShadowCasterGroup");
			ShadowCaster2D.NativeFieldInfoPtr_m_LocalBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_LocalBounds");
			ShadowCaster2D.NativeFieldInfoPtr_m_BoundingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_BoundingSphere");
			ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_PreviousShadowGroup");
			ShadowCaster2D.NativeFieldInfoPtr_m_PreviousCastsShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_PreviousCastsShadows");
			ShadowCaster2D.NativeFieldInfoPtr_m_PreviousPathHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_PreviousPathHash");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedPosition");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedLossyScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedLossyScale");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedRotation");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedShadowMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedShadowMatrix");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedInverseShadowMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedInverseShadowMatrix");
			ShadowCaster2D.NativeFieldInfoPtr_m_CachedLocalToWorldMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, "m_CachedLocalToWorldMatrix");
			ShadowCaster2D.NativeMethodInfoPtr_get_mesh_Public_get_Mesh_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663838);
			ShadowCaster2D.NativeMethodInfoPtr_get_shapePath_Public_get_Il2CppStructArray_1_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663839);
			ShadowCaster2D.NativeMethodInfoPtr_get_shapePathHash_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663840);
			ShadowCaster2D.NativeMethodInfoPtr_set_shapePathHash_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663841);
			ShadowCaster2D.NativeMethodInfoPtr_CacheValues_Internal_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663842);
			ShadowCaster2D.NativeMethodInfoPtr_set_useRendererSilhouette_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663843);
			ShadowCaster2D.NativeMethodInfoPtr_get_useRendererSilhouette_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663844);
			ShadowCaster2D.NativeMethodInfoPtr_set_selfShadows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663845);
			ShadowCaster2D.NativeMethodInfoPtr_get_selfShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663846);
			ShadowCaster2D.NativeMethodInfoPtr_set_castsShadows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663847);
			ShadowCaster2D.NativeMethodInfoPtr_get_castsShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663848);
			ShadowCaster2D.NativeMethodInfoPtr_SetDefaultSortingLayers_Private_Static_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663849);
			ShadowCaster2D.NativeMethodInfoPtr_IsLit_Internal_Boolean_Light2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663850);
			ShadowCaster2D.NativeMethodInfoPtr_IsShadowedLayer_Internal_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663851);
			ShadowCaster2D.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663852);
			ShadowCaster2D.NativeMethodInfoPtr_OnEnable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663853);
			ShadowCaster2D.NativeMethodInfoPtr_OnDisable_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663854);
			ShadowCaster2D.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663855);
			ShadowCaster2D.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663856);
			ShadowCaster2D.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663857);
			ShadowCaster2D.NativeMethodInfoPtr_UpdateBoundingSphere_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663858);
			ShadowCaster2D.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowCaster2D>.NativeClassPtr, 100663859);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00019AD4 File Offset: 0x00017CD4
		public ShadowCaster2D(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001A574 File Offset: 0x00018774
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001A592 File Offset: 0x00018792
		public unsafe static ShadowCaster2D.ComponentVersions k_CurrentComponentVersion
		{
			get
			{
				ShadowCaster2D.ComponentVersions componentVersions;
				IL2CPP.il2cpp_field_static_get_value(ShadowCaster2D.NativeFieldInfoPtr_k_CurrentComponentVersion, (void*)(&componentVersions));
				return componentVersions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowCaster2D.NativeFieldInfoPtr_k_CurrentComponentVersion, (void*)(&value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001A5A4 File Offset: 0x000187A4
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001A5CC File Offset: 0x000187CC
		public unsafe ShadowCaster2D.ComponentVersions m_ComponentVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ComponentVersion);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ComponentVersion)) = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001A5F0 File Offset: 0x000187F0
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001A618 File Offset: 0x00018818
		public unsafe bool m_HasRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_HasRenderer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_HasRenderer)) = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001A63C File Offset: 0x0001883C
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001A664 File Offset: 0x00018864
		public unsafe bool m_UseRendererSilhouette
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_UseRendererSilhouette);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_UseRendererSilhouette)) = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001A688 File Offset: 0x00018888
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0001A6B0 File Offset: 0x000188B0
		public unsafe bool m_CastsShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CastsShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CastsShadows)) = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0001A6D4 File Offset: 0x000188D4
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0001A6FC File Offset: 0x000188FC
		public unsafe bool m_SelfShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_SelfShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_SelfShadows)) = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0001A720 File Offset: 0x00018920
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0001A754 File Offset: 0x00018954
		public unsafe Il2CppStructArray<int> m_ApplyToSortingLayers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ApplyToSortingLayers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ApplyToSortingLayers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0001A77C File Offset: 0x0001897C
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0001A7B0 File Offset: 0x000189B0
		public unsafe Il2CppStructArray<Vector3> m_ShapePath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShapePath);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShapePath), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001A7D8 File Offset: 0x000189D8
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0001A800 File Offset: 0x00018A00
		public unsafe int m_ShapePathHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShapePathHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShapePathHash)) = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001A824 File Offset: 0x00018A24
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0001A858 File Offset: 0x00018A58
		public unsafe Mesh m_Mesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_Mesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_Mesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001A880 File Offset: 0x00018A80
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0001A8A8 File Offset: 0x00018AA8
		public unsafe int m_InstanceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_InstanceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_InstanceId)) = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001A8CC File Offset: 0x00018ACC
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0001A900 File Offset: 0x00018B00
		public unsafe ShadowCasterGroup2D m_ShadowCasterGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShadowCasterGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShadowCasterGroup2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_ShadowCasterGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001A928 File Offset: 0x00018B28
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0001A95C File Offset: 0x00018B5C
		public unsafe ShadowCasterGroup2D m_PreviousShadowCasterGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowCasterGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShadowCasterGroup2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowCasterGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001A984 File Offset: 0x00018B84
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x0001A9AC File Offset: 0x00018BAC
		public unsafe Bounds m_LocalBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_LocalBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_LocalBounds)) = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x0001A9D0 File Offset: 0x00018BD0
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x0001A9F8 File Offset: 0x00018BF8
		public unsafe BoundingSphere m_BoundingSphere
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_BoundingSphere);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_BoundingSphere)) = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000535 RID: 1333 RVA: 0x0001AA1C File Offset: 0x00018C1C
		// (set) Token: 0x06000536 RID: 1334 RVA: 0x0001AA44 File Offset: 0x00018C44
		public unsafe int m_PreviousShadowGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousShadowGroup)) = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0001AA68 File Offset: 0x00018C68
		// (set) Token: 0x06000538 RID: 1336 RVA: 0x0001AA90 File Offset: 0x00018C90
		public unsafe bool m_PreviousCastsShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousCastsShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousCastsShadows)) = value;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001AAB4 File Offset: 0x00018CB4
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0001AADC File Offset: 0x00018CDC
		public unsafe int m_PreviousPathHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousPathHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_PreviousPathHash)) = value;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0001AB00 File Offset: 0x00018D00
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0001AB28 File Offset: 0x00018D28
		public unsafe Vector3 m_CachedPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedPosition)) = value;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001AB4C File Offset: 0x00018D4C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0001AB74 File Offset: 0x00018D74
		public unsafe Vector3 m_CachedLossyScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedLossyScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedLossyScale)) = value;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0001AB98 File Offset: 0x00018D98
		// (set) Token: 0x06000540 RID: 1344 RVA: 0x0001ABC0 File Offset: 0x00018DC0
		public unsafe Quaternion m_CachedRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedRotation)) = value;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		// (set) Token: 0x06000542 RID: 1346 RVA: 0x0001AC0C File Offset: 0x00018E0C
		public unsafe Matrix4x4 m_CachedShadowMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedShadowMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedShadowMatrix)) = value;
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001AC30 File Offset: 0x00018E30
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001AC58 File Offset: 0x00018E58
		public unsafe Matrix4x4 m_CachedInverseShadowMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedInverseShadowMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedInverseShadowMatrix)) = value;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001AC7C File Offset: 0x00018E7C
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0001ACA4 File Offset: 0x00018EA4
		public unsafe Matrix4x4 m_CachedLocalToWorldMatrix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedLocalToWorldMatrix);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShadowCaster2D.NativeFieldInfoPtr_m_CachedLocalToWorldMatrix)) = value;
			}
		}

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeFieldInfoPtr_k_CurrentComponentVersion;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeFieldInfoPtr_m_ComponentVersion;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeFieldInfoPtr_m_HasRenderer;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeFieldInfoPtr_m_UseRendererSilhouette;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeFieldInfoPtr_m_CastsShadows;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeFieldInfoPtr_m_SelfShadows;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeFieldInfoPtr_m_ApplyToSortingLayers;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeFieldInfoPtr_m_ShapePath;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeFieldInfoPtr_m_ShapePathHash;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeFieldInfoPtr_m_Mesh;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeFieldInfoPtr_m_InstanceId;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCasterGroup;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousShadowCasterGroup;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalBounds;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeFieldInfoPtr_m_BoundingSphere;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousShadowGroup;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousCastsShadows;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousPathHash;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedPosition;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedLossyScale;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedRotation;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedShadowMatrix;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedInverseShadowMatrix;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedLocalToWorldMatrix;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_get_mesh_Public_get_Mesh_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_get_shapePath_Public_get_Il2CppStructArray_1_Vector3_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_get_shapePathHash_Internal_get_Int32_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_set_shapePathHash_Internal_set_Void_Int32_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_CacheValues_Internal_Virtual_Void_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_set_useRendererSilhouette_Public_set_Void_Boolean_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_get_useRendererSilhouette_Public_get_Boolean_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_set_selfShadows_Public_set_Void_Boolean_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_get_selfShadows_Public_get_Boolean_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_set_castsShadows_Public_set_Void_Boolean_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_get_castsShadows_Public_get_Boolean_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_SetDefaultSortingLayers_Private_Static_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_IsLit_Internal_Boolean_Light2D_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_IsShadowedLayer_Internal_Boolean_Int32_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Void_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Void_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBoundingSphere_Private_Void_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200004E RID: 78
		public enum ComponentVersions
		{
			// Token: 0x0400041C RID: 1052
			Version_Unserialized,
			// Token: 0x0400041D RID: 1053
			Version_1
		}
	}
}
