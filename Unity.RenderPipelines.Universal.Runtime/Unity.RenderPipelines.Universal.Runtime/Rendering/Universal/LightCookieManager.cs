using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000E9 RID: 233
	public class LightCookieManager : Object
	{
		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0004305C File Offset: 0x0004125C
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000430AC File Offset: 0x000412AC
		public unsafe bool IsKeywordLightCookieEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_get_IsKeywordLightCookieEnabled_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_set_IsKeywordLightCookieEnabled_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x00043100 File Offset: 0x00041300
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 733419, RefRangeEnd = 733422, XrefRangeStart = 733262, XrefRangeEnd = 733419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightCookieManager(ref LightCookieManager.Settings settings)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &settings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr__ctor_Public_Void_byref_Settings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00043160 File Offset: 0x00041360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733447, RefRangeEnd = 733448, XrefRangeStart = 733422, XrefRangeEnd = 733447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitAdditionalLights(int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_InitAdditionalLights_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E81 RID: 3713 RVA: 0x000431B4 File Offset: 0x000413B4
		[CallerCount(0)]
		public unsafe bool isInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_isInitialized_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E82 RID: 3714 RVA: 0x00043204 File Offset: 0x00041404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733448, XrefRangeEnd = 733450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x00043248 File Offset: 0x00041448
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 733450, RefRangeEnd = 733452, XrefRangeStart = 733450, XrefRangeEnd = 733450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetLightCookieShaderDataIndex(int visibleLightIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref visibleLightIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_GetLightCookieShaderDataIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x000432AC File Offset: 0x000414AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733473, RefRangeEnd = 733474, XrefRangeStart = 733452, XrefRangeEnd = 733473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Setup(ScriptableRenderContext ctx, CommandBuffer cmd, ref LightData lightData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ctx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_CommandBuffer_byref_LightData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x00043334 File Offset: 0x00041534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733495, RefRangeEnd = 733496, XrefRangeStart = 733474, XrefRangeEnd = 733495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetupMainLight(CommandBuffer cmd, ref VisibleLight visibleMainLight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &visibleMainLight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_SetupMainLight_Private_Boolean_CommandBuffer_byref_VisibleLight_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E86 RID: 3718 RVA: 0x000433B0 File Offset: 0x000415B0
		[CallerCount(0)]
		public unsafe LightCookieManager.LightCookieShaderFormat GetLightCookieShaderFormat(GraphicsFormat cookieFormat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cookieFormat;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_GetLightCookieShaderFormat_Private_LightCookieShaderFormat_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E87 RID: 3719 RVA: 0x00043414 File Offset: 0x00041614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733496, XrefRangeEnd = 733505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetLightUVScaleOffset(ref UniversalAdditionalLightData additionalLightData, ref Matrix4x4 uvTransform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(additionalLightData);
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uvTransform;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_GetLightUVScaleOffset_Private_Void_byref_UniversalAdditionalLightData_byref_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			additionalLightData = ((intPtr4 == 0) ? null : new UniversalAdditionalLightData(intPtr4));
		}

		// Token: 0x06000E88 RID: 3720 RVA: 0x000434A4 File Offset: 0x000416A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733521, RefRangeEnd = 733522, XrefRangeStart = 733505, XrefRangeEnd = 733521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetupAdditionalLights(CommandBuffer cmd, ref LightData lightData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_SetupAdditionalLights_Private_Boolean_CommandBuffer_byref_LightData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E89 RID: 3721 RVA: 0x00043524 File Offset: 0x00041724
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733564, RefRangeEnd = 733565, XrefRangeStart = 733522, XrefRangeEnd = 733564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FilterAndValidateAdditionalLights(ref LightData lightData, Il2CppReferenceArray<LightCookieManager.LightCookieMapping> validLightMappings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(validLightMappings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_FilterAndValidateAdditionalLights_Private_Int32_byref_LightData_Il2CppReferenceArray_1_LightCookieMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x000435A4 File Offset: 0x000417A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733585, RefRangeEnd = 733586, XrefRangeStart = 733565, XrefRangeEnd = 733585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int UpdateAdditionalLightsAtlas(CommandBuffer cmd, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> validLightMappings, Il2CppStructArray<Vector4> textureAtlasUVRects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(validLightMappings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureAtlasUVRects);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_UpdateAdditionalLightsAtlas_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x0004363C File Offset: 0x0004183C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733600, RefRangeEnd = 733601, XrefRangeStart = 733586, XrefRangeEnd = 733600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FetchUVRects(CommandBuffer cmd, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> validLightMappings, Il2CppStructArray<Vector4> textureAtlasUVRects, int cookieSizeDivisor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(validLightMappings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textureAtlasUVRects);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cookieSizeDivisor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_FetchUVRects_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x000436E8 File Offset: 0x000418E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733601, XrefRangeEnd = 733607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint ComputeCookieRequestPixelCount(ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> validLightMappings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(validLightMappings);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_ComputeCookieRequestPixelCount_Private_UInt32_byref_WorkSlice_1_LightCookieMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00043750 File Offset: 0x00041950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733607, XrefRangeEnd = 733610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ApproximateCookieSizeDivisor(float requestAtlasRatio)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref requestAtlasRatio;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_ApproximateCookieSizeDivisor_Private_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000437B4 File Offset: 0x000419B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733615, RefRangeEnd = 733616, XrefRangeStart = 733610, XrefRangeEnd = 733615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 Fetch2D(CommandBuffer cmd, Texture cookie, int cookieSizeDivisor = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cookieSizeDivisor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_Fetch2D_Private_Vector4_CommandBuffer_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00043848 File Offset: 0x00041A48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733632, RefRangeEnd = 733633, XrefRangeStart = 733616, XrefRangeEnd = 733632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector4 FetchCube(CommandBuffer cmd, Texture cookie, int cookieSizeDivisor = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cookieSizeDivisor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_FetchCube_Private_Vector4_CommandBuffer_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000438DC File Offset: 0x00041ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733633, XrefRangeEnd = 733640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ComputeOctahedralCookieSize(Texture cookie)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cookie);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_ComputeOctahedralCookieSize_Private_Int32_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00043944 File Offset: 0x00041B44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 733654, RefRangeEnd = 733656, XrefRangeStart = 733640, XrefRangeEnd = 733654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdjustUVRect(ref Vector4 uvScaleOffset, Texture cookie, ref Vector2 cookieSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &uvScaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cookie);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookieSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_AdjustUVRect_Private_Void_byref_Vector4_Texture_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000439C8 File Offset: 0x00041BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733656, XrefRangeEnd = 733660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShrinkUVRect(ref Vector4 uvScaleOffset, float amountPixels, ref Vector2 cookieSize)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &uvScaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref amountPixels;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &cookieSize;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_ShrinkUVRect_Private_Void_byref_Vector4_Single_byref_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00043A44 File Offset: 0x00041C44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 733701, RefRangeEnd = 733702, XrefRangeStart = 733660, XrefRangeEnd = 733701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UploadAdditionalLights(CommandBuffer cmd, ref LightData lightData, ref LightCookieManager.WorkSlice<LightCookieManager.LightCookieMapping> validLightMappings, ref LightCookieManager.WorkSlice<Vector4> validUvRects)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(lightData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(validLightMappings);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(validUvRects);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.NativeMethodInfoPtr_UploadAdditionalLights_Private_Void_CommandBuffer_byref_LightData_byref_WorkSlice_1_LightCookieMapping_byref_WorkSlice_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E94 RID: 3732 RVA: 0x00043AE8 File Offset: 0x00041CE8
		// Note: this type is marked as 'beforefieldinit'.
		static LightCookieManager()
		{
			Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LightCookieManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr);
			LightCookieManager.NativeFieldInfoPtr_s_DirLightProj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "s_DirLightProj");
			LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieAtlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_AdditionalLightsCookieAtlas");
			LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieShaderData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_AdditionalLightsCookieShaderData");
			LightCookieManager.NativeFieldInfoPtr_m_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_Settings");
			LightCookieManager.NativeFieldInfoPtr_m_WorkMem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_WorkMem");
			LightCookieManager.NativeFieldInfoPtr_m_VisibleLightIndexToShaderDataIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_VisibleLightIndexToShaderDataIndex");
			LightCookieManager.NativeFieldInfoPtr_k_MaxCookieSizeDivisor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "k_MaxCookieSizeDivisor");
			LightCookieManager.NativeFieldInfoPtr_m_CookieSizeDivisor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_CookieSizeDivisor");
			LightCookieManager.NativeFieldInfoPtr_m_PrevCookieRequestPixelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "m_PrevCookieRequestPixelCount");
			LightCookieManager.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "<IsKeywordLightCookieEnabled>k__BackingField");
			LightCookieManager.NativeMethodInfoPtr_get_IsKeywordLightCookieEnabled_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664745);
			LightCookieManager.NativeMethodInfoPtr_set_IsKeywordLightCookieEnabled_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664746);
			LightCookieManager.NativeMethodInfoPtr__ctor_Public_Void_byref_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664747);
			LightCookieManager.NativeMethodInfoPtr_InitAdditionalLights_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664748);
			LightCookieManager.NativeMethodInfoPtr_isInitialized_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664749);
			LightCookieManager.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664750);
			LightCookieManager.NativeMethodInfoPtr_GetLightCookieShaderDataIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664751);
			LightCookieManager.NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_CommandBuffer_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664752);
			LightCookieManager.NativeMethodInfoPtr_SetupMainLight_Private_Boolean_CommandBuffer_byref_VisibleLight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664753);
			LightCookieManager.NativeMethodInfoPtr_GetLightCookieShaderFormat_Private_LightCookieShaderFormat_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664754);
			LightCookieManager.NativeMethodInfoPtr_GetLightUVScaleOffset_Private_Void_byref_UniversalAdditionalLightData_byref_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664755);
			LightCookieManager.NativeMethodInfoPtr_SetupAdditionalLights_Private_Boolean_CommandBuffer_byref_LightData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664756);
			LightCookieManager.NativeMethodInfoPtr_FilterAndValidateAdditionalLights_Private_Int32_byref_LightData_Il2CppReferenceArray_1_LightCookieMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664757);
			LightCookieManager.NativeMethodInfoPtr_UpdateAdditionalLightsAtlas_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664758);
			LightCookieManager.NativeMethodInfoPtr_FetchUVRects_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664759);
			LightCookieManager.NativeMethodInfoPtr_ComputeCookieRequestPixelCount_Private_UInt32_byref_WorkSlice_1_LightCookieMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664760);
			LightCookieManager.NativeMethodInfoPtr_ApproximateCookieSizeDivisor_Private_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664761);
			LightCookieManager.NativeMethodInfoPtr_Fetch2D_Private_Vector4_CommandBuffer_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664762);
			LightCookieManager.NativeMethodInfoPtr_FetchCube_Private_Vector4_CommandBuffer_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664763);
			LightCookieManager.NativeMethodInfoPtr_ComputeOctahedralCookieSize_Private_Int32_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664764);
			LightCookieManager.NativeMethodInfoPtr_AdjustUVRect_Private_Void_byref_Vector4_Texture_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664765);
			LightCookieManager.NativeMethodInfoPtr_ShrinkUVRect_Private_Void_byref_Vector4_Single_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664766);
			LightCookieManager.NativeMethodInfoPtr_UploadAdditionalLights_Private_Void_CommandBuffer_byref_LightData_byref_WorkSlice_1_LightCookieMapping_byref_WorkSlice_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, 100664767);
		}

		// Token: 0x06000E95 RID: 3733 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public LightCookieManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00043DAC File Offset: 0x00041FAC
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00043DCA File Offset: 0x00041FCA
		public unsafe static Matrix4x4 s_DirLightProj
		{
			get
			{
				Matrix4x4 matrix4x;
				IL2CPP.il2cpp_field_static_get_value(LightCookieManager.NativeFieldInfoPtr_s_DirLightProj, (void*)(&matrix4x));
				return matrix4x;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LightCookieManager.NativeFieldInfoPtr_s_DirLightProj, (void*)(&value));
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00043DDC File Offset: 0x00041FDC
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00043E10 File Offset: 0x00042010
		public unsafe Texture2DAtlas m_AdditionalLightsCookieAtlas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieAtlas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2DAtlas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieAtlas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00043E38 File Offset: 0x00042038
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x00043E6C File Offset: 0x0004206C
		public unsafe LightCookieManager.LightCookieShaderData m_AdditionalLightsCookieShaderData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieShaderData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager.LightCookieShaderData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_AdditionalLightsCookieShaderData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00043E94 File Offset: 0x00042094
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00043EBC File Offset: 0x000420BC
		public unsafe LightCookieManager.Settings m_Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_Settings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_Settings)) = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00043EE0 File Offset: 0x000420E0
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00043F14 File Offset: 0x00042114
		public unsafe LightCookieManager.WorkMemory m_WorkMem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_WorkMem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager.WorkMemory>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_WorkMem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00043F3C File Offset: 0x0004213C
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x00043F70 File Offset: 0x00042170
		public unsafe Il2CppStructArray<int> m_VisibleLightIndexToShaderDataIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_VisibleLightIndexToShaderDataIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_VisibleLightIndexToShaderDataIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000EA2 RID: 3746 RVA: 0x00043F98 File Offset: 0x00042198
		// (set) Token: 0x06000EA3 RID: 3747 RVA: 0x00043FB6 File Offset: 0x000421B6
		public unsafe static int k_MaxCookieSizeDivisor
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(LightCookieManager.NativeFieldInfoPtr_k_MaxCookieSizeDivisor, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LightCookieManager.NativeFieldInfoPtr_k_MaxCookieSizeDivisor, (void*)(&value));
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00043FC8 File Offset: 0x000421C8
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x00043FF0 File Offset: 0x000421F0
		public unsafe int m_CookieSizeDivisor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_CookieSizeDivisor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_CookieSizeDivisor)) = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x00044014 File Offset: 0x00042214
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x0004403C File Offset: 0x0004223C
		public unsafe uint m_PrevCookieRequestPixelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_PrevCookieRequestPixelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_m_PrevCookieRequestPixelCount)) = value;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00044060 File Offset: 0x00042260
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x00044088 File Offset: 0x00042288
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeFieldInfoPtr_s_DirLightProj;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsCookieAtlas;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeFieldInfoPtr_m_AdditionalLightsCookieShaderData;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeFieldInfoPtr_m_Settings;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeFieldInfoPtr_m_WorkMem;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeFieldInfoPtr_m_VisibleLightIndexToShaderDataIndex;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeFieldInfoPtr_k_MaxCookieSizeDivisor;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeFieldInfoPtr_m_CookieSizeDivisor;

		// Token: 0x04000A7B RID: 2683
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevCookieRequestPixelCount;

		// Token: 0x04000A7C RID: 2684
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000A7D RID: 2685
		private static readonly IntPtr NativeMethodInfoPtr_get_IsKeywordLightCookieEnabled_Internal_get_Boolean_0;

		// Token: 0x04000A7E RID: 2686
		private static readonly IntPtr NativeMethodInfoPtr_set_IsKeywordLightCookieEnabled_Private_set_Void_Boolean_0;

		// Token: 0x04000A7F RID: 2687
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_byref_Settings_0;

		// Token: 0x04000A80 RID: 2688
		private static readonly IntPtr NativeMethodInfoPtr_InitAdditionalLights_Private_Void_Int32_0;

		// Token: 0x04000A81 RID: 2689
		private static readonly IntPtr NativeMethodInfoPtr_isInitialized_Public_Boolean_0;

		// Token: 0x04000A82 RID: 2690
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000A83 RID: 2691
		private static readonly IntPtr NativeMethodInfoPtr_GetLightCookieShaderDataIndex_Public_Int32_Int32_0;

		// Token: 0x04000A84 RID: 2692
		private static readonly IntPtr NativeMethodInfoPtr_Setup_Public_Void_ScriptableRenderContext_CommandBuffer_byref_LightData_0;

		// Token: 0x04000A85 RID: 2693
		private static readonly IntPtr NativeMethodInfoPtr_SetupMainLight_Private_Boolean_CommandBuffer_byref_VisibleLight_0;

		// Token: 0x04000A86 RID: 2694
		private static readonly IntPtr NativeMethodInfoPtr_GetLightCookieShaderFormat_Private_LightCookieShaderFormat_GraphicsFormat_0;

		// Token: 0x04000A87 RID: 2695
		private static readonly IntPtr NativeMethodInfoPtr_GetLightUVScaleOffset_Private_Void_byref_UniversalAdditionalLightData_byref_Matrix4x4_0;

		// Token: 0x04000A88 RID: 2696
		private static readonly IntPtr NativeMethodInfoPtr_SetupAdditionalLights_Private_Boolean_CommandBuffer_byref_LightData_0;

		// Token: 0x04000A89 RID: 2697
		private static readonly IntPtr NativeMethodInfoPtr_FilterAndValidateAdditionalLights_Private_Int32_byref_LightData_Il2CppReferenceArray_1_LightCookieMapping_0;

		// Token: 0x04000A8A RID: 2698
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAdditionalLightsAtlas_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_0;

		// Token: 0x04000A8B RID: 2699
		private static readonly IntPtr NativeMethodInfoPtr_FetchUVRects_Private_Int32_CommandBuffer_byref_WorkSlice_1_LightCookieMapping_Il2CppStructArray_1_Vector4_Int32_0;

		// Token: 0x04000A8C RID: 2700
		private static readonly IntPtr NativeMethodInfoPtr_ComputeCookieRequestPixelCount_Private_UInt32_byref_WorkSlice_1_LightCookieMapping_0;

		// Token: 0x04000A8D RID: 2701
		private static readonly IntPtr NativeMethodInfoPtr_ApproximateCookieSizeDivisor_Private_Int32_Single_0;

		// Token: 0x04000A8E RID: 2702
		private static readonly IntPtr NativeMethodInfoPtr_Fetch2D_Private_Vector4_CommandBuffer_Texture_Int32_0;

		// Token: 0x04000A8F RID: 2703
		private static readonly IntPtr NativeMethodInfoPtr_FetchCube_Private_Vector4_CommandBuffer_Texture_Int32_0;

		// Token: 0x04000A90 RID: 2704
		private static readonly IntPtr NativeMethodInfoPtr_ComputeOctahedralCookieSize_Private_Int32_Texture_0;

		// Token: 0x04000A91 RID: 2705
		private static readonly IntPtr NativeMethodInfoPtr_AdjustUVRect_Private_Void_byref_Vector4_Texture_byref_Vector2_0;

		// Token: 0x04000A92 RID: 2706
		private static readonly IntPtr NativeMethodInfoPtr_ShrinkUVRect_Private_Void_byref_Vector4_Single_byref_Vector2_0;

		// Token: 0x04000A93 RID: 2707
		private static readonly IntPtr NativeMethodInfoPtr_UploadAdditionalLights_Private_Void_CommandBuffer_byref_LightData_byref_WorkSlice_1_LightCookieMapping_byref_WorkSlice_1_Vector4_0;

		// Token: 0x020000EA RID: 234
		public static class ShaderProperty : Object
		{
			// Token: 0x06000EAA RID: 3754 RVA: 0x000440AC File Offset: 0x000422AC
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderProperty()
			{
				Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "ShaderProperty");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr);
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "mainLightTexture");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightWorldToLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "mainLightWorldToLight");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightCookieTextureFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "mainLightCookieTextureFormat");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsCookieAtlasTexture");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTextureFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsCookieAtlasTextureFormat");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieEnableBits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsCookieEnableBits");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRectBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsCookieAtlasUVRectBuffer");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsCookieAtlasUVRects");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLightBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsWorldToLightBuffer");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsLightTypeBuffer");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsWorldToLights");
				LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderProperty>.NativeClassPtr, "additionalLightsLightTypes");
			}

			// Token: 0x06000EAB RID: 3755 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ShaderProperty(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000520 RID: 1312
			// (get) Token: 0x06000EAC RID: 3756 RVA: 0x000441C8 File Offset: 0x000423C8
			// (set) Token: 0x06000EAD RID: 3757 RVA: 0x000441E6 File Offset: 0x000423E6
			public unsafe static int mainLightTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightTexture, (void*)(&value));
				}
			}

			// Token: 0x17000521 RID: 1313
			// (get) Token: 0x06000EAE RID: 3758 RVA: 0x000441F8 File Offset: 0x000423F8
			// (set) Token: 0x06000EAF RID: 3759 RVA: 0x00044216 File Offset: 0x00042416
			public unsafe static int mainLightWorldToLight
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightWorldToLight, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightWorldToLight, (void*)(&value));
				}
			}

			// Token: 0x17000522 RID: 1314
			// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x00044228 File Offset: 0x00042428
			// (set) Token: 0x06000EB1 RID: 3761 RVA: 0x00044246 File Offset: 0x00042446
			public unsafe static int mainLightCookieTextureFormat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightCookieTextureFormat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_mainLightCookieTextureFormat, (void*)(&value));
				}
			}

			// Token: 0x17000523 RID: 1315
			// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x00044258 File Offset: 0x00042458
			// (set) Token: 0x06000EB3 RID: 3763 RVA: 0x00044276 File Offset: 0x00042476
			public unsafe static int additionalLightsCookieAtlasTexture
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTexture, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTexture, (void*)(&value));
				}
			}

			// Token: 0x17000524 RID: 1316
			// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x00044288 File Offset: 0x00042488
			// (set) Token: 0x06000EB5 RID: 3765 RVA: 0x000442A6 File Offset: 0x000424A6
			public unsafe static int additionalLightsCookieAtlasTextureFormat
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTextureFormat, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasTextureFormat, (void*)(&value));
				}
			}

			// Token: 0x17000525 RID: 1317
			// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x000442B8 File Offset: 0x000424B8
			// (set) Token: 0x06000EB7 RID: 3767 RVA: 0x000442D6 File Offset: 0x000424D6
			public unsafe static int additionalLightsCookieEnableBits
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieEnableBits, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieEnableBits, (void*)(&value));
				}
			}

			// Token: 0x17000526 RID: 1318
			// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x000442E8 File Offset: 0x000424E8
			// (set) Token: 0x06000EB9 RID: 3769 RVA: 0x00044306 File Offset: 0x00042506
			public unsafe static int additionalLightsCookieAtlasUVRectBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRectBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRectBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000527 RID: 1319
			// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00044318 File Offset: 0x00042518
			// (set) Token: 0x06000EBB RID: 3771 RVA: 0x00044336 File Offset: 0x00042536
			public unsafe static int additionalLightsCookieAtlasUVRects
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRects, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsCookieAtlasUVRects, (void*)(&value));
				}
			}

			// Token: 0x17000528 RID: 1320
			// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00044348 File Offset: 0x00042548
			// (set) Token: 0x06000EBD RID: 3773 RVA: 0x00044366 File Offset: 0x00042566
			public unsafe static int additionalLightsWorldToLightBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLightBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLightBuffer, (void*)(&value));
				}
			}

			// Token: 0x17000529 RID: 1321
			// (get) Token: 0x06000EBE RID: 3774 RVA: 0x00044378 File Offset: 0x00042578
			// (set) Token: 0x06000EBF RID: 3775 RVA: 0x00044396 File Offset: 0x00042596
			public unsafe static int additionalLightsLightTypeBuffer
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypeBuffer, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypeBuffer, (void*)(&value));
				}
			}

			// Token: 0x1700052A RID: 1322
			// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x000443A8 File Offset: 0x000425A8
			// (set) Token: 0x06000EC1 RID: 3777 RVA: 0x000443C6 File Offset: 0x000425C6
			public unsafe static int additionalLightsWorldToLights
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLights, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsWorldToLights, (void*)(&value));
				}
			}

			// Token: 0x1700052B RID: 1323
			// (get) Token: 0x06000EC2 RID: 3778 RVA: 0x000443D8 File Offset: 0x000425D8
			// (set) Token: 0x06000EC3 RID: 3779 RVA: 0x000443F6 File Offset: 0x000425F6
			public unsafe static int additionalLightsLightTypes
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypes, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderProperty.NativeFieldInfoPtr_additionalLightsLightTypes, (void*)(&value));
				}
			}

			// Token: 0x04000A94 RID: 2708
			private static readonly IntPtr NativeFieldInfoPtr_mainLightTexture;

			// Token: 0x04000A95 RID: 2709
			private static readonly IntPtr NativeFieldInfoPtr_mainLightWorldToLight;

			// Token: 0x04000A96 RID: 2710
			private static readonly IntPtr NativeFieldInfoPtr_mainLightCookieTextureFormat;

			// Token: 0x04000A97 RID: 2711
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCookieAtlasTexture;

			// Token: 0x04000A98 RID: 2712
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCookieAtlasTextureFormat;

			// Token: 0x04000A99 RID: 2713
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCookieEnableBits;

			// Token: 0x04000A9A RID: 2714
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCookieAtlasUVRectBuffer;

			// Token: 0x04000A9B RID: 2715
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsCookieAtlasUVRects;

			// Token: 0x04000A9C RID: 2716
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsWorldToLightBuffer;

			// Token: 0x04000A9D RID: 2717
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsLightTypeBuffer;

			// Token: 0x04000A9E RID: 2718
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsWorldToLights;

			// Token: 0x04000A9F RID: 2719
			private static readonly IntPtr NativeFieldInfoPtr_additionalLightsLightTypes;
		}

		// Token: 0x020000EB RID: 235
		public enum LightCookieShaderFormat
		{
			// Token: 0x04000AA1 RID: 2721
			None = -1,
			// Token: 0x04000AA2 RID: 2722
			EnumValue0,
			// Token: 0x04000AA3 RID: 2723
			Alpha,
			// Token: 0x04000AA4 RID: 2724
			Red
		}

		// Token: 0x020000EC RID: 236
		[StructLayout(2)]
		public struct Settings
		{
			// Token: 0x06000EC4 RID: 3780 RVA: 0x00044408 File Offset: 0x00042608
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 733100, RefRangeEnd = 733103, XrefRangeStart = 733089, XrefRangeEnd = 733100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static LightCookieManager.Settings GetDefault()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Settings.NativeMethodInfoPtr_GetDefault_Public_Static_Settings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000EC5 RID: 3781 RVA: 0x0004444C File Offset: 0x0004264C
			// Note: this type is marked as 'beforefieldinit'.
			static Settings()
			{
				Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "Settings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr);
				LightCookieManager.Settings.NativeFieldInfoPtr_atlas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, "atlas");
				LightCookieManager.Settings.NativeFieldInfoPtr_maxAdditionalLights = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, "maxAdditionalLights");
				LightCookieManager.Settings.NativeFieldInfoPtr_cubeOctahedralSizeScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, "cubeOctahedralSizeScale");
				LightCookieManager.Settings.NativeFieldInfoPtr_useStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, "useStructuredBuffer");
				LightCookieManager.Settings.NativeMethodInfoPtr_GetDefault_Public_Static_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, 100664770);
			}

			// Token: 0x06000EC6 RID: 3782 RVA: 0x000444DB File Offset: 0x000426DB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, ref this));
			}

			// Token: 0x04000AA5 RID: 2725
			private static readonly IntPtr NativeFieldInfoPtr_atlas;

			// Token: 0x04000AA6 RID: 2726
			private static readonly IntPtr NativeFieldInfoPtr_maxAdditionalLights;

			// Token: 0x04000AA7 RID: 2727
			private static readonly IntPtr NativeFieldInfoPtr_cubeOctahedralSizeScale;

			// Token: 0x04000AA8 RID: 2728
			private static readonly IntPtr NativeFieldInfoPtr_useStructuredBuffer;

			// Token: 0x04000AA9 RID: 2729
			private static readonly IntPtr NativeMethodInfoPtr_GetDefault_Public_Static_Settings_0;

			// Token: 0x04000AAA RID: 2730
			[FieldOffset(0)]
			public LightCookieManager.Settings.AtlasSettings atlas;

			// Token: 0x04000AAB RID: 2731
			[FieldOffset(16)]
			public int maxAdditionalLights;

			// Token: 0x04000AAC RID: 2732
			[FieldOffset(20)]
			public float cubeOctahedralSizeScale;

			// Token: 0x04000AAD RID: 2733
			[FieldOffset(24)]
			[MarshalAs(4)]
			public bool useStructuredBuffer;

			// Token: 0x020000ED RID: 237
			[StructLayout(2)]
			public struct AtlasSettings
			{
				// Token: 0x1700052C RID: 1324
				// (get) Token: 0x06000EC7 RID: 3783 RVA: 0x000444F0 File Offset: 0x000426F0
				public unsafe bool isPow2
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733088, XrefRangeEnd = 733089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Settings.AtlasSettings.NativeMethodInfoPtr_get_isPow2_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x1700052D RID: 1325
				// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x00044534 File Offset: 0x00042734
				public unsafe bool isSquare
				{
					[CallerCount(0)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Settings.AtlasSettings.NativeMethodInfoPtr_get_isSquare_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x06000EC9 RID: 3785 RVA: 0x00044578 File Offset: 0x00042778
				// Note: this type is marked as 'beforefieldinit'.
				static AtlasSettings()
				{
					Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager.Settings>.NativeClassPtr, "AtlasSettings");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr);
					LightCookieManager.Settings.AtlasSettings.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, "resolution");
					LightCookieManager.Settings.AtlasSettings.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, "format");
					LightCookieManager.Settings.AtlasSettings.NativeFieldInfoPtr_useMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, "useMips");
					LightCookieManager.Settings.AtlasSettings.NativeMethodInfoPtr_get_isPow2_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, 100664771);
					LightCookieManager.Settings.AtlasSettings.NativeMethodInfoPtr_get_isSquare_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, 100664772);
				}

				// Token: 0x06000ECA RID: 3786 RVA: 0x00044607 File Offset: 0x00042807
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightCookieManager.Settings.AtlasSettings>.NativeClassPtr, ref this));
				}

				// Token: 0x04000AAE RID: 2734
				private static readonly IntPtr NativeFieldInfoPtr_resolution;

				// Token: 0x04000AAF RID: 2735
				private static readonly IntPtr NativeFieldInfoPtr_format;

				// Token: 0x04000AB0 RID: 2736
				private static readonly IntPtr NativeFieldInfoPtr_useMips;

				// Token: 0x04000AB1 RID: 2737
				private static readonly IntPtr NativeMethodInfoPtr_get_isPow2_Public_get_Boolean_0;

				// Token: 0x04000AB2 RID: 2738
				private static readonly IntPtr NativeMethodInfoPtr_get_isSquare_Public_get_Boolean_0;

				// Token: 0x04000AB3 RID: 2739
				[FieldOffset(0)]
				public Vector2Int resolution;

				// Token: 0x04000AB4 RID: 2740
				[FieldOffset(8)]
				public GraphicsFormat format;

				// Token: 0x04000AB5 RID: 2741
				[FieldOffset(12)]
				[MarshalAs(4)]
				public bool useMips;
			}
		}

		// Token: 0x020000EE RID: 238
		[StructLayout(2)]
		public struct Sorting
		{
			// Token: 0x06000ECB RID: 3787 RVA: 0x0004461C File Offset: 0x0004281C
			[CallerCount(0)]
			public unsafe static void QuickSort<T>(Il2CppArrayBase<T> data, Func<T, T, int> compare)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Func_3_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ECC RID: 3788 RVA: 0x00044680 File Offset: 0x00042880
			[CallerCount(0)]
			public unsafe static void QuickSort<T>(Il2CppArrayBase<T> data, int start, int end, Func<T, T, int> compare)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ECD RID: 3789 RVA: 0x00044708 File Offset: 0x00042908
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733103, XrefRangeEnd = 733104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static T Median3Pivot<T>(Il2CppArrayBase<T> data, int start, int pivot, int end, Func<T, T, int> compare)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pivot;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric_Median3Pivot_Private_Static_T_Il2CppArrayBase_1_T_Int32_Int32_Int32_Func_3_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x06000ECE RID: 3790 RVA: 0x000447B0 File Offset: 0x000429B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733104, XrefRangeEnd = 733108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int Partition<T>(Il2CppArrayBase<T> data, int start, int end, Func<T, T, int> compare)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000ECF RID: 3791 RVA: 0x00044848 File Offset: 0x00042A48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733108, XrefRangeEnd = 733110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void InsertionSort<T>(Il2CppArrayBase<T> data, int start, int end, Func<T, T, int> compare)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(compare);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric_InsertionSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ED0 RID: 3792 RVA: 0x000448D0 File Offset: 0x00042AD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733110, XrefRangeEnd = 733114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void _Median3Pivot_g__Swap_2_0<T>(int a, int b, ref LightCookieManager.Sorting.__c__DisplayClass2_0<T> A_2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(A_2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.Sorting.MethodInfoStoreGeneric__Median3Pivot_g__Swap_2_0_Internal_Static_Void_Int32_Int32_byref___c__DisplayClass2_0_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ED1 RID: 3793 RVA: 0x00044944 File Offset: 0x00042B44
			// Note: this type is marked as 'beforefieldinit'.
			static Sorting()
			{
				Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "Sorting");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr);
				LightCookieManager.Sorting.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664773);
				LightCookieManager.Sorting.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664774);
				LightCookieManager.Sorting.NativeMethodInfoPtr_Median3Pivot_Private_Static_T_Il2CppArrayBase_1_T_Int32_Int32_Int32_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664775);
				LightCookieManager.Sorting.NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664776);
				LightCookieManager.Sorting.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664777);
				LightCookieManager.Sorting.NativeMethodInfoPtr__Median3Pivot_g__Swap_2_0_Internal_Static_Void_Int32_Int32_byref___c__DisplayClass2_0_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, 100664778);
			}

			// Token: 0x06000ED2 RID: 3794 RVA: 0x000449E7 File Offset: 0x00042BE7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, ref this));
			}

			// Token: 0x04000AB6 RID: 2742
			private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Func_3_T_T_Int32_0;

			// Token: 0x04000AB7 RID: 2743
			private static readonly IntPtr NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0;

			// Token: 0x04000AB8 RID: 2744
			private static readonly IntPtr NativeMethodInfoPtr_Median3Pivot_Private_Static_T_Il2CppArrayBase_1_T_Int32_Int32_Int32_Func_3_T_T_Int32_0;

			// Token: 0x04000AB9 RID: 2745
			private static readonly IntPtr NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0;

			// Token: 0x04000ABA RID: 2746
			private static readonly IntPtr NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0;

			// Token: 0x04000ABB RID: 2747
			private static readonly IntPtr NativeMethodInfoPtr__Median3Pivot_g__Swap_2_0_Internal_Static_Void_Int32_Int32_byref___c__DisplayClass2_0_1_T_0;

			// Token: 0x020000EF RID: 239
			[ObfuscatedName("UnityEngine.Rendering.Universal.LightCookieManager/Sorting/<>c__DisplayClass2_0`1")]
			public sealed class __c__DisplayClass2_0<T> : ValueType
			{
				// Token: 0x06000ED3 RID: 3795 RVA: 0x000449FC File Offset: 0x00042BFC
				// Note: this type is marked as 'beforefieldinit'.
				static __c__DisplayClass2_0()
				{
					Il2CppClassPointerStore<LightCookieManager.Sorting.__c__DisplayClass2_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr, "<>c__DisplayClass2_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.Sorting.__c__DisplayClass2_0<T>>.NativeClassPtr);
					LightCookieManager.Sorting.__c__DisplayClass2_0<T>.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.Sorting.__c__DisplayClass2_0<T>>.NativeClassPtr, "data");
				}

				// Token: 0x06000ED4 RID: 3796 RVA: 0x0001105C File Offset: 0x0000F25C
				public __c__DisplayClass2_0(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x06000ED5 RID: 3797 RVA: 0x00044A76 File Offset: 0x00042C76
				public __c__DisplayClass2_0()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.Sorting.__c__DisplayClass2_0<T>>.NativeClassPtr))
				{
				}

				// Token: 0x1700052E RID: 1326
				// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00044A88 File Offset: 0x00042C88
				// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x00044AB1 File Offset: 0x00042CB1
				public unsafe Il2CppArrayBase<T> data
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.Sorting.__c__DisplayClass2_0<T>.NativeFieldInfoPtr_data);
						return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.Sorting.__c__DisplayClass2_0<T>.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000ABC RID: 2748
				private static readonly IntPtr NativeFieldInfoPtr_data;
			}

			// Token: 0x020000F0 RID: 240
			private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Func_3_T_T_Int32_0<T>
			{
				// Token: 0x04000ABD RID: 2749
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Func_3_T_T_Int32_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}

			// Token: 0x020000F1 RID: 241
			private sealed class MethodInfoStoreGeneric_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>
			{
				// Token: 0x04000ABE RID: 2750
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr_QuickSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}

			// Token: 0x020000F2 RID: 242
			private sealed class MethodInfoStoreGeneric_Median3Pivot_Private_Static_T_Il2CppArrayBase_1_T_Int32_Int32_Int32_Func_3_T_T_Int32_0<T>
			{
				// Token: 0x04000ABF RID: 2751
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr_Median3Pivot_Private_Static_T_Il2CppArrayBase_1_T_Int32_Int32_Int32_Func_3_T_T_Int32_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}

			// Token: 0x020000F3 RID: 243
			private sealed class MethodInfoStoreGeneric_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>
			{
				// Token: 0x04000AC0 RID: 2752
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr_Partition_Private_Static_Int32_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}

			// Token: 0x020000F4 RID: 244
			private sealed class MethodInfoStoreGeneric_InsertionSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0<T>
			{
				// Token: 0x04000AC1 RID: 2753
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr_InsertionSort_Public_Static_Void_Il2CppArrayBase_1_T_Int32_Int32_Func_3_T_T_Int32_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}

			// Token: 0x020000F5 RID: 245
			private sealed class MethodInfoStoreGeneric__Median3Pivot_g__Swap_2_0_Internal_Static_Void_Int32_Int32_byref___c__DisplayClass2_0_1_T_0<T>
			{
				// Token: 0x04000AC2 RID: 2754
				internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LightCookieManager.Sorting.NativeMethodInfoPtr__Median3Pivot_g__Swap_2_0_Internal_Static_Void_Int32_Int32_byref___c__DisplayClass2_0_1_T_0, Il2CppClassPointerStore<LightCookieManager.Sorting>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
			}
		}

		// Token: 0x020000F6 RID: 246
		public sealed class LightCookieMapping : ValueType
		{
			// Token: 0x06000EDE RID: 3806 RVA: 0x00044CD0 File Offset: 0x00042ED0
			// Note: this type is marked as 'beforefieldinit'.
			static LightCookieMapping()
			{
				Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "LightCookieMapping");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr);
				LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_visibleLightIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "visibleLightIndex");
				LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_lightBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "lightBufferIndex");
				LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_light = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "light");
				LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByCookieSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "s_CompareByCookieSize");
				LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByBufferIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "s_CompareByBufferIndex");
			}

			// Token: 0x06000EDF RID: 3807 RVA: 0x0001105C File Offset: 0x0000F25C
			public LightCookieMapping(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000EE0 RID: 3808 RVA: 0x00044D5F File Offset: 0x00042F5F
			public LightCookieMapping()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr))
			{
			}

			// Token: 0x1700052F RID: 1327
			// (get) Token: 0x06000EE1 RID: 3809 RVA: 0x00044D74 File Offset: 0x00042F74
			// (set) Token: 0x06000EE2 RID: 3810 RVA: 0x00044D9C File Offset: 0x00042F9C
			public unsafe ushort visibleLightIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_visibleLightIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_visibleLightIndex)) = value;
				}
			}

			// Token: 0x17000530 RID: 1328
			// (get) Token: 0x06000EE3 RID: 3811 RVA: 0x00044DC0 File Offset: 0x00042FC0
			// (set) Token: 0x06000EE4 RID: 3812 RVA: 0x00044DE8 File Offset: 0x00042FE8
			public unsafe ushort lightBufferIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_lightBufferIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_lightBufferIndex)) = value;
				}
			}

			// Token: 0x17000531 RID: 1329
			// (get) Token: 0x06000EE5 RID: 3813 RVA: 0x00044E0C File Offset: 0x0004300C
			// (set) Token: 0x06000EE6 RID: 3814 RVA: 0x00044E40 File Offset: 0x00043040
			public unsafe Light light
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_light);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Light>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_light), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000532 RID: 1330
			// (get) Token: 0x06000EE7 RID: 3815 RVA: 0x00044E68 File Offset: 0x00043068
			// (set) Token: 0x06000EE8 RID: 3816 RVA: 0x00044E93 File Offset: 0x00043093
			public unsafe static Func<LightCookieManager.LightCookieMapping, LightCookieManager.LightCookieMapping, int> s_CompareByCookieSize
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByCookieSize, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LightCookieManager.LightCookieMapping, LightCookieManager.LightCookieMapping, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByCookieSize, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000533 RID: 1331
			// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x00044EA8 File Offset: 0x000430A8
			// (set) Token: 0x06000EEA RID: 3818 RVA: 0x00044ED3 File Offset: 0x000430D3
			public unsafe static Func<LightCookieManager.LightCookieMapping, LightCookieManager.LightCookieMapping, int> s_CompareByBufferIndex
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByBufferIndex, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LightCookieManager.LightCookieMapping, LightCookieManager.LightCookieMapping, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.LightCookieMapping.NativeFieldInfoPtr_s_CompareByBufferIndex, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AC3 RID: 2755
			private static readonly IntPtr NativeFieldInfoPtr_visibleLightIndex;

			// Token: 0x04000AC4 RID: 2756
			private static readonly IntPtr NativeFieldInfoPtr_lightBufferIndex;

			// Token: 0x04000AC5 RID: 2757
			private static readonly IntPtr NativeFieldInfoPtr_light;

			// Token: 0x04000AC6 RID: 2758
			private static readonly IntPtr NativeFieldInfoPtr_s_CompareByCookieSize;

			// Token: 0x04000AC7 RID: 2759
			private static readonly IntPtr NativeFieldInfoPtr_s_CompareByBufferIndex;

			// Token: 0x020000F7 RID: 247
			[ObfuscatedName("UnityEngine.Rendering.Universal.LightCookieManager/LightCookieMapping/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
			{
				// Token: 0x06000EEB RID: 3819 RVA: 0x00044EE8 File Offset: 0x000430E8
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06000EEC RID: 3820 RVA: 0x00044F34 File Offset: 0x00043134
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733114, XrefRangeEnd = 733118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe int __cctor_b__6_0(LightCookieManager.LightCookieMapping a, LightCookieManager.LightCookieMapping b)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__6_0_Internal_Int32_LightCookieMapping_LightCookieMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000EED RID: 3821 RVA: 0x00044FC0 File Offset: 0x000431C0
				[CallerCount(0)]
				public unsafe int __cctor_b__6_1(LightCookieManager.LightCookieMapping a, LightCookieManager.LightCookieMapping b)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__6_1_Internal_Int32_LightCookieMapping_LightCookieMapping_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x06000EEE RID: 3822 RVA: 0x0004504C File Offset: 0x0004324C
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObUnique()
				{
					Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
					LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
					LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664781);
					LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__6_0_Internal_Int32_LightCookieMapping_LightCookieMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664782);
					LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__6_1_Internal_Int32_LightCookieMapping_LightCookieMapping_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100664783);
				}

				// Token: 0x06000EEF RID: 3823 RVA: 0x00003CC3 File Offset: 0x00001EC3
				public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x17000534 RID: 1332
				// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x000450C8 File Offset: 0x000432C8
				// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x000450F3 File Offset: 0x000432F3
				public unsafe static LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(LightCookieManager.LightCookieMapping.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04000AC8 RID: 2760
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04000AC9 RID: 2761
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04000ACA RID: 2762
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__6_0_Internal_Int32_LightCookieMapping_LightCookieMapping_0;

				// Token: 0x04000ACB RID: 2763
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__6_1_Internal_Int32_LightCookieMapping_LightCookieMapping_0;
			}
		}

		// Token: 0x020000F8 RID: 248
		public sealed class WorkSlice<T> : ValueType
		{
			// Token: 0x06000EF2 RID: 3826 RVA: 0x00045108 File Offset: 0x00043308
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733118, XrefRangeEnd = 733120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WorkSlice(Il2CppArrayBase<T> src, int srcLen = -1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcLen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000EF3 RID: 3827 RVA: 0x00045184 File Offset: 0x00043384
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733120, XrefRangeEnd = 733126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WorkSlice(Il2CppArrayBase<T> src, int srcStart, int srcLen = -1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(src);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcStart;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcLen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000538 RID: 1336
			public unsafe T this[int index]
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
					}
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733126, XrefRangeEnd = 733129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = value;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref value;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x17000539 RID: 1337
			// (get) Token: 0x06000EF6 RID: 3830 RVA: 0x00045328 File Offset: 0x00043528
			public unsafe int length
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_length_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700053A RID: 1338
			// (get) Token: 0x06000EF7 RID: 3831 RVA: 0x00045380 File Offset: 0x00043580
			public unsafe int capacity
			{
				[CallerCount(22)]
				[CachedScanResults(RefRangeStart = 629950, RefRangeEnd = 629972, XrefRangeStart = 629950, XrefRangeEnd = 629972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_capacity_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000EF8 RID: 3832 RVA: 0x000453D8 File Offset: 0x000435D8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733131, RefRangeEnd = 733132, XrefRangeStart = 733129, XrefRangeEnd = 733131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Sort(Func<T, T, int> compare)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(compare);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_Sort_Public_Void_Func_3_T_T_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000EF9 RID: 3833 RVA: 0x00045438 File Offset: 0x00043638
			// Note: this type is marked as 'beforefieldinit'.
			static WorkSlice()
			{
				Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "WorkSlice`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr);
				LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, "m_Data");
				LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, "m_Start");
				LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, "m_Length");
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664784);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664785);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664786);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664787);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_length_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664788);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_get_capacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664789);
				LightCookieManager.WorkSlice<T>.NativeMethodInfoPtr_Sort_Public_Void_Func_3_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr, 100664790);
			}

			// Token: 0x06000EFA RID: 3834 RVA: 0x0001105C File Offset: 0x0000F25C
			public WorkSlice(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000EFB RID: 3835 RVA: 0x00045566 File Offset: 0x00043766
			public WorkSlice()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.WorkSlice<T>>.NativeClassPtr))
			{
			}

			// Token: 0x17000535 RID: 1333
			// (get) Token: 0x06000EFC RID: 3836 RVA: 0x00045578 File Offset: 0x00043778
			// (set) Token: 0x06000EFD RID: 3837 RVA: 0x000455A1 File Offset: 0x000437A1
			public unsafe Il2CppArrayBase<T> m_Data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Data);
					return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x06000EFE RID: 3838 RVA: 0x000455C8 File Offset: 0x000437C8
			// (set) Token: 0x06000EFF RID: 3839 RVA: 0x000455F0 File Offset: 0x000437F0
			public unsafe int m_Start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Start)) = value;
				}
			}

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00045614 File Offset: 0x00043814
			// (set) Token: 0x06000F01 RID: 3841 RVA: 0x0004563C File Offset: 0x0004383C
			public unsafe int m_Length
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Length);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkSlice<T>.NativeFieldInfoPtr_m_Length)) = value;
				}
			}

			// Token: 0x04000ACC RID: 2764
			private static readonly IntPtr NativeFieldInfoPtr_m_Data;

			// Token: 0x04000ACD RID: 2765
			private static readonly IntPtr NativeFieldInfoPtr_m_Start;

			// Token: 0x04000ACE RID: 2766
			private static readonly IntPtr NativeFieldInfoPtr_m_Length;

			// Token: 0x04000ACF RID: 2767
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_0;

			// Token: 0x04000AD0 RID: 2768
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppArrayBase_1_T_Int32_Int32_0;

			// Token: 0x04000AD1 RID: 2769
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_T_Int32_0;

			// Token: 0x04000AD2 RID: 2770
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_T_0;

			// Token: 0x04000AD3 RID: 2771
			private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_get_Int32_0;

			// Token: 0x04000AD4 RID: 2772
			private static readonly IntPtr NativeMethodInfoPtr_get_capacity_Public_get_Int32_0;

			// Token: 0x04000AD5 RID: 2773
			private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Void_Func_3_T_T_Int32_0;
		}

		// Token: 0x020000F9 RID: 249
		public class WorkMemory : Object
		{
			// Token: 0x06000F02 RID: 3842 RVA: 0x00045660 File Offset: 0x00043860
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733150, RefRangeEnd = 733151, XrefRangeStart = 733132, XrefRangeEnd = 733150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Resize(int size)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkMemory.NativeMethodInfoPtr_Resize_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F03 RID: 3843 RVA: 0x000456B4 File Offset: 0x000438B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WorkMemory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.WorkMemory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F04 RID: 3844 RVA: 0x00045700 File Offset: 0x00043900
			// Note: this type is marked as 'beforefieldinit'.
			static WorkMemory()
			{
				Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "WorkMemory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr);
				LightCookieManager.WorkMemory.NativeFieldInfoPtr_lightMappings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr, "lightMappings");
				LightCookieManager.WorkMemory.NativeFieldInfoPtr_uvRects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr, "uvRects");
				LightCookieManager.WorkMemory.NativeMethodInfoPtr_Resize_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr, 100664791);
				LightCookieManager.WorkMemory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.WorkMemory>.NativeClassPtr, 100664792);
			}

			// Token: 0x06000F05 RID: 3845 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public WorkMemory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700053B RID: 1339
			// (get) Token: 0x06000F06 RID: 3846 RVA: 0x0004577C File Offset: 0x0004397C
			// (set) Token: 0x06000F07 RID: 3847 RVA: 0x000457B0 File Offset: 0x000439B0
			public unsafe Il2CppReferenceArray<LightCookieManager.LightCookieMapping> lightMappings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkMemory.NativeFieldInfoPtr_lightMappings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LightCookieManager.LightCookieMapping>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkMemory.NativeFieldInfoPtr_lightMappings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700053C RID: 1340
			// (get) Token: 0x06000F08 RID: 3848 RVA: 0x000457D8 File Offset: 0x000439D8
			// (set) Token: 0x06000F09 RID: 3849 RVA: 0x0004580C File Offset: 0x00043A0C
			public unsafe Il2CppStructArray<Vector4> uvRects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkMemory.NativeFieldInfoPtr_uvRects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.WorkMemory.NativeFieldInfoPtr_uvRects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000AD6 RID: 2774
			private static readonly IntPtr NativeFieldInfoPtr_lightMappings;

			// Token: 0x04000AD7 RID: 2775
			private static readonly IntPtr NativeFieldInfoPtr_uvRects;

			// Token: 0x04000AD8 RID: 2776
			private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Void_Int32_0;

			// Token: 0x04000AD9 RID: 2777
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000FA RID: 250
		public sealed class ShaderBitArray : ValueType
		{
			// Token: 0x17000541 RID: 1345
			// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00045834 File Offset: 0x00043A34
			public unsafe int elemLength
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_elemLength_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000542 RID: 1346
			// (get) Token: 0x06000F0B RID: 3851 RVA: 0x0004588C File Offset: 0x00043A8C
			public unsafe int bitCapacity
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_bitCapacity_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000543 RID: 1347
			// (get) Token: 0x06000F0C RID: 3852 RVA: 0x000458E4 File Offset: 0x00043AE4
			public unsafe Il2CppStructArray<float> data
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
				}
			}

			// Token: 0x06000F0D RID: 3853 RVA: 0x00045940 File Offset: 0x00043B40
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733162, RefRangeEnd = 733163, XrefRangeStart = 733151, XrefRangeEnd = 733162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Resize(int bitCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref bitCount;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_Resize_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F0E RID: 3854 RVA: 0x0004599C File Offset: 0x00043B9C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733164, RefRangeEnd = 733165, XrefRangeStart = 733163, XrefRangeEnd = 733164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F0F RID: 3855 RVA: 0x000459E4 File Offset: 0x00043BE4
			[CallerCount(0)]
			public unsafe void GetElementIndexAndBitOffset(int index, out int elemIndex, out int bitOffset)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &elemIndex;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bitOffset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_GetElementIndexAndBitOffset_Private_Void_Int32_byref_Int32_byref_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000544 RID: 1348
			public unsafe bool this[int index]
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733165, XrefRangeEnd = 733166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 733167, RefRangeEnd = 733168, XrefRangeStart = 733166, XrefRangeEnd = 733167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref index;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F12 RID: 3858 RVA: 0x00045B3C File Offset: 0x00043D3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733168, XrefRangeEnd = 733179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000F13 RID: 3859 RVA: 0x00045B8C File Offset: 0x00043D8C
			// Note: this type is marked as 'beforefieldinit'.
			static ShaderBitArray()
			{
				Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "ShaderBitArray");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr);
				LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_BitsPerElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, "k_BitsPerElement");
				LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, "k_ElementShift");
				LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, "k_ElementMask");
				LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_m_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, "m_Data");
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_elemLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664793);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_bitCapacity_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664794);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664795);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_Resize_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664796);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664797);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_GetElementIndexAndBitOffset_Private_Void_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664798);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664799);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664800);
				LightCookieManager.ShaderBitArray.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, 100664801);
			}

			// Token: 0x06000F14 RID: 3860 RVA: 0x0001105C File Offset: 0x0000F25C
			public ShaderBitArray(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000F15 RID: 3861 RVA: 0x00045CBB File Offset: 0x00043EBB
			public ShaderBitArray()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr))
			{
			}

			// Token: 0x1700053D RID: 1341
			// (get) Token: 0x06000F16 RID: 3862 RVA: 0x00045CD0 File Offset: 0x00043ED0
			// (set) Token: 0x06000F17 RID: 3863 RVA: 0x00045CEE File Offset: 0x00043EEE
			public unsafe static int k_BitsPerElement
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_BitsPerElement, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_BitsPerElement, (void*)(&value));
				}
			}

			// Token: 0x1700053E RID: 1342
			// (get) Token: 0x06000F18 RID: 3864 RVA: 0x00045D00 File Offset: 0x00043F00
			// (set) Token: 0x06000F19 RID: 3865 RVA: 0x00045D1E File Offset: 0x00043F1E
			public unsafe static int k_ElementShift
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementShift, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementShift, (void*)(&value));
				}
			}

			// Token: 0x1700053F RID: 1343
			// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00045D30 File Offset: 0x00043F30
			// (set) Token: 0x06000F1B RID: 3867 RVA: 0x00045D4E File Offset: 0x00043F4E
			public unsafe static int k_ElementMask
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementMask, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_k_ElementMask, (void*)(&value));
				}
			}

			// Token: 0x17000540 RID: 1344
			// (get) Token: 0x06000F1C RID: 3868 RVA: 0x00045D60 File Offset: 0x00043F60
			// (set) Token: 0x06000F1D RID: 3869 RVA: 0x00045D94 File Offset: 0x00043F94
			public unsafe Il2CppStructArray<float> m_Data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_m_Data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.ShaderBitArray.NativeFieldInfoPtr_m_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000ADA RID: 2778
			private static readonly IntPtr NativeFieldInfoPtr_k_BitsPerElement;

			// Token: 0x04000ADB RID: 2779
			private static readonly IntPtr NativeFieldInfoPtr_k_ElementShift;

			// Token: 0x04000ADC RID: 2780
			private static readonly IntPtr NativeFieldInfoPtr_k_ElementMask;

			// Token: 0x04000ADD RID: 2781
			private static readonly IntPtr NativeFieldInfoPtr_m_Data;

			// Token: 0x04000ADE RID: 2782
			private static readonly IntPtr NativeMethodInfoPtr_get_elemLength_Public_get_Int32_0;

			// Token: 0x04000ADF RID: 2783
			private static readonly IntPtr NativeMethodInfoPtr_get_bitCapacity_Public_get_Int32_0;

			// Token: 0x04000AE0 RID: 2784
			private static readonly IntPtr NativeMethodInfoPtr_get_data_Public_get_Il2CppStructArray_1_Single_0;

			// Token: 0x04000AE1 RID: 2785
			private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Void_Int32_0;

			// Token: 0x04000AE2 RID: 2786
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

			// Token: 0x04000AE3 RID: 2787
			private static readonly IntPtr NativeMethodInfoPtr_GetElementIndexAndBitOffset_Private_Void_Int32_byref_Int32_byref_Int32_0;

			// Token: 0x04000AE4 RID: 2788
			private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Boolean_Int32_0;

			// Token: 0x04000AE5 RID: 2789
			private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_Boolean_0;

			// Token: 0x04000AE6 RID: 2790
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x020000FB RID: 251
		public class LightCookieShaderData : Object
		{
			// Token: 0x1700054F RID: 1359
			// (get) Token: 0x06000F1E RID: 3870 RVA: 0x00045DBC File Offset: 0x00043FBC
			public unsafe Il2CppStructArray<Matrix4x4> worldToLights
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_worldToLights_Public_get_Il2CppStructArray_1_Matrix4x4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr3) : null;
				}
			}

			// Token: 0x17000550 RID: 1360
			// (get) Token: 0x06000F1F RID: 3871 RVA: 0x00045E14 File Offset: 0x00044014
			public unsafe LightCookieManager.ShaderBitArray cookieEnableBits
			{
				[CallerCount(18)]
				[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_cookieEnableBits_Public_get_ShaderBitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new LightCookieManager.ShaderBitArray(intPtr);
				}
			}

			// Token: 0x17000551 RID: 1361
			// (get) Token: 0x06000F20 RID: 3872 RVA: 0x00045E60 File Offset: 0x00044060
			public unsafe Il2CppStructArray<Vector4> atlasUVRects
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_atlasUVRects_Public_get_Il2CppStructArray_1_Vector4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr3) : null;
				}
			}

			// Token: 0x17000552 RID: 1362
			// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00045EB8 File Offset: 0x000440B8
			public unsafe Il2CppStructArray<float> lightTypes
			{
				[CallerCount(3)]
				[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_lightTypes_Public_get_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
				}
			}

			// Token: 0x17000553 RID: 1363
			// (get) Token: 0x06000F22 RID: 3874 RVA: 0x00045F10 File Offset: 0x00044110
			// (set) Token: 0x06000F23 RID: 3875 RVA: 0x00045F60 File Offset: 0x00044160
			public unsafe bool isUploaded
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_isUploaded_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_set_isUploaded_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000F24 RID: 3876 RVA: 0x00045FB4 File Offset: 0x000441B4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733181, RefRangeEnd = 733182, XrefRangeStart = 733179, XrefRangeEnd = 733181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LightCookieShaderData(int size, bool useStructuredBuffer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useStructuredBuffer;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F25 RID: 3877 RVA: 0x00046024 File Offset: 0x00044224
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733185, RefRangeEnd = 733186, XrefRangeStart = 733182, XrefRangeEnd = 733185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F26 RID: 3878 RVA: 0x00046068 File Offset: 0x00044268
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 733227, RefRangeEnd = 733229, XrefRangeStart = 733186, XrefRangeEnd = 733227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Resize(int size)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref size;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Resize_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F27 RID: 3879 RVA: 0x000460BC File Offset: 0x000442BC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733254, RefRangeEnd = 733255, XrefRangeStart = 733229, XrefRangeEnd = 733254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Upload(CommandBuffer cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Upload_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F28 RID: 3880 RVA: 0x00046118 File Offset: 0x00044318
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 733261, RefRangeEnd = 733262, XrefRangeStart = 733255, XrefRangeEnd = 733261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear(CommandBuffer cmd)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F29 RID: 3881 RVA: 0x00046174 File Offset: 0x00044374
			// Note: this type is marked as 'beforefieldinit'.
			static LightCookieShaderData()
			{
				Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LightCookieManager>.NativeClassPtr, "LightCookieShaderData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr);
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_Size");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_UseStructuredBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_UseStructuredBuffer");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightCpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_WorldToLightCpuData");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectCpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_AtlasUVRectCpuData");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeCpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_LightTypeCpuData");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_CookieEnableBitsCpuData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_CookieEnableBitsCpuData");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_WorldToLightBuffer");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_AtlasUVRectBuffer");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "m_LightTypeBuffer");
				LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, "<isUploaded>k__BackingField");
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_worldToLights_Public_get_Il2CppStructArray_1_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664802);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_cookieEnableBits_Public_get_ShaderBitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664803);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_atlasUVRects_Public_get_Il2CppStructArray_1_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664804);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_lightTypes_Public_get_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664805);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_get_isUploaded_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664806);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_set_isUploaded_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664807);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664808);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664809);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Resize_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664810);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Upload_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664811);
				LightCookieManager.LightCookieShaderData.NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightCookieManager.LightCookieShaderData>.NativeClassPtr, 100664812);
			}

			// Token: 0x06000F2A RID: 3882 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public LightCookieShaderData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000545 RID: 1349
			// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00046344 File Offset: 0x00044544
			// (set) Token: 0x06000F2C RID: 3884 RVA: 0x0004636C File Offset: 0x0004456C
			public unsafe int m_Size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_Size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_Size)) = value;
				}
			}

			// Token: 0x17000546 RID: 1350
			// (get) Token: 0x06000F2D RID: 3885 RVA: 0x00046390 File Offset: 0x00044590
			// (set) Token: 0x06000F2E RID: 3886 RVA: 0x000463B8 File Offset: 0x000445B8
			public unsafe bool m_UseStructuredBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_UseStructuredBuffer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_UseStructuredBuffer)) = value;
				}
			}

			// Token: 0x17000547 RID: 1351
			// (get) Token: 0x06000F2F RID: 3887 RVA: 0x000463DC File Offset: 0x000445DC
			// (set) Token: 0x06000F30 RID: 3888 RVA: 0x00046410 File Offset: 0x00044610
			public unsafe Il2CppStructArray<Matrix4x4> m_WorldToLightCpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightCpuData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Matrix4x4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightCpuData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000548 RID: 1352
			// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00046438 File Offset: 0x00044638
			// (set) Token: 0x06000F32 RID: 3890 RVA: 0x0004646C File Offset: 0x0004466C
			public unsafe Il2CppStructArray<Vector4> m_AtlasUVRectCpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectCpuData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector4>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectCpuData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000549 RID: 1353
			// (get) Token: 0x06000F33 RID: 3891 RVA: 0x00046494 File Offset: 0x00044694
			// (set) Token: 0x06000F34 RID: 3892 RVA: 0x000464C8 File Offset: 0x000446C8
			public unsafe Il2CppStructArray<float> m_LightTypeCpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeCpuData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeCpuData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054A RID: 1354
			// (get) Token: 0x06000F35 RID: 3893 RVA: 0x000464F0 File Offset: 0x000446F0
			// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00046522 File Offset: 0x00044722
			public LightCookieManager.ShaderBitArray m_CookieEnableBitsCpuData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_CookieEnableBitsCpuData);
					return new LightCookieManager.ShaderBitArray(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_CookieEnableBitsCpuData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LightCookieManager.ShaderBitArray>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700054B RID: 1355
			// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00046558 File Offset: 0x00044758
			// (set) Token: 0x06000F38 RID: 3896 RVA: 0x0004658C File Offset: 0x0004478C
			public unsafe ComputeBuffer m_WorldToLightBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_WorldToLightBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054C RID: 1356
			// (get) Token: 0x06000F39 RID: 3897 RVA: 0x000465B4 File Offset: 0x000447B4
			// (set) Token: 0x06000F3A RID: 3898 RVA: 0x000465E8 File Offset: 0x000447E8
			public unsafe ComputeBuffer m_AtlasUVRectBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_AtlasUVRectBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054D RID: 1357
			// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00046610 File Offset: 0x00044810
			// (set) Token: 0x06000F3C RID: 3900 RVA: 0x00046644 File Offset: 0x00044844
			public unsafe ComputeBuffer m_LightTypeBuffer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeBuffer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComputeBuffer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_m_LightTypeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700054E RID: 1358
			// (get) Token: 0x06000F3D RID: 3901 RVA: 0x0004666C File Offset: 0x0004486C
			// (set) Token: 0x06000F3E RID: 3902 RVA: 0x00046694 File Offset: 0x00044894
			public unsafe bool field_Private_Boolean_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_field_Private_Boolean_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightCookieManager.LightCookieShaderData.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
				}
			}

			// Token: 0x04000AE7 RID: 2791
			private static readonly IntPtr NativeFieldInfoPtr_m_Size;

			// Token: 0x04000AE8 RID: 2792
			private static readonly IntPtr NativeFieldInfoPtr_m_UseStructuredBuffer;

			// Token: 0x04000AE9 RID: 2793
			private static readonly IntPtr NativeFieldInfoPtr_m_WorldToLightCpuData;

			// Token: 0x04000AEA RID: 2794
			private static readonly IntPtr NativeFieldInfoPtr_m_AtlasUVRectCpuData;

			// Token: 0x04000AEB RID: 2795
			private static readonly IntPtr NativeFieldInfoPtr_m_LightTypeCpuData;

			// Token: 0x04000AEC RID: 2796
			private static readonly IntPtr NativeFieldInfoPtr_m_CookieEnableBitsCpuData;

			// Token: 0x04000AED RID: 2797
			private static readonly IntPtr NativeFieldInfoPtr_m_WorldToLightBuffer;

			// Token: 0x04000AEE RID: 2798
			private static readonly IntPtr NativeFieldInfoPtr_m_AtlasUVRectBuffer;

			// Token: 0x04000AEF RID: 2799
			private static readonly IntPtr NativeFieldInfoPtr_m_LightTypeBuffer;

			// Token: 0x04000AF0 RID: 2800
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

			// Token: 0x04000AF1 RID: 2801
			private static readonly IntPtr NativeMethodInfoPtr_get_worldToLights_Public_get_Il2CppStructArray_1_Matrix4x4_0;

			// Token: 0x04000AF2 RID: 2802
			private static readonly IntPtr NativeMethodInfoPtr_get_cookieEnableBits_Public_get_ShaderBitArray_0;

			// Token: 0x04000AF3 RID: 2803
			private static readonly IntPtr NativeMethodInfoPtr_get_atlasUVRects_Public_get_Il2CppStructArray_1_Vector4_0;

			// Token: 0x04000AF4 RID: 2804
			private static readonly IntPtr NativeMethodInfoPtr_get_lightTypes_Public_get_Il2CppStructArray_1_Single_0;

			// Token: 0x04000AF5 RID: 2805
			private static readonly IntPtr NativeMethodInfoPtr_get_isUploaded_Public_get_Boolean_0;

			// Token: 0x04000AF6 RID: 2806
			private static readonly IntPtr NativeMethodInfoPtr_set_isUploaded_Public_set_Void_Boolean_0;

			// Token: 0x04000AF7 RID: 2807
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Boolean_0;

			// Token: 0x04000AF8 RID: 2808
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

			// Token: 0x04000AF9 RID: 2809
			private static readonly IntPtr NativeMethodInfoPtr_Resize_Public_Void_Int32_0;

			// Token: 0x04000AFA RID: 2810
			private static readonly IntPtr NativeMethodInfoPtr_Upload_Public_Void_CommandBuffer_0;

			// Token: 0x04000AFB RID: 2811
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_CommandBuffer_0;
		}
	}
}
