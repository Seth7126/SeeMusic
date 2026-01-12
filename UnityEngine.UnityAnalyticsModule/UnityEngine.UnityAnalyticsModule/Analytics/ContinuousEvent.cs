using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Analytics
{
	// Token: 0x02000038 RID: 56
	public class ContinuousEvent : Object
	{
		// Token: 0x060000CE RID: 206 RVA: 0x000033A0 File Offset: 0x000015A0
		// Note: this type is marked as 'beforefieldinit'.
		static ContinuousEvent()
		{
			Il2CppClassPointerStore<ContinuousEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityAnalyticsModule.dll", "UnityEngine.Analytics", "ContinuousEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContinuousEvent>.NativeClassPtr);
			ContinuousEvent.InternalRegisterCollectorDelegateField = IL2CPP.ResolveICall<ContinuousEvent.InternalRegisterCollectorDelegate>("UnityEngine.Analytics.ContinuousEvent::InternalRegisterCollector");
			ContinuousEvent.InternalSetEventHistogramThresholdsDelegateField = IL2CPP.ResolveICall<ContinuousEvent.InternalSetEventHistogramThresholdsDelegate>("UnityEngine.Analytics.ContinuousEvent::InternalSetEventHistogramThresholds");
			ContinuousEvent.InternalSetCustomEventHistogramThresholdsDelegateField = IL2CPP.ResolveICall<ContinuousEvent.InternalSetCustomEventHistogramThresholdsDelegate>("UnityEngine.Analytics.ContinuousEvent::InternalSetCustomEventHistogramThresholds");
			ContinuousEvent.InternalConfigureCustomEventDelegateField = IL2CPP.ResolveICall<ContinuousEvent.InternalConfigureCustomEventDelegate>("UnityEngine.Analytics.ContinuousEvent::InternalConfigureCustomEvent");
			ContinuousEvent.InternalConfigureEventDelegateField = IL2CPP.ResolveICall<ContinuousEvent.InternalConfigureEventDelegate>("UnityEngine.Analytics.ContinuousEvent::InternalConfigureEvent");
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000022B2 File Offset: 0x000004B2
		public ContinuousEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0000341C File Offset: 0x0000161C
		public static AnalyticsResult ConfigureCustomEvent(string customEventName, string metricName, float interval, float period, [Optional] bool enabled)
		{
			bool flag = string.IsNullOrEmpty(customEventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !ContinuousEvent.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = ContinuousEvent.InternalConfigureCustomEvent(customEventName, metricName, interval, period, enabled);
			}
			return analyticsResult;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00003460 File Offset: 0x00001660
		public static AnalyticsResult ConfigureEvent(string eventName, string metricName, float interval, float period, [Optional] bool enabled, [Optional] int ver, [Optional] string prefix)
		{
			bool flag = string.IsNullOrEmpty(eventName);
			if (flag)
			{
				throw new ArgumentException("Cannot set event name to an empty or null string");
			}
			bool flag2 = !ContinuousEvent.IsInitialized();
			AnalyticsResult analyticsResult;
			if (flag2)
			{
				analyticsResult = AnalyticsResult.NotInitialized;
			}
			else
			{
				analyticsResult = ContinuousEvent.InternalConfigureEvent(eventName, metricName, interval, period, enabled, ver, prefix);
			}
			return analyticsResult;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x000034A6 File Offset: 0x000016A6
		public static AnalyticsResult InternalRegisterCollector(string type, string metricName, Object collector)
		{
			return ContinuousEvent.InternalRegisterCollectorDelegateField(IL2CPP.ManagedStringToIl2Cpp(type), IL2CPP.ManagedStringToIl2Cpp(metricName), IL2CPP.Il2CppObjectBaseToPtr(collector));
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000034CD File Offset: 0x000016CD
		public static AnalyticsResult InternalSetEventHistogramThresholds(string type, string eventName, int count, Object data, int ver, string prefix)
		{
			return ContinuousEvent.InternalSetEventHistogramThresholdsDelegateField(IL2CPP.ManagedStringToIl2Cpp(type), IL2CPP.ManagedStringToIl2Cpp(eventName), count, IL2CPP.Il2CppObjectBaseToPtr(data), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00003505 File Offset: 0x00001705
		public static AnalyticsResult InternalSetCustomEventHistogramThresholds(string type, string eventName, int count, Object data)
		{
			return ContinuousEvent.InternalSetCustomEventHistogramThresholdsDelegateField(IL2CPP.ManagedStringToIl2Cpp(type), IL2CPP.ManagedStringToIl2Cpp(eventName), count, IL2CPP.Il2CppObjectBaseToPtr(data));
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00003530 File Offset: 0x00001730
		public static AnalyticsResult InternalConfigureCustomEvent(string customEventName, string metricName, float interval, float period, bool enabled)
		{
			return ContinuousEvent.InternalConfigureCustomEventDelegateField(IL2CPP.ManagedStringToIl2Cpp(customEventName), IL2CPP.ManagedStringToIl2Cpp(metricName), interval, period, enabled);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0000355A File Offset: 0x0000175A
		public static AnalyticsResult InternalConfigureEvent(string eventName, string metricName, float interval, float period, bool enabled, int ver, string prefix)
		{
			return ContinuousEvent.InternalConfigureEventDelegateField(IL2CPP.ManagedStringToIl2Cpp(eventName), IL2CPP.ManagedStringToIl2Cpp(metricName), interval, period, enabled, ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00003594 File Offset: 0x00001794
		public static bool IsInitialized()
		{
			return Analytics.IsInitialized();
		}

		// Token: 0x04000049 RID: 73
		private static readonly ContinuousEvent.InternalRegisterCollectorDelegate InternalRegisterCollectorDelegateField;

		// Token: 0x0400004A RID: 74
		private static readonly ContinuousEvent.InternalSetEventHistogramThresholdsDelegate InternalSetEventHistogramThresholdsDelegateField;

		// Token: 0x0400004B RID: 75
		private static readonly ContinuousEvent.InternalSetCustomEventHistogramThresholdsDelegate InternalSetCustomEventHistogramThresholdsDelegateField;

		// Token: 0x0400004C RID: 76
		private static readonly ContinuousEvent.InternalConfigureCustomEventDelegate InternalConfigureCustomEventDelegateField;

		// Token: 0x0400004D RID: 77
		private static readonly ContinuousEvent.InternalConfigureEventDelegate InternalConfigureEventDelegateField;

		// Token: 0x02000039 RID: 57
		// (Invoke) Token: 0x060000D9 RID: 217
		private delegate AnalyticsResult InternalRegisterCollectorDelegate(IntPtr type, IntPtr metricName, IntPtr collector);

		// Token: 0x0200003A RID: 58
		// (Invoke) Token: 0x060000DB RID: 219
		private delegate AnalyticsResult InternalSetEventHistogramThresholdsDelegate(IntPtr type, IntPtr eventName, int count, IntPtr data, int ver, IntPtr prefix);

		// Token: 0x0200003B RID: 59
		// (Invoke) Token: 0x060000DD RID: 221
		private delegate AnalyticsResult InternalSetCustomEventHistogramThresholdsDelegate(IntPtr type, IntPtr eventName, int count, IntPtr data);

		// Token: 0x0200003C RID: 60
		// (Invoke) Token: 0x060000DF RID: 223
		private delegate AnalyticsResult InternalConfigureCustomEventDelegate(IntPtr customEventName, IntPtr metricName, float interval, float period, bool enabled);

		// Token: 0x0200003D RID: 61
		// (Invoke) Token: 0x060000E1 RID: 225
		private delegate AnalyticsResult InternalConfigureEventDelegate(IntPtr eventName, IntPtr metricName, float interval, float period, bool enabled, int ver, IntPtr prefix);
	}
}
