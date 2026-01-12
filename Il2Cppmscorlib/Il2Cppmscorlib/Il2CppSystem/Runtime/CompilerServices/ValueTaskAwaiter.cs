using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000584 RID: 1412
	public sealed class ValueTaskAwaiter : ValueType
	{
		// Token: 0x06004382 RID: 17282 RVA: 0x0016C8FC File Offset: 0x0016AAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ValueTaskAwaiter(ValueTask value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x06004383 RID: 17283 RVA: 0x0016C968 File Offset: 0x0016AB68
		public unsafe bool IsCompleted
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336316, XrefRangeEnd = 1336320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004384 RID: 17284 RVA: 0x0016C9C0 File Offset: 0x0016ABC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336320, XrefRangeEnd = 1336324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004385 RID: 17285 RVA: 0x0016CA08 File Offset: 0x0016AC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336324, XrefRangeEnd = 1336333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnsafeOnCompleted(Action continuation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004386 RID: 17286 RVA: 0x0016CA68 File Offset: 0x0016AC68
		// Note: this type is marked as 'beforefieldinit'.
		static ValueTaskAwaiter()
		{
			Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ValueTaskAwaiter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr);
			ValueTaskAwaiter.NativeFieldInfoPtr_s_invokeActionDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, "s_invokeActionDelegate");
			ValueTaskAwaiter.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, "_value");
			ValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, 100672255);
			ValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, 100672256);
			ValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, 100672257);
			ValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, 100672258);
		}

		// Token: 0x06004387 RID: 17287 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ValueTaskAwaiter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004388 RID: 17288 RVA: 0x0016CB10 File Offset: 0x0016AD10
		public ValueTaskAwaiter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr))
		{
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06004389 RID: 17289 RVA: 0x0016CB24 File Offset: 0x0016AD24
		// (set) Token: 0x0600438A RID: 17290 RVA: 0x0016CB4F File Offset: 0x0016AD4F
		public unsafe static Action<Object> s_invokeActionDelegate
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ValueTaskAwaiter.NativeFieldInfoPtr_s_invokeActionDelegate, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ValueTaskAwaiter.NativeFieldInfoPtr_s_invokeActionDelegate, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001005 RID: 4101
		// (get) Token: 0x0600438B RID: 17291 RVA: 0x0016CB64 File Offset: 0x0016AD64
		// (set) Token: 0x0600438C RID: 17292 RVA: 0x0016CB96 File Offset: 0x0016AD96
		public ValueTask _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTaskAwaiter.NativeFieldInfoPtr__value);
				return new ValueTask(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ValueTaskAwaiter.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04003868 RID: 14440
		private static readonly IntPtr NativeFieldInfoPtr_s_invokeActionDelegate;

		// Token: 0x04003869 RID: 14441
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x0400386A RID: 14442
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0;

		// Token: 0x0400386B RID: 14443
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

		// Token: 0x0400386C RID: 14444
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Void_0;

		// Token: 0x0400386D RID: 14445
		private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;

		// Token: 0x02000585 RID: 1413
		[ObfuscatedName("System.Runtime.CompilerServices.ValueTaskAwaiter/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x0600438D RID: 17293 RVA: 0x0016CBCC File Offset: 0x0016ADCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600438E RID: 17294 RVA: 0x0016CC18 File Offset: 0x0016AE18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336313, XrefRangeEnd = 1336316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __cctor_b__9_0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600438F RID: 17295 RVA: 0x0016CC74 File Offset: 0x0016AE74
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ValueTaskAwaiter>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100672261);
				ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100672262);
			}

			// Token: 0x06004390 RID: 17296 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17001007 RID: 4103
			// (get) Token: 0x06004391 RID: 17297 RVA: 0x0016CCDC File Offset: 0x0016AEDC
			// (set) Token: 0x06004392 RID: 17298 RVA: 0x0016CD07 File Offset: 0x0016AF07
			public unsafe static ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ValueTaskAwaiter.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400386E RID: 14446
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400386F RID: 14447
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04003870 RID: 14448
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__9_0_Internal_Void_Object_0;
		}
	}
}
