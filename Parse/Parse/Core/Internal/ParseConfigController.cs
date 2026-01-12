using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Net;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x02000114 RID: 276
	public class ParseConfigController : Object
	{
		// Token: 0x06000A14 RID: 2580 RVA: 0x000351A0 File Offset: 0x000333A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1024578, RefRangeEnd = 1024579, XrefRangeStart = 1024564, XrefRangeEnd = 1024578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseConfigController(IParseCommandRunner commandRunner, IStorageController storageController)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(commandRunner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(storageController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IStorageController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0003521C File Offset: 0x0003341C
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x00035274 File Offset: 0x00033474
		public unsafe virtual IParseCurrentConfigController CurrentConfigController
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.NativeMethodInfoPtr_get_CurrentConfigController_Public_Virtual_Final_New_get_IParseCurrentConfigController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentConfigController>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.NativeMethodInfoPtr_set_CurrentConfigController_Internal_set_Void_IParseCurrentConfigController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x000352D0 File Offset: 0x000334D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024579, XrefRangeEnd = 1024620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Task<ParseConfig> FetchConfigAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.NativeMethodInfoPtr_FetchConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0003535C File Offset: 0x0003355C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseConfigController()
		{
			Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseConfigController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr);
			ParseConfigController.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, "commandRunner");
			ParseConfigController.NativeFieldInfoPtr_field_Private_IParseCurrentConfigController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, "<CurrentConfigController>k__BackingField");
			ParseConfigController.NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, 100664502);
			ParseConfigController.NativeMethodInfoPtr_get_CurrentConfigController_Public_Virtual_Final_New_get_IParseCurrentConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, 100664503);
			ParseConfigController.NativeMethodInfoPtr_set_CurrentConfigController_Internal_set_Void_IParseCurrentConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, 100664504);
			ParseConfigController.NativeMethodInfoPtr_FetchConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, 100664505);
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x00002409 File Offset: 0x00000609
		public ParseConfigController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x00035404 File Offset: 0x00033604
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x00035438 File Offset: 0x00033638
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x00035460 File Offset: 0x00033660
		// (set) Token: 0x06000A1D RID: 2589 RVA: 0x00035494 File Offset: 0x00033694
		public unsafe IParseCurrentConfigController field_Private_IParseCurrentConfigController_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.NativeFieldInfoPtr_field_Private_IParseCurrentConfigController_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCurrentConfigController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.NativeFieldInfoPtr_field_Private_IParseCurrentConfigController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IParseCurrentConfigController_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IParseCommandRunner_IStorageController_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentConfigController_Public_Virtual_Final_New_get_IParseCurrentConfigController_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_set_CurrentConfigController_Internal_set_Void_IParseCurrentConfigController_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_FetchConfigAsync_Public_Virtual_Final_New_Task_1_ParseConfig_String_CancellationToken_0;

		// Token: 0x02000115 RID: 277
		[ObfuscatedName("Parse.Core.Internal.ParseConfigController/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaPaUnique : Object
		{
			// Token: 0x06000A1E RID: 2590 RVA: 0x000354BC File Offset: 0x000336BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaPaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000A1F RID: 2591 RVA: 0x00035508 File Offset: 0x00033708
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024542, XrefRangeEnd = 1024554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseConfig _FetchConfigAsync_b__0(Task<Tuple<HttpStatusCode, IDictionary<string, Object>>> task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__FetchConfigAsync_b__0_Internal_ParseConfig_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseConfig>(intPtr3) : null;
				}
			}

			// Token: 0x06000A20 RID: 2592 RVA: 0x00035578 File Offset: 0x00033778
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1024554, XrefRangeEnd = 1024564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseConfig> _FetchConfigAsync_b__1(Task<ParseConfig> task)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(task);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__FetchConfigAsync_b__1_Internal_Task_1_ParseConfig_Task_1_ParseConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseConfig>>(intPtr3) : null;
				}
			}

			// Token: 0x06000A21 RID: 2593 RVA: 0x000355E8 File Offset: 0x000337E8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaPaUnique()
			{
				Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseConfigController>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr);
				ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr, "cancellationToken");
				ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseConfigController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr, "<>4__this");
				ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr, 100664506);
				ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__FetchConfigAsync_b__0_Internal_ParseConfig_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr, 100664507);
				ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeMethodInfoPtr__FetchConfigAsync_b__1_Internal_Task_1_ParseConfig_Task_1_ParseConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique>.NativeClassPtr, 100664508);
			}

			// Token: 0x06000A22 RID: 2594 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaPaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002B1 RID: 689
			// (get) Token: 0x06000A23 RID: 2595 RVA: 0x00035678 File Offset: 0x00033878
			// (set) Token: 0x06000A24 RID: 2596 RVA: 0x000356AA File Offset: 0x000338AA
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170002B2 RID: 690
			// (get) Token: 0x06000A25 RID: 2597 RVA: 0x000356E0 File Offset: 0x000338E0
			// (set) Token: 0x06000A26 RID: 2598 RVA: 0x00035714 File Offset: 0x00033914
			public unsafe ParseConfigController field_Public_ParseConfigController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseConfigController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseConfigController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseConfigController.ObjectCompilerGeneratedNPrivateSealedCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseConfigController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006E5 RID: 1765
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040006E6 RID: 1766
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseConfigController_0;

			// Token: 0x040006E7 RID: 1767
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006E8 RID: 1768
			private static readonly IntPtr NativeMethodInfoPtr__FetchConfigAsync_b__0_Internal_ParseConfig_Task_1_Tuple_2_HttpStatusCode_IDictionary_2_String_Object_0;

			// Token: 0x040006E9 RID: 1769
			private static readonly IntPtr NativeMethodInfoPtr__FetchConfigAsync_b__1_Internal_Task_1_ParseConfig_Task_1_ParseConfig_0;
		}
	}
}
