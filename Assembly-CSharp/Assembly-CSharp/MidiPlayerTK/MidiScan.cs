using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x020001B1 RID: 433
	public class MidiScan : Object
	{
		// Token: 0x06004D67 RID: 19815 RVA: 0x001A3AF4 File Offset: 0x001A1CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 181366, XrefRangeEnd = 181689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<string> GeneralInfoMPTKEvent(string pathfilename, bool withNoteOn, bool withNoteOff, bool withControlChange, bool withPatchChange, bool withAfterTouch, bool withMeta, bool withOthers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathfilename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withNoteOn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withNoteOff;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withControlChange;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withPatchChange;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withAfterTouch;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withMeta;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withOthers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_GeneralInfoMPTKEvent_Public_Static_List_1_String_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x06004D68 RID: 19816 RVA: 0x001A3BD8 File Offset: 0x001A1DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 181689, XrefRangeEnd = 181780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<List<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>> GetEventFromRawMIDI(string pathfilename, bool withNoteOn, bool withNoteOff, bool withPitchWheelChange, bool withControlChange, bool withPatchChange, bool withAfterTouch, bool withMeta, bool withOthers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathfilename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withNoteOn;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withNoteOff;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withPitchWheelChange;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withControlChange;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withPatchChange;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withAfterTouch;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withMeta;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref withOthers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_GetEventFromRawMIDI_Public_Static_List_1_List_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<List<ObjectPublicICloneableObALInMDENInBPSiMHInUnique>>>(intPtr3) : null;
		}

		// Token: 0x06004D69 RID: 19817 RVA: 0x001A3CD0 File Offset: 0x001A1ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 181780, XrefRangeEnd = 181826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<string> RawScanLegend()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_RawScanLegend_Public_Static_List_1_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x06004D6A RID: 19818 RVA: 0x001A3D18 File Offset: 0x001A1F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 181826, XrefRangeEnd = 181921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ConvertnAudioEventToString(ObjectPublicICloneableObALInMDENInBPSiMHInUnique nAudioMidievent, int track)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nAudioMidievent);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref track;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_ConvertnAudioEventToString_Public_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004D6B RID: 19819 RVA: 0x001A3D80 File Offset: 0x001A1F80
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 181950, RefRangeEnd = 181962, XrefRangeStart = 181921, XrefRangeEnd = 181950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildInfoTrack(MPTKEvent e)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_MPTKEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004D6C RID: 19820 RVA: 0x001A3DD4 File Offset: 0x001A1FD4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 181987, RefRangeEnd = 181990, XrefRangeStart = 181962, XrefRangeEnd = 181987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildInfoTrack(ObjectPublicICloneableObALInMDENInBPSiMHInUnique e, int track)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref track;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004D6D RID: 19821 RVA: 0x001A3E3C File Offset: 0x001A203C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiScan()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiScan>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiScan.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004D6E RID: 19822 RVA: 0x001A3E88 File Offset: 0x001A2088
		// Note: this type is marked as 'beforefieldinit'.
		static MidiScan()
		{
			Il2CppClassPointerStore<MidiScan>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiScan");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiScan>.NativeClassPtr);
			MidiScan.NativeFieldInfoPtr_CountMidiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, "CountMidiEvents");
			MidiScan.NativeMethodInfoPtr_GeneralInfoMPTKEvent_Public_Static_List_1_String_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675846);
			MidiScan.NativeMethodInfoPtr_GetEventFromRawMIDI_Public_Static_List_1_List_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675847);
			MidiScan.NativeMethodInfoPtr_RawScanLegend_Public_Static_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675848);
			MidiScan.NativeMethodInfoPtr_ConvertnAudioEventToString_Public_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675849);
			MidiScan.NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675850);
			MidiScan.NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675851);
			MidiScan.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiScan>.NativeClassPtr, 100675852);
		}

		// Token: 0x06004D6F RID: 19823 RVA: 0x00003C40 File Offset: 0x00001E40
		public MidiScan(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06004D70 RID: 19824 RVA: 0x001A3F58 File Offset: 0x001A2158
		// (set) Token: 0x06004D71 RID: 19825 RVA: 0x001A3F76 File Offset: 0x001A2176
		public unsafe static int CountMidiEvents
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MidiScan.NativeFieldInfoPtr_CountMidiEvents, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiScan.NativeFieldInfoPtr_CountMidiEvents, (void*)(&value));
			}
		}

		// Token: 0x04003F63 RID: 16227
		private static readonly IntPtr NativeFieldInfoPtr_CountMidiEvents;

		// Token: 0x04003F64 RID: 16228
		private static readonly IntPtr NativeMethodInfoPtr_GeneralInfoMPTKEvent_Public_Static_List_1_String_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04003F65 RID: 16229
		private static readonly IntPtr NativeMethodInfoPtr_GetEventFromRawMIDI_Public_Static_List_1_List_1_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_String_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_Boolean_0;

		// Token: 0x04003F66 RID: 16230
		private static readonly IntPtr NativeMethodInfoPtr_RawScanLegend_Public_Static_List_1_String_0;

		// Token: 0x04003F67 RID: 16231
		private static readonly IntPtr NativeMethodInfoPtr_ConvertnAudioEventToString_Public_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0;

		// Token: 0x04003F68 RID: 16232
		private static readonly IntPtr NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_MPTKEvent_0;

		// Token: 0x04003F69 RID: 16233
		private static readonly IntPtr NativeMethodInfoPtr_BuildInfoTrack_Private_Static_String_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_Int32_0;

		// Token: 0x04003F6A RID: 16234
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
