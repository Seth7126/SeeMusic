using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Diagnostics
{
	// Token: 0x02000392 RID: 914
	[Serializable]
	public class EventLogPermissionEntryCollection : CollectionBase
	{
		// Token: 0x0600334C RID: 13132 RVA: 0x00104848 File Offset: 0x00102A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620000, XrefRangeEnd = 620003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EventLogPermissionEntryCollection()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000FAF RID: 4015
		public unsafe EventLogPermissionEntry this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620003, XrefRangeEnd = 620006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_get_Item_Public_get_EventLogPermissionEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventLogPermissionEntry>(intPtr3) : null;
				}
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620006, XrefRangeEnd = 620009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x00104968 File Offset: 0x00102B68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620009, XrefRangeEnd = 620012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Add(EventLogPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_Add_Public_Int32_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003350 RID: 13136 RVA: 0x001049D0 File Offset: 0x00102BD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620012, XrefRangeEnd = 620015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(EventLogPermissionEntryCollection value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_EventLogPermissionEntryCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003351 RID: 13137 RVA: 0x00104A2C File Offset: 0x00102C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620015, XrefRangeEnd = 620018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddRange(Il2CppReferenceArray<EventLogPermissionEntry> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003352 RID: 13138 RVA: 0x00104A88 File Offset: 0x00102C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620018, XrefRangeEnd = 620021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Contains(EventLogPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_Contains_Public_Boolean_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x00104AF0 File Offset: 0x00102CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620021, XrefRangeEnd = 620024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppReferenceArray<EventLogPermissionEntry> array, int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(array);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003354 RID: 13140 RVA: 0x00104B5C File Offset: 0x00102D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620024, XrefRangeEnd = 620027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(EventLogPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003355 RID: 13141 RVA: 0x00104BC4 File Offset: 0x00102DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620027, XrefRangeEnd = 620030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, EventLogPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003356 RID: 13142 RVA: 0x00104C30 File Offset: 0x00102E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 620030, XrefRangeEnd = 620033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Remove(EventLogPermissionEntry value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventLogPermissionEntryCollection.NativeMethodInfoPtr_Remove_Public_Void_EventLogPermissionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003357 RID: 13143 RVA: 0x00104C8C File Offset: 0x00102E8C
		// Note: this type is marked as 'beforefieldinit'.
		static EventLogPermissionEntryCollection()
		{
			Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Diagnostics", "EventLogPermissionEntryCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669624);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_get_Item_Public_get_EventLogPermissionEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669625);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669626);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_Add_Public_Int32_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669627);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_EventLogPermissionEntryCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669628);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669629);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_Contains_Public_Boolean_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669630);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669631);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_IndexOf_Public_Int32_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669632);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_Insert_Public_Void_Int32_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669633);
			EventLogPermissionEntryCollection.NativeMethodInfoPtr_Remove_Public_Void_EventLogPermissionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventLogPermissionEntryCollection>.NativeClassPtr, 100669634);
		}

		// Token: 0x06003358 RID: 13144 RVA: 0x000657EC File Offset: 0x000639EC
		public EventLogPermissionEntryCollection(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040027C3 RID: 10179
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x040027C4 RID: 10180
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_EventLogPermissionEntry_Int32_0;

		// Token: 0x040027C5 RID: 10181
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Public_set_Void_Int32_EventLogPermissionEntry_0;

		// Token: 0x040027C6 RID: 10182
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Int32_EventLogPermissionEntry_0;

		// Token: 0x040027C7 RID: 10183
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_EventLogPermissionEntryCollection_0;

		// Token: 0x040027C8 RID: 10184
		private static readonly IntPtr NativeMethodInfoPtr_AddRange_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_0;

		// Token: 0x040027C9 RID: 10185
		private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_EventLogPermissionEntry_0;

		// Token: 0x040027CA RID: 10186
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppReferenceArray_1_EventLogPermissionEntry_Int32_0;

		// Token: 0x040027CB RID: 10187
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Int32_EventLogPermissionEntry_0;

		// Token: 0x040027CC RID: 10188
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_EventLogPermissionEntry_0;

		// Token: 0x040027CD RID: 10189
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Void_EventLogPermissionEntry_0;
	}
}
