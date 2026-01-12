using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;

namespace Unity.Services.Core.Internal
{
	// Token: 0x02000047 RID: 71
	public static class UnityServicesInitializer : Object
	{
		// Token: 0x0600017C RID: 380 RVA: 0x00008C8C File Offset: 0x00006E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160735, XrefRangeEnd = 1160802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateStaticInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializer.NativeMethodInfoPtr_CreateStaticInstance_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00008CC0 File Offset: 0x00006EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160802, XrefRangeEnd = 1160807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnableServicesInitializationAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializer.NativeMethodInfoPtr_EnableServicesInitializationAsync_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00008CF4 File Offset: 0x00006EF4
		// Note: this type is marked as 'beforefieldinit'.
		static UnityServicesInitializer()
		{
			Il2CppClassPointerStore<UnityServicesInitializer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Services.Core.Internal.dll", "Unity.Services.Core.Internal", "UnityServicesInitializer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInitializer>.NativeClassPtr);
			UnityServicesInitializer.NativeMethodInfoPtr_CreateStaticInstance_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializer>.NativeClassPtr, 100663442);
			UnityServicesInitializer.NativeMethodInfoPtr_EnableServicesInitializationAsync_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializer>.NativeClassPtr, 100663443);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002E68 File Offset: 0x00001068
		public UnityServicesInitializer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_CreateStaticInstance_Private_Static_Void_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_EnableServicesInitializationAsync_Private_Static_Void_0;

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("Unity.Services.Core.Internal.UnityServicesInitializer/<EnableServicesInitializationAsync>d__1")]
		public sealed class _EnableServicesInitializationAsync_d__1 : ValueType
		{
			// Token: 0x06000180 RID: 384 RVA: 0x00008D4C File Offset: 0x00006F4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1160710, XrefRangeEnd = 1160735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000181 RID: 385 RVA: 0x00008D94 File Offset: 0x00006F94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000182 RID: 386 RVA: 0x00008DF4 File Offset: 0x00006FF4
			// Note: this type is marked as 'beforefieldinit'.
			static _EnableServicesInitializationAsync_d__1()
			{
				Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnityServicesInitializer>.NativeClassPtr, "<EnableServicesInitializationAsync>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr);
				UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr, "<>1__state");
				UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr, "<>t__builder");
				UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr, "<>u__1");
				UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr, 100663444);
				UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr, 100663445);
			}

			// Token: 0x06000183 RID: 387 RVA: 0x00003B54 File Offset: 0x00001D54
			public _EnableServicesInitializationAsync_d__1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000184 RID: 388 RVA: 0x00008E83 File Offset: 0x00007083
			public _EnableServicesInitializationAsync_d__1()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnityServicesInitializer._EnableServicesInitializationAsync_d__1>.NativeClassPtr))
			{
			}

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x06000185 RID: 389 RVA: 0x00008E98 File Offset: 0x00007098
			// (set) Token: 0x06000186 RID: 390 RVA: 0x00008EC0 File Offset: 0x000070C0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x06000187 RID: 391 RVA: 0x00008EE4 File Offset: 0x000070E4
			// (set) Token: 0x06000188 RID: 392 RVA: 0x00008F16 File Offset: 0x00007116
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x06000189 RID: 393 RVA: 0x00008F4C File Offset: 0x0000714C
			// (set) Token: 0x0600018A RID: 394 RVA: 0x00008F7E File Offset: 0x0000717E
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnityServicesInitializer._EnableServicesInitializationAsync_d__1.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
