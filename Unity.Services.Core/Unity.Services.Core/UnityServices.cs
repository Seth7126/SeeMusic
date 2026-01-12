using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;

namespace Unity.Services.Core
{
	// Token: 0x02000008 RID: 8
	public static class UnityServices : Object
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000028D8 File Offset: 0x00000AD8
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002920 File Offset: 0x00000B20
		public unsafe static IUnityServices Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185405, XrefRangeEnd = 1185409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IUnityServices_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IUnityServices>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185409, XrefRangeEnd = 1185415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_IUnityServices_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000296C File Offset: 0x00000B6C
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000029B4 File Offset: 0x00000BB4
		public unsafe static TaskCompletionSource<Object> InstantiationCompletion
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185415, XrefRangeEnd = 1185419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_get_InstantiationCompletion_Internal_Static_get_TaskCompletionSource_1_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Object>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185419, XrefRangeEnd = 1185425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_set_InstantiationCompletion_Internal_Static_set_Void_TaskCompletionSource_1_Object_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002A00 File Offset: 0x00000C00
		public unsafe static ServicesInitializationState State
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1185444, RefRangeEnd = 1185445, XrefRangeStart = 1185425, XrefRangeEnd = 1185444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_get_State_Public_Static_get_ServicesInitializationState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002A44 File Offset: 0x00000C44
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002A80 File Offset: 0x00000C80
		public unsafe static string ExternalUserId
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1185449, RefRangeEnd = 1185451, XrefRangeStart = 1185445, XrefRangeEnd = 1185449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_get_ExternalUserId_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1185456, RefRangeEnd = 1185458, XrefRangeStart = 1185451, XrefRangeEnd = 1185456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_set_ExternalUserId_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002ACC File Offset: 0x00000CCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1185475, RefRangeEnd = 1185477, XrefRangeStart = 1185458, XrefRangeEnd = 1185475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task InitializeAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002B14 File Offset: 0x00000D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185477, XrefRangeEnd = 1185487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task InitializeAsync(InitializationOptions options)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_InitializationOptions_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002B74 File Offset: 0x00000D74
		// Note: this type is marked as 'beforefieldinit'.
		static UnityServices()
		{
			Il2CppClassPointerStore<UnityServices>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.dll", "Unity.Services.Core", "UnityServices");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServices>.NativeClassPtr);
			UnityServices.NativeFieldInfoPtr_field_Private_Static_IUnityServices_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, "<Instance>k__BackingField");
			UnityServices.NativeFieldInfoPtr_field_Private_Static_TaskCompletionSource_1_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, "<InstantiationCompletion>k__BackingField");
			UnityServices.NativeFieldInfoPtr_ExternalUserIdProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, "ExternalUserIdProperty");
			UnityServices.NativeMethodInfoPtr_get_Instance_Internal_Static_get_IUnityServices_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663311);
			UnityServices.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_IUnityServices_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663312);
			UnityServices.NativeMethodInfoPtr_get_InstantiationCompletion_Internal_Static_get_TaskCompletionSource_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663313);
			UnityServices.NativeMethodInfoPtr_set_InstantiationCompletion_Internal_Static_set_Void_TaskCompletionSource_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663314);
			UnityServices.NativeMethodInfoPtr_get_State_Public_Static_get_ServicesInitializationState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663315);
			UnityServices.NativeMethodInfoPtr_get_ExternalUserId_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663316);
			UnityServices.NativeMethodInfoPtr_set_ExternalUserId_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663317);
			UnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663318);
			UnityServices.NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_InitializationOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, 100663319);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000021D8 File Offset: 0x000003D8
		public UnityServices(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002C94 File Offset: 0x00000E94
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002CBF File Offset: 0x00000EBF
		public unsafe static IUnityServices field_Private_Static_IUnityServices_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityServices.NativeFieldInfoPtr_field_Private_Static_IUnityServices_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUnityServices>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityServices.NativeFieldInfoPtr_field_Private_Static_IUnityServices_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002CD4 File Offset: 0x00000ED4
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002CFF File Offset: 0x00000EFF
		public unsafe static TaskCompletionSource<Object> field_Private_Static_TaskCompletionSource_1_Object_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityServices.NativeFieldInfoPtr_field_Private_Static_TaskCompletionSource_1_Object_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskCompletionSource<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityServices.NativeFieldInfoPtr_field_Private_Static_TaskCompletionSource_1_Object_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002D14 File Offset: 0x00000F14
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002D3F File Offset: 0x00000F3F
		public unsafe static ExternalUserIdProperty ExternalUserIdProperty
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnityServices.NativeFieldInfoPtr_ExternalUserIdProperty, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExternalUserIdProperty>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnityServices.NativeFieldInfoPtr_ExternalUserIdProperty, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_IUnityServices_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_TaskCompletionSource_1_Object_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_ExternalUserIdProperty;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Internal_Static_get_IUnityServices_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_IUnityServices_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_get_InstantiationCompletion_Internal_Static_get_TaskCompletionSource_1_Object_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_set_InstantiationCompletion_Internal_Static_set_Void_TaskCompletionSource_1_Object_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Static_get_ServicesInitializationState_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_get_ExternalUserId_Public_Static_get_String_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_set_ExternalUserId_Public_Static_set_Void_String_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAsync_Public_Static_Task_InitializationOptions_0;

		// Token: 0x02000009 RID: 9
		[ObfuscatedName("Unity.Services.Core.UnityServices/<InitializeAsync>d__15")]
		public sealed class _InitializeAsync_d__15 : ValueType
		{
			// Token: 0x06000030 RID: 48 RVA: 0x00002D54 File Offset: 0x00000F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185340, XrefRangeEnd = 1185401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices._InitializeAsync_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000031 RID: 49 RVA: 0x00002D9C File Offset: 0x00000F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1185401, XrefRangeEnd = 1185405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServices._InitializeAsync_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00002DFC File Offset: 0x00000FFC
			// Note: this type is marked as 'beforefieldinit'.
			static _InitializeAsync_d__15()
			{
				Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServices>.NativeClassPtr, "<InitializeAsync>d__15");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr);
				UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, "<>1__state");
				UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, "<>t__builder");
				UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, "options");
				UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, "<>u__1");
				UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, "<>u__2");
				UnityServices._InitializeAsync_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, 100663321);
				UnityServices._InitializeAsync_d__15.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr, 100663322);
			}

			// Token: 0x06000033 RID: 51 RVA: 0x00002EB3 File Offset: 0x000010B3
			public _InitializeAsync_d__15(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000034 RID: 52 RVA: 0x00002EBC File Offset: 0x000010BC
			public _InitializeAsync_d__15()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServices._InitializeAsync_d__15>.NativeClassPtr))
			{
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000035 RID: 53 RVA: 0x00002ED0 File Offset: 0x000010D0
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00002EF8 File Offset: 0x000010F8
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000037 RID: 55 RVA: 0x00002F1C File Offset: 0x0000111C
			// (set) Token: 0x06000038 RID: 56 RVA: 0x00002F4E File Offset: 0x0000114E
			public AsyncTaskMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___t__builder);
					return new AsyncTaskMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncTaskMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000039 RID: 57 RVA: 0x00002F84 File Offset: 0x00001184
			// (set) Token: 0x0600003A RID: 58 RVA: 0x00002FB8 File Offset: 0x000011B8
			public unsafe InitializationOptions options
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_options);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitializationOptions>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr_options), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00002FE0 File Offset: 0x000011E0
			// (set) Token: 0x0600003C RID: 60 RVA: 0x00003014 File Offset: 0x00001214
			public unsafe TaskAwaiter<Object> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600003D RID: 61 RVA: 0x0000303C File Offset: 0x0000123C
			// (set) Token: 0x0600003E RID: 62 RVA: 0x0000306E File Offset: 0x0000126E
			public TaskAwaiter __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__2);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServices._InitializeAsync_d__15.NativeFieldInfoPtr___u__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000023 RID: 35
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000024 RID: 36
			private static readonly IntPtr NativeFieldInfoPtr_options;

			// Token: 0x04000025 RID: 37
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000026 RID: 38
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
