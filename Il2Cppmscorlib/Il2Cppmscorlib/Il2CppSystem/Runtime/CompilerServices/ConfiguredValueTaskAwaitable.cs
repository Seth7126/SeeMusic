using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.Threading.Tasks;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000568 RID: 1384
	public sealed class ConfiguredValueTaskAwaitable : ValueType
	{
		// Token: 0x060042F3 RID: 17139 RVA: 0x0016A62C File Offset: 0x0016882C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable(ValueTask value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060042F4 RID: 17140 RVA: 0x0016A698 File Offset: 0x00168898
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1297206, RefRangeEnd = 1297210, XrefRangeStart = 1297206, XrefRangeEnd = 1297210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter GetAwaiter()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter(intPtr);
		}

		// Token: 0x060042F5 RID: 17141 RVA: 0x0016A6E8 File Offset: 0x001688E8
		// Note: this type is marked as 'beforefieldinit'.
		static ConfiguredValueTaskAwaitable()
		{
			Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "ConfiguredValueTaskAwaitable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr);
			ConfiguredValueTaskAwaitable.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr, "_value");
			ConfiguredValueTaskAwaitable.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr, 100672203);
			ConfiguredValueTaskAwaitable.NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr, 100672204);
		}

		// Token: 0x060042F6 RID: 17142 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ConfiguredValueTaskAwaitable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060042F7 RID: 17143 RVA: 0x0016A754 File Offset: 0x00168954
		public ConfiguredValueTaskAwaitable()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr))
		{
		}

		// Token: 0x17000FE6 RID: 4070
		// (get) Token: 0x060042F8 RID: 17144 RVA: 0x0016A768 File Offset: 0x00168968
		// (set) Token: 0x060042F9 RID: 17145 RVA: 0x0016A79A File Offset: 0x0016899A
		public ValueTask _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable.NativeFieldInfoPtr__value);
				return new ValueTask(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04003825 RID: 14373
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x04003826 RID: 14374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0;

		// Token: 0x04003827 RID: 14375
		private static readonly IntPtr NativeMethodInfoPtr_GetAwaiter_Public_ConfiguredValueTaskAwaiter_0;

		// Token: 0x02000569 RID: 1385
		public sealed class ConfiguredValueTaskAwaiter : ValueType
		{
			// Token: 0x060042FA RID: 17146 RVA: 0x0016A7D0 File Offset: 0x001689D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ConfiguredValueTaskAwaiter(ValueTask value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x17000FE8 RID: 4072
			// (get) Token: 0x060042FB RID: 17147 RVA: 0x0016A83C File Offset: 0x00168A3C
			public unsafe bool IsCompleted
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336196, XrefRangeEnd = 1336200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060042FC RID: 17148 RVA: 0x0016A894 File Offset: 0x00168A94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336200, XrefRangeEnd = 1336204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void GetResult()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060042FD RID: 17149 RVA: 0x0016A8DC File Offset: 0x00168ADC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1336204, XrefRangeEnd = 1336216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UnsafeOnCompleted(Action continuation)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(continuation);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060042FE RID: 17150 RVA: 0x0016A93C File Offset: 0x00168B3C
			// Note: this type is marked as 'beforefieldinit'.
			static ConfiguredValueTaskAwaiter()
			{
				Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable>.NativeClassPtr, "ConfiguredValueTaskAwaiter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr);
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, "_value");
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672205);
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672206);
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_GetResult_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672207);
				ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr, 100672208);
			}

			// Token: 0x060042FF RID: 17151 RVA: 0x00007B0B File Offset: 0x00005D0B
			public ConfiguredValueTaskAwaiter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06004300 RID: 17152 RVA: 0x0016A9CB File Offset: 0x00168BCB
			public ConfiguredValueTaskAwaiter()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter>.NativeClassPtr))
			{
			}

			// Token: 0x17000FE7 RID: 4071
			// (get) Token: 0x06004301 RID: 17153 RVA: 0x0016A9E0 File Offset: 0x00168BE0
			// (set) Token: 0x06004302 RID: 17154 RVA: 0x0016AA12 File Offset: 0x00168C12
			public ValueTask _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value);
					return new ValueTask(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConfiguredValueTaskAwaitable.ConfiguredValueTaskAwaiter.NativeFieldInfoPtr__value), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTask>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04003828 RID: 14376
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x04003829 RID: 14377
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ValueTask_0;

			// Token: 0x0400382A RID: 14378
			private static readonly IntPtr NativeMethodInfoPtr_get_IsCompleted_Public_get_Boolean_0;

			// Token: 0x0400382B RID: 14379
			private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_Void_0;

			// Token: 0x0400382C RID: 14380
			private static readonly IntPtr NativeMethodInfoPtr_UnsafeOnCompleted_Public_Virtual_Final_New_Void_Action_0;
		}
	}
}
