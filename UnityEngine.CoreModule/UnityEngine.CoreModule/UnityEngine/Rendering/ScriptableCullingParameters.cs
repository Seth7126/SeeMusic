using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008D2 RID: 2258
	[StructLayout(2)]
	public struct ScriptableCullingParameters
	{
		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06002E54 RID: 11860 RVA: 0x00094224 File Offset: 0x00092424
		// (set) Token: 0x06002E40 RID: 11840 RVA: 0x00093A60 File Offset: 0x00091C60
		public unsafe int maximumVisibleLights
		{
			get
			{
				return this.m_maximumVisibleLights;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843289, RefRangeEnd = 843290, XrefRangeStart = 843289, XrefRangeEnd = 843289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_maximumVisibleLights_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06002E55 RID: 11861 RVA: 0x0009423C File Offset: 0x0009243C
		// (set) Token: 0x06002E41 RID: 11841 RVA: 0x00093AA8 File Offset: 0x00091CA8
		public unsafe bool conservativeEnclosingSphere
		{
			get
			{
				return this.m_ConservativeEnclosingSphere;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843290, RefRangeEnd = 843291, XrefRangeStart = 843290, XrefRangeEnd = 843290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x00094254 File Offset: 0x00092454
		// (set) Token: 0x06002E42 RID: 11842 RVA: 0x00093AF0 File Offset: 0x00091CF0
		public unsafe int numIterationsEnclosingSphere
		{
			get
			{
				return this.m_NumIterationsEnclosingSphere;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843291, RefRangeEnd = 843292, XrefRangeStart = 843291, XrefRangeEnd = 843291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06002E43 RID: 11843 RVA: 0x00093B38 File Offset: 0x00091D38
		// (set) Token: 0x06002E57 RID: 11863 RVA: 0x0009426C File Offset: 0x0009246C
		public unsafe int cullingPlaneCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843292, RefRangeEnd = 843293, XrefRangeStart = 843292, XrefRangeEnd = 843292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value < 0 || value > 10;
				if (flag)
				{
					throw new ArgumentOutOfRangeException(string.Format("{0} was {1}, but must be at least 0 and less than {2}", "value", value, 10));
				}
				this.m_CullingPlaneCount = value;
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06002E58 RID: 11864 RVA: 0x000942B4 File Offset: 0x000924B4
		// (set) Token: 0x06002E44 RID: 11844 RVA: 0x00093B7C File Offset: 0x00091D7C
		public unsafe bool isOrthographic
		{
			get
			{
				return Convert.ToBoolean(this.m_IsOrthographic);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843297, RefRangeEnd = 843298, XrefRangeStart = 843293, XrefRangeEnd = 843297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00094364 File Offset: 0x00092564
		// (set) Token: 0x06002E45 RID: 11845 RVA: 0x00093BC4 File Offset: 0x00091DC4
		public unsafe float shadowDistance
		{
			get
			{
				return this.m_ShadowDistance;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 843298, RefRangeEnd = 843300, XrefRangeStart = 843298, XrefRangeEnd = 843298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06002E46 RID: 11846 RVA: 0x00093C0C File Offset: 0x00091E0C
		// (set) Token: 0x06002E47 RID: 11847 RVA: 0x00093C50 File Offset: 0x00091E50
		public unsafe CullingOptions cullingOptions
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 843300, RefRangeEnd = 843303, XrefRangeStart = 843300, XrefRangeEnd = 843300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_get_cullingOptions_Public_get_CullingOptions_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 843303, RefRangeEnd = 843307, XrefRangeStart = 843303, XrefRangeEnd = 843303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_set_cullingOptions_Public_set_Void_CullingOptions_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x06002E48 RID: 11848 RVA: 0x00093C98 File Offset: 0x00091E98
		// (set) Token: 0x06002E6A RID: 11882 RVA: 0x0009440A File Offset: 0x0009260A
		public unsafe Matrix4x4 stereoProjectionMatrix
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_get_stereoProjectionMatrix_Public_get_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_StereoProjectionMatrix = value;
			}
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x00093CDC File Offset: 0x00091EDC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 843307, RefRangeEnd = 843309, XrefRangeStart = 843307, XrefRangeEnd = 843307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetLayerCullingDistance(int layerIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref layerIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_GetLayerCullingDistance_Public_Single_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E4A RID: 11850 RVA: 0x00093D30 File Offset: 0x00091F30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 843312, RefRangeEnd = 843315, XrefRangeStart = 843309, XrefRangeEnd = 843312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Plane GetCullingPlane(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x00093D84 File Offset: 0x00091F84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843333, RefRangeEnd = 843334, XrefRangeStart = 843315, XrefRangeEnd = 843333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ScriptableCullingParameters other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableCullingParameters_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x00093DD8 File Offset: 0x00091FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843334, XrefRangeEnd = 843341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x00093E30 File Offset: 0x00092030
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843341, XrefRangeEnd = 843360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptableCullingParameters.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x00093E74 File Offset: 0x00092074
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptableCullingParameters()
		{
			Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "ScriptableCullingParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr);
			ScriptableCullingParameters.NativeFieldInfoPtr_m_IsOrthographic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_IsOrthographic");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_LODParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_LODParameters");
			ScriptableCullingParameters.NativeFieldInfoPtr_maximumCullingPlaneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "maximumCullingPlaneCount");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CullingPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CullingPlanes");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CullingPlaneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CullingPlaneCount");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CullingMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CullingMask");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_SceneMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_SceneMask");
			ScriptableCullingParameters.NativeFieldInfoPtr_layerCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "layerCount");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_LayerFarCullDistances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_LayerFarCullDistances");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_LayerCull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_LayerCull");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CullingMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CullingMatrix");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_Origin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_Origin");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_ShadowDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_ShadowDistance");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_ShadowNearPlaneOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_ShadowNearPlaneOffset");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CullingOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CullingOptions");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_ReflectionProbeSortingCriteria = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_ReflectionProbeSortingCriteria");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_CameraProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_CameraProperties");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_AccurateOcclusionThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_AccurateOcclusionThreshold");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_MaximumPortalCullingJobs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_MaximumPortalCullingJobs");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_StereoViewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_StereoViewMatrix");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_StereoProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_StereoProjectionMatrix");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_StereoSeparationDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_StereoSeparationDistance");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_maximumVisibleLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_maximumVisibleLights");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_ConservativeEnclosingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_ConservativeEnclosingSphere");
			ScriptableCullingParameters.NativeFieldInfoPtr_m_NumIterationsEnclosingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "m_NumIterationsEnclosingSphere");
			ScriptableCullingParameters.NativeMethodInfoPtr_set_maximumVisibleLights_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666622);
			ScriptableCullingParameters.NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666623);
			ScriptableCullingParameters.NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666624);
			ScriptableCullingParameters.NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666625);
			ScriptableCullingParameters.NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666626);
			ScriptableCullingParameters.NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666627);
			ScriptableCullingParameters.NativeMethodInfoPtr_get_cullingOptions_Public_get_CullingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666628);
			ScriptableCullingParameters.NativeMethodInfoPtr_set_cullingOptions_Public_set_Void_CullingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666629);
			ScriptableCullingParameters.NativeMethodInfoPtr_get_stereoProjectionMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666630);
			ScriptableCullingParameters.NativeMethodInfoPtr_GetLayerCullingDistance_Public_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666631);
			ScriptableCullingParameters.NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666632);
			ScriptableCullingParameters.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableCullingParameters_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666633);
			ScriptableCullingParameters.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666634);
			ScriptableCullingParameters.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, 100666635);
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000941B0 File Offset: 0x000923B0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, ref this));
		}

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x06002E50 RID: 11856 RVA: 0x000941C4 File Offset: 0x000923C4
		// (set) Token: 0x06002E51 RID: 11857 RVA: 0x000941E2 File Offset: 0x000923E2
		public unsafe static int maximumCullingPlaneCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ScriptableCullingParameters.NativeFieldInfoPtr_maximumCullingPlaneCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableCullingParameters.NativeFieldInfoPtr_maximumCullingPlaneCount, (void*)(&value));
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x06002E52 RID: 11858 RVA: 0x000941F4 File Offset: 0x000923F4
		// (set) Token: 0x06002E53 RID: 11859 RVA: 0x00094212 File Offset: 0x00092412
		public unsafe static int layerCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ScriptableCullingParameters.NativeFieldInfoPtr_layerCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ScriptableCullingParameters.NativeFieldInfoPtr_layerCount, (void*)(&value));
			}
		}

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06002E59 RID: 11865 RVA: 0x000942D4 File Offset: 0x000924D4
		// (set) Token: 0x06002E5A RID: 11866 RVA: 0x000942EC File Offset: 0x000924EC
		public LODParameters lodParameters
		{
			get
			{
				return this.m_LODParameters;
			}
			set
			{
				this.m_LODParameters = value;
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06002E5B RID: 11867 RVA: 0x000942F8 File Offset: 0x000924F8
		// (set) Token: 0x06002E5C RID: 11868 RVA: 0x00094310 File Offset: 0x00092510
		public uint cullingMask
		{
			get
			{
				return this.m_CullingMask;
			}
			set
			{
				this.m_CullingMask = value;
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06002E5D RID: 11869 RVA: 0x0009431C File Offset: 0x0009251C
		// (set) Token: 0x06002E5E RID: 11870 RVA: 0x00094334 File Offset: 0x00092534
		public Matrix4x4 cullingMatrix
		{
			get
			{
				return this.m_CullingMatrix;
			}
			set
			{
				this.m_CullingMatrix = value;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06002E5F RID: 11871 RVA: 0x00094340 File Offset: 0x00092540
		// (set) Token: 0x06002E60 RID: 11872 RVA: 0x00094358 File Offset: 0x00092558
		public Vector3 origin
		{
			get
			{
				return this.m_Origin;
			}
			set
			{
				this.m_Origin = value;
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06002E62 RID: 11874 RVA: 0x0009437C File Offset: 0x0009257C
		// (set) Token: 0x06002E63 RID: 11875 RVA: 0x00094394 File Offset: 0x00092594
		public float shadowNearPlaneOffset
		{
			get
			{
				return this.m_ShadowNearPlaneOffset;
			}
			set
			{
				this.m_ShadowNearPlaneOffset = value;
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06002E64 RID: 11876 RVA: 0x000943A0 File Offset: 0x000925A0
		// (set) Token: 0x06002E65 RID: 11877 RVA: 0x000943B8 File Offset: 0x000925B8
		public ReflectionProbeSortingCriteria reflectionProbeSortingCriteria
		{
			get
			{
				return this.m_ReflectionProbeSortingCriteria;
			}
			set
			{
				this.m_ReflectionProbeSortingCriteria = value;
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06002E66 RID: 11878 RVA: 0x000943C4 File Offset: 0x000925C4
		// (set) Token: 0x06002E67 RID: 11879 RVA: 0x000943DC File Offset: 0x000925DC
		public CameraProperties cameraProperties
		{
			get
			{
				return this.m_CameraProperties;
			}
			set
			{
				this.m_CameraProperties = value;
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06002E68 RID: 11880 RVA: 0x000943E8 File Offset: 0x000925E8
		// (set) Token: 0x06002E69 RID: 11881 RVA: 0x00094400 File Offset: 0x00092600
		public Matrix4x4 stereoViewMatrix
		{
			get
			{
				return this.m_StereoViewMatrix;
			}
			set
			{
				this.m_StereoViewMatrix = value;
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x00094414 File Offset: 0x00092614
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x0009442C File Offset: 0x0009262C
		public float stereoSeparationDistance
		{
			get
			{
				return this.m_StereoSeparationDistance;
			}
			set
			{
				this.m_StereoSeparationDistance = value;
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x00094438 File Offset: 0x00092638
		// (set) Token: 0x06002E6E RID: 11886 RVA: 0x00094450 File Offset: 0x00092650
		public float accurateOcclusionThreshold
		{
			get
			{
				return this.m_AccurateOcclusionThreshold;
			}
			set
			{
				this.m_AccurateOcclusionThreshold = Mathf.Max(-1f, value);
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002E6F RID: 11887 RVA: 0x00094464 File Offset: 0x00092664
		// (set) Token: 0x06002E70 RID: 11888 RVA: 0x0009447C File Offset: 0x0009267C
		public int maximumPortalCullingJobs
		{
			get
			{
				return this.m_MaximumPortalCullingJobs;
			}
			set
			{
				bool flag = value < 1 || value > 16;
				if (flag)
				{
					string text = "{0} was {1}, but must be in range {2} to {3}";
					Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>(4L);
					il2CppReferenceArray[0] = "maximumPortalCullingJobs";
					il2CppReferenceArray[1] = this.maximumPortalCullingJobs;
					il2CppReferenceArray[2] = 1;
					il2CppReferenceArray[3] = 16;
					throw new ArgumentOutOfRangeException(string.Format(text, il2CppReferenceArray));
				}
				this.m_MaximumPortalCullingJobs = value;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002E71 RID: 11889 RVA: 0x000944E4 File Offset: 0x000926E4
		public static int cullingJobsLowerLimit
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002E72 RID: 11890 RVA: 0x000944F8 File Offset: 0x000926F8
		public static int cullingJobsUpperLimit
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetLayerCullingDistance(int layerIndex, float distance)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetCullingPlane(int index, Plane plane)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x0009450C File Offset: 0x0009270C
		public static bool operator ==(ScriptableCullingParameters left, ScriptableCullingParameters right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x00094528 File Offset: 0x00092728
		public static bool operator !=(ScriptableCullingParameters left, ScriptableCullingParameters right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001C87 RID: 7303
		private static readonly IntPtr NativeFieldInfoPtr_m_IsOrthographic;

		// Token: 0x04001C88 RID: 7304
		private static readonly IntPtr NativeFieldInfoPtr_m_LODParameters;

		// Token: 0x04001C89 RID: 7305
		private static readonly IntPtr NativeFieldInfoPtr_maximumCullingPlaneCount;

		// Token: 0x04001C8A RID: 7306
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingPlanes;

		// Token: 0x04001C8B RID: 7307
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingPlaneCount;

		// Token: 0x04001C8C RID: 7308
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingMask;

		// Token: 0x04001C8D RID: 7309
		private static readonly IntPtr NativeFieldInfoPtr_m_SceneMask;

		// Token: 0x04001C8E RID: 7310
		private static readonly IntPtr NativeFieldInfoPtr_layerCount;

		// Token: 0x04001C8F RID: 7311
		private static readonly IntPtr NativeFieldInfoPtr_m_LayerFarCullDistances;

		// Token: 0x04001C90 RID: 7312
		private static readonly IntPtr NativeFieldInfoPtr_m_LayerCull;

		// Token: 0x04001C91 RID: 7313
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingMatrix;

		// Token: 0x04001C92 RID: 7314
		private static readonly IntPtr NativeFieldInfoPtr_m_Origin;

		// Token: 0x04001C93 RID: 7315
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowDistance;

		// Token: 0x04001C94 RID: 7316
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowNearPlaneOffset;

		// Token: 0x04001C95 RID: 7317
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingOptions;

		// Token: 0x04001C96 RID: 7318
		private static readonly IntPtr NativeFieldInfoPtr_m_ReflectionProbeSortingCriteria;

		// Token: 0x04001C97 RID: 7319
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraProperties;

		// Token: 0x04001C98 RID: 7320
		private static readonly IntPtr NativeFieldInfoPtr_m_AccurateOcclusionThreshold;

		// Token: 0x04001C99 RID: 7321
		private static readonly IntPtr NativeFieldInfoPtr_m_MaximumPortalCullingJobs;

		// Token: 0x04001C9A RID: 7322
		private static readonly IntPtr NativeFieldInfoPtr_m_StereoViewMatrix;

		// Token: 0x04001C9B RID: 7323
		private static readonly IntPtr NativeFieldInfoPtr_m_StereoProjectionMatrix;

		// Token: 0x04001C9C RID: 7324
		private static readonly IntPtr NativeFieldInfoPtr_m_StereoSeparationDistance;

		// Token: 0x04001C9D RID: 7325
		private static readonly IntPtr NativeFieldInfoPtr_m_maximumVisibleLights;

		// Token: 0x04001C9E RID: 7326
		private static readonly IntPtr NativeFieldInfoPtr_m_ConservativeEnclosingSphere;

		// Token: 0x04001C9F RID: 7327
		private static readonly IntPtr NativeFieldInfoPtr_m_NumIterationsEnclosingSphere;

		// Token: 0x04001CA0 RID: 7328
		private static readonly IntPtr NativeMethodInfoPtr_set_maximumVisibleLights_Public_set_Void_Int32_0;

		// Token: 0x04001CA1 RID: 7329
		private static readonly IntPtr NativeMethodInfoPtr_set_conservativeEnclosingSphere_Public_set_Void_Boolean_0;

		// Token: 0x04001CA2 RID: 7330
		private static readonly IntPtr NativeMethodInfoPtr_set_numIterationsEnclosingSphere_Public_set_Void_Int32_0;

		// Token: 0x04001CA3 RID: 7331
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0;

		// Token: 0x04001CA4 RID: 7332
		private static readonly IntPtr NativeMethodInfoPtr_set_isOrthographic_Public_set_Void_Boolean_0;

		// Token: 0x04001CA5 RID: 7333
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowDistance_Public_set_Void_Single_0;

		// Token: 0x04001CA6 RID: 7334
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingOptions_Public_get_CullingOptions_0;

		// Token: 0x04001CA7 RID: 7335
		private static readonly IntPtr NativeMethodInfoPtr_set_cullingOptions_Public_set_Void_CullingOptions_0;

		// Token: 0x04001CA8 RID: 7336
		private static readonly IntPtr NativeMethodInfoPtr_get_stereoProjectionMatrix_Public_get_Matrix4x4_0;

		// Token: 0x04001CA9 RID: 7337
		private static readonly IntPtr NativeMethodInfoPtr_GetLayerCullingDistance_Public_Single_Int32_0;

		// Token: 0x04001CAA RID: 7338
		private static readonly IntPtr NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0;

		// Token: 0x04001CAB RID: 7339
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ScriptableCullingParameters_0;

		// Token: 0x04001CAC RID: 7340
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001CAD RID: 7341
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001CAE RID: 7342
		[FieldOffset(0)]
		public int m_IsOrthographic;

		// Token: 0x04001CAF RID: 7343
		[FieldOffset(4)]
		public LODParameters m_LODParameters;

		// Token: 0x04001CB0 RID: 7344
		[FieldOffset(32)]
		public ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer m_CullingPlanes;

		// Token: 0x04001CB1 RID: 7345
		[FieldOffset(192)]
		public int m_CullingPlaneCount;

		// Token: 0x04001CB2 RID: 7346
		[FieldOffset(196)]
		public uint m_CullingMask;

		// Token: 0x04001CB3 RID: 7347
		[FieldOffset(200)]
		public ulong m_SceneMask;

		// Token: 0x04001CB4 RID: 7348
		[FieldOffset(208)]
		public ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer m_LayerFarCullDistances;

		// Token: 0x04001CB5 RID: 7349
		[FieldOffset(336)]
		public int m_LayerCull;

		// Token: 0x04001CB6 RID: 7350
		[FieldOffset(340)]
		public Matrix4x4 m_CullingMatrix;

		// Token: 0x04001CB7 RID: 7351
		[FieldOffset(404)]
		public Vector3 m_Origin;

		// Token: 0x04001CB8 RID: 7352
		[FieldOffset(416)]
		public float m_ShadowDistance;

		// Token: 0x04001CB9 RID: 7353
		[FieldOffset(420)]
		public float m_ShadowNearPlaneOffset;

		// Token: 0x04001CBA RID: 7354
		[FieldOffset(424)]
		public CullingOptions m_CullingOptions;

		// Token: 0x04001CBB RID: 7355
		[FieldOffset(428)]
		public ReflectionProbeSortingCriteria m_ReflectionProbeSortingCriteria;

		// Token: 0x04001CBC RID: 7356
		[FieldOffset(432)]
		public CameraProperties m_CameraProperties;

		// Token: 0x04001CBD RID: 7357
		[FieldOffset(1424)]
		public float m_AccurateOcclusionThreshold;

		// Token: 0x04001CBE RID: 7358
		[FieldOffset(1428)]
		public int m_MaximumPortalCullingJobs;

		// Token: 0x04001CBF RID: 7359
		[FieldOffset(1432)]
		public Matrix4x4 m_StereoViewMatrix;

		// Token: 0x04001CC0 RID: 7360
		[FieldOffset(1496)]
		public Matrix4x4 m_StereoProjectionMatrix;

		// Token: 0x04001CC1 RID: 7361
		[FieldOffset(1560)]
		public float m_StereoSeparationDistance;

		// Token: 0x04001CC2 RID: 7362
		[FieldOffset(1564)]
		public int m_maximumVisibleLights;

		// Token: 0x04001CC3 RID: 7363
		[FieldOffset(1568)]
		[MarshalAs(4)]
		public bool m_ConservativeEnclosingSphere;

		// Token: 0x04001CC4 RID: 7364
		[FieldOffset(1572)]
		public int m_NumIterationsEnclosingSphere;

		// Token: 0x04001CC5 RID: 7365
		public const int k_MaximumCullingPlaneCount = 10;

		// Token: 0x04001CC6 RID: 7366
		public const int k_LayerCount = 32;

		// Token: 0x04001CC7 RID: 7367
		public const int k_CullingJobCountLowerLimit = 1;

		// Token: 0x04001CC8 RID: 7368
		public const int k_CullingJobCountUpperLimit = 16;

		// Token: 0x020008D3 RID: 2259
		[ObfuscatedName("UnityEngine.Rendering.ScriptableCullingParameters/<m_CullingPlanes>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _m_CullingPlanes_e__FixedBuffer
		{
			// Token: 0x06002E77 RID: 11895 RVA: 0x00094545 File Offset: 0x00092745
			// Note: this type is marked as 'beforefieldinit'.
			static _m_CullingPlanes_e__FixedBuffer()
			{
				Il2CppClassPointerStore<ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "<m_CullingPlanes>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr);
				ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002E78 RID: 11896 RVA: 0x00094579 File Offset: 0x00092779
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableCullingParameters._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001CC9 RID: 7369
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001CCA RID: 7370
			[FieldOffset(0)]
			public byte FixedElementField;
		}

		// Token: 0x020008D4 RID: 2260
		[ObfuscatedName("UnityEngine.Rendering.ScriptableCullingParameters/<m_LayerFarCullDistances>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _m_LayerFarCullDistances_e__FixedBuffer
		{
			// Token: 0x06002E79 RID: 11897 RVA: 0x0009458B File Offset: 0x0009278B
			// Note: this type is marked as 'beforefieldinit'.
			static _m_LayerFarCullDistances_e__FixedBuffer()
			{
				Il2CppClassPointerStore<ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptableCullingParameters>.NativeClassPtr, "<m_LayerFarCullDistances>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer>.NativeClassPtr);
				ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002E7A RID: 11898 RVA: 0x000945BF File Offset: 0x000927BF
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ScriptableCullingParameters._m_LayerFarCullDistances_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001CCB RID: 7371
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001CCC RID: 7372
			[FieldOffset(0)]
			public float FixedElementField;
		}

		// Token: 0x020008D5 RID: 2261
		public struct <m_CullingPlanes>e__FixedBuffer
		{
		}

		// Token: 0x020008D6 RID: 2262
		public struct <m_LayerFarCullDistances>e__FixedBuffer
		{
		}
	}
}
