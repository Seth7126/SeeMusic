using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x0200008A RID: 138
	public class MidiEvents : Object
	{
		// Token: 0x06000C65 RID: 3173 RVA: 0x000372CC File Offset: 0x000354CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950124, XrefRangeEnd = 950125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShortMessage(int aCommand, int aData1, int aData2, int deviceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x0003735C File Offset: 0x0003555C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950125, XrefRangeEnd = 950129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSender(IMidiSender aSender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aSender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_HasSender_Public_Boolean_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x000373C4 File Offset: 0x000355C4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 950148, RefRangeEnd = 950159, XrefRangeStart = 950129, XrefRangeEnd = 950148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddSender(IMidiSender aSender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aSender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_AddSender_Public_Boolean_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0003742C File Offset: 0x0003562C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950159, XrefRangeEnd = 950174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveSender(IMidiSender aSender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(aSender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_RemoveSender_Public_Void_IMidiSender_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00037488 File Offset: 0x00035688
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 950204, RefRangeEnd = 950206, XrefRangeStart = 950174, XrefRangeEnd = 950204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAllSenders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_RemoveAllSenders_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000374CC File Offset: 0x000356CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950206, XrefRangeEnd = 950231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvents.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x0003751C File Offset: 0x0003571C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950254, RefRangeEnd = 950255, XrefRangeStart = 950231, XrefRangeEnd = 950254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00037560 File Offset: 0x00035760
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 950259, RefRangeEnd = 950262, XrefRangeStart = 950255, XrefRangeEnd = 950259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x000375BC File Offset: 0x000357BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950266, RefRangeEnd = 950267, XrefRangeStart = 950262, XrefRangeEnd = 950266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ShortMessageEvent(ShortMessageEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00037618 File Offset: 0x00035818
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 950271, RefRangeEnd = 950276, XrefRangeStart = 950267, XrefRangeEnd = 950271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NoteOnEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_NoteOnEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00037674 File Offset: 0x00035874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950280, RefRangeEnd = 950281, XrefRangeStart = 950276, XrefRangeEnd = 950280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NoteOnEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_NoteOnEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x000376D0 File Offset: 0x000358D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 950285, RefRangeEnd = 950288, XrefRangeStart = 950281, XrefRangeEnd = 950285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NoteOffEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_NoteOffEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x0003772C File Offset: 0x0003592C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950292, RefRangeEnd = 950293, XrefRangeStart = 950288, XrefRangeEnd = 950292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NoteOffEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_NoteOffEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00037788 File Offset: 0x00035988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950293, XrefRangeEnd = 950297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NoteAfterTouchEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_NoteAfterTouchEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x000377E4 File Offset: 0x000359E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950297, XrefRangeEnd = 950301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NoteAfterTouchEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_NoteAfterTouchEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00037840 File Offset: 0x00035A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950301, XrefRangeEnd = 950305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ProgramChangedEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ProgramChangedEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C75 RID: 3189 RVA: 0x0003789C File Offset: 0x00035A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950305, XrefRangeEnd = 950309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ProgramChangedEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ProgramChangedEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C76 RID: 3190 RVA: 0x000378F8 File Offset: 0x00035AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950309, XrefRangeEnd = 950313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ChannelAfterTouchEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ChannelAfterTouchEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C77 RID: 3191 RVA: 0x00037954 File Offset: 0x00035B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950313, XrefRangeEnd = 950317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ChannelAfterTouchEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ChannelAfterTouchEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x000379B0 File Offset: 0x00035BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950317, XrefRangeEnd = 950321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PitchBendEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PitchBendEvent_Public_add_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x00037A0C File Offset: 0x00035C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950321, XrefRangeEnd = 950325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PitchBendEvent(MidiEvents.NoteEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PitchBendEvent_Public_rem_Void_NoteEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x00037A68 File Offset: 0x00035C68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 950329, RefRangeEnd = 950331, XrefRangeStart = 950325, XrefRangeEnd = 950329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ControllerEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x00037AC4 File Offset: 0x00035CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950335, RefRangeEnd = 950336, XrefRangeStart = 950331, XrefRangeEnd = 950335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ControllerEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x00037B20 File Offset: 0x00035D20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 950340, RefRangeEnd = 950342, XrefRangeStart = 950336, XrefRangeEnd = 950340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PedalOnEvent(MidiEvents.PedalEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PedalOnEvent_Public_add_Void_PedalEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7D RID: 3197 RVA: 0x00037B7C File Offset: 0x00035D7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950346, RefRangeEnd = 950347, XrefRangeStart = 950342, XrefRangeEnd = 950346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PedalOnEvent(MidiEvents.PedalEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PedalOnEvent_Public_rem_Void_PedalEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x00037BD8 File Offset: 0x00035DD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 950351, RefRangeEnd = 950353, XrefRangeStart = 950347, XrefRangeEnd = 950351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PedalOffEvent(MidiEvents.PedalEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PedalOffEvent_Public_add_Void_PedalEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C7F RID: 3199 RVA: 0x00037C34 File Offset: 0x00035E34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950357, RefRangeEnd = 950358, XrefRangeStart = 950353, XrefRangeEnd = 950357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PedalOffEvent(MidiEvents.PedalEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PedalOffEvent_Public_rem_Void_PedalEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x00037C90 File Offset: 0x00035E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950358, XrefRangeEnd = 950362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BankSelectEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BankSelectEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x00037CEC File Offset: 0x00035EEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950362, XrefRangeEnd = 950366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BankSelectEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BankSelectEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x00037D48 File Offset: 0x00035F48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950366, XrefRangeEnd = 950370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ModulationEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ModulationEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x00037DA4 File Offset: 0x00035FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950370, XrefRangeEnd = 950374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ModulationEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ModulationEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x00037E00 File Offset: 0x00036000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950374, XrefRangeEnd = 950378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BreathControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BreathControllerEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C85 RID: 3205 RVA: 0x00037E5C File Offset: 0x0003605C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950378, XrefRangeEnd = 950382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BreathControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BreathControllerEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00037EB8 File Offset: 0x000360B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950382, XrefRangeEnd = 950386, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_FootControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_FootControllerEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00037F14 File Offset: 0x00036114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950386, XrefRangeEnd = 950390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_FootControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_FootControllerEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00037F70 File Offset: 0x00036170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950390, XrefRangeEnd = 950394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PortamentoTimeEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PortamentoTimeEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00037FCC File Offset: 0x000361CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950394, XrefRangeEnd = 950398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PortamentoTimeEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PortamentoTimeEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00038028 File Offset: 0x00036228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950398, XrefRangeEnd = 950402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DataEntryEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_DataEntryEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00038084 File Offset: 0x00036284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950402, XrefRangeEnd = 950406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DataEntryEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_DataEntryEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000380E0 File Offset: 0x000362E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950406, XrefRangeEnd = 950410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_MainVolumeEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_MainVolumeEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x0003813C File Offset: 0x0003633C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950410, XrefRangeEnd = 950414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_MainVolumeEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_MainVolumeEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x00038198 File Offset: 0x00036398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950414, XrefRangeEnd = 950418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BalanceEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BalanceEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x000381F4 File Offset: 0x000363F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950418, XrefRangeEnd = 950422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BalanceEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BalanceEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x00038250 File Offset: 0x00036450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950422, XrefRangeEnd = 950426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PanEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PanEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x000382AC File Offset: 0x000364AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950426, XrefRangeEnd = 950430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PanEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PanEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x00038308 File Offset: 0x00036508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950430, XrefRangeEnd = 950434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ExpressionControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ExpressionControllerEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x00038364 File Offset: 0x00036564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950434, XrefRangeEnd = 950438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ExpressionControllerEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ExpressionControllerEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x000383C0 File Offset: 0x000365C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950438, XrefRangeEnd = 950442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_EffectControl1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_EffectControl1Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x0003841C File Offset: 0x0003661C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950442, XrefRangeEnd = 950446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_EffectControl1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_EffectControl1Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x00038478 File Offset: 0x00036678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950446, XrefRangeEnd = 950450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_EffectControl2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_EffectControl2Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x000384D4 File Offset: 0x000366D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950450, XrefRangeEnd = 950454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_EffectControl2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_EffectControl2Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x00038530 File Offset: 0x00036730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950454, XrefRangeEnd = 950458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController1Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x0003858C File Offset: 0x0003678C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950458, XrefRangeEnd = 950462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController1Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000385E8 File Offset: 0x000367E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950462, XrefRangeEnd = 950466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController2Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x00038644 File Offset: 0x00036844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950466, XrefRangeEnd = 950470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController2Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x000386A0 File Offset: 0x000368A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950470, XrefRangeEnd = 950474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController3Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController3Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x000386FC File Offset: 0x000368FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950474, XrefRangeEnd = 950478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController3Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController3Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x00038758 File Offset: 0x00036958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950478, XrefRangeEnd = 950482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController4Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController4Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000387B4 File Offset: 0x000369B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950482, XrefRangeEnd = 950486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController4Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController4Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x00038810 File Offset: 0x00036A10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950486, XrefRangeEnd = 950490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BankSelectLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BankSelectLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x0003886C File Offset: 0x00036A6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950490, XrefRangeEnd = 950494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BankSelectLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BankSelectLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000388C8 File Offset: 0x00036AC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950494, XrefRangeEnd = 950498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ModulationLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ModulationLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00038924 File Offset: 0x00036B24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950498, XrefRangeEnd = 950502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ModulationLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ModulationLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00038980 File Offset: 0x00036B80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950502, XrefRangeEnd = 950506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BreathControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BreathControllerLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000389DC File Offset: 0x00036BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950506, XrefRangeEnd = 950510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BreathControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BreathControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00038A38 File Offset: 0x00036C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950510, XrefRangeEnd = 950514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_FootControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_FootControllerLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00038A94 File Offset: 0x00036C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950514, XrefRangeEnd = 950518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_FootControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_FootControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00038AF0 File Offset: 0x00036CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950518, XrefRangeEnd = 950522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PortamentoTimeLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PortamentoTimeLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00038B4C File Offset: 0x00036D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950522, XrefRangeEnd = 950526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PortamentoTimeLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PortamentoTimeLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00038BA8 File Offset: 0x00036DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950526, XrefRangeEnd = 950530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DataEntryLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_DataEntryLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00038C04 File Offset: 0x00036E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950530, XrefRangeEnd = 950534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DataEntryLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_DataEntryLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x00038C60 File Offset: 0x00036E60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950534, XrefRangeEnd = 950538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_MainVolumeLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_MainVolumeLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x00038CBC File Offset: 0x00036EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950538, XrefRangeEnd = 950542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_MainVolumeLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_MainVolumeLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00038D18 File Offset: 0x00036F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950542, XrefRangeEnd = 950546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_BalanceLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_BalanceLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00038D74 File Offset: 0x00036F74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950546, XrefRangeEnd = 950550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_BalanceLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_BalanceLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00038DD0 File Offset: 0x00036FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950550, XrefRangeEnd = 950554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PanLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PanLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00038E2C File Offset: 0x0003702C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950554, XrefRangeEnd = 950558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PanLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PanLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x00038E88 File Offset: 0x00037088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950558, XrefRangeEnd = 950562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ExpressionControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ExpressionControllerLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00038EE4 File Offset: 0x000370E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950562, XrefRangeEnd = 950566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ExpressionControllerLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ExpressionControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x00038F40 File Offset: 0x00037140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950566, XrefRangeEnd = 950570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_EffectControl1LSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_EffectControl1LSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x00038F9C File Offset: 0x0003719C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950570, XrefRangeEnd = 950574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_EffectControl1LSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_EffectControl1LSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x00038FF8 File Offset: 0x000371F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950574, XrefRangeEnd = 950578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_EffectControl2LSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_EffectControl2LSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x00039054 File Offset: 0x00037254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950578, XrefRangeEnd = 950582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_EffectControl2LSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_EffectControl2LSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB8 RID: 3256 RVA: 0x000390B0 File Offset: 0x000372B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950586, RefRangeEnd = 950587, XrefRangeStart = 950582, XrefRangeEnd = 950586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DamperPedalEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_DamperPedalEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CB9 RID: 3257 RVA: 0x0003910C File Offset: 0x0003730C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950587, XrefRangeEnd = 950591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DamperPedalEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_DamperPedalEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x00039168 File Offset: 0x00037368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950591, XrefRangeEnd = 950595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PortamentoEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PortamentoEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000391C4 File Offset: 0x000373C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950595, XrefRangeEnd = 950599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PortamentoEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PortamentoEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x00039220 File Offset: 0x00037420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950599, XrefRangeEnd = 950603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SostenutoEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SostenutoEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x0003927C File Offset: 0x0003747C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950603, XrefRangeEnd = 950607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SostenutoEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SostenutoEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000392D8 File Offset: 0x000374D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950611, RefRangeEnd = 950612, XrefRangeStart = 950607, XrefRangeEnd = 950611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoftPedalEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoftPedalEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x00039334 File Offset: 0x00037534
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950612, XrefRangeEnd = 950616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoftPedalEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoftPedalEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC0 RID: 3264 RVA: 0x00039390 File Offset: 0x00037590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950616, XrefRangeEnd = 950620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_LegatoFootswitchEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_LegatoFootswitchEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC1 RID: 3265 RVA: 0x000393EC File Offset: 0x000375EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950620, XrefRangeEnd = 950624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_LegatoFootswitchEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_LegatoFootswitchEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x00039448 File Offset: 0x00037648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950624, XrefRangeEnd = 950628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Hold2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Hold2Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x000394A4 File Offset: 0x000376A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950628, XrefRangeEnd = 950632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Hold2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Hold2Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x00039500 File Offset: 0x00037700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950632, XrefRangeEnd = 950636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController1Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x0003955C File Offset: 0x0003775C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950636, XrefRangeEnd = 950640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController1Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController1Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x000395B8 File Offset: 0x000377B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950640, XrefRangeEnd = 950644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController2Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x00039614 File Offset: 0x00037814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950644, XrefRangeEnd = 950648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController2Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController2Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x00039670 File Offset: 0x00037870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950648, XrefRangeEnd = 950652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController3Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController3Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000396CC File Offset: 0x000378CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950652, XrefRangeEnd = 950656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController3Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController3Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00039728 File Offset: 0x00037928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950656, XrefRangeEnd = 950660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController4Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController4Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00039784 File Offset: 0x00037984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950660, XrefRangeEnd = 950664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController4Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController4Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x000397E0 File Offset: 0x000379E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950664, XrefRangeEnd = 950668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController5Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController5Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0003983C File Offset: 0x00037A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950668, XrefRangeEnd = 950672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController5Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController5Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x00039898 File Offset: 0x00037A98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950672, XrefRangeEnd = 950676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController6Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController6Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x000398F4 File Offset: 0x00037AF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950676, XrefRangeEnd = 950680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController6Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController6Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x00039950 File Offset: 0x00037B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950680, XrefRangeEnd = 950684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController7Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController7Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x000399AC File Offset: 0x00037BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950684, XrefRangeEnd = 950688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController7Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController7Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x00039A08 File Offset: 0x00037C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950688, XrefRangeEnd = 950692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController8Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController8Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x00039A64 File Offset: 0x00037C64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950692, XrefRangeEnd = 950696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController8Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController8Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD4 RID: 3284 RVA: 0x00039AC0 File Offset: 0x00037CC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950696, XrefRangeEnd = 950700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController9Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController9Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD5 RID: 3285 RVA: 0x00039B1C File Offset: 0x00037D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950700, XrefRangeEnd = 950704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController9Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController9Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD6 RID: 3286 RVA: 0x00039B78 File Offset: 0x00037D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950704, XrefRangeEnd = 950708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SoundController10Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_SoundController10Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x00039BD4 File Offset: 0x00037DD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950708, XrefRangeEnd = 950712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SoundController10Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_SoundController10Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x00039C30 File Offset: 0x00037E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950712, XrefRangeEnd = 950716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController5Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController5Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x00039C8C File Offset: 0x00037E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950716, XrefRangeEnd = 950720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController5Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController5Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00039CE8 File Offset: 0x00037EE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950720, XrefRangeEnd = 950724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController6Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController6Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x00039D44 File Offset: 0x00037F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950724, XrefRangeEnd = 950728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController6Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController6Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x00039DA0 File Offset: 0x00037FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950728, XrefRangeEnd = 950732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController7Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController7Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x00039DFC File Offset: 0x00037FFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950732, XrefRangeEnd = 950736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController7Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController7Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00039E58 File Offset: 0x00038058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950736, XrefRangeEnd = 950740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GeneralPurposeController8Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController8Event_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00039EB4 File Offset: 0x000380B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950740, XrefRangeEnd = 950744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GeneralPurposeController8Event(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController8Event_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00039F10 File Offset: 0x00038110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950744, XrefRangeEnd = 950748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_PortamentoControlEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_PortamentoControlEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x00039F6C File Offset: 0x0003816C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950748, XrefRangeEnd = 950752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_PortamentoControlEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_PortamentoControlEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x00039FC8 File Offset: 0x000381C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950752, XrefRangeEnd = 950756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Effects1DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Effects1DepthEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0003A024 File Offset: 0x00038224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950756, XrefRangeEnd = 950760, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Effects1DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Effects1DepthEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0003A080 File Offset: 0x00038280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950760, XrefRangeEnd = 950764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Effects2DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Effects2DepthEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x0003A0DC File Offset: 0x000382DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950764, XrefRangeEnd = 950768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Effects2DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Effects2DepthEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x0003A138 File Offset: 0x00038338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950768, XrefRangeEnd = 950772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Effects3DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Effects3DepthEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0003A194 File Offset: 0x00038394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950772, XrefRangeEnd = 950776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Effects3DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Effects3DepthEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0003A1F0 File Offset: 0x000383F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950776, XrefRangeEnd = 950780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Effects4DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Effects4DepthEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0003A24C File Offset: 0x0003844C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950780, XrefRangeEnd = 950784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Effects4DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Effects4DepthEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0003A2A8 File Offset: 0x000384A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950784, XrefRangeEnd = 950788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Effects5DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_Effects5DepthEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0003A304 File Offset: 0x00038504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950788, XrefRangeEnd = 950792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Effects5DepthEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_Effects5DepthEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0003A360 File Offset: 0x00038560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950792, XrefRangeEnd = 950796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DataIncrementEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_DataIncrementEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0003A3BC File Offset: 0x000385BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950796, XrefRangeEnd = 950800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DataIncrementEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_DataIncrementEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0003A418 File Offset: 0x00038618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950800, XrefRangeEnd = 950804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DataDecrementEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_DataDecrementEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x0003A474 File Offset: 0x00038674
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950804, XrefRangeEnd = 950808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DataDecrementEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_DataDecrementEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x0003A4D0 File Offset: 0x000386D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950808, XrefRangeEnd = 950812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NonRegisteredParameteLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_NonRegisteredParameteLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x0003A52C File Offset: 0x0003872C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950812, XrefRangeEnd = 950816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NonRegisteredParameteLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_NonRegisteredParameteLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x0003A588 File Offset: 0x00038788
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950816, XrefRangeEnd = 950820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NonRegisteredParameteMSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_NonRegisteredParameteMSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x0003A5E4 File Offset: 0x000387E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950820, XrefRangeEnd = 950824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NonRegisteredParameteMSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_NonRegisteredParameteMSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x0003A640 File Offset: 0x00038840
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950824, XrefRangeEnd = 950828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_RegisteredParameterLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_RegisteredParameterLSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x0003A69C File Offset: 0x0003889C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950828, XrefRangeEnd = 950832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_RegisteredParameterLSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_RegisteredParameterLSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x0003A6F8 File Offset: 0x000388F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950832, XrefRangeEnd = 950836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_RegisteredParameterMSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_RegisteredParameterMSBEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x0003A754 File Offset: 0x00038954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950836, XrefRangeEnd = 950840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_RegisteredParameterMSBEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_RegisteredParameterMSBEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x0003A7B0 File Offset: 0x000389B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950840, XrefRangeEnd = 950844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AllSoundOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_AllSoundOffEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x0003A80C File Offset: 0x00038A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950844, XrefRangeEnd = 950848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AllSoundOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_AllSoundOffEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFA RID: 3322 RVA: 0x0003A868 File Offset: 0x00038A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950848, XrefRangeEnd = 950852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ResetControllersEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_ResetControllersEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFB RID: 3323 RVA: 0x0003A8C4 File Offset: 0x00038AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950852, XrefRangeEnd = 950856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ResetControllersEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_ResetControllersEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x0003A920 File Offset: 0x00038B20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950856, XrefRangeEnd = 950860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_AllNotesOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_AllNotesOffEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFD RID: 3325 RVA: 0x0003A97C File Offset: 0x00038B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950860, XrefRangeEnd = 950864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_AllNotesOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_AllNotesOffEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFE RID: 3326 RVA: 0x0003A9D8 File Offset: 0x00038BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950864, XrefRangeEnd = 950868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OmniModeOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_OmniModeOffEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CFF RID: 3327 RVA: 0x0003AA34 File Offset: 0x00038C34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950868, XrefRangeEnd = 950872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OmniModeOffEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_OmniModeOffEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D00 RID: 3328 RVA: 0x0003AA90 File Offset: 0x00038C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950872, XrefRangeEnd = 950876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OmniModeOnEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_add_OmniModeOnEvent_Public_add_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D01 RID: 3329 RVA: 0x0003AAEC File Offset: 0x00038CEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950876, XrefRangeEnd = 950880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OmniModeOnEvent(MidiEvents.ControllerEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_remove_OmniModeOnEvent_Public_rem_Void_ControllerEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D02 RID: 3330 RVA: 0x0003AB48 File Offset: 0x00038D48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 950881, RefRangeEnd = 950882, XrefRangeStart = 950880, XrefRangeEnd = 950881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddShortMessage(int aCommand, int aData1, int aData2, int aDeviceId = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D03 RID: 3331 RVA: 0x0003ABD8 File Offset: 0x00038DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950882, XrefRangeEnd = 950883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddShortMessage(int aChannel, int aCommand, int aData1, int aData2, int aDeviceId = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aChannel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aCommand;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D04 RID: 3332 RVA: 0x0003AC78 File Offset: 0x00038E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950883, XrefRangeEnd = 950884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNoteOn(int midiIndex, int volume, int channel, int aDeviceId = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_AddNoteOn_Public_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D05 RID: 3333 RVA: 0x0003AD08 File Offset: 0x00038F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950884, XrefRangeEnd = 950885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddNoteOff(int midiIndex, int channel, int aDeviceId = -1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aDeviceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_AddNoteOff_Public_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D06 RID: 3334 RVA: 0x0003AD84 File Offset: 0x00038F84
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 951006, RefRangeEnd = 951011, XrefRangeStart = 950885, XrefRangeEnd = 951006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessMidiMessage(int aCommand, int aData1, int aData2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aCommand;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aData2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr_ProcessMidiMessage_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D07 RID: 3335 RVA: 0x0003AE00 File Offset: 0x00039000
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 951024, RefRangeEnd = 951034, XrefRangeStart = 951011, XrefRangeEnd = 951024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEvents()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D08 RID: 3336 RVA: 0x0003AE4C File Offset: 0x0003904C
		// Note: this type is marked as 'beforefieldinit'.
		static MidiEvents()
		{
			Il2CppClassPointerStore<MidiEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MidiEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr);
			MidiEvents.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Name");
			MidiEvents.NativeFieldInfoPtr_DeviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DeviceId");
			MidiEvents.NativeFieldInfoPtr_log = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "log");
			MidiEvents.NativeFieldInfoPtr_OnLog = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "OnLog");
			MidiEvents.NativeFieldInfoPtr__generators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "_generators");
			MidiEvents.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ShortMessageEvent");
			MidiEvents.NativeFieldInfoPtr_NoteOnEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NoteOnEvent");
			MidiEvents.NativeFieldInfoPtr_NoteOffEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NoteOffEvent");
			MidiEvents.NativeFieldInfoPtr_NoteAfterTouchEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NoteAfterTouchEvent");
			MidiEvents.NativeFieldInfoPtr_ProgramChangedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ProgramChangedEvent");
			MidiEvents.NativeFieldInfoPtr_ChannelAfterTouchEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ChannelAfterTouchEvent");
			MidiEvents.NativeFieldInfoPtr_PitchBendEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PitchBendEvent");
			MidiEvents.NativeFieldInfoPtr_ControllerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ControllerEvent");
			MidiEvents.NativeFieldInfoPtr_PedalOnEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PedalOnEvent");
			MidiEvents.NativeFieldInfoPtr_PedalOffEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PedalOffEvent");
			MidiEvents.NativeFieldInfoPtr_BankSelectEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BankSelectEvent");
			MidiEvents.NativeFieldInfoPtr_ModulationEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ModulationEvent");
			MidiEvents.NativeFieldInfoPtr_BreathControllerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BreathControllerEvent");
			MidiEvents.NativeFieldInfoPtr_FootControllerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "FootControllerEvent");
			MidiEvents.NativeFieldInfoPtr_PortamentoTimeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PortamentoTimeEvent");
			MidiEvents.NativeFieldInfoPtr_DataEntryEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DataEntryEvent");
			MidiEvents.NativeFieldInfoPtr_MainVolumeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "MainVolumeEvent");
			MidiEvents.NativeFieldInfoPtr_BalanceEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BalanceEvent");
			MidiEvents.NativeFieldInfoPtr_PanEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PanEvent");
			MidiEvents.NativeFieldInfoPtr_ExpressionControllerEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ExpressionControllerEvent");
			MidiEvents.NativeFieldInfoPtr_EffectControl1Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "EffectControl1Event");
			MidiEvents.NativeFieldInfoPtr_EffectControl2Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "EffectControl2Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController1Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController1Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController2Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController2Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController3Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController3Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController4Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController4Event");
			MidiEvents.NativeFieldInfoPtr_BankSelectLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BankSelectLSBEvent");
			MidiEvents.NativeFieldInfoPtr_ModulationLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ModulationLSBEvent");
			MidiEvents.NativeFieldInfoPtr_BreathControllerLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BreathControllerLSBEvent");
			MidiEvents.NativeFieldInfoPtr_FootControllerLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "FootControllerLSBEvent");
			MidiEvents.NativeFieldInfoPtr_PortamentoTimeLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PortamentoTimeLSBEvent");
			MidiEvents.NativeFieldInfoPtr_DataEntryLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DataEntryLSBEvent");
			MidiEvents.NativeFieldInfoPtr_MainVolumeLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "MainVolumeLSBEvent");
			MidiEvents.NativeFieldInfoPtr_BalanceLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "BalanceLSBEvent");
			MidiEvents.NativeFieldInfoPtr_PanLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PanLSBEvent");
			MidiEvents.NativeFieldInfoPtr_ExpressionControllerLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ExpressionControllerLSBEvent");
			MidiEvents.NativeFieldInfoPtr_EffectControl1LSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "EffectControl1LSBEvent");
			MidiEvents.NativeFieldInfoPtr_EffectControl2LSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "EffectControl2LSBEvent");
			MidiEvents.NativeFieldInfoPtr_DamperPedalEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DamperPedalEvent");
			MidiEvents.NativeFieldInfoPtr_PortamentoEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PortamentoEvent");
			MidiEvents.NativeFieldInfoPtr_SostenutoEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SostenutoEvent");
			MidiEvents.NativeFieldInfoPtr_SoftPedalEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoftPedalEvent");
			MidiEvents.NativeFieldInfoPtr_LegatoFootswitchEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "LegatoFootswitchEvent");
			MidiEvents.NativeFieldInfoPtr_Hold2Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Hold2Event");
			MidiEvents.NativeFieldInfoPtr_SoundController1Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController1Event");
			MidiEvents.NativeFieldInfoPtr_SoundController2Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController2Event");
			MidiEvents.NativeFieldInfoPtr_SoundController3Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController3Event");
			MidiEvents.NativeFieldInfoPtr_SoundController4Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController4Event");
			MidiEvents.NativeFieldInfoPtr_SoundController5Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController5Event");
			MidiEvents.NativeFieldInfoPtr_SoundController6Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController6Event");
			MidiEvents.NativeFieldInfoPtr_SoundController7Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController7Event");
			MidiEvents.NativeFieldInfoPtr_SoundController8Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController8Event");
			MidiEvents.NativeFieldInfoPtr_SoundController9Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController9Event");
			MidiEvents.NativeFieldInfoPtr_SoundController10Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "SoundController10Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController5Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController5Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController6Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController6Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController7Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController7Event");
			MidiEvents.NativeFieldInfoPtr_GeneralPurposeController8Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "GeneralPurposeController8Event");
			MidiEvents.NativeFieldInfoPtr_PortamentoControlEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PortamentoControlEvent");
			MidiEvents.NativeFieldInfoPtr_Effects1DepthEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Effects1DepthEvent");
			MidiEvents.NativeFieldInfoPtr_Effects2DepthEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Effects2DepthEvent");
			MidiEvents.NativeFieldInfoPtr_Effects3DepthEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Effects3DepthEvent");
			MidiEvents.NativeFieldInfoPtr_Effects4DepthEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Effects4DepthEvent");
			MidiEvents.NativeFieldInfoPtr_Effects5DepthEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Effects5DepthEvent");
			MidiEvents.NativeFieldInfoPtr_DataIncrementEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DataIncrementEvent");
			MidiEvents.NativeFieldInfoPtr_DataDecrementEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "DataDecrementEvent");
			MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NonRegisteredParameteLSBEvent");
			MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteMSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NonRegisteredParameteMSBEvent");
			MidiEvents.NativeFieldInfoPtr_RegisteredParameterLSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "RegisteredParameterLSBEvent");
			MidiEvents.NativeFieldInfoPtr_RegisteredParameterMSBEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "RegisteredParameterMSBEvent");
			MidiEvents.NativeFieldInfoPtr_AllSoundOffEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "AllSoundOffEvent");
			MidiEvents.NativeFieldInfoPtr_ResetControllersEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ResetControllersEvent");
			MidiEvents.NativeFieldInfoPtr_AllNotesOffEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "AllNotesOffEvent");
			MidiEvents.NativeFieldInfoPtr_OmniModeOffEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "OmniModeOffEvent");
			MidiEvents.NativeFieldInfoPtr_OmniModeOnEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "OmniModeOnEvent");
			MidiEvents.NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664513);
			MidiEvents.NativeMethodInfoPtr_HasSender_Public_Boolean_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664514);
			MidiEvents.NativeMethodInfoPtr_AddSender_Public_Boolean_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664515);
			MidiEvents.NativeMethodInfoPtr_RemoveSender_Public_Void_IMidiSender_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664516);
			MidiEvents.NativeMethodInfoPtr_RemoveAllSenders_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664517);
			MidiEvents.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664518);
			MidiEvents.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664519);
			MidiEvents.NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664520);
			MidiEvents.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664521);
			MidiEvents.NativeMethodInfoPtr_add_NoteOnEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664522);
			MidiEvents.NativeMethodInfoPtr_remove_NoteOnEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664523);
			MidiEvents.NativeMethodInfoPtr_add_NoteOffEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664524);
			MidiEvents.NativeMethodInfoPtr_remove_NoteOffEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664525);
			MidiEvents.NativeMethodInfoPtr_add_NoteAfterTouchEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664526);
			MidiEvents.NativeMethodInfoPtr_remove_NoteAfterTouchEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664527);
			MidiEvents.NativeMethodInfoPtr_add_ProgramChangedEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664528);
			MidiEvents.NativeMethodInfoPtr_remove_ProgramChangedEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664529);
			MidiEvents.NativeMethodInfoPtr_add_ChannelAfterTouchEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664530);
			MidiEvents.NativeMethodInfoPtr_remove_ChannelAfterTouchEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664531);
			MidiEvents.NativeMethodInfoPtr_add_PitchBendEvent_Public_add_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664532);
			MidiEvents.NativeMethodInfoPtr_remove_PitchBendEvent_Public_rem_Void_NoteEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664533);
			MidiEvents.NativeMethodInfoPtr_add_ControllerEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664534);
			MidiEvents.NativeMethodInfoPtr_remove_ControllerEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664535);
			MidiEvents.NativeMethodInfoPtr_add_PedalOnEvent_Public_add_Void_PedalEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664536);
			MidiEvents.NativeMethodInfoPtr_remove_PedalOnEvent_Public_rem_Void_PedalEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664537);
			MidiEvents.NativeMethodInfoPtr_add_PedalOffEvent_Public_add_Void_PedalEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664538);
			MidiEvents.NativeMethodInfoPtr_remove_PedalOffEvent_Public_rem_Void_PedalEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664539);
			MidiEvents.NativeMethodInfoPtr_add_BankSelectEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664540);
			MidiEvents.NativeMethodInfoPtr_remove_BankSelectEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664541);
			MidiEvents.NativeMethodInfoPtr_add_ModulationEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664542);
			MidiEvents.NativeMethodInfoPtr_remove_ModulationEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664543);
			MidiEvents.NativeMethodInfoPtr_add_BreathControllerEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664544);
			MidiEvents.NativeMethodInfoPtr_remove_BreathControllerEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664545);
			MidiEvents.NativeMethodInfoPtr_add_FootControllerEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664546);
			MidiEvents.NativeMethodInfoPtr_remove_FootControllerEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664547);
			MidiEvents.NativeMethodInfoPtr_add_PortamentoTimeEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664548);
			MidiEvents.NativeMethodInfoPtr_remove_PortamentoTimeEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664549);
			MidiEvents.NativeMethodInfoPtr_add_DataEntryEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664550);
			MidiEvents.NativeMethodInfoPtr_remove_DataEntryEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664551);
			MidiEvents.NativeMethodInfoPtr_add_MainVolumeEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664552);
			MidiEvents.NativeMethodInfoPtr_remove_MainVolumeEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664553);
			MidiEvents.NativeMethodInfoPtr_add_BalanceEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664554);
			MidiEvents.NativeMethodInfoPtr_remove_BalanceEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664555);
			MidiEvents.NativeMethodInfoPtr_add_PanEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664556);
			MidiEvents.NativeMethodInfoPtr_remove_PanEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664557);
			MidiEvents.NativeMethodInfoPtr_add_ExpressionControllerEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664558);
			MidiEvents.NativeMethodInfoPtr_remove_ExpressionControllerEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664559);
			MidiEvents.NativeMethodInfoPtr_add_EffectControl1Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664560);
			MidiEvents.NativeMethodInfoPtr_remove_EffectControl1Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664561);
			MidiEvents.NativeMethodInfoPtr_add_EffectControl2Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664562);
			MidiEvents.NativeMethodInfoPtr_remove_EffectControl2Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664563);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController1Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664564);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController1Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664565);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController2Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664566);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController2Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664567);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController3Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664568);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController3Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664569);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController4Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664570);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController4Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664571);
			MidiEvents.NativeMethodInfoPtr_add_BankSelectLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664572);
			MidiEvents.NativeMethodInfoPtr_remove_BankSelectLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664573);
			MidiEvents.NativeMethodInfoPtr_add_ModulationLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664574);
			MidiEvents.NativeMethodInfoPtr_remove_ModulationLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664575);
			MidiEvents.NativeMethodInfoPtr_add_BreathControllerLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664576);
			MidiEvents.NativeMethodInfoPtr_remove_BreathControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664577);
			MidiEvents.NativeMethodInfoPtr_add_FootControllerLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664578);
			MidiEvents.NativeMethodInfoPtr_remove_FootControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664579);
			MidiEvents.NativeMethodInfoPtr_add_PortamentoTimeLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664580);
			MidiEvents.NativeMethodInfoPtr_remove_PortamentoTimeLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664581);
			MidiEvents.NativeMethodInfoPtr_add_DataEntryLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664582);
			MidiEvents.NativeMethodInfoPtr_remove_DataEntryLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664583);
			MidiEvents.NativeMethodInfoPtr_add_MainVolumeLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664584);
			MidiEvents.NativeMethodInfoPtr_remove_MainVolumeLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664585);
			MidiEvents.NativeMethodInfoPtr_add_BalanceLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664586);
			MidiEvents.NativeMethodInfoPtr_remove_BalanceLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664587);
			MidiEvents.NativeMethodInfoPtr_add_PanLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664588);
			MidiEvents.NativeMethodInfoPtr_remove_PanLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664589);
			MidiEvents.NativeMethodInfoPtr_add_ExpressionControllerLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664590);
			MidiEvents.NativeMethodInfoPtr_remove_ExpressionControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664591);
			MidiEvents.NativeMethodInfoPtr_add_EffectControl1LSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664592);
			MidiEvents.NativeMethodInfoPtr_remove_EffectControl1LSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664593);
			MidiEvents.NativeMethodInfoPtr_add_EffectControl2LSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664594);
			MidiEvents.NativeMethodInfoPtr_remove_EffectControl2LSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664595);
			MidiEvents.NativeMethodInfoPtr_add_DamperPedalEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664596);
			MidiEvents.NativeMethodInfoPtr_remove_DamperPedalEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664597);
			MidiEvents.NativeMethodInfoPtr_add_PortamentoEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664598);
			MidiEvents.NativeMethodInfoPtr_remove_PortamentoEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664599);
			MidiEvents.NativeMethodInfoPtr_add_SostenutoEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664600);
			MidiEvents.NativeMethodInfoPtr_remove_SostenutoEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664601);
			MidiEvents.NativeMethodInfoPtr_add_SoftPedalEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664602);
			MidiEvents.NativeMethodInfoPtr_remove_SoftPedalEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664603);
			MidiEvents.NativeMethodInfoPtr_add_LegatoFootswitchEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664604);
			MidiEvents.NativeMethodInfoPtr_remove_LegatoFootswitchEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664605);
			MidiEvents.NativeMethodInfoPtr_add_Hold2Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664606);
			MidiEvents.NativeMethodInfoPtr_remove_Hold2Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664607);
			MidiEvents.NativeMethodInfoPtr_add_SoundController1Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664608);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController1Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664609);
			MidiEvents.NativeMethodInfoPtr_add_SoundController2Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664610);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController2Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664611);
			MidiEvents.NativeMethodInfoPtr_add_SoundController3Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664612);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController3Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664613);
			MidiEvents.NativeMethodInfoPtr_add_SoundController4Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664614);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController4Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664615);
			MidiEvents.NativeMethodInfoPtr_add_SoundController5Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664616);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController5Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664617);
			MidiEvents.NativeMethodInfoPtr_add_SoundController6Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664618);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController6Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664619);
			MidiEvents.NativeMethodInfoPtr_add_SoundController7Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664620);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController7Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664621);
			MidiEvents.NativeMethodInfoPtr_add_SoundController8Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664622);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController8Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664623);
			MidiEvents.NativeMethodInfoPtr_add_SoundController9Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664624);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController9Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664625);
			MidiEvents.NativeMethodInfoPtr_add_SoundController10Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664626);
			MidiEvents.NativeMethodInfoPtr_remove_SoundController10Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664627);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController5Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664628);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController5Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664629);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController6Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664630);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController6Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664631);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController7Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664632);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController7Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664633);
			MidiEvents.NativeMethodInfoPtr_add_GeneralPurposeController8Event_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664634);
			MidiEvents.NativeMethodInfoPtr_remove_GeneralPurposeController8Event_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664635);
			MidiEvents.NativeMethodInfoPtr_add_PortamentoControlEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664636);
			MidiEvents.NativeMethodInfoPtr_remove_PortamentoControlEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664637);
			MidiEvents.NativeMethodInfoPtr_add_Effects1DepthEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664638);
			MidiEvents.NativeMethodInfoPtr_remove_Effects1DepthEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664639);
			MidiEvents.NativeMethodInfoPtr_add_Effects2DepthEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664640);
			MidiEvents.NativeMethodInfoPtr_remove_Effects2DepthEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664641);
			MidiEvents.NativeMethodInfoPtr_add_Effects3DepthEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664642);
			MidiEvents.NativeMethodInfoPtr_remove_Effects3DepthEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664643);
			MidiEvents.NativeMethodInfoPtr_add_Effects4DepthEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664644);
			MidiEvents.NativeMethodInfoPtr_remove_Effects4DepthEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664645);
			MidiEvents.NativeMethodInfoPtr_add_Effects5DepthEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664646);
			MidiEvents.NativeMethodInfoPtr_remove_Effects5DepthEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664647);
			MidiEvents.NativeMethodInfoPtr_add_DataIncrementEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664648);
			MidiEvents.NativeMethodInfoPtr_remove_DataIncrementEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664649);
			MidiEvents.NativeMethodInfoPtr_add_DataDecrementEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664650);
			MidiEvents.NativeMethodInfoPtr_remove_DataDecrementEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664651);
			MidiEvents.NativeMethodInfoPtr_add_NonRegisteredParameteLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664652);
			MidiEvents.NativeMethodInfoPtr_remove_NonRegisteredParameteLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664653);
			MidiEvents.NativeMethodInfoPtr_add_NonRegisteredParameteMSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664654);
			MidiEvents.NativeMethodInfoPtr_remove_NonRegisteredParameteMSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664655);
			MidiEvents.NativeMethodInfoPtr_add_RegisteredParameterLSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664656);
			MidiEvents.NativeMethodInfoPtr_remove_RegisteredParameterLSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664657);
			MidiEvents.NativeMethodInfoPtr_add_RegisteredParameterMSBEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664658);
			MidiEvents.NativeMethodInfoPtr_remove_RegisteredParameterMSBEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664659);
			MidiEvents.NativeMethodInfoPtr_add_AllSoundOffEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664660);
			MidiEvents.NativeMethodInfoPtr_remove_AllSoundOffEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664661);
			MidiEvents.NativeMethodInfoPtr_add_ResetControllersEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664662);
			MidiEvents.NativeMethodInfoPtr_remove_ResetControllersEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664663);
			MidiEvents.NativeMethodInfoPtr_add_AllNotesOffEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664664);
			MidiEvents.NativeMethodInfoPtr_remove_AllNotesOffEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664665);
			MidiEvents.NativeMethodInfoPtr_add_OmniModeOffEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664666);
			MidiEvents.NativeMethodInfoPtr_remove_OmniModeOffEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664667);
			MidiEvents.NativeMethodInfoPtr_add_OmniModeOnEvent_Public_add_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664668);
			MidiEvents.NativeMethodInfoPtr_remove_OmniModeOnEvent_Public_rem_Void_ControllerEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664669);
			MidiEvents.NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664670);
			MidiEvents.NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664671);
			MidiEvents.NativeMethodInfoPtr_AddNoteOn_Public_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664672);
			MidiEvents.NativeMethodInfoPtr_AddNoteOff_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664673);
			MidiEvents.NativeMethodInfoPtr_ProcessMidiMessage_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664674);
			MidiEvents.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, 100664675);
		}

		// Token: 0x06000D09 RID: 3337 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x0003C178 File Offset: 0x0003A378
		// (set) Token: 0x06000D0B RID: 3339 RVA: 0x0003C1A1 File Offset: 0x0003A3A1
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0003C1C8 File Offset: 0x0003A3C8
		// (set) Token: 0x06000D0D RID: 3341 RVA: 0x0003C1F0 File Offset: 0x0003A3F0
		public unsafe int DeviceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DeviceId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DeviceId)) = value;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0003C214 File Offset: 0x0003A414
		// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0003C23C File Offset: 0x0003A43C
		public unsafe bool log
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_log);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_log)) = value;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0003C260 File Offset: 0x0003A460
		// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0003C294 File Offset: 0x0003A494
		public unsafe Action<string> OnLog
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OnLog);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OnLog), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0003C2BC File Offset: 0x0003A4BC
		// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0003C2F0 File Offset: 0x0003A4F0
		public unsafe List<IMidiSender> _generators
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr__generators);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IMidiSender>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr__generators), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0003C318 File Offset: 0x0003A518
		// (set) Token: 0x06000D15 RID: 3349 RVA: 0x0003C34C File Offset: 0x0003A54C
		public unsafe ShortMessageEventHandler ShortMessageEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ShortMessageEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0003C374 File Offset: 0x0003A574
		// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0003C3A8 File Offset: 0x0003A5A8
		public unsafe MidiEvents.NoteEventHandler NoteOnEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteOnEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteOnEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0003C3D0 File Offset: 0x0003A5D0
		// (set) Token: 0x06000D19 RID: 3353 RVA: 0x0003C404 File Offset: 0x0003A604
		public unsafe MidiEvents.NoteEventHandler NoteOffEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteOffEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteOffEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0003C42C File Offset: 0x0003A62C
		// (set) Token: 0x06000D1B RID: 3355 RVA: 0x0003C460 File Offset: 0x0003A660
		public unsafe MidiEvents.NoteEventHandler NoteAfterTouchEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteAfterTouchEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NoteAfterTouchEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0003C488 File Offset: 0x0003A688
		// (set) Token: 0x06000D1D RID: 3357 RVA: 0x0003C4BC File Offset: 0x0003A6BC
		public unsafe MidiEvents.NoteEventHandler ProgramChangedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ProgramChangedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ProgramChangedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0003C4E4 File Offset: 0x0003A6E4
		// (set) Token: 0x06000D1F RID: 3359 RVA: 0x0003C518 File Offset: 0x0003A718
		public unsafe MidiEvents.NoteEventHandler ChannelAfterTouchEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ChannelAfterTouchEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ChannelAfterTouchEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0003C540 File Offset: 0x0003A740
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x0003C574 File Offset: 0x0003A774
		public unsafe MidiEvents.NoteEventHandler PitchBendEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PitchBendEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.NoteEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PitchBendEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0003C59C File Offset: 0x0003A79C
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x0003C5D0 File Offset: 0x0003A7D0
		public unsafe MidiEvents.ControllerEventHandler ControllerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ControllerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ControllerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0003C5F8 File Offset: 0x0003A7F8
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x0003C62C File Offset: 0x0003A82C
		public unsafe MidiEvents.PedalEventHandler PedalOnEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PedalOnEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.PedalEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PedalOnEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0003C654 File Offset: 0x0003A854
		// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0003C688 File Offset: 0x0003A888
		public unsafe MidiEvents.PedalEventHandler PedalOffEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PedalOffEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.PedalEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PedalOffEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0003C6B0 File Offset: 0x0003A8B0
		// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0003C6E4 File Offset: 0x0003A8E4
		public unsafe MidiEvents.ControllerEventHandler BankSelectEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BankSelectEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BankSelectEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x0003C70C File Offset: 0x0003A90C
		// (set) Token: 0x06000D2B RID: 3371 RVA: 0x0003C740 File Offset: 0x0003A940
		public unsafe MidiEvents.ControllerEventHandler ModulationEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ModulationEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ModulationEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x0003C768 File Offset: 0x0003A968
		// (set) Token: 0x06000D2D RID: 3373 RVA: 0x0003C79C File Offset: 0x0003A99C
		public unsafe MidiEvents.ControllerEventHandler BreathControllerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BreathControllerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BreathControllerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x0003C7C4 File Offset: 0x0003A9C4
		// (set) Token: 0x06000D2F RID: 3375 RVA: 0x0003C7F8 File Offset: 0x0003A9F8
		public unsafe MidiEvents.ControllerEventHandler FootControllerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_FootControllerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_FootControllerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x0003C820 File Offset: 0x0003AA20
		// (set) Token: 0x06000D31 RID: 3377 RVA: 0x0003C854 File Offset: 0x0003AA54
		public unsafe MidiEvents.ControllerEventHandler PortamentoTimeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoTimeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoTimeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x0003C87C File Offset: 0x0003AA7C
		// (set) Token: 0x06000D33 RID: 3379 RVA: 0x0003C8B0 File Offset: 0x0003AAB0
		public unsafe MidiEvents.ControllerEventHandler DataEntryEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataEntryEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataEntryEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x0003C8D8 File Offset: 0x0003AAD8
		// (set) Token: 0x06000D35 RID: 3381 RVA: 0x0003C90C File Offset: 0x0003AB0C
		public unsafe MidiEvents.ControllerEventHandler MainVolumeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_MainVolumeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_MainVolumeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x0003C934 File Offset: 0x0003AB34
		// (set) Token: 0x06000D37 RID: 3383 RVA: 0x0003C968 File Offset: 0x0003AB68
		public unsafe MidiEvents.ControllerEventHandler BalanceEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BalanceEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BalanceEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x0003C990 File Offset: 0x0003AB90
		// (set) Token: 0x06000D39 RID: 3385 RVA: 0x0003C9C4 File Offset: 0x0003ABC4
		public unsafe MidiEvents.ControllerEventHandler PanEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PanEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PanEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x0003C9EC File Offset: 0x0003ABEC
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x0003CA20 File Offset: 0x0003AC20
		public unsafe MidiEvents.ControllerEventHandler ExpressionControllerEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ExpressionControllerEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ExpressionControllerEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x0003CA48 File Offset: 0x0003AC48
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x0003CA7C File Offset: 0x0003AC7C
		public unsafe MidiEvents.ControllerEventHandler EffectControl1Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl1Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl1Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x0003CAA4 File Offset: 0x0003ACA4
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x0003CAD8 File Offset: 0x0003ACD8
		public unsafe MidiEvents.ControllerEventHandler EffectControl2Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl2Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl2Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0003CB00 File Offset: 0x0003AD00
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0003CB34 File Offset: 0x0003AD34
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController1Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController1Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController1Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0003CB5C File Offset: 0x0003AD5C
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0003CB90 File Offset: 0x0003AD90
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController2Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController2Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController2Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0003CBB8 File Offset: 0x0003ADB8
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x0003CBEC File Offset: 0x0003ADEC
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController3Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController3Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController3Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0003CC14 File Offset: 0x0003AE14
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x0003CC48 File Offset: 0x0003AE48
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController4Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController4Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController4Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0003CC70 File Offset: 0x0003AE70
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x0003CCA4 File Offset: 0x0003AEA4
		public unsafe MidiEvents.ControllerEventHandler BankSelectLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BankSelectLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BankSelectLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x0003CCCC File Offset: 0x0003AECC
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x0003CD00 File Offset: 0x0003AF00
		public unsafe MidiEvents.ControllerEventHandler ModulationLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ModulationLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ModulationLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0003CD28 File Offset: 0x0003AF28
		// (set) Token: 0x06000D4D RID: 3405 RVA: 0x0003CD5C File Offset: 0x0003AF5C
		public unsafe MidiEvents.ControllerEventHandler BreathControllerLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BreathControllerLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BreathControllerLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0003CD84 File Offset: 0x0003AF84
		// (set) Token: 0x06000D4F RID: 3407 RVA: 0x0003CDB8 File Offset: 0x0003AFB8
		public unsafe MidiEvents.ControllerEventHandler FootControllerLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_FootControllerLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_FootControllerLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0003CDE0 File Offset: 0x0003AFE0
		// (set) Token: 0x06000D51 RID: 3409 RVA: 0x0003CE14 File Offset: 0x0003B014
		public unsafe MidiEvents.ControllerEventHandler PortamentoTimeLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoTimeLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoTimeLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0003CE3C File Offset: 0x0003B03C
		// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0003CE70 File Offset: 0x0003B070
		public unsafe MidiEvents.ControllerEventHandler DataEntryLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataEntryLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataEntryLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x0003CE98 File Offset: 0x0003B098
		// (set) Token: 0x06000D55 RID: 3413 RVA: 0x0003CECC File Offset: 0x0003B0CC
		public unsafe MidiEvents.ControllerEventHandler MainVolumeLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_MainVolumeLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_MainVolumeLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0003CEF4 File Offset: 0x0003B0F4
		// (set) Token: 0x06000D57 RID: 3415 RVA: 0x0003CF28 File Offset: 0x0003B128
		public unsafe MidiEvents.ControllerEventHandler BalanceLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BalanceLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_BalanceLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0003CF50 File Offset: 0x0003B150
		// (set) Token: 0x06000D59 RID: 3417 RVA: 0x0003CF84 File Offset: 0x0003B184
		public unsafe MidiEvents.ControllerEventHandler PanLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PanLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PanLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0003CFAC File Offset: 0x0003B1AC
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x0003CFE0 File Offset: 0x0003B1E0
		public unsafe MidiEvents.ControllerEventHandler ExpressionControllerLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ExpressionControllerLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ExpressionControllerLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0003D008 File Offset: 0x0003B208
		// (set) Token: 0x06000D5D RID: 3421 RVA: 0x0003D03C File Offset: 0x0003B23C
		public unsafe MidiEvents.ControllerEventHandler EffectControl1LSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl1LSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl1LSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x0003D064 File Offset: 0x0003B264
		// (set) Token: 0x06000D5F RID: 3423 RVA: 0x0003D098 File Offset: 0x0003B298
		public unsafe MidiEvents.ControllerEventHandler EffectControl2LSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl2LSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_EffectControl2LSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0003D0C0 File Offset: 0x0003B2C0
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x0003D0F4 File Offset: 0x0003B2F4
		public unsafe MidiEvents.ControllerEventHandler DamperPedalEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DamperPedalEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DamperPedalEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0003D11C File Offset: 0x0003B31C
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x0003D150 File Offset: 0x0003B350
		public unsafe MidiEvents.ControllerEventHandler PortamentoEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x0003D178 File Offset: 0x0003B378
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x0003D1AC File Offset: 0x0003B3AC
		public unsafe MidiEvents.ControllerEventHandler SostenutoEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SostenutoEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SostenutoEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0003D1D4 File Offset: 0x0003B3D4
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x0003D208 File Offset: 0x0003B408
		public unsafe MidiEvents.ControllerEventHandler SoftPedalEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoftPedalEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoftPedalEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000D68 RID: 3432 RVA: 0x0003D230 File Offset: 0x0003B430
		// (set) Token: 0x06000D69 RID: 3433 RVA: 0x0003D264 File Offset: 0x0003B464
		public unsafe MidiEvents.ControllerEventHandler LegatoFootswitchEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_LegatoFootswitchEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_LegatoFootswitchEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000D6A RID: 3434 RVA: 0x0003D28C File Offset: 0x0003B48C
		// (set) Token: 0x06000D6B RID: 3435 RVA: 0x0003D2C0 File Offset: 0x0003B4C0
		public unsafe MidiEvents.ControllerEventHandler Hold2Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Hold2Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Hold2Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000D6C RID: 3436 RVA: 0x0003D2E8 File Offset: 0x0003B4E8
		// (set) Token: 0x06000D6D RID: 3437 RVA: 0x0003D31C File Offset: 0x0003B51C
		public unsafe MidiEvents.ControllerEventHandler SoundController1Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController1Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController1Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000D6E RID: 3438 RVA: 0x0003D344 File Offset: 0x0003B544
		// (set) Token: 0x06000D6F RID: 3439 RVA: 0x0003D378 File Offset: 0x0003B578
		public unsafe MidiEvents.ControllerEventHandler SoundController2Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController2Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController2Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x0003D3A0 File Offset: 0x0003B5A0
		// (set) Token: 0x06000D71 RID: 3441 RVA: 0x0003D3D4 File Offset: 0x0003B5D4
		public unsafe MidiEvents.ControllerEventHandler SoundController3Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController3Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController3Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x0003D3FC File Offset: 0x0003B5FC
		// (set) Token: 0x06000D73 RID: 3443 RVA: 0x0003D430 File Offset: 0x0003B630
		public unsafe MidiEvents.ControllerEventHandler SoundController4Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController4Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController4Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0003D458 File Offset: 0x0003B658
		// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0003D48C File Offset: 0x0003B68C
		public unsafe MidiEvents.ControllerEventHandler SoundController5Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController5Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController5Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x0003D4B4 File Offset: 0x0003B6B4
		// (set) Token: 0x06000D77 RID: 3447 RVA: 0x0003D4E8 File Offset: 0x0003B6E8
		public unsafe MidiEvents.ControllerEventHandler SoundController6Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController6Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController6Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x0003D510 File Offset: 0x0003B710
		// (set) Token: 0x06000D79 RID: 3449 RVA: 0x0003D544 File Offset: 0x0003B744
		public unsafe MidiEvents.ControllerEventHandler SoundController7Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController7Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController7Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0003D56C File Offset: 0x0003B76C
		// (set) Token: 0x06000D7B RID: 3451 RVA: 0x0003D5A0 File Offset: 0x0003B7A0
		public unsafe MidiEvents.ControllerEventHandler SoundController8Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController8Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController8Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0003D5C8 File Offset: 0x0003B7C8
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x0003D5FC File Offset: 0x0003B7FC
		public unsafe MidiEvents.ControllerEventHandler SoundController9Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController9Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController9Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x0003D624 File Offset: 0x0003B824
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x0003D658 File Offset: 0x0003B858
		public unsafe MidiEvents.ControllerEventHandler SoundController10Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController10Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_SoundController10Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x0003D680 File Offset: 0x0003B880
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x0003D6B4 File Offset: 0x0003B8B4
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController5Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController5Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController5Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x0003D6DC File Offset: 0x0003B8DC
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x0003D710 File Offset: 0x0003B910
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController6Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController6Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController6Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x0003D738 File Offset: 0x0003B938
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x0003D76C File Offset: 0x0003B96C
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController7Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController7Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController7Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000D86 RID: 3462 RVA: 0x0003D794 File Offset: 0x0003B994
		// (set) Token: 0x06000D87 RID: 3463 RVA: 0x0003D7C8 File Offset: 0x0003B9C8
		public unsafe MidiEvents.ControllerEventHandler GeneralPurposeController8Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController8Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_GeneralPurposeController8Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x0003D7F0 File Offset: 0x0003B9F0
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0003D824 File Offset: 0x0003BA24
		public unsafe MidiEvents.ControllerEventHandler PortamentoControlEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoControlEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_PortamentoControlEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0003D84C File Offset: 0x0003BA4C
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x0003D880 File Offset: 0x0003BA80
		public unsafe MidiEvents.ControllerEventHandler Effects1DepthEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects1DepthEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects1DepthEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0003D8A8 File Offset: 0x0003BAA8
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x0003D8DC File Offset: 0x0003BADC
		public unsafe MidiEvents.ControllerEventHandler Effects2DepthEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects2DepthEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects2DepthEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x0003D904 File Offset: 0x0003BB04
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x0003D938 File Offset: 0x0003BB38
		public unsafe MidiEvents.ControllerEventHandler Effects3DepthEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects3DepthEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects3DepthEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0003D960 File Offset: 0x0003BB60
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x0003D994 File Offset: 0x0003BB94
		public unsafe MidiEvents.ControllerEventHandler Effects4DepthEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects4DepthEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects4DepthEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0003D9BC File Offset: 0x0003BBBC
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x0003D9F0 File Offset: 0x0003BBF0
		public unsafe MidiEvents.ControllerEventHandler Effects5DepthEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects5DepthEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_Effects5DepthEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0003DA18 File Offset: 0x0003BC18
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0003DA4C File Offset: 0x0003BC4C
		public unsafe MidiEvents.ControllerEventHandler DataIncrementEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataIncrementEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataIncrementEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0003DA74 File Offset: 0x0003BC74
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0003DAA8 File Offset: 0x0003BCA8
		public unsafe MidiEvents.ControllerEventHandler DataDecrementEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataDecrementEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_DataDecrementEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x0003DAD0 File Offset: 0x0003BCD0
		// (set) Token: 0x06000D99 RID: 3481 RVA: 0x0003DB04 File Offset: 0x0003BD04
		public unsafe MidiEvents.ControllerEventHandler NonRegisteredParameteLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0003DB2C File Offset: 0x0003BD2C
		// (set) Token: 0x06000D9B RID: 3483 RVA: 0x0003DB60 File Offset: 0x0003BD60
		public unsafe MidiEvents.ControllerEventHandler NonRegisteredParameteMSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteMSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_NonRegisteredParameteMSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0003DB88 File Offset: 0x0003BD88
		// (set) Token: 0x06000D9D RID: 3485 RVA: 0x0003DBBC File Offset: 0x0003BDBC
		public unsafe MidiEvents.ControllerEventHandler RegisteredParameterLSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_RegisteredParameterLSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_RegisteredParameterLSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0003DBE4 File Offset: 0x0003BDE4
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0003DC18 File Offset: 0x0003BE18
		public unsafe MidiEvents.ControllerEventHandler RegisteredParameterMSBEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_RegisteredParameterMSBEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_RegisteredParameterMSBEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x0003DC40 File Offset: 0x0003BE40
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x0003DC74 File Offset: 0x0003BE74
		public unsafe MidiEvents.ControllerEventHandler AllSoundOffEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_AllSoundOffEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_AllSoundOffEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0003DC9C File Offset: 0x0003BE9C
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0003DCD0 File Offset: 0x0003BED0
		public unsafe MidiEvents.ControllerEventHandler ResetControllersEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ResetControllersEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_ResetControllersEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x0003DCF8 File Offset: 0x0003BEF8
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0003DD2C File Offset: 0x0003BF2C
		public unsafe MidiEvents.ControllerEventHandler AllNotesOffEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_AllNotesOffEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_AllNotesOffEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000DA6 RID: 3494 RVA: 0x0003DD54 File Offset: 0x0003BF54
		// (set) Token: 0x06000DA7 RID: 3495 RVA: 0x0003DD88 File Offset: 0x0003BF88
		public unsafe MidiEvents.ControllerEventHandler OmniModeOffEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OmniModeOffEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OmniModeOffEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06000DA8 RID: 3496 RVA: 0x0003DDB0 File Offset: 0x0003BFB0
		// (set) Token: 0x06000DA9 RID: 3497 RVA: 0x0003DDE4 File Offset: 0x0003BFE4
		public unsafe MidiEvents.ControllerEventHandler OmniModeOnEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OmniModeOnEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents.ControllerEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvents.NativeFieldInfoPtr_OmniModeOnEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeFieldInfoPtr_DeviceId;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeFieldInfoPtr_log;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeFieldInfoPtr_OnLog;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeFieldInfoPtr__generators;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr_NoteOnEvent;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeFieldInfoPtr_NoteOffEvent;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeFieldInfoPtr_NoteAfterTouchEvent;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeFieldInfoPtr_ProgramChangedEvent;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeFieldInfoPtr_ChannelAfterTouchEvent;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeFieldInfoPtr_PitchBendEvent;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeFieldInfoPtr_ControllerEvent;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeFieldInfoPtr_PedalOnEvent;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeFieldInfoPtr_PedalOffEvent;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeFieldInfoPtr_BankSelectEvent;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeFieldInfoPtr_ModulationEvent;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeFieldInfoPtr_BreathControllerEvent;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeFieldInfoPtr_FootControllerEvent;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeFieldInfoPtr_PortamentoTimeEvent;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeFieldInfoPtr_DataEntryEvent;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeFieldInfoPtr_MainVolumeEvent;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeFieldInfoPtr_BalanceEvent;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeFieldInfoPtr_PanEvent;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeFieldInfoPtr_ExpressionControllerEvent;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeFieldInfoPtr_EffectControl1Event;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeFieldInfoPtr_EffectControl2Event;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController1Event;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController2Event;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController3Event;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController4Event;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeFieldInfoPtr_BankSelectLSBEvent;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeFieldInfoPtr_ModulationLSBEvent;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeFieldInfoPtr_BreathControllerLSBEvent;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeFieldInfoPtr_FootControllerLSBEvent;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_PortamentoTimeLSBEvent;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_DataEntryLSBEvent;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_MainVolumeLSBEvent;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeFieldInfoPtr_BalanceLSBEvent;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeFieldInfoPtr_PanLSBEvent;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeFieldInfoPtr_ExpressionControllerLSBEvent;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeFieldInfoPtr_EffectControl1LSBEvent;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeFieldInfoPtr_EffectControl2LSBEvent;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeFieldInfoPtr_DamperPedalEvent;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeFieldInfoPtr_PortamentoEvent;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeFieldInfoPtr_SostenutoEvent;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeFieldInfoPtr_SoftPedalEvent;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeFieldInfoPtr_LegatoFootswitchEvent;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeFieldInfoPtr_Hold2Event;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeFieldInfoPtr_SoundController1Event;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeFieldInfoPtr_SoundController2Event;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeFieldInfoPtr_SoundController3Event;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeFieldInfoPtr_SoundController4Event;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeFieldInfoPtr_SoundController5Event;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeFieldInfoPtr_SoundController6Event;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeFieldInfoPtr_SoundController7Event;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeFieldInfoPtr_SoundController8Event;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeFieldInfoPtr_SoundController9Event;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeFieldInfoPtr_SoundController10Event;

		// Token: 0x0400088D RID: 2189
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController5Event;

		// Token: 0x0400088E RID: 2190
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController6Event;

		// Token: 0x0400088F RID: 2191
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController7Event;

		// Token: 0x04000890 RID: 2192
		private static readonly IntPtr NativeFieldInfoPtr_GeneralPurposeController8Event;

		// Token: 0x04000891 RID: 2193
		private static readonly IntPtr NativeFieldInfoPtr_PortamentoControlEvent;

		// Token: 0x04000892 RID: 2194
		private static readonly IntPtr NativeFieldInfoPtr_Effects1DepthEvent;

		// Token: 0x04000893 RID: 2195
		private static readonly IntPtr NativeFieldInfoPtr_Effects2DepthEvent;

		// Token: 0x04000894 RID: 2196
		private static readonly IntPtr NativeFieldInfoPtr_Effects3DepthEvent;

		// Token: 0x04000895 RID: 2197
		private static readonly IntPtr NativeFieldInfoPtr_Effects4DepthEvent;

		// Token: 0x04000896 RID: 2198
		private static readonly IntPtr NativeFieldInfoPtr_Effects5DepthEvent;

		// Token: 0x04000897 RID: 2199
		private static readonly IntPtr NativeFieldInfoPtr_DataIncrementEvent;

		// Token: 0x04000898 RID: 2200
		private static readonly IntPtr NativeFieldInfoPtr_DataDecrementEvent;

		// Token: 0x04000899 RID: 2201
		private static readonly IntPtr NativeFieldInfoPtr_NonRegisteredParameteLSBEvent;

		// Token: 0x0400089A RID: 2202
		private static readonly IntPtr NativeFieldInfoPtr_NonRegisteredParameteMSBEvent;

		// Token: 0x0400089B RID: 2203
		private static readonly IntPtr NativeFieldInfoPtr_RegisteredParameterLSBEvent;

		// Token: 0x0400089C RID: 2204
		private static readonly IntPtr NativeFieldInfoPtr_RegisteredParameterMSBEvent;

		// Token: 0x0400089D RID: 2205
		private static readonly IntPtr NativeFieldInfoPtr_AllSoundOffEvent;

		// Token: 0x0400089E RID: 2206
		private static readonly IntPtr NativeFieldInfoPtr_ResetControllersEvent;

		// Token: 0x0400089F RID: 2207
		private static readonly IntPtr NativeFieldInfoPtr_AllNotesOffEvent;

		// Token: 0x040008A0 RID: 2208
		private static readonly IntPtr NativeFieldInfoPtr_OmniModeOffEvent;

		// Token: 0x040008A1 RID: 2209
		private static readonly IntPtr NativeFieldInfoPtr_OmniModeOnEvent;

		// Token: 0x040008A2 RID: 2210
		private static readonly IntPtr NativeMethodInfoPtr_ShortMessage_Private_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x040008A3 RID: 2211
		private static readonly IntPtr NativeMethodInfoPtr_HasSender_Public_Boolean_IMidiSender_0;

		// Token: 0x040008A4 RID: 2212
		private static readonly IntPtr NativeMethodInfoPtr_AddSender_Public_Boolean_IMidiSender_0;

		// Token: 0x040008A5 RID: 2213
		private static readonly IntPtr NativeMethodInfoPtr_RemoveSender_Public_Void_IMidiSender_0;

		// Token: 0x040008A6 RID: 2214
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAllSenders_Public_Void_0;

		// Token: 0x040008A7 RID: 2215
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040008A8 RID: 2216
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x040008A9 RID: 2217
		private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_add_Void_ShortMessageEventHandler_0;

		// Token: 0x040008AA RID: 2218
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_rem_Void_ShortMessageEventHandler_0;

		// Token: 0x040008AB RID: 2219
		private static readonly IntPtr NativeMethodInfoPtr_add_NoteOnEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008AC RID: 2220
		private static readonly IntPtr NativeMethodInfoPtr_remove_NoteOnEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008AD RID: 2221
		private static readonly IntPtr NativeMethodInfoPtr_add_NoteOffEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008AE RID: 2222
		private static readonly IntPtr NativeMethodInfoPtr_remove_NoteOffEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008AF RID: 2223
		private static readonly IntPtr NativeMethodInfoPtr_add_NoteAfterTouchEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008B0 RID: 2224
		private static readonly IntPtr NativeMethodInfoPtr_remove_NoteAfterTouchEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008B1 RID: 2225
		private static readonly IntPtr NativeMethodInfoPtr_add_ProgramChangedEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008B2 RID: 2226
		private static readonly IntPtr NativeMethodInfoPtr_remove_ProgramChangedEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008B3 RID: 2227
		private static readonly IntPtr NativeMethodInfoPtr_add_ChannelAfterTouchEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008B4 RID: 2228
		private static readonly IntPtr NativeMethodInfoPtr_remove_ChannelAfterTouchEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008B5 RID: 2229
		private static readonly IntPtr NativeMethodInfoPtr_add_PitchBendEvent_Public_add_Void_NoteEventHandler_0;

		// Token: 0x040008B6 RID: 2230
		private static readonly IntPtr NativeMethodInfoPtr_remove_PitchBendEvent_Public_rem_Void_NoteEventHandler_0;

		// Token: 0x040008B7 RID: 2231
		private static readonly IntPtr NativeMethodInfoPtr_add_ControllerEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008B8 RID: 2232
		private static readonly IntPtr NativeMethodInfoPtr_remove_ControllerEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008B9 RID: 2233
		private static readonly IntPtr NativeMethodInfoPtr_add_PedalOnEvent_Public_add_Void_PedalEventHandler_0;

		// Token: 0x040008BA RID: 2234
		private static readonly IntPtr NativeMethodInfoPtr_remove_PedalOnEvent_Public_rem_Void_PedalEventHandler_0;

		// Token: 0x040008BB RID: 2235
		private static readonly IntPtr NativeMethodInfoPtr_add_PedalOffEvent_Public_add_Void_PedalEventHandler_0;

		// Token: 0x040008BC RID: 2236
		private static readonly IntPtr NativeMethodInfoPtr_remove_PedalOffEvent_Public_rem_Void_PedalEventHandler_0;

		// Token: 0x040008BD RID: 2237
		private static readonly IntPtr NativeMethodInfoPtr_add_BankSelectEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008BE RID: 2238
		private static readonly IntPtr NativeMethodInfoPtr_remove_BankSelectEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008BF RID: 2239
		private static readonly IntPtr NativeMethodInfoPtr_add_ModulationEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008C0 RID: 2240
		private static readonly IntPtr NativeMethodInfoPtr_remove_ModulationEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008C1 RID: 2241
		private static readonly IntPtr NativeMethodInfoPtr_add_BreathControllerEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008C2 RID: 2242
		private static readonly IntPtr NativeMethodInfoPtr_remove_BreathControllerEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008C3 RID: 2243
		private static readonly IntPtr NativeMethodInfoPtr_add_FootControllerEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008C4 RID: 2244
		private static readonly IntPtr NativeMethodInfoPtr_remove_FootControllerEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008C5 RID: 2245
		private static readonly IntPtr NativeMethodInfoPtr_add_PortamentoTimeEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008C6 RID: 2246
		private static readonly IntPtr NativeMethodInfoPtr_remove_PortamentoTimeEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008C7 RID: 2247
		private static readonly IntPtr NativeMethodInfoPtr_add_DataEntryEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008C8 RID: 2248
		private static readonly IntPtr NativeMethodInfoPtr_remove_DataEntryEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008C9 RID: 2249
		private static readonly IntPtr NativeMethodInfoPtr_add_MainVolumeEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008CA RID: 2250
		private static readonly IntPtr NativeMethodInfoPtr_remove_MainVolumeEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeMethodInfoPtr_add_BalanceEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeMethodInfoPtr_remove_BalanceEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeMethodInfoPtr_add_PanEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeMethodInfoPtr_remove_PanEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeMethodInfoPtr_add_ExpressionControllerEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeMethodInfoPtr_remove_ExpressionControllerEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_add_EffectControl1Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_remove_EffectControl1Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_add_EffectControl2Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_remove_EffectControl2Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController1Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController1Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController2Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController2Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController3Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController3Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController4Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController4Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_add_BankSelectLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_remove_BankSelectLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_add_ModulationLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr_remove_ModulationLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008E1 RID: 2273
		private static readonly IntPtr NativeMethodInfoPtr_add_BreathControllerLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008E2 RID: 2274
		private static readonly IntPtr NativeMethodInfoPtr_remove_BreathControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008E3 RID: 2275
		private static readonly IntPtr NativeMethodInfoPtr_add_FootControllerLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008E4 RID: 2276
		private static readonly IntPtr NativeMethodInfoPtr_remove_FootControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008E5 RID: 2277
		private static readonly IntPtr NativeMethodInfoPtr_add_PortamentoTimeLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008E6 RID: 2278
		private static readonly IntPtr NativeMethodInfoPtr_remove_PortamentoTimeLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008E7 RID: 2279
		private static readonly IntPtr NativeMethodInfoPtr_add_DataEntryLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008E8 RID: 2280
		private static readonly IntPtr NativeMethodInfoPtr_remove_DataEntryLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008E9 RID: 2281
		private static readonly IntPtr NativeMethodInfoPtr_add_MainVolumeLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008EA RID: 2282
		private static readonly IntPtr NativeMethodInfoPtr_remove_MainVolumeLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008EB RID: 2283
		private static readonly IntPtr NativeMethodInfoPtr_add_BalanceLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008EC RID: 2284
		private static readonly IntPtr NativeMethodInfoPtr_remove_BalanceLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008ED RID: 2285
		private static readonly IntPtr NativeMethodInfoPtr_add_PanLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008EE RID: 2286
		private static readonly IntPtr NativeMethodInfoPtr_remove_PanLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008EF RID: 2287
		private static readonly IntPtr NativeMethodInfoPtr_add_ExpressionControllerLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008F0 RID: 2288
		private static readonly IntPtr NativeMethodInfoPtr_remove_ExpressionControllerLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008F1 RID: 2289
		private static readonly IntPtr NativeMethodInfoPtr_add_EffectControl1LSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008F2 RID: 2290
		private static readonly IntPtr NativeMethodInfoPtr_remove_EffectControl1LSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008F3 RID: 2291
		private static readonly IntPtr NativeMethodInfoPtr_add_EffectControl2LSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008F4 RID: 2292
		private static readonly IntPtr NativeMethodInfoPtr_remove_EffectControl2LSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr_add_DamperPedalEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeMethodInfoPtr_remove_DamperPedalEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeMethodInfoPtr_add_PortamentoEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeMethodInfoPtr_remove_PortamentoEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeMethodInfoPtr_add_SostenutoEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeMethodInfoPtr_remove_SostenutoEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeMethodInfoPtr_add_SoftPedalEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoftPedalEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeMethodInfoPtr_add_LegatoFootswitchEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeMethodInfoPtr_remove_LegatoFootswitchEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeMethodInfoPtr_add_Hold2Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeMethodInfoPtr_remove_Hold2Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController1Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController1Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController2Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController2Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController3Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController3Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController4Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController4Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController5Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController5Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController6Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController6Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController7Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController7Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController8Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController8Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController9Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController9Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_add_SoundController10Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_remove_SoundController10Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController5Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController5Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController6Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController6Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController7Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController7Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_add_GeneralPurposeController8Event_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_remove_GeneralPurposeController8Event_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_add_PortamentoControlEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr_remove_PortamentoControlEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr_add_Effects1DepthEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_remove_Effects1DepthEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeMethodInfoPtr_add_Effects2DepthEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeMethodInfoPtr_remove_Effects2DepthEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeMethodInfoPtr_add_Effects3DepthEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000924 RID: 2340
		private static readonly IntPtr NativeMethodInfoPtr_remove_Effects3DepthEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000925 RID: 2341
		private static readonly IntPtr NativeMethodInfoPtr_add_Effects4DepthEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000926 RID: 2342
		private static readonly IntPtr NativeMethodInfoPtr_remove_Effects4DepthEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000927 RID: 2343
		private static readonly IntPtr NativeMethodInfoPtr_add_Effects5DepthEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000928 RID: 2344
		private static readonly IntPtr NativeMethodInfoPtr_remove_Effects5DepthEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000929 RID: 2345
		private static readonly IntPtr NativeMethodInfoPtr_add_DataIncrementEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400092A RID: 2346
		private static readonly IntPtr NativeMethodInfoPtr_remove_DataIncrementEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400092B RID: 2347
		private static readonly IntPtr NativeMethodInfoPtr_add_DataDecrementEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400092C RID: 2348
		private static readonly IntPtr NativeMethodInfoPtr_remove_DataDecrementEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400092D RID: 2349
		private static readonly IntPtr NativeMethodInfoPtr_add_NonRegisteredParameteLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400092E RID: 2350
		private static readonly IntPtr NativeMethodInfoPtr_remove_NonRegisteredParameteLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400092F RID: 2351
		private static readonly IntPtr NativeMethodInfoPtr_add_NonRegisteredParameteMSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000930 RID: 2352
		private static readonly IntPtr NativeMethodInfoPtr_remove_NonRegisteredParameteMSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000931 RID: 2353
		private static readonly IntPtr NativeMethodInfoPtr_add_RegisteredParameterLSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000932 RID: 2354
		private static readonly IntPtr NativeMethodInfoPtr_remove_RegisteredParameterLSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000933 RID: 2355
		private static readonly IntPtr NativeMethodInfoPtr_add_RegisteredParameterMSBEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000934 RID: 2356
		private static readonly IntPtr NativeMethodInfoPtr_remove_RegisteredParameterMSBEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000935 RID: 2357
		private static readonly IntPtr NativeMethodInfoPtr_add_AllSoundOffEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000936 RID: 2358
		private static readonly IntPtr NativeMethodInfoPtr_remove_AllSoundOffEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000937 RID: 2359
		private static readonly IntPtr NativeMethodInfoPtr_add_ResetControllersEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x04000938 RID: 2360
		private static readonly IntPtr NativeMethodInfoPtr_remove_ResetControllersEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x04000939 RID: 2361
		private static readonly IntPtr NativeMethodInfoPtr_add_AllNotesOffEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400093A RID: 2362
		private static readonly IntPtr NativeMethodInfoPtr_remove_AllNotesOffEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400093B RID: 2363
		private static readonly IntPtr NativeMethodInfoPtr_add_OmniModeOffEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400093C RID: 2364
		private static readonly IntPtr NativeMethodInfoPtr_remove_OmniModeOffEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400093D RID: 2365
		private static readonly IntPtr NativeMethodInfoPtr_add_OmniModeOnEvent_Public_add_Void_ControllerEventHandler_0;

		// Token: 0x0400093E RID: 2366
		private static readonly IntPtr NativeMethodInfoPtr_remove_OmniModeOnEvent_Public_rem_Void_ControllerEventHandler_0;

		// Token: 0x0400093F RID: 2367
		private static readonly IntPtr NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000940 RID: 2368
		private static readonly IntPtr NativeMethodInfoPtr_AddShortMessage_Public_Void_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeMethodInfoPtr_AddNoteOn_Public_Void_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeMethodInfoPtr_AddNoteOff_Public_Void_Int32_Int32_Int32_0;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMidiMessage_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200008B RID: 139
		[StructLayout(2)]
		public struct NoteDef
		{
			// Token: 0x06000DAA RID: 3498 RVA: 0x0003DE0C File Offset: 0x0003C00C
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 442558, RefRangeEnd = 442609, XrefRangeStart = 442558, XrefRangeEnd = 442609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoteDef(ChannelEnum channel, NoteEnum note, AccidentalEnum accidental, OctaveEnum octave)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref channel;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref note;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref accidental;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref octave;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NoteDef.NativeMethodInfoPtr__ctor_Public_Void_ChannelEnum_NoteEnum_AccidentalEnum_OctaveEnum_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DAB RID: 3499 RVA: 0x0003DE8C File Offset: 0x0003C08C
			// Note: this type is marked as 'beforefieldinit'.
			static NoteDef()
			{
				Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NoteDef");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr);
				MidiEvents.NoteDef.NativeFieldInfoPtr_Channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, "Channel");
				MidiEvents.NoteDef.NativeFieldInfoPtr_Note = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, "Note");
				MidiEvents.NoteDef.NativeFieldInfoPtr_Accidental = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, "Accidental");
				MidiEvents.NoteDef.NativeFieldInfoPtr_Octave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, "Octave");
				MidiEvents.NoteDef.NativeMethodInfoPtr__ctor_Public_Void_ChannelEnum_NoteEnum_AccidentalEnum_OctaveEnum_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, 100664676);
			}

			// Token: 0x06000DAC RID: 3500 RVA: 0x0003DF1B File Offset: 0x0003C11B
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MidiEvents.NoteDef>.NativeClassPtr, ref this));
			}

			// Token: 0x04000945 RID: 2373
			private static readonly IntPtr NativeFieldInfoPtr_Channel;

			// Token: 0x04000946 RID: 2374
			private static readonly IntPtr NativeFieldInfoPtr_Note;

			// Token: 0x04000947 RID: 2375
			private static readonly IntPtr NativeFieldInfoPtr_Accidental;

			// Token: 0x04000948 RID: 2376
			private static readonly IntPtr NativeFieldInfoPtr_Octave;

			// Token: 0x04000949 RID: 2377
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ChannelEnum_NoteEnum_AccidentalEnum_OctaveEnum_0;

			// Token: 0x0400094A RID: 2378
			[FieldOffset(0)]
			public readonly ChannelEnum Channel;

			// Token: 0x0400094B RID: 2379
			[FieldOffset(4)]
			public readonly NoteEnum Note;

			// Token: 0x0400094C RID: 2380
			[FieldOffset(8)]
			public readonly AccidentalEnum Accidental;

			// Token: 0x0400094D RID: 2381
			[FieldOffset(12)]
			public readonly OctaveEnum Octave;
		}

		// Token: 0x0200008C RID: 140
		public static class Evaluator : Object
		{
			// Token: 0x06000DAD RID: 3501 RVA: 0x0003DF30 File Offset: 0x0003C130
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950094, XrefRangeEnd = 950098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool Matches(MidiEvents.NoteDef n, int id, int value, int channel)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref n;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.Evaluator.NativeMethodInfoPtr_Matches_Public_Static_Boolean_NoteDef_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000DAE RID: 3502 RVA: 0x0003DFBC File Offset: 0x0003C1BC
			// Note: this type is marked as 'beforefieldinit'.
			static Evaluator()
			{
				Il2CppClassPointerStore<MidiEvents.Evaluator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "Evaluator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEvents.Evaluator>.NativeClassPtr);
				MidiEvents.Evaluator.NativeMethodInfoPtr_Matches_Public_Static_Boolean_NoteDef_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.Evaluator>.NativeClassPtr, 100664677);
			}

			// Token: 0x06000DAF RID: 3503 RVA: 0x000024BB File Offset: 0x000006BB
			public Evaluator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0400094E RID: 2382
			private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Static_Boolean_NoteDef_Int32_Int32_Int32_0;
		}

		// Token: 0x0200008D RID: 141
		public sealed class NoteEventHandler : MulticastDelegate
		{
			// Token: 0x06000DB0 RID: 3504 RVA: 0x0003DFF0 File Offset: 0x0003C1F0
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 442615, RefRangeEnd = 442636, XrefRangeStart = 442615, XrefRangeEnd = 442636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoteEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NoteEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DB1 RID: 3505 RVA: 0x0003E068 File Offset: 0x0003C268
			[CallerCount(0)]
			public unsafe void Invoke(int aMidiId, int aValue, int aChannel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aMidiId;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NoteEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DB2 RID: 3506 RVA: 0x0003E0E4 File Offset: 0x0003C2E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950098, XrefRangeEnd = 950106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int aMidiId, int aValue, int aChannel, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aMidiId;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NoteEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000DB3 RID: 3507 RVA: 0x0003E1A4 File Offset: 0x0003C3A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.NoteEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000DB4 RID: 3508 RVA: 0x0003E200 File Offset: 0x0003C400
			// Note: this type is marked as 'beforefieldinit'.
			static NoteEventHandler()
			{
				Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "NoteEventHandler");
				MidiEvents.NoteEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr, 100664678);
				MidiEvents.NoteEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr, 100664679);
				MidiEvents.NoteEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr, 100664680);
				MidiEvents.NoteEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.NoteEventHandler>.NativeClassPtr, 100664681);
			}

			// Token: 0x06000DB5 RID: 3509 RVA: 0x0000B9DD File Offset: 0x00009BDD
			public NoteEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000DB6 RID: 3510 RVA: 0x0003E271 File Offset: 0x0003C471
			public static implicit operator MidiEvents.NoteEventHandler(Action<int, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiEvents.NoteEventHandler>(A_0);
			}

			// Token: 0x06000DB7 RID: 3511 RVA: 0x0003E279 File Offset: 0x0003C479
			public static MidiEvents.NoteEventHandler operator +(MidiEvents.NoteEventHandler A_0, MidiEvents.NoteEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiEvents.NoteEventHandler>();
			}

			// Token: 0x06000DB8 RID: 3512 RVA: 0x0003E287 File Offset: 0x0003C487
			public static MidiEvents.NoteEventHandler operator -(MidiEvents.NoteEventHandler A_0, MidiEvents.NoteEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiEvents.NoteEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x0400094F RID: 2383
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000950 RID: 2384
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_0;

			// Token: 0x04000951 RID: 2385
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x04000952 RID: 2386
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200008E RID: 142
		public sealed class PedalEventHandler : MulticastDelegate
		{
			// Token: 0x06000DB9 RID: 3513 RVA: 0x0003E298 File Offset: 0x0003C498
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 442615, RefRangeEnd = 442636, XrefRangeStart = 442615, XrefRangeEnd = 442636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PedalEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.PedalEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DBA RID: 3514 RVA: 0x0003E310 File Offset: 0x0003C510
			[CallerCount(0)]
			public unsafe void Invoke(PedalEnum aPedal, int aValue, int aChannel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aPedal;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.PedalEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PedalEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DBB RID: 3515 RVA: 0x0003E38C File Offset: 0x0003C58C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950106, XrefRangeEnd = 950115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(PedalEnum aPedal, int aValue, int aChannel, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aPedal;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.PedalEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PedalEnum_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000DBC RID: 3516 RVA: 0x0003E44C File Offset: 0x0003C64C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.PedalEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000DBD RID: 3517 RVA: 0x0003E4A8 File Offset: 0x0003C6A8
			// Note: this type is marked as 'beforefieldinit'.
			static PedalEventHandler()
			{
				Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "PedalEventHandler");
				MidiEvents.PedalEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr, 100664682);
				MidiEvents.PedalEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PedalEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr, 100664683);
				MidiEvents.PedalEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PedalEnum_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr, 100664684);
				MidiEvents.PedalEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.PedalEventHandler>.NativeClassPtr, 100664685);
			}

			// Token: 0x06000DBE RID: 3518 RVA: 0x0000B9DD File Offset: 0x00009BDD
			public PedalEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000DBF RID: 3519 RVA: 0x0003E519 File Offset: 0x0003C719
			public static implicit operator MidiEvents.PedalEventHandler(Action<PedalEnum, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiEvents.PedalEventHandler>(A_0);
			}

			// Token: 0x06000DC0 RID: 3520 RVA: 0x0003E521 File Offset: 0x0003C721
			public static MidiEvents.PedalEventHandler operator +(MidiEvents.PedalEventHandler A_0, MidiEvents.PedalEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiEvents.PedalEventHandler>();
			}

			// Token: 0x06000DC1 RID: 3521 RVA: 0x0003E52F File Offset: 0x0003C72F
			public static MidiEvents.PedalEventHandler operator -(MidiEvents.PedalEventHandler A_0, MidiEvents.PedalEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiEvents.PedalEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000953 RID: 2387
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000954 RID: 2388
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_PedalEnum_Int32_Int32_0;

			// Token: 0x04000955 RID: 2389
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_PedalEnum_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x04000956 RID: 2390
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200008F RID: 143
		public sealed class ControllerEventHandler : MulticastDelegate
		{
			// Token: 0x06000DC2 RID: 3522 RVA: 0x0003E540 File Offset: 0x0003C740
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 442615, RefRangeEnd = 442636, XrefRangeStart = 442615, XrefRangeEnd = 442636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ControllerEventHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.ControllerEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DC3 RID: 3523 RVA: 0x0003E5B8 File Offset: 0x0003C7B8
			[CallerCount(0)]
			public unsafe void Invoke(ControllerEnum aControllerCommand, int aValue, int aChannel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aControllerCommand;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ControllerEnum_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000DC4 RID: 3524 RVA: 0x0003E634 File Offset: 0x0003C834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 950115, XrefRangeEnd = 950124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(ControllerEnum aControllerCommand, int aValue, int aChannel, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref aControllerCommand;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ControllerEnum_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000DC5 RID: 3525 RVA: 0x0003E6F4 File Offset: 0x0003C8F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000DC6 RID: 3526 RVA: 0x0003E750 File Offset: 0x0003C950
			// Note: this type is marked as 'beforefieldinit'.
			static ControllerEventHandler()
			{
				Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiEvents>.NativeClassPtr, "ControllerEventHandler");
				MidiEvents.ControllerEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr, 100664686);
				MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ControllerEnum_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr, 100664687);
				MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ControllerEnum_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr, 100664688);
				MidiEvents.ControllerEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvents.ControllerEventHandler>.NativeClassPtr, 100664689);
			}

			// Token: 0x06000DC7 RID: 3527 RVA: 0x0000B9DD File Offset: 0x00009BDD
			public ControllerEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000DC8 RID: 3528 RVA: 0x0003E7C1 File Offset: 0x0003C9C1
			public static implicit operator MidiEvents.ControllerEventHandler(Action<ControllerEnum, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<MidiEvents.ControllerEventHandler>(A_0);
			}

			// Token: 0x06000DC9 RID: 3529 RVA: 0x0003E7C9 File Offset: 0x0003C9C9
			public static MidiEvents.ControllerEventHandler operator +(MidiEvents.ControllerEventHandler A_0, MidiEvents.ControllerEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<MidiEvents.ControllerEventHandler>();
			}

			// Token: 0x06000DCA RID: 3530 RVA: 0x0003E7D7 File Offset: 0x0003C9D7
			public static MidiEvents.ControllerEventHandler operator -(MidiEvents.ControllerEventHandler A_0, MidiEvents.ControllerEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<MidiEvents.ControllerEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000957 RID: 2391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000958 RID: 2392
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_ControllerEnum_Int32_Int32_0;

			// Token: 0x04000959 RID: 2393
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_ControllerEnum_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x0400095A RID: 2394
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
