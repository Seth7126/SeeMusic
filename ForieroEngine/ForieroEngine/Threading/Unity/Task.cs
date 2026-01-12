using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Threading;

namespace ForieroEngine.Threading.Unity
{
	// Token: 0x020000B0 RID: 176
	public static class Task : Object
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x000186E0 File Offset: 0x000168E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116824, XrefRangeEnd = 1116825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void QueueExpression(WaitCallback expression)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_QueueExpression_Private_Static_Void_WaitCallback_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001872C File Offset: 0x0001692C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116825, XrefRangeEnd = 1116838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Queue(Action expression, int delayOrSleep = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayOrSleep;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Queue_Public_Static_Void_Action_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001878C File Offset: 0x0001698C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1116809, RefRangeEnd = 1116810, XrefRangeStart = 1116809, XrefRangeEnd = 1116810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Sleep(int milliseconds)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref milliseconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000187D4 File Offset: 0x000169D4
		// Note: this type is marked as 'beforefieldinit'.
		static Task()
		{
			Il2CppClassPointerStore<Task>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.Threading.Unity", "Task");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task>.NativeClassPtr);
			Task.NativeMethodInfoPtr_QueueExpression_Private_Static_Void_WaitCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100663796);
			Task.NativeMethodInfoPtr_Queue_Public_Static_Void_Action_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100663797);
			Task.NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task>.NativeClassPtr, 100663798);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00004557 File Offset: 0x00002757
		public Task(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_QueueExpression_Private_Static_Void_WaitCallback_0;

		// Token: 0x0400036E RID: 878
		private static readonly IntPtr NativeMethodInfoPtr_Queue_Public_Static_Void_Action_Int32_0;

		// Token: 0x0400036F RID: 879
		private static readonly IntPtr NativeMethodInfoPtr_Sleep_Public_Static_Void_Int32_0;

		// Token: 0x020000B1 RID: 177
		[ObfuscatedName("ForieroEngine.Threading.Unity.Task/<>c__DisplayClass1_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique : Object
		{
			// Token: 0x06000516 RID: 1302 RVA: 0x00018840 File Offset: 0x00016A40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000517 RID: 1303 RVA: 0x0001888C File Offset: 0x00016A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116822, XrefRangeEnd = 1116824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Queue_b__0(Object state)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(state);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeMethodInfoPtr__Queue_b__0_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000518 RID: 1304 RVA: 0x000188E8 File Offset: 0x00016AE8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique()
			{
				Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Task>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr);
				Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_delayOrSleep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr, "delayOrSleep");
				Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr, "expression");
				Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr, 100663799);
				Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeMethodInfoPtr__Queue_b__0_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique>.NativeClassPtr, 100663800);
			}

			// Token: 0x06000519 RID: 1305 RVA: 0x00004557 File Offset: 0x00002757
			public ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014B RID: 331
			// (get) Token: 0x0600051A RID: 1306 RVA: 0x00018964 File Offset: 0x00016B64
			// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001898C File Offset: 0x00016B8C
			public unsafe int delayOrSleep
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_delayOrSleep);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_delayOrSleep)) = value;
				}
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x0600051C RID: 1308 RVA: 0x000189B0 File Offset: 0x00016BB0
			// (set) Token: 0x0600051D RID: 1309 RVA: 0x000189E4 File Offset: 0x00016BE4
			public unsafe Action expression
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_expression);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Task.ObjectCompilerGeneratedNPrivateSealedIndeAcexUnique.NativeFieldInfoPtr_expression), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000370 RID: 880
			private static readonly IntPtr NativeFieldInfoPtr_delayOrSleep;

			// Token: 0x04000371 RID: 881
			private static readonly IntPtr NativeFieldInfoPtr_expression;

			// Token: 0x04000372 RID: 882
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000373 RID: 883
			private static readonly IntPtr NativeMethodInfoPtr__Queue_b__0_Internal_Void_Object_0;
		}
	}
}
