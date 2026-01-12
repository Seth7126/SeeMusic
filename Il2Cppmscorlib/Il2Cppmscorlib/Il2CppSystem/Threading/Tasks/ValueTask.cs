using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks.Sources;

namespace Il2CppSystem.Threading.Tasks
{
	// Token: 0x020002C1 RID: 705
	public sealed class ValueTask : ValueType
	{
		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x000C75A8 File Offset: 0x000C57A8
		public unsafe static Task CompletedTask
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1297156, RefRangeEnd = 1297157, XrefRangeStart = 1297148, XrefRangeEnd = 1297156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_get_CompletedTask_Internal_Static_get_Task_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x000C75F0 File Offset: 0x000C57F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297157, XrefRangeEnd = 1297159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(Task task)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr__ctor_Public_Void_Task_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x000C7658 File Offset: 0x000C5858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297159, XrefRangeEnd = 1297161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(IValueTaskSource source, short token)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x000C76D4 File Offset: 0x000C58D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297161, XrefRangeEnd = 1297162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTask(Object obj, short token, bool continueOnCapturedContext)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref continueOnCapturedContext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr__ctor_Private_Void_Object_Int16_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x000C7764 File Offset: 0x000C5964
		[CallerCount(0)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000C77BC File Offset: 0x000C59BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297162, XrefRangeEnd = 1297167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000C7828 File Offset: 0x000C5A28
		[CallerCount(0)]
		public unsafe bool Equals(ValueTask other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(other));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x000C789C File Offset: 0x000C5A9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1297172, RefRangeEnd = 1297174, XrefRangeStart = 1297167, XrefRangeEnd = 1297172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task AsTask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_AsTask_Public_Task_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000C78F8 File Offset: 0x000C5AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297174, XrefRangeEnd = 1297192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task GetTaskForValueTaskSource(IValueTaskSource t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_IValueTaskSource_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06002287 RID: 8839 RVA: 0x000C796C File Offset: 0x000C5B6C
		public unsafe bool IsCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297192, XrefRangeEnd = 1297199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000C79C4 File Offset: 0x000C5BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297199, XrefRangeEnd = 1297205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ThrowIfCompletedUnsuccessfully()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_ThrowIfCompletedUnsuccessfully_Internal_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000C7A0C File Offset: 0x000C5C0C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1297206, RefRangeEnd = 1297210, XrefRangeStart = 1297205, XrefRangeEnd = 1297206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTaskAwaiter GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ValueTaskAwaiter(intPtr);
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000C7A5C File Offset: 0x000C5C5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297210, XrefRangeEnd = 1297212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable ConfigureAwait(bool continueOnCapturedContext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref continueOnCapturedContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ConfiguredValueTaskAwaitable(intPtr);
			}
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000C7AC0 File Offset: 0x000C5CC0
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTask()
		{
			Il2CppClassPointerStore<ValueTask>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading.Tasks", "ValueTask");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask>.NativeClassPtr);
			ValueTask.NativeFieldInfoPtr_s_canceledTask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, "s_canceledTask");
			ValueTask.NativeFieldInfoPtr__obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, "_obj");
			ValueTask.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, "_token");
			ValueTask.NativeFieldInfoPtr__continueOnCapturedContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, "_continueOnCapturedContext");
			ValueTask.NativeMethodInfoPtr_get_CompletedTask_Internal_Static_get_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668398);
			ValueTask.NativeMethodInfoPtr__ctor_Public_Void_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668399);
			ValueTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668400);
			ValueTask.NativeMethodInfoPtr__ctor_Private_Void_Object_Int16_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668401);
			ValueTask.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668402);
			ValueTask.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668403);
			ValueTask.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668404);
			ValueTask.NativeMethodInfoPtr_AsTask_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668405);
			ValueTask.NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_IValueTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668406);
			ValueTask.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668407);
			ValueTask.NativeMethodInfoPtr_ThrowIfCompletedUnsuccessfully_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668408);
			ValueTask.NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668409);
			ValueTask.NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, 100668410);
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ValueTask(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x000C7C44 File Offset: 0x000C5E44
		public ValueTask()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask>.NativeClassPtr))
		{
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x0600228E RID: 8846 RVA: 0x000C7C58 File Offset: 0x000C5E58
		// (set) Token: 0x0600228F RID: 8847 RVA: 0x000C7C83 File Offset: 0x000C5E83
		public unsafe static Task s_canceledTask
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValueTask.NativeFieldInfoPtr_s_canceledTask, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValueTask.NativeFieldInfoPtr_s_canceledTask, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002290 RID: 8848 RVA: 0x000C7C98 File Offset: 0x000C5E98
		// (set) Token: 0x06002291 RID: 8849 RVA: 0x000C7CCC File Offset: 0x000C5ECC
		public unsafe Object _obj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__obj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__obj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002292 RID: 8850 RVA: 0x000C7CF4 File Offset: 0x000C5EF4
		// (set) Token: 0x06002293 RID: 8851 RVA: 0x000C7D1C File Offset: 0x000C5F1C
		public unsafe short _token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__token)) = value;
			}
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002294 RID: 8852 RVA: 0x000C7D40 File Offset: 0x000C5F40
		// (set) Token: 0x06002295 RID: 8853 RVA: 0x000C7D68 File Offset: 0x000C5F68
		public unsafe bool _continueOnCapturedContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__continueOnCapturedContext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.NativeFieldInfoPtr__continueOnCapturedContext)) = value;
			}
		}

		// Token: 0x0400203A RID: 8250
		private static readonly IntPtr NativeFieldInfoPtr_s_canceledTask;

		// Token: 0x0400203B RID: 8251
		private static readonly IntPtr NativeFieldInfoPtr__obj;

		// Token: 0x0400203C RID: 8252
		private static readonly IntPtr NativeFieldInfoPtr__token;

		// Token: 0x0400203D RID: 8253
		private static readonly IntPtr NativeFieldInfoPtr__continueOnCapturedContext;

		// Token: 0x0400203E RID: 8254
		private static readonly IntPtr NativeMethodInfoPtr_get_CompletedTask_Internal_Static_get_Task_0;

		// Token: 0x0400203F RID: 8255
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Task_0;

		// Token: 0x04002040 RID: 8256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0;

		// Token: 0x04002041 RID: 8257
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Object_Int16_Boolean_0;

		// Token: 0x04002042 RID: 8258
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04002043 RID: 8259
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04002044 RID: 8260
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_ValueTask_0;

		// Token: 0x04002045 RID: 8261
		private static readonly IntPtr NativeMethodInfoPtr_AsTask_Public_Task_0;

		// Token: 0x04002046 RID: 8262
		private static readonly IntPtr NativeMethodInfoPtr_GetTaskForValueTaskSource_Private_Task_IValueTaskSource_0;

		// Token: 0x04002047 RID: 8263
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x04002048 RID: 8264
		private static readonly IntPtr NativeMethodInfoPtr_ThrowIfCompletedUnsuccessfully_Internal_Void_0;

		// Token: 0x04002049 RID: 8265
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_ValueTaskAwaiter_0;

		// Token: 0x0400204A RID: 8266
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureAwait_Public_ConfiguredValueTaskAwaitable_Boolean_0;

		// Token: 0x020002C2 RID: 706
		public sealed class ValueTaskSourceAsTask : Task<VoidTaskResult>
		{
			// Token: 0x06002296 RID: 8854 RVA: 0x000C7D8C File Offset: 0x000C5F8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297137, XrefRangeEnd = 1297148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTaskSourceAsTask(IValueTaskSource source, short token)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.ValueTaskSourceAsTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06002297 RID: 8855 RVA: 0x000C7E04 File Offset: 0x000C6004
			// Note: this type is marked as 'beforefieldinit'.
			static ValueTaskSourceAsTask()
			{
				Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, "ValueTaskSourceAsTask");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr);
				ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr, "s_completionAction");
				ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr, "_source");
				ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr, "_token");
				ValueTask.ValueTaskSourceAsTask.NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr, 100668412);
			}

			// Token: 0x06002298 RID: 8856 RVA: 0x000C7E7F File Offset: 0x000C607F
			public ValueTaskSourceAsTask(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170006B3 RID: 1715
			// (get) Token: 0x06002299 RID: 8857 RVA: 0x000C7E88 File Offset: 0x000C6088
			// (set) Token: 0x0600229A RID: 8858 RVA: 0x000C7EB3 File Offset: 0x000C60B3
			public unsafe static Action<Object> s_completionAction
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr_s_completionAction, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006B4 RID: 1716
			// (get) Token: 0x0600229B RID: 8859 RVA: 0x000C7EC8 File Offset: 0x000C60C8
			// (set) Token: 0x0600229C RID: 8860 RVA: 0x000C7EFC File Offset: 0x000C60FC
			public unsafe IValueTaskSource _source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IValueTaskSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170006B5 RID: 1717
			// (get) Token: 0x0600229D RID: 8861 RVA: 0x000C7F24 File Offset: 0x000C6124
			// (set) Token: 0x0600229E RID: 8862 RVA: 0x000C7F4C File Offset: 0x000C614C
			public unsafe short _token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__token);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTask.ValueTaskSourceAsTask.NativeFieldInfoPtr__token)) = value;
				}
			}

			// Token: 0x0400204B RID: 8267
			private static readonly IntPtr NativeFieldInfoPtr_s_completionAction;

			// Token: 0x0400204C RID: 8268
			private static readonly IntPtr NativeFieldInfoPtr__source;

			// Token: 0x0400204D RID: 8269
			private static readonly IntPtr NativeFieldInfoPtr__token;

			// Token: 0x0400204E RID: 8270
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IValueTaskSource_Int16_0;

			// Token: 0x020002C3 RID: 707
			[ObfuscatedName("System.Threading.Tasks.ValueTask/ValueTaskSourceAsTask/<>c")]
			[Serializable]
			public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
			{
				// Token: 0x0600229F RID: 8863 RVA: 0x000C7F70 File Offset: 0x000C6170
				[CallerCount(2066)]
				[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
					: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x060022A0 RID: 8864 RVA: 0x000C7FBC File Offset: 0x000C61BC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1297120, XrefRangeEnd = 1297137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe void __cctor_b__4_0(Object state)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}

				// Token: 0x060022A1 RID: 8865 RVA: 0x000C8018 File Offset: 0x000C6218
				// Note: this type is marked as 'beforefieldinit'.
				static ObjectCompilerGeneratedNPrivateSealedObUnique()
				{
					Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
					ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
					ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668415);
					ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100668416);
				}

				// Token: 0x060022A2 RID: 8866 RVA: 0x0000215C File Offset: 0x0000035C
				public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x170006B6 RID: 1718
				// (get) Token: 0x060022A3 RID: 8867 RVA: 0x000C8080 File Offset: 0x000C6280
				// (set) Token: 0x060022A4 RID: 8868 RVA: 0x000C80AB File Offset: 0x000C62AB
				public unsafe static ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(ValueTask.ValueTaskSourceAsTask.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0400204F RID: 8271
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04002050 RID: 8272
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04002051 RID: 8273
				private static readonly IntPtr NativeMethodInfoPtr___cctor_b__4_0_Internal_Void_Object_0;
			}
		}
	}
}
