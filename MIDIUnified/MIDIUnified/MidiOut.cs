using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x020000A9 RID: 169
	public static class MidiOut : Object
	{
		// Token: 0x06000DFA RID: 3578 RVA: 0x0003F874 File Offset: 0x0003DA74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 951708, RefRangeEnd = 951711, XrefRangeStart = 951697, XrefRangeEnd = 951708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_ShortMessageEvent(ShortMessageEventHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Static_add_Void_ShortMessageEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0003F8C0 File Offset: 0x0003DAC0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 951722, RefRangeEnd = 951725, XrefRangeStart = 951711, XrefRangeEnd = 951722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_ShortMessageEvent(ShortMessageEventHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Static_rem_Void_ShortMessageEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0003F90C File Offset: 0x0003DB0C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 951729, RefRangeEnd = 951732, XrefRangeStart = 951725, XrefRangeEnd = 951729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SetInstrument(ProgramEnum anInstrument, ChannelEnum aChannel = ChannelEnum.C0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anInstrument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_ProgramEnum_ChannelEnum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0003F974 File Offset: 0x0003DB74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 951736, RefRangeEnd = 951738, XrefRangeStart = 951732, XrefRangeEnd = 951736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SetInstrument(int anInstrument, int aChannel = 0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anInstrument;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0003F9F0 File Offset: 0x0003DBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951738, XrefRangeEnd = 951785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitPercussion(bool all = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref all;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_InitPercussion_Public_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0003FA38 File Offset: 0x0003DC38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951785, XrefRangeEnd = 951786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SchedulePercussion(PercussionEnum aPercussion, int aVolume = 80, double scheduleTime = 0.0, bool absoluteDspTime = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aPercussion;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scheduleTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteDspTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0003FAC4 File Offset: 0x0003DCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951786, XrefRangeEnd = 951790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Percussion(PercussionEnum aPercussion, int aVolume = 80)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aPercussion;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_Percussion_Public_Static_Int32_PercussionEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0003FB2C File Offset: 0x0003DD2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951790, XrefRangeEnd = 951794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NoteDispatch(int aNoteIndex, float aDuration = 0f, float aDelay = 0f, int aVolume = 80, int aChannel = 0, int deviceId = -1, Action started = null, Action finished = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDuration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDelay;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(started);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(finished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_Int32_Single_Single_Int32_Int32_Int32_Action_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0003FC00 File Offset: 0x0003DE00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951794, XrefRangeEnd = 951801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void NoteDispatch(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, float aDuration = 0f, float aDelay = 0f, int aVolume = 80, ChannelEnum aChannel = ChannelEnum.C0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDuration;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDelay;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_NoteEnum_AccidentalEnum_OctaveEnum_Single_Single_Int32_ChannelEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0003FCCC File Offset: 0x0003DECC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 951808, RefRangeEnd = 951816, XrefRangeStart = 951801, XrefRangeEnd = 951808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NoteOn(int aNoteIndex, int aVolume = 80, int aChannel = 0, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteOn_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0003FD6C File Offset: 0x0003DF6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 951821, RefRangeEnd = 951822, XrefRangeStart = 951816, XrefRangeEnd = 951821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NoteOn(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, int aVolume = 80, ChannelEnum aChannel = ChannelEnum.C0, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aVolume;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteOn_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0003FE34 File Offset: 0x0003E034
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 951829, RefRangeEnd = 951835, XrefRangeStart = 951822, XrefRangeEnd = 951829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NoteOff(int aNoteIndex, int aChannel = 0, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteOff_Public_Static_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0003FEC0 File Offset: 0x0003E0C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 951840, RefRangeEnd = 951841, XrefRangeStart = 951835, XrefRangeEnd = 951840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NoteOff(NoteEnum aNote, AccidentalEnum anAccidental, OctaveEnum anOctave, ChannelEnum aChannel = ChannelEnum.C0, int deviceId = -1, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anAccidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anOctave;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_NoteOff_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0003FF74 File Offset: 0x0003E174
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 951848, RefRangeEnd = 951852, XrefRangeStart = 951841, XrefRangeEnd = 951848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Pedal(int aPedal, int aValue, int aChannel = 0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aPedal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_Pedal_Public_Static_Int32_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x00040000 File Offset: 0x0003E200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951852, XrefRangeEnd = 951857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Pedal(PedalEnum aPedal, int aValue, ChannelEnum aChannel = ChannelEnum.C0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aPedal;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_Pedal_Public_Static_Int32_PedalEnum_Int32_ChannelEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0004008C File Offset: 0x0003E28C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951857, XrefRangeEnd = 951868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendControl(ControllerEnum aControl, int aValue, ChannelEnum aChannel = ChannelEnum.C0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aControl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendControl_Public_Static_Int32_ControllerEnum_Int32_ChannelEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00040118 File Offset: 0x0003E318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951868, XrefRangeEnd = 951875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendControl(int aControl, int aValue, int aChannel = 0, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aControl;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendControl_Public_Static_Int32_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x000401A4 File Offset: 0x0003E3A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951875, XrefRangeEnd = 951889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ChannelSoundsOff(int aChannel, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_ChannelSoundsOff_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x000401FC File Offset: 0x0003E3FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951889, XrefRangeEnd = 951895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ChannelPedalsOff(int aChannel, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_ChannelPedalsOff_Public_Static_Void_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x00040254 File Offset: 0x0003E454
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 951919, RefRangeEnd = 951920, XrefRangeStart = 951895, XrefRangeEnd = 951919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AllPedalsOff(int deviceId = -1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_AllPedalsOff_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x000402A8 File Offset: 0x0003E4A8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 951930, RefRangeEnd = 951940, XrefRangeStart = 951920, XrefRangeEnd = 951930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AllSoundOff(int deviceId = -1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_AllSoundOff_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x000402FC File Offset: 0x0003E4FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 951947, RefRangeEnd = 951949, XrefRangeStart = 951940, XrefRangeEnd = 951947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ResetAllControllers(int deviceId = -1)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_ResetAllControllers_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x00040350 File Offset: 0x0003E550
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951949, XrefRangeEnd = 951953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendShortMessage(int aCommand, int aChannel, int aData1, int aData2, int deviceId, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00040404 File Offset: 0x0003E604
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 952027, RefRangeEnd = 952029, XrefRangeStart = 951953, XrefRangeEnd = 952027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IsInfiniteLoop(int aChannelCommand, int aData1, int aData2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannelCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_IsInfiniteLoop_Public_Static_Void_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00040470 File Offset: 0x0003E670
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 952073, RefRangeEnd = 952096, XrefRangeStart = 952029, XrefRangeEnd = 952073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendShortMessage(int aChannelCommand, int aData1, int aData2, int deviceId, bool editor = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannelCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref editor;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x00040510 File Offset: 0x0003E710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952096, XrefRangeEnd = 952103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SendData(Il2CppStructArray<byte> aData, int deviceId = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0004057C File Offset: 0x0003E77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952103, XrefRangeEnd = 952107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendString(string s, float masterVolume = 1f, int transposition = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref masterVolume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transposition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.NativeMethodInfoPtr_SendString_Public_Static_Void_String_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x000405EC File Offset: 0x0003E7EC
		// Note: this type is marked as 'beforefieldinit'.
		static MidiOut()
		{
			Il2CppClassPointerStore<MidiOut>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MidiOut");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOut>.NativeClassPtr);
			MidiOut.NativeFieldInfoPtr_channelMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "channelMask");
			MidiOut.NativeFieldInfoPtr_synthChannelMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "synthChannelMask");
			MidiOut.NativeFieldInfoPtr_fireMidiOutEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "fireMidiOutEvents");
			MidiOut.NativeFieldInfoPtr_lastMidiChannelCommand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "lastMidiChannelCommand");
			MidiOut.NativeFieldInfoPtr_lastMidiChannelData1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "lastMidiChannelData1");
			MidiOut.NativeFieldInfoPtr_lastMidiChannelData2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "lastMidiChannelData2");
			MidiOut.NativeFieldInfoPtr_lastMidiChannelInfinityCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "lastMidiChannelInfinityCounter");
			MidiOut.NativeFieldInfoPtr_applyChannelVolumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "applyChannelVolumes");
			MidiOut.NativeFieldInfoPtr_volumes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "volumes");
			MidiOut.NativeFieldInfoPtr_channelCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "channelCache");
			MidiOut.NativeFieldInfoPtr_muteMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "muteMessages");
			MidiOut.NativeFieldInfoPtr_ignoreProgramMessages = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "ignoreProgramMessages");
			MidiOut.NativeFieldInfoPtr_programEnums = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "programEnums");
			MidiOut.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "ShortMessageEvent");
			MidiOut.NativeFieldInfoPtr_ignorePitchBend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "ignorePitchBend");
			MidiOut.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Static_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664727);
			MidiOut.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Static_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664728);
			MidiOut.NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_ProgramEnum_ChannelEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664729);
			MidiOut.NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664730);
			MidiOut.NativeMethodInfoPtr_InitPercussion_Public_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664731);
			MidiOut.NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664732);
			MidiOut.NativeMethodInfoPtr_Percussion_Public_Static_Int32_PercussionEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664733);
			MidiOut.NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_Int32_Single_Single_Int32_Int32_Int32_Action_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664734);
			MidiOut.NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_NoteEnum_AccidentalEnum_OctaveEnum_Single_Single_Int32_ChannelEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664735);
			MidiOut.NativeMethodInfoPtr_NoteOn_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664736);
			MidiOut.NativeMethodInfoPtr_NoteOn_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664737);
			MidiOut.NativeMethodInfoPtr_NoteOff_Public_Static_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664738);
			MidiOut.NativeMethodInfoPtr_NoteOff_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664739);
			MidiOut.NativeMethodInfoPtr_Pedal_Public_Static_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664740);
			MidiOut.NativeMethodInfoPtr_Pedal_Public_Static_Int32_PedalEnum_Int32_ChannelEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664741);
			MidiOut.NativeMethodInfoPtr_SendControl_Public_Static_Int32_ControllerEnum_Int32_ChannelEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664742);
			MidiOut.NativeMethodInfoPtr_SendControl_Public_Static_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664743);
			MidiOut.NativeMethodInfoPtr_ChannelSoundsOff_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664744);
			MidiOut.NativeMethodInfoPtr_ChannelPedalsOff_Public_Static_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664745);
			MidiOut.NativeMethodInfoPtr_AllPedalsOff_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664746);
			MidiOut.NativeMethodInfoPtr_AllSoundOff_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664747);
			MidiOut.NativeMethodInfoPtr_ResetAllControllers_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664748);
			MidiOut.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664749);
			MidiOut.NativeMethodInfoPtr_IsInfiniteLoop_Public_Static_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664750);
			MidiOut.NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664751);
			MidiOut.NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664752);
			MidiOut.NativeMethodInfoPtr_SendString_Public_Static_Void_String_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, 100664753);
		}

		// Token: 0x06000E16 RID: 3606 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiOut(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00040964 File Offset: 0x0003EB64
		// (set) Token: 0x06000E18 RID: 3608 RVA: 0x00040982 File Offset: 0x0003EB82
		public unsafe static int channelMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_channelMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_channelMask, (void*)(&value));
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x00040994 File Offset: 0x0003EB94
		// (set) Token: 0x06000E1A RID: 3610 RVA: 0x000409B2 File Offset: 0x0003EBB2
		public unsafe static int synthChannelMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_synthChannelMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_synthChannelMask, (void*)(&value));
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x000409C4 File Offset: 0x0003EBC4
		// (set) Token: 0x06000E1C RID: 3612 RVA: 0x000409E2 File Offset: 0x0003EBE2
		public unsafe static bool fireMidiOutEvents
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_fireMidiOutEvents, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_fireMidiOutEvents, (void*)(&value));
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x000409F4 File Offset: 0x0003EBF4
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x00040A12 File Offset: 0x0003EC12
		public unsafe static int lastMidiChannelCommand
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelCommand, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelCommand, (void*)(&value));
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00040A24 File Offset: 0x0003EC24
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00040A42 File Offset: 0x0003EC42
		public unsafe static int lastMidiChannelData1
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelData1, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelData1, (void*)(&value));
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00040A54 File Offset: 0x0003EC54
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x00040A72 File Offset: 0x0003EC72
		public unsafe static int lastMidiChannelData2
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelData2, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelData2, (void*)(&value));
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000E23 RID: 3619 RVA: 0x00040A84 File Offset: 0x0003EC84
		// (set) Token: 0x06000E24 RID: 3620 RVA: 0x00040AA2 File Offset: 0x0003ECA2
		public unsafe static int lastMidiChannelInfinityCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelInfinityCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_lastMidiChannelInfinityCounter, (void*)(&value));
			}
		}

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x00040AB4 File Offset: 0x0003ECB4
		// (set) Token: 0x06000E26 RID: 3622 RVA: 0x00040AD2 File Offset: 0x0003ECD2
		public unsafe static bool applyChannelVolumes
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_applyChannelVolumes, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_applyChannelVolumes, (void*)(&value));
			}
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06000E27 RID: 3623 RVA: 0x00040AE4 File Offset: 0x0003ECE4
		// (set) Token: 0x06000E28 RID: 3624 RVA: 0x00040B0F File Offset: 0x0003ED0F
		public unsafe static Il2CppStructArray<float> volumes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_volumes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_volumes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06000E29 RID: 3625 RVA: 0x00040B24 File Offset: 0x0003ED24
		// (set) Token: 0x06000E2A RID: 3626 RVA: 0x00040B4F File Offset: 0x0003ED4F
		public unsafe static Il2CppReferenceArray<MidiOut.ChannelCache> channelCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_channelCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<MidiOut.ChannelCache>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_channelCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00040B64 File Offset: 0x0003ED64
		// (set) Token: 0x06000E2C RID: 3628 RVA: 0x00040B82 File Offset: 0x0003ED82
		public unsafe static bool muteMessages
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_muteMessages, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_muteMessages, (void*)(&value));
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00040B94 File Offset: 0x0003ED94
		// (set) Token: 0x06000E2E RID: 3630 RVA: 0x00040BB2 File Offset: 0x0003EDB2
		public unsafe static bool ignoreProgramMessages
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_ignoreProgramMessages, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_ignoreProgramMessages, (void*)(&value));
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x00040BC4 File Offset: 0x0003EDC4
		// (set) Token: 0x06000E30 RID: 3632 RVA: 0x00040BEF File Offset: 0x0003EDEF
		public unsafe static Il2CppStructArray<ProgramEnum> programEnums
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_programEnums, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ProgramEnum>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_programEnums, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00040C04 File Offset: 0x0003EE04
		// (set) Token: 0x06000E32 RID: 3634 RVA: 0x00040C2F File Offset: 0x0003EE2F
		public unsafe static ShortMessageEventHandler ShortMessageEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_ShortMessageEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_ShortMessageEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00040C44 File Offset: 0x0003EE44
		// (set) Token: 0x06000E34 RID: 3636 RVA: 0x00040C62 File Offset: 0x0003EE62
		public unsafe static bool ignorePitchBend
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MidiOut.NativeFieldInfoPtr_ignorePitchBend, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiOut.NativeFieldInfoPtr_ignorePitchBend, (void*)(&value));
			}
		}

		// Token: 0x04000B38 RID: 2872
		private static readonly IntPtr NativeFieldInfoPtr_channelMask;

		// Token: 0x04000B39 RID: 2873
		private static readonly IntPtr NativeFieldInfoPtr_synthChannelMask;

		// Token: 0x04000B3A RID: 2874
		private static readonly IntPtr NativeFieldInfoPtr_fireMidiOutEvents;

		// Token: 0x04000B3B RID: 2875
		private static readonly IntPtr NativeFieldInfoPtr_lastMidiChannelCommand;

		// Token: 0x04000B3C RID: 2876
		private static readonly IntPtr NativeFieldInfoPtr_lastMidiChannelData1;

		// Token: 0x04000B3D RID: 2877
		private static readonly IntPtr NativeFieldInfoPtr_lastMidiChannelData2;

		// Token: 0x04000B3E RID: 2878
		private static readonly IntPtr NativeFieldInfoPtr_lastMidiChannelInfinityCounter;

		// Token: 0x04000B3F RID: 2879
		private static readonly IntPtr NativeFieldInfoPtr_applyChannelVolumes;

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeFieldInfoPtr_volumes;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeFieldInfoPtr_channelCache;

		// Token: 0x04000B42 RID: 2882
		private static readonly IntPtr NativeFieldInfoPtr_muteMessages;

		// Token: 0x04000B43 RID: 2883
		private static readonly IntPtr NativeFieldInfoPtr_ignoreProgramMessages;

		// Token: 0x04000B44 RID: 2884
		private static readonly IntPtr NativeFieldInfoPtr_programEnums;

		// Token: 0x04000B45 RID: 2885
		private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

		// Token: 0x04000B46 RID: 2886
		private static readonly IntPtr NativeFieldInfoPtr_ignorePitchBend;

		// Token: 0x04000B47 RID: 2887
		private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Static_add_Void_ShortMessageEventHandler_0;

		// Token: 0x04000B48 RID: 2888
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Static_rem_Void_ShortMessageEventHandler_0;

		// Token: 0x04000B49 RID: 2889
		private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_ProgramEnum_ChannelEnum_0;

		// Token: 0x04000B4A RID: 2890
		private static readonly IntPtr NativeMethodInfoPtr_SetInstrument_Public_Static_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000B4B RID: 2891
		private static readonly IntPtr NativeMethodInfoPtr_InitPercussion_Public_Static_Void_Boolean_0;

		// Token: 0x04000B4C RID: 2892
		private static readonly IntPtr NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0;

		// Token: 0x04000B4D RID: 2893
		private static readonly IntPtr NativeMethodInfoPtr_Percussion_Public_Static_Int32_PercussionEnum_Int32_0;

		// Token: 0x04000B4E RID: 2894
		private static readonly IntPtr NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_Int32_Single_Single_Int32_Int32_Int32_Action_Action_0;

		// Token: 0x04000B4F RID: 2895
		private static readonly IntPtr NativeMethodInfoPtr_NoteDispatch_Public_Static_Void_NoteEnum_AccidentalEnum_OctaveEnum_Single_Single_Int32_ChannelEnum_Int32_0;

		// Token: 0x04000B50 RID: 2896
		private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000B51 RID: 2897
		private static readonly IntPtr NativeMethodInfoPtr_NoteOn_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_Int32_ChannelEnum_Int32_Boolean_0;

		// Token: 0x04000B52 RID: 2898
		private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Static_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000B53 RID: 2899
		private static readonly IntPtr NativeMethodInfoPtr_NoteOff_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_ChannelEnum_Int32_Boolean_0;

		// Token: 0x04000B54 RID: 2900
		private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Static_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000B55 RID: 2901
		private static readonly IntPtr NativeMethodInfoPtr_Pedal_Public_Static_Int32_PedalEnum_Int32_ChannelEnum_Int32_0;

		// Token: 0x04000B56 RID: 2902
		private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Static_Int32_ControllerEnum_Int32_ChannelEnum_Int32_0;

		// Token: 0x04000B57 RID: 2903
		private static readonly IntPtr NativeMethodInfoPtr_SendControl_Public_Static_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000B58 RID: 2904
		private static readonly IntPtr NativeMethodInfoPtr_ChannelSoundsOff_Public_Static_Void_Int32_Int32_0;

		// Token: 0x04000B59 RID: 2905
		private static readonly IntPtr NativeMethodInfoPtr_ChannelPedalsOff_Public_Static_Void_Int32_Int32_0;

		// Token: 0x04000B5A RID: 2906
		private static readonly IntPtr NativeMethodInfoPtr_AllPedalsOff_Public_Static_Int32_Int32_0;

		// Token: 0x04000B5B RID: 2907
		private static readonly IntPtr NativeMethodInfoPtr_AllSoundOff_Public_Static_Int32_Int32_0;

		// Token: 0x04000B5C RID: 2908
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllControllers_Public_Static_Int32_Int32_0;

		// Token: 0x04000B5D RID: 2909
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000B5E RID: 2910
		private static readonly IntPtr NativeMethodInfoPtr_IsInfiniteLoop_Public_Static_Void_Int32_Int32_Int32_0;

		// Token: 0x04000B5F RID: 2911
		private static readonly IntPtr NativeMethodInfoPtr_SendShortMessage_Public_Static_Int32_Int32_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000B60 RID: 2912
		private static readonly IntPtr NativeMethodInfoPtr_SendData_Public_Static_Int32_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04000B61 RID: 2913
		private static readonly IntPtr NativeMethodInfoPtr_SendString_Public_Static_Void_String_Single_Int32_0;

		// Token: 0x020000AA RID: 170
		[StructLayout(2)]
		public struct NoteCache
		{
			// Token: 0x06000E35 RID: 3637 RVA: 0x00040C74 File Offset: 0x0003EE74
			// Note: this type is marked as 'beforefieldinit'.
			static NoteCache()
			{
				Il2CppClassPointerStore<MidiOut.NoteCache>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "NoteCache");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOut.NoteCache>.NativeClassPtr);
				MidiOut.NoteCache.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.NoteCache>.NativeClassPtr, "Index");
				MidiOut.NoteCache.NativeFieldInfoPtr_On = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.NoteCache>.NativeClassPtr, "On");
			}

			// Token: 0x06000E36 RID: 3638 RVA: 0x00040CC7 File Offset: 0x0003EEC7
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MidiOut.NoteCache>.NativeClassPtr, ref this));
			}

			// Token: 0x04000B62 RID: 2914
			private static readonly IntPtr NativeFieldInfoPtr_Index;

			// Token: 0x04000B63 RID: 2915
			private static readonly IntPtr NativeFieldInfoPtr_On;

			// Token: 0x04000B64 RID: 2916
			[FieldOffset(0)]
			public int Index;

			// Token: 0x04000B65 RID: 2917
			[FieldOffset(4)]
			[MarshalAs(4)]
			public bool On;
		}

		// Token: 0x020000AB RID: 171
		public class ChannelCache : Object
		{
			// Token: 0x06000E37 RID: 3639 RVA: 0x00040CDC File Offset: 0x0003EEDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951218, XrefRangeEnd = 951223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ChannelCache()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiOut.ChannelCache>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.ChannelCache.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E38 RID: 3640 RVA: 0x00040D28 File Offset: 0x0003EF28
			// Note: this type is marked as 'beforefieldinit'.
			static ChannelCache()
			{
				Il2CppClassPointerStore<MidiOut.ChannelCache>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "ChannelCache");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOut.ChannelCache>.NativeClassPtr);
				MidiOut.ChannelCache.NativeFieldInfoPtr_notes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.ChannelCache>.NativeClassPtr, "notes");
				MidiOut.ChannelCache.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.ChannelCache>.NativeClassPtr, 100664755);
			}

			// Token: 0x06000E39 RID: 3641 RVA: 0x000024BB File Offset: 0x000006BB
			public ChannelCache(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700046A RID: 1130
			// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00040D7C File Offset: 0x0003EF7C
			// (set) Token: 0x06000E3B RID: 3643 RVA: 0x00040DB0 File Offset: 0x0003EFB0
			public unsafe Il2CppStructArray<MidiOut.NoteCache> notes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOut.ChannelCache.NativeFieldInfoPtr_notes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<MidiOut.NoteCache>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiOut.ChannelCache.NativeFieldInfoPtr_notes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000B66 RID: 2918
			private static readonly IntPtr NativeFieldInfoPtr_notes;

			// Token: 0x04000B67 RID: 2919
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000AC RID: 172
		public static class MidiStringParser : Object
		{
			// Token: 0x06000E3C RID: 3644 RVA: 0x00040DD8 File Offset: 0x0003EFD8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951284, RefRangeEnd = 951285, XrefRangeStart = 951223, XrefRangeEnd = 951284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Parse(string s, float masterVolume = 1f, int transposition = 0)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref masterVolume;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transposition;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_Parse_Public_Static_Void_String_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E3D RID: 3645 RVA: 0x00040E48 File Offset: 0x0003F048
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951285, XrefRangeEnd = 951286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool ParseChannel(string s, out int ch)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseChannel_Private_Static_Boolean_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000E3E RID: 3646 RVA: 0x00040EB4 File Offset: 0x0003F0B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951286, XrefRangeEnd = 951292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseStrings(string s, string defaultValue, out Il2CppStringArray result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultValue);
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseStrings_Private_Static_Void_String_String_byref_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppStringArray(intPtr4));
			}

			// Token: 0x06000E3F RID: 3647 RVA: 0x00040F48 File Offset: 0x0003F148
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 951340, RefRangeEnd = 951342, XrefRangeStart = 951292, XrefRangeEnd = 951340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseTones(string s, out Il2CppStructArray<int> result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseTones_Private_Static_Void_String_byref_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			}

			// Token: 0x06000E40 RID: 3648 RVA: 0x00040FC4 File Offset: 0x0003F1C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951390, RefRangeEnd = 951391, XrefRangeStart = 951342, XrefRangeEnd = 951390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParsePercussions(string s, out Il2CppStructArray<PercussionEnum> result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParsePercussions_Private_Static_Void_String_byref_Il2CppStructArray_1_PercussionEnum_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			}

			// Token: 0x06000E41 RID: 3649 RVA: 0x00041040 File Offset: 0x0003F240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951391, XrefRangeEnd = 951409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseFloats(string s, float defaultValue, out Il2CppStructArray<float> result, int length)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseFloats_Private_Static_Void_String_Single_byref_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				result = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			}

			// Token: 0x06000E42 RID: 3650 RVA: 0x000410E0 File Offset: 0x0003F2E0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951480, RefRangeEnd = 951481, XrefRangeStart = 951409, XrefRangeEnd = 951480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParsePercussion()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParsePercussion_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E43 RID: 3651 RVA: 0x00041114 File Offset: 0x0003F314
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951617, RefRangeEnd = 951618, XrefRangeStart = 951481, XrefRangeEnd = 951617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseNoteON()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseNoteON_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E44 RID: 3652 RVA: 0x00041148 File Offset: 0x0003F348
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951650, RefRangeEnd = 951651, XrefRangeStart = 951618, XrefRangeEnd = 951650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseNoteOFF()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseNoteOFF_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E45 RID: 3653 RVA: 0x0004117C File Offset: 0x0003F37C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 951696, RefRangeEnd = 951697, XrefRangeStart = 951651, XrefRangeEnd = 951696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ParseInstrument()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseInstrument_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000E46 RID: 3654 RVA: 0x000411B0 File Offset: 0x0003F3B0
			// Note: this type is marked as 'beforefieldinit'.
			static MidiStringParser()
			{
				Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiOut>.NativeClassPtr, "MidiStringParser");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr);
				MidiOut.MidiStringParser.NativeFieldInfoPtr_items = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, "items");
				MidiOut.MidiStringParser.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, "command");
				MidiOut.MidiStringParser.NativeFieldInfoPtr_transposition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, "transposition");
				MidiOut.MidiStringParser.NativeFieldInfoPtr_masterVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, "masterVolume");
				MidiOut.MidiStringParser.NativeMethodInfoPtr_Parse_Public_Static_Void_String_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664756);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseChannel_Private_Static_Boolean_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664757);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseStrings_Private_Static_Void_String_String_byref_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664758);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseTones_Private_Static_Void_String_byref_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664759);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParsePercussions_Private_Static_Void_String_byref_Il2CppStructArray_1_PercussionEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664760);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseFloats_Private_Static_Void_String_Single_byref_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664761);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParsePercussion_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664762);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseNoteON_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664763);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseNoteOFF_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664764);
				MidiOut.MidiStringParser.NativeMethodInfoPtr_ParseInstrument_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiOut.MidiStringParser>.NativeClassPtr, 100664765);
			}

			// Token: 0x06000E47 RID: 3655 RVA: 0x000024BB File Offset: 0x000006BB
			public MidiStringParser(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700046B RID: 1131
			// (get) Token: 0x06000E48 RID: 3656 RVA: 0x000412F4 File Offset: 0x0003F4F4
			// (set) Token: 0x06000E49 RID: 3657 RVA: 0x0004131F File Offset: 0x0003F51F
			public unsafe static Il2CppStringArray items
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_items, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_items, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700046C RID: 1132
			// (get) Token: 0x06000E4A RID: 3658 RVA: 0x00041334 File Offset: 0x0003F534
			// (set) Token: 0x06000E4B RID: 3659 RVA: 0x00041352 File Offset: 0x0003F552
			public unsafe static CommandEnum command
			{
				get
				{
					CommandEnum commandEnum;
					IL2CPP.il2cpp_field_static_get_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_command, (void*)(&commandEnum));
					return commandEnum;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_command, (void*)(&value));
				}
			}

			// Token: 0x1700046D RID: 1133
			// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00041364 File Offset: 0x0003F564
			// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00041382 File Offset: 0x0003F582
			public unsafe static int transposition
			{
				get
				{
					int num;
					IL2CPP.il2cpp_field_static_get_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_transposition, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_transposition, (void*)(&value));
				}
			}

			// Token: 0x1700046E RID: 1134
			// (get) Token: 0x06000E4E RID: 3662 RVA: 0x00041394 File Offset: 0x0003F594
			// (set) Token: 0x06000E4F RID: 3663 RVA: 0x000413B2 File Offset: 0x0003F5B2
			public unsafe static float masterVolume
			{
				get
				{
					float num;
					IL2CPP.il2cpp_field_static_get_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_masterVolume, (void*)(&num));
					return num;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiOut.MidiStringParser.NativeFieldInfoPtr_masterVolume, (void*)(&value));
				}
			}

			// Token: 0x04000B68 RID: 2920
			private static readonly IntPtr NativeFieldInfoPtr_items;

			// Token: 0x04000B69 RID: 2921
			private static readonly IntPtr NativeFieldInfoPtr_command;

			// Token: 0x04000B6A RID: 2922
			private static readonly IntPtr NativeFieldInfoPtr_transposition;

			// Token: 0x04000B6B RID: 2923
			private static readonly IntPtr NativeFieldInfoPtr_masterVolume;

			// Token: 0x04000B6C RID: 2924
			private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Void_String_Single_Int32_0;

			// Token: 0x04000B6D RID: 2925
			private static readonly IntPtr NativeMethodInfoPtr_ParseChannel_Private_Static_Boolean_String_byref_Int32_0;

			// Token: 0x04000B6E RID: 2926
			private static readonly IntPtr NativeMethodInfoPtr_ParseStrings_Private_Static_Void_String_String_byref_Il2CppStringArray_0;

			// Token: 0x04000B6F RID: 2927
			private static readonly IntPtr NativeMethodInfoPtr_ParseTones_Private_Static_Void_String_byref_Il2CppStructArray_1_Int32_0;

			// Token: 0x04000B70 RID: 2928
			private static readonly IntPtr NativeMethodInfoPtr_ParsePercussions_Private_Static_Void_String_byref_Il2CppStructArray_1_PercussionEnum_0;

			// Token: 0x04000B71 RID: 2929
			private static readonly IntPtr NativeMethodInfoPtr_ParseFloats_Private_Static_Void_String_Single_byref_Il2CppStructArray_1_Single_Int32_0;

			// Token: 0x04000B72 RID: 2930
			private static readonly IntPtr NativeMethodInfoPtr_ParsePercussion_Private_Static_Void_0;

			// Token: 0x04000B73 RID: 2931
			private static readonly IntPtr NativeMethodInfoPtr_ParseNoteON_Private_Static_Void_0;

			// Token: 0x04000B74 RID: 2932
			private static readonly IntPtr NativeMethodInfoPtr_ParseNoteOFF_Private_Static_Void_0;

			// Token: 0x04000B75 RID: 2933
			private static readonly IntPtr NativeMethodInfoPtr_ParseInstrument_Private_Static_Void_0;
		}
	}
}
