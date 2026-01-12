using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMono.Net.Security
{
	// Token: 0x0200005D RID: 93
	public static class MonoTlsProviderFactory : Object
	{
		// Token: 0x0600035D RID: 861 RVA: 0x000127C0 File Offset: 0x000109C0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 562219, RefRangeEnd = 562223, XrefRangeStart = 562207, XrefRangeEnd = 562219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MobileTlsProvider GetProviderInternal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_GetProviderInternal_Internal_Static_MobileTlsProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00012808 File Offset: 0x00010A08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562264, RefRangeEnd = 562265, XrefRangeStart = 562223, XrefRangeEnd = 562264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeInternal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_InitializeInternal_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0001283C File Offset: 0x00010A3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562313, RefRangeEnd = 562314, XrefRangeStart = 562265, XrefRangeEnd = 562313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MobileTlsProvider LookupProvider(string name, bool throwOnError)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref throwOnError;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_LookupProvider_Private_Static_MobileTlsProvider_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
		}

		// Token: 0x06000360 RID: 864 RVA: 0x000128B0 File Offset: 0x00010AB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 562377, RefRangeEnd = 562379, XrefRangeStart = 562314, XrefRangeEnd = 562377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeProviderRegistration()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_InitializeProviderRegistration_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x000128E4 File Offset: 0x00010AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562379, XrefRangeEnd = 562423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateUnityProviders()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_PopulateUnityProviders_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x00012918 File Offset: 0x00010B18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562460, RefRangeEnd = 562461, XrefRangeStart = 562423, XrefRangeEnd = 562460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateProviders()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_PopulateProviders_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0001294C File Offset: 0x00010B4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562471, RefRangeEnd = 562472, XrefRangeStart = 562461, XrefRangeEnd = 562471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBtlsSupported()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_IsBtlsSupported_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x00012990 File Offset: 0x00010B90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 562509, RefRangeEnd = 562510, XrefRangeStart = 562472, XrefRangeEnd = 562509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MobileTlsProvider CreateDefaultProviderImpl()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_CreateDefaultProviderImpl_Private_Static_MobileTlsProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x000129D8 File Offset: 0x00010BD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 562510, XrefRangeEnd = 562514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MobileTlsProvider GetProvider()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoTlsProviderFactory.NativeMethodInfoPtr_GetProvider_Internal_Static_MobileTlsProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr3) : null;
		}

		// Token: 0x06000366 RID: 870 RVA: 0x00012A20 File Offset: 0x00010C20
		// Note: this type is marked as 'beforefieldinit'.
		static MonoTlsProviderFactory()
		{
			Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "Mono.Net.Security", "MonoTlsProviderFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr);
			MonoTlsProviderFactory.NativeFieldInfoPtr_locker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "locker");
			MonoTlsProviderFactory.NativeFieldInfoPtr_initialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "initialized");
			MonoTlsProviderFactory.NativeFieldInfoPtr_defaultProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "defaultProvider");
			MonoTlsProviderFactory.NativeFieldInfoPtr_providerRegistration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "providerRegistration");
			MonoTlsProviderFactory.NativeFieldInfoPtr_providerCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "providerCache");
			MonoTlsProviderFactory.NativeFieldInfoPtr_UnityTlsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "UnityTlsId");
			MonoTlsProviderFactory.NativeFieldInfoPtr_AppleTlsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "AppleTlsId");
			MonoTlsProviderFactory.NativeFieldInfoPtr_BtlsId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, "BtlsId");
			MonoTlsProviderFactory.NativeMethodInfoPtr_GetProviderInternal_Internal_Static_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663640);
			MonoTlsProviderFactory.NativeMethodInfoPtr_InitializeInternal_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663641);
			MonoTlsProviderFactory.NativeMethodInfoPtr_LookupProvider_Private_Static_MobileTlsProvider_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663642);
			MonoTlsProviderFactory.NativeMethodInfoPtr_InitializeProviderRegistration_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663643);
			MonoTlsProviderFactory.NativeMethodInfoPtr_PopulateUnityProviders_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663644);
			MonoTlsProviderFactory.NativeMethodInfoPtr_PopulateProviders_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663645);
			MonoTlsProviderFactory.NativeMethodInfoPtr_IsBtlsSupported_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663646);
			MonoTlsProviderFactory.NativeMethodInfoPtr_CreateDefaultProviderImpl_Private_Static_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663647);
			MonoTlsProviderFactory.NativeMethodInfoPtr_GetProvider_Internal_Static_MobileTlsProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoTlsProviderFactory>.NativeClassPtr, 100663648);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000257C File Offset: 0x0000077C
		public MonoTlsProviderFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00012BA4 File Offset: 0x00010DA4
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00012BCF File Offset: 0x00010DCF
		public unsafe static Object locker
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_locker, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_locker, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00012BE4 File Offset: 0x00010DE4
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00012C02 File Offset: 0x00010E02
		public unsafe static bool initialized
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_initialized, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_initialized, (void*)(&value));
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00012C14 File Offset: 0x00010E14
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00012C3F File Offset: 0x00010E3F
		public unsafe static MobileTlsProvider defaultProvider
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_defaultProvider, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MobileTlsProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_defaultProvider, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00012C54 File Offset: 0x00010E54
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00012C7F File Offset: 0x00010E7F
		public unsafe static Dictionary<string, Tuple<Guid, string>> providerRegistration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_providerRegistration, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Tuple<Guid, string>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_providerRegistration, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00012C94 File Offset: 0x00010E94
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00012CBF File Offset: 0x00010EBF
		public unsafe static Dictionary<Guid, MobileTlsProvider> providerCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_providerCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Guid, MobileTlsProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_providerCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00012CD4 File Offset: 0x00010ED4
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00012CF2 File Offset: 0x00010EF2
		public unsafe static Guid UnityTlsId
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_UnityTlsId, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_UnityTlsId, (void*)(&value));
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00012D04 File Offset: 0x00010F04
		// (set) Token: 0x06000375 RID: 885 RVA: 0x00012D22 File Offset: 0x00010F22
		public unsafe static Guid AppleTlsId
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_AppleTlsId, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_AppleTlsId, (void*)(&value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00012D34 File Offset: 0x00010F34
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00012D52 File Offset: 0x00010F52
		public unsafe static Guid BtlsId
		{
			get
			{
				Guid guid;
				IL2CPP.il2cpp_field_static_get_value(MonoTlsProviderFactory.NativeFieldInfoPtr_BtlsId, (void*)(&guid));
				return guid;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoTlsProviderFactory.NativeFieldInfoPtr_BtlsId, (void*)(&value));
			}
		}

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_locker;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_initialized;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_defaultProvider;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_providerRegistration;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_providerCache;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_UnityTlsId;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_AppleTlsId;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_BtlsId;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_GetProviderInternal_Internal_Static_MobileTlsProvider_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_InitializeInternal_Internal_Static_Void_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_LookupProvider_Private_Static_MobileTlsProvider_String_Boolean_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_InitializeProviderRegistration_Private_Static_Void_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_PopulateUnityProviders_Private_Static_Void_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_PopulateProviders_Private_Static_Void_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_IsBtlsSupported_Internal_Static_Boolean_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultProviderImpl_Private_Static_MobileTlsProvider_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_GetProvider_Internal_Static_MobileTlsProvider_0;
	}
}
