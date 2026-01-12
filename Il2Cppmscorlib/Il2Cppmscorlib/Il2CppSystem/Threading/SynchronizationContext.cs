using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200028C RID: 652
	public class SynchronizationContext : Object
	{
		// Token: 0x06001FBE RID: 8126 RVA: 0x000BA788 File Offset: 0x000B8988
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SynchronizationContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000BA7D4 File Offset: 0x000B89D4
		[CallerCount(0)]
		public unsafe bool IsWaitNotificationRequired()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_IsWaitNotificationRequired_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000BA824 File Offset: 0x000B8A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294170, XrefRangeEnd = 1294171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Send(SendOrPostCallback d, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_Send_Public_Virtual_New_Void_SendOrPostCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000BA8A0 File Offset: 0x000B8AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294171, XrefRangeEnd = 1294179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Post(SendOrPostCallback d, Object state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(state);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_Post_Public_Virtual_New_Void_SendOrPostCallback_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000BA91C File Offset: 0x000B8B1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OperationStarted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_OperationStarted_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x000BA96C File Offset: 0x000B8B6C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OperationCompleted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_OperationCompleted_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x000BA9BC File Offset: 0x000B8BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294179, XrefRangeEnd = 1294191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Wait(Il2CppStructArray<IntPtr> waitHandles, bool waitAll, int millisecondsTimeout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitHandles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref waitAll;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_Wait_Public_Virtual_New_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x000BAA54 File Offset: 0x000B8C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294191, XrefRangeEnd = 1294197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int WaitHelper(Il2CppStructArray<IntPtr> waitHandles, bool waitAll, int millisecondsTimeout)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(waitHandles);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref waitAll;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref millisecondsTimeout;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_WaitHelper_Protected_Static_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x000BAAD4 File Offset: 0x000B8CD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1294211, RefRangeEnd = 1294212, XrefRangeStart = 1294197, XrefRangeEnd = 1294211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetSynchronizationContext(SynchronizationContext syncContext)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(syncContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_SetSynchronizationContext_Public_Static_Void_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x000BAB20 File Offset: 0x000B8D20
		public unsafe static SynchronizationContext Current
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 1294218, RefRangeEnd = 1294234, XrefRangeStart = 1294212, XrefRangeEnd = 1294218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_get_Current_Public_Static_get_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x000BAB68 File Offset: 0x000B8D68
		public unsafe static SynchronizationContext CurrentNoFlow
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1294240, RefRangeEnd = 1294242, XrefRangeStart = 1294234, XrefRangeEnd = 1294240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_get_CurrentNoFlow_Internal_Static_get_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
			}
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x000BABB0 File Offset: 0x000B8DB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1294270, RefRangeEnd = 1294272, XrefRangeStart = 1294242, XrefRangeEnd = 1294270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SynchronizationContext GetThreadLocalContext()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_GetThreadLocalContext_Private_Static_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x000BABF8 File Offset: 0x000B8DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294272, XrefRangeEnd = 1294276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SynchronizationContext CreateCopy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SynchronizationContext.NativeMethodInfoPtr_CreateCopy_Public_Virtual_New_SynchronizationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x000BAC5C File Offset: 0x000B8E5C
		public unsafe static SynchronizationContext CurrentExplicit
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1294276, XrefRangeEnd = 1294277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SynchronizationContext.NativeMethodInfoPtr_get_CurrentExplicit_Internal_Static_get_SynchronizationContext_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr3) : null;
			}
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000BACA4 File Offset: 0x000B8EA4
		// Note: this type is marked as 'beforefieldinit'.
		static SynchronizationContext()
		{
			Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "SynchronizationContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr);
			SynchronizationContext.NativeFieldInfoPtr__props = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "_props");
			SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "s_cachedPreparedType1");
			SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "s_cachedPreparedType2");
			SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "s_cachedPreparedType3");
			SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "s_cachedPreparedType4");
			SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, "s_cachedPreparedType5");
			SynchronizationContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668093);
			SynchronizationContext.NativeMethodInfoPtr_IsWaitNotificationRequired_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668094);
			SynchronizationContext.NativeMethodInfoPtr_Send_Public_Virtual_New_Void_SendOrPostCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668095);
			SynchronizationContext.NativeMethodInfoPtr_Post_Public_Virtual_New_Void_SendOrPostCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668096);
			SynchronizationContext.NativeMethodInfoPtr_OperationStarted_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668097);
			SynchronizationContext.NativeMethodInfoPtr_OperationCompleted_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668098);
			SynchronizationContext.NativeMethodInfoPtr_Wait_Public_Virtual_New_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668099);
			SynchronizationContext.NativeMethodInfoPtr_WaitHelper_Protected_Static_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668100);
			SynchronizationContext.NativeMethodInfoPtr_SetSynchronizationContext_Public_Static_Void_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668101);
			SynchronizationContext.NativeMethodInfoPtr_get_Current_Public_Static_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668102);
			SynchronizationContext.NativeMethodInfoPtr_get_CurrentNoFlow_Internal_Static_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668103);
			SynchronizationContext.NativeMethodInfoPtr_GetThreadLocalContext_Private_Static_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668104);
			SynchronizationContext.NativeMethodInfoPtr_CreateCopy_Public_Virtual_New_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668105);
			SynchronizationContext.NativeMethodInfoPtr_get_CurrentExplicit_Internal_Static_get_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SynchronizationContext>.NativeClassPtr, 100668106);
		}

		// Token: 0x06001FCD RID: 8141 RVA: 0x0000215C File Offset: 0x0000035C
		public SynchronizationContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x000BAE64 File Offset: 0x000B9064
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x000BAE8C File Offset: 0x000B908C
		public unsafe SynchronizationContextProperties _props
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContext.NativeFieldInfoPtr__props);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SynchronizationContext.NativeFieldInfoPtr__props)) = value;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000BAEB0 File Offset: 0x000B90B0
		// (set) Token: 0x06001FD1 RID: 8145 RVA: 0x000BAEDB File Offset: 0x000B90DB
		public unsafe static Type s_cachedPreparedType1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x000BAEF0 File Offset: 0x000B90F0
		// (set) Token: 0x06001FD3 RID: 8147 RVA: 0x000BAF1B File Offset: 0x000B911B
		public unsafe static Type s_cachedPreparedType2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x000BAF30 File Offset: 0x000B9130
		// (set) Token: 0x06001FD5 RID: 8149 RVA: 0x000BAF5B File Offset: 0x000B915B
		public unsafe static Type s_cachedPreparedType3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x000BAF70 File Offset: 0x000B9170
		// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x000BAF9B File Offset: 0x000B919B
		public unsafe static Type s_cachedPreparedType4
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType4, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType4, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x000BAFB0 File Offset: 0x000B91B0
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x000BAFDB File Offset: 0x000B91DB
		public unsafe static Type s_cachedPreparedType5
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType5, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SynchronizationContext.NativeFieldInfoPtr_s_cachedPreparedType5, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001E6C RID: 7788
		private static readonly IntPtr NativeFieldInfoPtr__props;

		// Token: 0x04001E6D RID: 7789
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedPreparedType1;

		// Token: 0x04001E6E RID: 7790
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedPreparedType2;

		// Token: 0x04001E6F RID: 7791
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedPreparedType3;

		// Token: 0x04001E70 RID: 7792
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedPreparedType4;

		// Token: 0x04001E71 RID: 7793
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedPreparedType5;

		// Token: 0x04001E72 RID: 7794
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001E73 RID: 7795
		private static readonly IntPtr NativeMethodInfoPtr_IsWaitNotificationRequired_Public_Boolean_0;

		// Token: 0x04001E74 RID: 7796
		private static readonly IntPtr NativeMethodInfoPtr_Send_Public_Virtual_New_Void_SendOrPostCallback_Object_0;

		// Token: 0x04001E75 RID: 7797
		private static readonly IntPtr NativeMethodInfoPtr_Post_Public_Virtual_New_Void_SendOrPostCallback_Object_0;

		// Token: 0x04001E76 RID: 7798
		private static readonly IntPtr NativeMethodInfoPtr_OperationStarted_Public_Virtual_New_Void_0;

		// Token: 0x04001E77 RID: 7799
		private static readonly IntPtr NativeMethodInfoPtr_OperationCompleted_Public_Virtual_New_Void_0;

		// Token: 0x04001E78 RID: 7800
		private static readonly IntPtr NativeMethodInfoPtr_Wait_Public_Virtual_New_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0;

		// Token: 0x04001E79 RID: 7801
		private static readonly IntPtr NativeMethodInfoPtr_WaitHelper_Protected_Static_Int32_Il2CppStructArray_1_IntPtr_Boolean_Int32_0;

		// Token: 0x04001E7A RID: 7802
		private static readonly IntPtr NativeMethodInfoPtr_SetSynchronizationContext_Public_Static_Void_SynchronizationContext_0;

		// Token: 0x04001E7B RID: 7803
		private static readonly IntPtr NativeMethodInfoPtr_get_Current_Public_Static_get_SynchronizationContext_0;

		// Token: 0x04001E7C RID: 7804
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentNoFlow_Internal_Static_get_SynchronizationContext_0;

		// Token: 0x04001E7D RID: 7805
		private static readonly IntPtr NativeMethodInfoPtr_GetThreadLocalContext_Private_Static_SynchronizationContext_0;

		// Token: 0x04001E7E RID: 7806
		private static readonly IntPtr NativeMethodInfoPtr_CreateCopy_Public_Virtual_New_SynchronizationContext_0;

		// Token: 0x04001E7F RID: 7807
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentExplicit_Internal_Static_get_SynchronizationContext_0;
	}
}
