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
	// Token: 0x02000012 RID: 18
	public class CaptureFromCamera360ODS : CaptureBase
	{
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00008F78 File Offset: 0x00007178
		public unsafe CaptureFromCamera360ODS.Settings Setup
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_get_Setup_Public_get_Settings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera360ODS.Settings>(intPtr3) : null;
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00008FD0 File Offset: 0x000071D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049218, XrefRangeEnd = 1049229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromCamera360ODS()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000901C File Offset: 0x0000721C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049229, XrefRangeEnd = 1049231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCamera(Camera camera)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00009078 File Offset: 0x00007278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049231, XrefRangeEnd = 1049255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360ODS.NativeMethodInfoPtr_Start_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000187 RID: 391 RVA: 0x000090C8 File Offset: 0x000072C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049255, XrefRangeEnd = 1049328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Camera CreateEye(Camera camera, string gameObjectName, float yRot, float xOffset, int cameraTargetHeight, int cullingMask, float fov, float aspect, int aalevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(gameObjectName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref yRot;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref xOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cameraTargetHeight;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cullingMask;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fov;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aspect;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aalevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_CreateEye_Private_Camera_Camera_String_Single_Single_Int32_Int32_Single_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x06000188 RID: 392 RVA: 0x000091D4 File Offset: 0x000073D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049328, XrefRangeEnd = 1049346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360ODS.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009224 File Offset: 0x00007424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049346, XrefRangeEnd = 1049351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000927C File Offset: 0x0000747C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1049387, RefRangeEnd = 1049388, XrefRangeStart = 1049351, XrefRangeEnd = 1049387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Capture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_Capture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000092C0 File Offset: 0x000074C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049388, XrefRangeEnd = 1049397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AccumulateMotionBlur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009304 File Offset: 0x00007504
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1049427, RefRangeEnd = 1049430, XrefRangeStart = 1049397, XrefRangeEnd = 1049427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RenderFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_RenderFrame_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009348 File Offset: 0x00007548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049430, XrefRangeEnd = 1049431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Texture GetPreviewTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360ODS.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000093AC File Offset: 0x000075AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049431, XrefRangeEnd = 1049472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360ODS.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x00009408 File Offset: 0x00007608
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1049483, RefRangeEnd = 1049487, XrefRangeStart = 1049472, XrefRangeEnd = 1049483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DestroyEye(Camera camera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(camera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.NativeMethodInfoPtr_DestroyEye_Private_Static_Void_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00009454 File Offset: 0x00007654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049487, XrefRangeEnd = 1049521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromCamera360ODS.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000094A4 File Offset: 0x000076A4
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromCamera360ODS()
		{
			Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromCamera360ODS");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr);
			CaptureFromCamera360ODS.NativeFieldInfoPtr__settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_settings");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_eyeWidth");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_eyeHeight");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__cameraGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_cameraGroup");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_leftCameraTop");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraBot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_leftCameraBot");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_rightCameraTop");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraBot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_rightCameraBot");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__final = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_final");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__targetNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_targetNativePointer");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__finalMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_finalMaterial");
			CaptureFromCamera360ODS.NativeFieldInfoPtr__propSliceCenter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "_propSliceCenter");
			CaptureFromCamera360ODS.NativeMethodInfoPtr_get_Setup_Public_get_Settings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663471);
			CaptureFromCamera360ODS.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663472);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663473);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_Start_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663474);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_CreateEye_Private_Camera_Camera_String_Single_Single_Int32_Int32_Single_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663475);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663476);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663477);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_Capture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663478);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663479);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_RenderFrame_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663480);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663481);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663482);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_DestroyEye_Private_Static_Void_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663483);
			CaptureFromCamera360ODS.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, 100663484);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006B04 File Offset: 0x00004D04
		public CaptureFromCamera360ODS(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000096DC File Offset: 0x000078DC
		// (set) Token: 0x06000194 RID: 404 RVA: 0x00009710 File Offset: 0x00007910
		public unsafe CaptureFromCamera360ODS.Settings _settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera360ODS.Settings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00009738 File Offset: 0x00007938
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00009760 File Offset: 0x00007960
		public unsafe int _eyeWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeWidth)) = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00009784 File Offset: 0x00007984
		// (set) Token: 0x06000198 RID: 408 RVA: 0x000097AC File Offset: 0x000079AC
		public unsafe int _eyeHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__eyeHeight)) = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000097D0 File Offset: 0x000079D0
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00009804 File Offset: 0x00007A04
		public unsafe Transform _cameraGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__cameraGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__cameraGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000982C File Offset: 0x00007A2C
		// (set) Token: 0x0600019C RID: 412 RVA: 0x00009860 File Offset: 0x00007A60
		public unsafe Camera _leftCameraTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraTop);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraTop), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00009888 File Offset: 0x00007A88
		// (set) Token: 0x0600019E RID: 414 RVA: 0x000098BC File Offset: 0x00007ABC
		public unsafe Camera _leftCameraBot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraBot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__leftCameraBot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600019F RID: 415 RVA: 0x000098E4 File Offset: 0x00007AE4
		// (set) Token: 0x060001A0 RID: 416 RVA: 0x00009918 File Offset: 0x00007B18
		public unsafe Camera _rightCameraTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraTop);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraTop), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00009940 File Offset: 0x00007B40
		// (set) Token: 0x060001A2 RID: 418 RVA: 0x00009974 File Offset: 0x00007B74
		public unsafe Camera _rightCameraBot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraBot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__rightCameraBot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x0000999C File Offset: 0x00007B9C
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x000099D0 File Offset: 0x00007BD0
		public unsafe RenderTexture _final
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__final);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__final), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x000099F8 File Offset: 0x00007BF8
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00009A20 File Offset: 0x00007C20
		public unsafe IntPtr _targetNativePointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__targetNativePointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__targetNativePointer)) = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00009A44 File Offset: 0x00007C44
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00009A78 File Offset: 0x00007C78
		public unsafe Material _finalMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__finalMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__finalMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00009AA0 File Offset: 0x00007CA0
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00009AC8 File Offset: 0x00007CC8
		public unsafe int _propSliceCenter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__propSliceCenter);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.NativeFieldInfoPtr__propSliceCenter)) = value;
			}
		}

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeFieldInfoPtr__settings;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeFieldInfoPtr__eyeWidth;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeFieldInfoPtr__eyeHeight;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeFieldInfoPtr__cameraGroup;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeFieldInfoPtr__leftCameraTop;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeFieldInfoPtr__leftCameraBot;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeFieldInfoPtr__rightCameraTop;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeFieldInfoPtr__rightCameraBot;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeFieldInfoPtr__final;

		// Token: 0x04000124 RID: 292
		private static readonly IntPtr NativeFieldInfoPtr__targetNativePointer;

		// Token: 0x04000125 RID: 293
		private static readonly IntPtr NativeFieldInfoPtr__finalMaterial;

		// Token: 0x04000126 RID: 294
		private static readonly IntPtr NativeFieldInfoPtr__propSliceCenter;

		// Token: 0x04000127 RID: 295
		private static readonly IntPtr NativeMethodInfoPtr_get_Setup_Public_get_Settings_0;

		// Token: 0x04000128 RID: 296
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000129 RID: 297
		private static readonly IntPtr NativeMethodInfoPtr_SetCamera_Public_Void_Camera_0;

		// Token: 0x0400012A RID: 298
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Void_0;

		// Token: 0x0400012B RID: 299
		private static readonly IntPtr NativeMethodInfoPtr_CreateEye_Private_Camera_Camera_String_Single_Single_Int32_Int32_Single_Single_Int32_0;

		// Token: 0x0400012C RID: 300
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0;

		// Token: 0x0400012D RID: 301
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x0400012E RID: 302
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Private_Void_0;

		// Token: 0x0400012F RID: 303
		private static readonly IntPtr NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0;

		// Token: 0x04000130 RID: 304
		private static readonly IntPtr NativeMethodInfoPtr_RenderFrame_Private_Void_0;

		// Token: 0x04000131 RID: 305
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0;

		// Token: 0x04000132 RID: 306
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0;

		// Token: 0x04000133 RID: 307
		private static readonly IntPtr NativeMethodInfoPtr_DestroyEye_Private_Static_Void_Camera_0;

		// Token: 0x04000134 RID: 308
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x02000013 RID: 19
		[Serializable]
		public class Settings : global::Il2CppSystem.Object
		{
			// Token: 0x060001AB RID: 427 RVA: 0x00009AEC File Offset: 0x00007CEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049210, XrefRangeEnd = 1049211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Settings()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS.Settings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AC RID: 428 RVA: 0x00009B38 File Offset: 0x00007D38
			// Note: this type is marked as 'beforefieldinit'.
			static Settings()
			{
				Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "Settings");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr);
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "camera");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraSelector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "cameraSelector");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_render180Degrees = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "render180Degrees");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_ipd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "ipd");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_pixelSliceSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "pixelSliceSize");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_paddingSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "paddingSize");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "cameraClearMode");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "cameraClearColor");
				CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraImageEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, "cameraImageEffects");
				CaptureFromCamera360ODS.Settings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS.Settings>.NativeClassPtr, 100663485);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x0000714F File Offset: 0x0000534F
			public Settings(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000090 RID: 144
			// (get) Token: 0x060001AE RID: 430 RVA: 0x00009C2C File Offset: 0x00007E2C
			// (set) Token: 0x060001AF RID: 431 RVA: 0x00009C60 File Offset: 0x00007E60
			public unsafe Camera camera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_camera);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_camera), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x060001B0 RID: 432 RVA: 0x00009C88 File Offset: 0x00007E88
			// (set) Token: 0x060001B1 RID: 433 RVA: 0x00009CBC File Offset: 0x00007EBC
			public unsafe CameraSelector cameraSelector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraSelector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CameraSelector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraSelector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x060001B2 RID: 434 RVA: 0x00009CE4 File Offset: 0x00007EE4
			// (set) Token: 0x060001B3 RID: 435 RVA: 0x00009D0C File Offset: 0x00007F0C
			public unsafe bool render180Degrees
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_render180Degrees);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_render180Degrees)) = value;
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x060001B4 RID: 436 RVA: 0x00009D30 File Offset: 0x00007F30
			// (set) Token: 0x060001B5 RID: 437 RVA: 0x00009D58 File Offset: 0x00007F58
			public unsafe float ipd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_ipd);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_ipd)) = value;
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x060001B6 RID: 438 RVA: 0x00009D7C File Offset: 0x00007F7C
			// (set) Token: 0x060001B7 RID: 439 RVA: 0x00009DA4 File Offset: 0x00007FA4
			public unsafe int pixelSliceSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_pixelSliceSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_pixelSliceSize)) = value;
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x060001B8 RID: 440 RVA: 0x00009DC8 File Offset: 0x00007FC8
			// (set) Token: 0x060001B9 RID: 441 RVA: 0x00009DF0 File Offset: 0x00007FF0
			public unsafe int paddingSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_paddingSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_paddingSize)) = value;
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x060001BA RID: 442 RVA: 0x00009E14 File Offset: 0x00008014
			// (set) Token: 0x060001BB RID: 443 RVA: 0x00009E3C File Offset: 0x0000803C
			public unsafe CameraClearFlags cameraClearMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearMode)) = value;
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x060001BC RID: 444 RVA: 0x00009E60 File Offset: 0x00008060
			// (set) Token: 0x060001BD RID: 445 RVA: 0x00009E88 File Offset: 0x00008088
			public unsafe Color cameraClearColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraClearColor)) = value;
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060001BE RID: 446 RVA: 0x00009EAC File Offset: 0x000080AC
			// (set) Token: 0x060001BF RID: 447 RVA: 0x00009EE0 File Offset: 0x000080E0
			public unsafe Il2CppReferenceArray<Behaviour> cameraImageEffects
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraImageEffects);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Behaviour>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS.Settings.NativeFieldInfoPtr_cameraImageEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000135 RID: 309
			private static readonly IntPtr NativeFieldInfoPtr_camera;

			// Token: 0x04000136 RID: 310
			private static readonly IntPtr NativeFieldInfoPtr_cameraSelector;

			// Token: 0x04000137 RID: 311
			private static readonly IntPtr NativeFieldInfoPtr_render180Degrees;

			// Token: 0x04000138 RID: 312
			private static readonly IntPtr NativeFieldInfoPtr_ipd;

			// Token: 0x04000139 RID: 313
			private static readonly IntPtr NativeFieldInfoPtr_pixelSliceSize;

			// Token: 0x0400013A RID: 314
			private static readonly IntPtr NativeFieldInfoPtr_paddingSize;

			// Token: 0x0400013B RID: 315
			private static readonly IntPtr NativeFieldInfoPtr_cameraClearMode;

			// Token: 0x0400013C RID: 316
			private static readonly IntPtr NativeFieldInfoPtr_cameraClearColor;

			// Token: 0x0400013D RID: 317
			private static readonly IntPtr NativeFieldInfoPtr_cameraImageEffects;

			// Token: 0x0400013E RID: 318
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000014 RID: 20
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromCamera360ODS/<FinalRenderCapture>d__20")]
		public sealed class _FinalRenderCapture_d__20 : global::Il2CppSystem.Object
		{
			// Token: 0x060001C0 RID: 448 RVA: 0x00009F08 File Offset: 0x00008108
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__20(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001C1 RID: 449 RVA: 0x00009F68 File Offset: 0x00008168
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C2 RID: 450 RVA: 0x00009FAC File Offset: 0x000081AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049211, XrefRangeEnd = 1049212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060001C3 RID: 451 RVA: 0x00009FFC File Offset: 0x000081FC
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001C4 RID: 452 RVA: 0x0000A054 File Offset: 0x00008254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049212, XrefRangeEnd = 1049218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000A098 File Offset: 0x00008298
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060001C6 RID: 454 RVA: 0x0000A0F0 File Offset: 0x000082F0
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__20()
			{
				Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromCamera360ODS>.NativeClassPtr, "<FinalRenderCapture>d__20");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, "<>1__state");
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, "<>2__current");
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Public_CaptureFromCamera360ODS_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, "<>4__this");
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663486);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663487);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663488);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663489);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663490);
				CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromCamera360ODS._FinalRenderCapture_d__20>.NativeClassPtr, 100663491);
			}

			// Token: 0x060001C7 RID: 455 RVA: 0x0000714F File Offset: 0x0000534F
			public _FinalRenderCapture_d__20(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060001C8 RID: 456 RVA: 0x0000A1D0 File Offset: 0x000083D0
			// (set) Token: 0x060001C9 RID: 457 RVA: 0x0000A1F8 File Offset: 0x000083F8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060001CA RID: 458 RVA: 0x0000A21C File Offset: 0x0000841C
			// (set) Token: 0x060001CB RID: 459 RVA: 0x0000A250 File Offset: 0x00008450
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060001CC RID: 460 RVA: 0x0000A278 File Offset: 0x00008478
			// (set) Token: 0x060001CD RID: 461 RVA: 0x0000A2AC File Offset: 0x000084AC
			public unsafe CaptureFromCamera360ODS field_Public_CaptureFromCamera360ODS_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Public_CaptureFromCamera360ODS_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromCamera360ODS>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromCamera360ODS._FinalRenderCapture_d__20.NativeFieldInfoPtr_field_Public_CaptureFromCamera360ODS_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400013F RID: 319
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000140 RID: 320
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000141 RID: 321
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromCamera360ODS_0;

			// Token: 0x04000142 RID: 322
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000143 RID: 323
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000144 RID: 324
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000145 RID: 325
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000146 RID: 326
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000147 RID: 327
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
