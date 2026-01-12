using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace MidiPlayerTK
{
	// Token: 0x020000CB RID: 203
	public class MidiLoad : Object
	{
		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000BF694 File Offset: 0x000BD894
		// (set) Token: 0x060021F1 RID: 8689 RVA: 0x000BF6E4 File Offset: 0x000BD8E4
		public unsafe double MPTK_CurrentTempo
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_get_MPTK_CurrentTempo_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 94109, RefRangeEnd = 94110, XrefRangeStart = 94108, XrefRangeEnd = 94109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_set_MPTK_CurrentTempo_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000BF738 File Offset: 0x000BD938
		public unsafe double Speed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_get_Speed_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021F3 RID: 8691 RVA: 0x000BF788 File Offset: 0x000BD988
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 94127, RefRangeEnd = 94139, XrefRangeStart = 94110, XrefRangeEnd = 94127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiLoad()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F4 RID: 8692 RVA: 0x000BF7D4 File Offset: 0x000BD9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94139, XrefRangeEnd = 94140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F5 RID: 8693 RVA: 0x000BF818 File Offset: 0x000BDA18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 94162, RefRangeEnd = 94166, XrefRangeStart = 94140, XrefRangeEnd = 94162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitMidiLoadAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_InitMidiLoadAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021F6 RID: 8694 RVA: 0x000BF85C File Offset: 0x000BDA5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94166, XrefRangeEnd = 94241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(int index, bool strict = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strict;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F7 RID: 8695 RVA: 0x000BF8D4 File Offset: 0x000BDAD4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 94262, RefRangeEnd = 94271, XrefRangeStart = 94241, XrefRangeEnd = 94262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(Il2CppStructArray<byte> datamidi, bool strict = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(datamidi);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strict;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F8 RID: 8696 RVA: 0x000BF950 File Offset: 0x000BDB50
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 94291, RefRangeEnd = 94294, XrefRangeStart = 94271, XrefRangeEnd = 94291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(string midiname, bool strict = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(midiname);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strict;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000BF9CC File Offset: 0x000BDBCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 94320, RefRangeEnd = 94322, XrefRangeStart = 94294, XrefRangeEnd = 94320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MPTKEvent> MPTK_ReadMidiEvents(long fromTicks = 0L, long toTicks = 9223372036854775807L)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fromTicks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref toTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x060021FA RID: 8698 RVA: 0x000BFA48 File Offset: 0x000BDC48
		[CallerCount(0)]
		public unsafe double MPTK_ConvertTickToTime(long tick)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tick;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_ConvertTickToTime_Public_Double_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021FB RID: 8699 RVA: 0x000BFAAC File Offset: 0x000BDCAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94322, XrefRangeEnd = 94323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long MPTK_ConvertTimeToTick(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_ConvertTimeToTick_Public_Int64_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000BFB10 File Offset: 0x000BDD10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94323, XrefRangeEnd = 94331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKEvent MPTK_SearchEventFromTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_SearchEventFromTime_Public_MPTKEvent_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr3) : null;
			}
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000BFB78 File Offset: 0x000BDD78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94341, RefRangeEnd = 94342, XrefRangeStart = 94331, XrefRangeEnd = 94341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long MPTK_SearchTickFromTime(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_SearchTickFromTime_Public_Int64_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000BFBDC File Offset: 0x000BDDDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94342, RefRangeEnd = 94343, XrefRangeStart = 94342, XrefRangeEnd = 94342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_BPM2MPQN(int bpm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bpm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000BFC30 File Offset: 0x000BDE30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94342, RefRangeEnd = 94343, XrefRangeStart = 94342, XrefRangeEnd = 94343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_MPQN2BPM(int microsecondsPerQuaterNote)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref microsecondsPerQuaterNote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000BFC84 File Offset: 0x000BDE84
		[CallerCount(0)]
		public unsafe MPTKEvent.EnumLength NoteLength(MPTKEvent mptkEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_NoteLength_Public_EnumLength_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x000BFCEC File Offset: 0x000BDEEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 94515, RefRangeEnd = 94518, XrefRangeStart = 94343, XrefRangeEnd = 94515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_DisplayMidiAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_DisplayMidiAttributes_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002202 RID: 8706 RVA: 0x000BFD30 File Offset: 0x000BDF30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94518, XrefRangeEnd = 94531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string BuildOSPath(string filename)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_BuildOSPath_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002203 RID: 8707 RVA: 0x000BFD84 File Offset: 0x000BDF84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 94768, RefRangeEnd = 94770, XrefRangeStart = 94531, XrefRangeEnd = 94768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MPTKEvent> ConvertNAudioEventsToMPTKEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_ConvertNAudioEventsToMPTKEvents_Private_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000BFDDC File Offset: 0x000BDFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94788, RefRangeEnd = 94789, XrefRangeStart = 94770, XrefRangeEnd = 94788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<MPTKEvent> MPTK_SortEvents(List<MPTKEvent> midiEvents, bool logPerf = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref logPerf;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_SortEvents_Public_Static_List_1_MPTKEvent_List_1_MPTKEvent_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000BFE50 File Offset: 0x000BE050
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 94803, RefRangeEnd = 94804, XrefRangeStart = 94789, XrefRangeEnd = 94803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sort<T>(IList<T> list, int lowIndex, int highIndex, IComparer<T> comparer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lowIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(comparer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000BFED8 File Offset: 0x000BE0D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95049, RefRangeEnd = 95050, XrefRangeStart = 94804, XrefRangeEnd = 95049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKEvent ConvertNAudioEventToMPTKEvent(ObjectPublicICloneableObALInMDENInBPSiMHInUnique midiEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_ConvertNAudioEventToMPTKEvent_Private_MPTKEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x000BFF48 File Offset: 0x000BE148
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 95075, RefRangeEnd = 95078, XrefRangeStart = 95050, XrefRangeEnd = 95075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AnalyseTrackMidiEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_AnalyseTrackMidiEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x000BFF8C File Offset: 0x000BE18C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95078, XrefRangeEnd = 95086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_ComputeDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_ComputeDuration_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x000BFFD0 File Offset: 0x000BE1D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95102, RefRangeEnd = 95103, XrefRangeStart = 95086, XrefRangeEnd = 95102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearMetaText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_ClearMetaText_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000C0014 File Offset: 0x000BE214
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 95108, RefRangeEnd = 95110, XrefRangeStart = 95103, XrefRangeEnd = 95108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSpeed(float speed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref speed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_ChangeSpeed_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x000C0068 File Offset: 0x000BE268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 95114, RefRangeEnd = 95116, XrefRangeStart = 95110, XrefRangeEnd = 95114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeQuantization(int level = 4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_ChangeQuantization_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x000C00BC File Offset: 0x000BE2BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95116, RefRangeEnd = 95117, XrefRangeStart = 95116, XrefRangeEnd = 95116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartMidi()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_StartMidi_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x000C0100 File Offset: 0x000BE300
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 95119, RefRangeEnd = 95125, XrefRangeStart = 95117, XrefRangeEnd = 95119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_player_set_midi_tempo(int param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_fluid_player_set_midi_tempo_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x000C0154 File Offset: 0x000BE354
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 95125, RefRangeEnd = 95127, XrefRangeStart = 95125, XrefRangeEnd = 95125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_player_seek(long ticks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_fluid_player_seek_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x000C01A8 File Offset: 0x000BE3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95127, XrefRangeEnd = 95128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void fluid_player_set_bpm(int bpm)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bpm;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_fluid_player_set_bpm_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x000C01FC File Offset: 0x000BE3FC
		[CallerCount(0)]
		public unsafe int fluid_player_get_bpm()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_fluid_player_get_bpm_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x000C024C File Offset: 0x000BE44C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 95137, RefRangeEnd = 95139, XrefRangeStart = 95128, XrefRangeEnd = 95137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<MPTKEvent> fluid_player_callback(int msec, int idSession)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref msec;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idSession;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_fluid_player_callback_Public_List_1_MPTKEvent_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x000C02C8 File Offset: 0x000BE4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95139, XrefRangeEnd = 95150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AnalyzeKeySignature(Object1PublicObCJInNAOMObUnique meta, MPTKEvent mptkEvent = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meta);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_AnalyzeKeySignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x000C033C File Offset: 0x000BE53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95150, XrefRangeEnd = 95166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AnalyzeTimeSignature(Object1PublicObCJInNAOMObUnique meta, MPTKEvent mptkEvent = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(meta);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mptkEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_AnalyzeTimeSignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x000C03B0 File Offset: 0x000BE5B0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 95195, RefRangeEnd = 95204, XrefRangeStart = 95166, XrefRangeEnd = 95195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string BuildInfoTrack(MPTKEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_BuildInfoTrack_Private_String_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x000C0414 File Offset: 0x000BE614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 95204, XrefRangeEnd = 95276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_DebugTrack_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x000C0458 File Offset: 0x000BE658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95299, RefRangeEnd = 95300, XrefRangeStart = 95276, XrefRangeEnd = 95299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MPTK_SearchEventFromTick(List<MPTKEvent> midiEvents, long tickSearched)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvents);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tickSearched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_SearchEventFromTick_Public_Static_Int32_List_1_MPTKEvent_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x000C04C4 File Offset: 0x000BE6C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95319, RefRangeEnd = 95320, XrefRangeStart = 95300, XrefRangeEnd = 95319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_LoadFile(string filename, bool strict = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strict;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_LoadFile_Public_Boolean_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x000C0540 File Offset: 0x000BE740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 95333, RefRangeEnd = 95334, XrefRangeStart = 95320, XrefRangeEnd = 95333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(MidiFileWriter2 mfw2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mfw2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_MidiFileWriter2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x000C05A8 File Offset: 0x000BE7A8
		// Note: this type is marked as 'beforefieldinit'.
		static MidiLoad()
		{
			Il2CppClassPointerStore<MidiLoad>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiLoad");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr);
			MidiLoad.NativeFieldInfoPtr_midifile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "midifile");
			MidiLoad.NativeFieldInfoPtr_EndMidiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "EndMidiEvent");
			MidiLoad.NativeFieldInfoPtr_SequenceTrackName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "SequenceTrackName");
			MidiLoad.NativeFieldInfoPtr_ProgramName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "ProgramName");
			MidiLoad.NativeFieldInfoPtr_TrackInstrumentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "TrackInstrumentName");
			MidiLoad.NativeFieldInfoPtr_TextEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "TextEvent");
			MidiLoad.NativeFieldInfoPtr_Copyright = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "Copyright");
			MidiLoad.NativeFieldInfoPtr_MPTK_PulseLenght = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_PulseLenght");
			MidiLoad.NativeFieldInfoPtr_MPTK_MidiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_MidiEvents");
			MidiLoad.NativeFieldInfoPtr_MPTK_InitialTempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_InitialTempo");
			MidiLoad.NativeFieldInfoPtr_MPTK_TempoMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TempoMap");
			MidiLoad.NativeFieldInfoPtr_MPTK_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_Duration");
			MidiLoad.NativeFieldInfoPtr_MPTK_DurationMS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_DurationMS");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickStart");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickEnd");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickLast");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickCurrent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickCurrent");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickPlayer");
			MidiLoad.NativeFieldInfoPtr_MPTK_LastEventPlayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_LastEventPlayed");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickFirstNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickFirstNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_TickLastNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TickLastNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_PositionFirstNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_PositionFirstNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_PositionLastNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_PositionLastNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_NumberBeatsMeasure");
			MidiLoad.NativeFieldInfoPtr_MPTK_NumberQuarterBeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_NumberQuarterBeat");
			MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TimeSigNumerator");
			MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TimeSigDenominator");
			MidiLoad.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_KeySigSharpsFlats");
			MidiLoad.NativeFieldInfoPtr_MPTK_KeySigMajorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_KeySigMajorMinor");
			MidiLoad.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TicksInMetronomeClick");
			MidiLoad.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_No32ndNotesInQuarterNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_MicrosecondsPerQuarterNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_DeltaTicksPerQuarterNote");
			MidiLoad.NativeFieldInfoPtr_MPTK_TrackCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_TrackCount");
			MidiLoad.NativeFieldInfoPtr_MPTK_LoadTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_LoadTime");
			MidiLoad.NativeFieldInfoPtr_MPTK_LogLoadEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_LogLoadEvents");
			MidiLoad.NativeFieldInfoPtr_MPTK_KeepNoteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_KeepNoteOff");
			MidiLoad.NativeFieldInfoPtr_KeepNoteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "KeepNoteOff");
			MidiLoad.NativeFieldInfoPtr_MPTK_KeepEndTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_KeepEndTrack");
			MidiLoad.NativeFieldInfoPtr_MPTK_EnableChangeTempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MPTK_EnableChangeTempo");
			MidiLoad.NativeFieldInfoPtr_ReadyToStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "ReadyToStarted");
			MidiLoad.NativeFieldInfoPtr_ReadyToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "ReadyToPlay");
			MidiLoad.NativeFieldInfoPtr_Quantization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "Quantization");
			MidiLoad.NativeFieldInfoPtr_speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "speed");
			MidiLoad.NativeFieldInfoPtr_TickSeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "TickSeek");
			MidiLoad.NativeFieldInfoPtr_TickFromTempoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "TickFromTempoChange");
			MidiLoad.NativeFieldInfoPtr_next_event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "next_event");
			MidiLoad.NativeFieldInfoPtr_start_msec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "start_msec");
			MidiLoad.NativeFieldInfoPtr_cur_msec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "cur_msec");
			MidiLoad.NativeFieldInfoPtr_miditempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "miditempo");
			MidiLoad.NativeFieldInfoPtr_timeStartLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "timeStartLoad");
			MidiLoad.NativeFieldInfoPtr_indexLoadingTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "indexLoadingTrack");
			MidiLoad.NativeMethodInfoPtr_get_MPTK_CurrentTempo_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669055);
			MidiLoad.NativeMethodInfoPtr_set_MPTK_CurrentTempo_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669056);
			MidiLoad.NativeMethodInfoPtr_get_Speed_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669057);
			MidiLoad.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669058);
			MidiLoad.NativeMethodInfoPtr_MPTK_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669059);
			MidiLoad.NativeMethodInfoPtr_InitMidiLoadAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669060);
			MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669061);
			MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669062);
			MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669063);
			MidiLoad.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669064);
			MidiLoad.NativeMethodInfoPtr_MPTK_ConvertTickToTime_Public_Double_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669065);
			MidiLoad.NativeMethodInfoPtr_MPTK_ConvertTimeToTick_Public_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669066);
			MidiLoad.NativeMethodInfoPtr_MPTK_SearchEventFromTime_Public_MPTKEvent_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669067);
			MidiLoad.NativeMethodInfoPtr_MPTK_SearchTickFromTime_Public_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669068);
			MidiLoad.NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669069);
			MidiLoad.NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669070);
			MidiLoad.NativeMethodInfoPtr_NoteLength_Public_EnumLength_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669071);
			MidiLoad.NativeMethodInfoPtr_MPTK_DisplayMidiAttributes_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669072);
			MidiLoad.NativeMethodInfoPtr_BuildOSPath_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669073);
			MidiLoad.NativeMethodInfoPtr_ConvertNAudioEventsToMPTKEvents_Private_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669074);
			MidiLoad.NativeMethodInfoPtr_MPTK_SortEvents_Public_Static_List_1_MPTKEvent_List_1_MPTKEvent_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669075);
			MidiLoad.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669076);
			MidiLoad.NativeMethodInfoPtr_ConvertNAudioEventToMPTKEvent_Private_MPTKEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669077);
			MidiLoad.NativeMethodInfoPtr_AnalyseTrackMidiEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669078);
			MidiLoad.NativeMethodInfoPtr_MPTK_ComputeDuration_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669079);
			MidiLoad.NativeMethodInfoPtr_ClearMetaText_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669080);
			MidiLoad.NativeMethodInfoPtr_ChangeSpeed_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669081);
			MidiLoad.NativeMethodInfoPtr_ChangeQuantization_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669082);
			MidiLoad.NativeMethodInfoPtr_StartMidi_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669083);
			MidiLoad.NativeMethodInfoPtr_fluid_player_set_midi_tempo_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669084);
			MidiLoad.NativeMethodInfoPtr_fluid_player_seek_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669085);
			MidiLoad.NativeMethodInfoPtr_fluid_player_set_bpm_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669086);
			MidiLoad.NativeMethodInfoPtr_fluid_player_get_bpm_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669087);
			MidiLoad.NativeMethodInfoPtr_fluid_player_callback_Public_List_1_MPTKEvent_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669088);
			MidiLoad.NativeMethodInfoPtr_AnalyzeKeySignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669089);
			MidiLoad.NativeMethodInfoPtr_AnalyzeTimeSignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669090);
			MidiLoad.NativeMethodInfoPtr_BuildInfoTrack_Private_String_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669091);
			MidiLoad.NativeMethodInfoPtr_DebugTrack_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669092);
			MidiLoad.NativeMethodInfoPtr_MPTK_SearchEventFromTick_Public_Static_Int32_List_1_MPTKEvent_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669093);
			MidiLoad.NativeMethodInfoPtr_MPTK_LoadFile_Public_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669094);
			MidiLoad.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_MidiFileWriter2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, 100669095);
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x00003C40 File Offset: 0x00001E40
		public MidiLoad(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000C0D1C File Offset: 0x000BEF1C
		// (set) Token: 0x0600221C RID: 8732 RVA: 0x000C0D50 File Offset: 0x000BEF50
		public unsafe ObjectPublicObBMUIGJNBUIBoIEInLOUnique midifile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_midifile);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPublicObBMUIGJNBUIBoIEInLOUnique>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_midifile), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000C0D78 File Offset: 0x000BEF78
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x000C0DA0 File Offset: 0x000BEFA0
		public unsafe bool EndMidiEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_EndMidiEvent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_EndMidiEvent)) = value;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x000C0DC4 File Offset: 0x000BEFC4
		// (set) Token: 0x06002220 RID: 8736 RVA: 0x000C0DED File Offset: 0x000BEFED
		public unsafe string SequenceTrackName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_SequenceTrackName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_SequenceTrackName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000C0E14 File Offset: 0x000BF014
		// (set) Token: 0x06002222 RID: 8738 RVA: 0x000C0E3D File Offset: 0x000BF03D
		public unsafe string ProgramName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ProgramName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ProgramName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x000C0E64 File Offset: 0x000BF064
		// (set) Token: 0x06002224 RID: 8740 RVA: 0x000C0E8D File Offset: 0x000BF08D
		public unsafe string TrackInstrumentName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TrackInstrumentName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TrackInstrumentName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x000C0EB4 File Offset: 0x000BF0B4
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x000C0EDD File Offset: 0x000BF0DD
		public unsafe string TextEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TextEvent);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TextEvent), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x000C0F04 File Offset: 0x000BF104
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x000C0F2D File Offset: 0x000BF12D
		public unsafe string Copyright
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_Copyright);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_Copyright), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x000C0F54 File Offset: 0x000BF154
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x000C0F7C File Offset: 0x000BF17C
		public unsafe double MPTK_PulseLenght
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PulseLenght);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PulseLenght)) = value;
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x000C0FA0 File Offset: 0x000BF1A0
		// (set) Token: 0x0600222C RID: 8748 RVA: 0x000C0FD4 File Offset: 0x000BF1D4
		public unsafe List<MPTKEvent> MPTK_MidiEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_MidiEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_MidiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		// (set) Token: 0x0600222E RID: 8750 RVA: 0x000C1024 File Offset: 0x000BF224
		public unsafe double MPTK_InitialTempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_InitialTempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_InitialTempo)) = value;
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x000C1048 File Offset: 0x000BF248
		// (set) Token: 0x06002230 RID: 8752 RVA: 0x000C107C File Offset: 0x000BF27C
		public unsafe List<MPTKTempo> MPTK_TempoMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TempoMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKTempo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TempoMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x000C10A4 File Offset: 0x000BF2A4
		// (set) Token: 0x06002232 RID: 8754 RVA: 0x000C10CC File Offset: 0x000BF2CC
		public unsafe TimeSpan MPTK_Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_Duration)) = value;
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x000C10F0 File Offset: 0x000BF2F0
		// (set) Token: 0x06002234 RID: 8756 RVA: 0x000C1118 File Offset: 0x000BF318
		public unsafe float MPTK_DurationMS
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_DurationMS);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_DurationMS)) = value;
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06002235 RID: 8757 RVA: 0x000C113C File Offset: 0x000BF33C
		// (set) Token: 0x06002236 RID: 8758 RVA: 0x000C1164 File Offset: 0x000BF364
		public unsafe long MPTK_TickStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickStart)) = value;
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06002237 RID: 8759 RVA: 0x000C1188 File Offset: 0x000BF388
		// (set) Token: 0x06002238 RID: 8760 RVA: 0x000C11B0 File Offset: 0x000BF3B0
		public unsafe long MPTK_TickEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickEnd)) = value;
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x06002239 RID: 8761 RVA: 0x000C11D4 File Offset: 0x000BF3D4
		// (set) Token: 0x0600223A RID: 8762 RVA: 0x000C11FC File Offset: 0x000BF3FC
		public unsafe long MPTK_TickLast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickLast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickLast)) = value;
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x000C1220 File Offset: 0x000BF420
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x000C1248 File Offset: 0x000BF448
		public unsafe long MPTK_TickCurrent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickCurrent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickCurrent)) = value;
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x000C126C File Offset: 0x000BF46C
		// (set) Token: 0x0600223E RID: 8766 RVA: 0x000C1294 File Offset: 0x000BF494
		public unsafe long MPTK_TickPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickPlayer)) = value;
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x000C12B8 File Offset: 0x000BF4B8
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x000C12EC File Offset: 0x000BF4EC
		public unsafe MPTKEvent MPTK_LastEventPlayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LastEventPlayed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MPTKEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LastEventPlayed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x000C1314 File Offset: 0x000BF514
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x000C133C File Offset: 0x000BF53C
		public unsafe long MPTK_TickFirstNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickFirstNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickFirstNote)) = value;
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x000C1360 File Offset: 0x000BF560
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x000C1388 File Offset: 0x000BF588
		public unsafe long MPTK_TickLastNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickLastNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TickLastNote)) = value;
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x000C13AC File Offset: 0x000BF5AC
		// (set) Token: 0x06002246 RID: 8774 RVA: 0x000C13D4 File Offset: 0x000BF5D4
		public unsafe double MPTK_PositionFirstNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PositionFirstNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PositionFirstNote)) = value;
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x06002247 RID: 8775 RVA: 0x000C13F8 File Offset: 0x000BF5F8
		// (set) Token: 0x06002248 RID: 8776 RVA: 0x000C1420 File Offset: 0x000BF620
		public unsafe double MPTK_PositionLastNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PositionLastNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_PositionLastNote)) = value;
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x06002249 RID: 8777 RVA: 0x000C1444 File Offset: 0x000BF644
		// (set) Token: 0x0600224A RID: 8778 RVA: 0x000C146C File Offset: 0x000BF66C
		public unsafe int MPTK_NumberBeatsMeasure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure)) = value;
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x0600224B RID: 8779 RVA: 0x000C1490 File Offset: 0x000BF690
		// (set) Token: 0x0600224C RID: 8780 RVA: 0x000C14B8 File Offset: 0x000BF6B8
		public unsafe int MPTK_NumberQuarterBeat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_NumberQuarterBeat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_NumberQuarterBeat)) = value;
			}
		}

		// Token: 0x17000615 RID: 1557
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x000C14DC File Offset: 0x000BF6DC
		// (set) Token: 0x0600224E RID: 8782 RVA: 0x000C1504 File Offset: 0x000BF704
		public unsafe int MPTK_TimeSigNumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigNumerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigNumerator)) = value;
			}
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x0600224F RID: 8783 RVA: 0x000C1528 File Offset: 0x000BF728
		// (set) Token: 0x06002250 RID: 8784 RVA: 0x000C1550 File Offset: 0x000BF750
		public unsafe int MPTK_TimeSigDenominator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigDenominator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TimeSigDenominator)) = value;
			}
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06002251 RID: 8785 RVA: 0x000C1574 File Offset: 0x000BF774
		// (set) Token: 0x06002252 RID: 8786 RVA: 0x000C159C File Offset: 0x000BF79C
		public unsafe int MPTK_KeySigSharpsFlats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats)) = value;
			}
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06002253 RID: 8787 RVA: 0x000C15C0 File Offset: 0x000BF7C0
		// (set) Token: 0x06002254 RID: 8788 RVA: 0x000C15E8 File Offset: 0x000BF7E8
		public unsafe int MPTK_KeySigMajorMinor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeySigMajorMinor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeySigMajorMinor)) = value;
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x06002255 RID: 8789 RVA: 0x000C160C File Offset: 0x000BF80C
		// (set) Token: 0x06002256 RID: 8790 RVA: 0x000C1634 File Offset: 0x000BF834
		public unsafe int MPTK_TicksInMetronomeClick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick)) = value;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06002257 RID: 8791 RVA: 0x000C1658 File Offset: 0x000BF858
		// (set) Token: 0x06002258 RID: 8792 RVA: 0x000C1680 File Offset: 0x000BF880
		public unsafe int MPTK_No32ndNotesInQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote)) = value;
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x06002259 RID: 8793 RVA: 0x000C16A4 File Offset: 0x000BF8A4
		// (set) Token: 0x0600225A RID: 8794 RVA: 0x000C16CC File Offset: 0x000BF8CC
		public unsafe int MPTK_MicrosecondsPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote)) = value;
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600225B RID: 8795 RVA: 0x000C16F0 File Offset: 0x000BF8F0
		// (set) Token: 0x0600225C RID: 8796 RVA: 0x000C1718 File Offset: 0x000BF918
		public unsafe int MPTK_DeltaTicksPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote)) = value;
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600225D RID: 8797 RVA: 0x000C173C File Offset: 0x000BF93C
		// (set) Token: 0x0600225E RID: 8798 RVA: 0x000C1764 File Offset: 0x000BF964
		public unsafe int MPTK_TrackCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TrackCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_TrackCount)) = value;
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600225F RID: 8799 RVA: 0x000C1788 File Offset: 0x000BF988
		// (set) Token: 0x06002260 RID: 8800 RVA: 0x000C17B0 File Offset: 0x000BF9B0
		public unsafe float MPTK_LoadTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LoadTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LoadTime)) = value;
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06002261 RID: 8801 RVA: 0x000C17D4 File Offset: 0x000BF9D4
		// (set) Token: 0x06002262 RID: 8802 RVA: 0x000C17FC File Offset: 0x000BF9FC
		public unsafe bool MPTK_LogLoadEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LogLoadEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_LogLoadEvents)) = value;
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06002263 RID: 8803 RVA: 0x000C1820 File Offset: 0x000BFA20
		// (set) Token: 0x06002264 RID: 8804 RVA: 0x000C1848 File Offset: 0x000BFA48
		public unsafe bool MPTK_KeepNoteOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeepNoteOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeepNoteOff)) = value;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06002265 RID: 8805 RVA: 0x000C186C File Offset: 0x000BFA6C
		// (set) Token: 0x06002266 RID: 8806 RVA: 0x000C1894 File Offset: 0x000BFA94
		public unsafe bool KeepNoteOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_KeepNoteOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_KeepNoteOff)) = value;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06002267 RID: 8807 RVA: 0x000C18B8 File Offset: 0x000BFAB8
		// (set) Token: 0x06002268 RID: 8808 RVA: 0x000C18E0 File Offset: 0x000BFAE0
		public unsafe bool MPTK_KeepEndTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeepEndTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_KeepEndTrack)) = value;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06002269 RID: 8809 RVA: 0x000C1904 File Offset: 0x000BFB04
		// (set) Token: 0x0600226A RID: 8810 RVA: 0x000C192C File Offset: 0x000BFB2C
		public unsafe bool MPTK_EnableChangeTempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_EnableChangeTempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_MPTK_EnableChangeTempo)) = value;
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x000C1950 File Offset: 0x000BFB50
		// (set) Token: 0x0600226C RID: 8812 RVA: 0x000C1978 File Offset: 0x000BFB78
		public unsafe bool ReadyToStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ReadyToStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ReadyToStarted)) = value;
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x0600226D RID: 8813 RVA: 0x000C199C File Offset: 0x000BFB9C
		// (set) Token: 0x0600226E RID: 8814 RVA: 0x000C19C4 File Offset: 0x000BFBC4
		public unsafe bool ReadyToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ReadyToPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_ReadyToPlay)) = value;
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x0600226F RID: 8815 RVA: 0x000C19E8 File Offset: 0x000BFBE8
		// (set) Token: 0x06002270 RID: 8816 RVA: 0x000C1A10 File Offset: 0x000BFC10
		public unsafe long Quantization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_Quantization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_Quantization)) = value;
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x06002271 RID: 8817 RVA: 0x000C1A34 File Offset: 0x000BFC34
		// (set) Token: 0x06002272 RID: 8818 RVA: 0x000C1A5C File Offset: 0x000BFC5C
		public unsafe double speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_speed)) = value;
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x06002273 RID: 8819 RVA: 0x000C1A80 File Offset: 0x000BFC80
		// (set) Token: 0x06002274 RID: 8820 RVA: 0x000C1AA8 File Offset: 0x000BFCA8
		public unsafe long TickSeek
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TickSeek);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TickSeek)) = value;
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x06002275 RID: 8821 RVA: 0x000C1ACC File Offset: 0x000BFCCC
		// (set) Token: 0x06002276 RID: 8822 RVA: 0x000C1AF4 File Offset: 0x000BFCF4
		public unsafe long TickFromTempoChange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TickFromTempoChange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_TickFromTempoChange)) = value;
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x06002277 RID: 8823 RVA: 0x000C1B18 File Offset: 0x000BFD18
		// (set) Token: 0x06002278 RID: 8824 RVA: 0x000C1B40 File Offset: 0x000BFD40
		public unsafe int next_event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_next_event);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_next_event)) = value;
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x06002279 RID: 8825 RVA: 0x000C1B64 File Offset: 0x000BFD64
		// (set) Token: 0x0600227A RID: 8826 RVA: 0x000C1B8C File Offset: 0x000BFD8C
		public unsafe int start_msec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_start_msec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_start_msec)) = value;
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x0600227B RID: 8827 RVA: 0x000C1BB0 File Offset: 0x000BFDB0
		// (set) Token: 0x0600227C RID: 8828 RVA: 0x000C1BD8 File Offset: 0x000BFDD8
		public unsafe int cur_msec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_cur_msec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_cur_msec)) = value;
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x000C1BFC File Offset: 0x000BFDFC
		// (set) Token: 0x0600227E RID: 8830 RVA: 0x000C1C24 File Offset: 0x000BFE24
		public unsafe int miditempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_miditempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_miditempo)) = value;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x000C1C48 File Offset: 0x000BFE48
		// (set) Token: 0x06002280 RID: 8832 RVA: 0x000C1C70 File Offset: 0x000BFE70
		public unsafe DateTime timeStartLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_timeStartLoad);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_timeStartLoad)) = value;
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x000C1C94 File Offset: 0x000BFE94
		// (set) Token: 0x06002282 RID: 8834 RVA: 0x000C1CBC File Offset: 0x000BFEBC
		public unsafe int indexLoadingTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_indexLoadingTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiLoad.NativeFieldInfoPtr_indexLoadingTrack)) = value;
			}
		}

		// Token: 0x04001C26 RID: 7206
		private static readonly IntPtr NativeFieldInfoPtr_midifile;

		// Token: 0x04001C27 RID: 7207
		private static readonly IntPtr NativeFieldInfoPtr_EndMidiEvent;

		// Token: 0x04001C28 RID: 7208
		private static readonly IntPtr NativeFieldInfoPtr_SequenceTrackName;

		// Token: 0x04001C29 RID: 7209
		private static readonly IntPtr NativeFieldInfoPtr_ProgramName;

		// Token: 0x04001C2A RID: 7210
		private static readonly IntPtr NativeFieldInfoPtr_TrackInstrumentName;

		// Token: 0x04001C2B RID: 7211
		private static readonly IntPtr NativeFieldInfoPtr_TextEvent;

		// Token: 0x04001C2C RID: 7212
		private static readonly IntPtr NativeFieldInfoPtr_Copyright;

		// Token: 0x04001C2D RID: 7213
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_PulseLenght;

		// Token: 0x04001C2E RID: 7214
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MidiEvents;

		// Token: 0x04001C2F RID: 7215
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_InitialTempo;

		// Token: 0x04001C30 RID: 7216
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TempoMap;

		// Token: 0x04001C31 RID: 7217
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_Duration;

		// Token: 0x04001C32 RID: 7218
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DurationMS;

		// Token: 0x04001C33 RID: 7219
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickStart;

		// Token: 0x04001C34 RID: 7220
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickEnd;

		// Token: 0x04001C35 RID: 7221
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickLast;

		// Token: 0x04001C36 RID: 7222
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickCurrent;

		// Token: 0x04001C37 RID: 7223
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickPlayer;

		// Token: 0x04001C38 RID: 7224
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LastEventPlayed;

		// Token: 0x04001C39 RID: 7225
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickFirstNote;

		// Token: 0x04001C3A RID: 7226
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickLastNote;

		// Token: 0x04001C3B RID: 7227
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_PositionFirstNote;

		// Token: 0x04001C3C RID: 7228
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_PositionLastNote;

		// Token: 0x04001C3D RID: 7229
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_NumberBeatsMeasure;

		// Token: 0x04001C3E RID: 7230
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_NumberQuarterBeat;

		// Token: 0x04001C3F RID: 7231
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TimeSigNumerator;

		// Token: 0x04001C40 RID: 7232
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TimeSigDenominator;

		// Token: 0x04001C41 RID: 7233
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeySigSharpsFlats;

		// Token: 0x04001C42 RID: 7234
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeySigMajorMinor;

		// Token: 0x04001C43 RID: 7235
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TicksInMetronomeClick;

		// Token: 0x04001C44 RID: 7236
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote;

		// Token: 0x04001C45 RID: 7237
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote;

		// Token: 0x04001C46 RID: 7238
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote;

		// Token: 0x04001C47 RID: 7239
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TrackCount;

		// Token: 0x04001C48 RID: 7240
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LoadTime;

		// Token: 0x04001C49 RID: 7241
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LogLoadEvents;

		// Token: 0x04001C4A RID: 7242
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeepNoteOff;

		// Token: 0x04001C4B RID: 7243
		private static readonly IntPtr NativeFieldInfoPtr_KeepNoteOff;

		// Token: 0x04001C4C RID: 7244
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeepEndTrack;

		// Token: 0x04001C4D RID: 7245
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_EnableChangeTempo;

		// Token: 0x04001C4E RID: 7246
		private static readonly IntPtr NativeFieldInfoPtr_ReadyToStarted;

		// Token: 0x04001C4F RID: 7247
		private static readonly IntPtr NativeFieldInfoPtr_ReadyToPlay;

		// Token: 0x04001C50 RID: 7248
		private static readonly IntPtr NativeFieldInfoPtr_Quantization;

		// Token: 0x04001C51 RID: 7249
		private static readonly IntPtr NativeFieldInfoPtr_speed;

		// Token: 0x04001C52 RID: 7250
		private static readonly IntPtr NativeFieldInfoPtr_TickSeek;

		// Token: 0x04001C53 RID: 7251
		private static readonly IntPtr NativeFieldInfoPtr_TickFromTempoChange;

		// Token: 0x04001C54 RID: 7252
		private static readonly IntPtr NativeFieldInfoPtr_next_event;

		// Token: 0x04001C55 RID: 7253
		private static readonly IntPtr NativeFieldInfoPtr_start_msec;

		// Token: 0x04001C56 RID: 7254
		private static readonly IntPtr NativeFieldInfoPtr_cur_msec;

		// Token: 0x04001C57 RID: 7255
		private static readonly IntPtr NativeFieldInfoPtr_miditempo;

		// Token: 0x04001C58 RID: 7256
		private static readonly IntPtr NativeFieldInfoPtr_timeStartLoad;

		// Token: 0x04001C59 RID: 7257
		private static readonly IntPtr NativeFieldInfoPtr_indexLoadingTrack;

		// Token: 0x04001C5A RID: 7258
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_CurrentTempo_Public_get_Double_0;

		// Token: 0x04001C5B RID: 7259
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_CurrentTempo_Public_set_Void_Double_0;

		// Token: 0x04001C5C RID: 7260
		private static readonly IntPtr NativeMethodInfoPtr_get_Speed_Public_get_Double_0;

		// Token: 0x04001C5D RID: 7261
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001C5E RID: 7262
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Clear_Public_Void_0;

		// Token: 0x04001C5F RID: 7263
		private static readonly IntPtr NativeMethodInfoPtr_InitMidiLoadAttributes_Private_Void_0;

		// Token: 0x04001C60 RID: 7264
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Int32_Boolean_0;

		// Token: 0x04001C61 RID: 7265
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_Boolean_0;

		// Token: 0x04001C62 RID: 7266
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_Boolean_0;

		// Token: 0x04001C63 RID: 7267
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0;

		// Token: 0x04001C64 RID: 7268
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ConvertTickToTime_Public_Double_Int64_0;

		// Token: 0x04001C65 RID: 7269
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ConvertTimeToTick_Public_Int64_Double_0;

		// Token: 0x04001C66 RID: 7270
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SearchEventFromTime_Public_MPTKEvent_Double_0;

		// Token: 0x04001C67 RID: 7271
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SearchTickFromTime_Public_Int64_Double_0;

		// Token: 0x04001C68 RID: 7272
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BPM2MPQN_Public_Static_Int32_Int32_0;

		// Token: 0x04001C69 RID: 7273
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_MPQN2BPM_Public_Static_Int32_Int32_0;

		// Token: 0x04001C6A RID: 7274
		private static readonly IntPtr NativeMethodInfoPtr_NoteLength_Public_EnumLength_MPTKEvent_0;

		// Token: 0x04001C6B RID: 7275
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_DisplayMidiAttributes_Public_Void_0;

		// Token: 0x04001C6C RID: 7276
		private static readonly IntPtr NativeMethodInfoPtr_BuildOSPath_Public_Static_String_String_0;

		// Token: 0x04001C6D RID: 7277
		private static readonly IntPtr NativeMethodInfoPtr_ConvertNAudioEventsToMPTKEvents_Private_List_1_MPTKEvent_0;

		// Token: 0x04001C6E RID: 7278
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SortEvents_Public_Static_List_1_MPTKEvent_List_1_MPTKEvent_Boolean_0;

		// Token: 0x04001C6F RID: 7279
		private static readonly IntPtr NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0;

		// Token: 0x04001C70 RID: 7280
		private static readonly IntPtr NativeMethodInfoPtr_ConvertNAudioEventToMPTKEvent_Private_MPTKEvent_ObjectPublicICloneableObALInMDENInBPSiMHInUnique_0;

		// Token: 0x04001C71 RID: 7281
		private static readonly IntPtr NativeMethodInfoPtr_AnalyseTrackMidiEvent_Private_Void_0;

		// Token: 0x04001C72 RID: 7282
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ComputeDuration_Public_Void_0;

		// Token: 0x04001C73 RID: 7283
		private static readonly IntPtr NativeMethodInfoPtr_ClearMetaText_Public_Void_0;

		// Token: 0x04001C74 RID: 7284
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSpeed_Public_Void_Single_0;

		// Token: 0x04001C75 RID: 7285
		private static readonly IntPtr NativeMethodInfoPtr_ChangeQuantization_Public_Void_Int32_0;

		// Token: 0x04001C76 RID: 7286
		private static readonly IntPtr NativeMethodInfoPtr_StartMidi_Public_Void_0;

		// Token: 0x04001C77 RID: 7287
		private static readonly IntPtr NativeMethodInfoPtr_fluid_player_set_midi_tempo_Private_Void_Int32_0;

		// Token: 0x04001C78 RID: 7288
		private static readonly IntPtr NativeMethodInfoPtr_fluid_player_seek_Public_Void_Int64_0;

		// Token: 0x04001C79 RID: 7289
		private static readonly IntPtr NativeMethodInfoPtr_fluid_player_set_bpm_Private_Void_Int32_0;

		// Token: 0x04001C7A RID: 7290
		private static readonly IntPtr NativeMethodInfoPtr_fluid_player_get_bpm_Private_Int32_0;

		// Token: 0x04001C7B RID: 7291
		private static readonly IntPtr NativeMethodInfoPtr_fluid_player_callback_Public_List_1_MPTKEvent_Int32_Int32_0;

		// Token: 0x04001C7C RID: 7292
		private static readonly IntPtr NativeMethodInfoPtr_AnalyzeKeySignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0;

		// Token: 0x04001C7D RID: 7293
		private static readonly IntPtr NativeMethodInfoPtr_AnalyzeTimeSignature_Private_Void_Object1PublicObCJInNAOMObUnique_MPTKEvent_0;

		// Token: 0x04001C7E RID: 7294
		private static readonly IntPtr NativeMethodInfoPtr_BuildInfoTrack_Private_String_MPTKEvent_0;

		// Token: 0x04001C7F RID: 7295
		private static readonly IntPtr NativeMethodInfoPtr_DebugTrack_Public_Void_0;

		// Token: 0x04001C80 RID: 7296
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SearchEventFromTick_Public_Static_Int32_List_1_MPTKEvent_Int64_0;

		// Token: 0x04001C81 RID: 7297
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_LoadFile_Public_Boolean_String_Boolean_0;

		// Token: 0x04001C82 RID: 7298
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_MidiFileWriter2_0;

		// Token: 0x020000CC RID: 204
		public class MidiEventComparer : Object
		{
			// Token: 0x06002283 RID: 8835 RVA: 0x000C1CE0 File Offset: 0x000BFEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94065, XrefRangeEnd = 94066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int Compare(MPTKEvent x, MPTKEvent y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.MidiEventComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MPTKEvent_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06002284 RID: 8836 RVA: 0x000C1D60 File Offset: 0x000BFF60
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MidiEventComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiLoad.MidiEventComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.MidiEventComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002285 RID: 8837 RVA: 0x000C1DAC File Offset: 0x000BFFAC
			// Note: this type is marked as 'beforefieldinit'.
			static MidiEventComparer()
			{
				Il2CppClassPointerStore<MidiLoad.MidiEventComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "MidiEventComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiLoad.MidiEventComparer>.NativeClassPtr);
				MidiLoad.MidiEventComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MPTKEvent_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.MidiEventComparer>.NativeClassPtr, 100669096);
				MidiLoad.MidiEventComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.MidiEventComparer>.NativeClassPtr, 100669097);
			}

			// Token: 0x06002286 RID: 8838 RVA: 0x00003C40 File Offset: 0x00001E40
			public MidiEventComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001C83 RID: 7299
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_MPTKEvent_MPTKEvent_0;

			// Token: 0x04001C84 RID: 7300
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000CD RID: 205
		[ObfuscatedName("MidiPlayerTK.MidiLoad/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique : Object
		{
			// Token: 0x06002287 RID: 8839 RVA: 0x000C1E00 File Offset: 0x000C0000
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002288 RID: 8840 RVA: 0x000C1E4C File Offset: 0x000C004C
			[CallerCount(0)]
			public unsafe long _ConvertNAudioEventsToMPTKEvents_b__73_0(MPTKTempo o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_0_Internal_Int64_MPTKTempo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06002289 RID: 8841 RVA: 0x000C1EB4 File Offset: 0x000C00B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94066, XrefRangeEnd = 94108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ConvertNAudioEventsToMPTKEvents_b__73_1(MPTKTempo tempo)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(tempo);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_1_Internal_Void_MPTKTempo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600228A RID: 8842 RVA: 0x000C1F10 File Offset: 0x000C0110
			[CallerCount(0)]
			public unsafe long _MPTK_SortEvents_b__74_0(MPTKEvent o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__MPTK_SortEvents_b__74_0_Internal_Int64_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600228B RID: 8843 RVA: 0x000C1F78 File Offset: 0x000C0178
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique()
			{
				Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiLoad>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr);
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, "<>9");
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, "<>9__73_0");
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, "<>9__73_1");
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__74_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, "<>9__74_0");
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, 100669099);
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_0_Internal_Int64_MPTKTempo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, 100669100);
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_1_Internal_Void_MPTKTempo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, 100669101);
				MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeMethodInfoPtr__MPTK_SortEvents_b__74_0_Internal_Int64_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>.NativeClassPtr, 100669102);
			}

			// Token: 0x0600228C RID: 8844 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000632 RID: 1586
			// (get) Token: 0x0600228D RID: 8845 RVA: 0x000C2044 File Offset: 0x000C0244
			// (set) Token: 0x0600228E RID: 8846 RVA: 0x000C206F File Offset: 0x000C026F
			public unsafe static MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000633 RID: 1587
			// (get) Token: 0x0600228F RID: 8847 RVA: 0x000C2084 File Offset: 0x000C0284
			// (set) Token: 0x06002290 RID: 8848 RVA: 0x000C20AF File Offset: 0x000C02AF
			public unsafe static Func<MPTKTempo, long> __9__73_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MPTKTempo, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000634 RID: 1588
			// (get) Token: 0x06002291 RID: 8849 RVA: 0x000C20C4 File Offset: 0x000C02C4
			// (set) Token: 0x06002292 RID: 8850 RVA: 0x000C20EF File Offset: 0x000C02EF
			public unsafe static Action<MPTKTempo> __9__73_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MPTKTempo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__73_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000635 RID: 1589
			// (get) Token: 0x06002293 RID: 8851 RVA: 0x000C2104 File Offset: 0x000C0304
			// (set) Token: 0x06002294 RID: 8852 RVA: 0x000C212F File Offset: 0x000C032F
			public unsafe static Func<MPTKEvent, long> __9__74_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__74_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MPTKEvent, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MidiLoad.ObjectCompilerGeneratedNPrivateSealedObFu2MPInAc1MPFu2Unique.NativeFieldInfoPtr___9__74_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001C85 RID: 7301
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04001C86 RID: 7302
			private static readonly IntPtr NativeFieldInfoPtr___9__73_0;

			// Token: 0x04001C87 RID: 7303
			private static readonly IntPtr NativeFieldInfoPtr___9__73_1;

			// Token: 0x04001C88 RID: 7304
			private static readonly IntPtr NativeFieldInfoPtr___9__74_0;

			// Token: 0x04001C89 RID: 7305
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001C8A RID: 7306
			private static readonly IntPtr NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_0_Internal_Int64_MPTKTempo_0;

			// Token: 0x04001C8B RID: 7307
			private static readonly IntPtr NativeMethodInfoPtr__ConvertNAudioEventsToMPTKEvents_b__73_1_Internal_Void_MPTKTempo_0;

			// Token: 0x04001C8C RID: 7308
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_SortEvents_b__74_0_Internal_Int64_MPTKEvent_0;
		}

		// Token: 0x020000CE RID: 206
		private sealed class MethodInfoStoreGeneric_Sort_Public_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0<T>
		{
			// Token: 0x04001C8D RID: 7309
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MidiLoad.NativeMethodInfoPtr_Sort_Public_Static_Void_IList_1_T_Int32_Int32_IComparer_1_T_0, Il2CppClassPointerStore<MidiLoad>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
