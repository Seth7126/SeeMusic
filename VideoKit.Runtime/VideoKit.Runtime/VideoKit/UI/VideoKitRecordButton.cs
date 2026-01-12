using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace VideoKit.UI
{
	// Token: 0x0200002E RID: 46
	public sealed class VideoKitRecordButton : MonoBehaviour
	{
		// Token: 0x060001E4 RID: 484 RVA: 0x00009FA0 File Offset: 0x000081A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110310, XrefRangeEnd = 1110317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00009FE4 File Offset: 0x000081E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110317, XrefRangeEnd = 1110321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000A028 File Offset: 0x00008228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110321, XrefRangeEnd = 1110324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000A06C File Offset: 0x0000826C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Zero()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_Zero_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000A0B0 File Offset: 0x000082B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110324, XrefRangeEnd = 1110329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Countdown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_Countdown_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000A108 File Offset: 0x00008308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110329, XrefRangeEnd = 1110335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_StartRecording_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000A14C File Offset: 0x0000834C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110335, XrefRangeEnd = 1110341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopRecording()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_StopRecording_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000A190 File Offset: 0x00008390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110341, XrefRangeEnd = 1110348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000A1EC File Offset: 0x000083EC
		[CallerCount(0)]
		public unsafe void UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000A248 File Offset: 0x00008448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110348, XrefRangeEnd = 1110349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitRecordButton()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000A294 File Offset: 0x00008494
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitRecordButton()
		{
			Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.UI", "VideoKitRecordButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr);
			VideoKitRecordButton.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "recorder");
			VideoKitRecordButton.NativeFieldInfoPtr_maxDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "maxDuration");
			VideoKitRecordButton.NativeFieldInfoPtr_countdown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "countdown");
			VideoKitRecordButton.NativeFieldInfoPtr_OnStartRecording = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "OnStartRecording");
			VideoKitRecordButton.NativeFieldInfoPtr_OnStopRecording = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "OnStopRecording");
			VideoKitRecordButton.NativeFieldInfoPtr_button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "button");
			VideoKitRecordButton.NativeFieldInfoPtr_touch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "touch");
			VideoKitRecordButton.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663447);
			VideoKitRecordButton.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663448);
			VideoKitRecordButton.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663449);
			VideoKitRecordButton.NativeMethodInfoPtr_Zero_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663450);
			VideoKitRecordButton.NativeMethodInfoPtr_Countdown_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663451);
			VideoKitRecordButton.NativeMethodInfoPtr_StartRecording_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663452);
			VideoKitRecordButton.NativeMethodInfoPtr_StopRecording_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663453);
			VideoKitRecordButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663454);
			VideoKitRecordButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663455);
			VideoKitRecordButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, 100663456);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00005DA7 File Offset: 0x00003FA7
		public VideoKitRecordButton(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000A418 File Offset: 0x00008618
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000A44C File Offset: 0x0000864C
		public unsafe VideoKitRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000A474 File Offset: 0x00008674
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000A49C File Offset: 0x0000869C
		public unsafe float maxDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_maxDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_maxDuration)) = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000A4C0 File Offset: 0x000086C0
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000A4F4 File Offset: 0x000086F4
		public unsafe Image countdown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_countdown);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_countdown), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000A51C File Offset: 0x0000871C
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000A550 File Offset: 0x00008750
		public unsafe UnityEvent OnStartRecording
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_OnStartRecording);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_OnStartRecording), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000A578 File Offset: 0x00008778
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000A5AC File Offset: 0x000087AC
		public unsafe UnityEvent OnStopRecording
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_OnStopRecording);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_OnStopRecording), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000A5D4 File Offset: 0x000087D4
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000A608 File Offset: 0x00008808
		public unsafe Image button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000A630 File Offset: 0x00008830
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000A658 File Offset: 0x00008858
		public unsafe bool touch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_touch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton.NativeFieldInfoPtr_touch)) = value;
			}
		}

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeFieldInfoPtr_maxDuration;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_countdown;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeFieldInfoPtr_OnStartRecording;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeFieldInfoPtr_OnStopRecording;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeFieldInfoPtr_button;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeFieldInfoPtr_touch;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400018A RID: 394
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400018B RID: 395
		private static readonly IntPtr NativeMethodInfoPtr_Zero_Private_Void_0;

		// Token: 0x0400018C RID: 396
		private static readonly IntPtr NativeMethodInfoPtr_Countdown_Private_IEnumerator_0;

		// Token: 0x0400018D RID: 397
		private static readonly IntPtr NativeMethodInfoPtr_StartRecording_Private_Void_0;

		// Token: 0x0400018E RID: 398
		private static readonly IntPtr NativeMethodInfoPtr_StopRecording_Private_Void_0;

		// Token: 0x0400018F RID: 399
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000190 RID: 400
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04000191 RID: 401
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002F RID: 47
		[ObfuscatedName("VideoKit.UI.VideoKitRecordButton/<Countdown>d__11")]
		public sealed class _Countdown_d__11 : global::Il2CppSystem.Object
		{
			// Token: 0x060001FE RID: 510 RVA: 0x0000A67C File Offset: 0x0000887C
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Countdown_d__11(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060001FF RID: 511 RVA: 0x0000A6DC File Offset: 0x000088DC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000200 RID: 512 RVA: 0x0000A720 File Offset: 0x00008920
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110248, XrefRangeEnd = 1110261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x06000201 RID: 513 RVA: 0x0000A770 File Offset: 0x00008970
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000202 RID: 514 RVA: 0x0000A7C8 File Offset: 0x000089C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110261, XrefRangeEnd = 1110267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000203 RID: 515 RVA: 0x0000A80C File Offset: 0x00008A0C
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000204 RID: 516 RVA: 0x0000A864 File Offset: 0x00008A64
			// Note: this type is marked as 'beforefieldinit'.
			static _Countdown_d__11()
			{
				Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "<Countdown>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr);
				VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, "<>1__state");
				VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, "<>2__current");
				VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, "<>4__this");
				VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr__startTime_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, "<startTime>5__2");
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663457);
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663458);
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663459);
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663460);
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663461);
				VideoKitRecordButton._Countdown_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._Countdown_d__11>.NativeClassPtr, 100663462);
			}

			// Token: 0x06000205 RID: 517 RVA: 0x000030C0 File Offset: 0x000012C0
			public _Countdown_d__11(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000206 RID: 518 RVA: 0x0000A958 File Offset: 0x00008B58
			// (set) Token: 0x06000207 RID: 519 RVA: 0x0000A980 File Offset: 0x00008B80
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000208 RID: 520 RVA: 0x0000A9A4 File Offset: 0x00008BA4
			// (set) Token: 0x06000209 RID: 521 RVA: 0x0000A9D8 File Offset: 0x00008BD8
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x0600020A RID: 522 RVA: 0x0000AA00 File Offset: 0x00008C00
			// (set) Token: 0x0600020B RID: 523 RVA: 0x0000AA34 File Offset: 0x00008C34
			public unsafe VideoKitRecordButton field_Public_VideoKitRecordButton_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecordButton>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x0600020C RID: 524 RVA: 0x0000AA5C File Offset: 0x00008C5C
			// (set) Token: 0x0600020D RID: 525 RVA: 0x0000AA84 File Offset: 0x00008C84
			public unsafe float _startTime_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr__startTime_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._Countdown_d__11.NativeFieldInfoPtr__startTime_5__2)) = value;
				}
			}

			// Token: 0x04000192 RID: 402
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000193 RID: 403
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000194 RID: 404
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0;

			// Token: 0x04000195 RID: 405
			private static readonly IntPtr NativeFieldInfoPtr__startTime_5__2;

			// Token: 0x04000196 RID: 406
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000197 RID: 407
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000198 RID: 408
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000199 RID: 409
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400019A RID: 410
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400019B RID: 411
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000030 RID: 48
		[ObfuscatedName("VideoKit.UI.VideoKitRecordButton/<StartRecording>d__12")]
		public sealed class _StartRecording_d__12 : ValueType
		{
			// Token: 0x0600020E RID: 526 RVA: 0x0000AAA8 File Offset: 0x00008CA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110267, XrefRangeEnd = 1110293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._StartRecording_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000AAF0 File Offset: 0x00008CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._StartRecording_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000210 RID: 528 RVA: 0x0000AB50 File Offset: 0x00008D50
			// Note: this type is marked as 'beforefieldinit'.
			static _StartRecording_d__12()
			{
				Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "<StartRecording>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr);
				VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, "<>1__state");
				VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, "<>t__builder");
				VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, "<>4__this");
				VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, "<>u__1");
				VideoKitRecordButton._StartRecording_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, 100663463);
				VideoKitRecordButton._StartRecording_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr, 100663464);
			}

			// Token: 0x06000211 RID: 529 RVA: 0x000033EF File Offset: 0x000015EF
			public _StartRecording_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000212 RID: 530 RVA: 0x0000ABF3 File Offset: 0x00008DF3
			public _StartRecording_d__12()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecordButton._StartRecording_d__12>.NativeClassPtr))
			{
			}

			// Token: 0x170000A8 RID: 168
			// (get) Token: 0x06000213 RID: 531 RVA: 0x0000AC08 File Offset: 0x00008E08
			// (set) Token: 0x06000214 RID: 532 RVA: 0x0000AC30 File Offset: 0x00008E30
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000215 RID: 533 RVA: 0x0000AC54 File Offset: 0x00008E54
			// (set) Token: 0x06000216 RID: 534 RVA: 0x0000AC86 File Offset: 0x00008E86
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06000217 RID: 535 RVA: 0x0000ACBC File Offset: 0x00008EBC
			// (set) Token: 0x06000218 RID: 536 RVA: 0x0000ACF0 File Offset: 0x00008EF0
			public unsafe VideoKitRecordButton field_Public_VideoKitRecordButton_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecordButton>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AB RID: 171
			// (get) Token: 0x06000219 RID: 537 RVA: 0x0000AD18 File Offset: 0x00008F18
			// (set) Token: 0x0600021A RID: 538 RVA: 0x0000AD4A File Offset: 0x00008F4A
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StartRecording_d__12.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400019C RID: 412
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400019D RID: 413
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400019E RID: 414
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0;

			// Token: 0x0400019F RID: 415
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001A0 RID: 416
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001A1 RID: 417
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("VideoKit.UI.VideoKitRecordButton/<StopRecording>d__13")]
		public sealed class _StopRecording_d__13 : ValueType
		{
			// Token: 0x0600021B RID: 539 RVA: 0x0000AD80 File Offset: 0x00008F80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1110293, XrefRangeEnd = 1110310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._StopRecording_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600021C RID: 540 RVA: 0x0000ADC8 File Offset: 0x00008FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitRecordButton._StopRecording_d__13.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600021D RID: 541 RVA: 0x0000AE28 File Offset: 0x00009028
			// Note: this type is marked as 'beforefieldinit'.
			static _StopRecording_d__13()
			{
				Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitRecordButton>.NativeClassPtr, "<StopRecording>d__13");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr);
				VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, "<>1__state");
				VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, "<>t__builder");
				VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, "<>4__this");
				VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, "<>u__1");
				VideoKitRecordButton._StopRecording_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, 100663465);
				VideoKitRecordButton._StopRecording_d__13.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr, 100663466);
			}

			// Token: 0x0600021E RID: 542 RVA: 0x000033EF File Offset: 0x000015EF
			public _StopRecording_d__13(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600021F RID: 543 RVA: 0x0000AECB File Offset: 0x000090CB
			public _StopRecording_d__13()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitRecordButton._StopRecording_d__13>.NativeClassPtr))
			{
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x06000220 RID: 544 RVA: 0x0000AEE0 File Offset: 0x000090E0
			// (set) Token: 0x06000221 RID: 545 RVA: 0x0000AF08 File Offset: 0x00009108
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000222 RID: 546 RVA: 0x0000AF2C File Offset: 0x0000912C
			// (set) Token: 0x06000223 RID: 547 RVA: 0x0000AF5E File Offset: 0x0000915E
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000224 RID: 548 RVA: 0x0000AF94 File Offset: 0x00009194
			// (set) Token: 0x06000225 RID: 549 RVA: 0x0000AFC8 File Offset: 0x000091C8
			public unsafe VideoKitRecordButton field_Public_VideoKitRecordButton_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitRecordButton>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000226 RID: 550 RVA: 0x0000AFF0 File Offset: 0x000091F0
			// (set) Token: 0x06000227 RID: 551 RVA: 0x0000B022 File Offset: 0x00009222
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitRecordButton._StopRecording_d__13.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040001A2 RID: 418
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040001A3 RID: 419
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040001A4 RID: 420
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitRecordButton_0;

			// Token: 0x040001A5 RID: 421
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040001A6 RID: 422
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040001A7 RID: 423
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
