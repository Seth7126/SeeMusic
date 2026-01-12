using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008FA RID: 2298
	[StructLayout(2)]
	public struct ShadowSplitData
	{
		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06003043 RID: 12355 RVA: 0x0009C48C File Offset: 0x0009A68C
		// (set) Token: 0x06003050 RID: 12368 RVA: 0x0009C85C File Offset: 0x0009AA5C
		public unsafe int cullingPlaneCount
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = value < 0 || value > 10;
				if (flag)
				{
					throw new ArgumentException(string.Format("Value should range from {0} to ShadowSplitData.maximumCullingPlaneCount ({1}), but was {2}.", 0, 10, value));
				}
				this.m_CullingPlaneCount = value;
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x0009C4D0 File Offset: 0x0009A6D0
		// (set) Token: 0x06003051 RID: 12369 RVA: 0x0009C8A4 File Offset: 0x0009AAA4
		public unsafe Vector4 cullingSphere
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844697, RefRangeEnd = 844698, XrefRangeStart = 844697, XrefRangeEnd = 844697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_get_cullingSphere_Public_get_Vector4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_CullingSphere = value;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x0009C8B0 File Offset: 0x0009AAB0
		// (set) Token: 0x06003045 RID: 12357 RVA: 0x0009C514 File Offset: 0x0009A714
		public unsafe float shadowCascadeBlendCullingFactor
		{
			get
			{
				return this.m_ShadowCascadeBlendCullingFactor;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844698, RefRangeEnd = 844700, XrefRangeStart = 844698, XrefRangeEnd = 844698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_set_shadowCascadeBlendCullingFactor_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003046 RID: 12358 RVA: 0x0009C55C File Offset: 0x0009A75C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844703, RefRangeEnd = 844705, XrefRangeStart = 844700, XrefRangeEnd = 844703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Plane GetCullingPlane(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003047 RID: 12359 RVA: 0x0009C5B0 File Offset: 0x0009A7B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844718, RefRangeEnd = 844720, XrefRangeStart = 844705, XrefRangeEnd = 844718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ShadowSplitData other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowSplitData_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003048 RID: 12360 RVA: 0x0009C604 File Offset: 0x0009A804
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844720, XrefRangeEnd = 844726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003049 RID: 12361 RVA: 0x0009C65C File Offset: 0x0009A85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844730, RefRangeEnd = 844731, XrefRangeStart = 844726, XrefRangeEnd = 844730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSplitData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600304A RID: 12362 RVA: 0x0009C6A0 File Offset: 0x0009A8A0
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowSplitData()
		{
			Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "ShadowSplitData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr);
			ShadowSplitData.NativeFieldInfoPtr_k_MaximumCullingPlaneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "k_MaximumCullingPlaneCount");
			ShadowSplitData.NativeFieldInfoPtr_maximumCullingPlaneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "maximumCullingPlaneCount");
			ShadowSplitData.NativeFieldInfoPtr_m_CullingPlaneCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "m_CullingPlaneCount");
			ShadowSplitData.NativeFieldInfoPtr_m_CullingPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "m_CullingPlanes");
			ShadowSplitData.NativeFieldInfoPtr_m_CullingSphere = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "m_CullingSphere");
			ShadowSplitData.NativeFieldInfoPtr_m_ShadowCascadeBlendCullingFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "m_ShadowCascadeBlendCullingFactor");
			ShadowSplitData.NativeFieldInfoPtr_m_CullingNearPlane = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "m_CullingNearPlane");
			ShadowSplitData.NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666865);
			ShadowSplitData.NativeMethodInfoPtr_get_cullingSphere_Public_get_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666866);
			ShadowSplitData.NativeMethodInfoPtr_set_shadowCascadeBlendCullingFactor_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666867);
			ShadowSplitData.NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666868);
			ShadowSplitData.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666869);
			ShadowSplitData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666870);
			ShadowSplitData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, 100666871);
		}

		// Token: 0x0600304B RID: 12363 RVA: 0x0009C7E8 File Offset: 0x0009A9E8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, ref this));
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x0600304C RID: 12364 RVA: 0x0009C7FC File Offset: 0x0009A9FC
		// (set) Token: 0x0600304D RID: 12365 RVA: 0x0009C81A File Offset: 0x0009AA1A
		public unsafe static int k_MaximumCullingPlaneCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowSplitData.NativeFieldInfoPtr_k_MaximumCullingPlaneCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowSplitData.NativeFieldInfoPtr_k_MaximumCullingPlaneCount, (void*)(&value));
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x0009C82C File Offset: 0x0009AA2C
		// (set) Token: 0x0600304F RID: 12367 RVA: 0x0009C84A File Offset: 0x0009AA4A
		public unsafe static int maximumCullingPlaneCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ShadowSplitData.NativeFieldInfoPtr_maximumCullingPlaneCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ShadowSplitData.NativeFieldInfoPtr_maximumCullingPlaneCount, (void*)(&value));
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetCullingPlane(int index, Plane plane)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06003054 RID: 12372 RVA: 0x0009C8C8 File Offset: 0x0009AAC8
		public static bool operator ==(ShadowSplitData left, ShadowSplitData right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003055 RID: 12373 RVA: 0x0009C8E4 File Offset: 0x0009AAE4
		public static bool operator !=(ShadowSplitData left, ShadowSplitData right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001E65 RID: 7781
		private static readonly IntPtr NativeFieldInfoPtr_k_MaximumCullingPlaneCount;

		// Token: 0x04001E66 RID: 7782
		private static readonly IntPtr NativeFieldInfoPtr_maximumCullingPlaneCount;

		// Token: 0x04001E67 RID: 7783
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingPlaneCount;

		// Token: 0x04001E68 RID: 7784
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingPlanes;

		// Token: 0x04001E69 RID: 7785
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingSphere;

		// Token: 0x04001E6A RID: 7786
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCascadeBlendCullingFactor;

		// Token: 0x04001E6B RID: 7787
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingNearPlane;

		// Token: 0x04001E6C RID: 7788
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingPlaneCount_Public_get_Int32_0;

		// Token: 0x04001E6D RID: 7789
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingSphere_Public_get_Vector4_0;

		// Token: 0x04001E6E RID: 7790
		private static readonly IntPtr NativeMethodInfoPtr_set_shadowCascadeBlendCullingFactor_Public_set_Void_Single_0;

		// Token: 0x04001E6F RID: 7791
		private static readonly IntPtr NativeMethodInfoPtr_GetCullingPlane_Public_Plane_Int32_0;

		// Token: 0x04001E70 RID: 7792
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowSplitData_0;

		// Token: 0x04001E71 RID: 7793
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001E72 RID: 7794
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001E73 RID: 7795
		[FieldOffset(0)]
		public int m_CullingPlaneCount;

		// Token: 0x04001E74 RID: 7796
		[FieldOffset(4)]
		public ShadowSplitData._m_CullingPlanes_e__FixedBuffer m_CullingPlanes;

		// Token: 0x04001E75 RID: 7797
		[FieldOffset(164)]
		public Vector4 m_CullingSphere;

		// Token: 0x04001E76 RID: 7798
		[FieldOffset(180)]
		public float m_ShadowCascadeBlendCullingFactor;

		// Token: 0x04001E77 RID: 7799
		[FieldOffset(184)]
		public float m_CullingNearPlane;

		// Token: 0x020008FB RID: 2299
		[ObfuscatedName("UnityEngine.Rendering.ShadowSplitData/<m_CullingPlanes>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _m_CullingPlanes_e__FixedBuffer
		{
			// Token: 0x06003056 RID: 12374 RVA: 0x0009C901 File Offset: 0x0009AB01
			// Note: this type is marked as 'beforefieldinit'.
			static _m_CullingPlanes_e__FixedBuffer()
			{
				Il2CppClassPointerStore<ShadowSplitData._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ShadowSplitData>.NativeClassPtr, "<m_CullingPlanes>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowSplitData._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr);
				ShadowSplitData._m_CullingPlanes_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSplitData._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06003057 RID: 12375 RVA: 0x0009C935 File Offset: 0x0009AB35
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowSplitData._m_CullingPlanes_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001E78 RID: 7800
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001E79 RID: 7801
			[FieldOffset(0)]
			public byte FixedElementField;
		}

		// Token: 0x020008FC RID: 2300
		public struct <m_CullingPlanes>e__FixedBuffer
		{
		}
	}
}
