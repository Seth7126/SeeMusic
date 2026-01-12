using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000586 RID: 1414
	public sealed class ValueTaskAwaiter<TResult> : ValueType
	{
		// Token: 0x06004393 RID: 17299 RVA: 0x0016CD1C File Offset: 0x0016AF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTaskAwaiter(ValueTask<TResult> value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06004394 RID: 17300 RVA: 0x0016CD88 File Offset: 0x0016AF88
		public unsafe bool IsCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004395 RID: 17301 RVA: 0x0016CDE0 File Offset: 0x0016AFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TResult GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_GetResult_Public_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
		}

		// Token: 0x06004396 RID: 17302 RVA: 0x0016CE34 File Offset: 0x0016B034
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336333, XrefRangeEnd = 1336341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnsafeOnCompleted(Action continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004397 RID: 17303 RVA: 0x0016CE94 File Offset: 0x0016B094
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTaskAwaiter()
		{
			Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ValueTaskAwaiter`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr);
			ValueTaskAwaiter<TResult>.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr, "_value");
			ValueTaskAwaiter<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr, 100672263);
			ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr, 100672264);
			ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_GetResult_Public_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr, 100672265);
			ValueTaskAwaiter<TResult>.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr, 100672266);
		}

		// Token: 0x06004398 RID: 17304 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ValueTaskAwaiter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004399 RID: 17305 RVA: 0x0016CF63 File Offset: 0x0016B163
		public ValueTaskAwaiter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTaskAwaiter<TResult>>.NativeClassPtr))
		{
		}

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x0016CF78 File Offset: 0x0016B178
		// (set) Token: 0x0600439B RID: 17307 RVA: 0x0016CFAA File Offset: 0x0016B1AA
		public ValueTask<TResult> _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTaskAwaiter<TResult>.NativeFieldInfoPtr__value);
				return new ValueTask<TResult>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTaskAwaiter<TResult>.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04003871 RID: 14449
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04003872 RID: 14450
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0;

		// Token: 0x04003873 RID: 14451
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x04003874 RID: 14452
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_TResult_0;

		// Token: 0x04003875 RID: 14453
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;
	}
}
