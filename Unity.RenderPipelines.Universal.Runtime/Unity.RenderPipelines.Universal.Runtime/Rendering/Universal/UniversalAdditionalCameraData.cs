using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200015B RID: 347
	public class UniversalAdditionalCameraData : MonoBehaviour
	{
		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x000561C4 File Offset: 0x000543C4
		public unsafe float version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_version_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x00056214 File Offset: 0x00054414
		public unsafe static UniversalAdditionalCameraData defaultAdditionalCameraData
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736621, XrefRangeEnd = 736647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_defaultAdditionalCameraData_Internal_Static_get_UniversalAdditionalCameraData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UniversalAdditionalCameraData>(intPtr3) : null;
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0005625C File Offset: 0x0005445C
		public unsafe Camera camera
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 736655, RefRangeEnd = 736656, XrefRangeStart = 736647, XrefRangeEnd = 736655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_camera_Internal_get_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x000562B4 File Offset: 0x000544B4
		// (set) Token: 0x0600131C RID: 4892 RVA: 0x00056304 File Offset: 0x00054504
		public unsafe bool renderShadows
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 517541, RefRangeEnd = 517542, XrefRangeStart = 517541, XrefRangeEnd = 517542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderShadows_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderShadows_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00056358 File Offset: 0x00054558
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x000563A8 File Offset: 0x000545A8
		public unsafe CameraOverrideOption requiresDepthOption
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresDepthOption_Public_get_CameraOverrideOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresDepthOption_Public_set_Void_CameraOverrideOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x000563FC File Offset: 0x000545FC
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x0005644C File Offset: 0x0005464C
		public unsafe CameraOverrideOption requiresColorOption
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresColorOption_Public_get_CameraOverrideOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresColorOption_Public_set_Void_CameraOverrideOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x000564A0 File Offset: 0x000546A0
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x000564F0 File Offset: 0x000546F0
		public unsafe CameraRenderType renderType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderType_Public_get_CameraRenderType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderType_Public_set_Void_CameraRenderType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00056544 File Offset: 0x00054744
		public unsafe List<Camera> cameraStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 736663, RefRangeEnd = 736667, XrefRangeStart = 736656, XrefRangeEnd = 736663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_cameraStack_Public_get_List_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<Camera>>(intPtr3) : null;
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0005659C File Offset: 0x0005479C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736721, RefRangeEnd = 736722, XrefRangeStart = 736667, XrefRangeEnd = 736721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCameraStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_UpdateCameraStack_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x000565E0 File Offset: 0x000547E0
		public unsafe bool clearDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_clearDepth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00056630 File Offset: 0x00054830
		// (set) Token: 0x06001327 RID: 4903 RVA: 0x00056680 File Offset: 0x00054880
		public unsafe bool requiresDepthTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 736723, RefRangeEnd = 736724, XrefRangeStart = 736722, XrefRangeEnd = 736723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresDepthTexture_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresDepthTexture_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x000566D4 File Offset: 0x000548D4
		// (set) Token: 0x06001329 RID: 4905 RVA: 0x00056724 File Offset: 0x00054924
		public unsafe bool requiresColorTexture
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 736725, RefRangeEnd = 736726, XrefRangeStart = 736724, XrefRangeEnd = 736725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresColorTexture_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresColorTexture_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x00056778 File Offset: 0x00054978
		public unsafe ScriptableRenderer scriptableRenderer
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 736789, RefRangeEnd = 736796, XrefRangeStart = 736726, XrefRangeEnd = 736789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableRenderer>(intPtr3) : null;
			}
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x000567D0 File Offset: 0x000549D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRenderer(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_SetRenderer_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x00056824 File Offset: 0x00054A24
		// (set) Token: 0x0600132D RID: 4909 RVA: 0x00056874 File Offset: 0x00054A74
		public unsafe LayerMask volumeLayerMask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeLayerMask_Public_get_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeLayerMask_Public_set_Void_LayerMask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000568C8 File Offset: 0x00054AC8
		// (set) Token: 0x0600132F RID: 4911 RVA: 0x00056920 File Offset: 0x00054B20
		public unsafe Transform volumeTrigger
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeTrigger_Public_get_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeTrigger_Public_set_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0005697C File Offset: 0x00054B7C
		// (set) Token: 0x06001331 RID: 4913 RVA: 0x000569CC File Offset: 0x00054BCC
		public unsafe VolumeFrameworkUpdateMode volumeFrameworkUpdateMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Internal_get_VolumeFrameworkUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeFrameworkUpdateMode_Internal_set_Void_VolumeFrameworkUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001332 RID: 4914 RVA: 0x00056A20 File Offset: 0x00054C20
		public unsafe bool requiresVolumeFrameworkUpdate
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 736797, RefRangeEnd = 736800, XrefRangeStart = 736796, XrefRangeEnd = 736797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresVolumeFrameworkUpdate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x00056A70 File Offset: 0x00054C70
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x00056AC8 File Offset: 0x00054CC8
		public unsafe VolumeStack volumeStack
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeStack_Public_get_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 736828, RefRangeEnd = 736831, XrefRangeStart = 736800, XrefRangeEnd = 736828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeStack_Public_set_Void_VolumeStack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00056B24 File Offset: 0x00054D24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 736882, RefRangeEnd = 736883, XrefRangeStart = 736831, XrefRangeEnd = 736882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetOrCreateVolumeStack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_GetOrCreateVolumeStack_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001336 RID: 4918 RVA: 0x00056B68 File Offset: 0x00054D68
		// (set) Token: 0x06001337 RID: 4919 RVA: 0x00056BB8 File Offset: 0x00054DB8
		public unsafe bool renderPostProcessing
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderPostProcessing_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderPostProcessing_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001338 RID: 4920 RVA: 0x00056C0C File Offset: 0x00054E0C
		// (set) Token: 0x06001339 RID: 4921 RVA: 0x00056C5C File Offset: 0x00054E5C
		public unsafe AntialiasingMode antialiasing
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_antialiasing_Public_get_AntialiasingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_antialiasing_Public_set_Void_AntialiasingMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600133A RID: 4922 RVA: 0x00056CB0 File Offset: 0x00054EB0
		// (set) Token: 0x0600133B RID: 4923 RVA: 0x00056D00 File Offset: 0x00054F00
		public unsafe AntialiasingQuality antialiasingQuality
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_antialiasingQuality_Public_get_AntialiasingQuality_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_antialiasingQuality_Public_set_Void_AntialiasingQuality_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600133C RID: 4924 RVA: 0x00056D54 File Offset: 0x00054F54
		public unsafe MotionVectorsPersistentData motionVectorsPersistentData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_motionVectorsPersistentData_Internal_get_MotionVectorsPersistentData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MotionVectorsPersistentData>(intPtr3) : null;
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x00056DAC File Offset: 0x00054FAC
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x00056DFC File Offset: 0x00054FFC
		public unsafe bool stopNaN
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_stopNaN_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_stopNaN_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x00056E50 File Offset: 0x00055050
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x00056EA0 File Offset: 0x000550A0
		public unsafe bool dithering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_dithering_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_dithering_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00056EF4 File Offset: 0x000550F4
		// (set) Token: 0x06001342 RID: 4930 RVA: 0x00056F44 File Offset: 0x00055144
		public unsafe bool allowXRRendering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_get_allowXRRendering_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_set_allowXRRendering_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x00056F98 File Offset: 0x00055198
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x00056FDC File Offset: 0x000551DC
		[CallerCount(0)]
		public unsafe virtual void OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x00057020 File Offset: 0x00055220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736883, XrefRangeEnd = 736896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDrawGizmos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_OnDrawGizmos_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x00057064 File Offset: 0x00055264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736896, XrefRangeEnd = 736901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x000570A8 File Offset: 0x000552A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736901, XrefRangeEnd = 736916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UniversalAdditionalCameraData()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x000570F4 File Offset: 0x000552F4
		// Note: this type is marked as 'beforefieldinit'.
		static UniversalAdditionalCameraData()
		{
			Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "UniversalAdditionalCameraData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr);
			UniversalAdditionalCameraData.NativeFieldInfoPtr_k_GizmoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "k_GizmoPath");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_k_BaseCameraGizmoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "k_BaseCameraGizmoPath");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_k_OverlayCameraGizmoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "k_OverlayCameraGizmoPath");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_k_PostProcessingGizmoPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "k_PostProcessingGizmoPath");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderShadows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RenderShadows");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTextureOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RequiresDepthTextureOption");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresOpaqueTextureOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RequiresOpaqueTextureOption");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_CameraType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_CameraType");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_Cameras");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RendererIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RendererIndex");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeLayerMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_VolumeLayerMask");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_VolumeTrigger");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeFrameworkUpdateModeOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_VolumeFrameworkUpdateModeOption");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderPostProcessing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RenderPostProcessing");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Antialiasing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_Antialiasing");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AntialiasingQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_AntialiasingQuality");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_StopNaN = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_StopNaN");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Dithering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_Dithering");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_ClearDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_ClearDepth");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AllowXRRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_AllowXRRendering");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_Camera");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RequiresDepthTexture");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresColorTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_RequiresColorTexture");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_Version");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_MotionVectorsPersistentData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_MotionVectorsPersistentData");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_s_DefaultAdditionalCameraData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "s_DefaultAdditionalCameraData");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_s_CachedVolumeStacks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "s_CachedVolumeStacks");
			UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "m_VolumeStack");
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_version_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665090);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_defaultAdditionalCameraData_Internal_Static_get_UniversalAdditionalCameraData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665091);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_camera_Internal_get_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665092);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderShadows_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665093);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderShadows_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665094);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresDepthOption_Public_get_CameraOverrideOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665095);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresDepthOption_Public_set_Void_CameraOverrideOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665096);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresColorOption_Public_get_CameraOverrideOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665097);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresColorOption_Public_set_Void_CameraOverrideOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665098);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderType_Public_get_CameraRenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665099);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderType_Public_set_Void_CameraRenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665100);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_cameraStack_Public_get_List_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665101);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_UpdateCameraStack_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665102);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_clearDepth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665103);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresDepthTexture_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665104);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresDepthTexture_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665105);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresColorTexture_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665106);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_requiresColorTexture_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665107);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665108);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_SetRenderer_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665109);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeLayerMask_Public_get_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665110);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeLayerMask_Public_set_Void_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665111);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeTrigger_Public_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665112);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeTrigger_Public_set_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665113);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Internal_get_VolumeFrameworkUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665114);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeFrameworkUpdateMode_Internal_set_Void_VolumeFrameworkUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665115);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_requiresVolumeFrameworkUpdate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665116);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_volumeStack_Public_get_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665117);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_volumeStack_Public_set_Void_VolumeStack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665118);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_GetOrCreateVolumeStack_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665119);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_renderPostProcessing_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665120);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_renderPostProcessing_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665121);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_antialiasing_Public_get_AntialiasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665122);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_antialiasing_Public_set_Void_AntialiasingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665123);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_antialiasingQuality_Public_get_AntialiasingQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665124);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_antialiasingQuality_Public_set_Void_AntialiasingQuality_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665125);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_motionVectorsPersistentData_Internal_get_MotionVectorsPersistentData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665126);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_stopNaN_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665127);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_stopNaN_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665128);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_dithering_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665129);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_dithering_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665130);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_get_allowXRRendering_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665131);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_set_allowXRRendering_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665132);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665133);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665134);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_OnDrawGizmos_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665135);
			UniversalAdditionalCameraData.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665136);
			UniversalAdditionalCameraData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, 100665137);
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00002FC4 File Offset: 0x000011C4
		public UniversalAdditionalCameraData(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x00057714 File Offset: 0x00055914
		// (set) Token: 0x0600134B RID: 4939 RVA: 0x00057734 File Offset: 0x00055934
		public unsafe static string k_GizmoPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_GizmoPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_GizmoPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x0005774C File Offset: 0x0005594C
		// (set) Token: 0x0600134D RID: 4941 RVA: 0x0005776C File Offset: 0x0005596C
		public unsafe static string k_BaseCameraGizmoPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_BaseCameraGizmoPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_BaseCameraGizmoPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x00057784 File Offset: 0x00055984
		// (set) Token: 0x0600134F RID: 4943 RVA: 0x000577A4 File Offset: 0x000559A4
		public unsafe static string k_OverlayCameraGizmoPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_OverlayCameraGizmoPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_OverlayCameraGizmoPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x000577BC File Offset: 0x000559BC
		// (set) Token: 0x06001351 RID: 4945 RVA: 0x000577DC File Offset: 0x000559DC
		public unsafe static string k_PostProcessingGizmoPath
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_PostProcessingGizmoPath, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_k_PostProcessingGizmoPath, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x000577F4 File Offset: 0x000559F4
		// (set) Token: 0x06001353 RID: 4947 RVA: 0x0005781C File Offset: 0x00055A1C
		public unsafe bool m_RenderShadows
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderShadows);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderShadows)) = value;
			}
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x00057840 File Offset: 0x00055A40
		// (set) Token: 0x06001355 RID: 4949 RVA: 0x00057868 File Offset: 0x00055A68
		public unsafe CameraOverrideOption m_RequiresDepthTextureOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTextureOption);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTextureOption)) = value;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001356 RID: 4950 RVA: 0x0005788C File Offset: 0x00055A8C
		// (set) Token: 0x06001357 RID: 4951 RVA: 0x000578B4 File Offset: 0x00055AB4
		public unsafe CameraOverrideOption m_RequiresOpaqueTextureOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresOpaqueTextureOption);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresOpaqueTextureOption)) = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06001358 RID: 4952 RVA: 0x000578D8 File Offset: 0x00055AD8
		// (set) Token: 0x06001359 RID: 4953 RVA: 0x00057900 File Offset: 0x00055B00
		public unsafe CameraRenderType m_CameraType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_CameraType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_CameraType)) = value;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x00057924 File Offset: 0x00055B24
		// (set) Token: 0x0600135B RID: 4955 RVA: 0x00057958 File Offset: 0x00055B58
		public unsafe List<Camera> m_Cameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Cameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Cameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600135C RID: 4956 RVA: 0x00057980 File Offset: 0x00055B80
		// (set) Token: 0x0600135D RID: 4957 RVA: 0x000579A8 File Offset: 0x00055BA8
		public unsafe int m_RendererIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RendererIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RendererIndex)) = value;
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600135E RID: 4958 RVA: 0x000579CC File Offset: 0x00055BCC
		// (set) Token: 0x0600135F RID: 4959 RVA: 0x000579F4 File Offset: 0x00055BF4
		public unsafe LayerMask m_VolumeLayerMask
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeLayerMask);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeLayerMask)) = value;
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x00057A18 File Offset: 0x00055C18
		// (set) Token: 0x06001361 RID: 4961 RVA: 0x00057A4C File Offset: 0x00055C4C
		public unsafe Transform m_VolumeTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeTrigger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeTrigger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x00057A74 File Offset: 0x00055C74
		// (set) Token: 0x06001363 RID: 4963 RVA: 0x00057A9C File Offset: 0x00055C9C
		public unsafe VolumeFrameworkUpdateMode m_VolumeFrameworkUpdateModeOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeFrameworkUpdateModeOption);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeFrameworkUpdateModeOption)) = value;
			}
		}

		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x00057AC0 File Offset: 0x00055CC0
		// (set) Token: 0x06001365 RID: 4965 RVA: 0x00057AE8 File Offset: 0x00055CE8
		public unsafe bool m_RenderPostProcessing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderPostProcessing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RenderPostProcessing)) = value;
			}
		}

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x00057B0C File Offset: 0x00055D0C
		// (set) Token: 0x06001367 RID: 4967 RVA: 0x00057B34 File Offset: 0x00055D34
		public unsafe AntialiasingMode m_Antialiasing
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Antialiasing);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Antialiasing)) = value;
			}
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x00057B58 File Offset: 0x00055D58
		// (set) Token: 0x06001369 RID: 4969 RVA: 0x00057B80 File Offset: 0x00055D80
		public unsafe AntialiasingQuality m_AntialiasingQuality
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AntialiasingQuality);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AntialiasingQuality)) = value;
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x00057BA4 File Offset: 0x00055DA4
		// (set) Token: 0x0600136B RID: 4971 RVA: 0x00057BCC File Offset: 0x00055DCC
		public unsafe bool m_StopNaN
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_StopNaN);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_StopNaN)) = value;
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x00057BF0 File Offset: 0x00055DF0
		// (set) Token: 0x0600136D RID: 4973 RVA: 0x00057C18 File Offset: 0x00055E18
		public unsafe bool m_Dithering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Dithering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Dithering)) = value;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x00057C3C File Offset: 0x00055E3C
		// (set) Token: 0x0600136F RID: 4975 RVA: 0x00057C64 File Offset: 0x00055E64
		public unsafe bool m_ClearDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_ClearDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_ClearDepth)) = value;
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06001370 RID: 4976 RVA: 0x00057C88 File Offset: 0x00055E88
		// (set) Token: 0x06001371 RID: 4977 RVA: 0x00057CB0 File Offset: 0x00055EB0
		public unsafe bool m_AllowXRRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AllowXRRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_AllowXRRendering)) = value;
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06001372 RID: 4978 RVA: 0x00057CD4 File Offset: 0x00055ED4
		// (set) Token: 0x06001373 RID: 4979 RVA: 0x00057D08 File Offset: 0x00055F08
		public unsafe Camera m_Camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x00057D30 File Offset: 0x00055F30
		// (set) Token: 0x06001375 RID: 4981 RVA: 0x00057D58 File Offset: 0x00055F58
		public unsafe bool m_RequiresDepthTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresDepthTexture)) = value;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001376 RID: 4982 RVA: 0x00057D7C File Offset: 0x00055F7C
		// (set) Token: 0x06001377 RID: 4983 RVA: 0x00057DA4 File Offset: 0x00055FA4
		public unsafe bool m_RequiresColorTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresColorTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_RequiresColorTexture)) = value;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001378 RID: 4984 RVA: 0x00057DC8 File Offset: 0x00055FC8
		// (set) Token: 0x06001379 RID: 4985 RVA: 0x00057DF0 File Offset: 0x00055FF0
		public unsafe float m_Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Version);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_Version)) = value;
			}
		}

		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x0600137A RID: 4986 RVA: 0x00057E14 File Offset: 0x00056014
		// (set) Token: 0x0600137B RID: 4987 RVA: 0x00057E48 File Offset: 0x00056048
		public unsafe MotionVectorsPersistentData m_MotionVectorsPersistentData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_MotionVectorsPersistentData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MotionVectorsPersistentData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_MotionVectorsPersistentData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x0600137C RID: 4988 RVA: 0x00057E70 File Offset: 0x00056070
		// (set) Token: 0x0600137D RID: 4989 RVA: 0x00057E9B File Offset: 0x0005609B
		public unsafe static UniversalAdditionalCameraData s_DefaultAdditionalCameraData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_s_DefaultAdditionalCameraData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalAdditionalCameraData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_s_DefaultAdditionalCameraData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x00057EB0 File Offset: 0x000560B0
		// (set) Token: 0x0600137F RID: 4991 RVA: 0x00057EDB File Offset: 0x000560DB
		public unsafe static List<VolumeStack> s_CachedVolumeStacks
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_s_CachedVolumeStacks, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VolumeStack>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.NativeFieldInfoPtr_s_CachedVolumeStacks, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x00057EF0 File Offset: 0x000560F0
		// (set) Token: 0x06001381 RID: 4993 RVA: 0x00057F24 File Offset: 0x00056124
		public unsafe VolumeStack m_VolumeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VolumeStack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UniversalAdditionalCameraData.NativeFieldInfoPtr_m_VolumeStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeFieldInfoPtr_k_GizmoPath;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeFieldInfoPtr_k_BaseCameraGizmoPath;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeFieldInfoPtr_k_OverlayCameraGizmoPath;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeFieldInfoPtr_k_PostProcessingGizmoPath;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderShadows;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeFieldInfoPtr_m_RequiresDepthTextureOption;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeFieldInfoPtr_m_RequiresOpaqueTextureOption;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraType;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeFieldInfoPtr_m_Cameras;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeFieldInfoPtr_m_RendererIndex;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeFieldInfoPtr_m_VolumeLayerMask;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeFieldInfoPtr_m_VolumeTrigger;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeFieldInfoPtr_m_VolumeFrameworkUpdateModeOption;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderPostProcessing;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeFieldInfoPtr_m_Antialiasing;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeFieldInfoPtr_m_AntialiasingQuality;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeFieldInfoPtr_m_StopNaN;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeFieldInfoPtr_m_Dithering;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeFieldInfoPtr_m_ClearDepth;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeFieldInfoPtr_m_AllowXRRendering;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeFieldInfoPtr_m_Camera;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeFieldInfoPtr_m_RequiresDepthTexture;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeFieldInfoPtr_m_RequiresColorTexture;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeFieldInfoPtr_m_Version;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeFieldInfoPtr_m_MotionVectorsPersistentData;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultAdditionalCameraData;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeFieldInfoPtr_s_CachedVolumeStacks;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeFieldInfoPtr_m_VolumeStack;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Public_get_Single_0;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeMethodInfoPtr_get_defaultAdditionalCameraData_Internal_Static_get_UniversalAdditionalCameraData_0;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeMethodInfoPtr_get_camera_Internal_get_Camera_0;

		// Token: 0x04000DE6 RID: 3558
		private static readonly IntPtr NativeMethodInfoPtr_get_renderShadows_Public_get_Boolean_0;

		// Token: 0x04000DE7 RID: 3559
		private static readonly IntPtr NativeMethodInfoPtr_set_renderShadows_Public_set_Void_Boolean_0;

		// Token: 0x04000DE8 RID: 3560
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresDepthOption_Public_get_CameraOverrideOption_0;

		// Token: 0x04000DE9 RID: 3561
		private static readonly IntPtr NativeMethodInfoPtr_set_requiresDepthOption_Public_set_Void_CameraOverrideOption_0;

		// Token: 0x04000DEA RID: 3562
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresColorOption_Public_get_CameraOverrideOption_0;

		// Token: 0x04000DEB RID: 3563
		private static readonly IntPtr NativeMethodInfoPtr_set_requiresColorOption_Public_set_Void_CameraOverrideOption_0;

		// Token: 0x04000DEC RID: 3564
		private static readonly IntPtr NativeMethodInfoPtr_get_renderType_Public_get_CameraRenderType_0;

		// Token: 0x04000DED RID: 3565
		private static readonly IntPtr NativeMethodInfoPtr_set_renderType_Public_set_Void_CameraRenderType_0;

		// Token: 0x04000DEE RID: 3566
		private static readonly IntPtr NativeMethodInfoPtr_get_cameraStack_Public_get_List_1_Camera_0;

		// Token: 0x04000DEF RID: 3567
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCameraStack_Internal_Void_0;

		// Token: 0x04000DF0 RID: 3568
		private static readonly IntPtr NativeMethodInfoPtr_get_clearDepth_Public_get_Boolean_0;

		// Token: 0x04000DF1 RID: 3569
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresDepthTexture_Public_get_Boolean_0;

		// Token: 0x04000DF2 RID: 3570
		private static readonly IntPtr NativeMethodInfoPtr_set_requiresDepthTexture_Public_set_Void_Boolean_0;

		// Token: 0x04000DF3 RID: 3571
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresColorTexture_Public_get_Boolean_0;

		// Token: 0x04000DF4 RID: 3572
		private static readonly IntPtr NativeMethodInfoPtr_set_requiresColorTexture_Public_set_Void_Boolean_0;

		// Token: 0x04000DF5 RID: 3573
		private static readonly IntPtr NativeMethodInfoPtr_get_scriptableRenderer_Public_get_ScriptableRenderer_0;

		// Token: 0x04000DF6 RID: 3574
		private static readonly IntPtr NativeMethodInfoPtr_SetRenderer_Public_Void_Int32_0;

		// Token: 0x04000DF7 RID: 3575
		private static readonly IntPtr NativeMethodInfoPtr_get_volumeLayerMask_Public_get_LayerMask_0;

		// Token: 0x04000DF8 RID: 3576
		private static readonly IntPtr NativeMethodInfoPtr_set_volumeLayerMask_Public_set_Void_LayerMask_0;

		// Token: 0x04000DF9 RID: 3577
		private static readonly IntPtr NativeMethodInfoPtr_get_volumeTrigger_Public_get_Transform_0;

		// Token: 0x04000DFA RID: 3578
		private static readonly IntPtr NativeMethodInfoPtr_set_volumeTrigger_Public_set_Void_Transform_0;

		// Token: 0x04000DFB RID: 3579
		private static readonly IntPtr NativeMethodInfoPtr_get_volumeFrameworkUpdateMode_Internal_get_VolumeFrameworkUpdateMode_0;

		// Token: 0x04000DFC RID: 3580
		private static readonly IntPtr NativeMethodInfoPtr_set_volumeFrameworkUpdateMode_Internal_set_Void_VolumeFrameworkUpdateMode_0;

		// Token: 0x04000DFD RID: 3581
		private static readonly IntPtr NativeMethodInfoPtr_get_requiresVolumeFrameworkUpdate_Public_get_Boolean_0;

		// Token: 0x04000DFE RID: 3582
		private static readonly IntPtr NativeMethodInfoPtr_get_volumeStack_Public_get_VolumeStack_0;

		// Token: 0x04000DFF RID: 3583
		private static readonly IntPtr NativeMethodInfoPtr_set_volumeStack_Public_set_Void_VolumeStack_0;

		// Token: 0x04000E00 RID: 3584
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateVolumeStack_Internal_Void_0;

		// Token: 0x04000E01 RID: 3585
		private static readonly IntPtr NativeMethodInfoPtr_get_renderPostProcessing_Public_get_Boolean_0;

		// Token: 0x04000E02 RID: 3586
		private static readonly IntPtr NativeMethodInfoPtr_set_renderPostProcessing_Public_set_Void_Boolean_0;

		// Token: 0x04000E03 RID: 3587
		private static readonly IntPtr NativeMethodInfoPtr_get_antialiasing_Public_get_AntialiasingMode_0;

		// Token: 0x04000E04 RID: 3588
		private static readonly IntPtr NativeMethodInfoPtr_set_antialiasing_Public_set_Void_AntialiasingMode_0;

		// Token: 0x04000E05 RID: 3589
		private static readonly IntPtr NativeMethodInfoPtr_get_antialiasingQuality_Public_get_AntialiasingQuality_0;

		// Token: 0x04000E06 RID: 3590
		private static readonly IntPtr NativeMethodInfoPtr_set_antialiasingQuality_Public_set_Void_AntialiasingQuality_0;

		// Token: 0x04000E07 RID: 3591
		private static readonly IntPtr NativeMethodInfoPtr_get_motionVectorsPersistentData_Internal_get_MotionVectorsPersistentData_0;

		// Token: 0x04000E08 RID: 3592
		private static readonly IntPtr NativeMethodInfoPtr_get_stopNaN_Public_get_Boolean_0;

		// Token: 0x04000E09 RID: 3593
		private static readonly IntPtr NativeMethodInfoPtr_set_stopNaN_Public_set_Void_Boolean_0;

		// Token: 0x04000E0A RID: 3594
		private static readonly IntPtr NativeMethodInfoPtr_get_dithering_Public_get_Boolean_0;

		// Token: 0x04000E0B RID: 3595
		private static readonly IntPtr NativeMethodInfoPtr_set_dithering_Public_set_Void_Boolean_0;

		// Token: 0x04000E0C RID: 3596
		private static readonly IntPtr NativeMethodInfoPtr_get_allowXRRendering_Public_get_Boolean_0;

		// Token: 0x04000E0D RID: 3597
		private static readonly IntPtr NativeMethodInfoPtr_set_allowXRRendering_Public_set_Void_Boolean_0;

		// Token: 0x04000E0E RID: 3598
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeSerialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000E0F RID: 3599
		private static readonly IntPtr NativeMethodInfoPtr_OnAfterDeserialize_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000E10 RID: 3600
		private static readonly IntPtr NativeMethodInfoPtr_OnDrawGizmos_Public_Void_0;

		// Token: 0x04000E11 RID: 3601
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000E12 RID: 3602
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200015C RID: 348
		[ObfuscatedName("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique : Object
		{
			// Token: 0x06001382 RID: 4994 RVA: 0x00057F4C File Offset: 0x0005614C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001383 RID: 4995 RVA: 0x00057F98 File Offset: 0x00056198
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 736617, XrefRangeEnd = 736621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UpdateCameraStack_b__46_0(Camera cam)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(cam);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeMethodInfoPtr__UpdateCameraStack_b__46_0_Internal_Boolean_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001384 RID: 4996 RVA: 0x00058000 File Offset: 0x00056200
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique()
			{
				Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UniversalAdditionalCameraData>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr);
				UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr, "<>9");
				UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9__46_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr, "<>9__46_0");
				UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr, 100665139);
				UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeMethodInfoPtr__UpdateCameraStack_b__46_0_Internal_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>.NativeClassPtr, 100665140);
			}

			// Token: 0x06001385 RID: 4997 RVA: 0x00003CC3 File Offset: 0x00001EC3
			public ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006C0 RID: 1728
			// (get) Token: 0x06001386 RID: 4998 RVA: 0x0005807C File Offset: 0x0005627C
			// (set) Token: 0x06001387 RID: 4999 RVA: 0x000580A7 File Offset: 0x000562A7
			public unsafe static UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006C1 RID: 1729
			// (get) Token: 0x06001388 RID: 5000 RVA: 0x000580BC File Offset: 0x000562BC
			// (set) Token: 0x06001389 RID: 5001 RVA: 0x000580E7 File Offset: 0x000562E7
			public unsafe static Predicate<Camera> __9__46_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9__46_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<Camera>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UniversalAdditionalCameraData.ObjectCompilerGeneratedNPrivateSealedObPr1CaUnique.NativeFieldInfoPtr___9__46_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E13 RID: 3603
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000E14 RID: 3604
			private static readonly IntPtr NativeFieldInfoPtr___9__46_0;

			// Token: 0x04000E15 RID: 3605
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000E16 RID: 3606
			private static readonly IntPtr NativeMethodInfoPtr__UpdateCameraStack_b__46_0_Internal_Boolean_Camera_0;
		}
	}
}
