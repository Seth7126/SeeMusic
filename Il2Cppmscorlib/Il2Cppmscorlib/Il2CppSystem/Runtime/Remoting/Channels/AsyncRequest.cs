using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Messaging;

namespace Il2CppSystem.Runtime.Remoting.Channels
{
	// Token: 0x02000463 RID: 1123
	public class AsyncRequest : Object
	{
		// Token: 0x060036B7 RID: 14007 RVA: 0x00130FC8 File Offset: 0x0012F1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1323753, XrefRangeEnd = 1323756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AsyncRequest(IMessage msgRequest, IMessageSink replySink)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msgRequest);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncRequest.NativeMethodInfoPtr__ctor_Public_Void_IMessage_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x00131044 File Offset: 0x0012F244
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncRequest()
		{
			Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Channels", "AsyncRequest");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr);
			AsyncRequest.NativeFieldInfoPtr_ReplySink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr, "ReplySink");
			AsyncRequest.NativeFieldInfoPtr_MsgRequest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr, "MsgRequest");
			AsyncRequest.NativeMethodInfoPtr__ctor_Public_Void_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncRequest>.NativeClassPtr, 100670959);
		}

		// Token: 0x060036B9 RID: 14009 RVA: 0x0000215C File Offset: 0x0000035C
		public AsyncRequest(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060036BA RID: 14010 RVA: 0x001310B0 File Offset: 0x0012F2B0
		// (set) Token: 0x060036BB RID: 14011 RVA: 0x001310E4 File Offset: 0x0012F2E4
		public unsafe IMessageSink ReplySink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncRequest.NativeFieldInfoPtr_ReplySink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessageSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncRequest.NativeFieldInfoPtr_ReplySink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060036BC RID: 14012 RVA: 0x0013110C File Offset: 0x0012F30C
		// (set) Token: 0x060036BD RID: 14013 RVA: 0x00131140 File Offset: 0x0012F340
		public unsafe IMessage MsgRequest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncRequest.NativeFieldInfoPtr_MsgRequest);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncRequest.NativeFieldInfoPtr_MsgRequest), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002F5E RID: 12126
		private static readonly IntPtr NativeFieldInfoPtr_ReplySink;

		// Token: 0x04002F5F RID: 12127
		private static readonly IntPtr NativeFieldInfoPtr_MsgRequest;

		// Token: 0x04002F60 RID: 12128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMessage_IMessageSink_0;
	}
}
