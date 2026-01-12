using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000377 RID: 887
	public class EventInstance : Object
	{
		// Token: 0x060032CF RID: 13007 RVA: 0x00102568 File Offset: 0x00100768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619786, XrefRangeEnd = 619789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventInstance(long instanceId, int categoryId)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventInstance>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref categoryId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060032D0 RID: 13008 RVA: 0x001025D8 File Offset: 0x001007D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619789, XrefRangeEnd = 619792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventInstance(long instanceId, int categoryId, EventLogEntryType entryType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventInstance>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instanceId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref categoryId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref entryType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EventLogEntryType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F94 RID: 3988
		// (get) Token: 0x060032D1 RID: 13009 RVA: 0x0010265C File Offset: 0x0010085C
		// (set) Token: 0x060032D2 RID: 13010 RVA: 0x001026AC File Offset: 0x001008AC
		public unsafe int CategoryId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619792, XrefRangeEnd = 619795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_get_CategoryId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619795, XrefRangeEnd = 619798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_set_CategoryId_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F95 RID: 3989
		// (get) Token: 0x060032D3 RID: 13011 RVA: 0x00102700 File Offset: 0x00100900
		// (set) Token: 0x060032D4 RID: 13012 RVA: 0x00102750 File Offset: 0x00100950
		public unsafe EventLogEntryType EntryType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619798, XrefRangeEnd = 619801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_get_EntryType_Public_get_EventLogEntryType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619801, XrefRangeEnd = 619804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_set_EntryType_Public_set_Void_EventLogEntryType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F96 RID: 3990
		// (get) Token: 0x060032D5 RID: 13013 RVA: 0x001027A4 File Offset: 0x001009A4
		// (set) Token: 0x060032D6 RID: 13014 RVA: 0x001027F4 File Offset: 0x001009F4
		public unsafe long InstanceId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619804, XrefRangeEnd = 619807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_get_InstanceId_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619807, XrefRangeEnd = 619810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventInstance.NativeMethodInfoPtr_set_InstanceId_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060032D7 RID: 13015 RVA: 0x00102848 File Offset: 0x00100A48
		// Note: this type is marked as 'beforefieldinit'.
		static EventInstance()
		{
			Il2CppClassPointerStore<EventInstance>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventInstance");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventInstance>.NativeClassPtr);
			EventInstance.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669555);
			EventInstance.NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EventLogEntryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669556);
			EventInstance.NativeMethodInfoPtr_get_CategoryId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669557);
			EventInstance.NativeMethodInfoPtr_set_CategoryId_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669558);
			EventInstance.NativeMethodInfoPtr_get_EntryType_Public_get_EventLogEntryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669559);
			EventInstance.NativeMethodInfoPtr_set_EntryType_Public_set_Void_EventLogEntryType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669560);
			EventInstance.NativeMethodInfoPtr_get_InstanceId_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669561);
			EventInstance.NativeMethodInfoPtr_set_InstanceId_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventInstance>.NativeClassPtr, 100669562);
		}

		// Token: 0x060032D8 RID: 13016 RVA: 0x0000257C File Offset: 0x0000077C
		public EventInstance(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002775 RID: 10101
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_0;

		// Token: 0x04002776 RID: 10102
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_Int32_EventLogEntryType_0;

		// Token: 0x04002777 RID: 10103
		private static readonly IntPtr NativeMethodInfoPtr_get_CategoryId_Public_get_Int32_0;

		// Token: 0x04002778 RID: 10104
		private static readonly IntPtr NativeMethodInfoPtr_set_CategoryId_Public_set_Void_Int32_0;

		// Token: 0x04002779 RID: 10105
		private static readonly IntPtr NativeMethodInfoPtr_get_EntryType_Public_get_EventLogEntryType_0;

		// Token: 0x0400277A RID: 10106
		private static readonly IntPtr NativeMethodInfoPtr_set_EntryType_Public_set_Void_EventLogEntryType_0;

		// Token: 0x0400277B RID: 10107
		private static readonly IntPtr NativeMethodInfoPtr_get_InstanceId_Public_get_Int64_0;

		// Token: 0x0400277C RID: 10108
		private static readonly IntPtr NativeMethodInfoPtr_set_InstanceId_Public_set_Void_Int64_0;
	}
}
