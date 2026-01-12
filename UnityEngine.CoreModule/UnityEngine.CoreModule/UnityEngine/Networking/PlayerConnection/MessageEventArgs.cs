using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Networking.PlayerConnection
{
	// Token: 0x020007F1 RID: 2033
	[Serializable]
	public class MessageEventArgs : Object
	{
		// Token: 0x06002978 RID: 10616 RVA: 0x000835DC File Offset: 0x000817DC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MessageEventArgs()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MessageEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x00083628 File Offset: 0x00081828
		// Note: this type is marked as 'beforefieldinit'.
		static MessageEventArgs()
		{
			Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Networking.PlayerConnection", "MessageEventArgs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr);
			MessageEventArgs.NativeFieldInfoPtr_playerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr, "playerId");
			MessageEventArgs.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr, "data");
			MessageEventArgs.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MessageEventArgs>.NativeClassPtr, 100666292);
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x000039F2 File Offset: 0x00001BF2
		public MessageEventArgs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x00083694 File Offset: 0x00081894
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x000836BC File Offset: 0x000818BC
		public unsafe int playerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageEventArgs.NativeFieldInfoPtr_playerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageEventArgs.NativeFieldInfoPtr_playerId)) = value;
			}
		}

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x000836E0 File Offset: 0x000818E0
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x00083714 File Offset: 0x00081914
		public unsafe Il2CppStructArray<byte> data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageEventArgs.NativeFieldInfoPtr_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MessageEventArgs.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400184C RID: 6220
		private static readonly IntPtr NativeFieldInfoPtr_playerId;

		// Token: 0x0400184D RID: 6221
		private static readonly IntPtr NativeFieldInfoPtr_data;

		// Token: 0x0400184E RID: 6222
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
