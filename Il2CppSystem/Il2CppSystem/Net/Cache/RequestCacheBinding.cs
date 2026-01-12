using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000245 RID: 581
	public class RequestCacheBinding : Object
	{
		// Token: 0x060022F4 RID: 8948 RVA: 0x000AD868 File Offset: 0x000ABA68
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 602317, RefRangeEnd = 602327, XrefRangeStart = 602313, XrefRangeEnd = 602317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RequestCacheBinding(RequestCache requestCache, RequestCacheValidator cacheValidator, RequestCachePolicy policy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(requestCache);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cacheValidator);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(policy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheBinding.NativeMethodInfoPtr__ctor_Internal_Void_RequestCache_RequestCacheValidator_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060022F5 RID: 8949 RVA: 0x000AD8FC File Offset: 0x000ABAFC
		public unsafe RequestCache Cache
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheBinding.NativeMethodInfoPtr_get_Cache_Internal_get_RequestCache_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCache>(intPtr3) : null;
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060022F6 RID: 8950 RVA: 0x000AD954 File Offset: 0x000ABB54
		public unsafe RequestCacheValidator Validator
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheBinding.NativeMethodInfoPtr_get_Validator_Internal_get_RequestCacheValidator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCacheValidator>(intPtr3) : null;
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060022F7 RID: 8951 RVA: 0x000AD9AC File Offset: 0x000ABBAC
		public unsafe RequestCachePolicy Policy
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheBinding.NativeMethodInfoPtr_get_Policy_Internal_get_RequestCachePolicy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr3) : null;
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000ADA04 File Offset: 0x000ABC04
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCacheBinding()
		{
			Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCacheBinding");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr);
			RequestCacheBinding.NativeFieldInfoPtr_m_RequestCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, "m_RequestCache");
			RequestCacheBinding.NativeFieldInfoPtr_m_CacheValidator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, "m_CacheValidator");
			RequestCacheBinding.NativeFieldInfoPtr_m_Policy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, "m_Policy");
			RequestCacheBinding.NativeMethodInfoPtr__ctor_Internal_Void_RequestCache_RequestCacheValidator_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, 100667422);
			RequestCacheBinding.NativeMethodInfoPtr_get_Cache_Internal_get_RequestCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, 100667423);
			RequestCacheBinding.NativeMethodInfoPtr_get_Validator_Internal_get_RequestCacheValidator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, 100667424);
			RequestCacheBinding.NativeMethodInfoPtr_get_Policy_Internal_get_RequestCachePolicy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheBinding>.NativeClassPtr, 100667425);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCacheBinding(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x060022FA RID: 8954 RVA: 0x000ADAC0 File Offset: 0x000ABCC0
		// (set) Token: 0x060022FB RID: 8955 RVA: 0x000ADAF4 File Offset: 0x000ABCF4
		public unsafe RequestCache m_RequestCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_RequestCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_RequestCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x060022FC RID: 8956 RVA: 0x000ADB1C File Offset: 0x000ABD1C
		// (set) Token: 0x060022FD RID: 8957 RVA: 0x000ADB50 File Offset: 0x000ABD50
		public unsafe RequestCacheValidator m_CacheValidator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_CacheValidator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheValidator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_CacheValidator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x060022FE RID: 8958 RVA: 0x000ADB78 File Offset: 0x000ABD78
		// (set) Token: 0x060022FF RID: 8959 RVA: 0x000ADBAC File Offset: 0x000ABDAC
		public unsafe RequestCachePolicy m_Policy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_Policy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachePolicy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestCacheBinding.NativeFieldInfoPtr_m_Policy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B33 RID: 6963
		private static readonly IntPtr NativeFieldInfoPtr_m_RequestCache;

		// Token: 0x04001B34 RID: 6964
		private static readonly IntPtr NativeFieldInfoPtr_m_CacheValidator;

		// Token: 0x04001B35 RID: 6965
		private static readonly IntPtr NativeFieldInfoPtr_m_Policy;

		// Token: 0x04001B36 RID: 6966
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RequestCache_RequestCacheValidator_RequestCachePolicy_0;

		// Token: 0x04001B37 RID: 6967
		private static readonly IntPtr NativeMethodInfoPtr_get_Cache_Internal_get_RequestCache_0;

		// Token: 0x04001B38 RID: 6968
		private static readonly IntPtr NativeMethodInfoPtr_get_Validator_Internal_get_RequestCacheValidator_0;

		// Token: 0x04001B39 RID: 6969
		private static readonly IntPtr NativeMethodInfoPtr_get_Policy_Internal_get_RequestCachePolicy_0;
	}
}
