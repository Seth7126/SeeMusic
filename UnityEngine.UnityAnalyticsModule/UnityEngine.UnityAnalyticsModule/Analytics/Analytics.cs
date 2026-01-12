using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.Analytics
{
	// Token: 0x0200004D RID: 77
	public static class Analytics : Object
	{
		// Token: 0x06000122 RID: 290 RVA: 0x00003C78 File Offset: 0x00001E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181878, XrefRangeEnd = 1181880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInitialized()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Analytics.NativeMethodInfoPtr_IsInitialized_Internal_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00003CBC File Offset: 0x00001EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181880, XrefRangeEnd = 1181882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnalyticsResult SendCustomEventName(string customEventName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(customEventName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Analytics.NativeMethodInfoPtr_SendCustomEventName_Private_Static_AnalyticsResult_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00003D14 File Offset: 0x00001F14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181882, XrefRangeEnd = 1181884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnalyticsResult SendCustomEvent(CustomEventData eventData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Analytics.NativeMethodInfoPtr_SendCustomEvent_Private_Static_AnalyticsResult_CustomEventData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00003D6C File Offset: 0x00001F6C
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 1181899, RefRangeEnd = 1181922, XrefRangeStart = 1181884, XrefRangeEnd = 1181899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AnalyticsResult CustomEvent(string customEventName, IDictionary<string, Object> eventData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(customEventName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Analytics.NativeMethodInfoPtr_CustomEvent_Public_Static_AnalyticsResult_String_IDictionary_2_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00003DDC File Offset: 0x00001FDC
		// Note: this type is marked as 'beforefieldinit'.
		static Analytics()
		{
			Il2CppClassPointerStore<Analytics>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityAnalyticsModule.dll", "UnityEngine.Analytics", "Analytics");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Analytics>.NativeClassPtr);
			Analytics.NativeMethodInfoPtr_IsInitialized_Internal_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Analytics>.NativeClassPtr, 100663309);
			Analytics.NativeMethodInfoPtr_SendCustomEventName_Private_Static_AnalyticsResult_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Analytics>.NativeClassPtr, 100663310);
			Analytics.NativeMethodInfoPtr_SendCustomEvent_Private_Static_AnalyticsResult_CustomEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Analytics>.NativeClassPtr, 100663311);
			Analytics.NativeMethodInfoPtr_CustomEvent_Public_Static_AnalyticsResult_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Analytics>.NativeClassPtr, 100663312);
			Analytics.ResumeInitializationInternalDelegateField = IL2CPP.ResolveICall<Analytics.ResumeInitializationInternalDelegate>("UnityEngine.Analytics.Analytics::ResumeInitializationInternal");
			Analytics.get_initializeOnStartupInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_initializeOnStartupInternalDelegate>("UnityEngine.Analytics.Analytics::get_initializeOnStartupInternal");
			Analytics.set_initializeOnStartupInternalDelegateField = IL2CPP.ResolveICall<Analytics.set_initializeOnStartupInternalDelegate>("UnityEngine.Analytics.Analytics::set_initializeOnStartupInternal");
			Analytics.get_enabledInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_enabledInternalDelegate>("UnityEngine.Analytics.Analytics::get_enabledInternal");
			Analytics.set_enabledInternalDelegateField = IL2CPP.ResolveICall<Analytics.set_enabledInternalDelegate>("UnityEngine.Analytics.Analytics::set_enabledInternal");
			Analytics.get_playerOptedOutInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_playerOptedOutInternalDelegate>("UnityEngine.Analytics.Analytics::get_playerOptedOutInternal");
			Analytics.get_eventUrlInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_eventUrlInternalDelegate>("UnityEngine.Analytics.Analytics::get_eventUrlInternal");
			Analytics.get_configUrlInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_configUrlInternalDelegate>("UnityEngine.Analytics.Analytics::get_configUrlInternal");
			Analytics.get_dashboardUrlInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_dashboardUrlInternalDelegate>("UnityEngine.Analytics.Analytics::get_dashboardUrlInternal");
			Analytics.get_limitUserTrackingInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_limitUserTrackingInternalDelegate>("UnityEngine.Analytics.Analytics::get_limitUserTrackingInternal");
			Analytics.set_limitUserTrackingInternalDelegateField = IL2CPP.ResolveICall<Analytics.set_limitUserTrackingInternalDelegate>("UnityEngine.Analytics.Analytics::set_limitUserTrackingInternal");
			Analytics.get_deviceStatsEnabledInternalDelegateField = IL2CPP.ResolveICall<Analytics.get_deviceStatsEnabledInternalDelegate>("UnityEngine.Analytics.Analytics::get_deviceStatsEnabledInternal");
			Analytics.set_deviceStatsEnabledInternalDelegateField = IL2CPP.ResolveICall<Analytics.set_deviceStatsEnabledInternalDelegate>("UnityEngine.Analytics.Analytics::set_deviceStatsEnabledInternal");
			Analytics.FlushArchivedEventsDelegateField = IL2CPP.ResolveICall<Analytics.FlushArchivedEventsDelegate>("UnityEngine.Analytics.Analytics::FlushArchivedEvents");
			Analytics.TransactionDelegateField = IL2CPP.ResolveICall<Analytics.TransactionDelegate>("UnityEngine.Analytics.Analytics::Transaction");
			Analytics.IsCustomEventWithLimitEnabledDelegateField = IL2CPP.ResolveICall<Analytics.IsCustomEventWithLimitEnabledDelegate>("UnityEngine.Analytics.Analytics::IsCustomEventWithLimitEnabled");
			Analytics.EnableCustomEventWithLimitDelegateField = IL2CPP.ResolveICall<Analytics.EnableCustomEventWithLimitDelegate>("UnityEngine.Analytics.Analytics::EnableCustomEventWithLimit");
			Analytics.IsEventWithLimitEnabledDelegateField = IL2CPP.ResolveICall<Analytics.IsEventWithLimitEnabledDelegate>("UnityEngine.Analytics.Analytics::IsEventWithLimitEnabled");
			Analytics.EnableEventWithLimitDelegateField = IL2CPP.ResolveICall<Analytics.EnableEventWithLimitDelegate>("UnityEngine.Analytics.Analytics::EnableEventWithLimit");
			Analytics.RegisterEventWithLimitDelegateField = IL2CPP.ResolveICall<Analytics.RegisterEventWithLimitDelegate>("UnityEngine.Analytics.Analytics::RegisterEventWithLimit");
			Analytics.RegisterEventsWithLimitDelegateField = IL2CPP.ResolveICall<Analytics.RegisterEventsWithLimitDelegate>("UnityEngine.Analytics.Analytics::RegisterEventsWithLimit");
			Analytics.SendEventWithLimitDelegateField = IL2CPP.ResolveICall<Analytics.SendEventWithLimitDelegate>("UnityEngine.Analytics.Analytics::SendEventWithLimit");
			Analytics.SetEventWithLimitEndPointDelegateField = IL2CPP.ResolveICall<Analytics.SetEventWithLimitEndPointDelegate>("UnityEngine.Analytics.Analytics::SetEventWithLimitEndPoint");
			Analytics.SetEventWithLimitPriorityDelegateField = IL2CPP.ResolveICall<Analytics.SetEventWithLimitPriorityDelegate>("UnityEngine.Analytics.Analytics::SetEventWithLimitPriority");
			Analytics.QueueEventDelegateField = IL2CPP.ResolveICall<Analytics.QueueEventDelegate>("UnityEngine.Analytics.Analytics::QueueEvent");
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000022B2 File Offset: 0x000004B2
		public Analytics(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00003FD4 File Offset: 0x000021D4
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00003FFC File Offset: 0x000021FC
		public static bool initializeOnStartup
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				return !flag && Analytics.initializeOnStartupInternal;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					Analytics.initializeOnStartupInternal = value;
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000401C File Offset: 0x0000221C
		public static AnalyticsResult ResumeInitialization()
		{
			bool flag = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.ResumeInitializationInternal();
			}
			return analyticsResult;
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00004043 File Offset: 0x00002243
		public static AnalyticsResult ResumeInitializationInternal()
		{
			return Analytics.ResumeInitializationInternalDelegateField();
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600012C RID: 300 RVA: 0x0000404F File Offset: 0x0000224F
		// (set) Token: 0x0600012D RID: 301 RVA: 0x0000405B File Offset: 0x0000225B
		public static bool initializeOnStartupInternal
		{
			get
			{
				return Analytics.get_initializeOnStartupInternalDelegateField();
			}
			set
			{
				Analytics.set_initializeOnStartupInternalDelegateField(value);
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600012E RID: 302 RVA: 0x0000406B File Offset: 0x0000226B
		// (set) Token: 0x0600012F RID: 303 RVA: 0x00004077 File Offset: 0x00002277
		public static bool enabledInternal
		{
			get
			{
				return Analytics.get_enabledInternalDelegateField();
			}
			set
			{
				Analytics.set_enabledInternalDelegateField(value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00004087 File Offset: 0x00002287
		public static bool playerOptedOutInternal
		{
			get
			{
				return Analytics.get_playerOptedOutInternalDelegateField();
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000131 RID: 305 RVA: 0x00004094 File Offset: 0x00002294
		public static string eventUrlInternal
		{
			get
			{
				IntPtr intPtr = Analytics.get_eventUrlInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000132 RID: 306 RVA: 0x000040B8 File Offset: 0x000022B8
		public static string configUrlInternal
		{
			get
			{
				IntPtr intPtr = Analytics.get_configUrlInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000133 RID: 307 RVA: 0x000040DC File Offset: 0x000022DC
		public static string dashboardUrlInternal
		{
			get
			{
				IntPtr intPtr = Analytics.get_dashboardUrlInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004100 File Offset: 0x00002300
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0000410C File Offset: 0x0000230C
		public static bool limitUserTrackingInternal
		{
			get
			{
				return Analytics.get_limitUserTrackingInternalDelegateField();
			}
			set
			{
				Analytics.set_limitUserTrackingInternalDelegateField(value);
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000411C File Offset: 0x0000231C
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00004128 File Offset: 0x00002328
		public static bool deviceStatsEnabledInternal
		{
			get
			{
				return Analytics.get_deviceStatsEnabledInternalDelegateField();
			}
			set
			{
				Analytics.set_deviceStatsEnabledInternalDelegateField(value);
			}
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00004138 File Offset: 0x00002338
		public static bool FlushArchivedEvents()
		{
			return Analytics.FlushArchivedEventsDelegateField();
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00004144 File Offset: 0x00002344
		public static AnalyticsResult Transaction(string productId, double amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService)
		{
			return Analytics.TransactionDelegateField(IL2CPP.ManagedStringToIl2Cpp(productId), amount, IL2CPP.ManagedStringToIl2Cpp(currency), IL2CPP.ManagedStringToIl2Cpp(receiptPurchaseData), IL2CPP.ManagedStringToIl2Cpp(signature), usingIAPService);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000417C File Offset: 0x0000237C
		public static AnalyticsResult IsCustomEventWithLimitEnabled(string customEventName)
		{
			return Analytics.IsCustomEventWithLimitEnabledDelegateField(IL2CPP.ManagedStringToIl2Cpp(customEventName));
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00004191 File Offset: 0x00002391
		public static AnalyticsResult EnableCustomEventWithLimit(string customEventName, bool enable)
		{
			return Analytics.EnableCustomEventWithLimitDelegateField(IL2CPP.ManagedStringToIl2Cpp(customEventName), enable);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000041AA File Offset: 0x000023AA
		public static AnalyticsResult IsEventWithLimitEnabled(string eventName, int ver, string prefix)
		{
			return Analytics.IsEventWithLimitEnabledDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000041CC File Offset: 0x000023CC
		public static AnalyticsResult EnableEventWithLimit(string eventName, bool enable, int ver, string prefix)
		{
			return Analytics.EnableEventWithLimitDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), enable, ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000041F4 File Offset: 0x000023F4
		public static AnalyticsResult RegisterEventWithLimit(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo, bool notifyServer)
		{
			return Analytics.RegisterEventWithLimitDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), maxEventPerHour, maxItems, IL2CPP.ManagedStringToIl2Cpp(vendorKey), ver, IL2CPP.ManagedStringToIl2Cpp(prefix), IL2CPP.ManagedStringToIl2Cpp(assemblyInfo), notifyServer);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00004240 File Offset: 0x00002440
		public static AnalyticsResult RegisterEventsWithLimit(Il2CppStringArray eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo, bool notifyServer)
		{
			return Analytics.RegisterEventsWithLimitDelegateField(IL2CPP.Il2CppObjectBaseToPtr(eventName), maxEventPerHour, maxItems, IL2CPP.ManagedStringToIl2Cpp(vendorKey), ver, IL2CPP.ManagedStringToIl2Cpp(prefix), IL2CPP.ManagedStringToIl2Cpp(assemblyInfo), notifyServer);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000428B File Offset: 0x0000248B
		public static AnalyticsResult SendEventWithLimit(string eventName, Object parameters, int ver, string prefix)
		{
			return Analytics.SendEventWithLimitDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), IL2CPP.Il2CppObjectBaseToPtr(parameters), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000042B6 File Offset: 0x000024B6
		public static AnalyticsResult SetEventWithLimitEndPoint(string eventName, string endPoint, int ver, string prefix)
		{
			return Analytics.SetEventWithLimitEndPointDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), IL2CPP.ManagedStringToIl2Cpp(endPoint), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x06000142 RID: 322 RVA: 0x000042E1 File Offset: 0x000024E1
		public static AnalyticsResult SetEventWithLimitPriority(string eventName, AnalyticsEventPriority eventPriority, int ver, string prefix)
		{
			return Analytics.SetEventWithLimitPriorityDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), eventPriority, ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00004307 File Offset: 0x00002507
		public static bool QueueEvent(string eventName, Object parameters, int ver, string prefix)
		{
			return Analytics.QueueEventDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), IL2CPP.Il2CppObjectBaseToPtr(parameters), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00004334 File Offset: 0x00002534
		public static bool playerOptedOut
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				return !flag && Analytics.playerOptedOutInternal;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000435C File Offset: 0x0000255C
		public static string eventUrl
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Analytics.eventUrlInternal;
				}
				return text;
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00004388 File Offset: 0x00002588
		public static string dashboardUrl
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Analytics.dashboardUrlInternal;
				}
				return text;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000043B4 File Offset: 0x000025B4
		public static string configUrl
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = string.Empty;
				}
				else
				{
					text = Analytics.configUrlInternal;
				}
				return text;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000043E0 File Offset: 0x000025E0
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00004408 File Offset: 0x00002608
		public static bool limitUserTracking
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				return !flag && Analytics.limitUserTrackingInternal;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					Analytics.limitUserTrackingInternal = value;
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00004428 File Offset: 0x00002628
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00004450 File Offset: 0x00002650
		public static bool deviceStatsEnabled
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				return !flag && Analytics.deviceStatsEnabledInternal;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					Analytics.deviceStatsEnabledInternal = value;
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600014C RID: 332 RVA: 0x00004470 File Offset: 0x00002670
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00004498 File Offset: 0x00002698
		public static bool enabled
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				return !flag && Analytics.enabledInternal;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					Analytics.enabledInternal = value;
				}
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000044B8 File Offset: 0x000026B8
		public static AnalyticsResult FlushEvents()
		{
			bool flag = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = (Analytics.FlushArchivedEvents() ? AnalyticsResult.Ok : AnalyticsResult.NotInitialized);
			}
			return analyticsResult;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000044E8 File Offset: 0x000026E8
		public static AnalyticsResult SetUserId(string userId)
		{
			bool flag = string.IsNullOrEmpty(userId);
			if (flag)
			{
				throw new ArgumentException("Cannot set userId to an empty or null string");
			}
			return AnalyticsResult.InvalidData;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00004510 File Offset: 0x00002710
		public static AnalyticsResult SetUserGender(Gender gender)
		{
			return AnalyticsResult.InvalidData;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00004524 File Offset: 0x00002724
		public static AnalyticsResult SetUserBirthYear(int birthYear)
		{
			return AnalyticsResult.InvalidData;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00004538 File Offset: 0x00002738
		public static AnalyticsResult SendUserInfoEvent(Object param)
		{
			return AnalyticsResult.InvalidData;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000454C File Offset: 0x0000274C
		public static AnalyticsResult Transaction(string productId, decimal amount, string currency)
		{
			return Analytics.Transaction(productId, amount, currency, null, null, false);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000456C File Offset: 0x0000276C
		public static AnalyticsResult Transaction(string productId, decimal amount, string currency, string receiptPurchaseData, string signature)
		{
			return Analytics.Transaction(productId, amount, currency, receiptPurchaseData, signature, false);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000458C File Offset: 0x0000278C
		public static AnalyticsResult Transaction(string productId, decimal amount, string currency, string receiptPurchaseData, string signature, bool usingIAPService)
		{
			bool flag = string.IsNullOrEmpty(productId);
			if (flag)
			{
				throw new ArgumentException("Cannot set productId to an empty or null string");
			}
			bool flag2 = string.IsNullOrEmpty(currency);
			if (flag2)
			{
				throw new ArgumentException("Cannot set currency to an empty or null string");
			}
			bool flag3 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag3)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				bool flag4 = receiptPurchaseData == null;
				if (flag4)
				{
					receiptPurchaseData = string.Empty;
				}
				bool flag5 = signature == null;
				if (flag5)
				{
					signature = string.Empty;
				}
				analyticsResult = Analytics.Transaction(productId, Convert.ToDouble(amount), currency, receiptPurchaseData, signature, usingIAPService);
			}
			return analyticsResult;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00004610 File Offset: 0x00002810
		public static AnalyticsResult CustomEvent(string customEventName)
		{
			bool flag = string.IsNullOrEmpty(customEventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set custom event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.SendCustomEventName(customEventName);
			}
			return analyticsResult;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00004650 File Offset: 0x00002850
		public static AnalyticsResult CustomEvent(string customEventName, Vector3 position)
		{
			bool flag = string.IsNullOrEmpty(customEventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set custom event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				CustomEventData customEventData = new CustomEventData(customEventName);
				customEventData.AddDouble("x", (double)Convert.ToDecimal(position.x));
				customEventData.AddDouble("y", (double)Convert.ToDecimal(position.y));
				customEventData.AddDouble("z", (double)Convert.ToDecimal(position.z));
				AnalyticsResult analyticsResult2 = Analytics.SendCustomEvent(customEventData);
				customEventData.Dispose();
				analyticsResult = analyticsResult2;
			}
			return analyticsResult;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000046F8 File Offset: 0x000028F8
		public static AnalyticsResult EnableCustomEvent(string customEventName, bool enabled)
		{
			bool flag = string.IsNullOrEmpty(customEventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.EnableCustomEventWithLimit(customEventName, enabled);
			}
			return analyticsResult;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00004738 File Offset: 0x00002938
		public static AnalyticsResult IsCustomEventEnabled(string customEventName)
		{
			bool flag = string.IsNullOrEmpty(customEventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.IsCustomEventWithLimitEnabled(customEventName);
			}
			return analyticsResult;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00004778 File Offset: 0x00002978
		public static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, [Optional] string vendorKey, [Optional] string prefix)
		{
			string text = string.Empty;
			text = Assembly.GetCallingAssembly().FullName;
			return Analytics.RegisterEvent(eventName, maxEventPerHour, maxItems, vendorKey, 1, prefix, text);
		}

		// Token: 0x0600015B RID: 347 RVA: 0x000047A8 File Offset: 0x000029A8
		public static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, [Optional] string prefix)
		{
			string text = string.Empty;
			text = Assembly.GetCallingAssembly().FullName;
			return Analytics.RegisterEvent(eventName, maxEventPerHour, maxItems, vendorKey, ver, prefix, text);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x000047DC File Offset: 0x000029DC
		public static AnalyticsResult RegisterEvent(string eventName, int maxEventPerHour, int maxItems, string vendorKey, int ver, string prefix, string assemblyInfo)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.RegisterEventWithLimit(eventName, maxEventPerHour, maxItems, vendorKey, ver, prefix, assemblyInfo, true);
			}
			return analyticsResult;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00004824 File Offset: 0x00002A24
		public static AnalyticsResult SendEvent(string eventName, Object parameters, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = parameters == null;
			if (flag2)
			{
				throw new ArgumentException("Cannot set parameters to null");
			}
			bool flag3 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag3)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.SendEventWithLimit(eventName, parameters, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00004878 File Offset: 0x00002A78
		public static AnalyticsResult SetEventEndPoint(string eventName, string endPoint, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = endPoint == null;
			if (flag2)
			{
				throw new ArgumentException("Cannot set parameters to null");
			}
			bool flag3 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag3)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.SetEventWithLimitEndPoint(eventName, endPoint, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000048CC File Offset: 0x00002ACC
		public static AnalyticsResult SetEventPriority(string eventName, AnalyticsEventPriority eventPriority, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.SetEventWithLimitPriority(eventName, eventPriority, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000490C File Offset: 0x00002B0C
		public static AnalyticsResult EnableEvent(string eventName, bool enabled, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.EnableEventWithLimit(eventName, enabled, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x06000161 RID: 353 RVA: 0x0000494C File Offset: 0x00002B4C
		public static AnalyticsResult IsEventEnabled(string eventName, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !Analytics.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = Analytics.IsEventWithLimitEnabled(eventName, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_IsInitialized_Internal_Static_Boolean_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_SendCustomEventName_Private_Static_AnalyticsResult_String_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_SendCustomEvent_Private_Static_AnalyticsResult_CustomEventData_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_CustomEvent_Public_Static_AnalyticsResult_String_IDictionary_2_String_Object_0;

		// Token: 0x0400006A RID: 106
		private static readonly Analytics.ResumeInitializationInternalDelegate ResumeInitializationInternalDelegateField;

		// Token: 0x0400006B RID: 107
		private static readonly Analytics.get_initializeOnStartupInternalDelegate get_initializeOnStartupInternalDelegateField;

		// Token: 0x0400006C RID: 108
		private static readonly Analytics.set_initializeOnStartupInternalDelegate set_initializeOnStartupInternalDelegateField;

		// Token: 0x0400006D RID: 109
		private static readonly Analytics.get_enabledInternalDelegate get_enabledInternalDelegateField;

		// Token: 0x0400006E RID: 110
		private static readonly Analytics.set_enabledInternalDelegate set_enabledInternalDelegateField;

		// Token: 0x0400006F RID: 111
		private static readonly Analytics.get_playerOptedOutInternalDelegate get_playerOptedOutInternalDelegateField;

		// Token: 0x04000070 RID: 112
		private static readonly Analytics.get_eventUrlInternalDelegate get_eventUrlInternalDelegateField;

		// Token: 0x04000071 RID: 113
		private static readonly Analytics.get_configUrlInternalDelegate get_configUrlInternalDelegateField;

		// Token: 0x04000072 RID: 114
		private static readonly Analytics.get_dashboardUrlInternalDelegate get_dashboardUrlInternalDelegateField;

		// Token: 0x04000073 RID: 115
		private static readonly Analytics.get_limitUserTrackingInternalDelegate get_limitUserTrackingInternalDelegateField;

		// Token: 0x04000074 RID: 116
		private static readonly Analytics.set_limitUserTrackingInternalDelegate set_limitUserTrackingInternalDelegateField;

		// Token: 0x04000075 RID: 117
		private static readonly Analytics.get_deviceStatsEnabledInternalDelegate get_deviceStatsEnabledInternalDelegateField;

		// Token: 0x04000076 RID: 118
		private static readonly Analytics.set_deviceStatsEnabledInternalDelegate set_deviceStatsEnabledInternalDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly Analytics.FlushArchivedEventsDelegate FlushArchivedEventsDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly Analytics.TransactionDelegate TransactionDelegateField;

		// Token: 0x04000079 RID: 121
		private static readonly Analytics.IsCustomEventWithLimitEnabledDelegate IsCustomEventWithLimitEnabledDelegateField;

		// Token: 0x0400007A RID: 122
		private static readonly Analytics.EnableCustomEventWithLimitDelegate EnableCustomEventWithLimitDelegateField;

		// Token: 0x0400007B RID: 123
		private static readonly Analytics.IsEventWithLimitEnabledDelegate IsEventWithLimitEnabledDelegateField;

		// Token: 0x0400007C RID: 124
		private static readonly Analytics.EnableEventWithLimitDelegate EnableEventWithLimitDelegateField;

		// Token: 0x0400007D RID: 125
		private static readonly Analytics.RegisterEventWithLimitDelegate RegisterEventWithLimitDelegateField;

		// Token: 0x0400007E RID: 126
		private static readonly Analytics.RegisterEventsWithLimitDelegate RegisterEventsWithLimitDelegateField;

		// Token: 0x0400007F RID: 127
		private static readonly Analytics.SendEventWithLimitDelegate SendEventWithLimitDelegateField;

		// Token: 0x04000080 RID: 128
		private static readonly Analytics.SetEventWithLimitEndPointDelegate SetEventWithLimitEndPointDelegateField;

		// Token: 0x04000081 RID: 129
		private static readonly Analytics.SetEventWithLimitPriorityDelegate SetEventWithLimitPriorityDelegateField;

		// Token: 0x04000082 RID: 130
		private static readonly Analytics.QueueEventDelegate QueueEventDelegateField;

		// Token: 0x0200004E RID: 78
		// (Invoke) Token: 0x06000163 RID: 355
		private delegate AnalyticsResult ResumeInitializationInternalDelegate();

		// Token: 0x0200004F RID: 79
		// (Invoke) Token: 0x06000165 RID: 357
		private delegate bool get_initializeOnStartupInternalDelegate();

		// Token: 0x02000050 RID: 80
		// (Invoke) Token: 0x06000167 RID: 359
		private delegate void set_initializeOnStartupInternalDelegate(bool value);

		// Token: 0x02000051 RID: 81
		// (Invoke) Token: 0x06000169 RID: 361
		private delegate bool get_enabledInternalDelegate();

		// Token: 0x02000052 RID: 82
		// (Invoke) Token: 0x0600016B RID: 363
		private delegate void set_enabledInternalDelegate(bool value);

		// Token: 0x02000053 RID: 83
		// (Invoke) Token: 0x0600016D RID: 365
		private delegate bool get_playerOptedOutInternalDelegate();

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x0600016F RID: 367
		private delegate IntPtr get_eventUrlInternalDelegate();

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000171 RID: 369
		private delegate IntPtr get_configUrlInternalDelegate();

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x06000173 RID: 371
		private delegate IntPtr get_dashboardUrlInternalDelegate();

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x06000175 RID: 373
		private delegate bool get_limitUserTrackingInternalDelegate();

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x06000177 RID: 375
		private delegate void set_limitUserTrackingInternalDelegate(bool value);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x06000179 RID: 377
		private delegate bool get_deviceStatsEnabledInternalDelegate();

		// Token: 0x0200005A RID: 90
		// (Invoke) Token: 0x0600017B RID: 379
		private delegate void set_deviceStatsEnabledInternalDelegate(bool value);

		// Token: 0x0200005B RID: 91
		// (Invoke) Token: 0x0600017D RID: 381
		private delegate bool FlushArchivedEventsDelegate();

		// Token: 0x0200005C RID: 92
		// (Invoke) Token: 0x0600017F RID: 383
		private delegate AnalyticsResult TransactionDelegate(IntPtr productId, double amount, IntPtr currency, IntPtr receiptPurchaseData, IntPtr signature, bool usingIAPService);

		// Token: 0x0200005D RID: 93
		// (Invoke) Token: 0x06000181 RID: 385
		private delegate AnalyticsResult IsCustomEventWithLimitEnabledDelegate(IntPtr customEventName);

		// Token: 0x0200005E RID: 94
		// (Invoke) Token: 0x06000183 RID: 387
		private delegate AnalyticsResult EnableCustomEventWithLimitDelegate(IntPtr customEventName, bool enable);

		// Token: 0x0200005F RID: 95
		// (Invoke) Token: 0x06000185 RID: 389
		private delegate AnalyticsResult IsEventWithLimitEnabledDelegate(IntPtr eventName, int ver, IntPtr prefix);

		// Token: 0x02000060 RID: 96
		// (Invoke) Token: 0x06000187 RID: 391
		private delegate AnalyticsResult EnableEventWithLimitDelegate(IntPtr eventName, bool enable, int ver, IntPtr prefix);

		// Token: 0x02000061 RID: 97
		// (Invoke) Token: 0x06000189 RID: 393
		private delegate AnalyticsResult RegisterEventWithLimitDelegate(IntPtr eventName, int maxEventPerHour, int maxItems, IntPtr vendorKey, int ver, IntPtr prefix, IntPtr assemblyInfo, bool notifyServer);

		// Token: 0x02000062 RID: 98
		// (Invoke) Token: 0x0600018B RID: 395
		private delegate AnalyticsResult RegisterEventsWithLimitDelegate(IntPtr eventName, int maxEventPerHour, int maxItems, IntPtr vendorKey, int ver, IntPtr prefix, IntPtr assemblyInfo, bool notifyServer);

		// Token: 0x02000063 RID: 99
		// (Invoke) Token: 0x0600018D RID: 397
		private delegate AnalyticsResult SendEventWithLimitDelegate(IntPtr eventName, IntPtr parameters, int ver, IntPtr prefix);

		// Token: 0x02000064 RID: 100
		// (Invoke) Token: 0x0600018F RID: 399
		private delegate AnalyticsResult SetEventWithLimitEndPointDelegate(IntPtr eventName, IntPtr endPoint, int ver, IntPtr prefix);

		// Token: 0x02000065 RID: 101
		// (Invoke) Token: 0x06000191 RID: 401
		private delegate AnalyticsResult SetEventWithLimitPriorityDelegate(IntPtr eventName, AnalyticsEventPriority eventPriority, int ver, IntPtr prefix);

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x06000193 RID: 403
		private delegate bool QueueEventDelegate(IntPtr eventName, IntPtr parameters, int ver, IntPtr prefix);
	}
}
