using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000905 RID: 2309
	[StructLayout(2)]
	public struct VisibleLight
	{
		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x0009F3F8 File Offset: 0x0009D5F8
		public unsafe Light light
		{
			[CallerCount(58)]
			[CachedScanResults(RefRangeStart = 845024, RefRangeEnd = 845082, XrefRangeStart = 845018, XrefRangeEnd = 845024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_light_Public_get_Light_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Light>(intPtr3) : null;
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06003121 RID: 12577 RVA: 0x0009F440 File Offset: 0x0009D640
		// (set) Token: 0x0600312B RID: 12587 RVA: 0x0009F81A File Offset: 0x0009DA1A
		public unsafe LightType lightType
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_lightType_Public_get_LightType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_LightType = value;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06003122 RID: 12578 RVA: 0x0009F484 File Offset: 0x0009D684
		// (set) Token: 0x0600312C RID: 12588 RVA: 0x0009F824 File Offset: 0x0009DA24
		public unsafe Color finalColor
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 845082, RefRangeEnd = 845090, XrefRangeStart = 845082, XrefRangeEnd = 845082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_finalColor_Public_get_Color_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_FinalColor = value;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x0009F4C8 File Offset: 0x0009D6C8
		// (set) Token: 0x0600312F RID: 12591 RVA: 0x0009F852 File Offset: 0x0009DA52
		public unsafe Matrix4x4 localToWorldMatrix
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 845090, RefRangeEnd = 845103, XrefRangeStart = 845090, XrefRangeEnd = 845090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_LocalToWorldMatrix = value;
			}
		}

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06003124 RID: 12580 RVA: 0x0009F50C File Offset: 0x0009D70C
		// (set) Token: 0x06003130 RID: 12592 RVA: 0x0009F85C File Offset: 0x0009DA5C
		public unsafe float range
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 845103, RefRangeEnd = 845121, XrefRangeStart = 845103, XrefRangeEnd = 845103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_range_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Range = value;
			}
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06003125 RID: 12581 RVA: 0x0009F550 File Offset: 0x0009D750
		// (set) Token: 0x06003131 RID: 12593 RVA: 0x0009F866 File Offset: 0x0009DA66
		public unsafe float spotAngle
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 845121, RefRangeEnd = 845127, XrefRangeStart = 845121, XrefRangeEnd = 845121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_SpotAngle = value;
			}
		}

		// Token: 0x06003126 RID: 12582 RVA: 0x0009F594 File Offset: 0x0009D794
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845136, RefRangeEnd = 845137, XrefRangeStart = 845127, XrefRangeEnd = 845136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(VisibleLight other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleLight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003127 RID: 12583 RVA: 0x0009F5E8 File Offset: 0x0009D7E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845137, XrefRangeEnd = 845141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003128 RID: 12584 RVA: 0x0009F640 File Offset: 0x0009D840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845141, XrefRangeEnd = 845149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleLight.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003129 RID: 12585 RVA: 0x0009F684 File Offset: 0x0009D884
		// Note: this type is marked as 'beforefieldinit'.
		static VisibleLight()
		{
			Il2CppClassPointerStore<VisibleLight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "VisibleLight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr);
			VisibleLight.NativeFieldInfoPtr_m_LightType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_LightType");
			VisibleLight.NativeFieldInfoPtr_m_FinalColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_FinalColor");
			VisibleLight.NativeFieldInfoPtr_m_ScreenRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_ScreenRect");
			VisibleLight.NativeFieldInfoPtr_m_LocalToWorldMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_LocalToWorldMatrix");
			VisibleLight.NativeFieldInfoPtr_m_Range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_Range");
			VisibleLight.NativeFieldInfoPtr_m_SpotAngle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_SpotAngle");
			VisibleLight.NativeFieldInfoPtr_m_InstanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_InstanceId");
			VisibleLight.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, "m_Flags");
			VisibleLight.NativeMethodInfoPtr_get_light_Public_get_Light_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666945);
			VisibleLight.NativeMethodInfoPtr_get_lightType_Public_get_LightType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666946);
			VisibleLight.NativeMethodInfoPtr_get_finalColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666947);
			VisibleLight.NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666948);
			VisibleLight.NativeMethodInfoPtr_get_range_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666949);
			VisibleLight.NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666950);
			VisibleLight.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666951);
			VisibleLight.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666952);
			VisibleLight.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, 100666953);
		}

		// Token: 0x0600312A RID: 12586 RVA: 0x0009F808 File Offset: 0x0009DA08
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VisibleLight>.NativeClassPtr, ref this));
		}

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x0600312D RID: 12589 RVA: 0x0009F830 File Offset: 0x0009DA30
		// (set) Token: 0x0600312E RID: 12590 RVA: 0x0009F848 File Offset: 0x0009DA48
		public Rect screenRect
		{
			get
			{
				return this.m_ScreenRect;
			}
			set
			{
				this.m_ScreenRect = value;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06003132 RID: 12594 RVA: 0x0009F870 File Offset: 0x0009DA70
		// (set) Token: 0x06003133 RID: 12595 RVA: 0x0009F890 File Offset: 0x0009DA90
		public bool intersectsNearPlane
		{
			get
			{
				return (this.m_Flags & VisibleLightFlags.IntersectsNearPlane) > (VisibleLightFlags)0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= VisibleLightFlags.IntersectsNearPlane;
				}
				else
				{
					this.m_Flags &= ~VisibleLightFlags.IntersectsNearPlane;
				}
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06003134 RID: 12596 RVA: 0x0009F8C4 File Offset: 0x0009DAC4
		// (set) Token: 0x06003135 RID: 12597 RVA: 0x0009F8E4 File Offset: 0x0009DAE4
		public bool intersectsFarPlane
		{
			get
			{
				return (this.m_Flags & VisibleLightFlags.IntersectsFarPlane) > (VisibleLightFlags)0;
			}
			set
			{
				if (value)
				{
					this.m_Flags |= VisibleLightFlags.IntersectsFarPlane;
				}
				else
				{
					this.m_Flags &= ~VisibleLightFlags.IntersectsFarPlane;
				}
			}
		}

		// Token: 0x06003136 RID: 12598 RVA: 0x0009F918 File Offset: 0x0009DB18
		public static bool operator ==(VisibleLight left, VisibleLight right)
		{
			return left.Equals(right);
		}

		// Token: 0x06003137 RID: 12599 RVA: 0x0009F934 File Offset: 0x0009DB34
		public static bool operator !=(VisibleLight left, VisibleLight right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001F1E RID: 7966
		private static readonly IntPtr NativeFieldInfoPtr_m_LightType;

		// Token: 0x04001F1F RID: 7967
		private static readonly IntPtr NativeFieldInfoPtr_m_FinalColor;

		// Token: 0x04001F20 RID: 7968
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenRect;

		// Token: 0x04001F21 RID: 7969
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalToWorldMatrix;

		// Token: 0x04001F22 RID: 7970
		private static readonly IntPtr NativeFieldInfoPtr_m_Range;

		// Token: 0x04001F23 RID: 7971
		private static readonly IntPtr NativeFieldInfoPtr_m_SpotAngle;

		// Token: 0x04001F24 RID: 7972
		private static readonly IntPtr NativeFieldInfoPtr_m_InstanceId;

		// Token: 0x04001F25 RID: 7973
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x04001F26 RID: 7974
		private static readonly IntPtr NativeMethodInfoPtr_get_light_Public_get_Light_0;

		// Token: 0x04001F27 RID: 7975
		private static readonly IntPtr NativeMethodInfoPtr_get_lightType_Public_get_LightType_0;

		// Token: 0x04001F28 RID: 7976
		private static readonly IntPtr NativeMethodInfoPtr_get_finalColor_Public_get_Color_0;

		// Token: 0x04001F29 RID: 7977
		private static readonly IntPtr NativeMethodInfoPtr_get_localToWorldMatrix_Public_get_Matrix4x4_0;

		// Token: 0x04001F2A RID: 7978
		private static readonly IntPtr NativeMethodInfoPtr_get_range_Public_get_Single_0;

		// Token: 0x04001F2B RID: 7979
		private static readonly IntPtr NativeMethodInfoPtr_get_spotAngle_Public_get_Single_0;

		// Token: 0x04001F2C RID: 7980
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleLight_0;

		// Token: 0x04001F2D RID: 7981
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001F2E RID: 7982
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001F2F RID: 7983
		[FieldOffset(0)]
		public LightType m_LightType;

		// Token: 0x04001F30 RID: 7984
		[FieldOffset(4)]
		public Color m_FinalColor;

		// Token: 0x04001F31 RID: 7985
		[FieldOffset(20)]
		public Rect m_ScreenRect;

		// Token: 0x04001F32 RID: 7986
		[FieldOffset(36)]
		public Matrix4x4 m_LocalToWorldMatrix;

		// Token: 0x04001F33 RID: 7987
		[FieldOffset(100)]
		public float m_Range;

		// Token: 0x04001F34 RID: 7988
		[FieldOffset(104)]
		public float m_SpotAngle;

		// Token: 0x04001F35 RID: 7989
		[FieldOffset(108)]
		public int m_InstanceId;

		// Token: 0x04001F36 RID: 7990
		[FieldOffset(112)]
		public VisibleLightFlags m_Flags;
	}
}
