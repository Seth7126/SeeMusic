using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000562 RID: 1378
	public sealed class AsyncValueTaskMethodBuilder<TResult> : ValueType
	{
		// Token: 0x060042D6 RID: 17110 RVA: 0x00169D80 File Offset: 0x00167F80
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1336128, RefRangeEnd = 1336132, XrefRangeStart = 1336128, XrefRangeEnd = 1336128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AsyncValueTaskMethodBuilder<TResult> Create()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_Create_Public_Static_AsyncValueTaskMethodBuilder_1_TResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new AsyncValueTaskMethodBuilder<TResult>(intPtr);
		}

		// Token: 0x060042D7 RID: 17111 RVA: 0x00169DBC File Offset: 0x00167FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336132, XrefRangeEnd = 1336140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start<TStateMachine>(ref TStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TStateMachine>.MethodInfoStoreGeneric_Start_Public_Void_byref_TStateMachine_0.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				stateMachine = ((intPtr4 == 0) ? null : IL2CPP.PointerToValueGeneric<TStateMachine>(intPtr4, false, false));
			}
		}

		// Token: 0x060042D8 RID: 17112 RVA: 0x00169E3C File Offset: 0x0016803C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1336145, RefRangeEnd = 1336148, XrefRangeStart = 1336140, XrefRangeEnd = 1336145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060042D9 RID: 17113 RVA: 0x00169E9C File Offset: 0x0016809C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1336148, RefRangeEnd = 1336151, XrefRangeStart = 1336148, XrefRangeEnd = 1336148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetResult(TResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(TResult).IsValueType)
				{
					TResult tresult = result;
					intPtr = ((tresult is string) ? IL2CPP.ManagedStringToIl2Cpp(tresult as string) : IL2CPP.Il2CppObjectBaseToPtr(tresult as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref result;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetResult_Public_Void_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060042DA RID: 17114 RVA: 0x00169F38 File Offset: 0x00168138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336151, XrefRangeEnd = 1336157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetException_Public_Void_Exception_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000FE5 RID: 4069
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x00169F98 File Offset: 0x00168198
		public unsafe ValueTask<TResult> Task
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1336168, RefRangeEnd = 1336172, XrefRangeStart = 1336157, XrefRangeEnd = 1336168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_get_Task_Public_get_ValueTask_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTask<TResult>(intPtr);
			}
		}

		// Token: 0x060042DC RID: 17116 RVA: 0x00169FE8 File Offset: 0x001681E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336172, XrefRangeEnd = 1336196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.Il2CppObjectBaseToPtr(awaiter);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(AsyncValueTaskMethodBuilder<TAwaiter>.MethodInfoStoreGeneric_AwaitUnsafeOnCompleted_Public_Void_byref_TAwaiter_byref_TStateMachine_0<TStateMachine>.Pointer, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			awaiter = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TAwaiter>(intPtr5, false, false));
			IntPtr intPtr6 = intPtr2;
			stateMachine = ((intPtr6 == 0) ? null : IL2CPP.PointerToValueGeneric<TStateMachine>(intPtr6, false, false));
		}

		// Token: 0x060042DD RID: 17117 RVA: 0x0016A0A4 File Offset: 0x001682A4
		// Note: this type is marked as 'beforefieldinit'.
		static AsyncValueTaskMethodBuilder()
		{
			Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "AsyncValueTaskMethodBuilder`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr);
			AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__methodBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, "_methodBuilder");
			AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, "_result");
			AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__haveResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, "_haveResult");
			AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__useBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, "_useBuilder");
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_Create_Public_Static_AsyncValueTaskMethodBuilder_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672193);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_Start_Public_Void_byref_TStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672194);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672195);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetResult_Public_Void_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672196);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_SetException_Public_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672197);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_get_Task_Public_get_ValueTask_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672198);
			AsyncValueTaskMethodBuilder<TResult>.NativeMethodInfoPtr_AwaitUnsafeOnCompleted_Public_Void_byref_TAwaiter_byref_TStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr, 100672199);
		}

		// Token: 0x060042DE RID: 17118 RVA: 0x00007B0B File Offset: 0x00005D0B
		public AsyncValueTaskMethodBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060042DF RID: 17119 RVA: 0x0016A1EB File Offset: 0x001683EB
		public AsyncValueTaskMethodBuilder()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TResult>>.NativeClassPtr))
		{
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x060042E0 RID: 17120 RVA: 0x0016A200 File Offset: 0x00168400
		// (set) Token: 0x060042E1 RID: 17121 RVA: 0x0016A232 File Offset: 0x00168432
		public AsyncTaskMethodBuilder<TResult> _methodBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__methodBuilder);
				return new AsyncTaskMethodBuilder<TResult>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder<TResult>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__methodBuilder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder<TResult>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x060042E2 RID: 17122 RVA: 0x0016A268 File Offset: 0x00168468
		// (set) Token: 0x060042E3 RID: 17123 RVA: 0x0016A294 File Offset: 0x00168494
		public unsafe TResult _result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__result);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__result);
				Type typeFromHandle = typeof(TResult);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17000FE3 RID: 4067
		// (get) Token: 0x060042E4 RID: 17124 RVA: 0x0016A350 File Offset: 0x00168550
		// (set) Token: 0x060042E5 RID: 17125 RVA: 0x0016A378 File Offset: 0x00168578
		public unsafe bool _haveResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__haveResult);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__haveResult)) = value;
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x060042E6 RID: 17126 RVA: 0x0016A39C File Offset: 0x0016859C
		// (set) Token: 0x060042E7 RID: 17127 RVA: 0x0016A3C4 File Offset: 0x001685C4
		public unsafe bool _useBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__useBuilder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AsyncValueTaskMethodBuilder<TResult>.NativeFieldInfoPtr__useBuilder)) = value;
			}
		}

		// Token: 0x04003815 RID: 14357
		private static readonly IntPtr NativeFieldInfoPtr__methodBuilder;

		// Token: 0x04003816 RID: 14358
		private static readonly IntPtr NativeFieldInfoPtr__result;

		// Token: 0x04003817 RID: 14359
		private static readonly IntPtr NativeFieldInfoPtr__haveResult;

		// Token: 0x04003818 RID: 14360
		private static readonly IntPtr NativeFieldInfoPtr__useBuilder;

		// Token: 0x04003819 RID: 14361
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AsyncValueTaskMethodBuilder_1_TResult_0;

		// Token: 0x0400381A RID: 14362
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_byref_TStateMachine_0;

		// Token: 0x0400381B RID: 14363
		private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Public_Void_IAsyncStateMachine_0;

		// Token: 0x0400381C RID: 14364
		private static readonly IntPtr NativeMethodInfoPtr_SetResult_Public_Void_TResult_0;

		// Token: 0x0400381D RID: 14365
		private static readonly IntPtr NativeMethodInfoPtr_SetException_Public_Void_Exception_0;

		// Token: 0x0400381E RID: 14366
		private static readonly IntPtr NativeMethodInfoPtr_get_Task_Public_get_ValueTask_1_TResult_0;

		// Token: 0x0400381F RID: 14367
		private static readonly IntPtr NativeMethodInfoPtr_AwaitUnsafeOnCompleted_Public_Void_byref_TAwaiter_byref_TStateMachine_0;

		// Token: 0x02000563 RID: 1379
		private sealed class MethodInfoStoreGeneric_Start_Public_Void_byref_TStateMachine_0
		{
			// Token: 0x04003820 RID: 14368
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AsyncValueTaskMethodBuilder<TStateMachine>.NativeMethodInfoPtr_Start_Public_Void_byref_TStateMachine_0, Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TStateMachine>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TStateMachine>.NativeClassPtr)) }))));
		}

		// Token: 0x02000564 RID: 1380
		private sealed class MethodInfoStoreGeneric_AwaitUnsafeOnCompleted_Public_Void_byref_TAwaiter_byref_TStateMachine_0<TStateMachine>
		{
			// Token: 0x04003821 RID: 14369
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AsyncValueTaskMethodBuilder<TAwaiter>.NativeMethodInfoPtr_AwaitUnsafeOnCompleted_Public_Void_byref_TAwaiter_byref_TStateMachine_0, Il2CppClassPointerStore<AsyncValueTaskMethodBuilder<TAwaiter>>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAwaiter>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TStateMachine>.NativeClassPtr))
			}))));
		}
	}
}
