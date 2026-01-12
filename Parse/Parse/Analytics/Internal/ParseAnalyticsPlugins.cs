using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Parse.Core.Internal;

namespace Parse.Analytics.Internal
{
	// Token: 0x02000167 RID: 359
	public class ParseAnalyticsPlugins : Object
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00047030 File Offset: 0x00045230
		public unsafe static IParseAnalyticsPlugins Instance
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1029442, RefRangeEnd = 1029444, XrefRangeStart = 1029418, XrefRangeEnd = 1029442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsPlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseAnalyticsPlugins_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsPlugins>(intPtr3) : null;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00047078 File Offset: 0x00045278
		public unsafe virtual IParseCorePlugins CorePlugins
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1029453, RefRangeEnd = 1029454, XrefRangeStart = 1029444, XrefRangeEnd = 1029453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr3) : null;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000470D0 File Offset: 0x000452D0
		public unsafe virtual IParseAnalyticsController AnalyticsController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029454, XrefRangeEnd = 1029468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsPlugins.NativeMethodInfoPtr_get_AnalyticsController_Public_Virtual_Final_New_get_IParseAnalyticsController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsController>(intPtr3) : null;
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x00047128 File Offset: 0x00045328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1029468, XrefRangeEnd = 1029475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseAnalyticsPlugins()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseAnalyticsPlugins.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00047174 File Offset: 0x00045374
		// Note: this type is marked as 'beforefieldinit'.
		static ParseAnalyticsPlugins()
		{
			Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Analytics.Internal", "ParseAnalyticsPlugins");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr);
			ParseAnalyticsPlugins.NativeFieldInfoPtr_instanceMutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, "instanceMutex");
			ParseAnalyticsPlugins.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, "instance");
			ParseAnalyticsPlugins.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, "mutex");
			ParseAnalyticsPlugins.NativeFieldInfoPtr_corePlugins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, "corePlugins");
			ParseAnalyticsPlugins.NativeFieldInfoPtr_analyticsController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, "analyticsController");
			ParseAnalyticsPlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseAnalyticsPlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, 100664935);
			ParseAnalyticsPlugins.NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, 100664936);
			ParseAnalyticsPlugins.NativeMethodInfoPtr_get_AnalyticsController_Public_Virtual_Final_New_get_IParseAnalyticsController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, 100664937);
			ParseAnalyticsPlugins.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseAnalyticsPlugins>.NativeClassPtr, 100664938);
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00002409 File Offset: 0x00000609
		public ParseAnalyticsPlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x00047258 File Offset: 0x00045458
		// (set) Token: 0x06000D7D RID: 3453 RVA: 0x00047283 File Offset: 0x00045483
		public unsafe static Object instanceMutex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseAnalyticsPlugins.NativeFieldInfoPtr_instanceMutex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseAnalyticsPlugins.NativeFieldInfoPtr_instanceMutex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00047298 File Offset: 0x00045498
		// (set) Token: 0x06000D7F RID: 3455 RVA: 0x000472C3 File Offset: 0x000454C3
		public unsafe static IParseAnalyticsPlugins instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseAnalyticsPlugins.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsPlugins>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseAnalyticsPlugins.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000D80 RID: 3456 RVA: 0x000472D8 File Offset: 0x000454D8
		// (set) Token: 0x06000D81 RID: 3457 RVA: 0x0004730C File Offset: 0x0004550C
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000D82 RID: 3458 RVA: 0x00047334 File Offset: 0x00045534
		// (set) Token: 0x06000D83 RID: 3459 RVA: 0x00047368 File Offset: 0x00045568
		public unsafe IParseCorePlugins corePlugins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_corePlugins);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_corePlugins), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000D84 RID: 3460 RVA: 0x00047390 File Offset: 0x00045590
		// (set) Token: 0x06000D85 RID: 3461 RVA: 0x000473C4 File Offset: 0x000455C4
		public unsafe IParseAnalyticsController analyticsController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_analyticsController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseAnalyticsController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseAnalyticsPlugins.NativeFieldInfoPtr_analyticsController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeFieldInfoPtr_instanceMutex;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeFieldInfoPtr_corePlugins;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeFieldInfoPtr_analyticsController;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseAnalyticsPlugins_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_get_CorePlugins_Public_Virtual_Final_New_get_IParseCorePlugins_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_get_AnalyticsController_Public_Virtual_Final_New_get_IParseAnalyticsController_0;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
