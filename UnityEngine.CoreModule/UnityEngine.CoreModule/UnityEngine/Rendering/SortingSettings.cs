using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000900 RID: 2304
	[StructLayout(2)]
	public struct SortingSettings
	{
		// Token: 0x06003065 RID: 12389 RVA: 0x0009CCA4 File Offset: 0x0009AEA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 844748, RefRangeEnd = 844752, XrefRangeStart = 844743, XrefRangeEnd = 844748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortingSettings(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr__ctor_Public_Void_Camera_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x0009D0B4 File Offset: 0x0009B2B4
		// (set) Token: 0x06003066 RID: 12390 RVA: 0x0009CCF0 File Offset: 0x0009AEF0
		public unsafe Vector3 customAxis
		{
			get
			{
				return this.m_CustomAxis;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844752, RefRangeEnd = 844755, XrefRangeStart = 844752, XrefRangeEnd = 844752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_set_customAxis_Public_set_Void_Vector3_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06003067 RID: 12391 RVA: 0x0009CD38 File Offset: 0x0009AF38
		// (set) Token: 0x06003068 RID: 12392 RVA: 0x0009CD7C File Offset: 0x0009AF7C
		public unsafe SortingCriteria criteria
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 626498, RefRangeEnd = 626521, XrefRangeStart = 626498, XrefRangeEnd = 626521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_get_criteria_Public_get_SortingCriteria_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 167219, RefRangeEnd = 167223, XrefRangeStart = 167219, XrefRangeEnd = 167223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_set_criteria_Public_set_Void_SortingCriteria_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x0009D0CC File Offset: 0x0009B2CC
		// (set) Token: 0x06003069 RID: 12393 RVA: 0x0009CDC4 File Offset: 0x0009AFC4
		public unsafe DistanceMetric distanceMetric
		{
			get
			{
				return this.m_DistanceMetric;
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 536480, RefRangeEnd = 536489, XrefRangeStart = 536480, XrefRangeEnd = 536489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_set_distanceMetric_Public_set_Void_DistanceMetric_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600306A RID: 12394 RVA: 0x0009CE0C File Offset: 0x0009B00C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844759, RefRangeEnd = 844761, XrefRangeStart = 844755, XrefRangeEnd = 844759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(SortingSettings other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600306B RID: 12395 RVA: 0x0009CE60 File Offset: 0x0009B060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844761, XrefRangeEnd = 844765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600306C RID: 12396 RVA: 0x0009CEB8 File Offset: 0x0009B0B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844774, RefRangeEnd = 844775, XrefRangeStart = 844765, XrefRangeEnd = 844774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600306D RID: 12397 RVA: 0x0009CEFC File Offset: 0x0009B0FC
		// Note: this type is marked as 'beforefieldinit'.
		static SortingSettings()
		{
			Il2CppClassPointerStore<SortingSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "SortingSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr);
			SortingSettings.NativeFieldInfoPtr_m_WorldToCameraMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_WorldToCameraMatrix");
			SortingSettings.NativeFieldInfoPtr_m_CameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_CameraPosition");
			SortingSettings.NativeFieldInfoPtr_m_CustomAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_CustomAxis");
			SortingSettings.NativeFieldInfoPtr_m_Criteria = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_Criteria");
			SortingSettings.NativeFieldInfoPtr_m_DistanceMetric = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_DistanceMetric");
			SortingSettings.NativeFieldInfoPtr_m_PreviousVPMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_PreviousVPMatrix");
			SortingSettings.NativeFieldInfoPtr_m_NonJitteredVPMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, "m_NonJitteredVPMatrix");
			SortingSettings.NativeMethodInfoPtr__ctor_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666880);
			SortingSettings.NativeMethodInfoPtr_set_customAxis_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666881);
			SortingSettings.NativeMethodInfoPtr_get_criteria_Public_get_SortingCriteria_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666882);
			SortingSettings.NativeMethodInfoPtr_set_criteria_Public_set_Void_SortingCriteria_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666883);
			SortingSettings.NativeMethodInfoPtr_set_distanceMetric_Public_set_Void_DistanceMetric_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666884);
			SortingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666885);
			SortingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666886);
			SortingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, 100666887);
		}

		// Token: 0x0600306E RID: 12398 RVA: 0x0009D058 File Offset: 0x0009B258
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SortingSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600306F RID: 12399 RVA: 0x0009D06C File Offset: 0x0009B26C
		// (set) Token: 0x06003070 RID: 12400 RVA: 0x0009D084 File Offset: 0x0009B284
		public Matrix4x4 worldToCameraMatrix
		{
			get
			{
				return this.m_WorldToCameraMatrix;
			}
			set
			{
				this.m_WorldToCameraMatrix = value;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06003071 RID: 12401 RVA: 0x0009D090 File Offset: 0x0009B290
		// (set) Token: 0x06003072 RID: 12402 RVA: 0x0009D0A8 File Offset: 0x0009B2A8
		public Vector3 cameraPosition
		{
			get
			{
				return this.m_CameraPosition;
			}
			set
			{
				this.m_CameraPosition = value;
			}
		}

		// Token: 0x06003075 RID: 12405 RVA: 0x0009D0E4 File Offset: 0x0009B2E4
		public static bool operator ==(SortingSettings left, SortingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003076 RID: 12406 RVA: 0x0009D100 File Offset: 0x0009B300
		public static bool operator !=(SortingSettings left, SortingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001E94 RID: 7828
		private static readonly IntPtr NativeFieldInfoPtr_m_WorldToCameraMatrix;

		// Token: 0x04001E95 RID: 7829
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraPosition;

		// Token: 0x04001E96 RID: 7830
		private static readonly IntPtr NativeFieldInfoPtr_m_CustomAxis;

		// Token: 0x04001E97 RID: 7831
		private static readonly IntPtr NativeFieldInfoPtr_m_Criteria;

		// Token: 0x04001E98 RID: 7832
		private static readonly IntPtr NativeFieldInfoPtr_m_DistanceMetric;

		// Token: 0x04001E99 RID: 7833
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousVPMatrix;

		// Token: 0x04001E9A RID: 7834
		private static readonly IntPtr NativeFieldInfoPtr_m_NonJitteredVPMatrix;

		// Token: 0x04001E9B RID: 7835
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Camera_0;

		// Token: 0x04001E9C RID: 7836
		private static readonly IntPtr NativeMethodInfoPtr_set_customAxis_Public_set_Void_Vector3_0;

		// Token: 0x04001E9D RID: 7837
		private static readonly IntPtr NativeMethodInfoPtr_get_criteria_Public_get_SortingCriteria_0;

		// Token: 0x04001E9E RID: 7838
		private static readonly IntPtr NativeMethodInfoPtr_set_criteria_Public_set_Void_SortingCriteria_0;

		// Token: 0x04001E9F RID: 7839
		private static readonly IntPtr NativeMethodInfoPtr_set_distanceMetric_Public_set_Void_DistanceMetric_0;

		// Token: 0x04001EA0 RID: 7840
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_SortingSettings_0;

		// Token: 0x04001EA1 RID: 7841
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001EA2 RID: 7842
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001EA3 RID: 7843
		[FieldOffset(0)]
		public Matrix4x4 m_WorldToCameraMatrix;

		// Token: 0x04001EA4 RID: 7844
		[FieldOffset(64)]
		public Vector3 m_CameraPosition;

		// Token: 0x04001EA5 RID: 7845
		[FieldOffset(76)]
		public Vector3 m_CustomAxis;

		// Token: 0x04001EA6 RID: 7846
		[FieldOffset(88)]
		public SortingCriteria m_Criteria;

		// Token: 0x04001EA7 RID: 7847
		[FieldOffset(92)]
		public DistanceMetric m_DistanceMetric;

		// Token: 0x04001EA8 RID: 7848
		[FieldOffset(96)]
		public Matrix4x4 m_PreviousVPMatrix;

		// Token: 0x04001EA9 RID: 7849
		[FieldOffset(160)]
		public Matrix4x4 m_NonJitteredVPMatrix;
	}
}
