using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200001A RID: 26
	public class CaptureGUI : MonoBehaviour
	{
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000225 RID: 549 RVA: 0x0000BB88 File Offset: 0x00009D88
		// (set) Token: 0x06000226 RID: 550 RVA: 0x0000BBE0 File Offset: 0x00009DE0
		public unsafe CaptureBase MovieCapture
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_get_MovieCapture_Public_get_CaptureBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_set_MovieCapture_Public_set_Void_CaptureBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000BC3C File Offset: 0x00009E3C
		// (set) Token: 0x06000228 RID: 552 RVA: 0x0000BC8C File Offset: 0x00009E8C
		public unsafe bool HideUiWhenRecording
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_get_HideUiWhenRecording_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_set_HideUiWhenRecording_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000229 RID: 553 RVA: 0x0000BCE0 File Offset: 0x00009EE0
		// (set) Token: 0x0600022A RID: 554 RVA: 0x0000BD30 File Offset: 0x00009F30
		public unsafe bool ShowUI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_get_ShowUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_set_ShowUI_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000BD84 File Offset: 0x00009F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049822, XrefRangeEnd = 1049827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000BDC8 File Offset: 0x00009FC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1049929, RefRangeEnd = 1049930, XrefRangeStart = 1049827, XrefRangeEnd = 1049929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_CreateGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000BE0C File Offset: 0x0000A00C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049930, XrefRangeEnd = 1049987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000BE50 File Offset: 0x0000A050
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1049987, XrefRangeEnd = 1050461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MyWindow(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_MyWindow_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050461, XrefRangeEnd = 1050748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GUI_RecordingStatus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_GUI_RecordingStatus_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000BEE8 File Offset: 0x0000A0E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1050809, RefRangeEnd = 1050810, XrefRangeStart = 1050748, XrefRangeEnd = 1050809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawPauseResumeButtons()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_DrawPauseResumeButtons_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000BF2C File Offset: 0x0000A12C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1050822, RefRangeEnd = 1050835, XrefRangeStart = 1050810, XrefRangeEnd = 1050822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawGuiField(string a, string b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_DrawGuiField_Private_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000BFA0 File Offset: 0x0000A1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050835, XrefRangeEnd = 1050840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_StartCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000BFE4 File Offset: 0x0000A1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050840, XrefRangeEnd = 1050844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_StopCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000C028 File Offset: 0x0000A228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050844, XrefRangeEnd = 1050849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CancelCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_CancelCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000C06C File Offset: 0x0000A26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050849, XrefRangeEnd = 1050854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResumeCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_ResumeCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050854, XrefRangeEnd = 1050859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PauseCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_PauseCapture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000C0F4 File Offset: 0x0000A2F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050859, XrefRangeEnd = 1050869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000C138 File Offset: 0x0000A338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1050869, XrefRangeEnd = 1050966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureGUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureGUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000C184 File Offset: 0x0000A384
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureGUI()
		{
			Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureGUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr);
			CaptureGUI.NativeFieldInfoPtr__movieCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_movieCapture");
			CaptureGUI.NativeFieldInfoPtr__showUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_showUI");
			CaptureGUI.NativeFieldInfoPtr__whenRecordingAutoHideUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_whenRecordingAutoHideUI");
			CaptureGUI.NativeFieldInfoPtr__guiSkin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_guiSkin");
			CaptureGUI.NativeFieldInfoPtr_CommonFrameRateNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "CommonFrameRateNames");
			CaptureGUI.NativeFieldInfoPtr_CommonFrameRateValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "CommonFrameRateValues");
			CaptureGUI.NativeFieldInfoPtr__shownSection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_shownSection");
			CaptureGUI.NativeFieldInfoPtr__videoCodecNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_videoCodecNames");
			CaptureGUI.NativeFieldInfoPtr__audioCodecNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_audioCodecNames");
			CaptureGUI.NativeFieldInfoPtr__videoCodecConfigurable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_videoCodecConfigurable");
			CaptureGUI.NativeFieldInfoPtr__audioCodecConfigurable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_audioCodecConfigurable");
			CaptureGUI.NativeFieldInfoPtr__audioDeviceNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_audioDeviceNames");
			CaptureGUI.NativeFieldInfoPtr__downScales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_downScales");
			CaptureGUI.NativeFieldInfoPtr__outputType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_outputType");
			CaptureGUI.NativeFieldInfoPtr__downScaleIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_downScaleIndex");
			CaptureGUI.NativeFieldInfoPtr__tintableBox = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_tintableBox");
			CaptureGUI.NativeFieldInfoPtr__videoPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_videoPos");
			CaptureGUI.NativeFieldInfoPtr__audioPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_audioPos");
			CaptureGUI.NativeFieldInfoPtr__audioCodecPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_audioCodecPos");
			CaptureGUI.NativeFieldInfoPtr__imageCodecPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_imageCodecPos");
			CaptureGUI.NativeFieldInfoPtr__lastFileSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_lastFileSize");
			CaptureGUI.NativeFieldInfoPtr__lastEncodedMinutes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_lastEncodedMinutes");
			CaptureGUI.NativeFieldInfoPtr__lastEncodedSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_lastEncodedSeconds");
			CaptureGUI.NativeFieldInfoPtr__lastEncodedFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, "_lastEncodedFrame");
			CaptureGUI.NativeMethodInfoPtr_get_MovieCapture_Public_get_CaptureBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663533);
			CaptureGUI.NativeMethodInfoPtr_set_MovieCapture_Public_set_Void_CaptureBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663534);
			CaptureGUI.NativeMethodInfoPtr_get_HideUiWhenRecording_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663535);
			CaptureGUI.NativeMethodInfoPtr_set_HideUiWhenRecording_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663536);
			CaptureGUI.NativeMethodInfoPtr_get_ShowUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663537);
			CaptureGUI.NativeMethodInfoPtr_set_ShowUI_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663538);
			CaptureGUI.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663539);
			CaptureGUI.NativeMethodInfoPtr_CreateGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663540);
			CaptureGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663541);
			CaptureGUI.NativeMethodInfoPtr_MyWindow_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663542);
			CaptureGUI.NativeMethodInfoPtr_GUI_RecordingStatus_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663543);
			CaptureGUI.NativeMethodInfoPtr_DrawPauseResumeButtons_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663544);
			CaptureGUI.NativeMethodInfoPtr_DrawGuiField_Private_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663545);
			CaptureGUI.NativeMethodInfoPtr_StartCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663546);
			CaptureGUI.NativeMethodInfoPtr_StopCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663547);
			CaptureGUI.NativeMethodInfoPtr_CancelCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663548);
			CaptureGUI.NativeMethodInfoPtr_ResumeCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663549);
			CaptureGUI.NativeMethodInfoPtr_PauseCapture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663550);
			CaptureGUI.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663551);
			CaptureGUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureGUI>.NativeClassPtr, 100663552);
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00002638 File Offset: 0x00000838
		public CaptureGUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600023B RID: 571 RVA: 0x0000C524 File Offset: 0x0000A724
		// (set) Token: 0x0600023C RID: 572 RVA: 0x0000C558 File Offset: 0x0000A758
		public unsafe CaptureBase _movieCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__movieCapture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaptureBase>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__movieCapture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600023D RID: 573 RVA: 0x0000C580 File Offset: 0x0000A780
		// (set) Token: 0x0600023E RID: 574 RVA: 0x0000C5A8 File Offset: 0x0000A7A8
		public unsafe bool _showUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__showUI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__showUI)) = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600023F RID: 575 RVA: 0x0000C5CC File Offset: 0x0000A7CC
		// (set) Token: 0x06000240 RID: 576 RVA: 0x0000C5F4 File Offset: 0x0000A7F4
		public unsafe bool _whenRecordingAutoHideUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__whenRecordingAutoHideUI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__whenRecordingAutoHideUI)) = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000241 RID: 577 RVA: 0x0000C618 File Offset: 0x0000A818
		// (set) Token: 0x06000242 RID: 578 RVA: 0x0000C64C File Offset: 0x0000A84C
		public unsafe GUISkin _guiSkin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__guiSkin);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUISkin>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__guiSkin), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000243 RID: 579 RVA: 0x0000C674 File Offset: 0x0000A874
		// (set) Token: 0x06000244 RID: 580 RVA: 0x0000C69F File Offset: 0x0000A89F
		public unsafe static Il2CppStringArray CommonFrameRateNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureGUI.NativeFieldInfoPtr_CommonFrameRateNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureGUI.NativeFieldInfoPtr_CommonFrameRateNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0000C6B4 File Offset: 0x0000A8B4
		// (set) Token: 0x06000246 RID: 582 RVA: 0x0000C6DF File Offset: 0x0000A8DF
		public unsafe static Il2CppStructArray<float> CommonFrameRateValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CaptureGUI.NativeFieldInfoPtr_CommonFrameRateValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CaptureGUI.NativeFieldInfoPtr_CommonFrameRateValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000247 RID: 583 RVA: 0x0000C6F4 File Offset: 0x0000A8F4
		// (set) Token: 0x06000248 RID: 584 RVA: 0x0000C71C File Offset: 0x0000A91C
		public unsafe CaptureGUI.Section _shownSection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__shownSection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__shownSection)) = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000C740 File Offset: 0x0000A940
		// (set) Token: 0x0600024A RID: 586 RVA: 0x0000C774 File Offset: 0x0000A974
		public unsafe Il2CppStringArray _videoCodecNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoCodecNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoCodecNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0000C79C File Offset: 0x0000A99C
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0000C7D0 File Offset: 0x0000A9D0
		public unsafe Il2CppStringArray _audioCodecNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0000C7F8 File Offset: 0x0000A9F8
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0000C82C File Offset: 0x0000AA2C
		public unsafe Il2CppStructArray<bool> _videoCodecConfigurable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoCodecConfigurable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoCodecConfigurable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0000C854 File Offset: 0x0000AA54
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0000C888 File Offset: 0x0000AA88
		public unsafe Il2CppStructArray<bool> _audioCodecConfigurable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecConfigurable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecConfigurable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0000C8B0 File Offset: 0x0000AAB0
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		public unsafe Il2CppStringArray _audioDeviceNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioDeviceNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioDeviceNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0000C90C File Offset: 0x0000AB0C
		// (set) Token: 0x06000254 RID: 596 RVA: 0x0000C940 File Offset: 0x0000AB40
		public unsafe Il2CppStringArray _downScales
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__downScales);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__downScales), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000255 RID: 597 RVA: 0x0000C968 File Offset: 0x0000AB68
		// (set) Token: 0x06000256 RID: 598 RVA: 0x0000C99C File Offset: 0x0000AB9C
		public unsafe Il2CppStringArray _outputType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__outputType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__outputType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000257 RID: 599 RVA: 0x0000C9C4 File Offset: 0x0000ABC4
		// (set) Token: 0x06000258 RID: 600 RVA: 0x0000C9EC File Offset: 0x0000ABEC
		public unsafe int _downScaleIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__downScaleIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__downScaleIndex)) = value;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0000CA10 File Offset: 0x0000AC10
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0000CA44 File Offset: 0x0000AC44
		public unsafe GUIStyle _tintableBox
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__tintableBox);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__tintableBox), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0000CA6C File Offset: 0x0000AC6C
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0000CA94 File Offset: 0x0000AC94
		public unsafe Vector2 _videoPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__videoPos)) = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600025D RID: 605 RVA: 0x0000CAB8 File Offset: 0x0000ACB8
		// (set) Token: 0x0600025E RID: 606 RVA: 0x0000CAE0 File Offset: 0x0000ACE0
		public unsafe Vector2 _audioPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioPos)) = value;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600025F RID: 607 RVA: 0x0000CB04 File Offset: 0x0000AD04
		// (set) Token: 0x06000260 RID: 608 RVA: 0x0000CB2C File Offset: 0x0000AD2C
		public unsafe Vector2 _audioCodecPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__audioCodecPos)) = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000CB50 File Offset: 0x0000AD50
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000CB78 File Offset: 0x0000AD78
		public unsafe Vector2 _imageCodecPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__imageCodecPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__imageCodecPos)) = value;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000CBC4 File Offset: 0x0000ADC4
		public unsafe long _lastFileSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastFileSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastFileSize)) = value;
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000CBE8 File Offset: 0x0000ADE8
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000CC10 File Offset: 0x0000AE10
		public unsafe uint _lastEncodedMinutes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedMinutes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedMinutes)) = value;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000CC34 File Offset: 0x0000AE34
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		public unsafe uint _lastEncodedSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedSeconds)) = value;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000CC80 File Offset: 0x0000AE80
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		public unsafe uint _lastEncodedFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureGUI.NativeFieldInfoPtr__lastEncodedFrame)) = value;
			}
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr__movieCapture;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr__showUI;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr__whenRecordingAutoHideUI;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeFieldInfoPtr__guiSkin;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr_CommonFrameRateNames;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeFieldInfoPtr_CommonFrameRateValues;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeFieldInfoPtr__shownSection;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecNames;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecNames;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeFieldInfoPtr__videoCodecConfigurable;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecConfigurable;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeFieldInfoPtr__audioDeviceNames;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeFieldInfoPtr__downScales;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeFieldInfoPtr__outputType;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeFieldInfoPtr__downScaleIndex;

		// Token: 0x04000192 RID: 402
		private static readonly IntPtr NativeFieldInfoPtr__tintableBox;

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr__videoPos;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr__audioPos;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeFieldInfoPtr__audioCodecPos;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeFieldInfoPtr__imageCodecPos;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeFieldInfoPtr__lastFileSize;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeFieldInfoPtr__lastEncodedMinutes;

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr__lastEncodedSeconds;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr__lastEncodedFrame;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeMethodInfoPtr_get_MovieCapture_Public_get_CaptureBase_0;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeMethodInfoPtr_set_MovieCapture_Public_set_Void_CaptureBase_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeMethodInfoPtr_get_HideUiWhenRecording_Public_get_Boolean_0;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeMethodInfoPtr_set_HideUiWhenRecording_Public_set_Void_Boolean_0;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowUI_Public_get_Boolean_0;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeMethodInfoPtr_set_ShowUI_Public_set_Void_Boolean_0;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeMethodInfoPtr_CreateGUI_Private_Void_0;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeMethodInfoPtr_MyWindow_Private_Void_Int32_0;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeMethodInfoPtr_GUI_RecordingStatus_Private_Void_0;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeMethodInfoPtr_DrawPauseResumeButtons_Private_Void_0;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeMethodInfoPtr_DrawGuiField_Private_Void_String_String_0;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Private_Void_0;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Private_Void_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeMethodInfoPtr_CancelCapture_Private_Void_0;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeMethodInfoPtr_ResumeCapture_Private_Void_0;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeMethodInfoPtr_PauseCapture_Private_Void_0;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200001B RID: 27
		public enum Section
		{
			// Token: 0x040001B0 RID: 432
			None,
			// Token: 0x040001B1 RID: 433
			VideoCodecs,
			// Token: 0x040001B2 RID: 434
			AudioCodecs,
			// Token: 0x040001B3 RID: 435
			AudioInputDevices,
			// Token: 0x040001B4 RID: 436
			ImageCodecs
		}
	}
}
