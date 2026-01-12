using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000907 RID: 2311
	[StructLayout(2)]
	public struct VisibleReflectionProbe
	{
		// Token: 0x06003138 RID: 12600 RVA: 0x0009F954 File Offset: 0x0009DB54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 845153, RefRangeEnd = 845154, XrefRangeStart = 845149, XrefRangeEnd = 845153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(VisibleReflectionProbe other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleReflectionProbe.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleReflectionProbe_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003139 RID: 12601 RVA: 0x0009F9A8 File Offset: 0x0009DBA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845154, XrefRangeEnd = 845158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleReflectionProbe.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600313A RID: 12602 RVA: 0x0009FA00 File Offset: 0x0009DC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 845158, XrefRangeEnd = 845168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VisibleReflectionProbe.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x0009FA44 File Offset: 0x0009DC44
		// Note: this type is marked as 'beforefieldinit'.
		static VisibleReflectionProbe()
		{
			Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "VisibleReflectionProbe");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr);
			VisibleReflectionProbe.NativeFieldInfoPtr_m_Bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_Bounds");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_LocalToWorldMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_LocalToWorldMatrix");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_HdrData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_HdrData");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_Center = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_Center");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_BlendDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_BlendDistance");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_Importance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_Importance");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_BoxProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_BoxProjection");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_InstanceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_InstanceId");
			VisibleReflectionProbe.NativeFieldInfoPtr_m_TextureId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, "m_TextureId");
			VisibleReflectionProbe.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleReflectionProbe_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, 100666954);
			VisibleReflectionProbe.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, 100666955);
			VisibleReflectionProbe.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, 100666956);
		}

		// Token: 0x0600313C RID: 12604 RVA: 0x0009FB64 File Offset: 0x0009DD64
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<VisibleReflectionProbe>.NativeClassPtr, ref this));
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x0009FB76 File Offset: 0x0009DD76
		public Texture texture
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_TextureId).Cast<Texture>();
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600313E RID: 12606 RVA: 0x0009FB88 File Offset: 0x0009DD88
		public ReflectionProbe reflectionProbe
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_InstanceId).Cast<ReflectionProbe>();
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x0009FB9C File Offset: 0x0009DD9C
		// (set) Token: 0x06003140 RID: 12608 RVA: 0x0009FBB4 File Offset: 0x0009DDB4
		public Bounds bounds
		{
			get
			{
				return this.m_Bounds;
			}
			set
			{
				this.m_Bounds = value;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06003141 RID: 12609 RVA: 0x0009FBC0 File Offset: 0x0009DDC0
		// (set) Token: 0x06003142 RID: 12610 RVA: 0x0009FBD8 File Offset: 0x0009DDD8
		public Matrix4x4 localToWorldMatrix
		{
			get
			{
				return this.m_LocalToWorldMatrix;
			}
			set
			{
				this.m_LocalToWorldMatrix = value;
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x0009FBE4 File Offset: 0x0009DDE4
		// (set) Token: 0x06003144 RID: 12612 RVA: 0x0009FBFC File Offset: 0x0009DDFC
		public Vector4 hdrData
		{
			get
			{
				return this.m_HdrData;
			}
			set
			{
				this.m_HdrData = value;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x0009FC08 File Offset: 0x0009DE08
		// (set) Token: 0x06003146 RID: 12614 RVA: 0x0009FC20 File Offset: 0x0009DE20
		public Vector3 center
		{
			get
			{
				return this.m_Center;
			}
			set
			{
				this.m_Center = value;
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x0009FC2C File Offset: 0x0009DE2C
		// (set) Token: 0x06003148 RID: 12616 RVA: 0x0009FC44 File Offset: 0x0009DE44
		public float blendDistance
		{
			get
			{
				return this.m_BlendDistance;
			}
			set
			{
				this.m_BlendDistance = value;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06003149 RID: 12617 RVA: 0x0009FC50 File Offset: 0x0009DE50
		// (set) Token: 0x0600314A RID: 12618 RVA: 0x0009FC68 File Offset: 0x0009DE68
		public int importance
		{
			get
			{
				return this.m_Importance;
			}
			set
			{
				this.m_Importance = value;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600314B RID: 12619 RVA: 0x0009FC74 File Offset: 0x0009DE74
		// (set) Token: 0x0600314C RID: 12620 RVA: 0x0009FC91 File Offset: 0x0009DE91
		public bool isBoxProjection
		{
			get
			{
				return Convert.ToBoolean(this.m_BoxProjection);
			}
			set
			{
				this.m_BoxProjection = Convert.ToInt32(value);
			}
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x0009FCA0 File Offset: 0x0009DEA0
		public static bool operator ==(VisibleReflectionProbe left, VisibleReflectionProbe right)
		{
			return left.Equals(right);
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x0009FCBC File Offset: 0x0009DEBC
		public static bool operator !=(VisibleReflectionProbe left, VisibleReflectionProbe right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001F3A RID: 7994
		private static readonly IntPtr NativeFieldInfoPtr_m_Bounds;

		// Token: 0x04001F3B RID: 7995
		private static readonly IntPtr NativeFieldInfoPtr_m_LocalToWorldMatrix;

		// Token: 0x04001F3C RID: 7996
		private static readonly IntPtr NativeFieldInfoPtr_m_HdrData;

		// Token: 0x04001F3D RID: 7997
		private static readonly IntPtr NativeFieldInfoPtr_m_Center;

		// Token: 0x04001F3E RID: 7998
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendDistance;

		// Token: 0x04001F3F RID: 7999
		private static readonly IntPtr NativeFieldInfoPtr_m_Importance;

		// Token: 0x04001F40 RID: 8000
		private static readonly IntPtr NativeFieldInfoPtr_m_BoxProjection;

		// Token: 0x04001F41 RID: 8001
		private static readonly IntPtr NativeFieldInfoPtr_m_InstanceId;

		// Token: 0x04001F42 RID: 8002
		private static readonly IntPtr NativeFieldInfoPtr_m_TextureId;

		// Token: 0x04001F43 RID: 8003
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_VisibleReflectionProbe_0;

		// Token: 0x04001F44 RID: 8004
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001F45 RID: 8005
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001F46 RID: 8006
		[FieldOffset(0)]
		public Bounds m_Bounds;

		// Token: 0x04001F47 RID: 8007
		[FieldOffset(24)]
		public Matrix4x4 m_LocalToWorldMatrix;

		// Token: 0x04001F48 RID: 8008
		[FieldOffset(88)]
		public Vector4 m_HdrData;

		// Token: 0x04001F49 RID: 8009
		[FieldOffset(104)]
		public Vector3 m_Center;

		// Token: 0x04001F4A RID: 8010
		[FieldOffset(116)]
		public float m_BlendDistance;

		// Token: 0x04001F4B RID: 8011
		[FieldOffset(120)]
		public int m_Importance;

		// Token: 0x04001F4C RID: 8012
		[FieldOffset(124)]
		public int m_BoxProjection;

		// Token: 0x04001F4D RID: 8013
		[FieldOffset(128)]
		public int m_InstanceId;

		// Token: 0x04001F4E RID: 8014
		[FieldOffset(132)]
		public int m_TextureId;
	}
}
