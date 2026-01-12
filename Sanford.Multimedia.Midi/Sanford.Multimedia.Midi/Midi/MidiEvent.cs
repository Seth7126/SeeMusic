using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x0200001A RID: 26
	public class MidiEvent : Object
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00006FAC File Offset: 0x000051AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1173755, RefRangeEnd = 1173757, XrefRangeStart = 1173728, XrefRangeEnd = 1173755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiEvent(Object owner, int absoluteTicks, IMidiMessage message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteTicks;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr__ctor_Internal_Void_Object_Int32_IMidiMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x0000703C File Offset: 0x0000523C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAbsoluteTicks(int absoluteTicks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref absoluteTicks;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_SetAbsoluteTicks_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007090 File Offset: 0x00005290
		public unsafe int AbsoluteTicks
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_AbsoluteTicks_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000125 RID: 293 RVA: 0x000070E0 File Offset: 0x000052E0
		public unsafe IMidiMessage MidiMessage
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_MidiMessage_Public_get_IMidiMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMidiMessage>(intPtr3) : null;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00007138 File Offset: 0x00005338
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007190 File Offset: 0x00005390
		public unsafe MidiEvent Next
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_Next_Internal_get_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_set_Next_Internal_set_Void_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000071EC File Offset: 0x000053EC
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00007244 File Offset: 0x00005444
		public unsafe MidiEvent Previous
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_get_Previous_Internal_get_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiEvent.NativeMethodInfoPtr_set_Previous_Internal_set_Void_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000072A0 File Offset: 0x000054A0
		// Note: this type is marked as 'beforefieldinit'.
		static MidiEvent()
		{
			Il2CppClassPointerStore<MidiEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "MidiEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr);
			MidiEvent.NativeFieldInfoPtr_owner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "owner");
			MidiEvent.NativeFieldInfoPtr_absoluteTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "absoluteTicks");
			MidiEvent.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "message");
			MidiEvent.NativeFieldInfoPtr_next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "next");
			MidiEvent.NativeFieldInfoPtr_previous = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, "previous");
			MidiEvent.NativeMethodInfoPtr__ctor_Internal_Void_Object_Int32_IMidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663418);
			MidiEvent.NativeMethodInfoPtr_SetAbsoluteTicks_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663419);
			MidiEvent.NativeMethodInfoPtr_get_AbsoluteTicks_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663420);
			MidiEvent.NativeMethodInfoPtr_get_MidiMessage_Public_get_IMidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663421);
			MidiEvent.NativeMethodInfoPtr_get_Next_Internal_get_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663422);
			MidiEvent.NativeMethodInfoPtr_set_Next_Internal_set_Void_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663423);
			MidiEvent.NativeMethodInfoPtr_get_Previous_Internal_get_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663424);
			MidiEvent.NativeMethodInfoPtr_set_Previous_Internal_set_Void_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiEvent>.NativeClassPtr, 100663425);
		}

		// Token: 0x0600012B RID: 299 RVA: 0x000028DC File Offset: 0x00000ADC
		public MidiEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x0600012C RID: 300 RVA: 0x000073D4 File Offset: 0x000055D4
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007408 File Offset: 0x00005608
		public unsafe Object owner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_owner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_owner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600012E RID: 302 RVA: 0x00007430 File Offset: 0x00005630
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00007458 File Offset: 0x00005658
		public unsafe int absoluteTicks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_absoluteTicks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_absoluteTicks)) = value;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000130 RID: 304 RVA: 0x0000747C File Offset: 0x0000567C
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000074B0 File Offset: 0x000056B0
		public unsafe IMidiMessage message
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_message);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiMessage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_message), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000074D8 File Offset: 0x000056D8
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0000750C File Offset: 0x0000570C
		public unsafe MidiEvent next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00007534 File Offset: 0x00005734
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00007568 File Offset: 0x00005768
		public unsafe MidiEvent previous
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_previous);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiEvent.NativeFieldInfoPtr_previous), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeFieldInfoPtr_owner;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeFieldInfoPtr_absoluteTicks;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeFieldInfoPtr_message;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeFieldInfoPtr_next;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeFieldInfoPtr_previous;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Object_Int32_IMidiMessage_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_SetAbsoluteTicks_Internal_Void_Int32_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_get_AbsoluteTicks_Public_get_Int32_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_get_MidiMessage_Public_get_IMidiMessage_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_get_Next_Internal_get_MidiEvent_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_set_Next_Internal_set_Void_MidiEvent_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_get_Previous_Internal_get_MidiEvent_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_set_Previous_Internal_set_Void_MidiEvent_0;
	}
}
