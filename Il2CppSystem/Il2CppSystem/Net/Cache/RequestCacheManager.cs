using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Cache
{
	// Token: 0x02000242 RID: 578
	public sealed class RequestCacheManager : Object
	{
		// Token: 0x060022DE RID: 8926 RVA: 0x000AD458 File Offset: 0x000AB658
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602270, RefRangeEnd = 602271, XrefRangeStart = 602246, XrefRangeEnd = 602270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RequestCacheBinding GetBinding(string internedScheme)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(internedScheme);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheManager.NativeMethodInfoPtr_GetBinding_Internal_Static_RequestCacheBinding_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr3) : null;
			}
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000AD4B8 File Offset: 0x000AB6B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602293, RefRangeEnd = 602294, XrefRangeStart = 602271, XrefRangeEnd = 602293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LoadConfigSettings()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestCacheManager.NativeMethodInfoPtr_LoadConfigSettings_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000AD4EC File Offset: 0x000AB6EC
		// Note: this type is marked as 'beforefieldinit'.
		static RequestCacheManager()
		{
			Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Cache", "RequestCacheManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr);
			RequestCacheManager.NativeFieldInfoPtr_s_CacheConfigSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, "s_CacheConfigSettings");
			RequestCacheManager.NativeFieldInfoPtr_s_BypassCacheBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, "s_BypassCacheBinding");
			RequestCacheManager.NativeFieldInfoPtr_s_DefaultGlobalBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, "s_DefaultGlobalBinding");
			RequestCacheManager.NativeFieldInfoPtr_s_DefaultHttpBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, "s_DefaultHttpBinding");
			RequestCacheManager.NativeFieldInfoPtr_s_DefaultFtpBinding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, "s_DefaultFtpBinding");
			RequestCacheManager.NativeMethodInfoPtr_GetBinding_Internal_Static_RequestCacheBinding_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, 100667417);
			RequestCacheManager.NativeMethodInfoPtr_LoadConfigSettings_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestCacheManager>.NativeClassPtr, 100667418);
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x0000257C File Offset: 0x0000077C
		public RequestCacheManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x060022E2 RID: 8930 RVA: 0x000AD5A8 File Offset: 0x000AB7A8
		// (set) Token: 0x060022E3 RID: 8931 RVA: 0x000AD5D3 File Offset: 0x000AB7D3
		public unsafe static RequestCachingSectionInternal s_CacheConfigSettings
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCacheManager.NativeFieldInfoPtr_s_CacheConfigSettings, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCachingSectionInternal>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCacheManager.NativeFieldInfoPtr_s_CacheConfigSettings, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x060022E4 RID: 8932 RVA: 0x000AD5E8 File Offset: 0x000AB7E8
		// (set) Token: 0x060022E5 RID: 8933 RVA: 0x000AD613 File Offset: 0x000AB813
		public unsafe static RequestCacheBinding s_BypassCacheBinding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCacheManager.NativeFieldInfoPtr_s_BypassCacheBinding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCacheManager.NativeFieldInfoPtr_s_BypassCacheBinding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x060022E6 RID: 8934 RVA: 0x000AD628 File Offset: 0x000AB828
		// (set) Token: 0x060022E7 RID: 8935 RVA: 0x000AD653 File Offset: 0x000AB853
		public unsafe static RequestCacheBinding s_DefaultGlobalBinding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultGlobalBinding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultGlobalBinding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x060022E8 RID: 8936 RVA: 0x000AD668 File Offset: 0x000AB868
		// (set) Token: 0x060022E9 RID: 8937 RVA: 0x000AD693 File Offset: 0x000AB893
		public unsafe static RequestCacheBinding s_DefaultHttpBinding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultHttpBinding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultHttpBinding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x060022EA RID: 8938 RVA: 0x000AD6A8 File Offset: 0x000AB8A8
		// (set) Token: 0x060022EB RID: 8939 RVA: 0x000AD6D3 File Offset: 0x000AB8D3
		public unsafe static RequestCacheBinding s_DefaultFtpBinding
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultFtpBinding, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RequestCacheBinding>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RequestCacheManager.NativeFieldInfoPtr_s_DefaultFtpBinding, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B29 RID: 6953
		private static readonly IntPtr NativeFieldInfoPtr_s_CacheConfigSettings;

		// Token: 0x04001B2A RID: 6954
		private static readonly IntPtr NativeFieldInfoPtr_s_BypassCacheBinding;

		// Token: 0x04001B2B RID: 6955
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultGlobalBinding;

		// Token: 0x04001B2C RID: 6956
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultHttpBinding;

		// Token: 0x04001B2D RID: 6957
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultFtpBinding;

		// Token: 0x04001B2E RID: 6958
		private static readonly IntPtr NativeMethodInfoPtr_GetBinding_Internal_Static_RequestCacheBinding_String_0;

		// Token: 0x04001B2F RID: 6959
		private static readonly IntPtr NativeMethodInfoPtr_LoadConfigSettings_Private_Static_Void_0;
	}
}
