using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine.Purchasing.Interfaces;
using UnityEngine.Purchasing.Models;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200000F RID: 15
	public class GoogleFinishTransactionService : Object
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000031AC File Offset: 0x000013AC
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GoogleFinishTransactionService(IGoogleBillingClient billingClient, IGoogleQueryPurchasesService googleQueryPurchasesService)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(billingClient);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(googleQueryPurchasesService);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleQueryPurchasesService_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003228 File Offset: 0x00001428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062003, XrefRangeEnd = 1062012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void FinishTransaction(ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onTransactionFinished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000046 RID: 70 RVA: 0x000032B4 File Offset: 0x000014B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062012, XrefRangeEnd = 1062027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<IGooglePurchase> FindPurchase(string purchaseToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.NativeMethodInfoPtr_FindPurchase_Private_Task_1_IGooglePurchase_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IGooglePurchase>>(intPtr3) : null;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003324 File Offset: 0x00001524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062027, XrefRangeEnd = 1062046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinishTransactionForPurchase(IGooglePurchase purchase, ProductDefinition product, string purchaseToken, Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(product);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(purchaseToken);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onTransactionFinished);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransactionForPurchase_Private_Void_IGooglePurchase_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x000033C8 File Offset: 0x000015C8
		// Note: this type is marked as 'beforefieldinit'.
		static GoogleFinishTransactionService()
		{
			Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "GoogleFinishTransactionService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr);
			GoogleFinishTransactionService.NativeFieldInfoPtr_m_BillingClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "m_BillingClient");
			GoogleFinishTransactionService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "m_GoogleQueryPurchasesService");
			GoogleFinishTransactionService.NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleQueryPurchasesService_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, 100663325);
			GoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, 100663326);
			GoogleFinishTransactionService.NativeMethodInfoPtr_FindPurchase_Private_Task_1_IGooglePurchase_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, 100663327);
			GoogleFinishTransactionService.NativeMethodInfoPtr_FinishTransactionForPurchase_Private_Void_IGooglePurchase_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, 100663328);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002510 File Offset: 0x00000710
		public GoogleFinishTransactionService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003470 File Offset: 0x00001670
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000034A4 File Offset: 0x000016A4
		public unsafe IGoogleBillingClient m_BillingClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.NativeFieldInfoPtr_m_BillingClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleBillingClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.NativeFieldInfoPtr_m_BillingClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600004C RID: 76 RVA: 0x000034CC File Offset: 0x000016CC
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003500 File Offset: 0x00001700
		public unsafe IGoogleQueryPurchasesService m_GoogleQueryPurchasesService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleQueryPurchasesService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.NativeFieldInfoPtr_m_GoogleQueryPurchasesService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeFieldInfoPtr_m_BillingClient;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeFieldInfoPtr_m_GoogleQueryPurchasesService;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGoogleBillingClient_IGoogleQueryPurchasesService_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Final_New_Void_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0;

		// Token: 0x04000027 RID: 39
		private static readonly IntPtr NativeMethodInfoPtr_FindPurchase_Private_Task_1_IGooglePurchase_String_0;

		// Token: 0x04000028 RID: 40
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransactionForPurchase_Private_Void_IGooglePurchase_ProductDefinition_String_Action_2_IGoogleBillingResult_IGooglePurchase_0;

		// Token: 0x02000010 RID: 16
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFinishTransactionService/<FinishTransaction>d__3")]
		public sealed class _FinishTransaction_d__3 : ValueType
		{
			// Token: 0x0600004E RID: 78 RVA: 0x00003528 File Offset: 0x00001728
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061893, XrefRangeEnd = 1061952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService._FinishTransaction_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600004F RID: 79 RVA: 0x00003570 File Offset: 0x00001770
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService._FinishTransaction_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000050 RID: 80 RVA: 0x000035D0 File Offset: 0x000017D0
			// Note: this type is marked as 'beforefieldinit'.
			static _FinishTransaction_d__3()
			{
				Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "<FinishTransaction>d__3");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr);
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "<>1__state");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "<>t__builder");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "<>4__this");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_purchaseToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "purchaseToken");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "product");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_onTransactionFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "onTransactionFinished");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, "<>u__1");
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, 100663329);
				GoogleFinishTransactionService._FinishTransaction_d__3.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr, 100663330);
			}

			// Token: 0x06000051 RID: 81 RVA: 0x000036AF File Offset: 0x000018AF
			public _FinishTransaction_d__3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000052 RID: 82 RVA: 0x000036B8 File Offset: 0x000018B8
			public _FinishTransaction_d__3()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFinishTransactionService._FinishTransaction_d__3>.NativeClassPtr))
			{
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000053 RID: 83 RVA: 0x000036CC File Offset: 0x000018CC
			// (set) Token: 0x06000054 RID: 84 RVA: 0x000036F4 File Offset: 0x000018F4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x06000055 RID: 85 RVA: 0x00003718 File Offset: 0x00001918
			// (set) Token: 0x06000056 RID: 86 RVA: 0x0000374A File Offset: 0x0000194A
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x06000057 RID: 87 RVA: 0x00003780 File Offset: 0x00001980
			// (set) Token: 0x06000058 RID: 88 RVA: 0x000037B4 File Offset: 0x000019B4
			public unsafe GoogleFinishTransactionService field_Public_GoogleFinishTransactionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFinishTransactionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000059 RID: 89 RVA: 0x000037DC File Offset: 0x000019DC
			// (set) Token: 0x0600005A RID: 90 RVA: 0x00003805 File Offset: 0x00001A05
			public unsafe string purchaseToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_purchaseToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_purchaseToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600005B RID: 91 RVA: 0x0000382C File Offset: 0x00001A2C
			// (set) Token: 0x0600005C RID: 92 RVA: 0x00003860 File Offset: 0x00001A60
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600005D RID: 93 RVA: 0x00003888 File Offset: 0x00001A88
			// (set) Token: 0x0600005E RID: 94 RVA: 0x000038BC File Offset: 0x00001ABC
			public unsafe Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_onTransactionFinished);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult, IGooglePurchase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr_onTransactionFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600005F RID: 95 RVA: 0x000038E4 File Offset: 0x00001AE4
			// (set) Token: 0x06000060 RID: 96 RVA: 0x00003918 File Offset: 0x00001B18
			public unsafe TaskAwaiter<IGooglePurchase> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<IGooglePurchase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FinishTransaction_d__3.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr_purchaseToken;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr_onTransactionFinished;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000011 RID: 17
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFinishTransactionService/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStpuUnique : Object
		{
			// Token: 0x06000061 RID: 97 RVA: 0x00003940 File Offset: 0x00001B40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStpuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x0000398C File Offset: 0x00001B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061952, XrefRangeEnd = 1061957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FindPurchase_b__0(IGooglePurchase purchase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__FindPurchase_b__0_Internal_Boolean_IGooglePurchase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000063 RID: 99 RVA: 0x000039F4 File Offset: 0x00001BF4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStpuUnique()
			{
				Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr);
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_purchaseToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, "purchaseToken");
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, 100663331);
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeMethodInfoPtr__FindPurchase_b__0_Internal_Boolean_IGooglePurchase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>.NativeClassPtr, 100663332);
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedStpuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000065 RID: 101 RVA: 0x00003A5C File Offset: 0x00001C5C
			// (set) Token: 0x06000066 RID: 102 RVA: 0x00003A85 File Offset: 0x00001C85
			public unsafe string purchaseToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_purchaseToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique.NativeFieldInfoPtr_purchaseToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeFieldInfoPtr_purchaseToken;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeMethodInfoPtr__FindPurchase_b__0_Internal_Boolean_IGooglePurchase_0;
		}

		// Token: 0x02000012 RID: 18
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFinishTransactionService/<FindPurchase>d__4")]
		public sealed class _FindPurchase_d__4 : ValueType
		{
			// Token: 0x06000067 RID: 103 RVA: 0x00003AAC File Offset: 0x00001CAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061957, XrefRangeEnd = 1061996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService._FindPurchase_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000068 RID: 104 RVA: 0x00003AF4 File Offset: 0x00001CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1061996, XrefRangeEnd = 1062002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService._FindPurchase_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000069 RID: 105 RVA: 0x00003B54 File Offset: 0x00001D54
			// Note: this type is marked as 'beforefieldinit'.
			static _FindPurchase_d__4()
			{
				Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "<FindPurchase>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr);
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "<>1__state");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "<>t__builder");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_purchaseToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "purchaseToken");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "<>4__this");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "<>8__1");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, "<>u__1");
				GoogleFinishTransactionService._FindPurchase_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, 100663333);
				GoogleFinishTransactionService._FindPurchase_d__4.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr, 100663334);
			}

			// Token: 0x0600006A RID: 106 RVA: 0x000036AF File Offset: 0x000018AF
			public _FindPurchase_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600006B RID: 107 RVA: 0x00003C1F File Offset: 0x00001E1F
			public _FindPurchase_d__4()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFinishTransactionService._FindPurchase_d__4>.NativeClassPtr))
			{
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x0600006C RID: 108 RVA: 0x00003C34 File Offset: 0x00001E34
			// (set) Token: 0x0600006D RID: 109 RVA: 0x00003C5C File Offset: 0x00001E5C
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600006E RID: 110 RVA: 0x00003C80 File Offset: 0x00001E80
			// (set) Token: 0x0600006F RID: 111 RVA: 0x00003CB4 File Offset: 0x00001EB4
			public unsafe AsyncTaskMethodBuilder<IGooglePurchase> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<IGooglePurchase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000070 RID: 112 RVA: 0x00003CDC File Offset: 0x00001EDC
			// (set) Token: 0x06000071 RID: 113 RVA: 0x00003D05 File Offset: 0x00001F05
			public unsafe string purchaseToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_purchaseToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_purchaseToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000072 RID: 114 RVA: 0x00003D2C File Offset: 0x00001F2C
			// (set) Token: 0x06000073 RID: 115 RVA: 0x00003D60 File Offset: 0x00001F60
			public unsafe GoogleFinishTransactionService field_Public_GoogleFinishTransactionService_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFinishTransactionService>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000074 RID: 116 RVA: 0x00003D88 File Offset: 0x00001F88
			// (set) Token: 0x06000075 RID: 117 RVA: 0x00003DBC File Offset: 0x00001FBC
			public unsafe GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedStpuUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x06000076 RID: 118 RVA: 0x00003DE4 File Offset: 0x00001FE4
			// (set) Token: 0x06000077 RID: 119 RVA: 0x00003E18 File Offset: 0x00002018
			public unsafe TaskAwaiter<List<IGooglePurchase>> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<List<IGooglePurchase>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService._FindPurchase_d__4.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000037 RID: 55
			private static readonly IntPtr NativeFieldInfoPtr_purchaseToken;

			// Token: 0x04000038 RID: 56
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_GoogleFinishTransactionService_0;

			// Token: 0x04000039 RID: 57
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x0400003A RID: 58
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x0400003B RID: 59
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400003C RID: 60
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000013 RID: 19
		[ObfuscatedName("UnityEngine.Purchasing.GoogleFinishTransactionService/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique : Object
		{
			// Token: 0x06000078 RID: 120 RVA: 0x00003E40 File Offset: 0x00002040
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00003E8C File Offset: 0x0000208C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1062002, XrefRangeEnd = 1062003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FinishTransactionForPurchase_b__0(IGoogleBillingResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__FinishTransactionForPurchase_b__0_Internal_Void_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600007A RID: 122 RVA: 0x00003EE8 File Offset: 0x000020E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FinishTransactionForPurchase_b__1(IGoogleBillingResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__FinishTransactionForPurchase_b__1_Internal_Void_IGoogleBillingResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600007B RID: 123 RVA: 0x00003F44 File Offset: 0x00002144
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique()
			{
				Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GoogleFinishTransactionService>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr);
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_onTransactionFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr, "onTransactionFinished");
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_purchase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr, "purchase");
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr, 100663335);
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__FinishTransactionForPurchase_b__0_Internal_Void_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr, 100663336);
				GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeMethodInfoPtr__FinishTransactionForPurchase_b__1_Internal_Void_IGoogleBillingResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique>.NativeClassPtr, 100663337);
			}

			// Token: 0x0600007C RID: 124 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600007D RID: 125 RVA: 0x00003FD4 File Offset: 0x000021D4
			// (set) Token: 0x0600007E RID: 126 RVA: 0x00004008 File Offset: 0x00002208
			public unsafe Action<IGoogleBillingResult, IGooglePurchase> onTransactionFinished
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_onTransactionFinished);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IGoogleBillingResult, IGooglePurchase>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_onTransactionFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600007F RID: 127 RVA: 0x00004030 File Offset: 0x00002230
			// (set) Token: 0x06000080 RID: 128 RVA: 0x00004064 File Offset: 0x00002264
			public unsafe IGooglePurchase purchase
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_purchase);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGooglePurchase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GoogleFinishTransactionService.ObjectCompilerGeneratedNPrivateSealedAc2IGonIGpuIGUnique.NativeFieldInfoPtr_purchase), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400003D RID: 61
			private static readonly IntPtr NativeFieldInfoPtr_onTransactionFinished;

			// Token: 0x0400003E RID: 62
			private static readonly IntPtr NativeFieldInfoPtr_purchase;

			// Token: 0x0400003F RID: 63
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000040 RID: 64
			private static readonly IntPtr NativeMethodInfoPtr__FinishTransactionForPurchase_b__0_Internal_Void_IGoogleBillingResult_0;

			// Token: 0x04000041 RID: 65
			private static readonly IntPtr NativeMethodInfoPtr__FinishTransactionForPurchase_b__1_Internal_Void_IGoogleBillingResult_0;
		}
	}
}
