using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMicrosoft.Win32;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Globalization;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public sealed class TimeZoneInfo : Object
	{
		// Token: 0x06000679 RID: 1657 RVA: 0x000269C4 File Offset: 0x00024BC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214767, XrefRangeEnd = 1214776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateAllSystemTimeZones(TimeZoneInfo.CachedData cachedData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_PopulateAllSystemTimeZones_Private_Static_Void_CachedData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00026A10 File Offset: 0x00024C10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1214795, RefRangeEnd = 1214797, XrefRangeStart = 1214776, XrefRangeEnd = 1214795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PopulateAllSystemTimeZonesFromRegistry(TimeZoneInfo.CachedData cachedData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_PopulateAllSystemTimeZonesFromRegistry_Private_Static_Void_CachedData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00026A5C File Offset: 0x00024C5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1214830, RefRangeEnd = 1214832, XrefRangeStart = 1214797, XrefRangeEnd = 1214830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION zone, bool dstDisabled)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &zone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstDisabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_byref_TIME_ZONE_INFORMATION_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00026AD0 File Offset: 0x00024CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214832, XrefRangeEnd = 1214833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckDaylightSavingTimeNotSupported([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION timeZone)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZone;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CheckDaylightSavingTimeNotSupported_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00026B24 File Offset: 0x00024D24
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1214860, RefRangeEnd = 1214864, XrefRangeStart = 1214833, XrefRangeEnd = 1214860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation([In] ref Interop.Kernel32.REG_TZI_FORMAT timeZoneInformation, DateTime startDate, DateTime endDate, int defaultBaseUtcOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZoneInformation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endDate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBaseUtcOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Private_Static_AdjustmentRule_byref_REG_TZI_FORMAT_DateTime_DateTime_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr3) : null;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00026BB8 File Offset: 0x00024DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214864, XrefRangeEnd = 1214884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FindIdFromTimeZoneInformation([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION timeZone, out bool dstDisabled)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstDisabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_FindIdFromTimeZoneInformation_Private_Static_String_byref_TIME_ZONE_INFORMATION_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00026C1C File Offset: 0x00024E1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1214896, RefRangeEnd = 1214897, XrefRangeStart = 1214884, XrefRangeEnd = 1214896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo GetLocalTimeZone(TimeZoneInfo.CachedData cachedData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZone_Private_Static_TimeZoneInfo_CachedData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00026C7C File Offset: 0x00024E7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1214907, RefRangeEnd = 1214909, XrefRangeStart = 1214897, XrefRangeEnd = 1214907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo GetLocalTimeZoneFromWin32Data([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION timeZoneInformation, bool dstDisabled)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZoneInformation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstDisabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZoneFromWin32Data_Private_Static_TimeZoneInfo_byref_TIME_ZONE_INFORMATION_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00026CEC File Offset: 0x00024EEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1214958, RefRangeEnd = 1214959, XrefRangeStart = 1214909, XrefRangeEnd = 1214958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetDateTimeNowUtcOffsetFromUtc(DateTime time, out bool isAmbiguousLocalDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAmbiguousLocalDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDateTimeNowUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00026D54 File Offset: 0x00024F54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1214968, RefRangeEnd = 1214970, XrefRangeStart = 1214959, XrefRangeEnd = 1214968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TransitionTimeFromTimeZoneInformation([In] ref Interop.Kernel32.REG_TZI_FORMAT timeZoneInformation, out TimeZoneInfo.TransitionTime transitionTime, bool readStartDate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZoneInformation;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &transitionTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readStartDate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_byref_REG_TZI_FORMAT_byref_TransitionTime_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00026DD0 File Offset: 0x00024FD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1215070, RefRangeEnd = 1215071, XrefRangeStart = 1214970, XrefRangeEnd = 1215070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCreateAdjustmentRules(string id, [In] ref Interop.Kernel32.REG_TZI_FORMAT defaultTimeZoneInformation, out Il2CppReferenceArray<TimeZoneInfo.AdjustmentRule> rules, out Exception e, int defaultBaseUtcOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &defaultTimeZoneInformation;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBaseUtcOffset;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryCreateAdjustmentRules_Private_Static_Boolean_String_byref_REG_TZI_FORMAT_byref_Il2CppReferenceArray_1_AdjustmentRule_byref_Exception_Int32_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			rules = ((intPtr5 == 0) ? null : new Il2CppReferenceArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			e = ((intPtr6 == 0) ? null : new Exception(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00026EB0 File Offset: 0x000250B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215075, RefRangeEnd = 1215077, XrefRangeStart = 1215071, XrefRangeEnd = 1215075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetTimeZoneEntryFromRegistry(RegistryKey key, string name, out Interop.Kernel32.REG_TZI_FORMAT dtzi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dtzi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneEntryFromRegistry_Private_Static_Boolean_RegistryKey_String_byref_REG_TZI_FORMAT_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00026F34 File Offset: 0x00025134
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215077, XrefRangeEnd = 1215078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCompareStandardDate([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION timeZone, [In] ref Interop.Kernel32.REG_TZI_FORMAT registryTimeZoneInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &registryTimeZoneInfo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryCompareStandardDate_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_byref_REG_TZI_FORMAT_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00026F9C File Offset: 0x0002519C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1215125, RefRangeEnd = 1215126, XrefRangeStart = 1215078, XrefRangeEnd = 1215125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryCompareTimeZoneInformationToRegistry([In] ref Interop.Kernel32.TIME_ZONE_INFORMATION timeZone, string id, out bool dstDisabled)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &timeZone;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &dstDisabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryCompareTimeZoneInformationToRegistry_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_String_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0002701C File Offset: 0x0002521C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1215153, RefRangeEnd = 1215156, XrefRangeStart = 1215126, XrefRangeEnd = 1215153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TryGetLocalizedNameByMuiNativeResource(string resource)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(resource);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetLocalizedNameByMuiNativeResource_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00027070 File Offset: 0x00025270
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1215166, RefRangeEnd = 1215167, XrefRangeStart = 1215156, XrefRangeEnd = 1215166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TryGetLocalizedNameByNativeResource(string filePath, int resource)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filePath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resource;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetLocalizedNameByNativeResource_Private_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x000270D8 File Offset: 0x000252D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1215230, RefRangeEnd = 1215231, XrefRangeStart = 1215167, XrefRangeEnd = 1215230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetLocalizedNamesByRegistryKey(RegistryKey key, out string displayName, out string standardName, out string daylightName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			IntPtr intPtr5;
			IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetLocalizedNamesByRegistryKey_Private_Static_Void_RegistryKey_byref_String_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr5);
			Il2CppException.RaiseExceptionIfNecessary(intPtr5);
			displayName = IL2CPP.Il2CppStringToManaged(intPtr);
			standardName = IL2CPP.Il2CppStringToManaged(intPtr2);
			daylightName = IL2CPP.Il2CppStringToManaged(intPtr3);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00027198 File Offset: 0x00025398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215231, XrefRangeEnd = 1215240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZoneFromLocalMachine(string id, out TimeZoneInfo value, out Exception e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			value = ((intPtr5 == 0) ? null : new TimeZoneInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			e = ((intPtr6 == 0) ? null : new Exception(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00027250 File Offset: 0x00025450
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215240, XrefRangeEnd = 1215297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZoneFromLocalRegistry(string id, out TimeZoneInfo value, out Exception e)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalRegistry_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			value = ((intPtr5 == 0) ? null : new TimeZoneInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			e = ((intPtr6 == 0) ? null : new Exception(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x00027308 File Offset: 0x00025508
		public unsafe static bool HaveRegistry
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1215305, RefRangeEnd = 1215310, XrefRangeStart = 1215297, XrefRangeEnd = 1215305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_HaveRegistry_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0002734C File Offset: 0x0002554C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215310, XrefRangeEnd = 1215316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint EnumDynamicTimeZoneInformation(uint dwIndex, out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dwIndex;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_EnumDynamicTimeZoneInformation_Internal_Static_UInt32_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			lpTimeZoneInformation = ((intPtr4 == 0) ? null : new TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x000273D0 File Offset: 0x000255D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215316, XrefRangeEnd = 1215322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetDynamicTimeZoneInformation(out TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pTimeZoneInformation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				pTimeZoneInformation = ((intPtr4 == 0) ? null : new TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00027440 File Offset: 0x00025640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215322, XrefRangeEnd = 1215328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetDynamicTimeZoneInformationEffectiveYears(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION lpTimeZoneInformation, out uint FirstYear, out uint LastYear)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(lpTimeZoneInformation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &FirstYear;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &LastYear;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDynamicTimeZoneInformationEffectiveYears_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_UInt32_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x000274C4 File Offset: 0x000256C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1215334, RefRangeEnd = 1215337, XrefRangeStart = 1215328, XrefRangeEnd = 1215334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetTimeZoneInformationForYear(ushort wYear, ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION pdtzi, out Interop.Kernel32.TIME_ZONE_INFORMATION ptzi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref wYear;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(pdtzi);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ptzi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetTimeZoneInformationForYear_Internal_Static_Boolean_UInt16_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00027544 File Offset: 0x00025744
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1215364, RefRangeEnd = 1215368, XrefRangeStart = 1215337, XrefRangeEnd = 1215364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.AdjustmentRule CreateAdjustmentRuleFromTimeZoneInformation(ref TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, DateTime startDate, DateTime endDate, int defaultBaseUtcOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(timeZoneInformation);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startDate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endDate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultBaseUtcOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Internal_Static_AdjustmentRule_byref_DYNAMIC_TIME_ZONE_INFORMATION_DateTime_DateTime_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr3) : null;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x000275DC File Offset: 0x000257DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215378, RefRangeEnd = 1215380, XrefRangeStart = 1215368, XrefRangeEnd = 1215378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TransitionTimeFromTimeZoneInformation(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation, out TimeZoneInfo.TransitionTime transitionTime, bool readStartDate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(timeZoneInformation));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &transitionTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readStartDate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_DYNAMIC_TIME_ZONE_INFORMATION_byref_TransitionTime_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00027660 File Offset: 0x00025860
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215463, RefRangeEnd = 1215465, XrefRangeStart = 1215380, XrefRangeEnd = 1215463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo TryCreateTimeZone(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION timeZoneInformation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(timeZoneInformation));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryCreateTimeZone_Internal_Static_TimeZoneInfo_DYNAMIC_TIME_ZONE_INFORMATION_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000276C4 File Offset: 0x000258C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215465, XrefRangeEnd = 1215495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo GetLocalTimeZoneInfoWinRTFallback()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZoneInfoWinRTFallback_Internal_Static_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0002770C File Offset: 0x0002590C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215512, RefRangeEnd = 1215514, XrefRangeStart = 1215495, XrefRangeEnd = 1215512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo FindSystemTimeZoneByIdWinRTFallback(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_FindSystemTimeZoneByIdWinRTFallback_Internal_Static_TimeZoneInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0002776C File Offset: 0x0002596C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215596, RefRangeEnd = 1215598, XrefRangeStart = 1215514, XrefRangeEnd = 1215596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSystemTimeZonesWinRTFallback(TimeZoneInfo.CachedData cachedData)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetSystemTimeZonesWinRTFallback_Private_Static_Void_CachedData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x000277B8 File Offset: 0x000259B8
		public unsafe string Id
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_Id_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00027804 File Offset: 0x00025A04
		public unsafe string DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215598, XrefRangeEnd = 1215600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x00027850 File Offset: 0x00025A50
		public unsafe string StandardName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1215602, RefRangeEnd = 1215603, XrefRangeStart = 1215600, XrefRangeEnd = 1215602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_StandardName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0002789C File Offset: 0x00025A9C
		public unsafe TimeSpan BaseUtcOffset
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_BaseUtcOffset_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000278EC File Offset: 0x00025AEC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1215611, RefRangeEnd = 1215614, XrefRangeStart = 1215603, XrefRangeEnd = 1215611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo.AdjustmentRule GetPreviousAdjustmentRule(TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ruleIndex));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetPreviousAdjustmentRule_Private_AdjustmentRule_AdjustmentRule_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr3) : null;
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00027978 File Offset: 0x00025B78
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1215619, RefRangeEnd = 1215628, XrefRangeStart = 1215614, XrefRangeEnd = 1215619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan GetUtcOffset(DateTime dateTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Public_TimeSpan_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x000279DC File Offset: 0x00025BDC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1215635, RefRangeEnd = 1215642, XrefRangeStart = 1215628, XrefRangeEnd = 1215635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetLocalUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetLocalUtcOffset_Internal_Static_TimeSpan_DateTime_TimeZoneInfoOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x00027A44 File Offset: 0x00025C44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215647, RefRangeEnd = 1215649, XrefRangeStart = 1215642, XrefRangeEnd = 1215647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Internal_TimeSpan_DateTime_TimeZoneInfoOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x00027ABC File Offset: 0x00025CBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1215661, RefRangeEnd = 1215664, XrefRangeStart = 1215649, XrefRangeEnd = 1215661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan GetUtcOffset(DateTime dateTime, TimeZoneInfoOptions flags, TimeZoneInfo.CachedData cachedData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_TimeSpan_DateTime_TimeZoneInfoOptions_CachedData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00027B4C File Offset: 0x00025D4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215664, XrefRangeEnd = 1215669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceTimeZone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationTimeZone);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertTime_Internal_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00027BE4 File Offset: 0x00025DE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215705, RefRangeEnd = 1215707, XrefRangeStart = 1215669, XrefRangeEnd = 1215705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertTime(DateTime dateTime, TimeZoneInfo sourceTimeZone, TimeZoneInfo destinationTimeZone, TimeZoneInfoOptions flags, TimeZoneInfo.CachedData cachedData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sourceTimeZone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationTimeZone);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertTime_Private_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_CachedData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00027C94 File Offset: 0x00025E94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1215719, RefRangeEnd = 1215722, XrefRangeStart = 1215707, XrefRangeEnd = 1215719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertTimeToUtc(DateTime dateTime, TimeZoneInfoOptions flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertTimeToUtc_Internal_Static_DateTime_DateTime_TimeZoneInfoOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00027CFC File Offset: 0x00025EFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215722, XrefRangeEnd = 1215724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TimeZoneInfo other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x00027D64 File Offset: 0x00025F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215724, XrefRangeEnd = 1215728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x00027DCC File Offset: 0x00025FCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215728, XrefRangeEnd = 1215736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00027E1C File Offset: 0x0002601C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1215796, RefRangeEnd = 1215797, XrefRangeStart = 1215736, XrefRangeEnd = 1215796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ReadOnlyCollection<TimeZoneInfo> GetSystemTimeZones()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetSystemTimeZones_Public_Static_ReadOnlyCollection_1_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<TimeZoneInfo>>(intPtr3) : null;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00027E64 File Offset: 0x00026064
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1215819, RefRangeEnd = 1215821, XrefRangeStart = 1215797, XrefRangeEnd = 1215819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasSameRules(TimeZoneInfo other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_HasSameRules_Public_Boolean_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x00027ECC File Offset: 0x000260CC
		public unsafe static TimeZoneInfo Local
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 1215827, RefRangeEnd = 1215841, XrefRangeStart = 1215821, XrefRangeEnd = 1215827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_Local_Public_Static_get_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00027F14 File Offset: 0x00026114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x00027F60 File Offset: 0x00026160
		public unsafe static TimeZoneInfo Utc
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215841, XrefRangeEnd = 1215845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_get_Utc_Public_Static_get_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00027FA8 File Offset: 0x000261A8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1215856, RefRangeEnd = 1215861, XrefRangeStart = 1215845, XrefRangeEnd = 1215856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName, string daylightDisplayName, Il2CppReferenceArray<TimeZoneInfo.AdjustmentRule> adjustmentRules, bool disableDaylightSavingTime)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(displayName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(standardDisplayName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(daylightDisplayName);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adjustmentRules);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref disableDaylightSavingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_String_TimeSpan_String_String_String_Il2CppReferenceArray_1_AdjustmentRule_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00028090 File Offset: 0x00026290
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1215865, RefRangeEnd = 1215870, XrefRangeStart = 1215861, XrefRangeEnd = 1215865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo CreateCustomTimeZone(string id, TimeSpan baseUtcOffset, string displayName, string standardDisplayName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(displayName);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(standardDisplayName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CreateCustomTimeZone_Public_Static_TimeZoneInfo_String_TimeSpan_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00028134 File Offset: 0x00026334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215870, XrefRangeEnd = 1215874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00028190 File Offset: 0x00026390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215874, XrefRangeEnd = 1215898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00028208 File Offset: 0x00026408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215898, XrefRangeEnd = 1215971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo(SerializationInfo info, StreamingContext context)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B0 RID: 1712 RVA: 0x00028288 File Offset: 0x00026488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1215971, XrefRangeEnd = 1215972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, out Nullable<int> ruleIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_byref_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ruleIndex = ((intPtr4 == 0) ? null : new Nullable(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr5) : null;
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x00028320 File Offset: 0x00026520
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1215983, RefRangeEnd = 1215991, XrefRangeStart = 1215972, XrefRangeEnd = 1215983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo.AdjustmentRule GetAdjustmentRuleForTime(DateTime dateTime, bool dateTimeisUtc, out Nullable<int> ruleIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeisUtc;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_Boolean_byref_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ruleIndex = ((intPtr4 == 0) ? null : new Nullable(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr5) : null;
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000283CC File Offset: 0x000265CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216014, RefRangeEnd = 1216015, XrefRangeStart = 1215991, XrefRangeEnd = 1216014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareAdjustmentRuleToDateTime(TimeZoneInfo.AdjustmentRule rule, TimeZoneInfo.AdjustmentRule previousRule, DateTime dateTime, DateTime dateOnly, bool dateTimeisUtc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rule);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(previousRule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateOnly;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeisUtc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CompareAdjustmentRuleToDateTime_Private_Int32_AdjustmentRule_AdjustmentRule_DateTime_DateTime_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00028484 File Offset: 0x00026684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216015, XrefRangeEnd = 1216016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ConvertToUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffsetDelta;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertToUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x0002850C File Offset: 0x0002670C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216016, XrefRangeEnd = 1216017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ConvertFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffsetDelta;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00028594 File Offset: 0x00026794
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1216036, RefRangeEnd = 1216042, XrefRangeStart = 1216017, XrefRangeEnd = 1216036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime ConvertToFromUtc(DateTime dateTime, TimeSpan daylightDelta, TimeSpan baseUtcOffsetDelta, bool convertToUtc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dateTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffsetDelta;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref convertToUtc;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertToFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00028630 File Offset: 0x00026830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216042, XrefRangeEnd = 1216084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertUtcToTimeZone(long ticks, TimeZoneInfo destinationTimeZone, out bool isAmbiguousLocalDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ticks;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationTimeZone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAmbiguousLocalDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ConvertUtcToTimeZone_Private_Static_DateTime_Int64_TimeZoneInfo_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x000286B0 File Offset: 0x000268B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1216094, RefRangeEnd = 1216099, XrefRangeStart = 1216084, XrefRangeEnd = 1216094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DaylightTimeStruct GetDaylightTime(int year, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ruleIndex));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDaylightTime_Private_DaylightTimeStruct_Int32_AdjustmentRule_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x00028748 File Offset: 0x00026948
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216167, RefRangeEnd = 1216169, XrefRangeStart = 1216099, XrefRangeEnd = 1216167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIsDaylightSavings(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime, TimeZoneInfoOptions flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetIsDaylightSavings_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_TimeZoneInfoOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x000287DC File Offset: 0x000269DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216169, XrefRangeEnd = 1216179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan GetDaylightSavingsStartOffsetFromUtc(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseUtcOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ruleIndex));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDaylightSavingsStartOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00028874 File Offset: 0x00026A74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216179, XrefRangeEnd = 1216185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeSpan GetDaylightSavingsEndOffsetFromUtc(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseUtcOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetDaylightSavingsEndOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000288F0 File Offset: 0x00026AF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216304, RefRangeEnd = 1216306, XrefRangeStart = 1216185, XrefRangeEnd = 1216304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIsDaylightSavingsFromUtc(DateTime time, int year, TimeSpan utc, TimeZoneInfo.AdjustmentRule rule, Nullable<int> ruleIndex, out bool isAmbiguousLocalDst, TimeZoneInfo zone)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref year;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref utc;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ruleIndex));
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAmbiguousLocalDst;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetIsDaylightSavingsFromUtc_Private_Static_Boolean_DateTime_Int32_TimeSpan_AdjustmentRule_Nullable_1_Int32_byref_Boolean_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000289CC File Offset: 0x00026BCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216329, RefRangeEnd = 1216331, XrefRangeStart = 1216306, XrefRangeEnd = 1216329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckIsDst(DateTime startTime, DateTime time, DateTime endTime, bool ignoreYearAdjustment, TimeZoneInfo.AdjustmentRule rule)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref startTime;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreYearAdjustment;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_CheckIsDst_Private_Static_Boolean_DateTime_DateTime_DateTime_Boolean_AdjustmentRule_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00028A70 File Offset: 0x00026C70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216381, RefRangeEnd = 1216382, XrefRangeStart = 1216331, XrefRangeEnd = 1216381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIsAmbiguousTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetIsAmbiguousTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00028AF0 File Offset: 0x00026CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216432, RefRangeEnd = 1216433, XrefRangeStart = 1216382, XrefRangeEnd = 1216432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetIsInvalidTime(DateTime time, TimeZoneInfo.AdjustmentRule rule, DaylightTimeStruct daylightTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetIsInvalidTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x00028B70 File Offset: 0x00026D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216433, XrefRangeEnd = 1216454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffset(DateTime time, TimeZoneInfo zone, TimeZoneInfoOptions flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_DateTime_TimeZoneInfo_TimeZoneInfoOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00028BF0 File Offset: 0x00026DF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216461, RefRangeEnd = 1216462, XrefRangeStart = 1216454, XrefRangeEnd = 1216461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zone);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00028C5C File Offset: 0x00026E5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216466, RefRangeEnd = 1216467, XrefRangeStart = 1216462, XrefRangeEnd = 1216466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isDaylightSavings;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00028CDC File Offset: 0x00026EDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1216510, RefRangeEnd = 1216513, XrefRangeStart = 1216467, XrefRangeEnd = 1216510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffsetFromUtc(DateTime time, TimeZoneInfo zone, out bool isDaylightSavings, out bool isAmbiguousLocalDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(zone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isDaylightSavings;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isAmbiguousLocalDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00028D70 File Offset: 0x00026F70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216547, RefRangeEnd = 1216549, XrefRangeStart = 1216513, XrefRangeEnd = 1216547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime TransitionTimeToDateTime(int year, TimeZoneInfo.TransitionTime transitionTime)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref year;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transitionTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeToDateTime_Internal_Static_DateTime_Int32_TransitionTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x00028DD8 File Offset: 0x00026FD8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216562, RefRangeEnd = 1216564, XrefRangeStart = 1216549, XrefRangeEnd = 1216562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZone(string id, bool dstDisabled, out TimeZoneInfo value, out Exception e, TimeZoneInfo.CachedData cachedData, bool alwaysFallbackToLocalMachine = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstDisabled;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alwaysFallbackToLocalMachine;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZone_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_Boolean_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			value = ((intPtr5 == 0) ? null : new TimeZoneInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			e = ((intPtr6 == 0) ? null : new Exception(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00028ECC File Offset: 0x000270CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216564, XrefRangeEnd = 1216600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeZoneInfo.TimeZoneInfoResult TryGetTimeZoneFromLocalMachine(string id, bool dstDisabled, out TimeZoneInfo value, out Exception e, TimeZoneInfo.CachedData cachedData)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstDisabled;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cachedData);
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			value = ((intPtr5 == 0) ? null : new TimeZoneInfo(intPtr5));
			IntPtr intPtr6 = intPtr2;
			e = ((intPtr6 == 0) ? null : new Exception(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00028FB0 File Offset: 0x000271B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1216615, RefRangeEnd = 1216618, XrefRangeStart = 1216600, XrefRangeEnd = 1216615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ValidateTimeZoneInfo(string id, TimeSpan baseUtcOffset, Il2CppReferenceArray<TimeZoneInfo.AdjustmentRule> adjustmentRules, out bool adjustmentRulesSupportDst)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adjustmentRules);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &adjustmentRulesSupportDst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_ValidateTimeZoneInfo_Private_Static_Void_String_TimeSpan_Il2CppReferenceArray_1_AdjustmentRule_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0002903C File Offset: 0x0002723C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1216626, RefRangeEnd = 1216628, XrefRangeStart = 1216618, XrefRangeEnd = 1216626, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool UtcOffsetOutOfRange(TimeSpan offset)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_UtcOffsetOutOfRange_Internal_Static_Boolean_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00029090 File Offset: 0x00027290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216628, XrefRangeEnd = 1216640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan GetUtcOffset(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule adjustmentRule)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseUtcOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adjustmentRule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_TimeSpan_AdjustmentRule_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000290FC File Offset: 0x000272FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1216655, RefRangeEnd = 1216656, XrefRangeStart = 1216640, XrefRangeEnd = 1216655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValidAdjustmentRuleOffest(TimeSpan baseUtcOffset, TimeZoneInfo.AdjustmentRule adjustmentRule)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref baseUtcOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(adjustmentRule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr_IsValidAdjustmentRuleOffest_Private_Static_Boolean_TimeSpan_AdjustmentRule_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00029168 File Offset: 0x00027368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1216656, XrefRangeEnd = 1216659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeZoneInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x000291B4 File Offset: 0x000273B4
		// Note: this type is marked as 'beforefieldinit'.
		static TimeZoneInfo()
		{
			Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TimeZoneInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr);
			TimeZoneInfo.NativeFieldInfoPtr_lazyHaveRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "lazyHaveRegistry");
			TimeZoneInfo.NativeFieldInfoPtr__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_id");
			TimeZoneInfo.NativeFieldInfoPtr__displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_displayName");
			TimeZoneInfo.NativeFieldInfoPtr__standardDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_standardDisplayName");
			TimeZoneInfo.NativeFieldInfoPtr__daylightDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_daylightDisplayName");
			TimeZoneInfo.NativeFieldInfoPtr__baseUtcOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_baseUtcOffset");
			TimeZoneInfo.NativeFieldInfoPtr__supportsDaylightSavingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_supportsDaylightSavingTime");
			TimeZoneInfo.NativeFieldInfoPtr__adjustmentRules = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "_adjustmentRules");
			TimeZoneInfo.NativeFieldInfoPtr_s_utcTimeZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "s_utcTimeZone");
			TimeZoneInfo.NativeFieldInfoPtr_s_cachedData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "s_cachedData");
			TimeZoneInfo.NativeFieldInfoPtr_s_maxDateOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "s_maxDateOnly");
			TimeZoneInfo.NativeFieldInfoPtr_s_minDateOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "s_minDateOnly");
			TimeZoneInfo.NativeFieldInfoPtr_MaxOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "MaxOffset");
			TimeZoneInfo.NativeFieldInfoPtr_MinOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "MinOffset");
			TimeZoneInfo.NativeMethodInfoPtr_PopulateAllSystemTimeZones_Private_Static_Void_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664165);
			TimeZoneInfo.NativeMethodInfoPtr_PopulateAllSystemTimeZonesFromRegistry_Private_Static_Void_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664166);
			TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_byref_TIME_ZONE_INFORMATION_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664167);
			TimeZoneInfo.NativeMethodInfoPtr_CheckDaylightSavingTimeNotSupported_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664168);
			TimeZoneInfo.NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Private_Static_AdjustmentRule_byref_REG_TZI_FORMAT_DateTime_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664169);
			TimeZoneInfo.NativeMethodInfoPtr_FindIdFromTimeZoneInformation_Private_Static_String_byref_TIME_ZONE_INFORMATION_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664170);
			TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZone_Private_Static_TimeZoneInfo_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664171);
			TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZoneFromWin32Data_Private_Static_TimeZoneInfo_byref_TIME_ZONE_INFORMATION_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664172);
			TimeZoneInfo.NativeMethodInfoPtr_GetDateTimeNowUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664173);
			TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_byref_REG_TZI_FORMAT_byref_TransitionTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664174);
			TimeZoneInfo.NativeMethodInfoPtr_TryCreateAdjustmentRules_Private_Static_Boolean_String_byref_REG_TZI_FORMAT_byref_Il2CppReferenceArray_1_AdjustmentRule_byref_Exception_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664175);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneEntryFromRegistry_Private_Static_Boolean_RegistryKey_String_byref_REG_TZI_FORMAT_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664176);
			TimeZoneInfo.NativeMethodInfoPtr_TryCompareStandardDate_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_byref_REG_TZI_FORMAT_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664177);
			TimeZoneInfo.NativeMethodInfoPtr_TryCompareTimeZoneInformationToRegistry_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_String_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664178);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetLocalizedNameByMuiNativeResource_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664179);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetLocalizedNameByNativeResource_Private_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664180);
			TimeZoneInfo.NativeMethodInfoPtr_GetLocalizedNamesByRegistryKey_Private_Static_Void_RegistryKey_byref_String_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664181);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664182);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalRegistry_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664183);
			TimeZoneInfo.NativeMethodInfoPtr_get_HaveRegistry_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664184);
			TimeZoneInfo.NativeMethodInfoPtr_EnumDynamicTimeZoneInformation_Internal_Static_UInt32_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664185);
			TimeZoneInfo.NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664186);
			TimeZoneInfo.NativeMethodInfoPtr_GetDynamicTimeZoneInformationEffectiveYears_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_UInt32_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664187);
			TimeZoneInfo.NativeMethodInfoPtr_GetTimeZoneInformationForYear_Internal_Static_Boolean_UInt16_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664188);
			TimeZoneInfo.NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Internal_Static_AdjustmentRule_byref_DYNAMIC_TIME_ZONE_INFORMATION_DateTime_DateTime_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664189);
			TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_DYNAMIC_TIME_ZONE_INFORMATION_byref_TransitionTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664190);
			TimeZoneInfo.NativeMethodInfoPtr_TryCreateTimeZone_Internal_Static_TimeZoneInfo_DYNAMIC_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664191);
			TimeZoneInfo.NativeMethodInfoPtr_GetLocalTimeZoneInfoWinRTFallback_Internal_Static_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664192);
			TimeZoneInfo.NativeMethodInfoPtr_FindSystemTimeZoneByIdWinRTFallback_Internal_Static_TimeZoneInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664193);
			TimeZoneInfo.NativeMethodInfoPtr_GetSystemTimeZonesWinRTFallback_Private_Static_Void_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664194);
			TimeZoneInfo.NativeMethodInfoPtr_get_Id_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664195);
			TimeZoneInfo.NativeMethodInfoPtr_get_DisplayName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664196);
			TimeZoneInfo.NativeMethodInfoPtr_get_StandardName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664197);
			TimeZoneInfo.NativeMethodInfoPtr_get_BaseUtcOffset_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664198);
			TimeZoneInfo.NativeMethodInfoPtr_GetPreviousAdjustmentRule_Private_AdjustmentRule_AdjustmentRule_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664199);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Public_TimeSpan_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664200);
			TimeZoneInfo.NativeMethodInfoPtr_GetLocalUtcOffset_Internal_Static_TimeSpan_DateTime_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664201);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Internal_TimeSpan_DateTime_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664202);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_TimeSpan_DateTime_TimeZoneInfoOptions_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664203);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertTime_Internal_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664204);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertTime_Private_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664205);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertTimeToUtc_Internal_Static_DateTime_DateTime_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664206);
			TimeZoneInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664207);
			TimeZoneInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664208);
			TimeZoneInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664209);
			TimeZoneInfo.NativeMethodInfoPtr_GetSystemTimeZones_Public_Static_ReadOnlyCollection_1_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664210);
			TimeZoneInfo.NativeMethodInfoPtr_HasSameRules_Public_Boolean_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664211);
			TimeZoneInfo.NativeMethodInfoPtr_get_Local_Public_Static_get_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664212);
			TimeZoneInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664213);
			TimeZoneInfo.NativeMethodInfoPtr_get_Utc_Public_Static_get_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664214);
			TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_String_TimeSpan_String_String_String_Il2CppReferenceArray_1_AdjustmentRule_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664215);
			TimeZoneInfo.NativeMethodInfoPtr_CreateCustomTimeZone_Public_Static_TimeZoneInfo_String_TimeSpan_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664216);
			TimeZoneInfo.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664217);
			TimeZoneInfo.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664218);
			TimeZoneInfo.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664219);
			TimeZoneInfo.NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664220);
			TimeZoneInfo.NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_Boolean_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664221);
			TimeZoneInfo.NativeMethodInfoPtr_CompareAdjustmentRuleToDateTime_Private_Int32_AdjustmentRule_AdjustmentRule_DateTime_DateTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664222);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertToUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664223);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664224);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertToFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664225);
			TimeZoneInfo.NativeMethodInfoPtr_ConvertUtcToTimeZone_Private_Static_DateTime_Int64_TimeZoneInfo_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664226);
			TimeZoneInfo.NativeMethodInfoPtr_GetDaylightTime_Private_DaylightTimeStruct_Int32_AdjustmentRule_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664227);
			TimeZoneInfo.NativeMethodInfoPtr_GetIsDaylightSavings_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664228);
			TimeZoneInfo.NativeMethodInfoPtr_GetDaylightSavingsStartOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664229);
			TimeZoneInfo.NativeMethodInfoPtr_GetDaylightSavingsEndOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664230);
			TimeZoneInfo.NativeMethodInfoPtr_GetIsDaylightSavingsFromUtc_Private_Static_Boolean_DateTime_Int32_TimeSpan_AdjustmentRule_Nullable_1_Int32_byref_Boolean_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664231);
			TimeZoneInfo.NativeMethodInfoPtr_CheckIsDst_Private_Static_Boolean_DateTime_DateTime_DateTime_Boolean_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664232);
			TimeZoneInfo.NativeMethodInfoPtr_GetIsAmbiguousTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664233);
			TimeZoneInfo.NativeMethodInfoPtr_GetIsInvalidTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664234);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_DateTime_TimeZoneInfo_TimeZoneInfoOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664235);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664236);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664237);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664238);
			TimeZoneInfo.NativeMethodInfoPtr_TransitionTimeToDateTime_Internal_Static_DateTime_Int32_TransitionTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664239);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZone_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664240);
			TimeZoneInfo.NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664241);
			TimeZoneInfo.NativeMethodInfoPtr_ValidateTimeZoneInfo_Private_Static_Void_String_TimeSpan_Il2CppReferenceArray_1_AdjustmentRule_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664242);
			TimeZoneInfo.NativeMethodInfoPtr_UtcOffsetOutOfRange_Internal_Static_Boolean_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664243);
			TimeZoneInfo.NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_TimeSpan_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664244);
			TimeZoneInfo.NativeMethodInfoPtr_IsValidAdjustmentRuleOffest_Private_Static_Boolean_TimeSpan_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664245);
			TimeZoneInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, 100664247);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0000215C File Offset: 0x0000035C
		public TimeZoneInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00029964 File Offset: 0x00027B64
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x0002998F File Offset: 0x00027B8F
		public unsafe static Lazy<bool> lazyHaveRegistry
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_lazyHaveRegistry, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_lazyHaveRegistry, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x000299A4 File Offset: 0x00027BA4
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x000299CD File Offset: 0x00027BCD
		public unsafe string _id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060006D1 RID: 1745 RVA: 0x000299F4 File Offset: 0x00027BF4
		// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00029A1D File Offset: 0x00027C1D
		public unsafe string _displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__displayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__displayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00029A44 File Offset: 0x00027C44
		// (set) Token: 0x060006D4 RID: 1748 RVA: 0x00029A6D File Offset: 0x00027C6D
		public unsafe string _standardDisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__standardDisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__standardDisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x00029A94 File Offset: 0x00027C94
		// (set) Token: 0x060006D6 RID: 1750 RVA: 0x00029ABD File Offset: 0x00027CBD
		public unsafe string _daylightDisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__daylightDisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__daylightDisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060006D7 RID: 1751 RVA: 0x00029AE4 File Offset: 0x00027CE4
		// (set) Token: 0x060006D8 RID: 1752 RVA: 0x00029B0C File Offset: 0x00027D0C
		public unsafe TimeSpan _baseUtcOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__baseUtcOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__baseUtcOffset)) = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00029B30 File Offset: 0x00027D30
		// (set) Token: 0x060006DA RID: 1754 RVA: 0x00029B58 File Offset: 0x00027D58
		public unsafe bool _supportsDaylightSavingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__supportsDaylightSavingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__supportsDaylightSavingTime)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00029B7C File Offset: 0x00027D7C
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x00029BB0 File Offset: 0x00027DB0
		public unsafe Il2CppReferenceArray<TimeZoneInfo.AdjustmentRule> _adjustmentRules
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__adjustmentRules);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TimeZoneInfo.AdjustmentRule>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.NativeFieldInfoPtr__adjustmentRules), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x00029BD8 File Offset: 0x00027DD8
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x00029C03 File Offset: 0x00027E03
		public unsafe static TimeZoneInfo s_utcTimeZone
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_s_utcTimeZone, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_s_utcTimeZone, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x00029C18 File Offset: 0x00027E18
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x00029C43 File Offset: 0x00027E43
		public unsafe static TimeZoneInfo.CachedData s_cachedData
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_s_cachedData, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.CachedData>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_s_cachedData, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x00029C58 File Offset: 0x00027E58
		// (set) Token: 0x060006E2 RID: 1762 RVA: 0x00029C76 File Offset: 0x00027E76
		public unsafe static DateTime s_maxDateOnly
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_s_maxDateOnly, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_s_maxDateOnly, (void*)(&value));
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x00029C88 File Offset: 0x00027E88
		// (set) Token: 0x060006E4 RID: 1764 RVA: 0x00029CA6 File Offset: 0x00027EA6
		public unsafe static DateTime s_minDateOnly
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_s_minDateOnly, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_s_minDateOnly, (void*)(&value));
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x00029CB8 File Offset: 0x00027EB8
		// (set) Token: 0x060006E6 RID: 1766 RVA: 0x00029CD6 File Offset: 0x00027ED6
		public unsafe static TimeSpan MaxOffset
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_MaxOffset, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_MaxOffset, (void*)(&value));
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00029CE8 File Offset: 0x00027EE8
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x00029D06 File Offset: 0x00027F06
		public unsafe static TimeSpan MinOffset
		{
			get
			{
				TimeSpan timeSpan;
				IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.NativeFieldInfoPtr_MinOffset, (void*)(&timeSpan));
				return timeSpan;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.NativeFieldInfoPtr_MinOffset, (void*)(&value));
			}
		}

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeFieldInfoPtr_lazyHaveRegistry;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeFieldInfoPtr__id;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeFieldInfoPtr__displayName;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeFieldInfoPtr__standardDisplayName;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeFieldInfoPtr__daylightDisplayName;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeFieldInfoPtr__baseUtcOffset;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeFieldInfoPtr__supportsDaylightSavingTime;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeFieldInfoPtr__adjustmentRules;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeFieldInfoPtr_s_utcTimeZone;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeFieldInfoPtr_s_cachedData;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeFieldInfoPtr_s_maxDateOnly;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeFieldInfoPtr_s_minDateOnly;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeFieldInfoPtr_MaxOffset;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeFieldInfoPtr_MinOffset;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeMethodInfoPtr_PopulateAllSystemTimeZones_Private_Static_Void_CachedData_0;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeMethodInfoPtr_PopulateAllSystemTimeZonesFromRegistry_Private_Static_Void_CachedData_0;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_byref_TIME_ZONE_INFORMATION_Boolean_0;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeMethodInfoPtr_CheckDaylightSavingTimeNotSupported_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_0;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Private_Static_AdjustmentRule_byref_REG_TZI_FORMAT_DateTime_DateTime_Int32_0;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeMethodInfoPtr_FindIdFromTimeZoneInformation_Private_Static_String_byref_TIME_ZONE_INFORMATION_byref_Boolean_0;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalTimeZone_Private_Static_TimeZoneInfo_CachedData_0;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalTimeZoneFromWin32Data_Private_Static_TimeZoneInfo_byref_TIME_ZONE_INFORMATION_Boolean_0;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeMethodInfoPtr_GetDateTimeNowUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_byref_Boolean_0;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_byref_REG_TZI_FORMAT_byref_TransitionTime_Boolean_0;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeMethodInfoPtr_TryCreateAdjustmentRules_Private_Static_Boolean_String_byref_REG_TZI_FORMAT_byref_Il2CppReferenceArray_1_AdjustmentRule_byref_Exception_Int32_0;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeZoneEntryFromRegistry_Private_Static_Boolean_RegistryKey_String_byref_REG_TZI_FORMAT_0;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeMethodInfoPtr_TryCompareStandardDate_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_byref_REG_TZI_FORMAT_0;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeMethodInfoPtr_TryCompareTimeZoneInformationToRegistry_Private_Static_Boolean_byref_TIME_ZONE_INFORMATION_String_byref_Boolean_0;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLocalizedNameByMuiNativeResource_Private_Static_String_String_0;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeMethodInfoPtr_TryGetLocalizedNameByNativeResource_Private_Static_String_String_Int32_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalizedNamesByRegistryKey_Private_Static_Void_RegistryKey_byref_String_byref_String_byref_String_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeZoneFromLocalRegistry_Private_Static_TimeZoneInfoResult_String_byref_TimeZoneInfo_byref_Exception_0;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr_get_HaveRegistry_Private_Static_get_Boolean_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_EnumDynamicTimeZoneInformation_Internal_Static_UInt32_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicTimeZoneInformation_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicTimeZoneInformationEffectiveYears_Internal_Static_UInt32_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_UInt32_byref_UInt32_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeZoneInformationForYear_Internal_Static_Boolean_UInt16_byref_DYNAMIC_TIME_ZONE_INFORMATION_byref_TIME_ZONE_INFORMATION_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_CreateAdjustmentRuleFromTimeZoneInformation_Internal_Static_AdjustmentRule_byref_DYNAMIC_TIME_ZONE_INFORMATION_DateTime_DateTime_Int32_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_TransitionTimeFromTimeZoneInformation_Private_Static_Boolean_DYNAMIC_TIME_ZONE_INFORMATION_byref_TransitionTime_Boolean_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_TryCreateTimeZone_Internal_Static_TimeZoneInfo_DYNAMIC_TIME_ZONE_INFORMATION_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalTimeZoneInfoWinRTFallback_Internal_Static_TimeZoneInfo_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_FindSystemTimeZoneByIdWinRTFallback_Internal_Static_TimeZoneInfo_String_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemTimeZonesWinRTFallback_Private_Static_Void_CachedData_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_get_String_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_get_String_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_get_StandardName_Public_get_String_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseUtcOffset_Public_get_TimeSpan_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_GetPreviousAdjustmentRule_Private_AdjustmentRule_AdjustmentRule_Nullable_1_Int32_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Public_TimeSpan_DateTime_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalUtcOffset_Internal_Static_TimeSpan_DateTime_TimeZoneInfoOptions_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Internal_TimeSpan_DateTime_TimeZoneInfoOptions_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Private_TimeSpan_DateTime_TimeZoneInfoOptions_CachedData_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTime_Internal_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTime_Private_Static_DateTime_DateTime_TimeZoneInfo_TimeZoneInfo_TimeZoneInfoOptions_CachedData_0;

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTimeToUtc_Internal_Static_DateTime_DateTime_TimeZoneInfoOptions_0;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TimeZoneInfo_0;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeMethodInfoPtr_GetSystemTimeZones_Public_Static_ReadOnlyCollection_1_TimeZoneInfo_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeMethodInfoPtr_HasSameRules_Public_Boolean_TimeZoneInfo_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeMethodInfoPtr_get_Local_Public_Static_get_TimeZoneInfo_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_get_Utc_Public_Static_get_TimeZoneInfo_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_TimeSpan_String_String_String_Il2CppReferenceArray_1_AdjustmentRule_Boolean_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_CreateCustomTimeZone_Public_Static_TimeZoneInfo_String_TimeSpan_String_String_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_byref_Nullable_1_Int32_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_GetAdjustmentRuleForTime_Private_AdjustmentRule_DateTime_Boolean_byref_Nullable_1_Int32_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_CompareAdjustmentRuleToDateTime_Private_Int32_AdjustmentRule_AdjustmentRule_DateTime_DateTime_Boolean_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_0;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToFromUtc_Private_DateTime_DateTime_TimeSpan_TimeSpan_Boolean_0;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_ConvertUtcToTimeZone_Private_Static_DateTime_Int64_TimeZoneInfo_byref_Boolean_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_GetDaylightTime_Private_DaylightTimeStruct_Int32_AdjustmentRule_Nullable_1_Int32_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_GetIsDaylightSavings_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_TimeZoneInfoOptions_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_GetDaylightSavingsStartOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_Nullable_1_Int32_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_GetDaylightSavingsEndOffsetFromUtc_Private_TimeSpan_TimeSpan_AdjustmentRule_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_GetIsDaylightSavingsFromUtc_Private_Static_Boolean_DateTime_Int32_TimeSpan_AdjustmentRule_Nullable_1_Int32_byref_Boolean_TimeZoneInfo_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsDst_Private_Static_Boolean_DateTime_DateTime_DateTime_Boolean_AdjustmentRule_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_GetIsAmbiguousTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_GetIsInvalidTime_Private_Static_Boolean_DateTime_AdjustmentRule_DaylightTimeStruct_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_DateTime_TimeZoneInfo_TimeZoneInfoOptions_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffsetFromUtc_Private_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffsetFromUtc_Internal_Static_TimeSpan_DateTime_TimeZoneInfo_byref_Boolean_byref_Boolean_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_TransitionTimeToDateTime_Internal_Static_DateTime_Int32_TransitionTime_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeZone_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_Boolean_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTimeZoneFromLocalMachine_Private_Static_TimeZoneInfoResult_String_Boolean_byref_TimeZoneInfo_byref_Exception_CachedData_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_ValidateTimeZoneInfo_Private_Static_Void_String_TimeSpan_Il2CppReferenceArray_1_AdjustmentRule_byref_Boolean_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_UtcOffsetOutOfRange_Internal_Static_Boolean_TimeSpan_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_GetUtcOffset_Private_Static_TimeSpan_TimeSpan_AdjustmentRule_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_IsValidAdjustmentRuleOffest_Private_Static_Boolean_TimeSpan_AdjustmentRule_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;

		// Token: 0x0200009D RID: 157
		public sealed class CachedData : Object
		{
			// Token: 0x060006E9 RID: 1769 RVA: 0x00029D18 File Offset: 0x00027F18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214304, XrefRangeEnd = 1214316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TimeZoneInfo GetCurrentOneYearLocal()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetCurrentOneYearLocal_Private_Static_TimeZoneInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}

			// Token: 0x060006EA RID: 1770 RVA: 0x00029D60 File Offset: 0x00027F60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214316, XrefRangeEnd = 1214340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeZoneInfo.OffsetAndRule GetOneYearLocalFromUtc(int year)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref year;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetOneYearLocalFromUtc_Public_OffsetAndRule_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.OffsetAndRule>(intPtr3) : null;
				}
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00029DC8 File Offset: 0x00027FC8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1214354, RefRangeEnd = 1214358, XrefRangeStart = 1214340, XrefRangeEnd = 1214354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeZoneInfo CreateLocal()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr_CreateLocal_Private_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x060006EC RID: 1772 RVA: 0x00029E20 File Offset: 0x00028020
			public unsafe TimeZoneInfo Local
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214358, XrefRangeEnd = 1214360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr_get_Local_Public_get_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr3) : null;
				}
			}

			// Token: 0x060006ED RID: 1773 RVA: 0x00029E78 File Offset: 0x00028078
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1214364, RefRangeEnd = 1214367, XrefRangeStart = 1214360, XrefRangeEnd = 1214364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DateTimeKind GetCorrespondingKind(TimeZoneInfo timeZone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(timeZone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetCorrespondingKind_Public_DateTimeKind_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060006EE RID: 1774 RVA: 0x00029EE0 File Offset: 0x000280E0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CachedData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.CachedData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006EF RID: 1775 RVA: 0x00029F2C File Offset: 0x0002812C
			// Note: this type is marked as 'beforefieldinit'.
			static CachedData()
			{
				Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "CachedData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr);
				TimeZoneInfo.CachedData.NativeFieldInfoPtr__oneYearLocalFromUtc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, "_oneYearLocalFromUtc");
				TimeZoneInfo.CachedData.NativeFieldInfoPtr__localTimeZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, "_localTimeZone");
				TimeZoneInfo.CachedData.NativeFieldInfoPtr__systemTimeZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, "_systemTimeZones");
				TimeZoneInfo.CachedData.NativeFieldInfoPtr__readOnlySystemTimeZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, "_readOnlySystemTimeZones");
				TimeZoneInfo.CachedData.NativeFieldInfoPtr__allSystemTimeZonesRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, "_allSystemTimeZonesRead");
				TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetCurrentOneYearLocal_Private_Static_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664248);
				TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetOneYearLocalFromUtc_Public_OffsetAndRule_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664249);
				TimeZoneInfo.CachedData.NativeMethodInfoPtr_CreateLocal_Private_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664250);
				TimeZoneInfo.CachedData.NativeMethodInfoPtr_get_Local_Public_get_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664251);
				TimeZoneInfo.CachedData.NativeMethodInfoPtr_GetCorrespondingKind_Public_DateTimeKind_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664252);
				TimeZoneInfo.CachedData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.CachedData>.NativeClassPtr, 100664253);
			}

			// Token: 0x060006F0 RID: 1776 RVA: 0x0000215C File Offset: 0x0000035C
			public CachedData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000158 RID: 344
			// (get) Token: 0x060006F1 RID: 1777 RVA: 0x0002A034 File Offset: 0x00028234
			// (set) Token: 0x060006F2 RID: 1778 RVA: 0x0002A068 File Offset: 0x00028268
			public unsafe TimeZoneInfo.OffsetAndRule _oneYearLocalFromUtc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__oneYearLocalFromUtc);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.OffsetAndRule>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__oneYearLocalFromUtc), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000159 RID: 345
			// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0002A090 File Offset: 0x00028290
			// (set) Token: 0x060006F4 RID: 1780 RVA: 0x0002A0C4 File Offset: 0x000282C4
			public unsafe TimeZoneInfo _localTimeZone
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__localTimeZone);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__localTimeZone), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0002A0EC File Offset: 0x000282EC
			// (set) Token: 0x060006F6 RID: 1782 RVA: 0x0002A120 File Offset: 0x00028320
			public unsafe Dictionary<string, TimeZoneInfo> _systemTimeZones
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__systemTimeZones);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TimeZoneInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__systemTimeZones), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x060006F7 RID: 1783 RVA: 0x0002A148 File Offset: 0x00028348
			// (set) Token: 0x060006F8 RID: 1784 RVA: 0x0002A17C File Offset: 0x0002837C
			public unsafe ReadOnlyCollection<TimeZoneInfo> _readOnlySystemTimeZones
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__readOnlySystemTimeZones);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<TimeZoneInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__readOnlySystemTimeZones), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0002A1A4 File Offset: 0x000283A4
			// (set) Token: 0x060006FA RID: 1786 RVA: 0x0002A1CC File Offset: 0x000283CC
			public unsafe bool _allSystemTimeZonesRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__allSystemTimeZonesRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.CachedData.NativeFieldInfoPtr__allSystemTimeZonesRead)) = value;
				}
			}

			// Token: 0x040006B6 RID: 1718
			private static readonly IntPtr NativeFieldInfoPtr__oneYearLocalFromUtc;

			// Token: 0x040006B7 RID: 1719
			private static readonly IntPtr NativeFieldInfoPtr__localTimeZone;

			// Token: 0x040006B8 RID: 1720
			private static readonly IntPtr NativeFieldInfoPtr__systemTimeZones;

			// Token: 0x040006B9 RID: 1721
			private static readonly IntPtr NativeFieldInfoPtr__readOnlySystemTimeZones;

			// Token: 0x040006BA RID: 1722
			private static readonly IntPtr NativeFieldInfoPtr__allSystemTimeZonesRead;

			// Token: 0x040006BB RID: 1723
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentOneYearLocal_Private_Static_TimeZoneInfo_0;

			// Token: 0x040006BC RID: 1724
			private static readonly IntPtr NativeMethodInfoPtr_GetOneYearLocalFromUtc_Public_OffsetAndRule_Int32_0;

			// Token: 0x040006BD RID: 1725
			private static readonly IntPtr NativeMethodInfoPtr_CreateLocal_Private_TimeZoneInfo_0;

			// Token: 0x040006BE RID: 1726
			private static readonly IntPtr NativeMethodInfoPtr_get_Local_Public_get_TimeZoneInfo_0;

			// Token: 0x040006BF RID: 1727
			private static readonly IntPtr NativeMethodInfoPtr_GetCorrespondingKind_Public_DateTimeKind_TimeZoneInfo_0;

			// Token: 0x040006C0 RID: 1728
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200009E RID: 158
		public sealed class OffsetAndRule : Object
		{
			// Token: 0x060006FB RID: 1787 RVA: 0x0002A1F0 File Offset: 0x000283F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214367, XrefRangeEnd = 1214369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OffsetAndRule(int year, TimeSpan offset, TimeZoneInfo.AdjustmentRule rule)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref year;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.OffsetAndRule.NativeMethodInfoPtr__ctor_Public_Void_Int32_TimeSpan_AdjustmentRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006FC RID: 1788 RVA: 0x0002A278 File Offset: 0x00028478
			// Note: this type is marked as 'beforefieldinit'.
			static OffsetAndRule()
			{
				Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "OffsetAndRule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr);
				TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Year = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr, "Year");
				TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr, "Offset");
				TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Rule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr, "Rule");
				TimeZoneInfo.OffsetAndRule.NativeMethodInfoPtr__ctor_Public_Void_Int32_TimeSpan_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.OffsetAndRule>.NativeClassPtr, 100664254);
			}

			// Token: 0x060006FD RID: 1789 RVA: 0x0000215C File Offset: 0x0000035C
			public OffsetAndRule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x060006FE RID: 1790 RVA: 0x0002A2F4 File Offset: 0x000284F4
			// (set) Token: 0x060006FF RID: 1791 RVA: 0x0002A31C File Offset: 0x0002851C
			public unsafe int Year
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Year);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Year)) = value;
				}
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000700 RID: 1792 RVA: 0x0002A340 File Offset: 0x00028540
			// (set) Token: 0x06000701 RID: 1793 RVA: 0x0002A368 File Offset: 0x00028568
			public unsafe TimeSpan Offset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Offset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Offset)) = value;
				}
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000702 RID: 1794 RVA: 0x0002A38C File Offset: 0x0002858C
			// (set) Token: 0x06000703 RID: 1795 RVA: 0x0002A3C0 File Offset: 0x000285C0
			public unsafe TimeZoneInfo.AdjustmentRule Rule
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Rule);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.OffsetAndRule.NativeFieldInfoPtr_Rule), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006C1 RID: 1729
			private static readonly IntPtr NativeFieldInfoPtr_Year;

			// Token: 0x040006C2 RID: 1730
			private static readonly IntPtr NativeFieldInfoPtr_Offset;

			// Token: 0x040006C3 RID: 1731
			private static readonly IntPtr NativeFieldInfoPtr_Rule;

			// Token: 0x040006C4 RID: 1732
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_TimeSpan_AdjustmentRule_0;
		}

		// Token: 0x0200009F RID: 159
		[StructLayout(3, CharSet = 3)]
		public sealed class DYNAMIC_TIME_ZONE_INFORMATION : ValueType
		{
			// Token: 0x06000704 RID: 1796 RVA: 0x0002A3E8 File Offset: 0x000285E8
			// Note: this type is marked as 'beforefieldinit'.
			static DYNAMIC_TIME_ZONE_INFORMATION()
			{
				Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "DYNAMIC_TIME_ZONE_INFORMATION");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr);
				TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_field_Internal_TIME_ZONE_INFORMATION_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr, "TZI");
				TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_TimeZoneKeyName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr, "TimeZoneKeyName");
				TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DynamicDaylightTimeDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr, "DynamicDaylightTimeDisabled");
			}

			// Token: 0x06000705 RID: 1797 RVA: 0x00007B0B File Offset: 0x00005D0B
			public DYNAMIC_TIME_ZONE_INFORMATION(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000706 RID: 1798 RVA: 0x0002A44F File Offset: 0x0002864F
			public DYNAMIC_TIME_ZONE_INFORMATION()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION>.NativeClassPtr))
			{
			}

			// Token: 0x17000161 RID: 353
			// (get) Token: 0x06000707 RID: 1799 RVA: 0x0002A464 File Offset: 0x00028664
			// (set) Token: 0x06000708 RID: 1800 RVA: 0x0002A48C File Offset: 0x0002868C
			public unsafe Interop.Kernel32.TIME_ZONE_INFORMATION field_Internal_TIME_ZONE_INFORMATION_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_field_Internal_TIME_ZONE_INFORMATION_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_field_Internal_TIME_ZONE_INFORMATION_0)) = value;
				}
			}

			// Token: 0x17000162 RID: 354
			// (get) Token: 0x06000709 RID: 1801 RVA: 0x0002A4B0 File Offset: 0x000286B0
			// (set) Token: 0x0600070A RID: 1802 RVA: 0x0002A4D9 File Offset: 0x000286D9
			public unsafe string TimeZoneKeyName
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_TimeZoneKeyName);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_TimeZoneKeyName), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000163 RID: 355
			// (get) Token: 0x0600070B RID: 1803 RVA: 0x0002A500 File Offset: 0x00028700
			// (set) Token: 0x0600070C RID: 1804 RVA: 0x0002A528 File Offset: 0x00028728
			public unsafe byte DynamicDaylightTimeDisabled
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DynamicDaylightTimeDisabled);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.DYNAMIC_TIME_ZONE_INFORMATION.NativeFieldInfoPtr_DynamicDaylightTimeDisabled)) = value;
				}
			}

			// Token: 0x040006C5 RID: 1733
			private static readonly IntPtr NativeFieldInfoPtr_field_Internal_TIME_ZONE_INFORMATION_0;

			// Token: 0x040006C6 RID: 1734
			private static readonly IntPtr NativeFieldInfoPtr_TimeZoneKeyName;

			// Token: 0x040006C7 RID: 1735
			private static readonly IntPtr NativeFieldInfoPtr_DynamicDaylightTimeDisabled;
		}

		// Token: 0x020000A0 RID: 160
		public enum TimeZoneInfoResult
		{
			// Token: 0x040006C9 RID: 1737
			Success,
			// Token: 0x040006CA RID: 1738
			TimeZoneNotFoundException,
			// Token: 0x040006CB RID: 1739
			InvalidTimeZoneException,
			// Token: 0x040006CC RID: 1740
			SecurityException
		}

		// Token: 0x020000A1 RID: 161
		[Serializable]
		public sealed class AdjustmentRule : Object
		{
			// Token: 0x1700016B RID: 363
			// (get) Token: 0x0600070D RID: 1805 RVA: 0x0002A54C File Offset: 0x0002874C
			public unsafe DateTime DateStart
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DateStart_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x0600070E RID: 1806 RVA: 0x0002A59C File Offset: 0x0002879C
			public unsafe DateTime DateEnd
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DateEnd_Public_get_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x0600070F RID: 1807 RVA: 0x0002A5EC File Offset: 0x000287EC
			public unsafe TimeSpan DaylightDelta
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightDelta_Public_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000710 RID: 1808 RVA: 0x0002A63C File Offset: 0x0002883C
			public unsafe TimeZoneInfo.TransitionTime DaylightTransitionStart
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightTransitionStart_Public_get_TransitionTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000711 RID: 1809 RVA: 0x0002A68C File Offset: 0x0002888C
			public unsafe TimeZoneInfo.TransitionTime DaylightTransitionEnd
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightTransitionEnd_Public_get_TransitionTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000712 RID: 1810 RVA: 0x0002A6DC File Offset: 0x000288DC
			public unsafe TimeSpan BaseUtcOffsetDelta
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_BaseUtcOffsetDelta_Internal_get_TimeSpan_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000713 RID: 1811 RVA: 0x0002A72C File Offset: 0x0002892C
			public unsafe bool NoDaylightTransitions
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_NoDaylightTransitions_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000714 RID: 1812 RVA: 0x0002A77C File Offset: 0x0002897C
			public unsafe bool HasDaylightSaving
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 1214381, RefRangeEnd = 1214387, XrefRangeStart = 1214369, XrefRangeEnd = 1214381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_HasDaylightSaving_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000715 RID: 1813 RVA: 0x0002A7CC File Offset: 0x000289CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214387, XrefRangeEnd = 1214404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(TimeZoneInfo.AdjustmentRule other)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AdjustmentRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000716 RID: 1814 RVA: 0x0002A834 File Offset: 0x00028A34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214404, XrefRangeEnd = 1214408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000717 RID: 1815 RVA: 0x0002A884 File Offset: 0x00028A84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214408, XrefRangeEnd = 1214410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref dateStart;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateEnd;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionStart;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionEnd;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffsetDelta;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noDaylightTransitions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Private_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000718 RID: 1816 RVA: 0x0002A954 File Offset: 0x00028B54
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1214415, RefRangeEnd = 1214419, XrefRangeStart = 1214410, XrefRangeEnd = 1214415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta, bool noDaylightTransitions)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref dateStart;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateEnd;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionStart;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionEnd;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref baseUtcOffsetDelta;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noDaylightTransitions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_CreateAdjustmentRule_Internal_Static_AdjustmentRule_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.AdjustmentRule>(intPtr3) : null;
			}

			// Token: 0x06000719 RID: 1817 RVA: 0x0002AA20 File Offset: 0x00028C20
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1214433, RefRangeEnd = 1214439, XrefRangeStart = 1214419, XrefRangeEnd = 1214433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsStartDateMarkerForBeginningOfYear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_IsStartDateMarkerForBeginningOfYear_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600071A RID: 1818 RVA: 0x0002AA70 File Offset: 0x00028C70
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1214453, RefRangeEnd = 1214460, XrefRangeStart = 1214439, XrefRangeEnd = 1214453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsEndDateMarkerForEndOfYear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_IsEndDateMarkerForEndOfYear_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600071B RID: 1819 RVA: 0x0002AAC0 File Offset: 0x00028CC0
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1214514, RefRangeEnd = 1214517, XrefRangeStart = 1214460, XrefRangeEnd = 1214514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, bool noDaylightTransitions)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref dateStart;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateEnd;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightDelta;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionStart;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref daylightTransitionEnd;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noDaylightTransitions;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_ValidateAdjustmentRule_Private_Static_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071C RID: 1820 RVA: 0x0002AB64 File Offset: 0x00028D64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214517, XrefRangeEnd = 1214518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600071D RID: 1821 RVA: 0x0002ABC0 File Offset: 0x00028DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214518, XrefRangeEnd = 1214549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071E RID: 1822 RVA: 0x0002AC38 File Offset: 0x00028E38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214549, XrefRangeEnd = 1214612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AdjustmentRule(SerializationInfo info, StreamingContext context)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600071F RID: 1823 RVA: 0x0002ACB8 File Offset: 0x00028EB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214612, XrefRangeEnd = 1214615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AdjustmentRule()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000720 RID: 1824 RVA: 0x0002AD04 File Offset: 0x00028F04
			// Note: this type is marked as 'beforefieldinit'.
			static AdjustmentRule()
			{
				Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "AdjustmentRule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr);
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_dateStart");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_dateEnd");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_daylightDelta");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_daylightTransitionStart");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_daylightTransitionEnd");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__baseUtcOffsetDelta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_baseUtcOffsetDelta");
				TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__noDaylightTransitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, "_noDaylightTransitions");
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DateStart_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664255);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DateEnd_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664256);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightDelta_Public_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664257);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightTransitionStart_Public_get_TransitionTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664258);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_DaylightTransitionEnd_Public_get_TransitionTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664259);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_BaseUtcOffsetDelta_Internal_get_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664260);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_NoDaylightTransitions_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664261);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_get_HasDaylightSaving_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664262);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AdjustmentRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664263);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664264);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Private_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664265);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_CreateAdjustmentRule_Internal_Static_AdjustmentRule_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664266);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_IsStartDateMarkerForBeginningOfYear_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664267);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_IsEndDateMarkerForEndOfYear_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664268);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_ValidateAdjustmentRule_Private_Static_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664269);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664270);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664271);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664272);
				TimeZoneInfo.AdjustmentRule.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.AdjustmentRule>.NativeClassPtr, 100664273);
			}

			// Token: 0x06000721 RID: 1825 RVA: 0x0000215C File Offset: 0x0000035C
			public AdjustmentRule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x06000722 RID: 1826 RVA: 0x0002AF38 File Offset: 0x00029138
			// (set) Token: 0x06000723 RID: 1827 RVA: 0x0002AF60 File Offset: 0x00029160
			public unsafe DateTime _dateStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateStart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateStart)) = value;
				}
			}

			// Token: 0x17000165 RID: 357
			// (get) Token: 0x06000724 RID: 1828 RVA: 0x0002AF84 File Offset: 0x00029184
			// (set) Token: 0x06000725 RID: 1829 RVA: 0x0002AFAC File Offset: 0x000291AC
			public unsafe DateTime _dateEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateEnd);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__dateEnd)) = value;
				}
			}

			// Token: 0x17000166 RID: 358
			// (get) Token: 0x06000726 RID: 1830 RVA: 0x0002AFD0 File Offset: 0x000291D0
			// (set) Token: 0x06000727 RID: 1831 RVA: 0x0002AFF8 File Offset: 0x000291F8
			public unsafe TimeSpan _daylightDelta
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightDelta);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightDelta)) = value;
				}
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000728 RID: 1832 RVA: 0x0002B01C File Offset: 0x0002921C
			// (set) Token: 0x06000729 RID: 1833 RVA: 0x0002B044 File Offset: 0x00029244
			public unsafe TimeZoneInfo.TransitionTime _daylightTransitionStart
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionStart);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionStart)) = value;
				}
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x0600072A RID: 1834 RVA: 0x0002B068 File Offset: 0x00029268
			// (set) Token: 0x0600072B RID: 1835 RVA: 0x0002B090 File Offset: 0x00029290
			public unsafe TimeZoneInfo.TransitionTime _daylightTransitionEnd
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionEnd);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__daylightTransitionEnd)) = value;
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x0600072C RID: 1836 RVA: 0x0002B0B4 File Offset: 0x000292B4
			// (set) Token: 0x0600072D RID: 1837 RVA: 0x0002B0DC File Offset: 0x000292DC
			public unsafe TimeSpan _baseUtcOffsetDelta
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__baseUtcOffsetDelta);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__baseUtcOffsetDelta)) = value;
				}
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x0600072E RID: 1838 RVA: 0x0002B100 File Offset: 0x00029300
			// (set) Token: 0x0600072F RID: 1839 RVA: 0x0002B128 File Offset: 0x00029328
			public unsafe bool _noDaylightTransitions
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__noDaylightTransitions);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeZoneInfo.AdjustmentRule.NativeFieldInfoPtr__noDaylightTransitions)) = value;
				}
			}

			// Token: 0x040006CD RID: 1741
			private static readonly IntPtr NativeFieldInfoPtr__dateStart;

			// Token: 0x040006CE RID: 1742
			private static readonly IntPtr NativeFieldInfoPtr__dateEnd;

			// Token: 0x040006CF RID: 1743
			private static readonly IntPtr NativeFieldInfoPtr__daylightDelta;

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeFieldInfoPtr__daylightTransitionStart;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeFieldInfoPtr__daylightTransitionEnd;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeFieldInfoPtr__baseUtcOffsetDelta;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeFieldInfoPtr__noDaylightTransitions;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr_get_DateStart_Public_get_DateTime_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr_get_DateEnd_Public_get_DateTime_0;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeMethodInfoPtr_get_DaylightDelta_Public_get_TimeSpan_0;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr_get_DaylightTransitionStart_Public_get_TransitionTime_0;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr_get_DaylightTransitionEnd_Public_get_TransitionTime_0;

			// Token: 0x040006D9 RID: 1753
			private static readonly IntPtr NativeMethodInfoPtr_get_BaseUtcOffsetDelta_Internal_get_TimeSpan_0;

			// Token: 0x040006DA RID: 1754
			private static readonly IntPtr NativeMethodInfoPtr_get_NoDaylightTransitions_Internal_get_Boolean_0;

			// Token: 0x040006DB RID: 1755
			private static readonly IntPtr NativeMethodInfoPtr_get_HasDaylightSaving_Internal_get_Boolean_0;

			// Token: 0x040006DC RID: 1756
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_AdjustmentRule_0;

			// Token: 0x040006DD RID: 1757
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040006DE RID: 1758
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0;

			// Token: 0x040006DF RID: 1759
			private static readonly IntPtr NativeMethodInfoPtr_CreateAdjustmentRule_Internal_Static_AdjustmentRule_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_TimeSpan_Boolean_0;

			// Token: 0x040006E0 RID: 1760
			private static readonly IntPtr NativeMethodInfoPtr_IsStartDateMarkerForBeginningOfYear_Internal_Boolean_0;

			// Token: 0x040006E1 RID: 1761
			private static readonly IntPtr NativeMethodInfoPtr_IsEndDateMarkerForEndOfYear_Internal_Boolean_0;

			// Token: 0x040006E2 RID: 1762
			private static readonly IntPtr NativeMethodInfoPtr_ValidateAdjustmentRule_Private_Static_Void_DateTime_DateTime_TimeSpan_TransitionTime_TransitionTime_Boolean_0;

			// Token: 0x040006E3 RID: 1763
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

			// Token: 0x040006E4 RID: 1764
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040006E5 RID: 1765
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040006E6 RID: 1766
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
		}

		// Token: 0x020000A2 RID: 162
		[Serializable]
		[StructLayout(2)]
		public struct TransitionTime
		{
			// Token: 0x17000173 RID: 371
			// (get) Token: 0x06000730 RID: 1840 RVA: 0x0002B14C File Offset: 0x0002934C
			public unsafe DateTime TimeOfDay
			{
				[CallerCount(88)]
				[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_TimeOfDay_Public_get_DateTime_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x06000731 RID: 1841 RVA: 0x0002B190 File Offset: 0x00029390
			public unsafe int Month
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x06000732 RID: 1842 RVA: 0x0002B1D4 File Offset: 0x000293D4
			public unsafe int Week
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Week_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x06000733 RID: 1843 RVA: 0x0002B218 File Offset: 0x00029418
			public unsafe int Day
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000734 RID: 1844 RVA: 0x0002B25C File Offset: 0x0002945C
			public unsafe DayOfWeek DayOfWeek
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000735 RID: 1845 RVA: 0x0002B2A0 File Offset: 0x000294A0
			public unsafe bool IsFixedDateRule
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_IsFixedDateRule_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000736 RID: 1846 RVA: 0x0002B2E4 File Offset: 0x000294E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214615, XrefRangeEnd = 1214619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Object obj)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000737 RID: 1847 RVA: 0x0002B33C File Offset: 0x0002953C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214619, XrefRangeEnd = 1214620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool operator !=(TimeZoneInfo.TransitionTime t1, TimeZoneInfo.TransitionTime t2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref t1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransitionTime_TransitionTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000738 RID: 1848 RVA: 0x0002B3A4 File Offset: 0x000295A4
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 1214624, RefRangeEnd = 1214635, XrefRangeStart = 1214620, XrefRangeEnd = 1214624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Equals(TimeZoneInfo.TransitionTime other)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref other;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionTime_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000739 RID: 1849 RVA: 0x0002B3F8 File Offset: 0x000295F8
			[CallerCount(0)]
			public unsafe override int GetHashCode()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600073A RID: 1850 RVA: 0x0002B43C File Offset: 0x0002963C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214635, XrefRangeEnd = 1214636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref timeOfDay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref week;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dayOfWeek;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isFixedDateRule;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr__ctor_Private_Void_DateTime_Int32_Int32_Int32_DayOfWeek_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600073B RID: 1851 RVA: 0x0002B4E0 File Offset: 0x000296E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214636, XrefRangeEnd = 1214637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TimeZoneInfo.TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref timeOfDay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_CreateFixedDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600073C RID: 1852 RVA: 0x0002B55C File Offset: 0x0002975C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214637, XrefRangeEnd = 1214638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TimeZoneInfo.TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref timeOfDay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref week;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dayOfWeek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_CreateFloatingDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_DayOfWeek_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600073D RID: 1853 RVA: 0x0002B5E8 File Offset: 0x000297E8
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1214648, RefRangeEnd = 1214661, XrefRangeStart = 1214638, XrefRangeEnd = 1214648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref timeOfDay;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref month;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref week;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref day;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dayOfWeek;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_ValidateTransitionTime_Private_Static_Void_DateTime_Int32_Int32_Int32_DayOfWeek_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600073E RID: 1854 RVA: 0x0002B67C File Offset: 0x0002987C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214661, XrefRangeEnd = 1214662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600073F RID: 1855 RVA: 0x0002B6C8 File Offset: 0x000298C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214662, XrefRangeEnd = 1214683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000740 RID: 1856 RVA: 0x0002B730 File Offset: 0x00029930
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214683, XrefRangeEnd = 1214736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TransitionTime(SerializationInfo info, StreamingContext context)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.TransitionTime.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000741 RID: 1857 RVA: 0x0002B798 File Offset: 0x00029998
			// Note: this type is marked as 'beforefieldinit'.
			static TransitionTime()
			{
				Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "TransitionTime");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr);
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__timeOfDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_timeOfDay");
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__month = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_month");
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__week = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_week");
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__day = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_day");
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__dayOfWeek = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_dayOfWeek");
				TimeZoneInfo.TransitionTime.NativeFieldInfoPtr__isFixedDateRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, "_isFixedDateRule");
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_TimeOfDay_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664274);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Month_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664275);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Week_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664276);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_Day_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664277);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664278);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_get_IsFixedDateRule_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664279);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664280);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransitionTime_TransitionTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664281);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664282);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664283);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr__ctor_Private_Void_DateTime_Int32_Int32_Int32_DayOfWeek_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664284);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_CreateFixedDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664285);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_CreateFloatingDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664286);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_ValidateTransitionTime_Private_Static_Void_DateTime_Int32_Int32_Int32_DayOfWeek_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664287);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664288);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664289);
				TimeZoneInfo.TransitionTime.NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, 100664290);
			}

			// Token: 0x06000742 RID: 1858 RVA: 0x0002B98F File Offset: 0x00029B8F
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeZoneInfo.TransitionTime>.NativeClassPtr, ref this));
			}

			// Token: 0x040006E7 RID: 1767
			private static readonly IntPtr NativeFieldInfoPtr__timeOfDay;

			// Token: 0x040006E8 RID: 1768
			private static readonly IntPtr NativeFieldInfoPtr__month;

			// Token: 0x040006E9 RID: 1769
			private static readonly IntPtr NativeFieldInfoPtr__week;

			// Token: 0x040006EA RID: 1770
			private static readonly IntPtr NativeFieldInfoPtr__day;

			// Token: 0x040006EB RID: 1771
			private static readonly IntPtr NativeFieldInfoPtr__dayOfWeek;

			// Token: 0x040006EC RID: 1772
			private static readonly IntPtr NativeFieldInfoPtr__isFixedDateRule;

			// Token: 0x040006ED RID: 1773
			private static readonly IntPtr NativeMethodInfoPtr_get_TimeOfDay_Public_get_DateTime_0;

			// Token: 0x040006EE RID: 1774
			private static readonly IntPtr NativeMethodInfoPtr_get_Month_Public_get_Int32_0;

			// Token: 0x040006EF RID: 1775
			private static readonly IntPtr NativeMethodInfoPtr_get_Week_Public_get_Int32_0;

			// Token: 0x040006F0 RID: 1776
			private static readonly IntPtr NativeMethodInfoPtr_get_Day_Public_get_Int32_0;

			// Token: 0x040006F1 RID: 1777
			private static readonly IntPtr NativeMethodInfoPtr_get_DayOfWeek_Public_get_DayOfWeek_0;

			// Token: 0x040006F2 RID: 1778
			private static readonly IntPtr NativeMethodInfoPtr_get_IsFixedDateRule_Public_get_Boolean_0;

			// Token: 0x040006F3 RID: 1779
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x040006F4 RID: 1780
			private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TransitionTime_TransitionTime_0;

			// Token: 0x040006F5 RID: 1781
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TransitionTime_0;

			// Token: 0x040006F6 RID: 1782
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x040006F7 RID: 1783
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_DateTime_Int32_Int32_Int32_DayOfWeek_Boolean_0;

			// Token: 0x040006F8 RID: 1784
			private static readonly IntPtr NativeMethodInfoPtr_CreateFixedDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_0;

			// Token: 0x040006F9 RID: 1785
			private static readonly IntPtr NativeMethodInfoPtr_CreateFloatingDateRule_Public_Static_TransitionTime_DateTime_Int32_Int32_DayOfWeek_0;

			// Token: 0x040006FA RID: 1786
			private static readonly IntPtr NativeMethodInfoPtr_ValidateTransitionTime_Private_Static_Void_DateTime_Int32_Int32_Int32_DayOfWeek_0;

			// Token: 0x040006FB RID: 1787
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

			// Token: 0x040006FC RID: 1788
			private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040006FD RID: 1789
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_SerializationInfo_StreamingContext_0;

			// Token: 0x040006FE RID: 1790
			[FieldOffset(0)]
			public readonly DateTime _timeOfDay;

			// Token: 0x040006FF RID: 1791
			[FieldOffset(8)]
			public readonly byte _month;

			// Token: 0x04000700 RID: 1792
			[FieldOffset(9)]
			public readonly byte _week;

			// Token: 0x04000701 RID: 1793
			[FieldOffset(10)]
			public readonly byte _day;

			// Token: 0x04000702 RID: 1794
			[FieldOffset(12)]
			public readonly DayOfWeek _dayOfWeek;

			// Token: 0x04000703 RID: 1795
			[FieldOffset(16)]
			[MarshalAs(4)]
			public readonly bool _isFixedDateRule;
		}

		// Token: 0x020000A3 RID: 163
		[ObfuscatedName("System.TimeZoneInfo/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique : Object
		{
			// Token: 0x06000743 RID: 1859 RVA: 0x0002B9A4 File Offset: 0x00029BA4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000744 RID: 1860 RVA: 0x0002B9F0 File Offset: 0x00029BF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214736, XrefRangeEnd = 1214745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSystemTimeZonesWinRTFallback_b__49_0(TimeZoneInfo x, TimeZoneInfo y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__GetSystemTimeZonesWinRTFallback_b__49_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000745 RID: 1861 RVA: 0x0002BA70 File Offset: 0x00029C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214745, XrefRangeEnd = 1214754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSystemTimeZones_b__110_0(TimeZoneInfo x, TimeZoneInfo y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__GetSystemTimeZones_b__110_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000746 RID: 1862 RVA: 0x0002BAF0 File Offset: 0x00029CF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1214754, XrefRangeEnd = 1214767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__157_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr___cctor_b__157_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000747 RID: 1863 RVA: 0x0002BB40 File Offset: 0x00029D40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique()
			{
				Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeZoneInfo>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr);
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, "<>9");
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__49_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, "<>9__49_0");
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__110_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, "<>9__110_0");
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, 100664292);
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__GetSystemTimeZonesWinRTFallback_b__49_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, 100664293);
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr__GetSystemTimeZones_b__110_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, 100664294);
				TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeMethodInfoPtr___cctor_b__157_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>.NativeClassPtr, 100664295);
			}

			// Token: 0x06000748 RID: 1864 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000749 RID: 1865 RVA: 0x0002BBF8 File Offset: 0x00029DF8
			// (set) Token: 0x0600074A RID: 1866 RVA: 0x0002BC23 File Offset: 0x00029E23
			public unsafe static TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x0600074B RID: 1867 RVA: 0x0002BC38 File Offset: 0x00029E38
			// (set) Token: 0x0600074C RID: 1868 RVA: 0x0002BC63 File Offset: 0x00029E63
			public unsafe static Comparison<TimeZoneInfo> __9__49_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__49_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<TimeZoneInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__49_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x0600074D RID: 1869 RVA: 0x0002BC78 File Offset: 0x00029E78
			// (set) Token: 0x0600074E RID: 1870 RVA: 0x0002BCA3 File Offset: 0x00029EA3
			public unsafe static Comparison<TimeZoneInfo> __9__110_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__110_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<TimeZoneInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TimeZoneInfo.ObjectCompilerGeneratedNPrivateSealedObCo1TiCo1TiUnique.NativeFieldInfoPtr___9__110_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000704 RID: 1796
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000705 RID: 1797
			private static readonly IntPtr NativeFieldInfoPtr___9__49_0;

			// Token: 0x04000706 RID: 1798
			private static readonly IntPtr NativeFieldInfoPtr___9__110_0;

			// Token: 0x04000707 RID: 1799
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000708 RID: 1800
			private static readonly IntPtr NativeMethodInfoPtr__GetSystemTimeZonesWinRTFallback_b__49_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0;

			// Token: 0x04000709 RID: 1801
			private static readonly IntPtr NativeMethodInfoPtr__GetSystemTimeZones_b__110_0_Internal_Int32_TimeZoneInfo_TimeZoneInfo_0;

			// Token: 0x0400070A RID: 1802
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__157_0_Internal_Boolean_0;
		}
	}
}
