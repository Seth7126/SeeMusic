using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Purchasing.Interfaces;

namespace UnityEngine.Purchasing.Utils
{
	// Token: 0x020000E7 RID: 231
	public class GooglePurchaseBuilder : Object
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x00027790 File Offset: 0x00025990
		[CallerCount(45)]
		[CachedScanResults(RefRangeStart = 514789, RefRangeEnd = 514834, XrefRangeStart = 514789, XrefRangeEnd = 514834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GooglePurchaseBuilder(IGoogleCachedQuerySkuDetailsService cachedQuerySkuDetailsService, ILogger logger)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedQuerySkuDetailsService);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(logger);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.NativeMethodInfoPtr__ctor_Public_Void_IGoogleCachedQuerySkuDetailsService_ILogger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x0002780C File Offset: 0x00025A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069738, XrefRangeEnd = 1069755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<IGooglePurchase> BuildPurchases(IEnumerable<IAndroidJavaObjectWrapper> purchases)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchases);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchases_Public_Virtual_Final_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IGooglePurchase>>(intPtr3) : null;
			}
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x0002787C File Offset: 0x00025A7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069755, XrefRangeEnd = 1069757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogWarningForException(Exception exception)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exception);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.NativeMethodInfoPtr_LogWarningForException_Private_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x000278D8 File Offset: 0x00025AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069757, XrefRangeEnd = 1069790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IGooglePurchase BuildPurchase(IAndroidJavaObjectWrapper purchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(purchase);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchase_Public_Virtual_Final_New_IGooglePurchase_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IGooglePurchase>(intPtr3) : null;
			}
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00027948 File Offset: 0x00025B48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069790, XrefRangeEnd = 1069805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<IAndroidJavaObjectWrapper> TryFindAllSkuDetails(IEnumerable<string> skus, IEnumerable<IAndroidJavaObjectWrapper> skuDetails)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(skus);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(skuDetails);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.NativeMethodInfoPtr_TryFindAllSkuDetails_Private_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_String_IEnumerable_1_IAndroidJavaObjectWrapper_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IAndroidJavaObjectWrapper>>(intPtr3) : null;
		}

		// Token: 0x0600086F RID: 2159 RVA: 0x000279C0 File Offset: 0x00025BC0
		// Note: this type is marked as 'beforefieldinit'.
		static GooglePurchaseBuilder()
		{
			Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing.Utils", "GooglePurchaseBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr);
			GooglePurchaseBuilder.NativeFieldInfoPtr_m_CachedQuerySkuDetailsService = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, "m_CachedQuerySkuDetailsService");
			GooglePurchaseBuilder.NativeFieldInfoPtr_m_Logger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, "m_Logger");
			GooglePurchaseBuilder.NativeMethodInfoPtr__ctor_Public_Void_IGoogleCachedQuerySkuDetailsService_ILogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, 100664112);
			GooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchases_Public_Virtual_Final_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, 100664113);
			GooglePurchaseBuilder.NativeMethodInfoPtr_LogWarningForException_Private_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, 100664114);
			GooglePurchaseBuilder.NativeMethodInfoPtr_BuildPurchase_Public_Virtual_Final_New_IGooglePurchase_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, 100664115);
			GooglePurchaseBuilder.NativeMethodInfoPtr_TryFindAllSkuDetails_Private_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_String_IEnumerable_1_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, 100664116);
		}

		// Token: 0x06000870 RID: 2160 RVA: 0x00002510 File Offset: 0x00000710
		public GooglePurchaseBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00027A7C File Offset: 0x00025C7C
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00027AB0 File Offset: 0x00025CB0
		public unsafe IGoogleCachedQuerySkuDetailsService m_CachedQuerySkuDetailsService
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.NativeFieldInfoPtr_m_CachedQuerySkuDetailsService);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGoogleCachedQuerySkuDetailsService>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.NativeFieldInfoPtr_m_CachedQuerySkuDetailsService), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00027AD8 File Offset: 0x00025CD8
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00027B0C File Offset: 0x00025D0C
		public unsafe ILogger m_Logger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.NativeFieldInfoPtr_m_Logger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILogger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.NativeFieldInfoPtr_m_Logger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400056D RID: 1389
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedQuerySkuDetailsService;

		// Token: 0x0400056E RID: 1390
		private static readonly IntPtr NativeFieldInfoPtr_m_Logger;

		// Token: 0x0400056F RID: 1391
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IGoogleCachedQuerySkuDetailsService_ILogger_0;

		// Token: 0x04000570 RID: 1392
		private static readonly IntPtr NativeMethodInfoPtr_BuildPurchases_Public_Virtual_Final_New_IEnumerable_1_IGooglePurchase_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x04000571 RID: 1393
		private static readonly IntPtr NativeMethodInfoPtr_LogWarningForException_Private_Void_Exception_0;

		// Token: 0x04000572 RID: 1394
		private static readonly IntPtr NativeMethodInfoPtr_BuildPurchase_Public_Virtual_Final_New_IGooglePurchase_IAndroidJavaObjectWrapper_0;

		// Token: 0x04000573 RID: 1395
		private static readonly IntPtr NativeMethodInfoPtr_TryFindAllSkuDetails_Private_Static_IEnumerable_1_IAndroidJavaObjectWrapper_IEnumerable_1_String_IEnumerable_1_IAndroidJavaObjectWrapper_0;

		// Token: 0x020000E8 RID: 232
		[ObfuscatedName("UnityEngine.Purchasing.Utils.GooglePurchaseBuilder/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique : Object
		{
			// Token: 0x06000875 RID: 2165 RVA: 0x00027B34 File Offset: 0x00025D34
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000876 RID: 2166 RVA: 0x00027B80 File Offset: 0x00025D80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069689, XrefRangeEnd = 1069704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAndroidJavaObjectWrapper _TryFindAllSkuDetails_b__0(string sku)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(sku);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeMethodInfoPtr__TryFindAllSkuDetails_b__0_Internal_IAndroidJavaObjectWrapper_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAndroidJavaObjectWrapper>(intPtr3) : null;
				}
			}

			// Token: 0x06000877 RID: 2167 RVA: 0x00027BF0 File Offset: 0x00025DF0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique()
			{
				Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr);
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeFieldInfoPtr_skuDetails = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr, "skuDetails");
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr, 100664117);
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeMethodInfoPtr__TryFindAllSkuDetails_b__0_Internal_IAndroidJavaObjectWrapper_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique>.NativeClassPtr, 100664118);
			}

			// Token: 0x06000878 RID: 2168 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000210 RID: 528
			// (get) Token: 0x06000879 RID: 2169 RVA: 0x00027C58 File Offset: 0x00025E58
			// (set) Token: 0x0600087A RID: 2170 RVA: 0x00027C8C File Offset: 0x00025E8C
			public unsafe IEnumerable<IAndroidJavaObjectWrapper> skuDetails
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeFieldInfoPtr_skuDetails);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<IAndroidJavaObjectWrapper>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedIE1IAskUnique.NativeFieldInfoPtr_skuDetails), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000574 RID: 1396
			private static readonly IntPtr NativeFieldInfoPtr_skuDetails;

			// Token: 0x04000575 RID: 1397
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000576 RID: 1398
			private static readonly IntPtr NativeMethodInfoPtr__TryFindAllSkuDetails_b__0_Internal_IAndroidJavaObjectWrapper_String_0;
		}

		// Token: 0x020000E9 RID: 233
		[ObfuscatedName("UnityEngine.Purchasing.Utils.GooglePurchaseBuilder/<>c__DisplayClass6_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStskUnique : Object
		{
			// Token: 0x0600087B RID: 2171 RVA: 0x00027CB4 File Offset: 0x00025EB4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStskUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600087C RID: 2172 RVA: 0x00027D00 File Offset: 0x00025F00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1069704, XrefRangeEnd = 1069738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _TryFindAllSkuDetails_b__1(IAndroidJavaObjectWrapper skuDetail)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(skuDetail);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeMethodInfoPtr__TryFindAllSkuDetails_b__1_Internal_Boolean_IAndroidJavaObjectWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600087D RID: 2173 RVA: 0x00027D68 File Offset: 0x00025F68
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStskUnique()
			{
				Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GooglePurchaseBuilder>.NativeClassPtr, "<>c__DisplayClass6_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr);
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeFieldInfoPtr_sku = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr, "sku");
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr, 100664119);
				GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeMethodInfoPtr__TryFindAllSkuDetails_b__1_Internal_Boolean_IAndroidJavaObjectWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique>.NativeClassPtr, 100664120);
			}

			// Token: 0x0600087E RID: 2174 RVA: 0x00002510 File Offset: 0x00000710
			public ObjectCompilerGeneratedNPrivateSealedStskUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000211 RID: 529
			// (get) Token: 0x0600087F RID: 2175 RVA: 0x00027DD0 File Offset: 0x00025FD0
			// (set) Token: 0x06000880 RID: 2176 RVA: 0x00027DF9 File Offset: 0x00025FF9
			public unsafe string sku
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeFieldInfoPtr_sku);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GooglePurchaseBuilder.ObjectCompilerGeneratedNPrivateSealedStskUnique.NativeFieldInfoPtr_sku), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000577 RID: 1399
			private static readonly IntPtr NativeFieldInfoPtr_sku;

			// Token: 0x04000578 RID: 1400
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000579 RID: 1401
			private static readonly IntPtr NativeMethodInfoPtr__TryFindAllSkuDetails_b__1_Internal_Boolean_IAndroidJavaObjectWrapper_0;
		}
	}
}
