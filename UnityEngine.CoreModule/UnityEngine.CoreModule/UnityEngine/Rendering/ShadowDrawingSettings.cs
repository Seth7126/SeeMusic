using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008F9 RID: 2297
	[StructLayout(2)]
	public struct ShadowDrawingSettings
	{
		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600303D RID: 12349 RVA: 0x0009C3F8 File Offset: 0x0009A5F8
		// (set) Token: 0x06003031 RID: 12337 RVA: 0x0009C0B8 File Offset: 0x0009A2B8
		public unsafe bool useRenderingLayerMaskTest
		{
			get
			{
				return this.m_UseRenderingLayerMaskTest != 0;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844662, RefRangeEnd = 844664, XrefRangeStart = 844662, XrefRangeEnd = 844662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr_set_useRenderingLayerMaskTest_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600303E RID: 12350 RVA: 0x0009C414 File Offset: 0x0009A614
		// (set) Token: 0x06003032 RID: 12338 RVA: 0x0009C100 File Offset: 0x0009A300
		public unsafe ShadowSplitData splitData
		{
			get
			{
				return this.m_SplitData;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844664, RefRangeEnd = 844666, XrefRangeStart = 844664, XrefRangeEnd = 844664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr_set_splitData_Public_set_Void_ShadowSplitData_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003033 RID: 12339 RVA: 0x0009C148 File Offset: 0x0009A348
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 844671, RefRangeEnd = 844673, XrefRangeStart = 844666, XrefRangeEnd = 844671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ShadowDrawingSettings(CullingResults cullingResults, int lightIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cullingResults;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr__ctor_Public_Void_CullingResults_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003034 RID: 12340 RVA: 0x0009C1A0 File Offset: 0x0009A3A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844687, RefRangeEnd = 844688, XrefRangeStart = 844673, XrefRangeEnd = 844687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ShadowDrawingSettings other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowDrawingSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003035 RID: 12341 RVA: 0x0009C1F4 File Offset: 0x0009A3F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844688, XrefRangeEnd = 844692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003036 RID: 12342 RVA: 0x0009C24C File Offset: 0x0009A44C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844692, XrefRangeEnd = 844697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowDrawingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003037 RID: 12343 RVA: 0x0009C290 File Offset: 0x0009A490
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowDrawingSettings()
		{
			Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "ShadowDrawingSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr);
			ShadowDrawingSettings.NativeFieldInfoPtr_m_CullingResults = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, "m_CullingResults");
			ShadowDrawingSettings.NativeFieldInfoPtr_m_LightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, "m_LightIndex");
			ShadowDrawingSettings.NativeFieldInfoPtr_m_UseRenderingLayerMaskTest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, "m_UseRenderingLayerMaskTest");
			ShadowDrawingSettings.NativeFieldInfoPtr_m_SplitData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, "m_SplitData");
			ShadowDrawingSettings.NativeFieldInfoPtr_m_ObjectsFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, "m_ObjectsFilter");
			ShadowDrawingSettings.NativeMethodInfoPtr_set_useRenderingLayerMaskTest_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666859);
			ShadowDrawingSettings.NativeMethodInfoPtr_set_splitData_Public_set_Void_ShadowSplitData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666860);
			ShadowDrawingSettings.NativeMethodInfoPtr__ctor_Public_Void_CullingResults_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666861);
			ShadowDrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowDrawingSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666862);
			ShadowDrawingSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666863);
			ShadowDrawingSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, 100666864);
		}

		// Token: 0x06003038 RID: 12344 RVA: 0x0009C39C File Offset: 0x0009A59C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowDrawingSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06003039 RID: 12345 RVA: 0x0009C3B0 File Offset: 0x0009A5B0
		// (set) Token: 0x0600303A RID: 12346 RVA: 0x0009C3C8 File Offset: 0x0009A5C8
		public CullingResults cullingResults
		{
			get
			{
				return this.m_CullingResults;
			}
			set
			{
				this.m_CullingResults = value;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600303B RID: 12347 RVA: 0x0009C3D4 File Offset: 0x0009A5D4
		// (set) Token: 0x0600303C RID: 12348 RVA: 0x0009C3EC File Offset: 0x0009A5EC
		public int lightIndex
		{
			get
			{
				return this.m_LightIndex;
			}
			set
			{
				this.m_LightIndex = value;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600303F RID: 12351 RVA: 0x0009C42C File Offset: 0x0009A62C
		// (set) Token: 0x06003040 RID: 12352 RVA: 0x0009C444 File Offset: 0x0009A644
		public ShadowObjectsFilter objectsFilter
		{
			get
			{
				return this.m_ObjectsFilter;
			}
			set
			{
				this.m_ObjectsFilter = value;
			}
		}

		// Token: 0x06003041 RID: 12353 RVA: 0x0009C450 File Offset: 0x0009A650
		public static bool operator ==(ShadowDrawingSettings left, ShadowDrawingSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003042 RID: 12354 RVA: 0x0009C46C File Offset: 0x0009A66C
		public static bool operator !=(ShadowDrawingSettings left, ShadowDrawingSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001E55 RID: 7765
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingResults;

		// Token: 0x04001E56 RID: 7766
		private static readonly IntPtr NativeFieldInfoPtr_m_LightIndex;

		// Token: 0x04001E57 RID: 7767
		private static readonly IntPtr NativeFieldInfoPtr_m_UseRenderingLayerMaskTest;

		// Token: 0x04001E58 RID: 7768
		private static readonly IntPtr NativeFieldInfoPtr_m_SplitData;

		// Token: 0x04001E59 RID: 7769
		private static readonly IntPtr NativeFieldInfoPtr_m_ObjectsFilter;

		// Token: 0x04001E5A RID: 7770
		private static readonly IntPtr NativeMethodInfoPtr_set_useRenderingLayerMaskTest_Public_set_Void_Boolean_0;

		// Token: 0x04001E5B RID: 7771
		private static readonly IntPtr NativeMethodInfoPtr_set_splitData_Public_set_Void_ShadowSplitData_0;

		// Token: 0x04001E5C RID: 7772
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CullingResults_Int32_0;

		// Token: 0x04001E5D RID: 7773
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ShadowDrawingSettings_0;

		// Token: 0x04001E5E RID: 7774
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001E5F RID: 7775
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001E60 RID: 7776
		[FieldOffset(0)]
		public CullingResults m_CullingResults;

		// Token: 0x04001E61 RID: 7777
		[FieldOffset(16)]
		public int m_LightIndex;

		// Token: 0x04001E62 RID: 7778
		[FieldOffset(20)]
		public int m_UseRenderingLayerMaskTest;

		// Token: 0x04001E63 RID: 7779
		[FieldOffset(24)]
		public ShadowSplitData m_SplitData;

		// Token: 0x04001E64 RID: 7780
		[FieldOffset(212)]
		public ShadowObjectsFilter m_ObjectsFilter;
	}
}
