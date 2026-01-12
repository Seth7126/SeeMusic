using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace ForieroEngine.MIDIUnified.Midi
{
	// Token: 0x02000108 RID: 264
	public class NoteOnEvent : NoteEvent
	{
		// Token: 0x06001193 RID: 4499 RVA: 0x0004FB4C File Offset: 0x0004DD4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955412, XrefRangeEnd = 955416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoteOnEvent(BinaryReader br)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(br);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x0004FBB0 File Offset: 0x0004DDB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955416, XrefRangeEnd = 955424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NoteOnEvent(long absoluteTime, int channel, int noteNumber, int velocity, int duration)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noteNumber;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref velocity;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x0004FC5C File Offset: 0x0004DE5C
		// (set) Token: 0x06001196 RID: 4502 RVA: 0x0004FCB4 File Offset: 0x0004DEB4
		public unsafe NoteEvent OffEvent
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr_get_OffEvent_Public_get_NoteEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NoteEvent>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 955450, RefRangeEnd = 955453, XrefRangeStart = 955424, XrefRangeEnd = 955450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr_set_OffEvent_Public_set_Void_NoteEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0004FD10 File Offset: 0x0004DF10
		// (set) Token: 0x06001198 RID: 4504 RVA: 0x0004FD6C File Offset: 0x0004DF6C
		public unsafe override int NoteNumber
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 75131, RefRangeEnd = 75134, XrefRangeStart = 75131, XrefRangeEnd = 75134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteOnEvent.NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteOnEvent.NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0004FDCC File Offset: 0x0004DFCC
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0004FE28 File Offset: 0x0004E028
		public unsafe override int Channel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteOnEvent.NativeMethodInfoPtr_get_Channel_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteOnEvent.NativeMethodInfoPtr_set_Channel_Public_Virtual_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x0004FE88 File Offset: 0x0004E088
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x0004FED8 File Offset: 0x0004E0D8
		public unsafe int NoteLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr_get_NoteLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NoteOnEvent.NativeMethodInfoPtr_set_NoteLength_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600119D RID: 4509 RVA: 0x0004FF2C File Offset: 0x0004E12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 955453, XrefRangeEnd = 955459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NoteOnEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600119E RID: 4510 RVA: 0x0004FF84 File Offset: 0x0004E184
		// Note: this type is marked as 'beforefieldinit'.
		static NoteOnEvent()
		{
			Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Midi", "NoteOnEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr);
			NoteOnEvent.NativeFieldInfoPtr_offEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, "offEvent");
			NoteOnEvent.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665156);
			NoteOnEvent.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665157);
			NoteOnEvent.NativeMethodInfoPtr_get_OffEvent_Public_get_NoteEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665158);
			NoteOnEvent.NativeMethodInfoPtr_set_OffEvent_Public_set_Void_NoteEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665159);
			NoteOnEvent.NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665160);
			NoteOnEvent.NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665161);
			NoteOnEvent.NativeMethodInfoPtr_get_Channel_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665162);
			NoteOnEvent.NativeMethodInfoPtr_set_Channel_Public_Virtual_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665163);
			NoteOnEvent.NativeMethodInfoPtr_get_NoteLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665164);
			NoteOnEvent.NativeMethodInfoPtr_set_NoteLength_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665165);
			NoteOnEvent.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NoteOnEvent>.NativeClassPtr, 100665166);
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x000500A4 File Offset: 0x0004E2A4
		public NoteOnEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x000500B0 File Offset: 0x0004E2B0
		// (set) Token: 0x060011A1 RID: 4513 RVA: 0x000500E4 File Offset: 0x0004E2E4
		public unsafe NoteEvent offEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOnEvent.NativeFieldInfoPtr_offEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NoteEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NoteOnEvent.NativeFieldInfoPtr_offEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000E15 RID: 3605
		private static readonly IntPtr NativeFieldInfoPtr_offEvent;

		// Token: 0x04000E16 RID: 3606
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000E17 RID: 3607
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000E18 RID: 3608
		private static readonly IntPtr NativeMethodInfoPtr_get_OffEvent_Public_get_NoteEvent_0;

		// Token: 0x04000E19 RID: 3609
		private static readonly IntPtr NativeMethodInfoPtr_set_OffEvent_Public_set_Void_NoteEvent_0;

		// Token: 0x04000E1A RID: 3610
		private static readonly IntPtr NativeMethodInfoPtr_get_NoteNumber_Public_Virtual_get_Int32_0;

		// Token: 0x04000E1B RID: 3611
		private static readonly IntPtr NativeMethodInfoPtr_set_NoteNumber_Public_Virtual_set_Void_Int32_0;

		// Token: 0x04000E1C RID: 3612
		private static readonly IntPtr NativeMethodInfoPtr_get_Channel_Public_Virtual_get_Int32_0;

		// Token: 0x04000E1D RID: 3613
		private static readonly IntPtr NativeMethodInfoPtr_set_Channel_Public_Virtual_set_Void_Int32_0;

		// Token: 0x04000E1E RID: 3614
		private static readonly IntPtr NativeMethodInfoPtr_get_NoteLength_Public_get_Int32_0;

		// Token: 0x04000E1F RID: 3615
		private static readonly IntPtr NativeMethodInfoPtr_set_NoteLength_Public_set_Void_Int32_0;

		// Token: 0x04000E20 RID: 3616
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
