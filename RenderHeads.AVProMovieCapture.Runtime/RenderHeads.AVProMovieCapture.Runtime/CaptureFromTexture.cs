using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000017 RID: 23
	public class CaptureFromTexture : CaptureBase
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x0000AE0C File Offset: 0x0000900C
		// (set) Token: 0x060001F8 RID: 504 RVA: 0x0000AE5C File Offset: 0x0000905C
		public unsafe bool IsManualUpdate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_get_IsManualUpdate_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_set_IsManualUpdate_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000AEB0 File Offset: 0x000090B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSourceTexture(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_SetSourceTexture_Public_Void_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000AF0C File Offset: 0x0000910C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049658, XrefRangeEnd = 1049664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RequiresResolve(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000AF74 File Offset: 0x00009174
		[CallerCount(0)]
		public unsafe void UpdateSourceTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_UpdateSourceTexture_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000AFB8 File Offset: 0x000091B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1049668, RefRangeEnd = 1049670, XrefRangeStart = 1049664, XrefRangeEnd = 1049668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldCaptureFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_ShouldCaptureFrame_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x0000B008 File Offset: 0x00009208
		[CallerCount(0)]
		public unsafe bool HasSourceTextureChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_HasSourceTextureChanged_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x0000B058 File Offset: 0x00009258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049670, XrefRangeEnd = 1049680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromTexture.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x0000B0A8 File Offset: 0x000092A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049680, XrefRangeEnd = 1049685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator FinalRenderCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x0000B100 File Offset: 0x00009300
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1049742, RefRangeEnd = 1049743, XrefRangeStart = 1049685, XrefRangeEnd = 1049742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Capture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_Capture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000B144 File Offset: 0x00009344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049743, XrefRangeEnd = 1049756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x0000B1AC File Offset: 0x000093AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049756, XrefRangeEnd = 1049762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AccumulateMotionBlur()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0000B1F0 File Offset: 0x000093F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049762, XrefRangeEnd = 1049770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Texture GetPreviewTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromTexture.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000B254 File Offset: 0x00009454
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049770, XrefRangeEnd = 1049795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PrepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromTexture.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000B2B0 File Offset: 0x000094B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049795, XrefRangeEnd = 1049809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UnprepareCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaptureFromTexture.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000B300 File Offset: 0x00009500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049809, XrefRangeEnd = 1049815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureFromTexture()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x0000B34C File Offset: 0x0000954C
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureFromTexture()
		{
			Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureFromTexture");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr);
			CaptureFromTexture.NativeFieldInfoPtr__manualUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "_manualUpdate");
			CaptureFromTexture.NativeFieldInfoPtr__sourceTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "_sourceTexture");
			CaptureFromTexture.NativeFieldInfoPtr__resolveTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "_resolveTexture");
			CaptureFromTexture.NativeFieldInfoPtr__targetNativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "_targetNativePointer");
			CaptureFromTexture.NativeFieldInfoPtr__isSourceTextureChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "_isSourceTextureChanged");
			CaptureFromTexture.NativeMethodInfoPtr_get_IsManualUpdate_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663509);
			CaptureFromTexture.NativeMethodInfoPtr_set_IsManualUpdate_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663510);
			CaptureFromTexture.NativeMethodInfoPtr_SetSourceTexture_Public_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663511);
			CaptureFromTexture.NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663512);
			CaptureFromTexture.NativeMethodInfoPtr_UpdateSourceTexture_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663513);
			CaptureFromTexture.NativeMethodInfoPtr_ShouldCaptureFrame_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663514);
			CaptureFromTexture.NativeMethodInfoPtr_HasSourceTextureChanged_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663515);
			CaptureFromTexture.NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663516);
			CaptureFromTexture.NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663517);
			CaptureFromTexture.NativeMethodInfoPtr_Capture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663518);
			CaptureFromTexture.NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663519);
			CaptureFromTexture.NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663520);
			CaptureFromTexture.NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663521);
			CaptureFromTexture.NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663522);
			CaptureFromTexture.NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663523);
			CaptureFromTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, 100663524);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00006B04 File Offset: 0x00004D04
		public CaptureFromTexture(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000209 RID: 521 RVA: 0x0000B520 File Offset: 0x00009720
		// (set) Token: 0x0600020A RID: 522 RVA: 0x0000B548 File Offset: 0x00009748
		public unsafe bool _manualUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__manualUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__manualUpdate)) = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600020B RID: 523 RVA: 0x0000B56C File Offset: 0x0000976C
		// (set) Token: 0x0600020C RID: 524 RVA: 0x0000B5A0 File Offset: 0x000097A0
		public unsafe Texture _sourceTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__sourceTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__sourceTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000B5C8 File Offset: 0x000097C8
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000B5FC File Offset: 0x000097FC
		public unsafe RenderTexture _resolveTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__resolveTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__resolveTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600020F RID: 527 RVA: 0x0000B624 File Offset: 0x00009824
		// (set) Token: 0x06000210 RID: 528 RVA: 0x0000B64C File Offset: 0x0000984C
		public unsafe IntPtr _targetNativePointer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__targetNativePointer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__targetNativePointer)) = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000B670 File Offset: 0x00009870
		// (set) Token: 0x06000212 RID: 530 RVA: 0x0000B698 File Offset: 0x00009898
		public unsafe bool _isSourceTextureChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__isSourceTextureChanged);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture.NativeFieldInfoPtr__isSourceTextureChanged)) = value;
			}
		}

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeFieldInfoPtr__manualUpdate;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeFieldInfoPtr__sourceTexture;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr__resolveTexture;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeFieldInfoPtr__targetNativePointer;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeFieldInfoPtr__isSourceTextureChanged;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_get_IsManualUpdate_Public_get_Boolean_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_set_IsManualUpdate_Public_set_Void_Boolean_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_SetSourceTexture_Public_Void_Texture_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_RequiresResolve_Private_Boolean_Texture_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSourceTexture_Public_Void_0;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeMethodInfoPtr_ShouldCaptureFrame_Private_Boolean_0;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeMethodInfoPtr_HasSourceTextureChanged_Private_Boolean_0;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Public_Virtual_Void_0;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_FinalRenderCapture_Private_IEnumerator_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_Capture_Private_Void_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_CreateResolveTexture_Private_Void_Int32_Int32_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_AccumulateMotionBlur_Private_Void_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviewTexture_Public_Virtual_Texture_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_PrepareCapture_Public_Virtual_Boolean_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_UnprepareCapture_Public_Virtual_Void_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000018 RID: 24
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.CaptureFromTexture/<FinalRenderCapture>d__14")]
		public sealed class _FinalRenderCapture_d__14 : global::Il2CppSystem.Object
		{
			// Token: 0x06000213 RID: 531 RVA: 0x0000B6BC File Offset: 0x000098BC
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _FinalRenderCapture_d__14(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000214 RID: 532 RVA: 0x0000B71C File Offset: 0x0000991C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000215 RID: 533 RVA: 0x0000B760 File Offset: 0x00009960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049651, XrefRangeEnd = 1049652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x06000216 RID: 534 RVA: 0x0000B7B0 File Offset: 0x000099B0
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000217 RID: 535 RVA: 0x0000B808 File Offset: 0x00009A08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049652, XrefRangeEnd = 1049658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x06000218 RID: 536 RVA: 0x0000B84C File Offset: 0x00009A4C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000219 RID: 537 RVA: 0x0000B8A4 File Offset: 0x00009AA4
			// Note: this type is marked as 'beforefieldinit'.
			static _FinalRenderCapture_d__14()
			{
				Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaptureFromTexture>.NativeClassPtr, "<FinalRenderCapture>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, "<>1__state");
				CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, "<>2__current");
				CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Public_CaptureFromTexture_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, "<>4__this");
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663525);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663526);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663527);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663528);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663529);
				CaptureFromTexture._FinalRenderCapture_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureFromTexture._FinalRenderCapture_d__14>.NativeClassPtr, 100663530);
			}

			// Token: 0x0600021A RID: 538 RVA: 0x0000714F File Offset: 0x0000534F
			public _FinalRenderCapture_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x0600021B RID: 539 RVA: 0x0000B984 File Offset: 0x00009B84
			// (set) Token: 0x0600021C RID: 540 RVA: 0x0000B9AC File Offset: 0x00009BAC
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x0600021D RID: 541 RVA: 0x0000B9D0 File Offset: 0x00009BD0
			// (set) Token: 0x0600021E RID: 542 RVA: 0x0000BA04 File Offset: 0x00009C04
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000B4 RID: 180
			// (get) Token: 0x0600021F RID: 543 RVA: 0x0000BA2C File Offset: 0x00009C2C
			// (set) Token: 0x06000220 RID: 544 RVA: 0x0000BA60 File Offset: 0x00009C60
			public unsafe CaptureFromTexture field_Public_CaptureFromTexture_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Public_CaptureFromTexture_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureFromTexture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureFromTexture._FinalRenderCapture_d__14.NativeFieldInfoPtr_field_Public_CaptureFromTexture_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_CaptureFromTexture_0;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000180 RID: 384
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
