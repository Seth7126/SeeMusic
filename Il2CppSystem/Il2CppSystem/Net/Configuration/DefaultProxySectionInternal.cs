using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x0200023F RID: 575
	public sealed class DefaultProxySectionInternal : Object
	{
		// Token: 0x060022C3 RID: 8899 RVA: 0x000ACE4C File Offset: 0x000AB04C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602211, XrefRangeEnd = 602212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWebProxy GetDefaultProxy_UsingOldMonoCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr_GetDefaultProxy_UsingOldMonoCode_Private_Static_IWebProxy_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000ACE94 File Offset: 0x000AB094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IWebProxy GetSystemWebProxy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr_GetSystemWebProxy_Private_Static_IWebProxy_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x000ACEDC File Offset: 0x000AB0DC
		public unsafe static Object ClassSyncObject
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 602212, XrefRangeEnd = 602221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr_get_ClassSyncObject_Internal_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060022C6 RID: 8902 RVA: 0x000ACF24 File Offset: 0x000AB124
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 602240, RefRangeEnd = 602241, XrefRangeStart = 602221, XrefRangeEnd = 602240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DefaultProxySectionInternal GetSection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr_GetSection_Internal_Static_DefaultProxySectionInternal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultProxySectionInternal>(intPtr3) : null;
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x000ACF6C File Offset: 0x000AB16C
		public unsafe IWebProxy WebProxy
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr_get_WebProxy_Internal_get_IWebProxy_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr3) : null;
			}
		}

		// Token: 0x060022C8 RID: 8904 RVA: 0x000ACFC4 File Offset: 0x000AB1C4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultProxySectionInternal()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultProxySectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060022C9 RID: 8905 RVA: 0x000AD010 File Offset: 0x000AB210
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultProxySectionInternal()
		{
			Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "DefaultProxySectionInternal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr);
			DefaultProxySectionInternal.NativeFieldInfoPtr_webProxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, "webProxy");
			DefaultProxySectionInternal.NativeFieldInfoPtr_classSyncObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, "classSyncObject");
			DefaultProxySectionInternal.NativeMethodInfoPtr_GetDefaultProxy_UsingOldMonoCode_Private_Static_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667406);
			DefaultProxySectionInternal.NativeMethodInfoPtr_GetSystemWebProxy_Private_Static_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667407);
			DefaultProxySectionInternal.NativeMethodInfoPtr_get_ClassSyncObject_Internal_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667408);
			DefaultProxySectionInternal.NativeMethodInfoPtr_GetSection_Internal_Static_DefaultProxySectionInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667409);
			DefaultProxySectionInternal.NativeMethodInfoPtr_get_WebProxy_Internal_get_IWebProxy_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667410);
			DefaultProxySectionInternal.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultProxySectionInternal>.NativeClassPtr, 100667411);
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x0000257C File Offset: 0x0000077C
		public DefaultProxySectionInternal(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x060022CB RID: 8907 RVA: 0x000AD0E0 File Offset: 0x000AB2E0
		// (set) Token: 0x060022CC RID: 8908 RVA: 0x000AD114 File Offset: 0x000AB314
		public unsafe IWebProxy webProxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultProxySectionInternal.NativeFieldInfoPtr_webProxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IWebProxy>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultProxySectionInternal.NativeFieldInfoPtr_webProxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x000AD13C File Offset: 0x000AB33C
		// (set) Token: 0x060022CE RID: 8910 RVA: 0x000AD167 File Offset: 0x000AB367
		public unsafe static Object classSyncObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultProxySectionInternal.NativeFieldInfoPtr_classSyncObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultProxySectionInternal.NativeFieldInfoPtr_classSyncObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B1A RID: 6938
		private static readonly IntPtr NativeFieldInfoPtr_webProxy;

		// Token: 0x04001B1B RID: 6939
		private static readonly IntPtr NativeFieldInfoPtr_classSyncObject;

		// Token: 0x04001B1C RID: 6940
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultProxy_UsingOldMonoCode_Private_Static_IWebProxy_0;

		// Token: 0x04001B1D RID: 6941
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemWebProxy_Private_Static_IWebProxy_0;

		// Token: 0x04001B1E RID: 6942
		private static readonly IntPtr NativeMethodInfoPtr_get_ClassSyncObject_Internal_Static_get_Object_0;

		// Token: 0x04001B1F RID: 6943
		private static readonly IntPtr NativeMethodInfoPtr_GetSection_Internal_Static_DefaultProxySectionInternal_0;

		// Token: 0x04001B20 RID: 6944
		private static readonly IntPtr NativeMethodInfoPtr_get_WebProxy_Internal_get_IWebProxy_0;

		// Token: 0x04001B21 RID: 6945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
