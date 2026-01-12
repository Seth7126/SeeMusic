using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008E3 RID: 2275
	[StructLayout(2)]
	public struct FilteringSettings
	{
		// Token: 0x06002ED9 RID: 11993 RVA: 0x00096150 File Offset: 0x00094350
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 843542, RefRangeEnd = 843557, XrefRangeStart = 843536, XrefRangeEnd = 843542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FilteringSettings(Nullable<RenderQueueRange> renderQueueRange = null, int layerMask = -1, uint renderingLayerMask = 4294967295U, int excludeMotionVectorObjects = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderQueueRange);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref renderingLayerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref excludeMotionVectorObjects;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_RenderQueueRange_Int32_UInt32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06002EE5 RID: 12005 RVA: 0x00096588 File Offset: 0x00094788
		// (set) Token: 0x06002EDA RID: 11994 RVA: 0x000961D4 File Offset: 0x000943D4
		public unsafe RenderQueueRange renderQueueRange
		{
			get
			{
				return this.m_RenderQueueRange;
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 492490, RefRangeEnd = 492497, XrefRangeStart = 492490, XrefRangeEnd = 492497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_set_renderQueueRange_Public_set_Void_RenderQueueRange_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x000965A0 File Offset: 0x000947A0
		// (set) Token: 0x06002EDB RID: 11995 RVA: 0x0009621C File Offset: 0x0009441C
		public unsafe int layerMask
		{
			get
			{
				return this.m_LayerMask;
			}
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_set_layerMask_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x000965B8 File Offset: 0x000947B8
		// (set) Token: 0x06002EDC RID: 11996 RVA: 0x00096264 File Offset: 0x00094464
		public unsafe uint renderingLayerMask
		{
			get
			{
				return this.m_RenderingLayerMask;
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 172974, RefRangeEnd = 172985, XrefRangeStart = 172974, XrefRangeEnd = 172985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06002EE8 RID: 12008 RVA: 0x000965D0 File Offset: 0x000947D0
		// (set) Token: 0x06002EDD RID: 11997 RVA: 0x000962AC File Offset: 0x000944AC
		public unsafe bool excludeMotionVectorObjects
		{
			get
			{
				return this.m_ExcludeMotionVectorObjects != 0;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 843557, RefRangeEnd = 843558, XrefRangeStart = 843557, XrefRangeEnd = 843557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_set_excludeMotionVectorObjects_Public_set_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06002EE9 RID: 12009 RVA: 0x000965EC File Offset: 0x000947EC
		// (set) Token: 0x06002EDE RID: 11998 RVA: 0x000962F4 File Offset: 0x000944F4
		public unsafe SortingLayerRange sortingLayerRange
		{
			get
			{
				return this.m_SortingLayerRange;
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_set_sortingLayerRange_Public_set_Void_SortingLayerRange_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002EDF RID: 11999 RVA: 0x0009633C File Offset: 0x0009453C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843561, RefRangeEnd = 843562, XrefRangeStart = 843558, XrefRangeEnd = 843561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(FilteringSettings other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FilteringSettings_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EE0 RID: 12000 RVA: 0x00096390 File Offset: 0x00094590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843562, XrefRangeEnd = 843566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002EE1 RID: 12001 RVA: 0x000963E8 File Offset: 0x000945E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843566, XrefRangeEnd = 843569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilteringSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x0009642C File Offset: 0x0009462C
		// Note: this type is marked as 'beforefieldinit'.
		static FilteringSettings()
		{
			Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "FilteringSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr);
			FilteringSettings.NativeFieldInfoPtr_m_RenderQueueRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, "m_RenderQueueRange");
			FilteringSettings.NativeFieldInfoPtr_m_LayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, "m_LayerMask");
			FilteringSettings.NativeFieldInfoPtr_m_RenderingLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, "m_RenderingLayerMask");
			FilteringSettings.NativeFieldInfoPtr_m_ExcludeMotionVectorObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, "m_ExcludeMotionVectorObjects");
			FilteringSettings.NativeFieldInfoPtr_m_SortingLayerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, "m_SortingLayerRange");
			FilteringSettings.NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_RenderQueueRange_Int32_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666683);
			FilteringSettings.NativeMethodInfoPtr_set_renderQueueRange_Public_set_Void_RenderQueueRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666684);
			FilteringSettings.NativeMethodInfoPtr_set_layerMask_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666685);
			FilteringSettings.NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666686);
			FilteringSettings.NativeMethodInfoPtr_set_excludeMotionVectorObjects_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666687);
			FilteringSettings.NativeMethodInfoPtr_set_sortingLayerRange_Public_set_Void_SortingLayerRange_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666688);
			FilteringSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FilteringSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666689);
			FilteringSettings.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666690);
			FilteringSettings.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, 100666691);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x00096574 File Offset: 0x00094774
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FilteringSettings>.NativeClassPtr, ref this));
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06002EE4 RID: 12004 RVA: 0x0000386C File Offset: 0x00001A6C
		public static FilteringSettings defaultValue
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x00096604 File Offset: 0x00094804
		public static bool operator ==(FilteringSettings left, FilteringSettings right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x00096620 File Offset: 0x00094820
		public static bool operator !=(FilteringSettings left, FilteringSettings right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001D2D RID: 7469
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderQueueRange;

		// Token: 0x04001D2E RID: 7470
		private static readonly IntPtr NativeFieldInfoPtr_m_LayerMask;

		// Token: 0x04001D2F RID: 7471
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderingLayerMask;

		// Token: 0x04001D30 RID: 7472
		private static readonly IntPtr NativeFieldInfoPtr_m_ExcludeMotionVectorObjects;

		// Token: 0x04001D31 RID: 7473
		private static readonly IntPtr NativeFieldInfoPtr_m_SortingLayerRange;

		// Token: 0x04001D32 RID: 7474
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Nullable_1_RenderQueueRange_Int32_UInt32_Int32_0;

		// Token: 0x04001D33 RID: 7475
		private static readonly IntPtr NativeMethodInfoPtr_set_renderQueueRange_Public_set_Void_RenderQueueRange_0;

		// Token: 0x04001D34 RID: 7476
		private static readonly IntPtr NativeMethodInfoPtr_set_layerMask_Public_set_Void_Int32_0;

		// Token: 0x04001D35 RID: 7477
		private static readonly IntPtr NativeMethodInfoPtr_set_renderingLayerMask_Public_set_Void_UInt32_0;

		// Token: 0x04001D36 RID: 7478
		private static readonly IntPtr NativeMethodInfoPtr_set_excludeMotionVectorObjects_Public_set_Void_Boolean_0;

		// Token: 0x04001D37 RID: 7479
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingLayerRange_Public_set_Void_SortingLayerRange_0;

		// Token: 0x04001D38 RID: 7480
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_FilteringSettings_0;

		// Token: 0x04001D39 RID: 7481
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001D3A RID: 7482
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001D3B RID: 7483
		[FieldOffset(0)]
		public RenderQueueRange m_RenderQueueRange;

		// Token: 0x04001D3C RID: 7484
		[FieldOffset(8)]
		public int m_LayerMask;

		// Token: 0x04001D3D RID: 7485
		[FieldOffset(12)]
		public uint m_RenderingLayerMask;

		// Token: 0x04001D3E RID: 7486
		[FieldOffset(16)]
		public int m_ExcludeMotionVectorObjects;

		// Token: 0x04001D3F RID: 7487
		[FieldOffset(20)]
		public SortingLayerRange m_SortingLayerRange;
	}
}
