using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200059F RID: 1439
	[StructLayout(2)]
	public struct YieldAwaitable
	{
		// Token: 0x0600445B RID: 17499 RVA: 0x00170754 File Offset: 0x0016E954
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe YieldAwaitable.YieldAwaiter GetAwaiter()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.NativeMethodInfoPtr_GetAwaiter_Public_YieldAwaiter_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600445C RID: 17500 RVA: 0x00170795 File Offset: 0x0016E995
		// Note: this type is marked as 'beforefieldinit'.
		static YieldAwaitable()
		{
			Il2CppClassPointerStore<YieldAwaitable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "YieldAwaitable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YieldAwaitable>.NativeClassPtr);
			YieldAwaitable.NativeMethodInfoPtr_GetAwaiter_Public_YieldAwaiter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable>.NativeClassPtr, 100672343);
		}

		// Token: 0x0600445D RID: 17501 RVA: 0x001707CE File Offset: 0x0016E9CE
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<YieldAwaitable>.NativeClassPtr, ref this));
		}

		// Token: 0x040038E7 RID: 14567
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_YieldAwaiter_0;

		// Token: 0x020005A0 RID: 1440
		[StructLayout(2)]
		public struct YieldAwaiter
		{
			// Token: 0x17001035 RID: 4149
			// (get) Token: 0x0600445E RID: 17502 RVA: 0x001707E0 File Offset: 0x0016E9E0
			public unsafe bool IsCompleted
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600445F RID: 17503 RVA: 0x00170824 File Offset: 0x0016EA24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338317, XrefRangeEnd = 1338343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UnsafeOnCompleted(Action continuation)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004460 RID: 17504 RVA: 0x00170870 File Offset: 0x0016EA70
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1338358, RefRangeEnd = 1338359, XrefRangeStart = 1338343, XrefRangeEnd = 1338358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void QueueContinuation(Action continuation, bool flowContext)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flowContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_QueueContinuation_Private_Static_Void_Action_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004461 RID: 17505 RVA: 0x001708D0 File Offset: 0x0016EAD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1338359, XrefRangeEnd = 1338363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void RunAction(Object state)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_RunAction_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06004462 RID: 17506 RVA: 0x0017091C File Offset: 0x0016EB1C
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetResult()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004463 RID: 17507 RVA: 0x00170950 File Offset: 0x0016EB50
			// Note: this type is marked as 'beforefieldinit'.
			static YieldAwaiter()
			{
				Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<YieldAwaitable>.NativeClassPtr, "YieldAwaiter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr);
				YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_waitCallbackRunAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, "s_waitCallbackRunAction");
				YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_sendOrPostCallbackRunAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, "s_sendOrPostCallbackRunAction");
				YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, 100672344);
				YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, 100672345);
				YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_QueueContinuation_Private_Static_Void_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, 100672346);
				YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_RunAction_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, 100672347);
				YieldAwaitable.YieldAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, 100672348);
			}

			// Token: 0x06004464 RID: 17508 RVA: 0x00170A07 File Offset: 0x0016EC07
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<YieldAwaitable.YieldAwaiter>.NativeClassPtr, ref this));
			}

			// Token: 0x17001033 RID: 4147
			// (get) Token: 0x06004465 RID: 17509 RVA: 0x00170A1C File Offset: 0x0016EC1C
			// (set) Token: 0x06004466 RID: 17510 RVA: 0x00170A47 File Offset: 0x0016EC47
			public unsafe static WaitCallback s_waitCallbackRunAction
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_waitCallbackRunAction, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_waitCallbackRunAction, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17001034 RID: 4148
			// (get) Token: 0x06004467 RID: 17511 RVA: 0x00170A5C File Offset: 0x0016EC5C
			// (set) Token: 0x06004468 RID: 17512 RVA: 0x00170A87 File Offset: 0x0016EC87
			public unsafe static SendOrPostCallback s_sendOrPostCallbackRunAction
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_sendOrPostCallbackRunAction, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SendOrPostCallback>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(YieldAwaitable.YieldAwaiter.NativeFieldInfoPtr_s_sendOrPostCallbackRunAction, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040038E8 RID: 14568
			private static readonly IntPtr NativeFieldInfoPtr_s_waitCallbackRunAction;

			// Token: 0x040038E9 RID: 14569
			private static readonly IntPtr NativeFieldInfoPtr_s_sendOrPostCallbackRunAction;

			// Token: 0x040038EA RID: 14570
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

			// Token: 0x040038EB RID: 14571
			private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;

			// Token: 0x040038EC RID: 14572
			private static readonly IntPtr NativeMethodInfoPtr_QueueContinuation_Private_Static_Void_Action_Boolean_0;

			// Token: 0x040038ED RID: 14573
			private static readonly IntPtr NativeMethodInfoPtr_RunAction_Private_Static_Void_Object_0;

			// Token: 0x040038EE RID: 14574
			private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Void_0;
		}
	}
}
