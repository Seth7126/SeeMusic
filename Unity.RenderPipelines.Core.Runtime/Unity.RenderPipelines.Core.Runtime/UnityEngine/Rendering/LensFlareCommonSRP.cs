using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x02000102 RID: 258
	public sealed class LensFlareCommonSRP : Object
	{
		// Token: 0x06000C03 RID: 3075 RVA: 0x00039448 File Offset: 0x00037648
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LensFlareCommonSRP()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x00039494 File Offset: 0x00037694
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931367, RefRangeEnd = 931368, XrefRangeStart = 931346, XrefRangeEnd = 931367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_Initialize_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x000394C8 File Offset: 0x000376C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931381, RefRangeEnd = 931382, XrefRangeStart = 931368, XrefRangeEnd = 931381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x000394FC File Offset: 0x000376FC
		public unsafe static LensFlareCommonSRP Instance
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 931407, RefRangeEnd = 931416, XrefRangeStart = 931382, XrefRangeEnd = 931407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_get_Instance_Public_Static_get_LensFlareCommonSRP_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LensFlareCommonSRP>(intPtr3) : null;
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00039544 File Offset: 0x00037744
		public unsafe List<LensFlareComponentSRP> Data
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931416, XrefRangeEnd = 931420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_get_Data_Private_get_List_1_LensFlareComponentSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<LensFlareComponentSRP>>(intPtr3) : null;
			}
		}

		// Token: 0x06000C08 RID: 3080 RVA: 0x0003959C File Offset: 0x0003779C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931420, XrefRangeEnd = 931424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<LensFlareComponentSRP> GetData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_GetData_Public_List_1_LensFlareComponentSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<LensFlareComponentSRP>>(intPtr3) : null;
		}

		// Token: 0x06000C09 RID: 3081 RVA: 0x000395F4 File Offset: 0x000377F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 931429, RefRangeEnd = 931432, XrefRangeStart = 931424, XrefRangeEnd = 931429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C0A RID: 3082 RVA: 0x00039644 File Offset: 0x00037844
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 931444, RefRangeEnd = 931447, XrefRangeStart = 931432, XrefRangeEnd = 931444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddData(LensFlareComponentSRP newData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_AddData_Public_Void_LensFlareComponentSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C0B RID: 3083 RVA: 0x000396A0 File Offset: 0x000378A0
		[CallerCount(0)]
		public unsafe static float ShapeAttenuationPointLight()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationPointLight_Public_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x000396E4 File Offset: 0x000378E4
		[CallerCount(0)]
		public unsafe static float ShapeAttenuationDirLight(Vector3 forward, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationDirLight_Public_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0003974C File Offset: 0x0003794C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931447, XrefRangeEnd = 931450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ShapeAttenuationSpotConeLight(Vector3 forward, Vector3 wo, float spotAngle, float innerSpotPercent01)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spotAngle;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref innerSpotPercent01;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotConeLight_Public_Static_Single_Vector3_Vector3_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x000397D8 File Offset: 0x000379D8
		[CallerCount(0)]
		public unsafe static float ShapeAttenuationSpotBoxLight(Vector3 forward, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotBoxLight_Public_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x00039840 File Offset: 0x00037A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931450, XrefRangeEnd = 931453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ShapeAttenuationSpotPyramidLight(Vector3 forward, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotPyramidLight_Public_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x000398A8 File Offset: 0x00037AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931453, XrefRangeEnd = 931470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ShapeAttenuationAreaTubeLight(Vector3 lightPositionWS, Vector3 lightSide, float lightWidth, Camera cam)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lightPositionWS;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightSide;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lightWidth;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaTubeLight_Public_Static_Single_Vector3_Vector3_Single_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C11 RID: 3089 RVA: 0x0003993C File Offset: 0x00037B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931470, XrefRangeEnd = 931473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ShapeAttenuationAreaRectangleLight(Vector3 forward, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaRectangleLight_Public_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C12 RID: 3090 RVA: 0x000399A4 File Offset: 0x00037BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931473, XrefRangeEnd = 931476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ShapeAttenuationAreaDiscLight(Vector3 forward, Vector3 wo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref forward;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaDiscLight_Public_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x00039A0C File Offset: 0x00037C0C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 931490, RefRangeEnd = 931495, XrefRangeStart = 931476, XrefRangeEnd = 931490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector4 GetFlareData0(Vector2 screenPos, Vector2 translationScale, Vector2 rayOff0, Vector2 vLocalScreenRatio, float angleDeg, float position, float angularOffset, Vector2 positionOffset, bool autoRotate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref translationScale;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayOff0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vLocalScreenRatio;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref angleDeg;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref angularOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionOffset;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref autoRotate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_GetFlareData0_Public_Static_Vector4_Vector2_Vector2_Vector2_Vector2_Single_Single_Single_Vector2_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C14 RID: 3092 RVA: 0x00039AF8 File Offset: 0x00037CF8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 931495, RefRangeEnd = 931498, XrefRangeStart = 931495, XrefRangeEnd = 931495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetLensFlareRayOffset(Vector2 screenPos, float position, float globalCos0, float globalSin0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref globalCos0;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref globalSin0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_GetLensFlareRayOffset_Private_Static_Vector2_Vector2_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x00039B84 File Offset: 0x00037D84
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 931505, RefRangeEnd = 931511, XrefRangeStart = 931498, XrefRangeEnd = 931505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 WorldToViewport(Camera camera, bool isLocalLight, bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 positionWS)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLocalLight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCameraRelative;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewProjMatrix;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionWS;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewport_Private_Static_Vector3_Camera_Boolean_Boolean_Matrix4x4_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x00039C28 File Offset: 0x00037E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931511, XrefRangeEnd = 931512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 WorldToViewportLocal(bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 cameraPosWS, Vector3 positionWS)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isCameraRelative;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewProjMatrix;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPosWS;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionWS;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewportLocal_Private_Static_Vector3_Boolean_Matrix4x4_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x00039CB4 File Offset: 0x00037EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931512, XrefRangeEnd = 931516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 WorldToViewportDistance(Camera cam, Vector3 positionWS)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref positionWS;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewportDistance_Private_Static_Vector3_Camera_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x00039D20 File Offset: 0x00037F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931516, XrefRangeEnd = 931649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ComputeOcclusion(Material lensFlareShader, LensFlareCommonSRP lensFlares, Camera cam, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, int _FlareOcclusionTex, int _FlareOcclusionIndex, int _FlareTex, int _FlareColorValue, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)22) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lensFlareShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lensFlares);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualWidth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualHeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usePanini;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniDistance;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniCropToFit;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCameraRelative;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPositionWS;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewProjMatrix;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref taaEnabled;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareOcclusionTex;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareOcclusionIndex;
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareTex;
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareColorValue;
			ptr[checked(unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData0;
			ptr[checked(unchecked((UIntPtr)18) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData1;
			ptr[checked(unchecked((UIntPtr)19) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData2;
			ptr[checked(unchecked((UIntPtr)20) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData3;
			ptr[checked(unchecked((UIntPtr)21) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_ComputeOcclusion_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x00039F18 File Offset: 0x00038118
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 931927, RefRangeEnd = 931928, XrefRangeStart = 931649, XrefRangeEnd = 931927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoLensFlareDataDrivenCommon(Material lensFlareShader, LensFlareCommonSRP lensFlares, Camera cam, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, float> GetLensFlareLightAttenuation, int _FlareOcclusionTex, int _FlareOcclusionIndex, int _FlareTex, int _FlareColorValue, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4, bool debugView)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)24) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lensFlareShader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lensFlares);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cam);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualWidth;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualHeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref usePanini;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniDistance;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniCropToFit;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCameraRelative;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraPositionWS;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref viewProjMatrix;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref colorBuffer;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(GetLensFlareLightAttenuation);
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareOcclusionTex;
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareOcclusionIndex;
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareTex;
			ptr[checked(unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareColorValue;
			ptr[checked(unchecked((UIntPtr)18) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData0;
			ptr[checked(unchecked((UIntPtr)19) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData1;
			ptr[checked(unchecked((UIntPtr)20) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData2;
			ptr[checked(unchecked((UIntPtr)21) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData3;
			ptr[checked(unchecked((UIntPtr)22) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _FlareData4;
			ptr[checked(unchecked((UIntPtr)23) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref debugView;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_DoLensFlareDataDrivenCommon_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_RenderTargetIdentifier_Func_4_Light_Camera_Vector3_Single_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0003A13C File Offset: 0x0003833C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 931941, RefRangeEnd = 931945, XrefRangeStart = 931928, XrefRangeEnd = 931941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveData(LensFlareComponentSRP data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_RemoveData_Public_Void_LensFlareComponentSRP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0003A198 File Offset: 0x00038398
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 931958, RefRangeEnd = 931960, XrefRangeStart = 931945, XrefRangeEnd = 931958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 DoPaniniProjection(Vector2 screenPos, float actualWidth, float actualHeight, float fieldOfView, float paniniProjectionCropToFit, float paniniProjectionDistance)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualWidth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fieldOfView;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniProjectionCropToFit;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref paniniProjectionDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_DoPaniniProjection_Private_Static_Vector2_Vector2_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0003A24C File Offset: 0x0003844C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931960, XrefRangeEnd = 931961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 CalcViewExtents(float actualWidth, float actualHeight, float fieldOfView)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actualWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualHeight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fieldOfView;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_CalcViewExtents_Private_Static_Vector2_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0003A2C8 File Offset: 0x000384C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931961, XrefRangeEnd = 931967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 CalcCropExtents(float actualWidth, float actualHeight, float fieldOfView, float d)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actualWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualHeight;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fieldOfView;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_CalcCropExtents_Private_Static_Vector2_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0003A354 File Offset: 0x00038554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931967, XrefRangeEnd = 931969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 Panini_Generic_Inv(Vector2 projPos, float d)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref projPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr_Panini_Generic_Inv_Private_Static_Vector2_Vector2_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x0003A3BC File Offset: 0x000385BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931969, XrefRangeEnd = 931970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float _ShapeAttenuationAreaTubeLight_g__Fpo_23_0(float d, float l)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref l;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fpo_23_0_Internal_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0003A424 File Offset: 0x00038624
		[CallerCount(0)]
		public unsafe static float _ShapeAttenuationAreaTubeLight_g__Fwt_23_1(float d, float l)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref l;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fwt_23_1_Internal_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x0003A48C File Offset: 0x0003868C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 931982, RefRangeEnd = 931984, XrefRangeStart = 931970, XrefRangeEnd = 931982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float _ShapeAttenuationAreaTubeLight_g__DiffLineIntegral_23_2(Vector3 p1, Vector3 p2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref p2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__DiffLineIntegral_23_2_Internal_Static_Single_Vector3_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C22 RID: 3106 RVA: 0x0003A4F4 File Offset: 0x000386F4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 931998, RefRangeEnd = 932002, XrefRangeStart = 931984, XrefRangeEnd = 931998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 _DoLensFlareDataDrivenCommon_g__ComputeLocalSize_32_0(Vector2 rayOff, Vector2 rayOff0, Vector2 curSize, AnimationCurve distortionCurve, ref LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique A_4, ref LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique A_5)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rayOff;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rayOff0;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref curSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(distortionCurve);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_4);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &A_5;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__ComputeLocalSize_32_0_Internal_Static_Vector2_Vector2_Vector2_Vector2_AnimationCurve_byref_ValueTypeCompilerGeneratedNPrivateSealedLeelUnique_byref_ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0003A5B4 File Offset: 0x000387B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 932002, XrefRangeEnd = 932003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float _DoLensFlareDataDrivenCommon_g__RandomRange_32_1(float min, float max)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref min;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LensFlareCommonSRP.NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__RandomRange_32_1_Internal_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C24 RID: 3108 RVA: 0x0003A61C File Offset: 0x0003881C
		// Note: this type is marked as 'beforefieldinit'.
		static LensFlareCommonSRP()
		{
			Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "LensFlareCommonSRP");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr);
			LensFlareCommonSRP.NativeFieldInfoPtr_m_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "m_Instance");
			LensFlareCommonSRP.NativeFieldInfoPtr_m_Padlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "m_Padlock");
			LensFlareCommonSRP.NativeFieldInfoPtr_m_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "m_Data");
			LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "maxLensFlareWithOcclusion");
			LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusionTemporalSample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "maxLensFlareWithOcclusionTemporalSample");
			LensFlareCommonSRP.NativeFieldInfoPtr_mergeNeeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "mergeNeeded");
			LensFlareCommonSRP.NativeFieldInfoPtr_occlusionRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "occlusionRT");
			LensFlareCommonSRP.NativeFieldInfoPtr_frameIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "frameIdx");
			LensFlareCommonSRP.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664535);
			LensFlareCommonSRP.NativeMethodInfoPtr_Initialize_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664536);
			LensFlareCommonSRP.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664537);
			LensFlareCommonSRP.NativeMethodInfoPtr_get_Instance_Public_Static_get_LensFlareCommonSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664538);
			LensFlareCommonSRP.NativeMethodInfoPtr_get_Data_Private_get_List_1_LensFlareComponentSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664539);
			LensFlareCommonSRP.NativeMethodInfoPtr_GetData_Public_List_1_LensFlareComponentSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664540);
			LensFlareCommonSRP.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664541);
			LensFlareCommonSRP.NativeMethodInfoPtr_AddData_Public_Void_LensFlareComponentSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664542);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationPointLight_Public_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664543);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationDirLight_Public_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664544);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotConeLight_Public_Static_Single_Vector3_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664545);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotBoxLight_Public_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664546);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationSpotPyramidLight_Public_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664547);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaTubeLight_Public_Static_Single_Vector3_Vector3_Single_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664548);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaRectangleLight_Public_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664549);
			LensFlareCommonSRP.NativeMethodInfoPtr_ShapeAttenuationAreaDiscLight_Public_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664550);
			LensFlareCommonSRP.NativeMethodInfoPtr_GetFlareData0_Public_Static_Vector4_Vector2_Vector2_Vector2_Vector2_Single_Single_Single_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664551);
			LensFlareCommonSRP.NativeMethodInfoPtr_GetLensFlareRayOffset_Private_Static_Vector2_Vector2_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664552);
			LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewport_Private_Static_Vector3_Camera_Boolean_Boolean_Matrix4x4_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664553);
			LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewportLocal_Private_Static_Vector3_Boolean_Matrix4x4_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664554);
			LensFlareCommonSRP.NativeMethodInfoPtr_WorldToViewportDistance_Private_Static_Vector3_Camera_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664555);
			LensFlareCommonSRP.NativeMethodInfoPtr_ComputeOcclusion_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664556);
			LensFlareCommonSRP.NativeMethodInfoPtr_DoLensFlareDataDrivenCommon_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_RenderTargetIdentifier_Func_4_Light_Camera_Vector3_Single_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664557);
			LensFlareCommonSRP.NativeMethodInfoPtr_RemoveData_Public_Void_LensFlareComponentSRP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664558);
			LensFlareCommonSRP.NativeMethodInfoPtr_DoPaniniProjection_Private_Static_Vector2_Vector2_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664559);
			LensFlareCommonSRP.NativeMethodInfoPtr_CalcViewExtents_Private_Static_Vector2_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664560);
			LensFlareCommonSRP.NativeMethodInfoPtr_CalcCropExtents_Private_Static_Vector2_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664561);
			LensFlareCommonSRP.NativeMethodInfoPtr_Panini_Generic_Inv_Private_Static_Vector2_Vector2_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664562);
			LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fpo_23_0_Internal_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664564);
			LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fwt_23_1_Internal_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664565);
			LensFlareCommonSRP.NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__DiffLineIntegral_23_2_Internal_Static_Single_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664566);
			LensFlareCommonSRP.NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__ComputeLocalSize_32_0_Internal_Static_Vector2_Vector2_Vector2_Vector2_AnimationCurve_byref_ValueTypeCompilerGeneratedNPrivateSealedLeelUnique_byref_ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664567);
			LensFlareCommonSRP.NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__RandomRange_32_1_Internal_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, 100664568);
		}

		// Token: 0x06000C25 RID: 3109 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public LensFlareCommonSRP(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000C26 RID: 3110 RVA: 0x0003A980 File Offset: 0x00038B80
		// (set) Token: 0x06000C27 RID: 3111 RVA: 0x0003A9AB File Offset: 0x00038BAB
		public unsafe static LensFlareCommonSRP m_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LensFlareCommonSRP>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000C28 RID: 3112 RVA: 0x0003A9C0 File Offset: 0x00038BC0
		// (set) Token: 0x06000C29 RID: 3113 RVA: 0x0003A9EB File Offset: 0x00038BEB
		public unsafe static Object m_Padlock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Padlock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Padlock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000C2A RID: 3114 RVA: 0x0003AA00 File Offset: 0x00038C00
		// (set) Token: 0x06000C2B RID: 3115 RVA: 0x0003AA2B File Offset: 0x00038C2B
		public unsafe static List<LensFlareComponentSRP> m_Data
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Data, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LensFlareComponentSRP>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_m_Data, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000C2C RID: 3116 RVA: 0x0003AA40 File Offset: 0x00038C40
		// (set) Token: 0x06000C2D RID: 3117 RVA: 0x0003AA5E File Offset: 0x00038C5E
		public unsafe static int maxLensFlareWithOcclusion
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusion, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusion, (void*)(&value));
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06000C2E RID: 3118 RVA: 0x0003AA70 File Offset: 0x00038C70
		// (set) Token: 0x06000C2F RID: 3119 RVA: 0x0003AA8E File Offset: 0x00038C8E
		public unsafe static int maxLensFlareWithOcclusionTemporalSample
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusionTemporalSample, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_maxLensFlareWithOcclusionTemporalSample, (void*)(&value));
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0003AAA0 File Offset: 0x00038CA0
		// (set) Token: 0x06000C31 RID: 3121 RVA: 0x0003AABE File Offset: 0x00038CBE
		public unsafe static int mergeNeeded
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_mergeNeeded, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_mergeNeeded, (void*)(&value));
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0003AAD0 File Offset: 0x00038CD0
		// (set) Token: 0x06000C33 RID: 3123 RVA: 0x0003AAFB File Offset: 0x00038CFB
		public unsafe static RTHandle occlusionRT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_occlusionRT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_occlusionRT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000C34 RID: 3124 RVA: 0x0003AB10 File Offset: 0x00038D10
		// (set) Token: 0x06000C35 RID: 3125 RVA: 0x0003AB2E File Offset: 0x00038D2E
		public unsafe static int frameIdx
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LensFlareCommonSRP.NativeFieldInfoPtr_frameIdx, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LensFlareCommonSRP.NativeFieldInfoPtr_frameIdx, (void*)(&value));
			}
		}

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeFieldInfoPtr_m_Instance;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeFieldInfoPtr_m_Padlock;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeFieldInfoPtr_m_Data;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeFieldInfoPtr_maxLensFlareWithOcclusion;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeFieldInfoPtr_maxLensFlareWithOcclusionTemporalSample;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeFieldInfoPtr_mergeNeeded;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeFieldInfoPtr_occlusionRT;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeFieldInfoPtr_frameIdx;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Static_Void_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_LensFlareCommonSRP_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_get_Data_Private_get_List_1_LensFlareComponentSRP_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_List_1_LensFlareComponentSRP_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_AddData_Public_Void_LensFlareComponentSRP_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationPointLight_Public_Static_Single_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationDirLight_Public_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationSpotConeLight_Public_Static_Single_Vector3_Vector3_Single_Single_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationSpotBoxLight_Public_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationSpotPyramidLight_Public_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationAreaTubeLight_Public_Static_Single_Vector3_Vector3_Single_Camera_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationAreaRectangleLight_Public_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_ShapeAttenuationAreaDiscLight_Public_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_GetFlareData0_Public_Static_Vector4_Vector2_Vector2_Vector2_Vector2_Single_Single_Single_Vector2_Boolean_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_GetLensFlareRayOffset_Private_Static_Vector2_Vector2_Single_Single_Single_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewport_Private_Static_Vector3_Camera_Boolean_Boolean_Matrix4x4_Vector3_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewportLocal_Private_Static_Vector3_Boolean_Matrix4x4_Vector3_Vector3_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_WorldToViewportDistance_Private_Static_Vector3_Camera_Vector3_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_ComputeOcclusion_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_Boolean_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_DoLensFlareDataDrivenCommon_Public_Static_Void_Material_LensFlareCommonSRP_Camera_Single_Single_Boolean_Single_Single_Boolean_Vector3_Matrix4x4_CommandBuffer_RenderTargetIdentifier_Func_4_Light_Camera_Vector3_Single_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_RemoveData_Public_Void_LensFlareComponentSRP_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_DoPaniniProjection_Private_Static_Vector2_Vector2_Single_Single_Single_Single_Single_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_CalcViewExtents_Private_Static_Vector2_Single_Single_Single_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_CalcCropExtents_Private_Static_Vector2_Single_Single_Single_Single_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_Panini_Generic_Inv_Private_Static_Vector2_Vector2_Single_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fpo_23_0_Internal_Static_Single_Single_Single_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__Fwt_23_1_Internal_Static_Single_Single_Single_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr__ShapeAttenuationAreaTubeLight_g__DiffLineIntegral_23_2_Internal_Static_Single_Vector3_Vector3_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__ComputeLocalSize_32_0_Internal_Static_Vector2_Vector2_Vector2_Vector2_AnimationCurve_byref_ValueTypeCompilerGeneratedNPrivateSealedLeelUnique_byref_ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr__DoLensFlareDataDrivenCommon_g__RandomRange_32_1_Internal_Static_Single_Single_Single_0;

		// Token: 0x02000103 RID: 259
		[ObfuscatedName("UnityEngine.Rendering.LensFlareCommonSRP/<>c__DisplayClass32_0")]
		public sealed class ValueTypeCompilerGeneratedNPrivateSealedLeelUnique : ValueType
		{
			// Token: 0x06000C36 RID: 3126 RVA: 0x0003AB3E File Offset: 0x00038D3E
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedLeelUnique()
			{
				Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "<>c__DisplayClass32_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique>.NativeClassPtr);
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique.NativeFieldInfoPtr_element = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique>.NativeClassPtr, "element");
			}

			// Token: 0x06000C37 RID: 3127 RVA: 0x0000415B File Offset: 0x0000235B
			public ValueTypeCompilerGeneratedNPrivateSealedLeelUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000C38 RID: 3128 RVA: 0x0003AB72 File Offset: 0x00038D72
			public ValueTypeCompilerGeneratedNPrivateSealedLeelUnique()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique>.NativeClassPtr))
			{
			}

			// Token: 0x17000369 RID: 873
			// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0003AB84 File Offset: 0x00038D84
			// (set) Token: 0x06000C3A RID: 3130 RVA: 0x0003ABB8 File Offset: 0x00038DB8
			public unsafe LensFlareDataElementSRP element
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique.NativeFieldInfoPtr_element);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LensFlareDataElementSRP>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedLeelUnique.NativeFieldInfoPtr_element), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040008DD RID: 2269
			private static readonly IntPtr NativeFieldInfoPtr_element;
		}

		// Token: 0x02000104 RID: 260
		[ObfuscatedName("UnityEngine.Rendering.LensFlareCommonSRP/<>c__DisplayClass32_1")]
		[StructLayout(2)]
		public struct ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique
		{
			// Token: 0x06000C3B RID: 3131 RVA: 0x0003ABE0 File Offset: 0x00038DE0
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique()
			{
				Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LensFlareCommonSRP>.NativeClassPtr, "<>c__DisplayClass32_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr);
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_screenPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "screenPos");
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "position");
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_globalCos0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "globalCos0");
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_globalSin0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "globalSin0");
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_combinedScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "combinedScale");
				LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique.NativeFieldInfoPtr_usedAspectRatio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, "usedAspectRatio");
			}

			// Token: 0x06000C3C RID: 3132 RVA: 0x0003AC83 File Offset: 0x00038E83
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LensFlareCommonSRP.ValueTypeCompilerGeneratedNPrivateSealedVescSipoglSicoglusSiUnique>.NativeClassPtr, ref this));
			}

			// Token: 0x040008DE RID: 2270
			private static readonly IntPtr NativeFieldInfoPtr_screenPos;

			// Token: 0x040008DF RID: 2271
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x040008E0 RID: 2272
			private static readonly IntPtr NativeFieldInfoPtr_globalCos0;

			// Token: 0x040008E1 RID: 2273
			private static readonly IntPtr NativeFieldInfoPtr_globalSin0;

			// Token: 0x040008E2 RID: 2274
			private static readonly IntPtr NativeFieldInfoPtr_combinedScale;

			// Token: 0x040008E3 RID: 2275
			private static readonly IntPtr NativeFieldInfoPtr_usedAspectRatio;

			// Token: 0x040008E4 RID: 2276
			[FieldOffset(0)]
			public Vector2 screenPos;

			// Token: 0x040008E5 RID: 2277
			[FieldOffset(8)]
			public float position;

			// Token: 0x040008E6 RID: 2278
			[FieldOffset(12)]
			public float globalCos0;

			// Token: 0x040008E7 RID: 2279
			[FieldOffset(16)]
			public float globalSin0;

			// Token: 0x040008E8 RID: 2280
			[FieldOffset(20)]
			public float combinedScale;

			// Token: 0x040008E9 RID: 2281
			[FieldOffset(24)]
			public float usedAspectRatio;
		}
	}
}
