using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200056A RID: 1386
	public sealed class ConfiguredValueTaskAwaitable<TResult> : ValueType
	{
		// Token: 0x06004303 RID: 17155 RVA: 0x0016AA48 File Offset: 0x00168C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable(ValueTask<TResult> value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004304 RID: 17156 RVA: 0x0016AAB4 File Offset: 0x00168CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter(intPtr);
		}

		// Token: 0x06004305 RID: 17157 RVA: 0x0016AB04 File Offset: 0x00168D04
		// Note: this type is marked as 'beforefieldinit'.
		static ConfiguredValueTaskAwaitable()
		{
			Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ConfiguredValueTaskAwaitable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr);
			ConfiguredValueTaskAwaitable<TResult>.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr, "_value");
			ConfiguredValueTaskAwaitable<TResult>.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr, 100672209);
			ConfiguredValueTaskAwaitable<TResult>.NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr, 100672210);
		}

		// Token: 0x06004306 RID: 17158 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ConfiguredValueTaskAwaitable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004307 RID: 17159 RVA: 0x0016ABAB File Offset: 0x00168DAB
		public ConfiguredValueTaskAwaitable()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr))
		{
		}

		// Token: 0x17000FE9 RID: 4073
		// (get) Token: 0x06004308 RID: 17160 RVA: 0x0016ABC0 File Offset: 0x00168DC0
		// (set) Token: 0x06004309 RID: 17161 RVA: 0x0016ABF2 File Offset: 0x00168DF2
		public ValueTask<TResult> _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable<TResult>.NativeFieldInfoPtr__value);
				return new ValueTask<TResult>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable<TResult>.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400382D RID: 14381
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400382E RID: 14382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0;

		// Token: 0x0400382F RID: 14383
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_TResult_0;

		// Token: 0x0200056B RID: 1387
		public sealed class ConfiguredValueTaskAwaiter : ValueType
		{
			// Token: 0x0600430A RID: 17162 RVA: 0x0016AC28 File Offset: 0x00168E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConfiguredValueTaskAwaiter(ValueTask<TResult> value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000FEB RID: 4075
			// (get) Token: 0x0600430B RID: 17163 RVA: 0x0016AC94 File Offset: 0x00168E94
			public unsafe bool IsCompleted
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336216, XrefRangeEnd = 1336218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600430C RID: 17164 RVA: 0x0016ACEC File Offset: 0x00168EEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336218, XrefRangeEnd = 1336222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TResult GetResult()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_TResult_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TResult>(intPtr, false, true);
			}

			// Token: 0x0600430D RID: 17165 RVA: 0x0016AD40 File Offset: 0x00168F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336222, XrefRangeEnd = 1336231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UnsafeOnCompleted(Action continuation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600430E RID: 17166 RVA: 0x0016ADA0 File Offset: 0x00168FA0
			// Note: this type is marked as 'beforefieldinit'.
			static ConfiguredValueTaskAwaiter()
			{
				Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>>.NativeClassPtr, "ConfiguredValueTaskAwaiter"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TResult>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr);
				ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr, "_value");
				ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672211);
				ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672212);
				ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_TResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672213);
				ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672214);
			}

			// Token: 0x0600430F RID: 17167 RVA: 0x00007B0B File Offset: 0x00005D0B
			public ConfiguredValueTaskAwaiter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004310 RID: 17168 RVA: 0x0016AE6A File Offset: 0x0016906A
			public ConfiguredValueTaskAwaiter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter>.NativeClassPtr))
			{
			}

			// Token: 0x17000FEA RID: 4074
			// (get) Token: 0x06004311 RID: 17169 RVA: 0x0016AE7C File Offset: 0x0016907C
			// (set) Token: 0x06004312 RID: 17170 RVA: 0x0016AEAE File Offset: 0x001690AE
			public ValueTask<TResult> _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value);
					return new ValueTask<TResult>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable<TResult>.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask<TResult>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04003830 RID: 14384
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x04003831 RID: 14385
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_1_TResult_0;

			// Token: 0x04003832 RID: 14386
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

			// Token: 0x04003833 RID: 14387
			private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_TResult_0;

			// Token: 0x04003834 RID: 14388
			private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;
		}
	}
}
