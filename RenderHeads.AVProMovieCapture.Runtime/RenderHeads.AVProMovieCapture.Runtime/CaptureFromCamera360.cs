using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200000F RID: 15
	public class CaptureFromCamera360 : CaptureBase
	{
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00007628 File Offset: 0x00005828
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007680 File Offset: 0x00005880
		public unsafe CameraSelector CameraSelector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CameraSelector>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000076DC File Offset: 0x000058DC
		// (set) Token: 0x0600012F RID: 303 RVA: 0x0000772C File Offset: 0x0000592C
		public unsafe CaptureBase.CubemapResolution CubemapFaceResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_CubemapFaceResolution_Public_get_CubemapResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_CubemapFaceResolution_Public_set_Void_CubemapResolution_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00007780 File Offset: 0x00005980
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000077D0 File Offset: 0x000059D0
		public unsafe CaptureBase.CubemapDepth CubemapDepthResolution
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_CubemapDepthResolution_Public_get_CubemapDepth_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_CubemapDepthResolution_Public_set_Void_CubemapDepth_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00007824 File Offset: 0x00005A24
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00007874 File Offset: 0x00005A74
		public unsafe bool SupportGUI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_SupportGUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_SupportGUI_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000078C8 File Offset: 0x00005AC8
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00007918 File Offset: 0x00005B18
		public unsafe bool SupportCameraRotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_SupportCameraRotation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_SupportCameraRotation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000796C File Offset: 0x00005B6C
		// (set) Token: 0x06000137 RID: 311 RVA: 0x000079BC File Offset: 0x00005BBC
		public unsafe bool OnlyLeftRightRotation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_OnlyLeftRightRotation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_OnlyLeftRightRotation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00007A10 File Offset: 0x00005C10
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00007A60 File Offset: 0x00005C60
		public unsafe bool Render180Degrees
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_Render180Degrees_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_Render180Degrees_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00007AB4 File Offset: 0x00005CB4
		// (set) Token: 0x0600013B RID: 315 RVA: 0x00007B04 File Offset: 0x00005D04
		public unsafe StereoPacking StereoRendering
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_StereoRendering_Public_get_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_StereoRendering_Public_set_Void_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00007B58 File Offset: 0x00005D58
		// (set) Token: 0x0600013D RID: 317 RVA: 0x00007BA8 File Offset: 0x00005DA8
		public unsafe float prop_Single_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_get_IPD_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_set_IPD_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00007BFC File Offset: 0x00005DFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048725, XrefRangeEnd = 1048735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromCamera360()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00007C48 File Offset: 0x00005E48
		[CallerCount(0)]
		public unsafe CaptureFromCamera360.CubemapRenderMethod GetCubemapRenderingMethod()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_GetCubemapRenderingMethod_Private_CubemapRenderMethod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00007C98 File Offset: 0x00005E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048735, XrefRangeEnd = 1048736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCamera(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00007CF4 File Offset: 0x00005EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048736, XrefRangeEnd = 1048754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00007D44 File Offset: 0x00005F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048754, XrefRangeEnd = 1048759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00007D9C File Offset: 0x00005F9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048804, RefRangeEnd = 1048805, XrefRangeStart = 1048759, XrefRangeEnd = 1048804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Capture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_Capture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00007DE0 File Offset: 0x00005FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048805, XrefRangeEnd = 1048823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearCubemap(RenderTexture texture, Color color)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref color;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_ClearCubemap_Private_Static_Void_RenderTexture_Color_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00007E40 File Offset: 0x00006040
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1048876, RefRangeEnd = 1048880, XrefRangeStart = 1048823, XrefRangeEnd = 1048876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderCubemapToEquiRect(RenderTexture cubemap, RenderTexture target, bool supportRotation, Quaternion rotation, bool isEyeLeft)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cubemap);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportRotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isEyeLeft;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_RenderCubemapToEquiRect_Private_Void_RenderTexture_RenderTexture_Boolean_Quaternion_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00007EEC File Offset: 0x000060EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1048925, RefRangeEnd = 1048928, XrefRangeStart = 1048880, XrefRangeEnd = 1048925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_UpdateTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00007F30 File Offset: 0x00006130
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1049076, RefRangeEnd = 1049079, XrefRangeStart = 1048928, XrefRangeEnd = 1049076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderCameraToCubemap(Camera camera, RenderTexture cubemapTarget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cubemapTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_RenderCameraToCubemap_Private_Void_Camera_RenderTexture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00007FA4 File Offset: 0x000061A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049079, XrefRangeEnd = 1049088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AccumulateMotionBlur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00007FE8 File Offset: 0x000061E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049088, XrefRangeEnd = 1049128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008044 File Offset: 0x00006244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049128, XrefRangeEnd = 1049129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Texture GetPreviewTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000080A8 File Offset: 0x000062A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049129, XrefRangeEnd = 1049171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360.NativeMethodInfoPtr_Start_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x000080F8 File Offset: 0x000062F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049171, XrefRangeEnd = 1049210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00008148 File Offset: 0x00006348
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromCamera360()
		{
			Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromCamera360");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr);
			CaptureFromCamera360.NativeFieldInfoPtr__cameraSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_cameraSelector");
			CaptureFromCamera360.NativeFieldInfoPtr__camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_camera");
			CaptureFromCamera360.NativeFieldInfoPtr__cubemapResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_cubemapResolution");
			CaptureFromCamera360.NativeFieldInfoPtr__cubemapDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_cubemapDepth");
			CaptureFromCamera360.NativeFieldInfoPtr__supportGUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_supportGUI");
			CaptureFromCamera360.NativeFieldInfoPtr__supportCameraRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_supportCameraRotation");
			CaptureFromCamera360.NativeFieldInfoPtr__onlyLeftRightRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_onlyLeftRightRotation");
			CaptureFromCamera360.NativeFieldInfoPtr__render180Degrees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_render180Degrees");
			CaptureFromCamera360.NativeFieldInfoPtr__stereoRendering = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_stereoRendering");
			CaptureFromCamera360.NativeFieldInfoPtr__ipd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_ipd");
			CaptureFromCamera360.NativeFieldInfoPtr__blendOverlapPercent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_blendOverlapPercent");
			CaptureFromCamera360.NativeFieldInfoPtr__faceTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_faceTarget");
			CaptureFromCamera360.NativeFieldInfoPtr__faceTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_faceTargets");
			CaptureFromCamera360.NativeFieldInfoPtr__blitMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_blitMaterial");
			CaptureFromCamera360.NativeFieldInfoPtr__cubemapToEquirectangularMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_cubemapToEquirectangularMaterial");
			CaptureFromCamera360.NativeFieldInfoPtr__cubeTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_cubeTarget");
			CaptureFromCamera360.NativeFieldInfoPtr__finalTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_finalTarget");
			CaptureFromCamera360.NativeFieldInfoPtr__targetNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_targetNativePointer");
			CaptureFromCamera360.NativeFieldInfoPtr__propFlipX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "_propFlipX");
			CaptureFromCamera360.NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663432);
			CaptureFromCamera360.NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663433);
			CaptureFromCamera360.NativeMethodInfoPtr_get_CubemapFaceResolution_Public_get_CubemapResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663434);
			CaptureFromCamera360.NativeMethodInfoPtr_set_CubemapFaceResolution_Public_set_Void_CubemapResolution_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663435);
			CaptureFromCamera360.NativeMethodInfoPtr_get_CubemapDepthResolution_Public_get_CubemapDepth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663436);
			CaptureFromCamera360.NativeMethodInfoPtr_set_CubemapDepthResolution_Public_set_Void_CubemapDepth_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663437);
			CaptureFromCamera360.NativeMethodInfoPtr_get_SupportGUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663438);
			CaptureFromCamera360.NativeMethodInfoPtr_set_SupportGUI_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663439);
			CaptureFromCamera360.NativeMethodInfoPtr_get_SupportCameraRotation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663440);
			CaptureFromCamera360.NativeMethodInfoPtr_set_SupportCameraRotation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663441);
			CaptureFromCamera360.NativeMethodInfoPtr_get_OnlyLeftRightRotation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663442);
			CaptureFromCamera360.NativeMethodInfoPtr_set_OnlyLeftRightRotation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663443);
			CaptureFromCamera360.NativeMethodInfoPtr_get_Render180Degrees_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663444);
			CaptureFromCamera360.NativeMethodInfoPtr_set_Render180Degrees_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663445);
			CaptureFromCamera360.NativeMethodInfoPtr_get_StereoRendering_Public_get_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663446);
			CaptureFromCamera360.NativeMethodInfoPtr_set_StereoRendering_Public_set_Void_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663447);
			CaptureFromCamera360.NativeMethodInfoPtr_get_IPD_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663448);
			CaptureFromCamera360.NativeMethodInfoPtr_set_IPD_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663449);
			CaptureFromCamera360.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663450);
			CaptureFromCamera360.NativeMethodInfoPtr_GetCubemapRenderingMethod_Private_CubemapRenderMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663451);
			CaptureFromCamera360.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663452);
			CaptureFromCamera360.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663453);
			CaptureFromCamera360.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663454);
			CaptureFromCamera360.NativeMethodInfoPtr_Capture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663455);
			CaptureFromCamera360.NativeMethodInfoPtr_ClearCubemap_Private_Static_Void_RenderTexture_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663456);
			CaptureFromCamera360.NativeMethodInfoPtr_RenderCubemapToEquiRect_Private_Void_RenderTexture_RenderTexture_Boolean_Quaternion_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663457);
			CaptureFromCamera360.NativeMethodInfoPtr_UpdateTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663458);
			CaptureFromCamera360.NativeMethodInfoPtr_RenderCameraToCubemap_Private_Void_Camera_RenderTexture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663459);
			CaptureFromCamera360.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663460);
			CaptureFromCamera360.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663461);
			CaptureFromCamera360.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663462);
			CaptureFromCamera360.NativeMethodInfoPtr_Start_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663463);
			CaptureFromCamera360.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, 100663464);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00006B04 File Offset: 0x00004D04
		public CaptureFromCamera360(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600014F RID: 335 RVA: 0x00008588 File Offset: 0x00006788
		// (set) Token: 0x06000150 RID: 336 RVA: 0x000085BC File Offset: 0x000067BC
		public unsafe CameraSelector _cameraSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cameraSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cameraSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000085E4 File Offset: 0x000067E4
		// (set) Token: 0x06000152 RID: 338 RVA: 0x00008618 File Offset: 0x00006818
		public unsafe Camera _camera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__camera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__camera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00008640 File Offset: 0x00006840
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00008668 File Offset: 0x00006868
		public unsafe CaptureBase.CubemapResolution _cubemapResolution
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapResolution);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapResolution)) = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000868C File Offset: 0x0000688C
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000086B4 File Offset: 0x000068B4
		public unsafe CaptureBase.CubemapDepth _cubemapDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapDepth)) = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000157 RID: 343 RVA: 0x000086D8 File Offset: 0x000068D8
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00008700 File Offset: 0x00006900
		public unsafe bool _supportGUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__supportGUI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__supportGUI)) = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000159 RID: 345 RVA: 0x00008724 File Offset: 0x00006924
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000874C File Offset: 0x0000694C
		public unsafe bool _supportCameraRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__supportCameraRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__supportCameraRotation)) = value;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00008770 File Offset: 0x00006970
		// (set) Token: 0x0600015C RID: 348 RVA: 0x00008798 File Offset: 0x00006998
		public unsafe bool _onlyLeftRightRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__onlyLeftRightRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__onlyLeftRightRotation)) = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x0600015D RID: 349 RVA: 0x000087BC File Offset: 0x000069BC
		// (set) Token: 0x0600015E RID: 350 RVA: 0x000087E4 File Offset: 0x000069E4
		public unsafe bool _render180Degrees
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__render180Degrees);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__render180Degrees)) = value;
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00008808 File Offset: 0x00006A08
		// (set) Token: 0x06000160 RID: 352 RVA: 0x00008830 File Offset: 0x00006A30
		public unsafe StereoPacking _stereoRendering
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__stereoRendering);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__stereoRendering)) = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00008854 File Offset: 0x00006A54
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000887C File Offset: 0x00006A7C
		public unsafe float _ipd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__ipd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__ipd)) = value;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000088A0 File Offset: 0x00006AA0
		// (set) Token: 0x06000164 RID: 356 RVA: 0x000088C8 File Offset: 0x00006AC8
		public unsafe float _blendOverlapPercent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__blendOverlapPercent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__blendOverlapPercent)) = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000088EC File Offset: 0x00006AEC
		// (set) Token: 0x06000166 RID: 358 RVA: 0x00008920 File Offset: 0x00006B20
		public unsafe RenderTexture _faceTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__faceTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__faceTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00008948 File Offset: 0x00006B48
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000897C File Offset: 0x00006B7C
		public unsafe Il2CppReferenceArray<RenderTexture> _faceTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__faceTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RenderTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__faceTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000169 RID: 361 RVA: 0x000089A4 File Offset: 0x00006BA4
		// (set) Token: 0x0600016A RID: 362 RVA: 0x000089D8 File Offset: 0x00006BD8
		public unsafe Material _blitMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__blitMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__blitMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00008A00 File Offset: 0x00006C00
		// (set) Token: 0x0600016C RID: 364 RVA: 0x00008A34 File Offset: 0x00006C34
		public unsafe Material _cubemapToEquirectangularMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapToEquirectangularMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubemapToEquirectangularMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00008A5C File Offset: 0x00006C5C
		// (set) Token: 0x0600016E RID: 366 RVA: 0x00008A90 File Offset: 0x00006C90
		public unsafe RenderTexture _cubeTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubeTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__cubeTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00008AB8 File Offset: 0x00006CB8
		// (set) Token: 0x06000170 RID: 368 RVA: 0x00008AEC File Offset: 0x00006CEC
		public unsafe RenderTexture _finalTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__finalTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__finalTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00008B14 File Offset: 0x00006D14
		// (set) Token: 0x06000172 RID: 370 RVA: 0x00008B3C File Offset: 0x00006D3C
		public unsafe IntPtr _targetNativePointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__targetNativePointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__targetNativePointer)) = value;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00008B60 File Offset: 0x00006D60
		// (set) Token: 0x06000174 RID: 372 RVA: 0x00008B88 File Offset: 0x00006D88
		public unsafe int _propFlipX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__propFlipX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360.NativeFieldInfoPtr__propFlipX)) = value;
			}
		}

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeFieldInfoPtr__cameraSelector;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr__camera;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr__cubemapResolution;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr__cubemapDepth;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr__supportGUI;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr__supportCameraRotation;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeFieldInfoPtr__onlyLeftRightRotation;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeFieldInfoPtr__render180Degrees;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeFieldInfoPtr__stereoRendering;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeFieldInfoPtr__ipd;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeFieldInfoPtr__blendOverlapPercent;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeFieldInfoPtr__faceTarget;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeFieldInfoPtr__faceTargets;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeFieldInfoPtr__blitMaterial;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeFieldInfoPtr__cubemapToEquirectangularMaterial;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeFieldInfoPtr__cubeTarget;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr__finalTarget;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr__targetNativePointer;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr__propFlipX;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_get_CubemapFaceResolution_Public_get_CubemapResolution_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_set_CubemapFaceResolution_Public_set_Void_CubemapResolution_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_get_CubemapDepthResolution_Public_get_CubemapDepth_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_set_CubemapDepthResolution_Public_set_Void_CubemapDepth_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportGUI_Public_get_Boolean_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_set_SupportGUI_Public_set_Void_Boolean_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_get_SupportCameraRotation_Public_get_Boolean_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_set_SupportCameraRotation_Public_set_Void_Boolean_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_get_OnlyLeftRightRotation_Public_get_Boolean_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_set_OnlyLeftRightRotation_Public_set_Void_Boolean_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_get_Render180Degrees_Public_get_Boolean_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_set_Render180Degrees_Public_set_Void_Boolean_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_get_StereoRendering_Public_get_StereoPacking_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_set_StereoRendering_Public_set_Void_StereoPacking_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_get_IPD_Public_get_Single_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_set_IPD_Public_set_Void_Single_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_GetCubemapRenderingMethod_Private_CubemapRenderMethod_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Private_Void_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_ClearCubemap_Private_Static_Void_RenderTexture_Color_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_RenderCubemapToEquiRect_Private_Void_RenderTexture_RenderTexture_Boolean_Quaternion_Boolean_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Private_Void_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_RenderCameraToCubemap_Private_Void_Camera_RenderTexture_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Void_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x02000010 RID: 16
		public enum CubemapRenderMethod
		{
			// Token: 0x0400010F RID: 271
			Manual,
			// Token: 0x04000110 RID: 272
			Unity,
			// Token: 0x04000111 RID: 273
			Unity2018
		}

		// Token: 0x02000011 RID: 17
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromCamera360/<FinalRenderCapture>d__51")]
		public sealed class _FinalRenderCapture_d__51 : global::Il2CppSystem.Object
		{
			// Token: 0x06000175 RID: 373 RVA: 0x00008BAC File Offset: 0x00006DAC
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__51(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000176 RID: 374 RVA: 0x00008C0C File Offset: 0x00006E0C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000177 RID: 375 RVA: 0x00008C50 File Offset: 0x00006E50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048718, XrefRangeEnd = 1048719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000081 RID: 129
			// (get) Token: 0x06000178 RID: 376 RVA: 0x00008CA0 File Offset: 0x00006EA0
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000179 RID: 377 RVA: 0x00008CF8 File Offset: 0x00006EF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048719, XrefRangeEnd = 1048725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000082 RID: 130
			// (get) Token: 0x0600017A RID: 378 RVA: 0x00008D3C File Offset: 0x00006F3C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600017B RID: 379 RVA: 0x00008D94 File Offset: 0x00006F94
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__51()
			{
				Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromCamera360>.NativeClassPtr, "<FinalRenderCapture>d__51");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, "<>1__state");
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, "<>2__current");
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Public_CaptureFromCamera360_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, "<>4__this");
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663465);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663466);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663467);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663468);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663469);
				CaptureFromCamera360._FinalRenderCapture_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360._FinalRenderCapture_d__51>.NativeClassPtr, 100663470);
			}

			// Token: 0x0600017C RID: 380 RVA: 0x0000714F File Offset: 0x0000534F
			public _FinalRenderCapture_d__51(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x0600017D RID: 381 RVA: 0x00008E74 File Offset: 0x00007074
			// (set) Token: 0x0600017E RID: 382 RVA: 0x00008E9C File Offset: 0x0000709C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600017F RID: 383 RVA: 0x00008EC0 File Offset: 0x000070C0
			// (set) Token: 0x06000180 RID: 384 RVA: 0x00008EF4 File Offset: 0x000070F4
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000080 RID: 128
			// (get) Token: 0x06000181 RID: 385 RVA: 0x00008F1C File Offset: 0x0000711C
			// (set) Token: 0x06000182 RID: 386 RVA: 0x00008F50 File Offset: 0x00007150
			public unsafe CaptureFromCamera360 field_Public_CaptureFromCamera360_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Public_CaptureFromCamera360_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera360>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360._FinalRenderCapture_d__51.NativeFieldInfoPtr_field_Public_CaptureFromCamera360_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000112 RID: 274
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000113 RID: 275
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000114 RID: 276
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromCamera360_0;

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000118 RID: 280
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000119 RID: 281
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400011A RID: 282
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
