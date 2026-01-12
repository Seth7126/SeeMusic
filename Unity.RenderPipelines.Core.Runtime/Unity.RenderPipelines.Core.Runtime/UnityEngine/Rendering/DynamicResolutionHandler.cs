using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering
{
	// Token: 0x020000A8 RID: 168
	public class DynamicResolutionHandler : Object
	{
		// Token: 0x06000808 RID: 2056 RVA: 0x000268EC File Offset: 0x00024AEC
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00026930 File Offset: 0x00024B30
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x00026980 File Offset: 0x00024B80
		public unsafe DynamicResUpscaleFilter filter
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_get_filter_Public_get_DynamicResUpscaleFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_set_filter_Private_set_Void_DynamicResUpscaleFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000269D4 File Offset: 0x00024BD4
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x00026A24 File Offset: 0x00024C24
		public unsafe Vector2Int finalViewport
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_get_finalViewport_Public_get_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_set_finalViewport_Public_set_Void_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00026ACC File Offset: 0x00024CCC
		// (set) Token: 0x0600080D RID: 2061 RVA: 0x00026A78 File Offset: 0x00024C78
		public unsafe bool runUpscalerFilterOnFullResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_get_runUpscalerFilterOnFullResolution_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_set_runUpscalerFilterOnFullResolution_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00026B1C File Offset: 0x00024D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928696, RefRangeEnd = 928697, XrefRangeStart = 928689, XrefRangeEnd = 928696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FlushScalableBufferManagerState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_FlushScalableBufferManagerState_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00026B6C File Offset: 0x00024D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928762, RefRangeEnd = 928763, XrefRangeStart = 928697, XrefRangeEnd = 928762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicResolutionHandler GetOrCreateDrsInstanceHandler(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetOrCreateDrsInstanceHandler_Private_Static_DynamicResolutionHandler_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicResolutionHandler>(intPtr3) : null;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00026C20 File Offset: 0x00024E20
		// (set) Token: 0x06000811 RID: 2065 RVA: 0x00026BCC File Offset: 0x00024DCC
		public unsafe DynamicResolutionHandler.UpsamplerScheduleType upsamplerSchedule
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_get_upsamplerSchedule_Public_get_UpsamplerScheduleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_set_upsamplerSchedule_Public_set_Void_UpsamplerScheduleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x00026C70 File Offset: 0x00024E70
		public unsafe static DynamicResolutionHandler instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928763, XrefRangeEnd = 928767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_get_instance_Public_Static_get_DynamicResolutionHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicResolutionHandler>(intPtr3) : null;
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00026CB8 File Offset: 0x00024EB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928768, RefRangeEnd = 928769, XrefRangeStart = 928767, XrefRangeEnd = 928768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicResolutionHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00026D04 File Offset: 0x00024F04
		[CallerCount(0)]
		public unsafe static float DefaultDynamicResMethod()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_DefaultDynamicResMethod_Private_Static_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00026D48 File Offset: 0x00024F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928784, RefRangeEnd = 928785, XrefRangeStart = 928769, XrefRangeEnd = 928784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessSettings(GlobalDynamicResolutionSettings settings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref settings;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_ProcessSettings_Private_Void_GlobalDynamicResolutionSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00026D9C File Offset: 0x00024F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928785, XrefRangeEnd = 928787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetResolvedScale()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetResolvedScale_Public_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00026DEC File Offset: 0x00024FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928787, XrefRangeEnd = 928792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float CalculateMipBias(Vector2Int inputResolution, Vector2Int outputResolution, bool forceApply = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inputResolution;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outputResolution;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceApply;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_CalculateMipBias_Public_Single_Vector2Int_Vector2Int_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00026E74 File Offset: 0x00025074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928792, XrefRangeEnd = 928798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scaler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scalerType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SetDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00026ED4 File Offset: 0x000250D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928798, XrefRangeEnd = 928804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSystemDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scaler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scalerType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SetSystemDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00026F34 File Offset: 0x00025134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928804, XrefRangeEnd = 928808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetActiveDynamicScalerSlot(DynamicResScalerSlot slot)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref slot;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SetActiveDynamicScalerSlot_Public_Static_Void_DynamicResScalerSlot_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00026F7C File Offset: 0x0002517C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928808, XrefRangeEnd = 928816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearSelectedCamera()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_ClearSelectedCamera_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00026FB0 File Offset: 0x000251B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928816, XrefRangeEnd = 928836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetUpscaleFilter(Camera camera, DynamicResUpscaleFilter filter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref filter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SetUpscaleFilter_Public_Static_Void_Camera_DynamicResUpscaleFilter_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00027010 File Offset: 0x00025210
		[CallerCount(0)]
		public unsafe void SetCurrentCameraRequest(bool cameraRequest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cameraRequest;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SetCurrentCameraRequest_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00027064 File Offset: 0x00025264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928836, XrefRangeEnd = 928867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateAndUseCamera(Camera camera, Nullable<GlobalDynamicResolutionSettings> settings = null, Action OnResolutionChange = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(settings);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(OnResolutionChange);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_UpdateAndUseCamera_Public_Static_Void_Camera_Nullable_1_GlobalDynamicResolutionSettings_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x000270E0 File Offset: 0x000252E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928886, RefRangeEnd = 928887, XrefRangeStart = 928867, XrefRangeEnd = 928886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(GlobalDynamicResolutionSettings settings, Action OnResolutionChange = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref settings;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(OnResolutionChange);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_Update_Public_Void_GlobalDynamicResolutionSettings_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0002714C File Offset: 0x0002534C
		[CallerCount(0)]
		public unsafe bool SoftwareDynamicResIsEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_SoftwareDynamicResIsEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0002719C File Offset: 0x0002539C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 928887, RefRangeEnd = 928889, XrefRangeStart = 928887, XrefRangeEnd = 928887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HardwareDynamicResIsEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_HardwareDynamicResIsEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x000271EC File Offset: 0x000253EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928889, RefRangeEnd = 928890, XrefRangeStart = 928889, XrefRangeEnd = 928889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequestsHardwareDynamicResolution()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_RequestsHardwareDynamicResolution_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0002723C File Offset: 0x0002543C
		[CallerCount(0)]
		public unsafe bool DynamicResolutionEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_DynamicResolutionEnabled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0002728C File Offset: 0x0002548C
		[CallerCount(0)]
		public unsafe void ForceSoftwareFallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_ForceSoftwareFallback_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x000272D0 File Offset: 0x000254D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928890, XrefRangeEnd = 928905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int GetScaledSize(Vector2Int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x00027334 File Offset: 0x00025534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928905, XrefRangeEnd = 928921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int ApplyScalesOnSize(Vector2Int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_ApplyScalesOnSize_Public_Vector2Int_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00027398 File Offset: 0x00025598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 928934, RefRangeEnd = 928935, XrefRangeStart = 928921, XrefRangeEnd = 928934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2Int ApplyScalesOnSize(Vector2Int size, Vector2 scales)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref size;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scales;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_ApplyScalesOnSize_Internal_Vector2Int_Vector2Int_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00027410 File Offset: 0x00025610
		[CallerCount(0)]
		public unsafe float GetCurrentScale()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetCurrentScale_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00027460 File Offset: 0x00025660
		[CallerCount(0)]
		public unsafe Vector2Int GetLastScaledSize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetLastScaledSize_Public_Vector2Int_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x000274B0 File Offset: 0x000256B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 928935, XrefRangeEnd = 928939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetLowResMultiplier(float targetLowRes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref targetLowRes;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicResolutionHandler.NativeMethodInfoPtr_GetLowResMultiplier_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x00027514 File Offset: 0x00025714
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicResolutionHandler()
		{
			Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DynamicResolutionHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr);
			DynamicResolutionHandler.NativeFieldInfoPtr_m_Enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_Enabled");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_UseMipBias = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_UseMipBias");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_MinScreenFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_MinScreenFraction");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_MaxScreenFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_MaxScreenFraction");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_CurrentFraction");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_ForcingRes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_ForcingRes");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentCameraRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_CurrentCameraRequest");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_PrevFraction");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_ForceSoftwareFallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_ForceSoftwareFallback");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_RunUpscalerFilterOnFullResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_RunUpscalerFilterOnFullResolution");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_PrevHWScaleWidth");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_PrevHWScaleHeight");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_LastScaledSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_LastScaledSize");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveScalerSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_ActiveScalerSlot");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_ScalerContainers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_ScalerContainers");
			DynamicResolutionHandler.NativeFieldInfoPtr_cachedOriginalSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "cachedOriginalSize");
			DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_DynamicResUpscaleFilter_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "<filter>k__BackingField");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraUpscaleFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_CameraUpscaleFilters");
			DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_Vector2Int_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "<finalViewport>k__BackingField");
			DynamicResolutionHandler.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "type");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_CachedSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_CachedSettings");
			DynamicResolutionHandler.NativeFieldInfoPtr_CameraDictionaryMaxcCapacity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "CameraDictionaryMaxcCapacity");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_OwnerCameraWeakRef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_OwnerCameraWeakRef");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraInstances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_CameraInstances");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_DefaultInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_DefaultInstance");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveCameraId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_ActiveCameraId");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_ActiveInstance");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstanceDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_ActiveInstanceDirty");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwFraction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_GlobalHwFraction");
			DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwUpresActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "s_GlobalHwUpresActive");
			DynamicResolutionHandler.NativeFieldInfoPtr_m_UpsamplerSchedule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "m_UpsamplerSchedule");
			DynamicResolutionHandler.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664079);
			DynamicResolutionHandler.NativeMethodInfoPtr_get_filter_Public_get_DynamicResUpscaleFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664080);
			DynamicResolutionHandler.NativeMethodInfoPtr_set_filter_Private_set_Void_DynamicResUpscaleFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664081);
			DynamicResolutionHandler.NativeMethodInfoPtr_get_finalViewport_Public_get_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664082);
			DynamicResolutionHandler.NativeMethodInfoPtr_set_finalViewport_Public_set_Void_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664083);
			DynamicResolutionHandler.NativeMethodInfoPtr_set_runUpscalerFilterOnFullResolution_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664084);
			DynamicResolutionHandler.NativeMethodInfoPtr_get_runUpscalerFilterOnFullResolution_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664085);
			DynamicResolutionHandler.NativeMethodInfoPtr_FlushScalableBufferManagerState_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664086);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetOrCreateDrsInstanceHandler_Private_Static_DynamicResolutionHandler_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664087);
			DynamicResolutionHandler.NativeMethodInfoPtr_set_upsamplerSchedule_Public_set_Void_UpsamplerScheduleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664088);
			DynamicResolutionHandler.NativeMethodInfoPtr_get_upsamplerSchedule_Public_get_UpsamplerScheduleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664089);
			DynamicResolutionHandler.NativeMethodInfoPtr_get_instance_Public_Static_get_DynamicResolutionHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664090);
			DynamicResolutionHandler.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664091);
			DynamicResolutionHandler.NativeMethodInfoPtr_DefaultDynamicResMethod_Private_Static_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664092);
			DynamicResolutionHandler.NativeMethodInfoPtr_ProcessSettings_Private_Void_GlobalDynamicResolutionSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664093);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetResolvedScale_Public_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664094);
			DynamicResolutionHandler.NativeMethodInfoPtr_CalculateMipBias_Public_Single_Vector2Int_Vector2Int_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664095);
			DynamicResolutionHandler.NativeMethodInfoPtr_SetDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664096);
			DynamicResolutionHandler.NativeMethodInfoPtr_SetSystemDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664097);
			DynamicResolutionHandler.NativeMethodInfoPtr_SetActiveDynamicScalerSlot_Public_Static_Void_DynamicResScalerSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664098);
			DynamicResolutionHandler.NativeMethodInfoPtr_ClearSelectedCamera_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664099);
			DynamicResolutionHandler.NativeMethodInfoPtr_SetUpscaleFilter_Public_Static_Void_Camera_DynamicResUpscaleFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664100);
			DynamicResolutionHandler.NativeMethodInfoPtr_SetCurrentCameraRequest_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664101);
			DynamicResolutionHandler.NativeMethodInfoPtr_UpdateAndUseCamera_Public_Static_Void_Camera_Nullable_1_GlobalDynamicResolutionSettings_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664102);
			DynamicResolutionHandler.NativeMethodInfoPtr_Update_Public_Void_GlobalDynamicResolutionSettings_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664103);
			DynamicResolutionHandler.NativeMethodInfoPtr_SoftwareDynamicResIsEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664104);
			DynamicResolutionHandler.NativeMethodInfoPtr_HardwareDynamicResIsEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664105);
			DynamicResolutionHandler.NativeMethodInfoPtr_RequestsHardwareDynamicResolution_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664106);
			DynamicResolutionHandler.NativeMethodInfoPtr_DynamicResolutionEnabled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664107);
			DynamicResolutionHandler.NativeMethodInfoPtr_ForceSoftwareFallback_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664108);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664109);
			DynamicResolutionHandler.NativeMethodInfoPtr_ApplyScalesOnSize_Public_Vector2Int_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664110);
			DynamicResolutionHandler.NativeMethodInfoPtr_ApplyScalesOnSize_Internal_Vector2Int_Vector2Int_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664111);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetCurrentScale_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664112);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetLastScaledSize_Public_Vector2Int_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664113);
			DynamicResolutionHandler.NativeMethodInfoPtr_GetLowResMultiplier_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, 100664114);
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DynamicResolutionHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x00027A80 File Offset: 0x00025C80
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x00027AA8 File Offset: 0x00025CA8
		public unsafe bool m_Enabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_Enabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_Enabled)) = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x00027ACC File Offset: 0x00025CCC
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x00027AF4 File Offset: 0x00025CF4
		public unsafe bool m_UseMipBias
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_UseMipBias);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_UseMipBias)) = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00027B18 File Offset: 0x00025D18
		// (set) Token: 0x06000833 RID: 2099 RVA: 0x00027B40 File Offset: 0x00025D40
		public unsafe float m_MinScreenFraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_MinScreenFraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_MinScreenFraction)) = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000834 RID: 2100 RVA: 0x00027B64 File Offset: 0x00025D64
		// (set) Token: 0x06000835 RID: 2101 RVA: 0x00027B8C File Offset: 0x00025D8C
		public unsafe float m_MaxScreenFraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_MaxScreenFraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_MaxScreenFraction)) = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00027BB0 File Offset: 0x00025DB0
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x00027BD8 File Offset: 0x00025DD8
		public unsafe float m_CurrentFraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentFraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentFraction)) = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00027BFC File Offset: 0x00025DFC
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x00027C24 File Offset: 0x00025E24
		public unsafe bool m_ForcingRes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_ForcingRes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_ForcingRes)) = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00027C48 File Offset: 0x00025E48
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00027C70 File Offset: 0x00025E70
		public unsafe bool m_CurrentCameraRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentCameraRequest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CurrentCameraRequest)) = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x00027C94 File Offset: 0x00025E94
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x00027CBC File Offset: 0x00025EBC
		public unsafe float m_PrevFraction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevFraction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevFraction)) = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x00027CE0 File Offset: 0x00025EE0
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x00027D08 File Offset: 0x00025F08
		public unsafe bool m_ForceSoftwareFallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_ForceSoftwareFallback);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_ForceSoftwareFallback)) = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x00027D2C File Offset: 0x00025F2C
		// (set) Token: 0x06000841 RID: 2113 RVA: 0x00027D54 File Offset: 0x00025F54
		public unsafe bool m_RunUpscalerFilterOnFullResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_RunUpscalerFilterOnFullResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_RunUpscalerFilterOnFullResolution)) = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x00027D78 File Offset: 0x00025F78
		// (set) Token: 0x06000843 RID: 2115 RVA: 0x00027DA0 File Offset: 0x00025FA0
		public unsafe float m_PrevHWScaleWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleWidth)) = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00027DC4 File Offset: 0x00025FC4
		// (set) Token: 0x06000845 RID: 2117 RVA: 0x00027DEC File Offset: 0x00025FEC
		public unsafe float m_PrevHWScaleHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_PrevHWScaleHeight)) = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00027E10 File Offset: 0x00026010
		// (set) Token: 0x06000847 RID: 2119 RVA: 0x00027E38 File Offset: 0x00026038
		public unsafe Vector2Int m_LastScaledSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_LastScaledSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_LastScaledSize)) = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00027E5C File Offset: 0x0002605C
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x00027E7A File Offset: 0x0002607A
		public unsafe static DynamicResScalerSlot s_ActiveScalerSlot
		{
			get
			{
				DynamicResScalerSlot dynamicResScalerSlot;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveScalerSlot, (void*)(&dynamicResScalerSlot));
				return dynamicResScalerSlot;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveScalerSlot, (void*)(&value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x00027E8C File Offset: 0x0002608C
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x00027EB7 File Offset: 0x000260B7
		public unsafe static Il2CppReferenceArray<DynamicResolutionHandler.ScalerContainer> s_ScalerContainers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ScalerContainers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicResolutionHandler.ScalerContainer>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ScalerContainers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x00027ECC File Offset: 0x000260CC
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00027EF4 File Offset: 0x000260F4
		public unsafe Vector2Int cachedOriginalSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_cachedOriginalSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_cachedOriginalSize)) = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00027F18 File Offset: 0x00026118
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x00027F40 File Offset: 0x00026140
		public unsafe DynamicResUpscaleFilter field_Private_DynamicResUpscaleFilter_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_DynamicResUpscaleFilter_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_DynamicResUpscaleFilter_0)) = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00027F64 File Offset: 0x00026164
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x00027F8F File Offset: 0x0002618F
		public unsafe static Dictionary<int, DynamicResUpscaleFilter> s_CameraUpscaleFilters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraUpscaleFilters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, DynamicResUpscaleFilter>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraUpscaleFilters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x00027FA4 File Offset: 0x000261A4
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x00027FCC File Offset: 0x000261CC
		public unsafe Vector2Int field_Private_Vector2Int_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_Vector2Int_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_field_Private_Vector2Int_0)) = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00027FF0 File Offset: 0x000261F0
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00028018 File Offset: 0x00026218
		public unsafe DynamicResolutionType type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x0002803C File Offset: 0x0002623C
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x00028064 File Offset: 0x00026264
		public unsafe GlobalDynamicResolutionSettings m_CachedSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CachedSettings);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_CachedSettings)) = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x00028088 File Offset: 0x00026288
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x000280A6 File Offset: 0x000262A6
		public unsafe static int CameraDictionaryMaxcCapacity
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_CameraDictionaryMaxcCapacity, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_CameraDictionaryMaxcCapacity, (void*)(&value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x000280B8 File Offset: 0x000262B8
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x000280EC File Offset: 0x000262EC
		public unsafe WeakReference m_OwnerCameraWeakRef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_OwnerCameraWeakRef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_OwnerCameraWeakRef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00028114 File Offset: 0x00026314
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x0002813F File Offset: 0x0002633F
		public unsafe static Dictionary<int, DynamicResolutionHandler> s_CameraInstances
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraInstances, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, DynamicResolutionHandler>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_CameraInstances, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00028154 File Offset: 0x00026354
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x0002817F File Offset: 0x0002637F
		public unsafe static DynamicResolutionHandler s_DefaultInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_DefaultInstance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicResolutionHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_DefaultInstance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00028194 File Offset: 0x00026394
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x000281B2 File Offset: 0x000263B2
		public unsafe static int s_ActiveCameraId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveCameraId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveCameraId, (void*)(&value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x000281C4 File Offset: 0x000263C4
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x000281EF File Offset: 0x000263EF
		public unsafe static DynamicResolutionHandler s_ActiveInstance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicResolutionHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x00028204 File Offset: 0x00026404
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x00028222 File Offset: 0x00026422
		public unsafe static bool s_ActiveInstanceDirty
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstanceDirty, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_ActiveInstanceDirty, (void*)(&value));
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00028234 File Offset: 0x00026434
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00028252 File Offset: 0x00026452
		public unsafe static float s_GlobalHwFraction
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwFraction, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwFraction, (void*)(&value));
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00028264 File Offset: 0x00026464
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00028282 File Offset: 0x00026482
		public unsafe static bool s_GlobalHwUpresActive
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwUpresActive, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicResolutionHandler.NativeFieldInfoPtr_s_GlobalHwUpresActive, (void*)(&value));
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x00028294 File Offset: 0x00026494
		// (set) Token: 0x0600086B RID: 2155 RVA: 0x000282BC File Offset: 0x000264BC
		public unsafe DynamicResolutionHandler.UpsamplerScheduleType m_UpsamplerSchedule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_UpsamplerSchedule);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.NativeFieldInfoPtr_m_UpsamplerSchedule)) = value;
			}
		}

		// Token: 0x040005C6 RID: 1478
		private static readonly IntPtr NativeFieldInfoPtr_m_Enabled;

		// Token: 0x040005C7 RID: 1479
		private static readonly IntPtr NativeFieldInfoPtr_m_UseMipBias;

		// Token: 0x040005C8 RID: 1480
		private static readonly IntPtr NativeFieldInfoPtr_m_MinScreenFraction;

		// Token: 0x040005C9 RID: 1481
		private static readonly IntPtr NativeFieldInfoPtr_m_MaxScreenFraction;

		// Token: 0x040005CA RID: 1482
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentFraction;

		// Token: 0x040005CB RID: 1483
		private static readonly IntPtr NativeFieldInfoPtr_m_ForcingRes;

		// Token: 0x040005CC RID: 1484
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentCameraRequest;

		// Token: 0x040005CD RID: 1485
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevFraction;

		// Token: 0x040005CE RID: 1486
		private static readonly IntPtr NativeFieldInfoPtr_m_ForceSoftwareFallback;

		// Token: 0x040005CF RID: 1487
		private static readonly IntPtr NativeFieldInfoPtr_m_RunUpscalerFilterOnFullResolution;

		// Token: 0x040005D0 RID: 1488
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevHWScaleWidth;

		// Token: 0x040005D1 RID: 1489
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevHWScaleHeight;

		// Token: 0x040005D2 RID: 1490
		private static readonly IntPtr NativeFieldInfoPtr_m_LastScaledSize;

		// Token: 0x040005D3 RID: 1491
		private static readonly IntPtr NativeFieldInfoPtr_s_ActiveScalerSlot;

		// Token: 0x040005D4 RID: 1492
		private static readonly IntPtr NativeFieldInfoPtr_s_ScalerContainers;

		// Token: 0x040005D5 RID: 1493
		private static readonly IntPtr NativeFieldInfoPtr_cachedOriginalSize;

		// Token: 0x040005D6 RID: 1494
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_DynamicResUpscaleFilter_0;

		// Token: 0x040005D7 RID: 1495
		private static readonly IntPtr NativeFieldInfoPtr_s_CameraUpscaleFilters;

		// Token: 0x040005D8 RID: 1496
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Vector2Int_0;

		// Token: 0x040005D9 RID: 1497
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x040005DA RID: 1498
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedSettings;

		// Token: 0x040005DB RID: 1499
		private static readonly IntPtr NativeFieldInfoPtr_CameraDictionaryMaxcCapacity;

		// Token: 0x040005DC RID: 1500
		private static readonly IntPtr NativeFieldInfoPtr_m_OwnerCameraWeakRef;

		// Token: 0x040005DD RID: 1501
		private static readonly IntPtr NativeFieldInfoPtr_s_CameraInstances;

		// Token: 0x040005DE RID: 1502
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultInstance;

		// Token: 0x040005DF RID: 1503
		private static readonly IntPtr NativeFieldInfoPtr_s_ActiveCameraId;

		// Token: 0x040005E0 RID: 1504
		private static readonly IntPtr NativeFieldInfoPtr_s_ActiveInstance;

		// Token: 0x040005E1 RID: 1505
		private static readonly IntPtr NativeFieldInfoPtr_s_ActiveInstanceDirty;

		// Token: 0x040005E2 RID: 1506
		private static readonly IntPtr NativeFieldInfoPtr_s_GlobalHwFraction;

		// Token: 0x040005E3 RID: 1507
		private static readonly IntPtr NativeFieldInfoPtr_s_GlobalHwUpresActive;

		// Token: 0x040005E4 RID: 1508
		private static readonly IntPtr NativeFieldInfoPtr_m_UpsamplerSchedule;

		// Token: 0x040005E5 RID: 1509
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeMethodInfoPtr_get_filter_Public_get_DynamicResUpscaleFilter_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeMethodInfoPtr_set_filter_Private_set_Void_DynamicResUpscaleFilter_0;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeMethodInfoPtr_get_finalViewport_Public_get_Vector2Int_0;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeMethodInfoPtr_set_finalViewport_Public_set_Void_Vector2Int_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeMethodInfoPtr_set_runUpscalerFilterOnFullResolution_Public_set_Void_Boolean_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeMethodInfoPtr_get_runUpscalerFilterOnFullResolution_Public_get_Boolean_0;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeMethodInfoPtr_FlushScalableBufferManagerState_Private_Boolean_0;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateDrsInstanceHandler_Private_Static_DynamicResolutionHandler_Camera_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeMethodInfoPtr_set_upsamplerSchedule_Public_set_Void_UpsamplerScheduleType_0;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeMethodInfoPtr_get_upsamplerSchedule_Public_get_UpsamplerScheduleType_0;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_DynamicResolutionHandler_0;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_DefaultDynamicResMethod_Private_Static_Single_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_ProcessSettings_Private_Void_GlobalDynamicResolutionSettings_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_GetResolvedScale_Public_Vector2_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_CalculateMipBias_Public_Single_Vector2Int_Vector2Int_Boolean_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_SetDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_SetSystemDynamicResScaler_Public_Static_Void_PerformDynamicRes_DynamicResScalePolicyType_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveDynamicScalerSlot_Public_Static_Void_DynamicResScalerSlot_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_ClearSelectedCamera_Public_Static_Void_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_SetUpscaleFilter_Public_Static_Void_Camera_DynamicResUpscaleFilter_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_SetCurrentCameraRequest_Public_Void_Boolean_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAndUseCamera_Public_Static_Void_Camera_Nullable_1_GlobalDynamicResolutionSettings_Action_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_GlobalDynamicResolutionSettings_Action_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_SoftwareDynamicResIsEnabled_Public_Boolean_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_HardwareDynamicResIsEnabled_Public_Boolean_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_RequestsHardwareDynamicResolution_Public_Boolean_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_DynamicResolutionEnabled_Public_Boolean_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_ForceSoftwareFallback_Public_Void_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_GetScaledSize_Public_Vector2Int_Vector2Int_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_ApplyScalesOnSize_Public_Vector2Int_Vector2Int_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr_ApplyScalesOnSize_Internal_Vector2Int_Vector2Int_Vector2_0;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentScale_Public_Single_0;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeMethodInfoPtr_GetLastScaledSize_Public_Vector2Int_0;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeMethodInfoPtr_GetLowResMultiplier_Public_Single_Single_0;

		// Token: 0x020000A9 RID: 169
		public sealed class ScalerContainer : ValueType
		{
			// Token: 0x0600086C RID: 2156 RVA: 0x000282E0 File Offset: 0x000264E0
			// Note: this type is marked as 'beforefieldinit'.
			static ScalerContainer()
			{
				Il2CppClassPointerStore<DynamicResolutionHandler.ScalerContainer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicResolutionHandler>.NativeClassPtr, "ScalerContainer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicResolutionHandler.ScalerContainer>.NativeClassPtr);
				DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler.ScalerContainer>.NativeClassPtr, "type");
				DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicResolutionHandler.ScalerContainer>.NativeClassPtr, "method");
			}

			// Token: 0x0600086D RID: 2157 RVA: 0x0000415B File Offset: 0x0000235B
			public ScalerContainer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600086E RID: 2158 RVA: 0x00028333 File Offset: 0x00026533
			public ScalerContainer()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicResolutionHandler.ScalerContainer>.NativeClassPtr))
			{
			}

			// Token: 0x17000255 RID: 597
			// (get) Token: 0x0600086F RID: 2159 RVA: 0x00028348 File Offset: 0x00026548
			// (set) Token: 0x06000870 RID: 2160 RVA: 0x00028370 File Offset: 0x00026570
			public unsafe DynamicResScalePolicyType type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_type);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_type)) = value;
				}
			}

			// Token: 0x17000256 RID: 598
			// (get) Token: 0x06000871 RID: 2161 RVA: 0x00028394 File Offset: 0x00026594
			// (set) Token: 0x06000872 RID: 2162 RVA: 0x000283C8 File Offset: 0x000265C8
			public unsafe PerformDynamicRes method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_method);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PerformDynamicRes>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicResolutionHandler.ScalerContainer.NativeFieldInfoPtr_method), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000609 RID: 1545
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x0400060A RID: 1546
			private static readonly IntPtr NativeFieldInfoPtr_method;
		}

		// Token: 0x020000AA RID: 170
		public enum UpsamplerScheduleType
		{
			// Token: 0x0400060C RID: 1548
			BeforePost,
			// Token: 0x0400060D RID: 1549
			AfterPost
		}
	}
}
