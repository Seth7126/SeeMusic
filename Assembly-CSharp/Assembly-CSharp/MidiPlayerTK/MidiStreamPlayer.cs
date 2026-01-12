using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x020003F2 RID: 1010
	public class MidiStreamPlayer : MidiSynth
	{
		// Token: 0x0600B533 RID: 46387 RVA: 0x003C0400 File Offset: 0x003BE600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B534 RID: 46388 RVA: 0x003C0444 File Offset: 0x003BE644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429092, XrefRangeEnd = 429093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B535 RID: 46389 RVA: 0x003C0488 File Offset: 0x003BE688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 429100, RefRangeEnd = 429101, XrefRangeStart = 429093, XrefRangeEnd = 429100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StartMidiStream()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StartMidiStream_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B536 RID: 46390 RVA: 0x003C04CC File Offset: 0x003BE6CC
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 429152, RefRangeEnd = 429166, XrefRangeStart = 429101, XrefRangeEnd = 429152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayEvent(MPTKEvent mptkEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B537 RID: 46391 RVA: 0x003C0528 File Offset: 0x003BE728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429166, XrefRangeEnd = 429218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayEvent(List<MPTKEvent> mptkEvents)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mptkEvents);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B538 RID: 46392 RVA: 0x003C0584 File Offset: 0x003BE784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429218, XrefRangeEnd = 429224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> TheadPlay(MPTKEvent evnt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evnt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B539 RID: 46393 RVA: 0x003C05F4 File Offset: 0x003BE7F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 429230, RefRangeEnd = 429233, XrefRangeStart = 429224, XrefRangeEnd = 429230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<float> TheadPlay(List<MPTKEvent> events)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(events);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<float>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B53A RID: 46394 RVA: 0x003C0664 File Offset: 0x003BE864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429233, XrefRangeEnd = 429247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StopEvent(MPTKEvent mptkEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StopEvent_Public_Void_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B53B RID: 46395 RVA: 0x003C06C0 File Offset: 0x003BE8C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429247, XrefRangeEnd = 429253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B53C RID: 46396 RVA: 0x003C0704 File Offset: 0x003BE904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429253, XrefRangeEnd = 429260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayPitchWheelChange(int channel, float pitchWheel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pitchWheel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayPitchWheelChange_Public_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B53D RID: 46397 RVA: 0x003C076C File Offset: 0x003BE96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429260, XrefRangeEnd = 429279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_PlayPitchWheelSensitivity(int channel, int sensitivity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sensitivity;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayPitchWheelSensitivity_Public_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170022B2 RID: 8882
		// (get) Token: 0x0600B53E RID: 46398 RVA: 0x003C07D4 File Offset: 0x003BE9D4
		public unsafe string MPTK_RangeName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429279, XrefRangeEnd = 429280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_get_MPTK_RangeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170022B3 RID: 8883
		// (get) Token: 0x0600B53F RID: 46399 RVA: 0x003C0820 File Offset: 0x003BEA20
		// (set) Token: 0x0600B540 RID: 46400 RVA: 0x003C0870 File Offset: 0x003BEA70
		public unsafe int MPTK_RangeSelected
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_get_MPTK_RangeSelected_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429280, XrefRangeEnd = 429282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_set_MPTK_RangeSelected_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600B541 RID: 46401 RVA: 0x003C08C4 File Offset: 0x003BEAC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429282, XrefRangeEnd = 429345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKChordBuilder MPTK_PlayChordFromRange(MPTKChordBuilder chord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chord);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayChordFromRange_Public_MPTKChordBuilder_MPTKChordBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKChordBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600B542 RID: 46402 RVA: 0x003C0934 File Offset: 0x003BEB34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429345, XrefRangeEnd = 429406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKChordBuilder MPTK_PlayChordFromLib(MPTKChordBuilder chord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chord);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayChordFromLib_Public_MPTKChordBuilder_MPTKChordBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKChordBuilder>(intPtr3) : null;
			}
		}

		// Token: 0x0600B543 RID: 46403 RVA: 0x003C09A4 File Offset: 0x003BEBA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429406, XrefRangeEnd = 429434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_StopChord(MPTKChordBuilder chord)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chord);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StopChord_Public_Void_MPTKChordBuilder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B544 RID: 46404 RVA: 0x003C0A00 File Offset: 0x003BEC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429434, XrefRangeEnd = 429438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiStreamPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B545 RID: 46405 RVA: 0x003C0A4C File Offset: 0x003BEC4C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiStreamPlayer()
		{
			Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiStreamPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr);
			MidiStreamPlayer.NativeFieldInfoPtr_localMaxDistance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "localMaxDistance");
			MidiStreamPlayer.NativeFieldInfoPtr_MPTK_LogChord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "MPTK_LogChord");
			MidiStreamPlayer.NativeFieldInfoPtr_currentGammeIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "currentGammeIndex");
			MidiStreamPlayer.NativeFieldInfoPtr_range = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "range");
			MidiStreamPlayer.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692154);
			MidiStreamPlayer.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692155);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StartMidiStream_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692156);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692157);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692158);
			MidiStreamPlayer.NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692159);
			MidiStreamPlayer.NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692160);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StopEvent_Public_Void_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692161);
			MidiStreamPlayer.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692162);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayPitchWheelChange_Public_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692163);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayPitchWheelSensitivity_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692164);
			MidiStreamPlayer.NativeMethodInfoPtr_get_MPTK_RangeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692165);
			MidiStreamPlayer.NativeMethodInfoPtr_get_MPTK_RangeSelected_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692166);
			MidiStreamPlayer.NativeMethodInfoPtr_set_MPTK_RangeSelected_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692167);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayChordFromRange_Public_MPTKChordBuilder_MPTKChordBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692168);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_PlayChordFromLib_Public_MPTKChordBuilder_MPTKChordBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692169);
			MidiStreamPlayer.NativeMethodInfoPtr_MPTK_StopChord_Public_Void_MPTKChordBuilder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692170);
			MidiStreamPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, 100692171);
		}

		// Token: 0x0600B546 RID: 46406 RVA: 0x0007A6F8 File Offset: 0x000788F8
		public MidiStreamPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170022AE RID: 8878
		// (get) Token: 0x0600B547 RID: 46407 RVA: 0x003C0C34 File Offset: 0x003BEE34
		// (set) Token: 0x0600B548 RID: 46408 RVA: 0x003C0C5C File Offset: 0x003BEE5C
		public unsafe float localMaxDistance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_localMaxDistance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_localMaxDistance)) = value;
			}
		}

		// Token: 0x170022AF RID: 8879
		// (get) Token: 0x0600B549 RID: 46409 RVA: 0x003C0C80 File Offset: 0x003BEE80
		// (set) Token: 0x0600B54A RID: 46410 RVA: 0x003C0CA8 File Offset: 0x003BEEA8
		public unsafe bool MPTK_LogChord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_MPTK_LogChord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_MPTK_LogChord)) = value;
			}
		}

		// Token: 0x170022B0 RID: 8880
		// (get) Token: 0x0600B54B RID: 46411 RVA: 0x003C0CCC File Offset: 0x003BEECC
		// (set) Token: 0x0600B54C RID: 46412 RVA: 0x003C0CF4 File Offset: 0x003BEEF4
		public unsafe int currentGammeIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_currentGammeIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_currentGammeIndex)) = value;
			}
		}

		// Token: 0x170022B1 RID: 8881
		// (get) Token: 0x0600B54D RID: 46413 RVA: 0x003C0D18 File Offset: 0x003BEF18
		// (set) Token: 0x0600B54E RID: 46414 RVA: 0x003C0D4C File Offset: 0x003BEF4C
		public unsafe MPTKRangeLib range
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_range);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKRangeLib>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer.NativeFieldInfoPtr_range), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400932E RID: 37678
		private static readonly IntPtr NativeFieldInfoPtr_localMaxDistance;

		// Token: 0x0400932F RID: 37679
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LogChord;

		// Token: 0x04009330 RID: 37680
		private static readonly IntPtr NativeFieldInfoPtr_currentGammeIndex;

		// Token: 0x04009331 RID: 37681
		private static readonly IntPtr NativeFieldInfoPtr_range;

		// Token: 0x04009332 RID: 37682
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04009333 RID: 37683
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04009334 RID: 37684
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StartMidiStream_Public_Void_0;

		// Token: 0x04009335 RID: 37685
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_MPTKEvent_0;

		// Token: 0x04009336 RID: 37686
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayEvent_Public_Void_List_1_MPTKEvent_0;

		// Token: 0x04009337 RID: 37687
		private static readonly IntPtr NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_MPTKEvent_0;

		// Token: 0x04009338 RID: 37688
		private static readonly IntPtr NativeMethodInfoPtr_TheadPlay_Private_IEnumerator_1_Single_List_1_MPTKEvent_0;

		// Token: 0x04009339 RID: 37689
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StopEvent_Public_Void_MPTKEvent_0;

		// Token: 0x0400933A RID: 37690
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x0400933B RID: 37691
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayPitchWheelChange_Public_Void_Int32_Single_0;

		// Token: 0x0400933C RID: 37692
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayPitchWheelSensitivity_Public_Void_Int32_Int32_0;

		// Token: 0x0400933D RID: 37693
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_RangeName_Public_get_String_0;

		// Token: 0x0400933E RID: 37694
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_RangeSelected_Public_get_Int32_0;

		// Token: 0x0400933F RID: 37695
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_RangeSelected_Public_set_Void_Int32_0;

		// Token: 0x04009340 RID: 37696
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayChordFromRange_Public_MPTKChordBuilder_MPTKChordBuilder_0;

		// Token: 0x04009341 RID: 37697
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_PlayChordFromLib_Public_MPTKChordBuilder_MPTKChordBuilder_0;

		// Token: 0x04009342 RID: 37698
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_StopChord_Public_Void_MPTKChordBuilder_0;

		// Token: 0x04009343 RID: 37699
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020003F3 RID: 1011
		[ObfuscatedName("MidiPlayerTK.MidiStreamPlayer/<TheadPlay>d__5")]
		public sealed class _TheadPlay_d__5 : Object
		{
			// Token: 0x0600B54F RID: 46415 RVA: 0x003C0D74 File Offset: 0x003BEF74
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TheadPlay_d__5(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600B550 RID: 46416 RVA: 0x003C0DD4 File Offset: 0x003BEFD4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600B551 RID: 46417 RVA: 0x003C0E18 File Offset: 0x003BF018
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429059, XrefRangeEnd = 429064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170022B8 RID: 8888
			// (get) Token: 0x0600B552 RID: 46418 RVA: 0x003C0E68 File Offset: 0x003BF068
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600B553 RID: 46419 RVA: 0x003C0EB8 File Offset: 0x003BF0B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429064, XrefRangeEnd = 429070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170022B9 RID: 8889
			// (get) Token: 0x0600B554 RID: 46420 RVA: 0x003C0EFC File Offset: 0x003BF0FC
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429070, XrefRangeEnd = 429073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600B555 RID: 46421 RVA: 0x003C0F54 File Offset: 0x003BF154
			// Note: this type is marked as 'beforefieldinit'.
			static _TheadPlay_d__5()
			{
				Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "<TheadPlay>d__5");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr);
				MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, "<>1__state");
				MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, "<>2__current");
				MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_evnt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, "evnt");
				MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, "<>4__this");
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692172);
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692173);
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692174);
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692175);
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692176);
				MidiStreamPlayer._TheadPlay_d__5.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__5>.NativeClassPtr, 100692177);
			}

			// Token: 0x0600B556 RID: 46422 RVA: 0x00003C40 File Offset: 0x00001E40
			public _TheadPlay_d__5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170022B4 RID: 8884
			// (get) Token: 0x0600B557 RID: 46423 RVA: 0x003C1048 File Offset: 0x003BF248
			// (set) Token: 0x0600B558 RID: 46424 RVA: 0x003C1070 File Offset: 0x003BF270
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170022B5 RID: 8885
			// (get) Token: 0x0600B559 RID: 46425 RVA: 0x003C1094 File Offset: 0x003BF294
			// (set) Token: 0x0600B55A RID: 46426 RVA: 0x003C10BC File Offset: 0x003BF2BC
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x170022B6 RID: 8886
			// (get) Token: 0x0600B55B RID: 46427 RVA: 0x003C10E0 File Offset: 0x003BF2E0
			// (set) Token: 0x0600B55C RID: 46428 RVA: 0x003C1114 File Offset: 0x003BF314
			public unsafe MPTKEvent evnt
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_evnt);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_evnt), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170022B7 RID: 8887
			// (get) Token: 0x0600B55D RID: 46429 RVA: 0x003C113C File Offset: 0x003BF33C
			// (set) Token: 0x0600B55E RID: 46430 RVA: 0x003C1170 File Offset: 0x003BF370
			public unsafe MidiStreamPlayer field_Public_MidiStreamPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiStreamPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__5.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04009344 RID: 37700
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04009345 RID: 37701
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04009346 RID: 37702
			private static readonly IntPtr NativeFieldInfoPtr_evnt;

			// Token: 0x04009347 RID: 37703
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0;

			// Token: 0x04009348 RID: 37704
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04009349 RID: 37705
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400934A RID: 37706
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400934B RID: 37707
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x0400934C RID: 37708
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400934D RID: 37709
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020003F4 RID: 1012
		[ObfuscatedName("MidiPlayerTK.MidiStreamPlayer/<TheadPlay>d__6")]
		public sealed class _TheadPlay_d__6 : Object
		{
			// Token: 0x0600B55F RID: 46431 RVA: 0x003C1198 File Offset: 0x003BF398
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TheadPlay_d__6(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600B560 RID: 46432 RVA: 0x003C11F8 File Offset: 0x003BF3F8
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600B561 RID: 46433 RVA: 0x003C123C File Offset: 0x003BF43C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429073, XrefRangeEnd = 429083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170022BE RID: 8894
			// (get) Token: 0x0600B562 RID: 46434 RVA: 0x003C128C File Offset: 0x003BF48C
			public unsafe float System.Collections.Generic.IEnumerator<System.Single>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600B563 RID: 46435 RVA: 0x003C12DC File Offset: 0x003BF4DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429083, XrefRangeEnd = 429089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170022BF RID: 8895
			// (get) Token: 0x0600B564 RID: 46436 RVA: 0x003C1320 File Offset: 0x003BF520
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 429089, XrefRangeEnd = 429092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600B565 RID: 46437 RVA: 0x003C1378 File Offset: 0x003BF578
			// Note: this type is marked as 'beforefieldinit'.
			static _TheadPlay_d__6()
			{
				Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiStreamPlayer>.NativeClassPtr, "<TheadPlay>d__6");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr);
				MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, "<>1__state");
				MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, "<>2__current");
				MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, "events");
				MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, "<>4__this");
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692178);
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692179);
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692180);
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692181);
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692182);
				MidiStreamPlayer._TheadPlay_d__6.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiStreamPlayer._TheadPlay_d__6>.NativeClassPtr, 100692183);
			}

			// Token: 0x0600B566 RID: 46438 RVA: 0x00003C40 File Offset: 0x00001E40
			public _TheadPlay_d__6(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170022BA RID: 8890
			// (get) Token: 0x0600B567 RID: 46439 RVA: 0x003C146C File Offset: 0x003BF66C
			// (set) Token: 0x0600B568 RID: 46440 RVA: 0x003C1494 File Offset: 0x003BF694
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170022BB RID: 8891
			// (get) Token: 0x0600B569 RID: 46441 RVA: 0x003C14B8 File Offset: 0x003BF6B8
			// (set) Token: 0x0600B56A RID: 46442 RVA: 0x003C14E0 File Offset: 0x003BF6E0
			public unsafe float field_Private_Single_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Single_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Private_Single_0)) = value;
				}
			}

			// Token: 0x170022BC RID: 8892
			// (get) Token: 0x0600B56B RID: 46443 RVA: 0x003C1504 File Offset: 0x003BF704
			// (set) Token: 0x0600B56C RID: 46444 RVA: 0x003C1538 File Offset: 0x003BF738
			public unsafe List<MPTKEvent> events
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_events);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_events), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170022BD RID: 8893
			// (get) Token: 0x0600B56D RID: 46445 RVA: 0x003C1560 File Offset: 0x003BF760
			// (set) Token: 0x0600B56E RID: 46446 RVA: 0x003C1594 File Offset: 0x003BF794
			public unsafe MidiStreamPlayer field_Public_MidiStreamPlayer_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiStreamPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiStreamPlayer._TheadPlay_d__6.NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400934E RID: 37710
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400934F RID: 37711
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

			// Token: 0x04009350 RID: 37712
			private static readonly IntPtr NativeFieldInfoPtr_events;

			// Token: 0x04009351 RID: 37713
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MidiStreamPlayer_0;

			// Token: 0x04009352 RID: 37714
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04009353 RID: 37715
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009354 RID: 37716
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04009355 RID: 37717
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Single__get_Current_Private_Virtual_Final_New_get_Single_0;

			// Token: 0x04009356 RID: 37718
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04009357 RID: 37719
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
