using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics.Tracing
{
	// Token: 0x020006B3 RID: 1715
	public sealed class EventAttribute : Attribute
	{
		// Token: 0x06005334 RID: 21300 RVA: 0x001C0F70 File Offset: 0x001BF170
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventAttribute(int eventId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref eventId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170014DD RID: 5341
		// (set) Token: 0x06005335 RID: 21301 RVA: 0x001C0FD0 File Offset: 0x001BF1D0
		public unsafe int EventId
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_EventId_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014DE RID: 5342
		// (set) Token: 0x06005336 RID: 21302 RVA: 0x001C1024 File Offset: 0x001BF224
		public unsafe EventLevel Level
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_Level_Public_set_Void_EventLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014DF RID: 5343
		// (set) Token: 0x06005337 RID: 21303 RVA: 0x001C1078 File Offset: 0x001BF278
		public unsafe EventKeywords Keywords
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_Keywords_Public_set_Void_EventKeywords_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014E0 RID: 5344
		// (set) Token: 0x06005338 RID: 21304 RVA: 0x001C10CC File Offset: 0x001BF2CC
		public unsafe EventOpcode Opcode
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_Opcode_Public_set_Void_EventOpcode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014E1 RID: 5345
		// (set) Token: 0x06005339 RID: 21305 RVA: 0x001C1120 File Offset: 0x001BF320
		public unsafe string Message
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_Message_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170014E2 RID: 5346
		// (set) Token: 0x0600533A RID: 21306 RVA: 0x001C117C File Offset: 0x001BF37C
		public unsafe EventTask Task
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498370, RefRangeEnd = 498371, XrefRangeStart = 498370, XrefRangeEnd = 498371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventAttribute.NativeMethodInfoPtr_set_Task_Public_set_Void_EventTask_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600533B RID: 21307 RVA: 0x001C11D0 File Offset: 0x001BF3D0
		// Note: this type is marked as 'beforefieldinit'.
		static EventAttribute()
		{
			Il2CppClassPointerStore<EventAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Diagnostics.Tracing", "EventAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr);
			EventAttribute.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<EventId>k__BackingField");
			EventAttribute.NativeFieldInfoPtr_field_Private_EventLevel_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<Level>k__BackingField");
			EventAttribute.NativeFieldInfoPtr_field_Private_EventKeywords_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<Keywords>k__BackingField");
			EventAttribute.NativeFieldInfoPtr_field_Private_EventOpcode_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<Opcode>k__BackingField");
			EventAttribute.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<Message>k__BackingField");
			EventAttribute.NativeFieldInfoPtr_field_Private_EventTask_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, "<Task>k__BackingField");
			EventAttribute.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674350);
			EventAttribute.NativeMethodInfoPtr_set_EventId_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674351);
			EventAttribute.NativeMethodInfoPtr_set_Level_Public_set_Void_EventLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674352);
			EventAttribute.NativeMethodInfoPtr_set_Keywords_Public_set_Void_EventKeywords_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674353);
			EventAttribute.NativeMethodInfoPtr_set_Opcode_Public_set_Void_EventOpcode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674354);
			EventAttribute.NativeMethodInfoPtr_set_Message_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674355);
			EventAttribute.NativeMethodInfoPtr_set_Task_Public_set_Void_EventTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventAttribute>.NativeClassPtr, 100674356);
		}

		// Token: 0x0600533C RID: 21308 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public EventAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170014D7 RID: 5335
		// (get) Token: 0x0600533D RID: 21309 RVA: 0x001C1304 File Offset: 0x001BF504
		// (set) Token: 0x0600533E RID: 21310 RVA: 0x001C132C File Offset: 0x001BF52C
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170014D8 RID: 5336
		// (get) Token: 0x0600533F RID: 21311 RVA: 0x001C1350 File Offset: 0x001BF550
		// (set) Token: 0x06005340 RID: 21312 RVA: 0x001C1378 File Offset: 0x001BF578
		public unsafe EventLevel field_Private_EventLevel_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventLevel_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventLevel_0)) = value;
			}
		}

		// Token: 0x170014D9 RID: 5337
		// (get) Token: 0x06005341 RID: 21313 RVA: 0x001C139C File Offset: 0x001BF59C
		// (set) Token: 0x06005342 RID: 21314 RVA: 0x001C13C4 File Offset: 0x001BF5C4
		public unsafe EventKeywords field_Private_EventKeywords_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventKeywords_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventKeywords_0)) = value;
			}
		}

		// Token: 0x170014DA RID: 5338
		// (get) Token: 0x06005343 RID: 21315 RVA: 0x001C13E8 File Offset: 0x001BF5E8
		// (set) Token: 0x06005344 RID: 21316 RVA: 0x001C1410 File Offset: 0x001BF610
		public unsafe EventOpcode field_Private_EventOpcode_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventOpcode_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventOpcode_0)) = value;
			}
		}

		// Token: 0x170014DB RID: 5339
		// (get) Token: 0x06005345 RID: 21317 RVA: 0x001C1434 File Offset: 0x001BF634
		// (set) Token: 0x06005346 RID: 21318 RVA: 0x001C145D File Offset: 0x001BF65D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170014DC RID: 5340
		// (get) Token: 0x06005347 RID: 21319 RVA: 0x001C1484 File Offset: 0x001BF684
		// (set) Token: 0x06005348 RID: 21320 RVA: 0x001C14AC File Offset: 0x001BF6AC
		public unsafe EventTask field_Private_EventTask_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventTask_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventAttribute.NativeFieldInfoPtr_field_Private_EventTask_0)) = value;
			}
		}

		// Token: 0x04004673 RID: 18035
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04004674 RID: 18036
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventLevel_0;

		// Token: 0x04004675 RID: 18037
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventKeywords_0;

		// Token: 0x04004676 RID: 18038
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventOpcode_0;

		// Token: 0x04004677 RID: 18039
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04004678 RID: 18040
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_EventTask_0;

		// Token: 0x04004679 RID: 18041
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x0400467A RID: 18042
		private static readonly IntPtr NativeMethodInfoPtr_set_EventId_Private_set_Void_Int32_0;

		// Token: 0x0400467B RID: 18043
		private static readonly IntPtr NativeMethodInfoPtr_set_Level_Public_set_Void_EventLevel_0;

		// Token: 0x0400467C RID: 18044
		private static readonly IntPtr NativeMethodInfoPtr_set_Keywords_Public_set_Void_EventKeywords_0;

		// Token: 0x0400467D RID: 18045
		private static readonly IntPtr NativeMethodInfoPtr_set_Opcode_Public_set_Void_EventOpcode_0;

		// Token: 0x0400467E RID: 18046
		private static readonly IntPtr NativeMethodInfoPtr_set_Message_Public_set_Void_String_0;

		// Token: 0x0400467F RID: 18047
		private static readonly IntPtr NativeMethodInfoPtr_set_Task_Public_set_Void_EventTask_0;
	}
}
