using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Sanford.Multimedia.Midi
{
	// Token: 0x0200001D RID: 29
	public class RecordingSession : Object
	{
		// Token: 0x0600015B RID: 347 RVA: 0x00007F58 File Offset: 0x00006158
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1173810, RefRangeEnd = 1173812, XrefRangeStart = 1173795, XrefRangeEnd = 1173810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RecordingSession(IClock clock)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clock);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.NativeMethodInfoPtr__ctor_Public_Void_IClock_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00007FBC File Offset: 0x000061BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173839, RefRangeEnd = 1173840, XrefRangeStart = 1173812, XrefRangeEnd = 1173839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Build()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.NativeMethodInfoPtr_Build_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00008000 File Offset: 0x00006200
		public unsafe Track Result
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.NativeMethodInfoPtr_get_Result_Public_get_Track_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Track>(intPtr3) : null;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00008058 File Offset: 0x00006258
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1173848, RefRangeEnd = 1173849, XrefRangeStart = 1173840, XrefRangeEnd = 1173848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Record(ChannelMessage message)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.NativeMethodInfoPtr_Record_Public_Void_ChannelMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000080B4 File Offset: 0x000062B4
		// Note: this type is marked as 'beforefieldinit'.
		static RecordingSession()
		{
			Il2CppClassPointerStore<RecordingSession>.NativeClassPtr = IL2CPP.GetIl2CppClass("Sanford.Multimedia.Midi.dll", "Sanford.Multimedia.Midi", "RecordingSession");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr);
			RecordingSession.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, "clock");
			RecordingSession.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, "buffer");
			RecordingSession.NativeFieldInfoPtr_result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, "result");
			RecordingSession.NativeMethodInfoPtr__ctor_Public_Void_IClock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, 100663439);
			RecordingSession.NativeMethodInfoPtr_Build_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, 100663440);
			RecordingSession.NativeMethodInfoPtr_get_Result_Public_get_Track_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, 100663441);
			RecordingSession.NativeMethodInfoPtr_Record_Public_Void_ChannelMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, 100663442);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000028DC File Offset: 0x00000ADC
		public RecordingSession(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00008170 File Offset: 0x00006370
		// (set) Token: 0x06000162 RID: 354 RVA: 0x000081A4 File Offset: 0x000063A4
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000163 RID: 355 RVA: 0x000081CC File Offset: 0x000063CC
		// (set) Token: 0x06000164 RID: 356 RVA: 0x00008200 File Offset: 0x00006400
		public unsafe List<RecordingSession.TimestampedMessage> buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RecordingSession.TimestampedMessage>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00008228 File Offset: 0x00006428
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000825C File Offset: 0x0000645C
		public unsafe Track result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_result);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Track>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.NativeFieldInfoPtr_result), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeFieldInfoPtr_result;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IClock_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_Build_Public_Void_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_get_Result_Public_get_Track_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_Record_Public_Void_ChannelMessage_0;

		// Token: 0x0200001E RID: 30
		public sealed class TimestampedMessage : ValueType
		{
			// Token: 0x06000167 RID: 359 RVA: 0x00008284 File Offset: 0x00006484
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 496178, RefRangeEnd = 496191, XrefRangeStart = 496178, XrefRangeEnd = 496191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimestampedMessage(int ticks, IMidiMessage message)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref ticks;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.TimestampedMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_IMidiMessage_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000168 RID: 360 RVA: 0x00008300 File Offset: 0x00006500
			// Note: this type is marked as 'beforefieldinit'.
			static TimestampedMessage()
			{
				Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, "TimestampedMessage");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr);
				RecordingSession.TimestampedMessage.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr, "ticks");
				RecordingSession.TimestampedMessage.NativeFieldInfoPtr_message = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr, "message");
				RecordingSession.TimestampedMessage.NativeMethodInfoPtr__ctor_Public_Void_Int32_IMidiMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr, 100663443);
			}

			// Token: 0x06000169 RID: 361 RVA: 0x00008367 File Offset: 0x00006567
			public TimestampedMessage(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600016A RID: 362 RVA: 0x00008370 File Offset: 0x00006570
			public TimestampedMessage()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecordingSession.TimestampedMessage>.NativeClassPtr))
			{
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x0600016B RID: 363 RVA: 0x00008384 File Offset: 0x00006584
			// (set) Token: 0x0600016C RID: 364 RVA: 0x000083AC File Offset: 0x000065AC
			public unsafe int ticks
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.TimestampedMessage.NativeFieldInfoPtr_ticks);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.TimestampedMessage.NativeFieldInfoPtr_ticks)) = value;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x0600016D RID: 365 RVA: 0x000083D0 File Offset: 0x000065D0
			// (set) Token: 0x0600016E RID: 366 RVA: 0x00008404 File Offset: 0x00006604
			public unsafe IMidiMessage message
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.TimestampedMessage.NativeFieldInfoPtr_message);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMidiMessage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RecordingSession.TimestampedMessage.NativeFieldInfoPtr_message), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000106 RID: 262
			private static readonly IntPtr NativeFieldInfoPtr_ticks;

			// Token: 0x04000107 RID: 263
			private static readonly IntPtr NativeFieldInfoPtr_message;

			// Token: 0x04000108 RID: 264
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_IMidiMessage_0;
		}

		// Token: 0x0200001F RID: 31
		public class TimestampComparer : Object
		{
			// Token: 0x0600016F RID: 367 RVA: 0x0000842C File Offset: 0x0000662C
			[CallerCount(0)]
			public unsafe virtual int Compare(RecordingSession.TimestampedMessage x, RecordingSession.TimestampedMessage y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(y));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.TimestampComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_TimestampedMessage_TimestampedMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000170 RID: 368 RVA: 0x000084B8 File Offset: 0x000066B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimestampComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RecordingSession.TimestampComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RecordingSession.TimestampComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000171 RID: 369 RVA: 0x00008504 File Offset: 0x00006704
			// Note: this type is marked as 'beforefieldinit'.
			static TimestampComparer()
			{
				Il2CppClassPointerStore<RecordingSession.TimestampComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RecordingSession>.NativeClassPtr, "TimestampComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RecordingSession.TimestampComparer>.NativeClassPtr);
				RecordingSession.TimestampComparer.NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_TimestampedMessage_TimestampedMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession.TimestampComparer>.NativeClassPtr, 100663444);
				RecordingSession.TimestampComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RecordingSession.TimestampComparer>.NativeClassPtr, 100663445);
			}

			// Token: 0x06000172 RID: 370 RVA: 0x000028DC File Offset: 0x00000ADC
			public TimestampComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000109 RID: 265
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_Final_New_Int32_TimestampedMessage_TimestampedMessage_0;

			// Token: 0x0400010A RID: 266
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
