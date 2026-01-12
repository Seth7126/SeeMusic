using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Events;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x020007F9 RID: 2041
	[Serializable]
	public class PlayerEditorConnectionEvents : Object
	{
		// Token: 0x060029B0 RID: 10672 RVA: 0x000845D0 File Offset: 0x000827D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840774, RefRangeEnd = 840775, XrefRangeStart = 840723, XrefRangeEnd = 840774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeMessageIdSubscribers(Guid messageId, Il2CppStructArray<byte> data, int playerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref playerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.NativeMethodInfoPtr_InvokeMessageIdSubscribers_Public_Void_Guid_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029B1 RID: 10673 RVA: 0x00084650 File Offset: 0x00082850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 840811, RefRangeEnd = 840812, XrefRangeStart = 840775, XrefRangeEnd = 840811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnityEngine.Events.UnityEvent<MessageEventArgs> AddAndCreate(Guid messageId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.NativeMethodInfoPtr_AddAndCreate_Public_UnityEvent_1_MessageEventArgs_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityEngine.Events.UnityEvent<MessageEventArgs>>(intPtr3) : null;
			}
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000846B8 File Offset: 0x000828B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840812, XrefRangeEnd = 840831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterManagedCallback(Guid messageId, UnityEngine.Events.UnityAction<MessageEventArgs> callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref messageId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.NativeMethodInfoPtr_UnregisterManagedCallback_Public_Void_Guid_UnityAction_1_MessageEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029B3 RID: 10675 RVA: 0x00084724 File Offset: 0x00082924
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840831, XrefRangeEnd = 840853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlayerEditorConnectionEvents()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060029B4 RID: 10676 RVA: 0x00084770 File Offset: 0x00082970
		// Note: this type is marked as 'beforefieldinit'.
		static PlayerEditorConnectionEvents()
		{
			Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Networking.PlayerConnection", "PlayerEditorConnectionEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr);
			PlayerEditorConnectionEvents.NativeFieldInfoPtr_messageTypeSubscribers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "messageTypeSubscribers");
			PlayerEditorConnectionEvents.NativeFieldInfoPtr_connectionEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "connectionEvent");
			PlayerEditorConnectionEvents.NativeFieldInfoPtr_disconnectionEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "disconnectionEvent");
			PlayerEditorConnectionEvents.NativeMethodInfoPtr_InvokeMessageIdSubscribers_Public_Void_Guid_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, 100666318);
			PlayerEditorConnectionEvents.NativeMethodInfoPtr_AddAndCreate_Public_UnityEvent_1_MessageEventArgs_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, 100666319);
			PlayerEditorConnectionEvents.NativeMethodInfoPtr_UnregisterManagedCallback_Public_Void_Guid_UnityAction_1_MessageEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, 100666320);
			PlayerEditorConnectionEvents.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, 100666321);
		}

		// Token: 0x060029B5 RID: 10677 RVA: 0x000039F2 File Offset: 0x00001BF2
		public PlayerEditorConnectionEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060029B6 RID: 10678 RVA: 0x0008482C File Offset: 0x00082A2C
		// (set) Token: 0x060029B7 RID: 10679 RVA: 0x00084860 File Offset: 0x00082A60
		public unsafe List<PlayerEditorConnectionEvents.MessageTypeSubscribers> messageTypeSubscribers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_messageTypeSubscribers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlayerEditorConnectionEvents.MessageTypeSubscribers>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_messageTypeSubscribers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060029B8 RID: 10680 RVA: 0x00084888 File Offset: 0x00082A88
		// (set) Token: 0x060029B9 RID: 10681 RVA: 0x000848BC File Offset: 0x00082ABC
		public unsafe PlayerEditorConnectionEvents.ConnectionChangeEvent connectionEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_connectionEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerEditorConnectionEvents.ConnectionChangeEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_connectionEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060029BA RID: 10682 RVA: 0x000848E4 File Offset: 0x00082AE4
		// (set) Token: 0x060029BB RID: 10683 RVA: 0x00084918 File Offset: 0x00082B18
		public unsafe PlayerEditorConnectionEvents.ConnectionChangeEvent disconnectionEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_disconnectionEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerEditorConnectionEvents.ConnectionChangeEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.NativeFieldInfoPtr_disconnectionEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001870 RID: 6256
		private static readonly IntPtr NativeFieldInfoPtr_messageTypeSubscribers;

		// Token: 0x04001871 RID: 6257
		private static readonly IntPtr NativeFieldInfoPtr_connectionEvent;

		// Token: 0x04001872 RID: 6258
		private static readonly IntPtr NativeFieldInfoPtr_disconnectionEvent;

		// Token: 0x04001873 RID: 6259
		private static readonly IntPtr NativeMethodInfoPtr_InvokeMessageIdSubscribers_Public_Void_Guid_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04001874 RID: 6260
		private static readonly IntPtr NativeMethodInfoPtr_AddAndCreate_Public_UnityEvent_1_MessageEventArgs_Guid_0;

		// Token: 0x04001875 RID: 6261
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterManagedCallback_Public_Void_Guid_UnityAction_1_MessageEventArgs_0;

		// Token: 0x04001876 RID: 6262
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020007FA RID: 2042
		[Serializable]
		public class MessageEvent : UnityEngine.Events.UnityEvent<MessageEventArgs>
		{
			// Token: 0x060029BC RID: 10684 RVA: 0x00084940 File Offset: 0x00082B40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840705, XrefRangeEnd = 840708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MessageEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.MessageEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029BD RID: 10685 RVA: 0x0008498B File Offset: 0x00082B8B
			// Note: this type is marked as 'beforefieldinit'.
			static MessageEvent()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "MessageEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageEvent>.NativeClassPtr);
				PlayerEditorConnectionEvents.MessageEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageEvent>.NativeClassPtr, 100666322);
			}

			// Token: 0x060029BE RID: 10686 RVA: 0x000849BF File Offset: 0x00082BBF
			public MessageEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001877 RID: 6263
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020007FB RID: 2043
		[Serializable]
		public class ConnectionChangeEvent : UnityEngine.Events.UnityEvent<int>
		{
			// Token: 0x060029BF RID: 10687 RVA: 0x000849C8 File Offset: 0x00082BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840708, XrefRangeEnd = 840711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConnectionChangeEvent()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ConnectionChangeEvent>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ConnectionChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029C0 RID: 10688 RVA: 0x00084A13 File Offset: 0x00082C13
			// Note: this type is marked as 'beforefieldinit'.
			static ConnectionChangeEvent()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.ConnectionChangeEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "ConnectionChangeEvent");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ConnectionChangeEvent>.NativeClassPtr);
				PlayerEditorConnectionEvents.ConnectionChangeEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ConnectionChangeEvent>.NativeClassPtr, 100666323);
			}

			// Token: 0x060029C1 RID: 10689 RVA: 0x00084A47 File Offset: 0x00082C47
			public ConnectionChangeEvent(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001878 RID: 6264
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020007FC RID: 2044
		[Serializable]
		public class MessageTypeSubscribers : Object
		{
			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x060029C2 RID: 10690 RVA: 0x00084A50 File Offset: 0x00082C50
			// (set) Token: 0x060029C3 RID: 10691 RVA: 0x00084AA0 File Offset: 0x00082CA0
			public unsafe Guid MessageTypeId
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840711, XrefRangeEnd = 840712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr_get_MessageTypeId_Public_get_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840712, XrefRangeEnd = 840714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr_set_MessageTypeId_Public_set_Void_Guid_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x060029C4 RID: 10692 RVA: 0x00084AF4 File Offset: 0x00082CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 840714, XrefRangeEnd = 840723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MessageTypeSubscribers()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029C5 RID: 10693 RVA: 0x00084B40 File Offset: 0x00082D40
			// Note: this type is marked as 'beforefieldinit'.
			static MessageTypeSubscribers()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "MessageTypeSubscribers");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr);
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_m_messageTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, "m_messageTypeId");
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_subscriberCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, "subscriberCount");
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_messageCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, "messageCallback");
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr_get_MessageTypeId_Public_get_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, 100666324);
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr_set_MessageTypeId_Public_set_Void_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, 100666325);
				PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.MessageTypeSubscribers>.NativeClassPtr, 100666326);
			}

			// Token: 0x060029C6 RID: 10694 RVA: 0x000039F2 File Offset: 0x00001BF2
			public MessageTypeSubscribers(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000628 RID: 1576
			// (get) Token: 0x060029C7 RID: 10695 RVA: 0x00084BE4 File Offset: 0x00082DE4
			// (set) Token: 0x060029C8 RID: 10696 RVA: 0x00084C0D File Offset: 0x00082E0D
			public unsafe string m_messageTypeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_m_messageTypeId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_m_messageTypeId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x060029C9 RID: 10697 RVA: 0x00084C34 File Offset: 0x00082E34
			// (set) Token: 0x060029CA RID: 10698 RVA: 0x00084C5C File Offset: 0x00082E5C
			public unsafe int subscriberCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_subscriberCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_subscriberCount)) = value;
				}
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x060029CB RID: 10699 RVA: 0x00084C80 File Offset: 0x00082E80
			// (set) Token: 0x060029CC RID: 10700 RVA: 0x00084CB4 File Offset: 0x00082EB4
			public unsafe PlayerEditorConnectionEvents.MessageEvent messageCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_messageCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerEditorConnectionEvents.MessageEvent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.MessageTypeSubscribers.NativeFieldInfoPtr_messageCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001879 RID: 6265
			private static readonly IntPtr NativeFieldInfoPtr_m_messageTypeId;

			// Token: 0x0400187A RID: 6266
			private static readonly IntPtr NativeFieldInfoPtr_subscriberCount;

			// Token: 0x0400187B RID: 6267
			private static readonly IntPtr NativeFieldInfoPtr_messageCallback;

			// Token: 0x0400187C RID: 6268
			private static readonly IntPtr NativeMethodInfoPtr_get_MessageTypeId_Public_get_Guid_0;

			// Token: 0x0400187D RID: 6269
			private static readonly IntPtr NativeMethodInfoPtr_set_MessageTypeId_Public_set_Void_Guid_0;

			// Token: 0x0400187E RID: 6270
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020007FD RID: 2045
		[ObfuscatedName("UnityEngine.Networking.PlayerConnection.PlayerEditorConnectionEvents/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0 : Object
		{
			// Token: 0x060029CD RID: 10701 RVA: 0x00084CDC File Offset: 0x00082EDC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029CE RID: 10702 RVA: 0x00084D28 File Offset: 0x00082F28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _InvokeMessageIdSubscribers_b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeMethodInfoPtr__InvokeMessageIdSubscribers_b__0_Internal_Boolean_MessageTypeSubscribers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060029CF RID: 10703 RVA: 0x00084D90 File Offset: 0x00082F90
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeFieldInfoPtr_messageId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr, "messageId");
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr, 100666327);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeMethodInfoPtr__InvokeMessageIdSubscribers_b__0_Internal_Boolean_MessageTypeSubscribers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0>.NativeClassPtr, 100666328);
			}

			// Token: 0x060029D0 RID: 10704 RVA: 0x000039F2 File Offset: 0x00001BF2
			public ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x060029D1 RID: 10705 RVA: 0x00084DF8 File Offset: 0x00082FF8
			// (set) Token: 0x060029D2 RID: 10706 RVA: 0x00084E20 File Offset: 0x00083020
			public unsafe Guid messageId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeFieldInfoPtr_messageId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe0.NativeFieldInfoPtr_messageId)) = value;
				}
			}

			// Token: 0x0400187F RID: 6271
			private static readonly IntPtr NativeFieldInfoPtr_messageId;

			// Token: 0x04001880 RID: 6272
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001881 RID: 6273
			private static readonly IntPtr NativeMethodInfoPtr__InvokeMessageIdSubscribers_b__0_Internal_Boolean_MessageTypeSubscribers_0;
		}

		// Token: 0x020007FE RID: 2046
		[ObfuscatedName("UnityEngine.Networking.PlayerConnection.PlayerEditorConnectionEvents/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1 : Object
		{
			// Token: 0x060029D3 RID: 10707 RVA: 0x00084E44 File Offset: 0x00083044
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029D4 RID: 10708 RVA: 0x00084E90 File Offset: 0x00083090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AddAndCreate_b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeMethodInfoPtr__AddAndCreate_b__0_Internal_Boolean_MessageTypeSubscribers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060029D5 RID: 10709 RVA: 0x00084EF8 File Offset: 0x000830F8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeFieldInfoPtr_messageId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr, "messageId");
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr, 100666329);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeMethodInfoPtr__AddAndCreate_b__0_Internal_Boolean_MessageTypeSubscribers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1>.NativeClassPtr, 100666330);
			}

			// Token: 0x060029D6 RID: 10710 RVA: 0x000039F2 File Offset: 0x00001BF2
			public ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062D RID: 1581
			// (get) Token: 0x060029D7 RID: 10711 RVA: 0x00084F60 File Offset: 0x00083160
			// (set) Token: 0x060029D8 RID: 10712 RVA: 0x00084F88 File Offset: 0x00083188
			public unsafe Guid messageId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeFieldInfoPtr_messageId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe1.NativeFieldInfoPtr_messageId)) = value;
				}
			}

			// Token: 0x04001882 RID: 6274
			private static readonly IntPtr NativeFieldInfoPtr_messageId;

			// Token: 0x04001883 RID: 6275
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001884 RID: 6276
			private static readonly IntPtr NativeMethodInfoPtr__AddAndCreate_b__0_Internal_Boolean_MessageTypeSubscribers_0;
		}

		// Token: 0x020007FF RID: 2047
		[ObfuscatedName("UnityEngine.Networking.PlayerConnection.PlayerEditorConnectionEvents/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2 : Object
		{
			// Token: 0x060029D9 RID: 10713 RVA: 0x00084FAC File Offset: 0x000831AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060029DA RID: 10714 RVA: 0x00084FF8 File Offset: 0x000831F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _UnregisterManagedCallback_b__0(PlayerEditorConnectionEvents.MessageTypeSubscribers x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeMethodInfoPtr__UnregisterManagedCallback_b__0_Internal_Boolean_MessageTypeSubscribers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060029DB RID: 10715 RVA: 0x00085060 File Offset: 0x00083260
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2()
			{
				Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlayerEditorConnectionEvents>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeFieldInfoPtr_messageId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr, "messageId");
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr, 100666331);
				PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeMethodInfoPtr__UnregisterManagedCallback_b__0_Internal_Boolean_MessageTypeSubscribers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2>.NativeClassPtr, 100666332);
			}

			// Token: 0x060029DC RID: 10716 RVA: 0x000039F2 File Offset: 0x00001BF2
			public ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x060029DD RID: 10717 RVA: 0x000850C8 File Offset: 0x000832C8
			// (set) Token: 0x060029DE RID: 10718 RVA: 0x000850F0 File Offset: 0x000832F0
			public unsafe Guid messageId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeFieldInfoPtr_messageId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlayerEditorConnectionEvents.ObjectCompilerGeneratedNPrivateSealedGumeVoBoxMe2.NativeFieldInfoPtr_messageId)) = value;
				}
			}

			// Token: 0x04001885 RID: 6277
			private static readonly IntPtr NativeFieldInfoPtr_messageId;

			// Token: 0x04001886 RID: 6278
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04001887 RID: 6279
			private static readonly IntPtr NativeMethodInfoPtr__UnregisterManagedCallback_b__0_Internal_Boolean_MessageTypeSubscribers_0;
		}

		// Token: 0x02000800 RID: 2048
		public sealed class <>c__DisplayClass6_0
		{
		}

		// Token: 0x02000801 RID: 2049
		public sealed class <>c__DisplayClass7_0
		{
		}

		// Token: 0x02000802 RID: 2050
		public sealed class <>c__DisplayClass8_0
		{
		}
	}
}
