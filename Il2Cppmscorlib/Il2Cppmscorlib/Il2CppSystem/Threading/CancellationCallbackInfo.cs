using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200026B RID: 619
	public class CancellationCallbackInfo : Object
	{
		// Token: 0x06001E0F RID: 7695 RVA: 0x000B2994 File Offset: 0x000B0B94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 949040, RefRangeEnd = 949042, XrefRangeStart = 949040, XrefRangeEnd = 949042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CancellationCallbackInfo(Action<Object> callback, Object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateForCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetExecutionContext);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cancellationTokenSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationCallbackInfo.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E10 RID: 7696 RVA: 0x000B2A40 File Offset: 0x000B0C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290224, XrefRangeEnd = 1290242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExecuteCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationCallbackInfo.NativeMethodInfoPtr_ExecuteCallback_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E11 RID: 7697 RVA: 0x000B2A84 File Offset: 0x000B0C84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1290242, XrefRangeEnd = 1290245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecutionContextCallback(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationCallbackInfo.NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001E12 RID: 7698 RVA: 0x000B2AD0 File Offset: 0x000B0CD0
		// Note: this type is marked as 'beforefieldinit'.
		static CancellationCallbackInfo()
		{
			Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "CancellationCallbackInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr);
			CancellationCallbackInfo.NativeFieldInfoPtr_Callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "Callback");
			CancellationCallbackInfo.NativeFieldInfoPtr_StateForCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "StateForCallback");
			CancellationCallbackInfo.NativeFieldInfoPtr_TargetExecutionContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "TargetExecutionContext");
			CancellationCallbackInfo.NativeFieldInfoPtr_CancellationTokenSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "CancellationTokenSource");
			CancellationCallbackInfo.NativeFieldInfoPtr_s_executionContextCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "s_executionContextCallback");
			CancellationCallbackInfo.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, 100667911);
			CancellationCallbackInfo.NativeMethodInfoPtr_ExecuteCallback_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, 100667912);
			CancellationCallbackInfo.NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, 100667913);
		}

		// Token: 0x06001E13 RID: 7699 RVA: 0x0000215C File Offset: 0x0000035C
		public CancellationCallbackInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001E14 RID: 7700 RVA: 0x000B2BA0 File Offset: 0x000B0DA0
		// (set) Token: 0x06001E15 RID: 7701 RVA: 0x000B2BD4 File Offset: 0x000B0DD4
		public unsafe Action<Object> Callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_Callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_Callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001E16 RID: 7702 RVA: 0x000B2BFC File Offset: 0x000B0DFC
		// (set) Token: 0x06001E17 RID: 7703 RVA: 0x000B2C30 File Offset: 0x000B0E30
		public unsafe Object StateForCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_StateForCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_StateForCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001E18 RID: 7704 RVA: 0x000B2C58 File Offset: 0x000B0E58
		// (set) Token: 0x06001E19 RID: 7705 RVA: 0x000B2C8C File Offset: 0x000B0E8C
		public unsafe ExecutionContext TargetExecutionContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_TargetExecutionContext);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExecutionContext>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_TargetExecutionContext), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001E1A RID: 7706 RVA: 0x000B2CB4 File Offset: 0x000B0EB4
		// (set) Token: 0x06001E1B RID: 7707 RVA: 0x000B2CE8 File Offset: 0x000B0EE8
		public unsafe CancellationTokenSource CancellationTokenSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_CancellationTokenSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CancellationTokenSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.NativeFieldInfoPtr_CancellationTokenSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x000B2D10 File Offset: 0x000B0F10
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x000B2D3B File Offset: 0x000B0F3B
		public unsafe static ContextCallback s_executionContextCallback
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CancellationCallbackInfo.NativeFieldInfoPtr_s_executionContextCallback, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextCallback>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CancellationCallbackInfo.NativeFieldInfoPtr_s_executionContextCallback, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001D4C RID: 7500
		private static readonly IntPtr NativeFieldInfoPtr_Callback;

		// Token: 0x04001D4D RID: 7501
		private static readonly IntPtr NativeFieldInfoPtr_StateForCallback;

		// Token: 0x04001D4E RID: 7502
		private static readonly IntPtr NativeFieldInfoPtr_TargetExecutionContext;

		// Token: 0x04001D4F RID: 7503
		private static readonly IntPtr NativeFieldInfoPtr_CancellationTokenSource;

		// Token: 0x04001D50 RID: 7504
		private static readonly IntPtr NativeFieldInfoPtr_s_executionContextCallback;

		// Token: 0x04001D51 RID: 7505
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_0;

		// Token: 0x04001D52 RID: 7506
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteCallback_Internal_Void_0;

		// Token: 0x04001D53 RID: 7507
		private static readonly IntPtr NativeMethodInfoPtr_ExecutionContextCallback_Private_Static_Void_Object_0;

		// Token: 0x0200026C RID: 620
		public sealed class WithSyncContext : CancellationCallbackInfo
		{
			// Token: 0x06001E1E RID: 7710 RVA: 0x000B2D50 File Offset: 0x000B0F50
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1080181, RefRangeEnd = 1080182, XrefRangeStart = 1080181, XrefRangeEnd = 1080182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WithSyncContext(Action<Object> callback, Object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CancellationCallbackInfo.WithSyncContext>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stateForCallback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetExecutionContext);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cancellationTokenSource);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetSyncContext);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CancellationCallbackInfo.WithSyncContext.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_SynchronizationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001E1F RID: 7711 RVA: 0x000B2E14 File Offset: 0x000B1014
			// Note: this type is marked as 'beforefieldinit'.
			static WithSyncContext()
			{
				Il2CppClassPointerStore<CancellationCallbackInfo.WithSyncContext>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CancellationCallbackInfo>.NativeClassPtr, "WithSyncContext");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CancellationCallbackInfo.WithSyncContext>.NativeClassPtr);
				CancellationCallbackInfo.WithSyncContext.NativeFieldInfoPtr_TargetSyncContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CancellationCallbackInfo.WithSyncContext>.NativeClassPtr, "TargetSyncContext");
				CancellationCallbackInfo.WithSyncContext.NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_SynchronizationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CancellationCallbackInfo.WithSyncContext>.NativeClassPtr, 100667914);
			}

			// Token: 0x06001E20 RID: 7712 RVA: 0x000B2E67 File Offset: 0x000B1067
			public WithSyncContext(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700058B RID: 1419
			// (get) Token: 0x06001E21 RID: 7713 RVA: 0x000B2E70 File Offset: 0x000B1070
			// (set) Token: 0x06001E22 RID: 7714 RVA: 0x000B2EA4 File Offset: 0x000B10A4
			public unsafe SynchronizationContext TargetSyncContext
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.WithSyncContext.NativeFieldInfoPtr_TargetSyncContext);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SynchronizationContext>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CancellationCallbackInfo.WithSyncContext.NativeFieldInfoPtr_TargetSyncContext), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001D54 RID: 7508
			private static readonly IntPtr NativeFieldInfoPtr_TargetSyncContext;

			// Token: 0x04001D55 RID: 7509
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Action_1_Object_Object_ExecutionContext_CancellationTokenSource_SynchronizationContext_0;
		}
	}
}
