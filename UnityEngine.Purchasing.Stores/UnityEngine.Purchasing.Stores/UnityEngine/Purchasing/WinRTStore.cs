using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.ObjectModel;
using Uniject;
using UnityEngine.Purchasing.Default;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x020000C8 RID: 200
	public class WinRTStore : AbstractStore
	{
		// Token: 0x06000795 RID: 1941 RVA: 0x00023610 File Offset: 0x00021810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1069279, RefRangeEnd = 1069280, XrefRangeStart = 1069275, XrefRangeEnd = 1069279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WinRTStore(IWindowsIAP win8, IUtil util, ILogger logger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(win8);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(util);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.NativeMethodInfoPtr__ctor_Public_Void_IWindowsIAP_IUtil_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x000236A4 File Offset: 0x000218A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Initialize(IStoreCallback biller)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(biller);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WinRTStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00023708 File Offset: 0x00021908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069280, XrefRangeEnd = 1069328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> productDefs)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(productDefs);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WinRTStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x0002376C File Offset: 0x0002196C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069328, XrefRangeEnd = 1069332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void FinishTransaction(ProductDefinition product, string transactionId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(transactionId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WinRTStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000237E8 File Offset: 0x000219E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069332, XrefRangeEnd = 1069338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void init(int delay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delay;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.NativeMethodInfoPtr_init_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600079A RID: 1946 RVA: 0x0002383C File Offset: 0x00021A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069338, XrefRangeEnd = 1069342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Purchase(ProductDefinition product, string developerPayload)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(product);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(developerPayload);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WinRTStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x000238B8 File Offset: 0x00021AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069342, XrefRangeEnd = 1069345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void restoreTransactions(bool pausing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pausing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.NativeMethodInfoPtr_restoreTransactions_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x0002390C File Offset: 0x00021B0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069345, XrefRangeEnd = 1069348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RestoreTransactions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00023950 File Offset: 0x00021B50
		// Note: this type is marked as 'beforefieldinit'.
		static WinRTStore()
		{
			Il2CppClassPointerStore<WinRTStore>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "WinRTStore");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr);
			WinRTStore.NativeFieldInfoPtr_win8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "win8");
			WinRTStore.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "callback");
			WinRTStore.NativeFieldInfoPtr_util = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "util");
			WinRTStore.NativeFieldInfoPtr_logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "logger");
			WinRTStore.NativeFieldInfoPtr_m_CanReceivePurchases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "m_CanReceivePurchases");
			WinRTStore.NativeMethodInfoPtr__ctor_Public_Void_IWindowsIAP_IUtil_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100663998);
			WinRTStore.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100663999);
			WinRTStore.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664000);
			WinRTStore.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664001);
			WinRTStore.NativeMethodInfoPtr_init_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664002);
			WinRTStore.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664003);
			WinRTStore.NativeMethodInfoPtr_restoreTransactions_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664004);
			WinRTStore.NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, 100664005);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0000D71C File Offset: 0x0000B91C
		public WinRTStore(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00023A84 File Offset: 0x00021C84
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00023AB8 File Offset: 0x00021CB8
		public unsafe IWindowsIAP win8
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_win8);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWindowsIAP>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_win8), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00023AE0 File Offset: 0x00021CE0
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00023B14 File Offset: 0x00021D14
		public unsafe IStoreCallback callback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_callback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStoreCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00023B3C File Offset: 0x00021D3C
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00023B70 File Offset: 0x00021D70
		public unsafe IUtil util
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_util);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUtil>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_util), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00023B98 File Offset: 0x00021D98
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00023BCC File Offset: 0x00021DCC
		public unsafe ILogger logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00023BF4 File Offset: 0x00021DF4
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00023C1C File Offset: 0x00021E1C
		public unsafe bool m_CanReceivePurchases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_m_CanReceivePurchases);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WinRTStore.NativeFieldInfoPtr_m_CanReceivePurchases)) = value;
			}
		}

		// Token: 0x040004E3 RID: 1251
		private static readonly IntPtr NativeFieldInfoPtr_win8;

		// Token: 0x040004E4 RID: 1252
		private static readonly IntPtr NativeFieldInfoPtr_callback;

		// Token: 0x040004E5 RID: 1253
		private static readonly IntPtr NativeFieldInfoPtr_util;

		// Token: 0x040004E6 RID: 1254
		private static readonly IntPtr NativeFieldInfoPtr_logger;

		// Token: 0x040004E7 RID: 1255
		private static readonly IntPtr NativeFieldInfoPtr_m_CanReceivePurchases;

		// Token: 0x040004E8 RID: 1256
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IWindowsIAP_IUtil_ILogger_0;

		// Token: 0x040004E9 RID: 1257
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0;

		// Token: 0x040004EA RID: 1258
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x040004EB RID: 1259
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x040004EC RID: 1260
		private static readonly IntPtr NativeMethodInfoPtr_init_Private_Void_Int32_0;

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeMethodInfoPtr_restoreTransactions_Public_Void_Boolean_0;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeMethodInfoPtr_RestoreTransactions_Public_Virtual_Final_New_Void_0;

		// Token: 0x020000C9 RID: 201
		[ObfuscatedName("UnityEngine.Purchasing.WinRTStore/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique : Object
		{
			// Token: 0x060007A9 RID: 1961 RVA: 0x00023C40 File Offset: 0x00021E40
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x00023C8C File Offset: 0x00021E8C
			[CallerCount(0)]
			public unsafe bool _RetrieveProducts_b__8_0(ProductDefinition def)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__RetrieveProducts_b__8_0_Internal_Boolean_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00023CF4 File Offset: 0x00021EF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069260, XrefRangeEnd = 1069275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WinProductDescription _RetrieveProducts_b__8_1(ProductDefinition def)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__RetrieveProducts_b__8_1_Internal_WinProductDescription_ProductDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<WinProductDescription>(intPtr3) : null;
				}
			}

			// Token: 0x060007AC RID: 1964 RVA: 0x00023D64 File Offset: 0x00021F64
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique()
			{
				Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WinRTStore>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr);
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, "<>9");
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, "<>9__8_0");
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, "<>9__8_1");
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, 100664007);
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__RetrieveProducts_b__8_0_Internal_Boolean_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, 100664008);
				WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeMethodInfoPtr__RetrieveProducts_b__8_1_Internal_WinProductDescription_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>.NativeClassPtr, 100664009);
			}

			// Token: 0x060007AD RID: 1965 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E1 RID: 481
			// (get) Token: 0x060007AE RID: 1966 RVA: 0x00023E08 File Offset: 0x00022008
			// (set) Token: 0x060007AF RID: 1967 RVA: 0x00023E33 File Offset: 0x00022033
			public unsafe static WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E2 RID: 482
			// (get) Token: 0x060007B0 RID: 1968 RVA: 0x00023E48 File Offset: 0x00022048
			// (set) Token: 0x060007B1 RID: 1969 RVA: 0x00023E73 File Offset: 0x00022073
			public unsafe static Func<ProductDefinition, bool> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E3 RID: 483
			// (get) Token: 0x060007B2 RID: 1970 RVA: 0x00023E88 File Offset: 0x00022088
			// (set) Token: 0x060007B3 RID: 1971 RVA: 0x00023EB3 File Offset: 0x000220B3
			public unsafe static Func<ProductDefinition, WinProductDescription> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ProductDefinition, WinProductDescription>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WinRTStore.ObjectCompilerGeneratedNPrivateSealedObFu2PrBoWiFu2PrUnique.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004F0 RID: 1264
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004F1 RID: 1265
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x040004F2 RID: 1266
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x040004F3 RID: 1267
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004F4 RID: 1268
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__8_0_Internal_Boolean_ProductDefinition_0;

			// Token: 0x040004F5 RID: 1269
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__8_1_Internal_WinProductDescription_ProductDefinition_0;
		}
	}
}
