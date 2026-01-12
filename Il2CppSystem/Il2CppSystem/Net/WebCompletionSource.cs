using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.ExceptionServices;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Net
{
	// Token: 0x02000211 RID: 529
	public class WebCompletionSource<T> : Object
	{
		// Token: 0x06001F47 RID: 8007 RVA: 0x0009DB48 File Offset: 0x0009BD48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 599520, RefRangeEnd = 599526, XrefRangeStart = 599515, XrefRangeEnd = 599520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WebCompletionSource(bool runAsync = true)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref runAsync;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001F48 RID: 8008 RVA: 0x0009DBA8 File Offset: 0x0009BDA8
		public unsafe WebCompletionSource<T>.Result CurrentResult
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_get_CurrentResult_Internal_get_Result_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<T>.Result>(intPtr3) : null;
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001F49 RID: 8009 RVA: 0x0009DC00 File Offset: 0x0009BE00
		public unsafe Task Task
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 599527, RefRangeEnd = 599529, XrefRangeStart = 599526, XrefRangeEnd = 599527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_get_Task_Internal_get_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x0009DC58 File Offset: 0x0009BE58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599532, RefRangeEnd = 599533, XrefRangeStart = 599529, XrefRangeEnd = 599532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCompleted(T argument)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = argument;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref argument;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x0009DD00 File Offset: 0x0009BF00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 599536, RefRangeEnd = 599540, XrefRangeStart = 599533, XrefRangeEnd = 599536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCompleted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F4C RID: 8012 RVA: 0x0009DD50 File Offset: 0x0009BF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599540, XrefRangeEnd = 599548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCanceled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x0009DDA0 File Offset: 0x0009BFA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 599552, RefRangeEnd = 599555, XrefRangeStart = 599548, XrefRangeEnd = 599552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetCanceled(OperationCanceledException error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_OperationCanceledException_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x0009DE08 File Offset: 0x0009C008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 599559, RefRangeEnd = 599562, XrefRangeStart = 599555, XrefRangeEnd = 599559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySetException(Exception error)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_TrySetException_Public_Boolean_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x0009DE70 File Offset: 0x0009C070
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 599564, RefRangeEnd = 599565, XrefRangeStart = 599562, XrefRangeEnd = 599564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowOnError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_ThrowOnError_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0009DEB4 File Offset: 0x0009C0B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599565, XrefRangeEnd = 599571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> WaitForCompletion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.NativeMethodInfoPtr_WaitForCompletion_Public_Task_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x0009DF0C File Offset: 0x0009C10C
		// Note: this type is marked as 'beforefieldinit'.
		static WebCompletionSource()
		{
			Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("System.dll", "System.Net", "WebCompletionSource`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr);
			WebCompletionSource<T>.NativeFieldInfoPtr_completion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, "completion");
			WebCompletionSource<T>.NativeFieldInfoPtr_currentResult = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, "currentResult");
			WebCompletionSource<T>.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667147);
			WebCompletionSource<T>.NativeMethodInfoPtr_get_CurrentResult_Internal_get_Result_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667148);
			WebCompletionSource<T>.NativeMethodInfoPtr_get_Task_Internal_get_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667149);
			WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667150);
			WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667151);
			WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667152);
			WebCompletionSource<T>.NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_OperationCanceledException_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667153);
			WebCompletionSource<T>.NativeMethodInfoPtr_TrySetException_Public_Boolean_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667154);
			WebCompletionSource<T>.NativeMethodInfoPtr_ThrowOnError_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667155);
			WebCompletionSource<T>.NativeMethodInfoPtr_WaitForCompletion_Public_Task_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, 100667156);
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x0000257C File Offset: 0x0000077C
		public WebCompletionSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x0009E068 File Offset: 0x0009C268
		// (set) Token: 0x06001F54 RID: 8020 RVA: 0x0009E09C File Offset: 0x0009C29C
		public unsafe TaskCompletionSource<WebCompletionSource<T>.Result> completion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.NativeFieldInfoPtr_completion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<WebCompletionSource<T>.Result>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.NativeFieldInfoPtr_completion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x0009E0C4 File Offset: 0x0009C2C4
		// (set) Token: 0x06001F56 RID: 8022 RVA: 0x0009E0F8 File Offset: 0x0009C2F8
		public unsafe WebCompletionSource<T>.Result currentResult
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.NativeFieldInfoPtr_currentResult);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<T>.Result>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.NativeFieldInfoPtr_currentResult), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040018F8 RID: 6392
		private static readonly IntPtr NativeFieldInfoPtr_completion;

		// Token: 0x040018F9 RID: 6393
		private static readonly IntPtr NativeFieldInfoPtr_currentResult;

		// Token: 0x040018FA RID: 6394
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x040018FB RID: 6395
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentResult_Internal_get_Result_T_0;

		// Token: 0x040018FC RID: 6396
		private static readonly IntPtr NativeMethodInfoPtr_get_Task_Internal_get_Task_0;

		// Token: 0x040018FD RID: 6397
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_T_0;

		// Token: 0x040018FE RID: 6398
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCompleted_Public_Boolean_0;

		// Token: 0x040018FF RID: 6399
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_0;

		// Token: 0x04001900 RID: 6400
		private static readonly IntPtr NativeMethodInfoPtr_TrySetCanceled_Public_Boolean_OperationCanceledException_0;

		// Token: 0x04001901 RID: 6401
		private static readonly IntPtr NativeMethodInfoPtr_TrySetException_Public_Boolean_Exception_0;

		// Token: 0x04001902 RID: 6402
		private static readonly IntPtr NativeMethodInfoPtr_ThrowOnError_Public_Void_0;

		// Token: 0x04001903 RID: 6403
		private static readonly IntPtr NativeMethodInfoPtr_WaitForCompletion_Public_Task_1_T_0;

		// Token: 0x02000212 RID: 530
		public enum Status
		{
			// Token: 0x04001905 RID: 6405
			Running,
			// Token: 0x04001906 RID: 6406
			Completed,
			// Token: 0x04001907 RID: 6407
			Canceled,
			// Token: 0x04001908 RID: 6408
			Faulted
		}

		// Token: 0x02000213 RID: 531
		public class Result : Object
		{
			// Token: 0x170009C6 RID: 2502
			// (get) Token: 0x06001F57 RID: 8023 RVA: 0x0009E120 File Offset: 0x0009C320
			public unsafe WebCompletionSource<T>.Status Status
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Status_Public_get_Status_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170009C7 RID: 2503
			// (get) Token: 0x06001F58 RID: 8024 RVA: 0x0009E170 File Offset: 0x0009C370
			public unsafe bool Success
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 599488, RefRangeEnd = 599489, XrefRangeStart = 599488, XrefRangeEnd = 599488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170009C8 RID: 2504
			// (get) Token: 0x06001F59 RID: 8025 RVA: 0x0009E1C0 File Offset: 0x0009C3C0
			public unsafe ExceptionDispatchInfo Error
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr3) : null;
				}
			}

			// Token: 0x170009C9 RID: 2505
			// (get) Token: 0x06001F5A RID: 8026 RVA: 0x0009E218 File Offset: 0x0009C418
			public unsafe T Argument
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Argument_Public_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06001F5B RID: 8027 RVA: 0x0009E268 File Offset: 0x0009C468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599489, XrefRangeEnd = 599491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Result(T argument)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = argument;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref argument;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr__ctor_Public_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				}
			}

			// Token: 0x06001F5C RID: 8028 RVA: 0x0009E308 File Offset: 0x0009C508
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 556177, RefRangeEnd = 556179, XrefRangeStart = 556177, XrefRangeEnd = 556179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Result(WebCompletionSource<T>.Status state, ExceptionDispatchInfo error)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref state;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(error);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>.Result.NativeMethodInfoPtr__ctor_Public_Void_Status_T_ExceptionDispatchInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F5D RID: 8029 RVA: 0x0009E380 File Offset: 0x0009C580
			// Note: this type is marked as 'beforefieldinit'.
			static Result()
			{
				Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, "Result"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr);
				WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_Status_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, "<Status>k__BackingField");
				WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, "<Error>k__BackingField");
				WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, "<Argument>k__BackingField");
				WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Status_Public_get_Status_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667157);
				WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667158);
				WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667159);
				WebCompletionSource<T>.Result.NativeMethodInfoPtr_get_Argument_Public_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667160);
				WebCompletionSource<T>.Result.NativeMethodInfoPtr__ctor_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667161);
				WebCompletionSource<T>.Result.NativeMethodInfoPtr__ctor_Public_Void_Status_T_ExceptionDispatchInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>.Result>.NativeClassPtr, 100667162);
			}

			// Token: 0x06001F5E RID: 8030 RVA: 0x0000257C File Offset: 0x0000077C
			public Result(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170009C3 RID: 2499
			// (get) Token: 0x06001F5F RID: 8031 RVA: 0x0009E49C File Offset: 0x0009C69C
			// (set) Token: 0x06001F60 RID: 8032 RVA: 0x0009E4C4 File Offset: 0x0009C6C4
			public unsafe WebCompletionSource<T>.Status field_Private_Status_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_Status_T_0);
					return *intPtr;
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_Status_T_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<WebCompletionSource<T>.Status>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170009C4 RID: 2500
			// (get) Token: 0x06001F61 RID: 8033 RVA: 0x0009E4F8 File Offset: 0x0009C6F8
			// (set) Token: 0x06001F62 RID: 8034 RVA: 0x0009E52C File Offset: 0x0009C72C
			public unsafe ExceptionDispatchInfo field_Private_ExceptionDispatchInfo_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionDispatchInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009C5 RID: 2501
			// (get) Token: 0x06001F63 RID: 8035 RVA: 0x0009E554 File Offset: 0x0009C754
			// (set) Token: 0x06001F64 RID: 8036 RVA: 0x0009E580 File Offset: 0x0009C780
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>.Result.NativeFieldInfoPtr_field_Private_T_0);
					Type typeFromHandle = typeof(T);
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

			// Token: 0x04001909 RID: 6409
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Status_T_0;

			// Token: 0x0400190A RID: 6410
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExceptionDispatchInfo_0;

			// Token: 0x0400190B RID: 6411
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x0400190C RID: 6412
			private static readonly IntPtr NativeMethodInfoPtr_get_Status_Public_get_Status_T_0;

			// Token: 0x0400190D RID: 6413
			private static readonly IntPtr NativeMethodInfoPtr_get_Success_Public_get_Boolean_0;

			// Token: 0x0400190E RID: 6414
			private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_get_ExceptionDispatchInfo_0;

			// Token: 0x0400190F RID: 6415
			private static readonly IntPtr NativeMethodInfoPtr_get_Argument_Public_get_T_0;

			// Token: 0x04001910 RID: 6416
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_T_0;

			// Token: 0x04001911 RID: 6417
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Status_T_ExceptionDispatchInfo_0;
		}

		// Token: 0x02000214 RID: 532
		[ObfuscatedName("System.Net.WebCompletionSource`1/<WaitForCompletion>d__15")]
		public sealed class _WaitForCompletion_d__15 : ValueType
		{
			// Token: 0x06001F65 RID: 8037 RVA: 0x0009E63C File Offset: 0x0009C83C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599491, XrefRangeEnd = 599510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>._WaitForCompletion_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001F66 RID: 8038 RVA: 0x0009E684 File Offset: 0x0009C884
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 599510, XrefRangeEnd = 599515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WebCompletionSource<T>._WaitForCompletion_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001F67 RID: 8039 RVA: 0x0009E6E4 File Offset: 0x0009C8E4
			// Note: this type is marked as 'beforefieldinit'.
			static _WaitForCompletion_d__15()
			{
				Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WebCompletionSource<T>>.NativeClassPtr, "<WaitForCompletion>d__15"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr);
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, "<>1__state");
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, "<>t__builder");
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_WebCompletionSource_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, "<>4__this");
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, "<>u__1");
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, 100667163);
				WebCompletionSource<T>._WaitForCompletion_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr, 100667164);
			}

			// Token: 0x06001F68 RID: 8040 RVA: 0x000042F3 File Offset: 0x000024F3
			public _WaitForCompletion_d__15(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001F69 RID: 8041 RVA: 0x0009E7C2 File Offset: 0x0009C9C2
			public _WaitForCompletion_d__15()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WebCompletionSource<T>._WaitForCompletion_d__15>.NativeClassPtr))
			{
			}

			// Token: 0x170009CA RID: 2506
			// (get) Token: 0x06001F6A RID: 8042 RVA: 0x0009E7D4 File Offset: 0x0009C9D4
			// (set) Token: 0x06001F6B RID: 8043 RVA: 0x0009E7FC File Offset: 0x0009C9FC
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170009CB RID: 2507
			// (get) Token: 0x06001F6C RID: 8044 RVA: 0x0009E820 File Offset: 0x0009CA20
			// (set) Token: 0x06001F6D RID: 8045 RVA: 0x0009E854 File Offset: 0x0009CA54
			public unsafe AsyncTaskMethodBuilder<T> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009CC RID: 2508
			// (get) Token: 0x06001F6E RID: 8046 RVA: 0x0009E87C File Offset: 0x0009CA7C
			// (set) Token: 0x06001F6F RID: 8047 RVA: 0x0009E8B0 File Offset: 0x0009CAB0
			public unsafe WebCompletionSource<T> field_Public_WebCompletionSource_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_WebCompletionSource_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WebCompletionSource<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr_field_Public_WebCompletionSource_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170009CD RID: 2509
			// (get) Token: 0x06001F70 RID: 8048 RVA: 0x0009E8D8 File Offset: 0x0009CAD8
			// (set) Token: 0x06001F71 RID: 8049 RVA: 0x0009E90C File Offset: 0x0009CB0C
			public unsafe ConfiguredTaskAwaitable<WebCompletionSource<T>.Result>.ConfiguredTaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfiguredTaskAwaitable<WebCompletionSource<T>.Result>.ConfiguredTaskAwaiter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WebCompletionSource<T>._WaitForCompletion_d__15.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001912 RID: 6418
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04001913 RID: 6419
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04001914 RID: 6420
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_WebCompletionSource_1_T_0;

			// Token: 0x04001915 RID: 6421
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04001916 RID: 6422
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04001917 RID: 6423
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
