using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks.Sources;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002C4 RID: 708
	public sealed class ValueTask<TResult> : ValueType
	{
		// Token: 0x060022A5 RID: 8869 RVA: 0x000C80C0 File Offset: 0x000C62C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297230, XrefRangeEnd = 1297231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(TResult result)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr))
		{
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060022A6 RID: 8870 RVA: 0x000C8168 File Offset: 0x000C6368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297231, XrefRangeEnd = 1297233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(Task<TResult> task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Task_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000C81D0 File Offset: 0x000C63D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297233, XrefRangeEnd = 1297235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(IValueTaskSource<TResult> source, short token)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022A8 RID: 8872 RVA: 0x000C824C File Offset: 0x000C644C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297235, XrefRangeEnd = 1297236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(Object obj, TResult result, short token, bool continueOnCapturedContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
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
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continueOnCapturedContext;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr__ctor_Private_Void_Object_TResult_Int16_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060022A9 RID: 8873 RVA: 0x000C8330 File Offset: 0x000C6530
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060022AA RID: 8874 RVA: 0x000C8388 File Offset: 0x000C6588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297236, XrefRangeEnd = 1297243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000C83F4 File Offset: 0x000C65F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297243, XrefRangeEnd = 1297245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(ValueTask<TResult> other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000C8468 File Offset: 0x000C6668
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1297247, RefRangeEnd = 1297248, XrefRangeStart = 1297245, XrefRangeEnd = 1297247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> AsTask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_AsTask_Public_Task_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000C84C4 File Offset: 0x000C66C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297248, XrefRangeEnd = 1297256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TResult> GetTaskForValueTaskSource(IValueTaskSource<TResult> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_1_TResult_IValueTaskSource_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr3) : null;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x000C8538 File Offset: 0x000C6738
		public unsafe bool IsCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297256, XrefRangeEnd = 1297262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060022AF RID: 8879 RVA: 0x000C8590 File Offset: 0x000C6790
		public unsafe bool IsCompletedSuccessfully
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297262, XrefRangeEnd = 1297268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060022B0 RID: 8880 RVA: 0x000C85E8 File Offset: 0x000C67E8
		public unsafe TResult Result
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1297276, RefRangeEnd = 1297288, XrefRangeStart = 1297268, XrefRangeEnd = 1297276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_get_Result_Public_get_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000C863C File Offset: 0x000C683C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297288, XrefRangeEnd = 1297290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTaskAwaiter<TResult> GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTaskAwaiter<TResult>(intPtr);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000C868C File Offset: 0x000C688C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297290, XrefRangeEnd = 1297294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable<TResult> ConfigureAwait(bool continueOnCapturedContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continueOnCapturedContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_1_TResult_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConfiguredValueTaskAwaitable<TResult>(intPtr);
			}
		}

		// Token: 0x060022B3 RID: 8883 RVA: 0x000C86F0 File Offset: 0x000C68F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297294, XrefRangeEnd = 1297298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060022B4 RID: 8884 RVA: 0x000C8740 File Offset: 0x000C6940
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTask()
		{
			Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ValueTask`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr);
			ValueTask<TResult>.NativeFieldInfoPtr_s_canceledTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "s_canceledTask");
			ValueTask<TResult>.NativeFieldInfoPtr__obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "_obj");
			ValueTask<TResult>.NativeFieldInfoPtr__result = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "_result");
			ValueTask<TResult>.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "_token");
			ValueTask<TResult>.NativeFieldInfoPtr__continueOnCapturedContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "_continueOnCapturedContext");
			ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668417);
			ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668418);
			ValueTask<TResult>.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668419);
			ValueTask<TResult>.NativeMethodInfoPtr__ctor_Private_Void_Object_TResult_Int16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668420);
			ValueTask<TResult>.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668421);
			ValueTask<TResult>.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668422);
			ValueTask<TResult>.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668423);
			ValueTask<TResult>.NativeMethodInfoPtr_AsTask_Public_Task_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668424);
			ValueTask<TResult>.NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_1_TResult_IValueTaskSource_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668425);
			ValueTask<TResult>.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668426);
			ValueTask<TResult>.NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668427);
			ValueTask<TResult>.NativeMethodInfoPtr_get_Result_Public_get_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668428);
			ValueTask<TResult>.NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668429);
			ValueTask<TResult>.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_1_TResult_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668430);
			ValueTask<TResult>.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, 100668431);
		}

		// Token: 0x060022B5 RID: 8885 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ValueTask(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060022B6 RID: 8886 RVA: 0x000C893B File Offset: 0x000C6B3B
		public ValueTask()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr))
		{
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060022B7 RID: 8887 RVA: 0x000C8950 File Offset: 0x000C6B50
		// (set) Token: 0x060022B8 RID: 8888 RVA: 0x000C897B File Offset: 0x000C6B7B
		public unsafe static Task<TResult> s_canceledTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValueTask<TResult>.NativeFieldInfoPtr_s_canceledTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<TResult>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValueTask<TResult>.NativeFieldInfoPtr_s_canceledTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060022B9 RID: 8889 RVA: 0x000C8990 File Offset: 0x000C6B90
		// (set) Token: 0x060022BA RID: 8890 RVA: 0x000C89C4 File Offset: 0x000C6BC4
		public unsafe Object _obj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__obj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__obj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060022BB RID: 8891 RVA: 0x000C89EC File Offset: 0x000C6BEC
		// (set) Token: 0x060022BC RID: 8892 RVA: 0x000C8A18 File Offset: 0x000C6C18
		public unsafe TResult _result
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__result);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__result);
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

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060022BD RID: 8893 RVA: 0x000C8AD4 File Offset: 0x000C6CD4
		// (set) Token: 0x060022BE RID: 8894 RVA: 0x000C8AFC File Offset: 0x000C6CFC
		public unsafe short _token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__token)) = value;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060022BF RID: 8895 RVA: 0x000C8B20 File Offset: 0x000C6D20
		// (set) Token: 0x060022C0 RID: 8896 RVA: 0x000C8B48 File Offset: 0x000C6D48
		public unsafe bool _continueOnCapturedContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__continueOnCapturedContext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.NativeFieldInfoPtr__continueOnCapturedContext)) = value;
			}
		}

		// Token: 0x04002052 RID: 8274
		private static readonly IntPtr NativeFieldInfoPtr_s_canceledTask;

		// Token: 0x04002053 RID: 8275
		private static readonly IntPtr NativeFieldInfoPtr__obj;

		// Token: 0x04002054 RID: 8276
		private static readonly IntPtr NativeFieldInfoPtr__result;

		// Token: 0x04002055 RID: 8277
		private static readonly IntPtr NativeFieldInfoPtr__token;

		// Token: 0x04002056 RID: 8278
		private static readonly IntPtr NativeFieldInfoPtr__continueOnCapturedContext;

		// Token: 0x04002057 RID: 8279
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TResult_0;

		// Token: 0x04002058 RID: 8280
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Task_1_TResult_0;

		// Token: 0x04002059 RID: 8281
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0;

		// Token: 0x0400205A RID: 8282
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_TResult_Int16_Boolean_0;

		// Token: 0x0400205B RID: 8283
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400205C RID: 8284
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400205D RID: 8285
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_1_TResult_0;

		// Token: 0x0400205E RID: 8286
		private static readonly IntPtr NativeMethodInfoPtr_AsTask_Public_Task_1_TResult_0;

		// Token: 0x0400205F RID: 8287
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_1_TResult_IValueTaskSource_1_TResult_0;

		// Token: 0x04002060 RID: 8288
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x04002061 RID: 8289
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompletedSuccessfully_Public_get_Boolean_0;

		// Token: 0x04002062 RID: 8290
		private static readonly IntPtr NativeMethodInfoPtr_get_Result_Public_get_TResult_0;

		// Token: 0x04002063 RID: 8291
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_1_TResult_0;

		// Token: 0x04002064 RID: 8292
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_1_TResult_Boolean_0;

		// Token: 0x04002065 RID: 8293
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x020002C5 RID: 709
		public sealed class ValueTaskSourceAsTask : Task<TResult>
		{
			// Token: 0x060022C1 RID: 8897 RVA: 0x000C8B6C File Offset: 0x000C6D6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297224, XrefRangeEnd = 1297230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTaskSourceAsTask(IValueTaskSource<TResult> source, short token)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.ValueTaskSourceAsTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060022C2 RID: 8898 RVA: 0x000C8BE4 File Offset: 0x000C6DE4
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTaskSourceAsTask()
			{
				Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, "ValueTaskSourceAsTask"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr);
				ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr, "s_completionAction");
				ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr, "_source");
				ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr, "_token");
				ValueTask<TResult>.ValueTaskSourceAsTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr, 100668432);
			}

			// Token: 0x060022C3 RID: 8899 RVA: 0x000C8C9A File Offset: 0x000C6E9A
			public ValueTaskSourceAsTask(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006BF RID: 1727
			// (get) Token: 0x060022C4 RID: 8900 RVA: 0x000C8CA4 File Offset: 0x000C6EA4
			// (set) Token: 0x060022C5 RID: 8901 RVA: 0x000C8CCF File Offset: 0x000C6ECF
			public unsafe static Action<Object> s_completionAction
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006C0 RID: 1728
			// (get) Token: 0x060022C6 RID: 8902 RVA: 0x000C8CE4 File Offset: 0x000C6EE4
			// (set) Token: 0x060022C7 RID: 8903 RVA: 0x000C8D18 File Offset: 0x000C6F18
			public unsafe IValueTaskSource<TResult> _source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IValueTaskSource<TResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006C1 RID: 1729
			// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000C8D40 File Offset: 0x000C6F40
			// (set) Token: 0x060022C9 RID: 8905 RVA: 0x000C8D68 File Offset: 0x000C6F68
			public unsafe short _token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__token);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask<TResult>.ValueTaskSourceAsTask.NativeFieldInfoPtr__token)) = value;
				}
			}

			// Token: 0x04002066 RID: 8294
			private static readonly IntPtr NativeFieldInfoPtr_s_completionAction;

			// Token: 0x04002067 RID: 8295
			private static readonly IntPtr NativeFieldInfoPtr__source;

			// Token: 0x04002068 RID: 8296
			private static readonly IntPtr NativeFieldInfoPtr__token;

			// Token: 0x04002069 RID: 8297
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_1_TResult_Int16_0;

			// Token: 0x020002C6 RID: 710
			[ObfuscatedName("System.Threading.Tasks.ValueTask`1/ValueTaskSourceAsTask/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealed1TRUnique : Object
			{
				// Token: 0x060022CA RID: 8906 RVA: 0x000C8D8C File Offset: 0x000C6F8C
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealed1TRUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060022CB RID: 8907 RVA: 0x000C8DD8 File Offset: 0x000C6FD8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297212, XrefRangeEnd = 1297224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __cctor_b__4_0(Object state)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060022CC RID: 8908 RVA: 0x000C8E34 File Offset: 0x000C7034
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealed1TRUnique()
				{
					Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr);
					ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr, "<>9");
					ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr, 100668435);
					ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>.NativeClassPtr, 100668436);
				}

				// Token: 0x060022CD RID: 8909 RVA: 0x0000215C File Offset: 0x0000035C
				public ObjectCompilerGeneratedNPrivateSealed1TRUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006C2 RID: 1730
				// (get) Token: 0x060022CE RID: 8910 RVA: 0x000C8ED8 File Offset: 0x000C70D8
				// (set) Token: 0x060022CF RID: 8911 RVA: 0x000C8F03 File Offset: 0x000C7103
				public unsafe static ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ValueTask<TResult>.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealed1TRUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400206A RID: 8298
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x0400206B RID: 8299
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x0400206C RID: 8300
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0;
			}
		}
	}
}
