using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VideoKit.UI
{
	// Token: 0x0200002B RID: 43
	public sealed class VideoKitCameraView : MonoBehaviour
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00009868 File Offset: 0x00007A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110185, XrefRangeEnd = 1110192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000098AC File Offset: 0x00007AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110192, XrefRangeEnd = 1110211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000098F0 File Offset: 0x00007AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110211, XrefRangeEnd = 1110215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009934 File Offset: 0x00007B34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110215, XrefRangeEnd = 1110228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCameraFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_OnCameraFrame_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00009978 File Offset: 0x00007B78
		[CallerCount(0)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x000099BC File Offset: 0x00007BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110228, XrefRangeEnd = 1110248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp(PointerEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00009A18 File Offset: 0x00007C18
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_EventSystems_IBeginDragHandler_OnBeginDrag(PointerEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IBeginDragHandler_OnBeginDrag_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CE RID: 462 RVA: 0x00009A74 File Offset: 0x00007C74
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_EventSystems_IDragHandler_OnDrag(PointerEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IDragHandler_OnDrag_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00009AD0 File Offset: 0x00007CD0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitCameraView()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitCameraView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00009B1C File Offset: 0x00007D1C
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitCameraView()
		{
			Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.UI", "VideoKitCameraView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr);
			VideoKitCameraView.NativeFieldInfoPtr_cameraManager = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "cameraManager");
			VideoKitCameraView.NativeFieldInfoPtr_viewMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "viewMode");
			VideoKitCameraView.NativeFieldInfoPtr_focusMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "focusMode");
			VideoKitCameraView.NativeFieldInfoPtr_exposureMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "exposureMode");
			VideoKitCameraView.NativeFieldInfoPtr_zoomMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "zoomMode");
			VideoKitCameraView.NativeFieldInfoPtr_OnPresent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "OnPresent");
			VideoKitCameraView.NativeFieldInfoPtr_rawImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "rawImage");
			VideoKitCameraView.NativeFieldInfoPtr_aspectFitter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "aspectFitter");
			VideoKitCameraView.NativeFieldInfoPtr_presented = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, "presented");
			VideoKitCameraView.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663438);
			VideoKitCameraView.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663439);
			VideoKitCameraView.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663440);
			VideoKitCameraView.NativeMethodInfoPtr_OnCameraFrame_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663441);
			VideoKitCameraView.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663442);
			VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663443);
			VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IBeginDragHandler_OnBeginDrag_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663444);
			VideoKitCameraView.NativeMethodInfoPtr_UnityEngine_EventSystems_IDragHandler_OnDrag_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663445);
			VideoKitCameraView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitCameraView>.NativeClassPtr, 100663446);
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00005DA7 File Offset: 0x00003FA7
		public VideoKitCameraView(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00009CB4 File Offset: 0x00007EB4
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00009CE8 File Offset: 0x00007EE8
		public unsafe VideoKitCameraManager cameraManager
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_cameraManager);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitCameraManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_cameraManager), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00009D10 File Offset: 0x00007F10
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00009D38 File Offset: 0x00007F38
		public unsafe VideoKitCameraView.ViewMode viewMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_viewMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_viewMode)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00009D5C File Offset: 0x00007F5C
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00009D84 File Offset: 0x00007F84
		public unsafe VideoKitCameraView.GestureMode focusMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_focusMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_focusMode)) = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00009DA8 File Offset: 0x00007FA8
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00009DD0 File Offset: 0x00007FD0
		public unsafe VideoKitCameraView.GestureMode exposureMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_exposureMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_exposureMode)) = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00009DF4 File Offset: 0x00007FF4
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00009E1C File Offset: 0x0000801C
		public unsafe VideoKitCameraView.GestureMode zoomMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_zoomMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_zoomMode)) = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00009E40 File Offset: 0x00008040
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00009E74 File Offset: 0x00008074
		public unsafe UnityEvent<VideoKitCameraView> OnPresent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_OnPresent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent<VideoKitCameraView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_OnPresent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00009E9C File Offset: 0x0000809C
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00009ED0 File Offset: 0x000080D0
		public unsafe RawImage rawImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_rawImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RawImage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_rawImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00009EF8 File Offset: 0x000080F8
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00009F2C File Offset: 0x0000812C
		public unsafe AspectRatioFitter aspectFitter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_aspectFitter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AspectRatioFitter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_aspectFitter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00009F54 File Offset: 0x00008154
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00009F7C File Offset: 0x0000817C
		public unsafe bool presented
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_presented);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitCameraView.NativeFieldInfoPtr_presented)) = value;
			}
		}

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeFieldInfoPtr_cameraManager;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeFieldInfoPtr_viewMode;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeFieldInfoPtr_focusMode;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeFieldInfoPtr_exposureMode;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeFieldInfoPtr_zoomMode;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeFieldInfoPtr_OnPresent;

		// Token: 0x0400016D RID: 365
		private static readonly IntPtr NativeFieldInfoPtr_rawImage;

		// Token: 0x0400016E RID: 366
		private static readonly IntPtr NativeFieldInfoPtr_aspectFitter;

		// Token: 0x0400016F RID: 367
		private static readonly IntPtr NativeFieldInfoPtr_presented;

		// Token: 0x04000170 RID: 368
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04000171 RID: 369
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000172 RID: 370
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000173 RID: 371
		private static readonly IntPtr NativeMethodInfoPtr_OnCameraFrame_Private_Void_0;

		// Token: 0x04000174 RID: 372
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000175 RID: 373
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000176 RID: 374
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IBeginDragHandler_OnBeginDrag_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000177 RID: 375
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IDragHandler_OnDrag_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000178 RID: 376
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002C RID: 44
		public enum ViewMode
		{
			// Token: 0x0400017A RID: 378
			CameraTexture,
			// Token: 0x0400017B RID: 379
			HumanTexture
		}

		// Token: 0x0200002D RID: 45
		public enum GestureMode
		{
			// Token: 0x0400017D RID: 381
			None,
			// Token: 0x0400017E RID: 382
			Tap,
			// Token: 0x0400017F RID: 383
			Pinch,
			// Token: 0x04000180 RID: 384
			Drag
		}
	}
}
