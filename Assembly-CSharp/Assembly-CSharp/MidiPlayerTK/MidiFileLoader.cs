using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	// Token: 0x020000B7 RID: 183
	public class MidiFileLoader : MonoBehaviour
	{
		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001EA7 RID: 7847 RVA: 0x000ACA24 File Offset: 0x000AAC24
		// (set) Token: 0x06001EA8 RID: 7848 RVA: 0x000ACA70 File Offset: 0x000AAC70
		public unsafe string MPTK_MidiName
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 74844, RefRangeEnd = 74848, XrefRangeStart = 74839, XrefRangeEnd = 74844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001EA9 RID: 7849 RVA: 0x000ACACC File Offset: 0x000AACCC
		// (set) Token: 0x06001EAA RID: 7850 RVA: 0x000ACB1C File Offset: 0x000AAD1C
		public unsafe int MPTK_MidiIndex
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 74872, RefRangeEnd = 74873, XrefRangeStart = 74848, XrefRangeEnd = 74872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001EAB RID: 7851 RVA: 0x000ACB70 File Offset: 0x000AAD70
		public unsafe float MPTK_DurationMS
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74873, XrefRangeEnd = 74874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x06001EAC RID: 7852 RVA: 0x000ACBC0 File Offset: 0x000AADC0
		public unsafe List<MPTKEvent> MPTK_MidiEvents
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x06001EAD RID: 7853 RVA: 0x000ACC18 File Offset: 0x000AAE18
		public unsafe MidiLoad MPTK_MidiLoaded
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr3) : null;
			}
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x000ACC70 File Offset: 0x000AAE70
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000ACCB4 File Offset: 0x000AAEB4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x000ACCF8 File Offset: 0x000AAEF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 74936, RefRangeEnd = 74937, XrefRangeStart = 74874, XrefRangeEnd = 74936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(Il2CppStructArray<byte> midiBytesToLoad = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytesToLoad);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x000ACD60 File Offset: 0x000AAF60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 74937, RefRangeEnd = 74939, XrefRangeStart = 74937, XrefRangeEnd = 74937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAttributes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_SetAttributes_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000ACDA4 File Offset: 0x000AAFA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74939, XrefRangeEnd = 74943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr3) : null;
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000ACE20 File Offset: 0x000AB020
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 74950, RefRangeEnd = 74952, XrefRangeStart = 74943, XrefRangeEnd = 74950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NoMidiLoaded(string action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_NoMidiLoaded_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000ACE7C File Offset: 0x000AB07C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74952, XrefRangeEnd = 74992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_Next_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000ACEC0 File Offset: 0x000AB0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 74992, XrefRangeEnd = 75032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000ACF04 File Offset: 0x000AB104
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75032, XrefRangeEnd = 75035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKEvent.EnumLength MPTK_NoteLength(MPTKEvent note)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(note);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000ACF6C File Offset: 0x000AB16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75035, XrefRangeEnd = 75065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_Load(string filePath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000ACFD4 File Offset: 0x000AB1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75065, XrefRangeEnd = 75102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MPTK_SearchMidiToPlay(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000AD03C File Offset: 0x000AB23C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiFileLoader()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000AD088 File Offset: 0x000AB288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 75102, XrefRangeEnd = 75103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Load_b__34_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr__MPTK_Load_b__34_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000AD0F0 File Offset: 0x000AB2F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Next_b__38_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr__MPTK_Next_b__38_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000AD158 File Offset: 0x000AB358
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _MPTK_Previous_b__39_0(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.NativeMethodInfoPtr__MPTK_Previous_b__39_0_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000AD1C0 File Offset: 0x000AB3C0
		// Note: this type is marked as 'beforefieldinit'.
		static MidiFileLoader()
		{
			Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MidiFileLoader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr);
			MidiFileLoader.NativeFieldInfoPtr_midiNameToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "midiNameToPlay");
			MidiFileLoader.NativeFieldInfoPtr_midiIndexToPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "midiIndexToPlay");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_LogLoadEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_LogLoadEvents");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepNoteOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_KeepNoteOff");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepEndTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_KeepEndTrack");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_InitialTempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_InitialTempo");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_Duration");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_TickLast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_TickLast");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_NumberBeatsMeasure");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberQuarterBeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_NumberQuarterBeat");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_TimeSigNumerator");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_TimeSigDenominator");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_KeySigSharpsFlats");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigMajorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_KeySigMajorMinor");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_TicksInMetronomeClick");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_No32ndNotesInQuarterNote");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_MicrosecondsPerQuarterNote");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_DeltaTicksPerQuarterNote");
			MidiFileLoader.NativeFieldInfoPtr_MPTK_TrackCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "MPTK_TrackCount");
			MidiFileLoader.NativeFieldInfoPtr_midiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "midiLoaded");
			MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668439);
			MidiFileLoader.NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668440);
			MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668441);
			MidiFileLoader.NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668442);
			MidiFileLoader.NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668443);
			MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668444);
			MidiFileLoader.NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668445);
			MidiFileLoader.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668446);
			MidiFileLoader.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668447);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668448);
			MidiFileLoader.NativeMethodInfoPtr_SetAttributes_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668449);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668450);
			MidiFileLoader.NativeMethodInfoPtr_NoMidiLoaded_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668451);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_Next_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668452);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_Previous_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668453);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668454);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668455);
			MidiFileLoader.NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668456);
			MidiFileLoader.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668457);
			MidiFileLoader.NativeMethodInfoPtr__MPTK_Load_b__34_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668458);
			MidiFileLoader.NativeMethodInfoPtr__MPTK_Next_b__38_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668459);
			MidiFileLoader.NativeMethodInfoPtr__MPTK_Previous_b__39_0_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, 100668460);
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000057FC File Offset: 0x000039FC
		public MidiFileLoader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001EBF RID: 7871 RVA: 0x000AD538 File Offset: 0x000AB738
		// (set) Token: 0x06001EC0 RID: 7872 RVA: 0x000AD561 File Offset: 0x000AB761
		public unsafe string midiNameToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiNameToPlay);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiNameToPlay), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x000AD588 File Offset: 0x000AB788
		// (set) Token: 0x06001EC2 RID: 7874 RVA: 0x000AD5B0 File Offset: 0x000AB7B0
		public unsafe int midiIndexToPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiIndexToPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiIndexToPlay)) = value;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001EC3 RID: 7875 RVA: 0x000AD5D4 File Offset: 0x000AB7D4
		// (set) Token: 0x06001EC4 RID: 7876 RVA: 0x000AD5FC File Offset: 0x000AB7FC
		public unsafe bool MPTK_LogLoadEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_LogLoadEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_LogLoadEvents)) = value;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x000AD620 File Offset: 0x000AB820
		// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x000AD648 File Offset: 0x000AB848
		public unsafe bool MPTK_KeepNoteOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepNoteOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepNoteOff)) = value;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x000AD66C File Offset: 0x000AB86C
		// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x000AD694 File Offset: 0x000AB894
		public unsafe bool MPTK_KeepEndTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepEndTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeepEndTrack)) = value;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x000AD6B8 File Offset: 0x000AB8B8
		// (set) Token: 0x06001ECA RID: 7882 RVA: 0x000AD6E0 File Offset: 0x000AB8E0
		public unsafe double MPTK_InitialTempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_InitialTempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_InitialTempo)) = value;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001ECB RID: 7883 RVA: 0x000AD704 File Offset: 0x000AB904
		// (set) Token: 0x06001ECC RID: 7884 RVA: 0x000AD72C File Offset: 0x000AB92C
		public unsafe TimeSpan MPTK_Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_Duration)) = value;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001ECD RID: 7885 RVA: 0x000AD750 File Offset: 0x000AB950
		// (set) Token: 0x06001ECE RID: 7886 RVA: 0x000AD778 File Offset: 0x000AB978
		public unsafe long MPTK_TickLast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TickLast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TickLast)) = value;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001ECF RID: 7887 RVA: 0x000AD79C File Offset: 0x000AB99C
		// (set) Token: 0x06001ED0 RID: 7888 RVA: 0x000AD7C4 File Offset: 0x000AB9C4
		public unsafe int MPTK_NumberBeatsMeasure
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberBeatsMeasure)) = value;
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x000AD7E8 File Offset: 0x000AB9E8
		// (set) Token: 0x06001ED2 RID: 7890 RVA: 0x000AD810 File Offset: 0x000ABA10
		public unsafe int MPTK_NumberQuarterBeat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberQuarterBeat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_NumberQuarterBeat)) = value;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x000AD834 File Offset: 0x000ABA34
		// (set) Token: 0x06001ED4 RID: 7892 RVA: 0x000AD85C File Offset: 0x000ABA5C
		public unsafe int MPTK_TimeSigNumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigNumerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigNumerator)) = value;
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000AD880 File Offset: 0x000ABA80
		// (set) Token: 0x06001ED6 RID: 7894 RVA: 0x000AD8A8 File Offset: 0x000ABAA8
		public unsafe int MPTK_TimeSigDenominator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigDenominator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TimeSigDenominator)) = value;
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000AD8CC File Offset: 0x000ABACC
		// (set) Token: 0x06001ED8 RID: 7896 RVA: 0x000AD8F4 File Offset: 0x000ABAF4
		public unsafe int MPTK_KeySigSharpsFlats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigSharpsFlats)) = value;
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000AD918 File Offset: 0x000ABB18
		// (set) Token: 0x06001EDA RID: 7898 RVA: 0x000AD940 File Offset: 0x000ABB40
		public unsafe int MPTK_KeySigMajorMinor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigMajorMinor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_KeySigMajorMinor)) = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000AD964 File Offset: 0x000ABB64
		// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000AD98C File Offset: 0x000ABB8C
		public unsafe int MPTK_TicksInMetronomeClick
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TicksInMetronomeClick)) = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x000AD9B0 File Offset: 0x000ABBB0
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x000AD9D8 File Offset: 0x000ABBD8
		public unsafe int MPTK_No32ndNotesInQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote)) = value;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x000AD9FC File Offset: 0x000ABBFC
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x000ADA24 File Offset: 0x000ABC24
		public unsafe int MPTK_MicrosecondsPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote)) = value;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x000ADA48 File Offset: 0x000ABC48
		// (set) Token: 0x06001EE2 RID: 7906 RVA: 0x000ADA70 File Offset: 0x000ABC70
		public unsafe int MPTK_DeltaTicksPerQuarterNote
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote)) = value;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x000ADA94 File Offset: 0x000ABC94
		// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x000ADABC File Offset: 0x000ABCBC
		public unsafe int MPTK_TrackCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TrackCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_MPTK_TrackCount)) = value;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x000ADAE0 File Offset: 0x000ABCE0
		// (set) Token: 0x06001EE6 RID: 7910 RVA: 0x000ADB14 File Offset: 0x000ABD14
		public unsafe MidiLoad midiLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiLoaded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiLoad>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.NativeFieldInfoPtr_midiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001945 RID: 6469
		private static readonly IntPtr NativeFieldInfoPtr_midiNameToPlay;

		// Token: 0x04001946 RID: 6470
		private static readonly IntPtr NativeFieldInfoPtr_midiIndexToPlay;

		// Token: 0x04001947 RID: 6471
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_LogLoadEvents;

		// Token: 0x04001948 RID: 6472
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeepNoteOff;

		// Token: 0x04001949 RID: 6473
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeepEndTrack;

		// Token: 0x0400194A RID: 6474
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_InitialTempo;

		// Token: 0x0400194B RID: 6475
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_Duration;

		// Token: 0x0400194C RID: 6476
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TickLast;

		// Token: 0x0400194D RID: 6477
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_NumberBeatsMeasure;

		// Token: 0x0400194E RID: 6478
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_NumberQuarterBeat;

		// Token: 0x0400194F RID: 6479
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TimeSigNumerator;

		// Token: 0x04001950 RID: 6480
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TimeSigDenominator;

		// Token: 0x04001951 RID: 6481
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeySigSharpsFlats;

		// Token: 0x04001952 RID: 6482
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_KeySigMajorMinor;

		// Token: 0x04001953 RID: 6483
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TicksInMetronomeClick;

		// Token: 0x04001954 RID: 6484
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_No32ndNotesInQuarterNote;

		// Token: 0x04001955 RID: 6485
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_MicrosecondsPerQuarterNote;

		// Token: 0x04001956 RID: 6486
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_DeltaTicksPerQuarterNote;

		// Token: 0x04001957 RID: 6487
		private static readonly IntPtr NativeFieldInfoPtr_MPTK_TrackCount;

		// Token: 0x04001958 RID: 6488
		private static readonly IntPtr NativeFieldInfoPtr_midiLoaded;

		// Token: 0x04001959 RID: 6489
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiName_Public_get_String_0;

		// Token: 0x0400195A RID: 6490
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiName_Public_set_Void_String_0;

		// Token: 0x0400195B RID: 6491
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiIndex_Public_get_Int32_0;

		// Token: 0x0400195C RID: 6492
		private static readonly IntPtr NativeMethodInfoPtr_set_MPTK_MidiIndex_Public_set_Void_Int32_0;

		// Token: 0x0400195D RID: 6493
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_DurationMS_Public_get_Single_0;

		// Token: 0x0400195E RID: 6494
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiEvents_Public_get_List_1_MPTKEvent_0;

		// Token: 0x0400195F RID: 6495
		private static readonly IntPtr NativeMethodInfoPtr_get_MPTK_MidiLoaded_Public_get_MidiLoad_0;

		// Token: 0x04001960 RID: 6496
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04001961 RID: 6497
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04001962 RID: 6498
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001963 RID: 6499
		private static readonly IntPtr NativeMethodInfoPtr_SetAttributes_Private_Void_0;

		// Token: 0x04001964 RID: 6500
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_ReadMidiEvents_Public_List_1_MPTKEvent_Int64_Int64_0;

		// Token: 0x04001965 RID: 6501
		private static readonly IntPtr NativeMethodInfoPtr_NoMidiLoaded_Private_Void_String_0;

		// Token: 0x04001966 RID: 6502
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Next_Public_Void_0;

		// Token: 0x04001967 RID: 6503
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Previous_Public_Void_0;

		// Token: 0x04001968 RID: 6504
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_NoteLength_Public_EnumLength_MPTKEvent_0;

		// Token: 0x04001969 RID: 6505
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_Load_Public_Boolean_String_0;

		// Token: 0x0400196A RID: 6506
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_SearchMidiToPlay_Public_Boolean_String_0;

		// Token: 0x0400196B RID: 6507
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400196C RID: 6508
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Load_b__34_0_Private_Boolean_String_0;

		// Token: 0x0400196D RID: 6509
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Next_b__38_0_Private_Boolean_String_0;

		// Token: 0x0400196E RID: 6510
		private static readonly IntPtr NativeMethodInfoPtr__MPTK_Previous_b__39_0_Private_Boolean_String_0;

		// Token: 0x020000B8 RID: 184
		[ObfuscatedName("MidiPlayerTK.MidiFileLoader/<>c__DisplayClass42_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStnaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06001EE7 RID: 7911 RVA: 0x000ADB3C File Offset: 0x000ABD3C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStnaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EE8 RID: 7912 RVA: 0x000ADB88 File Offset: 0x000ABD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MPTK_SearchMidiToPlay_b__0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EE9 RID: 7913 RVA: 0x000ADBF0 File Offset: 0x000ABDF0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStnaUnique()
			{
				Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiFileLoader>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr);
				MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, "name");
				MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100668461);
				MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique>.NativeClassPtr, 100668462);
			}

			// Token: 0x06001EEA RID: 7914 RVA: 0x00003C40 File Offset: 0x00001E40
			public ObjectCompilerGeneratedNPrivateSealedStnaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005A2 RID: 1442
			// (get) Token: 0x06001EEB RID: 7915 RVA: 0x000ADC58 File Offset: 0x000ABE58
			// (set) Token: 0x06001EEC RID: 7916 RVA: 0x000ADC81 File Offset: 0x000ABE81
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiFileLoader.ObjectCompilerGeneratedNPrivateSealedStnaUnique.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400196F RID: 6511
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04001970 RID: 6512
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001971 RID: 6513
			private static readonly IntPtr NativeMethodInfoPtr__MPTK_SearchMidiToPlay_b__0_Internal_Boolean_String_0;
		}
	}
}
