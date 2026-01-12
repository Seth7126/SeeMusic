using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x020002AD RID: 685
	public sealed class RegisteredWaitHandle : MarshalByRefObject
	{
		// Token: 0x06002181 RID: 8577 RVA: 0x000C3468 File Offset: 0x000C1668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296568, XrefRangeEnd = 1296578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegisteredWaitHandle(WaitHandle waitObject, WaitOrTimerCallback callback, Object state, TimeSpan timeout, bool executeOnlyOnce)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeout;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref executeOnlyOnce;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegisteredWaitHandle.NativeMethodInfoPtr__ctor_Internal_Void_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000C3520 File Offset: 0x000C1720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296578, XrefRangeEnd = 1296628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Wait(Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegisteredWaitHandle.NativeMethodInfoPtr_Wait_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000C357C File Offset: 0x000C177C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1296628, XrefRangeEnd = 1296634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCallBack(Object timedOut)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(timedOut);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegisteredWaitHandle.NativeMethodInfoPtr_DoCallBack_Private_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000C35D8 File Offset: 0x000C17D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1296642, RefRangeEnd = 1296643, XrefRangeStart = 1296634, XrefRangeEnd = 1296642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Unregister(WaitHandle waitObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegisteredWaitHandle.NativeMethodInfoPtr_Unregister_Public_Boolean_WaitHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000C3640 File Offset: 0x000C1840
		// Note: this type is marked as 'beforefieldinit'.
		static RegisteredWaitHandle()
		{
			Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "RegisteredWaitHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr);
			RegisteredWaitHandle.NativeFieldInfoPtr__waitObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_waitObject");
			RegisteredWaitHandle.NativeFieldInfoPtr__callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_callback");
			RegisteredWaitHandle.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_state");
			RegisteredWaitHandle.NativeFieldInfoPtr__finalEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_finalEvent");
			RegisteredWaitHandle.NativeFieldInfoPtr__cancelEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_cancelEvent");
			RegisteredWaitHandle.NativeFieldInfoPtr__timeout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_timeout");
			RegisteredWaitHandle.NativeFieldInfoPtr__callsInProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_callsInProcess");
			RegisteredWaitHandle.NativeFieldInfoPtr__executeOnlyOnce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_executeOnlyOnce");
			RegisteredWaitHandle.NativeFieldInfoPtr__unregistered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, "_unregistered");
			RegisteredWaitHandle.NativeMethodInfoPtr__ctor_Internal_Void_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, 100668327);
			RegisteredWaitHandle.NativeMethodInfoPtr_Wait_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, 100668328);
			RegisteredWaitHandle.NativeMethodInfoPtr_DoCallBack_Private_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, 100668329);
			RegisteredWaitHandle.NativeMethodInfoPtr_Unregister_Public_Boolean_WaitHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegisteredWaitHandle>.NativeClassPtr, 100668330);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x0001D4FC File Offset: 0x0001B6FC
		public RegisteredWaitHandle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x000C3774 File Offset: 0x000C1974
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x000C37A8 File Offset: 0x000C19A8
		public unsafe WaitHandle _waitObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__waitObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__waitObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x000C37D0 File Offset: 0x000C19D0
		// (set) Token: 0x0600218A RID: 8586 RVA: 0x000C3804 File Offset: 0x000C1A04
		public unsafe WaitOrTimerCallback _callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitOrTimerCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x000C382C File Offset: 0x000C1A2C
		// (set) Token: 0x0600218C RID: 8588 RVA: 0x000C3860 File Offset: 0x000C1A60
		public unsafe Object _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__state);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__state), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x000C3888 File Offset: 0x000C1A88
		// (set) Token: 0x0600218E RID: 8590 RVA: 0x000C38BC File Offset: 0x000C1ABC
		public unsafe WaitHandle _finalEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__finalEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__finalEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x000C38E4 File Offset: 0x000C1AE4
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x000C3918 File Offset: 0x000C1B18
		public unsafe ManualResetEvent _cancelEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__cancelEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ManualResetEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__cancelEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000C3940 File Offset: 0x000C1B40
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x000C3968 File Offset: 0x000C1B68
		public unsafe TimeSpan _timeout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__timeout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__timeout)) = value;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000C398C File Offset: 0x000C1B8C
		// (set) Token: 0x06002194 RID: 8596 RVA: 0x000C39B4 File Offset: 0x000C1BB4
		public unsafe int _callsInProcess
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__callsInProcess);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__callsInProcess)) = value;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000C39D8 File Offset: 0x000C1BD8
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x000C3A00 File Offset: 0x000C1C00
		public unsafe bool _executeOnlyOnce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__executeOnlyOnce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__executeOnlyOnce)) = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000C3A24 File Offset: 0x000C1C24
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x000C3A4C File Offset: 0x000C1C4C
		public unsafe bool _unregistered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__unregistered);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegisteredWaitHandle.NativeFieldInfoPtr__unregistered)) = value;
			}
		}

		// Token: 0x04001FA4 RID: 8100
		private static readonly IntPtr NativeFieldInfoPtr__waitObject;

		// Token: 0x04001FA5 RID: 8101
		private static readonly IntPtr NativeFieldInfoPtr__callback;

		// Token: 0x04001FA6 RID: 8102
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x04001FA7 RID: 8103
		private static readonly IntPtr NativeFieldInfoPtr__finalEvent;

		// Token: 0x04001FA8 RID: 8104
		private static readonly IntPtr NativeFieldInfoPtr__cancelEvent;

		// Token: 0x04001FA9 RID: 8105
		private static readonly IntPtr NativeFieldInfoPtr__timeout;

		// Token: 0x04001FAA RID: 8106
		private static readonly IntPtr NativeFieldInfoPtr__callsInProcess;

		// Token: 0x04001FAB RID: 8107
		private static readonly IntPtr NativeFieldInfoPtr__executeOnlyOnce;

		// Token: 0x04001FAC RID: 8108
		private static readonly IntPtr NativeFieldInfoPtr__unregistered;

		// Token: 0x04001FAD RID: 8109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_WaitHandle_WaitOrTimerCallback_Object_TimeSpan_Boolean_0;

		// Token: 0x04001FAE RID: 8110
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Internal_Void_Object_0;

		// Token: 0x04001FAF RID: 8111
		private static readonly IntPtr NativeMethodInfoPtr_DoCallBack_Private_Void_Object_0;

		// Token: 0x04001FB0 RID: 8112
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Boolean_WaitHandle_0;
	}
}
