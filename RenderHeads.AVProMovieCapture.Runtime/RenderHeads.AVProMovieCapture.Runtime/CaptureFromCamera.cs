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
	// Token: 0x0200000C RID: 12
	public class CaptureFromCamera : CaptureBase
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x0000613C File Offset: 0x0000433C
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00006194 File Offset: 0x00004394
		public unsafe CameraSelector CameraSelector
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CameraSelector>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048547, XrefRangeEnd = 1048548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000061F0 File Offset: 0x000043F0
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00006240 File Offset: 0x00004440
		public unsafe bool UseContributingCameras
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_get_UseContributingCameras_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_set_UseContributingCameras_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00006294 File Offset: 0x00004494
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048562, RefRangeEnd = 1048563, XrefRangeStart = 1048548, XrefRangeEnd = 1048562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCamera(Camera topCamera, bool useContributingCameras = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(topCamera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useContributingCameras;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006300 File Offset: 0x00004500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048563, XrefRangeEnd = 1048565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCamera(Camera topCamera, Il2CppReferenceArray<Camera> contributingCameras)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(topCamera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contributingCameras);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Il2CppReferenceArray_1_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00006374 File Offset: 0x00004574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048565, XrefRangeEnd = 1048571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresResolve(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000063DC File Offset: 0x000045DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1048575, RefRangeEnd = 1048577, XrefRangeStart = 1048571, XrefRangeEnd = 1048575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasCamera()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_HasCamera_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000642C File Offset: 0x0000462C
		[CallerCount(0)]
		public unsafe bool HasContributingCameras()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_HasContributingCameras_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000647C File Offset: 0x0000467C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048577, XrefRangeEnd = 1048596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000064CC File Offset: 0x000046CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048596, XrefRangeEnd = 1048601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00006524 File Offset: 0x00004724
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1048606, RefRangeEnd = 1048608, XrefRangeStart = 1048601, XrefRangeEnd = 1048606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Capture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_Capture_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000657C File Offset: 0x0000477C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048608, XrefRangeEnd = 1048616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresHDR()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_RequiresHDR_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000065CC File Offset: 0x000047CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048633, RefRangeEnd = 1048634, XrefRangeStart = 1048616, XrefRangeEnd = 1048633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_UpdateTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006610 File Offset: 0x00004810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048634, XrefRangeEnd = 1048650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnprepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00006660 File Offset: 0x00004860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1048667, RefRangeEnd = 1048668, XrefRangeStart = 1048650, XrefRangeEnd = 1048667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateResolveTexture(int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000066C8 File Offset: 0x000048C8
		[CallerCount(0)]
		public unsafe override Texture GetPreviewTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000672C File Offset: 0x0000492C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048668, XrefRangeEnd = 1048697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00006788 File Offset: 0x00004988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048697, XrefRangeEnd = 1048711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x000067D8 File Offset: 0x000049D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048711, XrefRangeEnd = 1048717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromCamera()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00006824 File Offset: 0x00004A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048717, XrefRangeEnd = 1048718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void __n__0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera.NativeMethodInfoPtr___n__0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00006868 File Offset: 0x00004A68
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromCamera()
		{
			Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromCamera");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr);
			CaptureFromCamera.NativeFieldInfoPtr__cameraSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_cameraSelector");
			CaptureFromCamera.NativeFieldInfoPtr__lastCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_lastCamera");
			CaptureFromCamera.NativeFieldInfoPtr__contribCameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_contribCameras");
			CaptureFromCamera.NativeFieldInfoPtr__useContributingCameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_useContributingCameras");
			CaptureFromCamera.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_target");
			CaptureFromCamera.NativeFieldInfoPtr__resolveTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_resolveTexture");
			CaptureFromCamera.NativeFieldInfoPtr__targetNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_targetNativePointer");
			CaptureFromCamera.NativeFieldInfoPtr__targetNativeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_targetNativeTexture");
			CaptureFromCamera.NativeFieldInfoPtr__previewTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "_previewTexture");
			CaptureFromCamera.NativeFieldInfoPtr_OverlayCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "OverlayCamera");
			CaptureFromCamera.NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663399);
			CaptureFromCamera.NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663400);
			CaptureFromCamera.NativeMethodInfoPtr_get_UseContributingCameras_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663401);
			CaptureFromCamera.NativeMethodInfoPtr_set_UseContributingCameras_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663402);
			CaptureFromCamera.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663403);
			CaptureFromCamera.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Il2CppReferenceArray_1_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663404);
			CaptureFromCamera.NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663405);
			CaptureFromCamera.NativeMethodInfoPtr_HasCamera_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663406);
			CaptureFromCamera.NativeMethodInfoPtr_HasContributingCameras_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663407);
			CaptureFromCamera.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663408);
			CaptureFromCamera.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663409);
			CaptureFromCamera.NativeMethodInfoPtr_Capture_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663410);
			CaptureFromCamera.NativeMethodInfoPtr_RequiresHDR_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663411);
			CaptureFromCamera.NativeMethodInfoPtr_UpdateTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663412);
			CaptureFromCamera.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663413);
			CaptureFromCamera.NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663414);
			CaptureFromCamera.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663415);
			CaptureFromCamera.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663416);
			CaptureFromCamera.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663417);
			CaptureFromCamera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663418);
			CaptureFromCamera.NativeMethodInfoPtr___n__0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, 100663419);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00006B04 File Offset: 0x00004D04
		public CaptureFromCamera(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00006B10 File Offset: 0x00004D10
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00006B44 File Offset: 0x00004D44
		public unsafe CameraSelector _cameraSelector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__cameraSelector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSelector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__cameraSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00006B6C File Offset: 0x00004D6C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00006BA0 File Offset: 0x00004DA0
		public unsafe Camera _lastCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__lastCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__lastCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00006BC8 File Offset: 0x00004DC8
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00006BFC File Offset: 0x00004DFC
		public unsafe Il2CppReferenceArray<Camera> _contribCameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__contribCameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__contribCameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00006C24 File Offset: 0x00004E24
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00006C4C File Offset: 0x00004E4C
		public unsafe bool _useContributingCameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__useContributingCameras);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__useContributingCameras)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006C70 File Offset: 0x00004E70
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00006CA4 File Offset: 0x00004EA4
		public unsafe RenderTexture _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006CCC File Offset: 0x00004ECC
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00006D00 File Offset: 0x00004F00
		public unsafe RenderTexture _resolveTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__resolveTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__resolveTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006D28 File Offset: 0x00004F28
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006D50 File Offset: 0x00004F50
		public unsafe IntPtr _targetNativePointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__targetNativePointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__targetNativePointer)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00006D74 File Offset: 0x00004F74
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00006DA8 File Offset: 0x00004FA8
		public unsafe Texture _targetNativeTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__targetNativeTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__targetNativeTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600010C RID: 268 RVA: 0x00006DD0 File Offset: 0x00004FD0
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00006E04 File Offset: 0x00005004
		public unsafe Texture _previewTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__previewTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr__previewTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006E2C File Offset: 0x0000502C
		// (set) Token: 0x0600010F RID: 271 RVA: 0x00006E60 File Offset: 0x00005060
		public unsafe Camera OverlayCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr_OverlayCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera.NativeFieldInfoPtr_OverlayCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr__cameraSelector;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr__lastCamera;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr__contribCameras;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr__useContributingCameras;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr__resolveTexture;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr__targetNativePointer;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr__targetNativeTexture;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr__previewTexture;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_OverlayCamera;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_get_CameraSelector_Public_get_CameraSelector_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_set_CameraSelector_Public_set_Void_CameraSelector_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_get_UseContributingCameras_Public_get_Boolean_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_set_UseContributingCameras_Public_set_Void_Boolean_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Boolean_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_SetCamera_Public_Void_Camera_Il2CppReferenceArray_1_Camera_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_HasCamera_Private_Boolean_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_HasContributingCameras_Private_Boolean_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Public_IEnumerator_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_RequiresHDR_Private_Boolean_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Private_Void_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr___n__0_Private_Void_0;

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromCamera/<FinalRenderCapture>d__21")]
		public sealed class _FinalRenderCapture_d__21 : global::Il2CppSystem.Object
		{
			// Token: 0x06000110 RID: 272 RVA: 0x00006E88 File Offset: 0x00005088
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__21(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000111 RID: 273 RVA: 0x00006EE8 File Offset: 0x000050E8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000112 RID: 274 RVA: 0x00006F2C File Offset: 0x0000512C
			[CallerCount(0)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000113 RID: 275 RVA: 0x00006F7C File Offset: 0x0000517C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000114 RID: 276 RVA: 0x00006FD4 File Offset: 0x000051D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048489, XrefRangeEnd = 1048495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x06000115 RID: 277 RVA: 0x00007018 File Offset: 0x00005218
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000116 RID: 278 RVA: 0x00007070 File Offset: 0x00005270
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__21()
			{
				Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "<FinalRenderCapture>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, "<>1__state");
				CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, "<>2__current");
				CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, "<>4__this");
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663420);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663421);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663422);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663423);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663424);
				CaptureFromCamera._FinalRenderCapture_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._FinalRenderCapture_d__21>.NativeClassPtr, 100663425);
			}

			// Token: 0x06000117 RID: 279 RVA: 0x0000714F File Offset: 0x0000534F
			public _FinalRenderCapture_d__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000118 RID: 280 RVA: 0x00007158 File Offset: 0x00005358
			// (set) Token: 0x06000119 RID: 281 RVA: 0x00007180 File Offset: 0x00005380
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x0600011A RID: 282 RVA: 0x000071A4 File Offset: 0x000053A4
			// (set) Token: 0x0600011B RID: 283 RVA: 0x000071D8 File Offset: 0x000053D8
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x0600011C RID: 284 RVA: 0x00007200 File Offset: 0x00005400
			// (set) Token: 0x0600011D RID: 285 RVA: 0x00007234 File Offset: 0x00005434
			public unsafe CaptureFromCamera field_Public_CaptureFromCamera_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._FinalRenderCapture_d__21.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000C8 RID: 200
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040000C9 RID: 201
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040000CA RID: 202
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromCamera_0;

			// Token: 0x040000CB RID: 203
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040000CC RID: 204
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000CD RID: 205
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040000CE RID: 206
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000CF RID: 207
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D0 RID: 208
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200000E RID: 14
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromCamera/<Capture>d__22")]
		public sealed class _Capture_d__22 : global::Il2CppSystem.Object
		{
			// Token: 0x0600011E RID: 286 RVA: 0x0000725C File Offset: 0x0000545C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Capture_d__22(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600011F RID: 287 RVA: 0x000072BC File Offset: 0x000054BC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000120 RID: 288 RVA: 0x00007300 File Offset: 0x00005500
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048495, XrefRangeEnd = 1048541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000121 RID: 289 RVA: 0x00007350 File Offset: 0x00005550
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000122 RID: 290 RVA: 0x000073A8 File Offset: 0x000055A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1048541, XrefRangeEnd = 1048547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000123 RID: 291 RVA: 0x000073EC File Offset: 0x000055EC
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000124 RID: 292 RVA: 0x00007444 File Offset: 0x00005644
			// Note: this type is marked as 'beforefieldinit'.
			static _Capture_d__22()
			{
				Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromCamera>.NativeClassPtr, "<Capture>d__22");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr);
				CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, "<>1__state");
				CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, "<>2__current");
				CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, "<>4__this");
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663426);
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663427);
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663428);
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663429);
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663430);
				CaptureFromCamera._Capture_d__22.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera._Capture_d__22>.NativeClassPtr, 100663431);
			}

			// Token: 0x06000125 RID: 293 RVA: 0x0000714F File Offset: 0x0000534F
			public _Capture_d__22(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x06000126 RID: 294 RVA: 0x00007524 File Offset: 0x00005724
			// (set) Token: 0x06000127 RID: 295 RVA: 0x0000754C File Offset: 0x0000574C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x06000128 RID: 296 RVA: 0x00007570 File Offset: 0x00005770
			// (set) Token: 0x06000129 RID: 297 RVA: 0x000075A4 File Offset: 0x000057A4
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x0600012A RID: 298 RVA: 0x000075CC File Offset: 0x000057CC
			// (set) Token: 0x0600012B RID: 299 RVA: 0x00007600 File Offset: 0x00005800
			public unsafe CaptureFromCamera field_Public_CaptureFromCamera_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera._Capture_d__22.NativeFieldInfoPtr_field_Public_CaptureFromCamera_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000D1 RID: 209
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromCamera_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
