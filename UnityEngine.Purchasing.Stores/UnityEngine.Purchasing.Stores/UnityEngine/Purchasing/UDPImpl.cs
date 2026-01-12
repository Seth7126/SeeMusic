using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Purchasing.Extension;

namespace UnityEngine.Purchasing
{
	// Token: 0x0200006C RID: 108
	public class UDPImpl : JSONStore
	{
		// Token: 0x0600040B RID: 1035 RVA: 0x00013EB4 File Offset: 0x000120B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetNativeStore(INativeUDPStore nativeUdpStore)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nativeUdpStore);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeUDPStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00013F10 File Offset: 0x00012110
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 29374, RefRangeEnd = 29394, XrefRangeStart = 29374, XrefRangeEnd = 29394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Initialize(IStoreCallback callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UDPImpl.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00013F74 File Offset: 0x00012174
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065558, XrefRangeEnd = 1065574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void RetrieveProducts(ReadOnlyCollection<ProductDefinition> products)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(products);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UDPImpl.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00013FD8 File Offset: 0x000121D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065574, XrefRangeEnd = 1065589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UDPImpl.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00014054 File Offset: 0x00012254
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065589, XrefRangeEnd = 1065596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPurchaseDeferred(string productId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(productId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.NativeMethodInfoPtr_OnPurchaseDeferred_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x000140B0 File Offset: 0x000122B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065596, XrefRangeEnd = 1065599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UDPImpl.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x0001412C File Offset: 0x0001232C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065599, XrefRangeEnd = 1065613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DictionaryToStringProperty(Dictionary<string, Object> dic, Object info)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dic);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(info);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.NativeMethodInfoPtr_DictionaryToStringProperty_Private_Static_Void_Dictionary_2_String_Object_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00014190 File Offset: 0x00012390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065613, XrefRangeEnd = 1065614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UDPImpl()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x000141DC File Offset: 0x000123DC
		// Note: this type is marked as 'beforefieldinit'.
		static UDPImpl()
		{
			Il2CppClassPointerStore<UDPImpl>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UDPImpl");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr);
			UDPImpl.NativeFieldInfoPtr_m_Bindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "m_Bindings");
			UDPImpl.NativeFieldInfoPtr_m_UserInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "m_UserInfo");
			UDPImpl.NativeFieldInfoPtr_m_LastInitError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "m_LastInitError");
			UDPImpl.NativeFieldInfoPtr_m_Initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "m_Initialized");
			UDPImpl.NativeFieldInfoPtr_m_DeferredCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "m_DeferredCallback");
			UDPImpl.NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeUDPStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663662);
			UDPImpl.NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663663);
			UDPImpl.NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663664);
			UDPImpl.NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663665);
			UDPImpl.NativeMethodInfoPtr_OnPurchaseDeferred_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663666);
			UDPImpl.NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663667);
			UDPImpl.NativeMethodInfoPtr_DictionaryToStringProperty_Private_Static_Void_Dictionary_2_String_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663668);
			UDPImpl.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, 100663669);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00014310 File Offset: 0x00012510
		public UDPImpl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0001431C File Offset: 0x0001251C
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00014350 File Offset: 0x00012550
		public unsafe INativeUDPStore m_Bindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_Bindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<INativeUDPStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_Bindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00014378 File Offset: 0x00012578
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x000143AC File Offset: 0x000125AC
		public unsafe Object m_UserInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_UserInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_UserInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x000143D4 File Offset: 0x000125D4
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x000143FD File Offset: 0x000125FD
		public unsafe string m_LastInitError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_LastInitError);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_LastInitError), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00014424 File Offset: 0x00012624
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0001444C File Offset: 0x0001264C
		public unsafe bool m_Initialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_Initialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_Initialized)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x00014470 File Offset: 0x00012670
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x000144A4 File Offset: 0x000126A4
		public unsafe Action<Product> m_DeferredCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_DeferredCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Product>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.NativeFieldInfoPtr_m_DeferredCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeFieldInfoPtr_m_Bindings;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeFieldInfoPtr_m_UserInfo;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeFieldInfoPtr_m_LastInitError;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeFieldInfoPtr_m_Initialized;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeFieldInfoPtr_m_DeferredCallback;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_SetNativeStore_Public_Void_INativeUDPStore_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Virtual_Void_IStoreCallback_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveProducts_Public_Virtual_Void_ReadOnlyCollection_1_ProductDefinition_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_Purchase_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_OnPurchaseDeferred_Private_Void_String_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_FinishTransaction_Public_Virtual_Void_ProductDefinition_String_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_DictionaryToStringProperty_Private_Static_Void_Dictionary_2_String_Object_Object_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200006D RID: 109
		[ObfuscatedName("UnityEngine.Purchasing.UDPImpl/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique : Object
		{
			// Token: 0x0600041F RID: 1055 RVA: 0x000144CC File Offset: 0x000126CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x00014518 File Offset: 0x00012718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065496, XrefRangeEnd = 1065502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RetrieveProducts_g__retrieveCallback_0(bool success, string json)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref success;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_g__retrieveCallback_0_Internal_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000421 RID: 1057 RVA: 0x00014584 File Offset: 0x00012784
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065502, XrefRangeEnd = 1065517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _RetrieveProducts_b__1(bool success, string message)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref success;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__1_Internal_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x000145F0 File Offset: 0x000127F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique()
			{
				Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr);
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr, "<>4__this");
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_products = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr, "products");
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr, 100663670);
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_g__retrieveCallback_0_Internal_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr, 100663671);
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeMethodInfoPtr__RetrieveProducts_b__1_Internal_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique>.NativeClassPtr, 100663672);
			}

			// Token: 0x06000423 RID: 1059 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000424 RID: 1060 RVA: 0x00014680 File Offset: 0x00012880
			// (set) Token: 0x06000425 RID: 1061 RVA: 0x000146B4 File Offset: 0x000128B4
			public unsafe UDPImpl field_Public_UDPImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UDPImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000426 RID: 1062 RVA: 0x000146DC File Offset: 0x000128DC
			// (set) Token: 0x06000427 RID: 1063 RVA: 0x00014710 File Offset: 0x00012910
			public unsafe ReadOnlyCollection<ProductDefinition> products
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_products);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ProductDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedUDRe1PrprUnique.NativeFieldInfoPtr_products), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000268 RID: 616
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UDPImpl_0;

			// Token: 0x04000269 RID: 617
			private static readonly IntPtr NativeFieldInfoPtr_products;

			// Token: 0x0400026A RID: 618
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400026B RID: 619
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_g__retrieveCallback_0_Internal_Void_Boolean_String_0;

			// Token: 0x0400026C RID: 620
			private static readonly IntPtr NativeMethodInfoPtr__RetrieveProducts_b__1_Internal_Void_Boolean_String_0;
		}

		// Token: 0x0200006E RID: 110
		[ObfuscatedName("UnityEngine.Purchasing.UDPImpl/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprUDUnique : Object
		{
			// Token: 0x06000428 RID: 1064 RVA: 0x00014738 File Offset: 0x00012938
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprUDUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000429 RID: 1065 RVA: 0x00014784 File Offset: 0x00012984
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065517, XrefRangeEnd = 1065558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Purchase_b__0(bool success, string message)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref success;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x000147F0 File Offset: 0x000129F0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprUDUnique()
			{
				Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UDPImpl>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr);
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_product = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr, "product");
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr, "<>4__this");
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr, 100663673);
				UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeMethodInfoPtr__Purchase_b__0_Internal_Void_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique>.NativeClassPtr, 100663674);
			}

			// Token: 0x0600042B RID: 1067 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedPrprUDUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001486C File Offset: 0x00012A6C
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x000148A0 File Offset: 0x00012AA0
			public unsafe ProductDefinition product
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_product);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProductDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_product), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x000148C8 File Offset: 0x00012AC8
			// (set) Token: 0x0600042F RID: 1071 RVA: 0x000148FC File Offset: 0x00012AFC
			public unsafe UDPImpl field_Public_UDPImpl_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UDPImpl>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UDPImpl.ObjectCompilerGeneratedNPrivateSealedPrprUDUnique.NativeFieldInfoPtr_field_Public_UDPImpl_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400026D RID: 621
			private static readonly IntPtr NativeFieldInfoPtr_product;

			// Token: 0x0400026E RID: 622
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_UDPImpl_0;

			// Token: 0x0400026F RID: 623
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000270 RID: 624
			private static readonly IntPtr NativeMethodInfoPtr__Purchase_b__0_Internal_Void_Boolean_String_0;
		}
	}
}
