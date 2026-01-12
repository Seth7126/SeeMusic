using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x02000094 RID: 148
	public static class MidiConversion : global::Il2CppSystem.Object
	{
		// Token: 0x06000DCB RID: 3531 RVA: 0x0003E7E8 File Offset: 0x0003C9E8
		[CallerCount(0)]
		public unsafe static int MidiIndex(NoteEnum note, AccidentalEnum accidental, OctaveEnum octave)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref note;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accidental;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref octave;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DCC RID: 3532 RVA: 0x0003E864 File Offset: 0x0003CA64
		[CallerCount(0)]
		public unsafe static int MidiIndex(this MidiEvents.NoteDef n)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref n;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteDef_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DCD RID: 3533 RVA: 0x0003E8B8 File Offset: 0x0003CAB8
		[CallerCount(0)]
		public unsafe static int MidiIndex(this OctaveEnum octave)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref octave;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x0003E90C File Offset: 0x0003CB0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951034, XrefRangeEnd = 951049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte NoteToMidiIndex(string aMidiString)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(aMidiString);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_NoteToMidiIndex_Public_Static_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DCF RID: 3535 RVA: 0x0003E964 File Offset: 0x0003CB64
		[CallerCount(0)]
		public unsafe static int GetByteVolume(float aVolume)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aVolume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD0 RID: 3536 RVA: 0x0003E9B8 File Offset: 0x0003CBB8
		[CallerCount(0)]
		public unsafe static int ToByteVolume(this float volume)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToByteVolume_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD1 RID: 3537 RVA: 0x0003EA0C File Offset: 0x0003CC0C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 951049, RefRangeEnd = 951053, XrefRangeStart = 951049, XrefRangeEnd = 951049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetMidiVolume(float aVolume)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aVolume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetMidiVolume_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD2 RID: 3538 RVA: 0x0003EA60 File Offset: 0x0003CC60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 951053, RefRangeEnd = 951055, XrefRangeStart = 951053, XrefRangeEnd = 951053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetByteVolume(float aVolume, int aStreamVolume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aVolume;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aStreamVolume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DD3 RID: 3539 RVA: 0x0003EAC8 File Offset: 0x0003CCC8
		[CallerCount(0)]
		public unsafe static byte OctaveMidiIndex(byte anOctaveIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref anOctaveIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_OctaveMidiIndex_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD4 RID: 3540 RVA: 0x0003EB1C File Offset: 0x0003CD1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 951061, RefRangeEnd = 951062, XrefRangeStart = 951055, XrefRangeEnd = 951061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AccidentalShift(string anAccidental)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(anAccidental);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_AccidentalShift_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD5 RID: 3541 RVA: 0x0003EB74 File Offset: 0x0003CD74
		[CallerCount(0)]
		public unsafe static byte BaseMidiIndex(char aNoteName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNoteName;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD6 RID: 3542 RVA: 0x0003EBC8 File Offset: 0x0003CDC8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 470334, RefRangeEnd = 470348, XrefRangeStart = 470334, XrefRangeEnd = 470348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToBaseMidiIndex(this int aMidiIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToBaseMidiIndex_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD7 RID: 3543 RVA: 0x0003EC1C File Offset: 0x0003CE1C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 470334, RefRangeEnd = 470348, XrefRangeStart = 470334, XrefRangeEnd = 470348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int BaseMidiIndex(int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD8 RID: 3544 RVA: 0x0003EC70 File Offset: 0x0003CE70
		[CallerCount(0)]
		public unsafe static bool IsBlackKey(int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DD9 RID: 3545 RVA: 0x0003ECC4 File Offset: 0x0003CEC4
		[CallerCount(0)]
		public unsafe static bool IsWhiteKey(int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDA RID: 3546 RVA: 0x0003ED18 File Offset: 0x0003CF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951062, XrefRangeEnd = 951078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToIntervalBaseIndex(this string anIntervalName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(anIntervalName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToIntervalBaseIndex_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDB RID: 3547 RVA: 0x0003ED70 File Offset: 0x0003CF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951078, XrefRangeEnd = 951094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntervalEnum ToIntervalBaseEnum(this string anIntervalName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(anIntervalName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToIntervalBaseEnum_Public_Static_IntervalEnum_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0003EDC8 File Offset: 0x0003CFC8
		[CallerCount(0)]
		public unsafe static ToneEnum ToToneEnum(this int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0003EE1C File Offset: 0x0003D01C
		[CallerCount(0)]
		public unsafe static ToneEnum GetBaseToneFromMidiIndex(int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetBaseToneFromMidiIndex_Public_Static_ToneEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDE RID: 3550 RVA: 0x0003EE70 File Offset: 0x0003D070
		[CallerCount(0)]
		public unsafe static Color ToColor(this NoteEnum aNote)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToColor_Public_Static_Color_NoteEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0003EEC4 File Offset: 0x0003D0C4
		[CallerCount(0)]
		public unsafe static ToneEnum ToToneEnum(this NoteEnum aNote)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aNote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_NoteEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE0 RID: 3552 RVA: 0x0003EF18 File Offset: 0x0003D118
		[CallerCount(0)]
		public unsafe static Color ToColor(this ToneEnum aTone)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aTone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToColor_Public_Static_Color_ToneEnum_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE1 RID: 3553 RVA: 0x0003EF6C File Offset: 0x0003D16C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951094, XrefRangeEnd = 951095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToToneEnglishName(this int midiIndex, char separator = '/')
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToToneEnglishName_Public_Static_String_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000DE2 RID: 3554 RVA: 0x0003EFD0 File Offset: 0x0003D1D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951095, XrefRangeEnd = 951103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetToneNameFromMidiIndex(int aMidiIdx, char separator = '/', TheorySystemEnum aTheorySystem = TheorySystemEnum.ToneNames, KeySignatureEnum aKeySignature = KeySignatureEnum.CMaj_AMin)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aTheorySystem;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aKeySignature;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetToneNameFromMidiIndex_Public_Static_String_Int32_Char_TheorySystemEnum_KeySignatureEnum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000DE3 RID: 3555 RVA: 0x0003F058 File Offset: 0x0003D258
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 951124, RefRangeEnd = 951126, XrefRangeStart = 951103, XrefRangeEnd = 951124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetToneEnglishNameFromMidiIndex(int aMidiIdx, char separator = '/')
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetToneEnglishNameFromMidiIndex_Public_Static_String_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x0003F0BC File Offset: 0x0003D2BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 951163, RefRangeEnd = 951165, XrefRangeStart = 951126, XrefRangeEnd = 951163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetToneSolfageNameFromMidiIndex(int aMidiIdx, KeySignatureEnum aKeySignature = KeySignatureEnum.CMaj_AMin, char separator = '/')
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aKeySignature;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref separator;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetToneSolfageNameFromMidiIndex_Public_Static_String_Int32_KeySignatureEnum_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x0003F130 File Offset: 0x0003D330
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 951165, RefRangeEnd = 951168, XrefRangeStart = 951165, XrefRangeEnd = 951165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color GetToneColorFromMidiIndex(int aMidiIdx)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aMidiIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_GetToneColorFromMidiIndex_Public_Static_Color_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0003F184 File Offset: 0x0003D384
		[CallerCount(0)]
		public unsafe static Color HexToRGB(int r, int g, int b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref g;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_HexToRGB_Public_Static_Color_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0003F200 File Offset: 0x0003D400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951168, XrefRangeEnd = 951191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int MidiStringToMidiIndex(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_MidiStringToMidiIndex_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0003F258 File Offset: 0x0003D458
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 951191, XrefRangeEnd = 951198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToFreq(this int midiIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiConversion.NativeMethodInfoPtr_ToFreq_Public_Static_Double_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0003F2AC File Offset: 0x0003D4AC
		// Note: this type is marked as 'beforefieldinit'.
		static MidiConversion()
		{
			Il2CppClassPointerStore<MidiConversion>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MidiConversion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr);
			MidiConversion.NativeFieldInfoPtr_theorySystem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, "theorySystem");
			MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664690);
			MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteDef_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664691);
			MidiConversion.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664692);
			MidiConversion.NativeMethodInfoPtr_NoteToMidiIndex_Public_Static_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664693);
			MidiConversion.NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664694);
			MidiConversion.NativeMethodInfoPtr_ToByteVolume_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664695);
			MidiConversion.NativeMethodInfoPtr_GetMidiVolume_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664696);
			MidiConversion.NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664697);
			MidiConversion.NativeMethodInfoPtr_OctaveMidiIndex_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664698);
			MidiConversion.NativeMethodInfoPtr_AccidentalShift_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664699);
			MidiConversion.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664700);
			MidiConversion.NativeMethodInfoPtr_ToBaseMidiIndex_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664701);
			MidiConversion.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664702);
			MidiConversion.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664703);
			MidiConversion.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664704);
			MidiConversion.NativeMethodInfoPtr_ToIntervalBaseIndex_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664705);
			MidiConversion.NativeMethodInfoPtr_ToIntervalBaseEnum_Public_Static_IntervalEnum_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664706);
			MidiConversion.NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664707);
			MidiConversion.NativeMethodInfoPtr_GetBaseToneFromMidiIndex_Public_Static_ToneEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664708);
			MidiConversion.NativeMethodInfoPtr_ToColor_Public_Static_Color_NoteEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664709);
			MidiConversion.NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_NoteEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664710);
			MidiConversion.NativeMethodInfoPtr_ToColor_Public_Static_Color_ToneEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664711);
			MidiConversion.NativeMethodInfoPtr_ToToneEnglishName_Public_Static_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664712);
			MidiConversion.NativeMethodInfoPtr_GetToneNameFromMidiIndex_Public_Static_String_Int32_Char_TheorySystemEnum_KeySignatureEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664713);
			MidiConversion.NativeMethodInfoPtr_GetToneEnglishNameFromMidiIndex_Public_Static_String_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664714);
			MidiConversion.NativeMethodInfoPtr_GetToneSolfageNameFromMidiIndex_Public_Static_String_Int32_KeySignatureEnum_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664715);
			MidiConversion.NativeMethodInfoPtr_GetToneColorFromMidiIndex_Public_Static_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664716);
			MidiConversion.NativeMethodInfoPtr_HexToRGB_Public_Static_Color_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664717);
			MidiConversion.NativeMethodInfoPtr_MidiStringToMidiIndex_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664718);
			MidiConversion.NativeMethodInfoPtr_ToFreq_Public_Static_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiConversion>.NativeClassPtr, 100664719);
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiConversion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x0003F548 File Offset: 0x0003D748
		// (set) Token: 0x06000DEC RID: 3564 RVA: 0x0003F566 File Offset: 0x0003D766
		public unsafe static TheorySystemEnum theorySystem
		{
			get
			{
				TheorySystemEnum theorySystemEnum;
				IL2CPP.il2cpp_field_static_get_value(MidiConversion.NativeFieldInfoPtr_theorySystem, (void*)(&theorySystemEnum));
				return theorySystemEnum;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiConversion.NativeFieldInfoPtr_theorySystem, (void*)(&value));
			}
		}

		// Token: 0x0400096C RID: 2412
		private static readonly IntPtr NativeFieldInfoPtr_theorySystem;

		// Token: 0x0400096D RID: 2413
		private static readonly IntPtr NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteEnum_AccidentalEnum_OctaveEnum_0;

		// Token: 0x0400096E RID: 2414
		private static readonly IntPtr NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_NoteDef_0;

		// Token: 0x0400096F RID: 2415
		private static readonly IntPtr NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_0;

		// Token: 0x04000970 RID: 2416
		private static readonly IntPtr NativeMethodInfoPtr_NoteToMidiIndex_Public_Static_Byte_String_0;

		// Token: 0x04000971 RID: 2417
		private static readonly IntPtr NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_0;

		// Token: 0x04000972 RID: 2418
		private static readonly IntPtr NativeMethodInfoPtr_ToByteVolume_Public_Static_Int32_Single_0;

		// Token: 0x04000973 RID: 2419
		private static readonly IntPtr NativeMethodInfoPtr_GetMidiVolume_Public_Static_Int32_Single_0;

		// Token: 0x04000974 RID: 2420
		private static readonly IntPtr NativeMethodInfoPtr_GetByteVolume_Public_Static_Int32_Single_Int32_0;

		// Token: 0x04000975 RID: 2421
		private static readonly IntPtr NativeMethodInfoPtr_OctaveMidiIndex_Public_Static_Byte_Byte_0;

		// Token: 0x04000976 RID: 2422
		private static readonly IntPtr NativeMethodInfoPtr_AccidentalShift_Public_Static_Int32_String_0;

		// Token: 0x04000977 RID: 2423
		private static readonly IntPtr NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Char_0;

		// Token: 0x04000978 RID: 2424
		private static readonly IntPtr NativeMethodInfoPtr_ToBaseMidiIndex_Public_Static_Int32_Int32_0;

		// Token: 0x04000979 RID: 2425
		private static readonly IntPtr NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0;

		// Token: 0x0400097A RID: 2426
		private static readonly IntPtr NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0;

		// Token: 0x0400097B RID: 2427
		private static readonly IntPtr NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0;

		// Token: 0x0400097C RID: 2428
		private static readonly IntPtr NativeMethodInfoPtr_ToIntervalBaseIndex_Public_Static_Int32_String_0;

		// Token: 0x0400097D RID: 2429
		private static readonly IntPtr NativeMethodInfoPtr_ToIntervalBaseEnum_Public_Static_IntervalEnum_String_0;

		// Token: 0x0400097E RID: 2430
		private static readonly IntPtr NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_Int32_0;

		// Token: 0x0400097F RID: 2431
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseToneFromMidiIndex_Public_Static_ToneEnum_Int32_0;

		// Token: 0x04000980 RID: 2432
		private static readonly IntPtr NativeMethodInfoPtr_ToColor_Public_Static_Color_NoteEnum_0;

		// Token: 0x04000981 RID: 2433
		private static readonly IntPtr NativeMethodInfoPtr_ToToneEnum_Public_Static_ToneEnum_NoteEnum_0;

		// Token: 0x04000982 RID: 2434
		private static readonly IntPtr NativeMethodInfoPtr_ToColor_Public_Static_Color_ToneEnum_0;

		// Token: 0x04000983 RID: 2435
		private static readonly IntPtr NativeMethodInfoPtr_ToToneEnglishName_Public_Static_String_Int32_Char_0;

		// Token: 0x04000984 RID: 2436
		private static readonly IntPtr NativeMethodInfoPtr_GetToneNameFromMidiIndex_Public_Static_String_Int32_Char_TheorySystemEnum_KeySignatureEnum_0;

		// Token: 0x04000985 RID: 2437
		private static readonly IntPtr NativeMethodInfoPtr_GetToneEnglishNameFromMidiIndex_Public_Static_String_Int32_Char_0;

		// Token: 0x04000986 RID: 2438
		private static readonly IntPtr NativeMethodInfoPtr_GetToneSolfageNameFromMidiIndex_Public_Static_String_Int32_KeySignatureEnum_Char_0;

		// Token: 0x04000987 RID: 2439
		private static readonly IntPtr NativeMethodInfoPtr_GetToneColorFromMidiIndex_Public_Static_Color_Int32_0;

		// Token: 0x04000988 RID: 2440
		private static readonly IntPtr NativeMethodInfoPtr_HexToRGB_Public_Static_Color_Int32_Int32_Int32_0;

		// Token: 0x04000989 RID: 2441
		private static readonly IntPtr NativeMethodInfoPtr_MidiStringToMidiIndex_Public_Static_Int32_String_0;

		// Token: 0x0400098A RID: 2442
		private static readonly IntPtr NativeMethodInfoPtr_ToFreq_Public_Static_Double_Int32_0;
	}
}
