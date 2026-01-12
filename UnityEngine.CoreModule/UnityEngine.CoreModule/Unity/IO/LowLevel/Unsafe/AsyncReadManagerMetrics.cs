using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Unity.IO.LowLevel.Unsafe
{
	// Token: 0x02000A48 RID: 2632
	public static class AsyncReadManagerMetrics
	{
		// Token: 0x06003636 RID: 13878 RVA: 0x000AEEA2 File Offset: 0x000AD0A2
		public static bool IsEnabled()
		{
			return AsyncReadManagerMetrics.IsEnabledDelegateField();
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000AEF9E File Offset: 0x000AD19E
		public static void ClearMetrics_Internal()
		{
			AsyncReadManagerMetrics.ClearMetrics_InternalDelegateField();
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x000AEFAA File Offset: 0x000AD1AA
		public static void ClearCompletedMetrics()
		{
			AsyncReadManagerMetrics.ClearMetrics_Internal();
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x000AEFB4 File Offset: 0x000AD1B4
		public static Il2CppReferenceArray<AsyncReadManagerRequestMetric> GetMetrics_Internal(bool clear)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetMetrics_InternalDelegateField(clear);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AsyncReadManagerRequestMetric>>(intPtr2) : null;
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x000AEFE7 File Offset: 0x000AD1E7
		public static void GetMetrics_NoAlloc_Internal(List<AsyncReadManagerRequestMetric> metrics, bool clear)
		{
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics), clear);
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x000AF000 File Offset: 0x000AD200
		public static Il2CppReferenceArray<AsyncReadManagerRequestMetric> GetMetrics_Filtered_Internal(AsyncReadManagerMetricsFilters filters, bool clear)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetMetrics_Filtered_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(filters), clear);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AsyncReadManagerRequestMetric>>(intPtr2) : null;
		}

		// Token: 0x0600363D RID: 13885 RVA: 0x000AF03C File Offset: 0x000AD23C
		public static void GetMetrics_NoAlloc_Filtered_Internal(List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters filters, bool clear)
		{
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_Filtered_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics), IL2CPP.Il2CppObjectBaseToPtr(filters), clear);
		}

		// Token: 0x0600363E RID: 13886 RVA: 0x000AF060 File Offset: 0x000AD260
		public static Il2CppReferenceArray<AsyncReadManagerRequestMetric> GetMetrics(AsyncReadManagerMetricsFilters filters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetMetrics_Filtered_Internal(filters, flag);
		}

		// Token: 0x0600363F RID: 13887 RVA: 0x000AF084 File Offset: 0x000AD284
		public static void GetMetrics(List<AsyncReadManagerRequestMetric> outMetrics, AsyncReadManagerMetricsFilters filters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_Filtered_Internal(outMetrics, filters, flag);
		}

		// Token: 0x06003640 RID: 13888 RVA: 0x000AF0A8 File Offset: 0x000AD2A8
		public static Il2CppReferenceArray<AsyncReadManagerRequestMetric> GetMetrics(AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetMetrics_Internal(flag);
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x000AF0CC File Offset: 0x000AD2CC
		public static void GetMetrics(List<AsyncReadManagerRequestMetric> outMetrics, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			AsyncReadManagerMetrics.GetMetrics_NoAlloc_Internal(outMetrics, flag);
		}

		// Token: 0x06003642 RID: 13890 RVA: 0x000AF0ED File Offset: 0x000AD2ED
		public static void StartCollectingMetrics()
		{
			AsyncReadManagerMetrics.StartCollectingMetricsDelegateField();
		}

		// Token: 0x06003643 RID: 13891 RVA: 0x000AF0F9 File Offset: 0x000AD2F9
		public static void StopCollectingMetrics()
		{
			AsyncReadManagerMetrics.StopCollectingMetricsDelegateField();
		}

		// Token: 0x06003644 RID: 13892 RVA: 0x000AF108 File Offset: 0x000AD308
		public static AsyncReadManagerSummaryMetrics GetSummaryMetrics_Internal(bool clear)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryMetrics_InternalDelegateField(clear);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x06003645 RID: 13893 RVA: 0x000AF13C File Offset: 0x000AD33C
		public static AsyncReadManagerSummaryMetrics GetCurrentSummaryMetrics(AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetSummaryMetrics_Internal(flag);
		}

		// Token: 0x06003646 RID: 13894 RVA: 0x000AF160 File Offset: 0x000AD360
		public static AsyncReadManagerSummaryMetrics GetSummaryMetricsWithFilters_Internal(AsyncReadManagerMetricsFilters metricsFilters, bool clear)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryMetricsWithFilters_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metricsFilters), clear);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x06003647 RID: 13895 RVA: 0x000AF19C File Offset: 0x000AD39C
		public static AsyncReadManagerSummaryMetrics GetCurrentSummaryMetrics(AsyncReadManagerMetricsFilters metricsFilters, AsyncReadManagerMetrics.Flags flags)
		{
			bool flag = (flags & AsyncReadManagerMetrics.Flags.ClearOnRead) == AsyncReadManagerMetrics.Flags.ClearOnRead;
			return AsyncReadManagerMetrics.GetSummaryMetricsWithFilters_Internal(metricsFilters, flag);
		}

		// Token: 0x06003648 RID: 13896 RVA: 0x000AF1C0 File Offset: 0x000AD3C0
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics_Internal(Il2CppReferenceArray<AsyncReadManagerRequestMetric> metrics)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryOfMetrics_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x06003649 RID: 13897 RVA: 0x000AF1F8 File Offset: 0x000AD3F8
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(Il2CppReferenceArray<AsyncReadManagerRequestMetric> metrics)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetrics_Internal(metrics);
		}

		// Token: 0x0600364A RID: 13898 RVA: 0x000AF210 File Offset: 0x000AD410
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics_FromContainer_Internal(List<AsyncReadManagerRequestMetric> metrics)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryOfMetrics_FromContainer_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x0600364B RID: 13899 RVA: 0x000AF248 File Offset: 0x000AD448
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(List<AsyncReadManagerRequestMetric> metrics)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetrics_FromContainer_Internal(metrics);
		}

		// Token: 0x0600364C RID: 13900 RVA: 0x000AF260 File Offset: 0x000AD460
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetricsWithFilters_Internal(Il2CppReferenceArray<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics), IL2CPP.Il2CppObjectBaseToPtr(metricsFilters));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x0600364D RID: 13901 RVA: 0x000AF2A4 File Offset: 0x000AD4A4
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(Il2CppReferenceArray<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_Internal(metrics, metricsFilters);
		}

		// Token: 0x0600364E RID: 13902 RVA: 0x000AF2C0 File Offset: 0x000AD4C0
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetricsWithFilters_FromContainer_Internal(List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			IntPtr intPtr = AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_FromContainer_InternalDelegateField(IL2CPP.Il2CppObjectBaseToPtr(metrics), IL2CPP.Il2CppObjectBaseToPtr(metricsFilters));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncReadManagerSummaryMetrics>(intPtr2) : null;
		}

		// Token: 0x0600364F RID: 13903 RVA: 0x000AF304 File Offset: 0x000AD504
		public static AsyncReadManagerSummaryMetrics GetSummaryOfMetrics(List<AsyncReadManagerRequestMetric> metrics, AsyncReadManagerMetricsFilters metricsFilters)
		{
			return AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_FromContainer_Internal(metrics, metricsFilters);
		}

		// Token: 0x06003650 RID: 13904 RVA: 0x000AF31D File Offset: 0x000AD51D
		public static ulong GetTotalSizeOfNonASRMReadsBytes(bool emptyAfterRead)
		{
			return AsyncReadManagerMetrics.GetTotalSizeOfNonASRMReadsBytesDelegateField(emptyAfterRead);
		}

		// Token: 0x0400240E RID: 9230
		private static readonly AsyncReadManagerMetrics.IsEnabledDelegate IsEnabledDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.IsEnabledDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::IsEnabled");

		// Token: 0x0400240F RID: 9231
		private static readonly AsyncReadManagerMetrics.ClearMetrics_InternalDelegate ClearMetrics_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.ClearMetrics_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::ClearMetrics_Internal");

		// Token: 0x04002410 RID: 9232
		private static readonly AsyncReadManagerMetrics.GetMetrics_InternalDelegate GetMetrics_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetMetrics_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetMetrics_Internal");

		// Token: 0x04002411 RID: 9233
		private static readonly AsyncReadManagerMetrics.GetMetrics_NoAlloc_InternalDelegate GetMetrics_NoAlloc_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetMetrics_NoAlloc_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetMetrics_NoAlloc_Internal");

		// Token: 0x04002412 RID: 9234
		private static readonly AsyncReadManagerMetrics.GetMetrics_Filtered_InternalDelegate GetMetrics_Filtered_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetMetrics_Filtered_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetMetrics_Filtered_Internal");

		// Token: 0x04002413 RID: 9235
		private static readonly AsyncReadManagerMetrics.GetMetrics_NoAlloc_Filtered_InternalDelegate GetMetrics_NoAlloc_Filtered_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetMetrics_NoAlloc_Filtered_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetMetrics_NoAlloc_Filtered_Internal");

		// Token: 0x04002414 RID: 9236
		private static readonly AsyncReadManagerMetrics.StartCollectingMetricsDelegate StartCollectingMetricsDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.StartCollectingMetricsDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::StartCollectingMetrics");

		// Token: 0x04002415 RID: 9237
		private static readonly AsyncReadManagerMetrics.StopCollectingMetricsDelegate StopCollectingMetricsDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.StopCollectingMetricsDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::StopCollectingMetrics");

		// Token: 0x04002416 RID: 9238
		private static readonly AsyncReadManagerMetrics.GetSummaryMetrics_InternalDelegate GetSummaryMetrics_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryMetrics_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryMetrics_Internal");

		// Token: 0x04002417 RID: 9239
		private static readonly AsyncReadManagerMetrics.GetSummaryMetricsWithFilters_InternalDelegate GetSummaryMetricsWithFilters_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryMetricsWithFilters_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryMetricsWithFilters_Internal");

		// Token: 0x04002418 RID: 9240
		private static readonly AsyncReadManagerMetrics.GetSummaryOfMetrics_InternalDelegate GetSummaryOfMetrics_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryOfMetrics_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryOfMetrics_Internal");

		// Token: 0x04002419 RID: 9241
		private static readonly AsyncReadManagerMetrics.GetSummaryOfMetrics_FromContainer_InternalDelegate GetSummaryOfMetrics_FromContainer_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryOfMetrics_FromContainer_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryOfMetrics_FromContainer_Internal");

		// Token: 0x0400241A RID: 9242
		private static readonly AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_InternalDelegate GetSummaryOfMetricsWithFilters_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryOfMetricsWithFilters_Internal");

		// Token: 0x0400241B RID: 9243
		private static readonly AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_FromContainer_InternalDelegate GetSummaryOfMetricsWithFilters_FromContainer_InternalDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetSummaryOfMetricsWithFilters_FromContainer_InternalDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetSummaryOfMetricsWithFilters_FromContainer_Internal");

		// Token: 0x0400241C RID: 9244
		private static readonly AsyncReadManagerMetrics.GetTotalSizeOfNonASRMReadsBytesDelegate GetTotalSizeOfNonASRMReadsBytesDelegateField = IL2CPP.ResolveICall<AsyncReadManagerMetrics.GetTotalSizeOfNonASRMReadsBytesDelegate>("Unity.IO.LowLevel.Unsafe.AsyncReadManagerMetrics::GetTotalSizeOfNonASRMReadsBytes");

		// Token: 0x02000A49 RID: 2633
		public enum Flags
		{
			// Token: 0x0400241E RID: 9246
			None,
			// Token: 0x0400241F RID: 9247
			ClearOnRead
		}

		// Token: 0x02000A4A RID: 2634
		// (Invoke) Token: 0x06003652 RID: 13906
		private delegate bool IsEnabledDelegate();

		// Token: 0x02000A4B RID: 2635
		// (Invoke) Token: 0x06003654 RID: 13908
		private delegate void ClearMetrics_InternalDelegate();

		// Token: 0x02000A4C RID: 2636
		// (Invoke) Token: 0x06003656 RID: 13910
		private delegate IntPtr GetMetrics_InternalDelegate(bool clear);

		// Token: 0x02000A4D RID: 2637
		// (Invoke) Token: 0x06003658 RID: 13912
		private delegate void GetMetrics_NoAlloc_InternalDelegate(IntPtr metrics, bool clear);

		// Token: 0x02000A4E RID: 2638
		// (Invoke) Token: 0x0600365A RID: 13914
		private delegate IntPtr GetMetrics_Filtered_InternalDelegate(IntPtr filters, bool clear);

		// Token: 0x02000A4F RID: 2639
		// (Invoke) Token: 0x0600365C RID: 13916
		private delegate void GetMetrics_NoAlloc_Filtered_InternalDelegate(IntPtr metrics, IntPtr filters, bool clear);

		// Token: 0x02000A50 RID: 2640
		// (Invoke) Token: 0x0600365E RID: 13918
		private delegate void StartCollectingMetricsDelegate();

		// Token: 0x02000A51 RID: 2641
		// (Invoke) Token: 0x06003660 RID: 13920
		private delegate void StopCollectingMetricsDelegate();

		// Token: 0x02000A52 RID: 2642
		// (Invoke) Token: 0x06003662 RID: 13922
		private delegate IntPtr GetSummaryMetrics_InternalDelegate(bool clear);

		// Token: 0x02000A53 RID: 2643
		// (Invoke) Token: 0x06003664 RID: 13924
		private delegate IntPtr GetSummaryMetricsWithFilters_InternalDelegate(IntPtr metricsFilters, bool clear);

		// Token: 0x02000A54 RID: 2644
		// (Invoke) Token: 0x06003666 RID: 13926
		private delegate IntPtr GetSummaryOfMetrics_InternalDelegate(IntPtr metrics);

		// Token: 0x02000A55 RID: 2645
		// (Invoke) Token: 0x06003668 RID: 13928
		private delegate IntPtr GetSummaryOfMetrics_FromContainer_InternalDelegate(IntPtr metrics);

		// Token: 0x02000A56 RID: 2646
		// (Invoke) Token: 0x0600366A RID: 13930
		private delegate IntPtr GetSummaryOfMetricsWithFilters_InternalDelegate(IntPtr metrics, IntPtr metricsFilters);

		// Token: 0x02000A57 RID: 2647
		// (Invoke) Token: 0x0600366C RID: 13932
		private delegate IntPtr GetSummaryOfMetricsWithFilters_FromContainer_InternalDelegate(IntPtr metrics, IntPtr metricsFilters);

		// Token: 0x02000A58 RID: 2648
		// (Invoke) Token: 0x0600366E RID: 13934
		private delegate ulong GetTotalSizeOfNonASRMReadsBytesDelegate(bool emptyAfterRead);
	}
}
