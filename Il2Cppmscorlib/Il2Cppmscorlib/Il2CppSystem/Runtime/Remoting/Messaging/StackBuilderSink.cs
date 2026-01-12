using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.Remoting.Proxies;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x020004A9 RID: 1193
	public class StackBuilderSink : Object
	{
		// Token: 0x060039F8 RID: 14840 RVA: 0x00140828 File Offset: 0x0013EA28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1326592, RefRangeEnd = 1326593, XrefRangeStart = 1326582, XrefRangeEnd = 1326592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StackBuilderSink(MarshalByRefObject obj, bool forceInternalExecute)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceInternalExecute;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr__ctor_Public_Void_MarshalByRefObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x001408A0 File Offset: 0x0013EAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326593, XrefRangeEnd = 1326603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessage SyncProcessMessage(IMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessage>(intPtr3) : null;
			}
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x00140910 File Offset: 0x0013EB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326603, XrefRangeEnd = 1326617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(replySink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMessageCtrl>(intPtr3) : null;
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x00140998 File Offset: 0x0013EB98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1326704, RefRangeEnd = 1326705, XrefRangeStart = 1326617, XrefRangeEnd = 1326704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteAsyncMessage(Object ob)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ob);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr_ExecuteAsyncMessage_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x001409F4 File Offset: 0x0013EBF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1326716, RefRangeEnd = 1326717, XrefRangeStart = 1326705, XrefRangeEnd = 1326716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckParameters(IMessage msg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(msg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr_CheckParameters_Private_Void_IMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x00140A50 File Offset: 0x0013EC50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1326717, XrefRangeEnd = 1326719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _AsyncProcessMessage_b__4_0(Object data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StackBuilderSink.NativeMethodInfoPtr__AsyncProcessMessage_b__4_0_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x00140AAC File Offset: 0x0013ECAC
		// Note: this type is marked as 'beforefieldinit'.
		static StackBuilderSink()
		{
			Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "StackBuilderSink");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr);
			StackBuilderSink.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, "_target");
			StackBuilderSink.NativeFieldInfoPtr__rp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, "_rp");
			StackBuilderSink.NativeMethodInfoPtr__ctor_Public_Void_MarshalByRefObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671328);
			StackBuilderSink.NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671329);
			StackBuilderSink.NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671330);
			StackBuilderSink.NativeMethodInfoPtr_ExecuteAsyncMessage_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671331);
			StackBuilderSink.NativeMethodInfoPtr_CheckParameters_Private_Void_IMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671332);
			StackBuilderSink.NativeMethodInfoPtr__AsyncProcessMessage_b__4_0_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StackBuilderSink>.NativeClassPtr, 100671333);
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x0000215C File Offset: 0x0000035C
		public StackBuilderSink(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x06003A00 RID: 14848 RVA: 0x00140B7C File Offset: 0x0013ED7C
		// (set) Token: 0x06003A01 RID: 14849 RVA: 0x00140BB0 File Offset: 0x0013EDB0
		public unsafe MarshalByRefObject _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackBuilderSink.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MarshalByRefObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackBuilderSink.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x06003A02 RID: 14850 RVA: 0x00140BD8 File Offset: 0x0013EDD8
		// (set) Token: 0x06003A03 RID: 14851 RVA: 0x00140C0C File Offset: 0x0013EE0C
		public unsafe RealProxy _rp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackBuilderSink.NativeFieldInfoPtr__rp);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RealProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StackBuilderSink.NativeFieldInfoPtr__rp), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003176 RID: 12662
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x04003177 RID: 12663
		private static readonly IntPtr NativeFieldInfoPtr__rp;

		// Token: 0x04003178 RID: 12664
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MarshalByRefObject_Boolean_0;

		// Token: 0x04003179 RID: 12665
		private static readonly IntPtr NativeMethodInfoPtr_SyncProcessMessage_Public_Virtual_Final_New_IMessage_IMessage_0;

		// Token: 0x0400317A RID: 12666
		private static readonly IntPtr NativeMethodInfoPtr_AsyncProcessMessage_Public_Virtual_Final_New_IMessageCtrl_IMessage_IMessageSink_0;

		// Token: 0x0400317B RID: 12667
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteAsyncMessage_Private_Void_Object_0;

		// Token: 0x0400317C RID: 12668
		private static readonly IntPtr NativeMethodInfoPtr_CheckParameters_Private_Void_IMessage_0;

		// Token: 0x0400317D RID: 12669
		private static readonly IntPtr NativeMethodInfoPtr__AsyncProcessMessage_b__4_0_Private_Void_Object_0;
	}
}
