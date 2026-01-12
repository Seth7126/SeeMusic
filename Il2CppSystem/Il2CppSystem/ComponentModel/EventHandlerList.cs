using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.ComponentModel
{
	// Token: 0x0200028A RID: 650
	public sealed class EventHandlerList : Object
	{
		// Token: 0x17000C43 RID: 3139
		public unsafe Delegate this[Object key]
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 606323, RefRangeEnd = 606325, XrefRangeStart = 606322, XrefRangeEnd = 606323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventHandlerList.NativeMethodInfoPtr_get_Item_Public_get_Delegate_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr3) : null;
				}
			}
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x000C1714 File Offset: 0x000BF914
		[CallerCount(0)]
		public unsafe EventHandlerList.ListEntry Find(Object key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventHandlerList.NativeMethodInfoPtr_Find_Private_ListEntry_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventHandlerList.ListEntry>(intPtr3) : null;
			}
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x000C1784 File Offset: 0x000BF984
		// Note: this type is marked as 'beforefieldinit'.
		static EventHandlerList()
		{
			Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.ComponentModel", "EventHandlerList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr);
			EventHandlerList.NativeFieldInfoPtr__head = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr, "_head");
			EventHandlerList.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr, "_parent");
			EventHandlerList.NativeMethodInfoPtr_get_Item_Public_get_Delegate_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr, 100667902);
			EventHandlerList.NativeMethodInfoPtr_Find_Private_ListEntry_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr, 100667903);
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x0000257C File Offset: 0x0000077C
		public EventHandlerList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060026DC RID: 9948 RVA: 0x000C1804 File Offset: 0x000BFA04
		// (set) Token: 0x060026DD RID: 9949 RVA: 0x000C1838 File Offset: 0x000BFA38
		public unsafe EventHandlerList.ListEntry _head
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.NativeFieldInfoPtr__head);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandlerList.ListEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.NativeFieldInfoPtr__head), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x000C1860 File Offset: 0x000BFA60
		// (set) Token: 0x060026DF RID: 9951 RVA: 0x000C1894 File Offset: 0x000BFA94
		public unsafe Component _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Component>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001EF0 RID: 7920
		private static readonly IntPtr NativeFieldInfoPtr__head;

		// Token: 0x04001EF1 RID: 7921
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x04001EF2 RID: 7922
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Delegate_Object_0;

		// Token: 0x04001EF3 RID: 7923
		private static readonly IntPtr NativeMethodInfoPtr_Find_Private_ListEntry_Object_0;

		// Token: 0x0200028B RID: 651
		public sealed class ListEntry : Object
		{
			// Token: 0x060026E0 RID: 9952 RVA: 0x000C18BC File Offset: 0x000BFABC
			// Note: this type is marked as 'beforefieldinit'.
			static ListEntry()
			{
				Il2CppClassPointerStore<EventHandlerList.ListEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EventHandlerList>.NativeClassPtr, "ListEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventHandlerList.ListEntry>.NativeClassPtr);
				EventHandlerList.ListEntry.NativeFieldInfoPtr__next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventHandlerList.ListEntry>.NativeClassPtr, "_next");
				EventHandlerList.ListEntry.NativeFieldInfoPtr__key = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventHandlerList.ListEntry>.NativeClassPtr, "_key");
				EventHandlerList.ListEntry.NativeFieldInfoPtr__handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EventHandlerList.ListEntry>.NativeClassPtr, "_handler");
			}

			// Token: 0x060026E1 RID: 9953 RVA: 0x0000257C File Offset: 0x0000077C
			public ListEntry(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000C44 RID: 3140
			// (get) Token: 0x060026E2 RID: 9954 RVA: 0x000C1924 File Offset: 0x000BFB24
			// (set) Token: 0x060026E3 RID: 9955 RVA: 0x000C1958 File Offset: 0x000BFB58
			public unsafe EventHandlerList.ListEntry _next
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__next);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventHandlerList.ListEntry>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__next), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C45 RID: 3141
			// (get) Token: 0x060026E4 RID: 9956 RVA: 0x000C1980 File Offset: 0x000BFB80
			// (set) Token: 0x060026E5 RID: 9957 RVA: 0x000C19B4 File Offset: 0x000BFBB4
			public unsafe Object _key
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__key);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__key), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000C46 RID: 3142
			// (get) Token: 0x060026E6 RID: 9958 RVA: 0x000C19DC File Offset: 0x000BFBDC
			// (set) Token: 0x060026E7 RID: 9959 RVA: 0x000C1A10 File Offset: 0x000BFC10
			public unsafe Delegate _handler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__handler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Delegate>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EventHandlerList.ListEntry.NativeFieldInfoPtr__handler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001EF4 RID: 7924
			private static readonly IntPtr NativeFieldInfoPtr__next;

			// Token: 0x04001EF5 RID: 7925
			private static readonly IntPtr NativeFieldInfoPtr__key;

			// Token: 0x04001EF6 RID: 7926
			private static readonly IntPtr NativeFieldInfoPtr__handler;
		}
	}
}
