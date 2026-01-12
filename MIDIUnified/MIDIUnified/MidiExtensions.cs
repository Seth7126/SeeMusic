using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using UnityEngine;

// Token: 0x0200005A RID: 90
public static class MidiExtensions : global::Il2CppSystem.Object
{
	// Token: 0x0600099D RID: 2461 RVA: 0x0002C410 File Offset: 0x0002A610
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948568, RefRangeEnd = 948570, XrefRangeStart = 948546, XrefRangeEnd = 948568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static void Log(this Il2CppStructArray<byte> data, int deviceId, string prefix = "", string format = "X")
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
		ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_String_String_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0002C4A0 File Offset: 0x0002A6A0
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 948574, RefRangeEnd = 948578, XrefRangeStart = 948570, XrefRangeEnd = 948574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int ToInt(this Enum enumValue)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(enumValue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600099F RID: 2463 RVA: 0x0002C500 File Offset: 0x0002A700
	[CallerCount(20)]
	[CachedScanResults(RefRangeStart = 708090, RefRangeEnd = 708110, XrefRangeStart = 708090, XrefRangeEnd = 708110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ControllerEnum ToControllerEnum(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A0 RID: 2464 RVA: 0x0002C554 File Offset: 0x0002A754
	[CallerCount(0)]
	public unsafe static int ToRawMidiCommand(int command, int channel)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref command;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009A1 RID: 2465 RVA: 0x0002C5BC File Offset: 0x0002A7BC
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 948578, RefRangeEnd = 948582, XrefRangeStart = 948578, XrefRangeEnd = 948578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int ToMidiCommand(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiCommand_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x0002C610 File Offset: 0x0002A810
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948582, RefRangeEnd = 948584, XrefRangeStart = 948582, XrefRangeEnd = 948582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int ToMidiChannel(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiChannel_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x0002C664 File Offset: 0x0002A864
	[CallerCount(0)]
	public unsafe static int ToVolume(this float volume)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToVolume_Public_Static_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A4 RID: 2468 RVA: 0x0002C6B8 File Offset: 0x0002A8B8
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 948584, RefRangeEnd = 948587, XrefRangeStart = 948584, XrefRangeEnd = 948584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static float ToVolume(this int attack)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref attack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToVolume_Public_Static_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A5 RID: 2469 RVA: 0x0002C70C File Offset: 0x0002A90C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948588, RefRangeEnd = 948590, XrefRangeStart = 948587, XrefRangeEnd = 948588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color ToMidiColor(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A6 RID: 2470 RVA: 0x0002C760 File Offset: 0x0002A960
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948590, RefRangeEnd = 948591, XrefRangeStart = 948590, XrefRangeEnd = 948590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsToneON(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A7 RID: 2471 RVA: 0x0002C7B4 File Offset: 0x0002A9B4
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948591, RefRangeEnd = 948593, XrefRangeStart = 948591, XrefRangeEnd = 948591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsToneOFF(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009A8 RID: 2472 RVA: 0x0002C808 File Offset: 0x0002AA08
	[CallerCount(0)]
	public unsafe static int ShiftL(this int i, int bits)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ShiftL_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009A9 RID: 2473 RVA: 0x0002C870 File Offset: 0x0002AA70
	[CallerCount(0)]
	public unsafe static int ShiftR(this int i, int bits)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ShiftR_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x0002C8D8 File Offset: 0x0002AAD8
	[CallerCount(0)]
	public unsafe static int WriteBit(this int i, byte bit, bool bitValue)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bit;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bitValue;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_WriteBit_Public_Static_Int32_Int32_Byte_Boolean_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x0002C954 File Offset: 0x0002AB54
	[CallerCount(0)]
	public unsafe static bool ReadBit(this int i, byte bit)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bit;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ReadBit_Public_Static_Boolean_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0002C9BC File Offset: 0x0002ABBC
	[CallerCount(0)]
	public unsafe static bool IsInByteRange(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x0002CA10 File Offset: 0x0002AC10
	[CallerCount(0)]
	public unsafe static bool IsInMidiRange(this int pitch)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref pitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009AE RID: 2478 RVA: 0x0002CA64 File Offset: 0x0002AC64
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948593, RefRangeEnd = 948594, XrefRangeStart = 948593, XrefRangeEnd = 948593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int Octave(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_Octave_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009AF RID: 2479 RVA: 0x0002CAB8 File Offset: 0x0002ACB8
	[CallerCount(0)]
	public unsafe static int PositionInOctave(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PositionInOctave_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x0002CB0C File Offset: 0x0002AD0C
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 948594, RefRangeEnd = 948597, XrefRangeStart = 948594, XrefRangeEnd = 948594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsInChannelRange(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x0002CB60 File Offset: 0x0002AD60
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948597, XrefRangeEnd = 948598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsWhiteKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0002CBB4 File Offset: 0x0002ADB4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948598, XrefRangeEnd = 948599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBlackKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0002CC08 File Offset: 0x0002AE08
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 948600, RefRangeEnd = 948604, XrefRangeStart = 948599, XrefRangeEnd = 948600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int BaseMidiIndex(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0002CC5C File Offset: 0x0002AE5C
	[CallerCount(0)]
	public unsafe static int MidiIndex(this OctaveEnum o, int shift = 24)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref o;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shift;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948606, RefRangeEnd = 948607, XrefRangeStart = 948604, XrefRangeEnd = 948606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int PrevWhiteKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0002CD18 File Offset: 0x0002AF18
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948609, RefRangeEnd = 948610, XrefRangeStart = 948607, XrefRangeEnd = 948609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int NextWhiteKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_NextWhiteKey_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x0002CD6C File Offset: 0x0002AF6C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948612, RefRangeEnd = 948613, XrefRangeStart = 948610, XrefRangeEnd = 948612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int PrevBlackKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PrevBlackKey_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948615, RefRangeEnd = 948616, XrefRangeStart = 948613, XrefRangeEnd = 948615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static int NextBlackKey(this int i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_NextBlackKey_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x0002CE14 File Offset: 0x0002B014
	[CallerCount(0)]
	public unsafe static byte ToRawMidiCommand(byte command, byte channel)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref command;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Byte_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009BA RID: 2490 RVA: 0x0002CE7C File Offset: 0x0002B07C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948616, RefRangeEnd = 948618, XrefRangeStart = 948616, XrefRangeEnd = 948616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static ControllerEnum ToControllerEnum(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009BB RID: 2491 RVA: 0x0002CED0 File Offset: 0x0002B0D0
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 948618, RefRangeEnd = 948626, XrefRangeStart = 948618, XrefRangeEnd = 948618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte ToMidiCommand(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiCommand_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x0002CF24 File Offset: 0x0002B124
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 948626, RefRangeEnd = 948629, XrefRangeStart = 948626, XrefRangeEnd = 948626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte ToMidiChannel(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiChannel_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0002CF78 File Offset: 0x0002B178
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948629, XrefRangeEnd = 948630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static Color ToMidiColor(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x0002CFCC File Offset: 0x0002B1CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948630, RefRangeEnd = 948631, XrefRangeStart = 948630, XrefRangeEnd = 948630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsToneON(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x0002D020 File Offset: 0x0002B220
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 948591, RefRangeEnd = 948593, XrefRangeStart = 948591, XrefRangeEnd = 948593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsToneOFF(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0002D074 File Offset: 0x0002B274
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948631, RefRangeEnd = 948632, XrefRangeStart = 948631, XrefRangeEnd = 948631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsControlChange(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsControlChange_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x0002D0C8 File Offset: 0x0002B2C8
	[CallerCount(0)]
	public unsafe static byte ShiftL(this byte i, int bits)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ShiftL_Public_Static_Byte_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0002D130 File Offset: 0x0002B330
	[CallerCount(0)]
	public unsafe static byte ShiftR(this byte i, int bits)
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bits;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_ShiftR_Public_Static_Byte_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x0002D198 File Offset: 0x0002B398
	[CallerCount(21)]
	[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsInByteRange(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0002D1EC File Offset: 0x0002B3EC
	[CallerCount(0)]
	public unsafe static bool IsInMidiRange(this byte pitch)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref pitch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x0002D240 File Offset: 0x0002B440
	[CallerCount(0)]
	public unsafe static byte Octave(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_Octave_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0002D294 File Offset: 0x0002B494
	[CallerCount(0)]
	public unsafe static byte PositionInOctave(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PositionInOctave_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0002D2E8 File Offset: 0x0002B4E8
	[CallerCount(0)]
	public unsafe static bool IsInChannelRange(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0002D33C File Offset: 0x0002B53C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948632, XrefRangeEnd = 948633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsWhiteKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0002D390 File Offset: 0x0002B590
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948633, XrefRangeEnd = 948634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static bool IsBlackKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0002D3E4 File Offset: 0x0002B5E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 948634, XrefRangeEnd = 948635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte BaseMidiIndex(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0002D438 File Offset: 0x0002B638
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948637, RefRangeEnd = 948638, XrefRangeStart = 948635, XrefRangeEnd = 948637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte PrevWhiteKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0002D48C File Offset: 0x0002B68C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948640, RefRangeEnd = 948641, XrefRangeStart = 948638, XrefRangeEnd = 948640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte NextWhiteKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_NextWhiteKey_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0002D4E0 File Offset: 0x0002B6E0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948643, RefRangeEnd = 948644, XrefRangeStart = 948641, XrefRangeEnd = 948643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte PrevBlackKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_PrevBlackKey_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0002D534 File Offset: 0x0002B734
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 948646, RefRangeEnd = 948647, XrefRangeStart = 948644, XrefRangeEnd = 948646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe static byte NextBlackKey(this byte i)
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref i;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiExtensions.NativeMethodInfoPtr_NextBlackKey_Public_Static_Byte_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0002D588 File Offset: 0x0002B788
	// Note: this type is marked as 'beforefieldinit'.
	static MidiExtensions()
	{
		Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiExtensions");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr);
		MidiExtensions.NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664289);
		MidiExtensions.NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664290);
		MidiExtensions.NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664291);
		MidiExtensions.NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664292);
		MidiExtensions.NativeMethodInfoPtr_ToMidiCommand_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664293);
		MidiExtensions.NativeMethodInfoPtr_ToMidiChannel_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664294);
		MidiExtensions.NativeMethodInfoPtr_ToVolume_Public_Static_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664295);
		MidiExtensions.NativeMethodInfoPtr_ToVolume_Public_Static_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664296);
		MidiExtensions.NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664297);
		MidiExtensions.NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664298);
		MidiExtensions.NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664299);
		MidiExtensions.NativeMethodInfoPtr_ShiftL_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664300);
		MidiExtensions.NativeMethodInfoPtr_ShiftR_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664301);
		MidiExtensions.NativeMethodInfoPtr_WriteBit_Public_Static_Int32_Int32_Byte_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664302);
		MidiExtensions.NativeMethodInfoPtr_ReadBit_Public_Static_Boolean_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664303);
		MidiExtensions.NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664304);
		MidiExtensions.NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664305);
		MidiExtensions.NativeMethodInfoPtr_Octave_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664306);
		MidiExtensions.NativeMethodInfoPtr_PositionInOctave_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664307);
		MidiExtensions.NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664308);
		MidiExtensions.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664309);
		MidiExtensions.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664310);
		MidiExtensions.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664311);
		MidiExtensions.NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664312);
		MidiExtensions.NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664313);
		MidiExtensions.NativeMethodInfoPtr_NextWhiteKey_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664314);
		MidiExtensions.NativeMethodInfoPtr_PrevBlackKey_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664315);
		MidiExtensions.NativeMethodInfoPtr_NextBlackKey_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664316);
		MidiExtensions.NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Byte_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664317);
		MidiExtensions.NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664318);
		MidiExtensions.NativeMethodInfoPtr_ToMidiCommand_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664319);
		MidiExtensions.NativeMethodInfoPtr_ToMidiChannel_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664320);
		MidiExtensions.NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664321);
		MidiExtensions.NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664322);
		MidiExtensions.NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664323);
		MidiExtensions.NativeMethodInfoPtr_IsControlChange_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664324);
		MidiExtensions.NativeMethodInfoPtr_ShiftL_Public_Static_Byte_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664325);
		MidiExtensions.NativeMethodInfoPtr_ShiftR_Public_Static_Byte_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664326);
		MidiExtensions.NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664327);
		MidiExtensions.NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664328);
		MidiExtensions.NativeMethodInfoPtr_Octave_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664329);
		MidiExtensions.NativeMethodInfoPtr_PositionInOctave_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664330);
		MidiExtensions.NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664331);
		MidiExtensions.NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664332);
		MidiExtensions.NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664333);
		MidiExtensions.NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664334);
		MidiExtensions.NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664335);
		MidiExtensions.NativeMethodInfoPtr_NextWhiteKey_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664336);
		MidiExtensions.NativeMethodInfoPtr_PrevBlackKey_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664337);
		MidiExtensions.NativeMethodInfoPtr_NextBlackKey_Public_Static_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiExtensions>.NativeClassPtr, 100664338);
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x000024BB File Offset: 0x000006BB
	public MidiExtensions(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x04000698 RID: 1688
	private static readonly IntPtr NativeMethodInfoPtr_Log_Public_Static_Void_Il2CppStructArray_1_Byte_Int32_String_String_0;

	// Token: 0x04000699 RID: 1689
	private static readonly IntPtr NativeMethodInfoPtr_ToInt_Public_Static_Int32_Enum_0;

	// Token: 0x0400069A RID: 1690
	private static readonly IntPtr NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Int32_0;

	// Token: 0x0400069B RID: 1691
	private static readonly IntPtr NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Int32_Int32_Int32_0;

	// Token: 0x0400069C RID: 1692
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiCommand_Public_Static_Int32_Int32_0;

	// Token: 0x0400069D RID: 1693
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiChannel_Public_Static_Int32_Int32_0;

	// Token: 0x0400069E RID: 1694
	private static readonly IntPtr NativeMethodInfoPtr_ToVolume_Public_Static_Int32_Single_0;

	// Token: 0x0400069F RID: 1695
	private static readonly IntPtr NativeMethodInfoPtr_ToVolume_Public_Static_Single_Int32_0;

	// Token: 0x040006A0 RID: 1696
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Int32_0;

	// Token: 0x040006A1 RID: 1697
	private static readonly IntPtr NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Int32_0;

	// Token: 0x040006A2 RID: 1698
	private static readonly IntPtr NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Int32_0;

	// Token: 0x040006A3 RID: 1699
	private static readonly IntPtr NativeMethodInfoPtr_ShiftL_Public_Static_Int32_Int32_Int32_0;

	// Token: 0x040006A4 RID: 1700
	private static readonly IntPtr NativeMethodInfoPtr_ShiftR_Public_Static_Int32_Int32_Int32_0;

	// Token: 0x040006A5 RID: 1701
	private static readonly IntPtr NativeMethodInfoPtr_WriteBit_Public_Static_Int32_Int32_Byte_Boolean_0;

	// Token: 0x040006A6 RID: 1702
	private static readonly IntPtr NativeMethodInfoPtr_ReadBit_Public_Static_Boolean_Int32_Byte_0;

	// Token: 0x040006A7 RID: 1703
	private static readonly IntPtr NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Int32_0;

	// Token: 0x040006A8 RID: 1704
	private static readonly IntPtr NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Int32_0;

	// Token: 0x040006A9 RID: 1705
	private static readonly IntPtr NativeMethodInfoPtr_Octave_Public_Static_Int32_Int32_0;

	// Token: 0x040006AA RID: 1706
	private static readonly IntPtr NativeMethodInfoPtr_PositionInOctave_Public_Static_Int32_Int32_0;

	// Token: 0x040006AB RID: 1707
	private static readonly IntPtr NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Int32_0;

	// Token: 0x040006AC RID: 1708
	private static readonly IntPtr NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Int32_0;

	// Token: 0x040006AD RID: 1709
	private static readonly IntPtr NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Int32_0;

	// Token: 0x040006AE RID: 1710
	private static readonly IntPtr NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Int32_Int32_0;

	// Token: 0x040006AF RID: 1711
	private static readonly IntPtr NativeMethodInfoPtr_MidiIndex_Public_Static_Int32_OctaveEnum_Int32_0;

	// Token: 0x040006B0 RID: 1712
	private static readonly IntPtr NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Int32_Int32_0;

	// Token: 0x040006B1 RID: 1713
	private static readonly IntPtr NativeMethodInfoPtr_NextWhiteKey_Public_Static_Int32_Int32_0;

	// Token: 0x040006B2 RID: 1714
	private static readonly IntPtr NativeMethodInfoPtr_PrevBlackKey_Public_Static_Int32_Int32_0;

	// Token: 0x040006B3 RID: 1715
	private static readonly IntPtr NativeMethodInfoPtr_NextBlackKey_Public_Static_Int32_Int32_0;

	// Token: 0x040006B4 RID: 1716
	private static readonly IntPtr NativeMethodInfoPtr_ToRawMidiCommand_Public_Static_Byte_Byte_Byte_0;

	// Token: 0x040006B5 RID: 1717
	private static readonly IntPtr NativeMethodInfoPtr_ToControllerEnum_Public_Static_ControllerEnum_Byte_0;

	// Token: 0x040006B6 RID: 1718
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiCommand_Public_Static_Byte_Byte_0;

	// Token: 0x040006B7 RID: 1719
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiChannel_Public_Static_Byte_Byte_0;

	// Token: 0x040006B8 RID: 1720
	private static readonly IntPtr NativeMethodInfoPtr_ToMidiColor_Public_Static_Color_Byte_0;

	// Token: 0x040006B9 RID: 1721
	private static readonly IntPtr NativeMethodInfoPtr_IsToneON_Public_Static_Boolean_Byte_0;

	// Token: 0x040006BA RID: 1722
	private static readonly IntPtr NativeMethodInfoPtr_IsToneOFF_Public_Static_Boolean_Byte_0;

	// Token: 0x040006BB RID: 1723
	private static readonly IntPtr NativeMethodInfoPtr_IsControlChange_Public_Static_Boolean_Byte_0;

	// Token: 0x040006BC RID: 1724
	private static readonly IntPtr NativeMethodInfoPtr_ShiftL_Public_Static_Byte_Byte_Int32_0;

	// Token: 0x040006BD RID: 1725
	private static readonly IntPtr NativeMethodInfoPtr_ShiftR_Public_Static_Byte_Byte_Int32_0;

	// Token: 0x040006BE RID: 1726
	private static readonly IntPtr NativeMethodInfoPtr_IsInByteRange_Public_Static_Boolean_Byte_0;

	// Token: 0x040006BF RID: 1727
	private static readonly IntPtr NativeMethodInfoPtr_IsInMidiRange_Public_Static_Boolean_Byte_0;

	// Token: 0x040006C0 RID: 1728
	private static readonly IntPtr NativeMethodInfoPtr_Octave_Public_Static_Byte_Byte_0;

	// Token: 0x040006C1 RID: 1729
	private static readonly IntPtr NativeMethodInfoPtr_PositionInOctave_Public_Static_Byte_Byte_0;

	// Token: 0x040006C2 RID: 1730
	private static readonly IntPtr NativeMethodInfoPtr_IsInChannelRange_Public_Static_Boolean_Byte_0;

	// Token: 0x040006C3 RID: 1731
	private static readonly IntPtr NativeMethodInfoPtr_IsWhiteKey_Public_Static_Boolean_Byte_0;

	// Token: 0x040006C4 RID: 1732
	private static readonly IntPtr NativeMethodInfoPtr_IsBlackKey_Public_Static_Boolean_Byte_0;

	// Token: 0x040006C5 RID: 1733
	private static readonly IntPtr NativeMethodInfoPtr_BaseMidiIndex_Public_Static_Byte_Byte_0;

	// Token: 0x040006C6 RID: 1734
	private static readonly IntPtr NativeMethodInfoPtr_PrevWhiteKey_Public_Static_Byte_Byte_0;

	// Token: 0x040006C7 RID: 1735
	private static readonly IntPtr NativeMethodInfoPtr_NextWhiteKey_Public_Static_Byte_Byte_0;

	// Token: 0x040006C8 RID: 1736
	private static readonly IntPtr NativeMethodInfoPtr_PrevBlackKey_Public_Static_Byte_Byte_0;

	// Token: 0x040006C9 RID: 1737
	private static readonly IntPtr NativeMethodInfoPtr_NextBlackKey_Public_Static_Byte_Byte_0;
}
