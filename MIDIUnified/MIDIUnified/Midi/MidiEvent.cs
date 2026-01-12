using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000103 RID: 259
	public class MidiEvent : Object
	{
		// Token: 0x06001126 RID: 4390 RVA: 0x0004D874 File Offset: 0x0004BA74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 954945, RefRangeEnd = 954946, XrefRangeStart = 954894, XrefRangeEnd = 954945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiEvent FromRawMessage(int rawMessage)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rawMessage;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_FromRawMessage_Public_Static_MidiEvent_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0004D8D0 File Offset: 0x0004BAD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 955016, RefRangeEnd = 955017, XrefRangeStart = 954946, XrefRangeEnd = 955016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MidiEvent ReadNextEvent(BinaryReader br, MidiEvent previous)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previous);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_ReadNextEvent_Public_Static_MidiEvent_BinaryReader_MidiEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0004D948 File Offset: 0x0004BB48
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 173254, RefRangeEnd = 173258, XrefRangeStart = 173254, XrefRangeEnd = 173258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetAsShortMessage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0004D9A4 File Offset: 0x0004BBA4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0004D9F0 File Offset: 0x0004BBF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 955018, RefRangeEnd = 955020, XrefRangeStart = 955017, XrefRangeEnd = 955018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEvent(long absoluteTime, int channel, MidiCommandCode commandCode)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref commandCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0004DA74 File Offset: 0x0004BC74
		// (set) Token: 0x0600112C RID: 4396 RVA: 0x0004DAD0 File Offset: 0x0004BCD0
		public unsafe virtual int Channel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvent.NativeMethodInfoPtr_get_Channel_Public_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvent.NativeMethodInfoPtr_set_Channel_Public_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0004DB30 File Offset: 0x0004BD30
		public unsafe int DeltaTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_DeltaTime_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x0004DB80 File Offset: 0x0004BD80
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0004DBD0 File Offset: 0x0004BDD0
		public unsafe long AbsoluteTime
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_AbsoluteTime_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 172953, RefRangeEnd = 172954, XrefRangeStart = 172953, XrefRangeEnd = 172954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_set_AbsoluteTime_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x0004DC24 File Offset: 0x0004BE24
		public unsafe MidiCommandCode CommandCode
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_CommandCode_Public_get_MidiCommandCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0004DC74 File Offset: 0x0004BE74
		public unsafe int Data1
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 955020, RefRangeEnd = 955022, XrefRangeStart = 955020, XrefRangeEnd = 955020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_Data1_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0004DCC4 File Offset: 0x0004BEC4
		public unsafe int Data2
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 955022, RefRangeEnd = 955027, XrefRangeStart = 955022, XrefRangeEnd = 955022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_Data2_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0004DD14 File Offset: 0x0004BF14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955027, XrefRangeEnd = 955028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNoteOff(MidiEvent midiEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_IsNoteOff_Public_Static_Boolean_MidiEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0004DD6C File Offset: 0x0004BF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955028, XrefRangeEnd = 955030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNoteOn(MidiEvent midiEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_IsNoteOn_Public_Static_Boolean_MidiEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0004DDC4 File Offset: 0x0004BFC4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 955032, RefRangeEnd = 955035, XrefRangeStart = 955030, XrefRangeEnd = 955032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEndTrack(MidiEvent midiEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_IsEndTrack_Public_Static_Boolean_MidiEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0004DE1C File Offset: 0x0004C01C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 955048, RefRangeEnd = 955052, XrefRangeStart = 955035, XrefRangeEnd = 955048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0004DE74 File Offset: 0x0004C074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955052, XrefRangeEnd = 955053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ReadVarInt(BinaryReader br)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_ReadVarInt_Public_Static_Int32_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0004DECC File Offset: 0x0004C0CC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 955057, RefRangeEnd = 955066, XrefRangeStart = 955053, XrefRangeEnd = 955057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteVarInt(BinaryWriter writer, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_WriteVarInt_Public_Static_Void_BinaryWriter_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0004DF2C File Offset: 0x0004C12C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 955075, RefRangeEnd = 955089, XrefRangeStart = 955066, XrefRangeEnd = 955075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Export(ref long absoluteTime, BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiEvent.NativeMethodInfoPtr_Export_Public_Virtual_New_Void_byref_Int64_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0004DFA4 File Offset: 0x0004C1A4
		// Note: this type is marked as 'beforefieldinit'.
		static MidiEvent()
		{
			Il2CppClassPointerStore<MidiEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "MidiEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr);
			MidiEvent.NativeFieldInfoPtr_commandCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "commandCode");
			MidiEvent.NativeFieldInfoPtr_channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "channel");
			MidiEvent.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "deltaTime");
			MidiEvent.NativeFieldInfoPtr_absoluteTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "absoluteTime");
			MidiEvent.NativeFieldInfoPtr_eventTimeInSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "eventTimeInSec");
			MidiEvent.NativeFieldInfoPtr_offTimeInSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "offTimeInSec");
			MidiEvent.NativeFieldInfoPtr_durationInSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "durationInSec");
			MidiEvent.NativeFieldInfoPtr_sustainOffTimeInSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "sustainOffTimeInSec");
			MidiEvent.NativeFieldInfoPtr_sustainDurationInSec = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "sustainDurationInSec");
			MidiEvent.NativeFieldInfoPtr_IsOnscreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "IsOnscreen");
			MidiEvent.NativeFieldInfoPtr_HasBeenDrawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "HasBeenDrawn");
			MidiEvent.NativeFieldInfoPtr_RandomValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "RandomValue");
			MidiEvent.NativeMethodInfoPtr_FromRawMessage_Public_Static_MidiEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665096);
			MidiEvent.NativeMethodInfoPtr_ReadNextEvent_Public_Static_MidiEvent_BinaryReader_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665097);
			MidiEvent.NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665098);
			MidiEvent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665099);
			MidiEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665100);
			MidiEvent.NativeMethodInfoPtr_get_Channel_Public_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665101);
			MidiEvent.NativeMethodInfoPtr_set_Channel_Public_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665102);
			MidiEvent.NativeMethodInfoPtr_get_DeltaTime_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665103);
			MidiEvent.NativeMethodInfoPtr_get_AbsoluteTime_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665104);
			MidiEvent.NativeMethodInfoPtr_set_AbsoluteTime_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665105);
			MidiEvent.NativeMethodInfoPtr_get_CommandCode_Public_get_MidiCommandCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665106);
			MidiEvent.NativeMethodInfoPtr_get_Data1_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665107);
			MidiEvent.NativeMethodInfoPtr_get_Data2_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665108);
			MidiEvent.NativeMethodInfoPtr_IsNoteOff_Public_Static_Boolean_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665109);
			MidiEvent.NativeMethodInfoPtr_IsNoteOn_Public_Static_Boolean_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665110);
			MidiEvent.NativeMethodInfoPtr_IsEndTrack_Public_Static_Boolean_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665111);
			MidiEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665112);
			MidiEvent.NativeMethodInfoPtr_ReadVarInt_Public_Static_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665113);
			MidiEvent.NativeMethodInfoPtr_WriteVarInt_Public_Static_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665114);
			MidiEvent.NativeMethodInfoPtr_Export_Public_Virtual_New_Void_byref_Int64_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100665115);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x0004E254 File Offset: 0x0004C454
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x0004E27C File Offset: 0x0004C47C
		public unsafe MidiCommandCode commandCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_commandCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_commandCode)) = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0004E2A0 File Offset: 0x0004C4A0
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x0004E2C8 File Offset: 0x0004C4C8
		public unsafe int channel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_channel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_channel)) = value;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x0004E2EC File Offset: 0x0004C4EC
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x0004E314 File Offset: 0x0004C514
		public unsafe int deltaTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_deltaTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_deltaTime)) = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0004E338 File Offset: 0x0004C538
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x0004E360 File Offset: 0x0004C560
		public unsafe long absoluteTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_absoluteTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_absoluteTime)) = value;
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0004E384 File Offset: 0x0004C584
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x0004E3AC File Offset: 0x0004C5AC
		public unsafe float eventTimeInSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_eventTimeInSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_eventTimeInSec)) = value;
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0004E3D0 File Offset: 0x0004C5D0
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x0004E3F8 File Offset: 0x0004C5F8
		public unsafe float offTimeInSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_offTimeInSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_offTimeInSec)) = value;
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0004E41C File Offset: 0x0004C61C
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x0004E444 File Offset: 0x0004C644
		public unsafe float durationInSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_durationInSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_durationInSec)) = value;
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0004E468 File Offset: 0x0004C668
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x0004E490 File Offset: 0x0004C690
		public unsafe float sustainOffTimeInSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_sustainOffTimeInSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_sustainOffTimeInSec)) = value;
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0004E4B4 File Offset: 0x0004C6B4
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x0004E4DC File Offset: 0x0004C6DC
		public unsafe float sustainDurationInSec
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_sustainDurationInSec);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_sustainDurationInSec)) = value;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x0600114E RID: 4430 RVA: 0x0004E500 File Offset: 0x0004C700
		// (set) Token: 0x0600114F RID: 4431 RVA: 0x0004E528 File Offset: 0x0004C728
		public unsafe bool IsOnscreen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_IsOnscreen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_IsOnscreen)) = value;
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0004E54C File Offset: 0x0004C74C
		// (set) Token: 0x06001151 RID: 4433 RVA: 0x0004E574 File Offset: 0x0004C774
		public unsafe bool HasBeenDrawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_HasBeenDrawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_HasBeenDrawn)) = value;
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001152 RID: 4434 RVA: 0x0004E598 File Offset: 0x0004C798
		// (set) Token: 0x06001153 RID: 4435 RVA: 0x0004E5C0 File Offset: 0x0004C7C0
		public unsafe float RandomValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_RandomValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_RandomValue)) = value;
			}
		}

		// Token: 0x04000DC6 RID: 3526
		private static readonly IntPtr NativeFieldInfoPtr_commandCode;

		// Token: 0x04000DC7 RID: 3527
		private static readonly IntPtr NativeFieldInfoPtr_channel;

		// Token: 0x04000DC8 RID: 3528
		private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

		// Token: 0x04000DC9 RID: 3529
		private static readonly IntPtr NativeFieldInfoPtr_absoluteTime;

		// Token: 0x04000DCA RID: 3530
		private static readonly IntPtr NativeFieldInfoPtr_eventTimeInSec;

		// Token: 0x04000DCB RID: 3531
		private static readonly IntPtr NativeFieldInfoPtr_offTimeInSec;

		// Token: 0x04000DCC RID: 3532
		private static readonly IntPtr NativeFieldInfoPtr_durationInSec;

		// Token: 0x04000DCD RID: 3533
		private static readonly IntPtr NativeFieldInfoPtr_sustainOffTimeInSec;

		// Token: 0x04000DCE RID: 3534
		private static readonly IntPtr NativeFieldInfoPtr_sustainDurationInSec;

		// Token: 0x04000DCF RID: 3535
		private static readonly IntPtr NativeFieldInfoPtr_IsOnscreen;

		// Token: 0x04000DD0 RID: 3536
		private static readonly IntPtr NativeFieldInfoPtr_HasBeenDrawn;

		// Token: 0x04000DD1 RID: 3537
		private static readonly IntPtr NativeFieldInfoPtr_RandomValue;

		// Token: 0x04000DD2 RID: 3538
		private static readonly IntPtr NativeMethodInfoPtr_FromRawMessage_Public_Static_MidiEvent_Int32_0;

		// Token: 0x04000DD3 RID: 3539
		private static readonly IntPtr NativeMethodInfoPtr_ReadNextEvent_Public_Static_MidiEvent_BinaryReader_MidiEvent_0;

		// Token: 0x04000DD4 RID: 3540
		private static readonly IntPtr NativeMethodInfoPtr_GetAsShortMessage_Public_Virtual_New_Int32_0;

		// Token: 0x04000DD5 RID: 3541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04000DD6 RID: 3542
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_MidiCommandCode_0;

		// Token: 0x04000DD7 RID: 3543
		private static readonly IntPtr NativeMethodInfoPtr_get_Channel_Public_Virtual_New_get_Int32_0;

		// Token: 0x04000DD8 RID: 3544
		private static readonly IntPtr NativeMethodInfoPtr_set_Channel_Public_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000DD9 RID: 3545
		private static readonly IntPtr NativeMethodInfoPtr_get_DeltaTime_Public_get_Int32_0;

		// Token: 0x04000DDA RID: 3546
		private static readonly IntPtr NativeMethodInfoPtr_get_AbsoluteTime_Public_get_Int64_0;

		// Token: 0x04000DDB RID: 3547
		private static readonly IntPtr NativeMethodInfoPtr_set_AbsoluteTime_Public_set_Void_Int64_0;

		// Token: 0x04000DDC RID: 3548
		private static readonly IntPtr NativeMethodInfoPtr_get_CommandCode_Public_get_MidiCommandCode_0;

		// Token: 0x04000DDD RID: 3549
		private static readonly IntPtr NativeMethodInfoPtr_get_Data1_Public_get_Int32_0;

		// Token: 0x04000DDE RID: 3550
		private static readonly IntPtr NativeMethodInfoPtr_get_Data2_Public_get_Int32_0;

		// Token: 0x04000DDF RID: 3551
		private static readonly IntPtr NativeMethodInfoPtr_IsNoteOff_Public_Static_Boolean_MidiEvent_0;

		// Token: 0x04000DE0 RID: 3552
		private static readonly IntPtr NativeMethodInfoPtr_IsNoteOn_Public_Static_Boolean_MidiEvent_0;

		// Token: 0x04000DE1 RID: 3553
		private static readonly IntPtr NativeMethodInfoPtr_IsEndTrack_Public_Static_Boolean_MidiEvent_0;

		// Token: 0x04000DE2 RID: 3554
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000DE3 RID: 3555
		private static readonly IntPtr NativeMethodInfoPtr_ReadVarInt_Public_Static_Int32_BinaryReader_0;

		// Token: 0x04000DE4 RID: 3556
		private static readonly IntPtr NativeMethodInfoPtr_WriteVarInt_Public_Static_Void_BinaryWriter_Int32_0;

		// Token: 0x04000DE5 RID: 3557
		private static readonly IntPtr NativeMethodInfoPtr_Export_Public_Virtual_New_Void_byref_Int64_BinaryWriter_0;
	}
}
