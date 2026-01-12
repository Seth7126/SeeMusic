using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008CA RID: 2250
	[StructLayout(2)]
	public struct CameraProperties
	{
		// Token: 0x06002E2F RID: 11823 RVA: 0x00093494 File Offset: 0x00091694
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 843202, RefRangeEnd = 843205, XrefRangeStart = 843202, XrefRangeEnd = 843202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Plane GetShadowCullingPlane(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraProperties.NativeMethodInfoPtr_GetShadowCullingPlane_Public_Plane_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x000934E8 File Offset: 0x000916E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 843205, RefRangeEnd = 843208, XrefRangeStart = 843205, XrefRangeEnd = 843205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Plane GetCameraCullingPlane(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraProperties.NativeMethodInfoPtr_GetCameraCullingPlane_Public_Plane_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0009353C File Offset: 0x0009173C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843238, RefRangeEnd = 843239, XrefRangeStart = 843208, XrefRangeEnd = 843238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(CameraProperties other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraProperties.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraProperties_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x00093590 File Offset: 0x00091790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 843239, XrefRangeEnd = 843243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraProperties.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x000935E8 File Offset: 0x000917E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 843288, RefRangeEnd = 843289, XrefRangeStart = 843243, XrefRangeEnd = 843288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraProperties.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0009362C File Offset: 0x0009182C
		// Note: this type is marked as 'beforefieldinit'.
		static CameraProperties()
		{
			Il2CppClassPointerStore<CameraProperties>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "CameraProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr);
			CameraProperties.NativeFieldInfoPtr_screenRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "screenRect");
			CameraProperties.NativeFieldInfoPtr_viewDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "viewDir");
			CameraProperties.NativeFieldInfoPtr_projectionNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "projectionNear");
			CameraProperties.NativeFieldInfoPtr_projectionFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "projectionFar");
			CameraProperties.NativeFieldInfoPtr_cameraNear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraNear");
			CameraProperties.NativeFieldInfoPtr_cameraFar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraFar");
			CameraProperties.NativeFieldInfoPtr_cameraAspect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraAspect");
			CameraProperties.NativeFieldInfoPtr_cameraToWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraToWorld");
			CameraProperties.NativeFieldInfoPtr_actualWorldToClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "actualWorldToClip");
			CameraProperties.NativeFieldInfoPtr_cameraClipToWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraClipToWorld");
			CameraProperties.NativeFieldInfoPtr_cameraWorldToClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraWorldToClip");
			CameraProperties.NativeFieldInfoPtr_implicitProjection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "implicitProjection");
			CameraProperties.NativeFieldInfoPtr_stereoWorldToClipLeft = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "stereoWorldToClipLeft");
			CameraProperties.NativeFieldInfoPtr_stereoWorldToClipRight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "stereoWorldToClipRight");
			CameraProperties.NativeFieldInfoPtr_worldToCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "worldToCamera");
			CameraProperties.NativeFieldInfoPtr_up = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "up");
			CameraProperties.NativeFieldInfoPtr_right = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "right");
			CameraProperties.NativeFieldInfoPtr_transformDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "transformDirection");
			CameraProperties.NativeFieldInfoPtr_cameraEuler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraEuler");
			CameraProperties.NativeFieldInfoPtr_velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "velocity");
			CameraProperties.NativeFieldInfoPtr_farPlaneWorldSpaceLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "farPlaneWorldSpaceLength");
			CameraProperties.NativeFieldInfoPtr_rendererCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "rendererCount");
			CameraProperties.NativeFieldInfoPtr_m_ShadowCullPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "m_ShadowCullPlanes");
			CameraProperties.NativeFieldInfoPtr_m_CameraCullPlanes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "m_CameraCullPlanes");
			CameraProperties.NativeFieldInfoPtr_baseFarDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "baseFarDistance");
			CameraProperties.NativeFieldInfoPtr_shadowCullCenter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "shadowCullCenter");
			CameraProperties.NativeFieldInfoPtr_layerCullDistances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "layerCullDistances");
			CameraProperties.NativeFieldInfoPtr_layerCullSpherical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "layerCullSpherical");
			CameraProperties.NativeFieldInfoPtr_coreCameraValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "coreCameraValues");
			CameraProperties.NativeFieldInfoPtr_cameraType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "cameraType");
			CameraProperties.NativeFieldInfoPtr_projectionIsOblique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "projectionIsOblique");
			CameraProperties.NativeFieldInfoPtr_isImplicitProjectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "isImplicitProjectionMatrix");
			CameraProperties.NativeMethodInfoPtr_GetShadowCullingPlane_Public_Plane_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, 100666617);
			CameraProperties.NativeMethodInfoPtr_GetCameraCullingPlane_Public_Plane_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, 100666618);
			CameraProperties.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraProperties_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, 100666619);
			CameraProperties.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, 100666620);
			CameraProperties.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, 100666621);
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x00093940 File Offset: 0x00091B40
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, ref this));
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetShadowCullingPlane(int index, Plane plane)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x0000386C File Offset: 0x00001A6C
		public void SetCameraCullingPlane(int index, Plane plane)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x00093954 File Offset: 0x00091B54
		public static bool operator ==(CameraProperties left, CameraProperties right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x00093970 File Offset: 0x00091B70
		public static bool operator !=(CameraProperties left, CameraProperties right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001C31 RID: 7217
		private static readonly IntPtr NativeFieldInfoPtr_screenRect;

		// Token: 0x04001C32 RID: 7218
		private static readonly IntPtr NativeFieldInfoPtr_viewDir;

		// Token: 0x04001C33 RID: 7219
		private static readonly IntPtr NativeFieldInfoPtr_projectionNear;

		// Token: 0x04001C34 RID: 7220
		private static readonly IntPtr NativeFieldInfoPtr_projectionFar;

		// Token: 0x04001C35 RID: 7221
		private static readonly IntPtr NativeFieldInfoPtr_cameraNear;

		// Token: 0x04001C36 RID: 7222
		private static readonly IntPtr NativeFieldInfoPtr_cameraFar;

		// Token: 0x04001C37 RID: 7223
		private static readonly IntPtr NativeFieldInfoPtr_cameraAspect;

		// Token: 0x04001C38 RID: 7224
		private static readonly IntPtr NativeFieldInfoPtr_cameraToWorld;

		// Token: 0x04001C39 RID: 7225
		private static readonly IntPtr NativeFieldInfoPtr_actualWorldToClip;

		// Token: 0x04001C3A RID: 7226
		private static readonly IntPtr NativeFieldInfoPtr_cameraClipToWorld;

		// Token: 0x04001C3B RID: 7227
		private static readonly IntPtr NativeFieldInfoPtr_cameraWorldToClip;

		// Token: 0x04001C3C RID: 7228
		private static readonly IntPtr NativeFieldInfoPtr_implicitProjection;

		// Token: 0x04001C3D RID: 7229
		private static readonly IntPtr NativeFieldInfoPtr_stereoWorldToClipLeft;

		// Token: 0x04001C3E RID: 7230
		private static readonly IntPtr NativeFieldInfoPtr_stereoWorldToClipRight;

		// Token: 0x04001C3F RID: 7231
		private static readonly IntPtr NativeFieldInfoPtr_worldToCamera;

		// Token: 0x04001C40 RID: 7232
		private static readonly IntPtr NativeFieldInfoPtr_up;

		// Token: 0x04001C41 RID: 7233
		private static readonly IntPtr NativeFieldInfoPtr_right;

		// Token: 0x04001C42 RID: 7234
		private static readonly IntPtr NativeFieldInfoPtr_transformDirection;

		// Token: 0x04001C43 RID: 7235
		private static readonly IntPtr NativeFieldInfoPtr_cameraEuler;

		// Token: 0x04001C44 RID: 7236
		private static readonly IntPtr NativeFieldInfoPtr_velocity;

		// Token: 0x04001C45 RID: 7237
		private static readonly IntPtr NativeFieldInfoPtr_farPlaneWorldSpaceLength;

		// Token: 0x04001C46 RID: 7238
		private static readonly IntPtr NativeFieldInfoPtr_rendererCount;

		// Token: 0x04001C47 RID: 7239
		private static readonly IntPtr NativeFieldInfoPtr_m_ShadowCullPlanes;

		// Token: 0x04001C48 RID: 7240
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraCullPlanes;

		// Token: 0x04001C49 RID: 7241
		private static readonly IntPtr NativeFieldInfoPtr_baseFarDistance;

		// Token: 0x04001C4A RID: 7242
		private static readonly IntPtr NativeFieldInfoPtr_shadowCullCenter;

		// Token: 0x04001C4B RID: 7243
		private static readonly IntPtr NativeFieldInfoPtr_layerCullDistances;

		// Token: 0x04001C4C RID: 7244
		private static readonly IntPtr NativeFieldInfoPtr_layerCullSpherical;

		// Token: 0x04001C4D RID: 7245
		private static readonly IntPtr NativeFieldInfoPtr_coreCameraValues;

		// Token: 0x04001C4E RID: 7246
		private static readonly IntPtr NativeFieldInfoPtr_cameraType;

		// Token: 0x04001C4F RID: 7247
		private static readonly IntPtr NativeFieldInfoPtr_projectionIsOblique;

		// Token: 0x04001C50 RID: 7248
		private static readonly IntPtr NativeFieldInfoPtr_isImplicitProjectionMatrix;

		// Token: 0x04001C51 RID: 7249
		private static readonly IntPtr NativeMethodInfoPtr_GetShadowCullingPlane_Public_Plane_Int32_0;

		// Token: 0x04001C52 RID: 7250
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraCullingPlane_Public_Plane_Int32_0;

		// Token: 0x04001C53 RID: 7251
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_CameraProperties_0;

		// Token: 0x04001C54 RID: 7252
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001C55 RID: 7253
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001C56 RID: 7254
		[FieldOffset(0)]
		public Rect screenRect;

		// Token: 0x04001C57 RID: 7255
		[FieldOffset(16)]
		public Vector3 viewDir;

		// Token: 0x04001C58 RID: 7256
		[FieldOffset(28)]
		public float projectionNear;

		// Token: 0x04001C59 RID: 7257
		[FieldOffset(32)]
		public float projectionFar;

		// Token: 0x04001C5A RID: 7258
		[FieldOffset(36)]
		public float cameraNear;

		// Token: 0x04001C5B RID: 7259
		[FieldOffset(40)]
		public float cameraFar;

		// Token: 0x04001C5C RID: 7260
		[FieldOffset(44)]
		public float cameraAspect;

		// Token: 0x04001C5D RID: 7261
		[FieldOffset(48)]
		public Matrix4x4 cameraToWorld;

		// Token: 0x04001C5E RID: 7262
		[FieldOffset(112)]
		public Matrix4x4 actualWorldToClip;

		// Token: 0x04001C5F RID: 7263
		[FieldOffset(176)]
		public Matrix4x4 cameraClipToWorld;

		// Token: 0x04001C60 RID: 7264
		[FieldOffset(240)]
		public Matrix4x4 cameraWorldToClip;

		// Token: 0x04001C61 RID: 7265
		[FieldOffset(304)]
		public Matrix4x4 implicitProjection;

		// Token: 0x04001C62 RID: 7266
		[FieldOffset(368)]
		public Matrix4x4 stereoWorldToClipLeft;

		// Token: 0x04001C63 RID: 7267
		[FieldOffset(432)]
		public Matrix4x4 stereoWorldToClipRight;

		// Token: 0x04001C64 RID: 7268
		[FieldOffset(496)]
		public Matrix4x4 worldToCamera;

		// Token: 0x04001C65 RID: 7269
		[FieldOffset(560)]
		public Vector3 up;

		// Token: 0x04001C66 RID: 7270
		[FieldOffset(572)]
		public Vector3 right;

		// Token: 0x04001C67 RID: 7271
		[FieldOffset(584)]
		public Vector3 transformDirection;

		// Token: 0x04001C68 RID: 7272
		[FieldOffset(596)]
		public Vector3 cameraEuler;

		// Token: 0x04001C69 RID: 7273
		[FieldOffset(608)]
		public Vector3 velocity;

		// Token: 0x04001C6A RID: 7274
		[FieldOffset(620)]
		public float farPlaneWorldSpaceLength;

		// Token: 0x04001C6B RID: 7275
		[FieldOffset(624)]
		public uint rendererCount;

		// Token: 0x04001C6C RID: 7276
		[FieldOffset(628)]
		public CameraProperties._m_ShadowCullPlanes_e__FixedBuffer m_ShadowCullPlanes;

		// Token: 0x04001C6D RID: 7277
		[FieldOffset(724)]
		public CameraProperties._m_CameraCullPlanes_e__FixedBuffer m_CameraCullPlanes;

		// Token: 0x04001C6E RID: 7278
		[FieldOffset(820)]
		public float baseFarDistance;

		// Token: 0x04001C6F RID: 7279
		[FieldOffset(824)]
		public Vector3 shadowCullCenter;

		// Token: 0x04001C70 RID: 7280
		[FieldOffset(836)]
		public CameraProperties._layerCullDistances_e__FixedBuffer layerCullDistances;

		// Token: 0x04001C71 RID: 7281
		[FieldOffset(964)]
		public int layerCullSpherical;

		// Token: 0x04001C72 RID: 7282
		[FieldOffset(968)]
		public CoreCameraValues coreCameraValues;

		// Token: 0x04001C73 RID: 7283
		[FieldOffset(980)]
		public uint cameraType;

		// Token: 0x04001C74 RID: 7284
		[FieldOffset(984)]
		public int projectionIsOblique;

		// Token: 0x04001C75 RID: 7285
		[FieldOffset(988)]
		public int isImplicitProjectionMatrix;

		// Token: 0x04001C76 RID: 7286
		public const int k_NumLayers = 32;

		// Token: 0x04001C77 RID: 7287
		public const int k_PlaneCount = 6;

		// Token: 0x020008CB RID: 2251
		[ObfuscatedName("UnityEngine.Rendering.CameraProperties/<m_ShadowCullPlanes>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _m_ShadowCullPlanes_e__FixedBuffer
		{
			// Token: 0x06002E3A RID: 11834 RVA: 0x0009398D File Offset: 0x00091B8D
			// Note: this type is marked as 'beforefieldinit'.
			static _m_ShadowCullPlanes_e__FixedBuffer()
			{
				Il2CppClassPointerStore<CameraProperties._m_ShadowCullPlanes_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "<m_ShadowCullPlanes>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraProperties._m_ShadowCullPlanes_e__FixedBuffer>.NativeClassPtr);
				CameraProperties._m_ShadowCullPlanes_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties._m_ShadowCullPlanes_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002E3B RID: 11835 RVA: 0x000939C1 File Offset: 0x00091BC1
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraProperties._m_ShadowCullPlanes_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001C78 RID: 7288
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001C79 RID: 7289
			[FieldOffset(0)]
			public byte FixedElementField;
		}

		// Token: 0x020008CC RID: 2252
		[ObfuscatedName("UnityEngine.Rendering.CameraProperties/<m_CameraCullPlanes>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _m_CameraCullPlanes_e__FixedBuffer
		{
			// Token: 0x06002E3C RID: 11836 RVA: 0x000939D3 File Offset: 0x00091BD3
			// Note: this type is marked as 'beforefieldinit'.
			static _m_CameraCullPlanes_e__FixedBuffer()
			{
				Il2CppClassPointerStore<CameraProperties._m_CameraCullPlanes_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "<m_CameraCullPlanes>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraProperties._m_CameraCullPlanes_e__FixedBuffer>.NativeClassPtr);
				CameraProperties._m_CameraCullPlanes_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties._m_CameraCullPlanes_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002E3D RID: 11837 RVA: 0x00093A07 File Offset: 0x00091C07
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraProperties._m_CameraCullPlanes_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001C7A RID: 7290
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001C7B RID: 7291
			[FieldOffset(0)]
			public byte FixedElementField;
		}

		// Token: 0x020008CD RID: 2253
		[ObfuscatedName("UnityEngine.Rendering.CameraProperties/<layerCullDistances>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _layerCullDistances_e__FixedBuffer
		{
			// Token: 0x06002E3E RID: 11838 RVA: 0x00093A19 File Offset: 0x00091C19
			// Note: this type is marked as 'beforefieldinit'.
			static _layerCullDistances_e__FixedBuffer()
			{
				Il2CppClassPointerStore<CameraProperties._layerCullDistances_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CameraProperties>.NativeClassPtr, "<layerCullDistances>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraProperties._layerCullDistances_e__FixedBuffer>.NativeClassPtr);
				CameraProperties._layerCullDistances_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraProperties._layerCullDistances_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x06002E3F RID: 11839 RVA: 0x00093A4D File Offset: 0x00091C4D
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CameraProperties._layerCullDistances_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04001C7C RID: 7292
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04001C7D RID: 7293
			[FieldOffset(0)]
			public float FixedElementField;
		}

		// Token: 0x020008CE RID: 2254
		public struct <m_ShadowCullPlanes>e__FixedBuffer
		{
		}

		// Token: 0x020008CF RID: 2255
		public struct <m_CameraCullPlanes>e__FixedBuffer
		{
		}

		// Token: 0x020008D0 RID: 2256
		public struct <layerCullDistances>e__FixedBuffer
		{
		}
	}
}
