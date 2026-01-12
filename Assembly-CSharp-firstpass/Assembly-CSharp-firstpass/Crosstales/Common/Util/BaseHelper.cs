using System;
using System.Runtime.InteropServices;
using Crosstales.Common.Model.Enum;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Crosstales.Common.Util
{
	// Token: 0x02000088 RID: 136
	public class BaseHelper : global::Il2CppSystem.Object
	{
		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0002AFEC File Offset: 0x000291EC
		public unsafe static CultureInfo BaseCulture
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036845, XrefRangeEnd = 1036858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_BaseCulture_Public_Static_get_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002B034 File Offset: 0x00029234
		public unsafe static bool isEditorMode
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1036868, RefRangeEnd = 1036876, XrefRangeStart = 1036858, XrefRangeEnd = 1036868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isEditorMode_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0002B078 File Offset: 0x00029278
		public unsafe static bool isIL2CPP
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isIL2CPP_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0002B0BC File Offset: 0x000292BC
		public unsafe static Platform CurrentPlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036876, XrefRangeEnd = 1036879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_CurrentPlatform_Public_Static_get_Platform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x0002B100 File Offset: 0x00029300
		public unsafe static int AndroidAPILevel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036879, XrefRangeEnd = 1036883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_AndroidAPILevel_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x0002B144 File Offset: 0x00029344
		public unsafe static bool isWindowsPlatform
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWindowsPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x0002B188 File Offset: 0x00029388
		public unsafe static bool isMacOSPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isMacOSPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600094F RID: 2383 RVA: 0x0002B1CC File Offset: 0x000293CC
		public unsafe static bool isLinuxPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isLinuxPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x0002B210 File Offset: 0x00029410
		public unsafe static bool isStandalonePlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036883, XrefRangeEnd = 1036886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isStandalonePlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x06000951 RID: 2385 RVA: 0x0002B254 File Offset: 0x00029454
		public unsafe static bool isAndroidPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isAndroidPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0002B298 File Offset: 0x00029498
		public unsafe static bool isIOSPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isIOSPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000953 RID: 2387 RVA: 0x0002B2DC File Offset: 0x000294DC
		public unsafe static bool isTvOSPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isTvOSPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0002B320 File Offset: 0x00029520
		public unsafe static bool isWSAPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWSAPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x0002B364 File Offset: 0x00029564
		public unsafe static bool isXboxOnePlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isXboxOnePlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0002B3A8 File Offset: 0x000295A8
		public unsafe static bool isPS4Platform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isPS4Platform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x0002B3EC File Offset: 0x000295EC
		public unsafe static bool isWebGLPlatform
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWebGLPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002B430 File Offset: 0x00029630
		public unsafe static bool isWebPlatform
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1036889, RefRangeEnd = 1036890, XrefRangeStart = 1036886, XrefRangeEnd = 1036889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWebPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x0002B474 File Offset: 0x00029674
		public unsafe static bool isWindowsBasedPlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036890, XrefRangeEnd = 1036893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWindowsBasedPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x0002B4B8 File Offset: 0x000296B8
		public unsafe static bool isWSABasedPlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036893, XrefRangeEnd = 1036898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWSABasedPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x0002B4FC File Offset: 0x000296FC
		public unsafe static bool isAppleBasedPlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036898, XrefRangeEnd = 1036905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isAppleBasedPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x0002B540 File Offset: 0x00029740
		public unsafe static bool isIOSBasedPlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036905, XrefRangeEnd = 1036910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isIOSBasedPlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0002B584 File Offset: 0x00029784
		public unsafe static bool isMobilePlatform
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036910, XrefRangeEnd = 1036920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x0600095E RID: 2398 RVA: 0x0002B5C8 File Offset: 0x000297C8
		public unsafe static bool isEditor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1036927, RefRangeEnd = 1036929, XrefRangeStart = 1036920, XrefRangeEnd = 1036927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x0002B60C File Offset: 0x0002980C
		public unsafe static bool isWindowsEditor
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isWindowsEditor_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0002B650 File Offset: 0x00029850
		public unsafe static bool isMacOSEditor
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isMacOSEditor_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x0002B694 File Offset: 0x00029894
		public unsafe static bool isLinuxEditor
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_get_isLinuxEditor_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0002B6D8 File Offset: 0x000298D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036929, XrefRangeEnd = 1036934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002B70C File Offset: 0x0002990C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1036940, RefRangeEnd = 1036942, XrefRangeStart = 1036934, XrefRangeEnd = 1036940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreateString(string generateChars, int stringLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(generateChars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stringLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_CreateString_Public_Static_String_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002B774 File Offset: 0x00029974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036942, XrefRangeEnd = 1036988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<string> SplitStringToLines(string text, bool ignoreCommentedLines = true, int skipHeaderLines = 0, int skipFooterLines = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCommentedLines;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipHeaderLines;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipFooterLines;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_SplitStringToLines_Public_Static_List_1_String_String_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002B80C File Offset: 0x00029A0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036988, XrefRangeEnd = 1037009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatBytesToHRF(long bytes, bool useSI = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bytes;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useSI;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_FormatBytesToHRF_Public_Static_String_Int64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002B870 File Offset: 0x00029A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037009, XrefRangeEnd = 1037090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatSecondsToHRF(double seconds)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_FormatSecondsToHRF_Public_Static_String_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002B8C0 File Offset: 0x00029AC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037090, XrefRangeEnd = 1037100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color HSVToRGB(float h, float s, float v, float a = 1f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref h;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref s;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_HSVToRGB_Public_Static_Color_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002B94C File Offset: 0x00029B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037100, XrefRangeEnd = 1037231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GenerateLoremIpsum(int length, int minSentences = 1, int maxSentences = 2147483647, int minWords = 1, int maxWords = 15)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minSentences;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxSentences;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minWords;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxWords;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_GenerateLoremIpsum_Public_Static_String_Int32_Int32_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002B9E8 File Offset: 0x00029BE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1037271, RefRangeEnd = 1037272, XrefRangeStart = 1037231, XrefRangeEnd = 1037271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LanguageToISO639(SystemLanguage language)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref language;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_LanguageToISO639_Public_Static_String_SystemLanguage_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002BA38 File Offset: 0x00029C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037272, XrefRangeEnd = 1037318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SystemLanguage ISO639ToLanguage(string isoCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(isoCode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_ISO639ToLanguage_Public_Static_SystemLanguage_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002BA90 File Offset: 0x00029C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037318, XrefRangeEnd = 1037364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static global::Il2CppSystem.Object InvokeMethod(string className, string methodName, BindingFlags flags = BindingFlags.Static | BindingFlags.Public, Il2CppReferenceArray<global::Il2CppSystem.Object> parameters = null)
		{
			if (parameters == null)
			{
				parameters = new Il2CppReferenceArray<global::Il2CppSystem.Object>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(className);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_InvokeMethod_Public_Static_Object_String_String_BindingFlags_Il2CppReferenceArray_1_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002BB48 File Offset: 0x00029D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037364, XrefRangeEnd = 1037387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetArgument(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_GetArgument_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002BB9C File Offset: 0x00029D9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037387, XrefRangeEnd = 1037400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetArguments()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_GetArguments_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002BBE4 File Offset: 0x00029DE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037400, XrefRangeEnd = 1037450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Dictionary<string, List<string>> ParseJSON(string json)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(json);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_ParseJSON_Public_Static_Dictionary_2_String_List_1_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, List<string>>>(intPtr3) : null;
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x0002BC44 File Offset: 0x00029E44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1037450, XrefRangeEnd = 1037454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string addLeadingZero(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr_addLeadingZero_Private_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002BC94 File Offset: 0x00029E94
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseHelper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0002BCDF File Offset: 0x00029EDF
		public static global::Il2CppSystem.Object InvokeMethod(string className, string methodName, [Optional] BindingFlags flags, params global::Il2CppSystem.Object[] parameters)
		{
			return BaseHelper.InvokeMethod(className, methodName, flags, new Il2CppReferenceArray<global::Il2CppSystem.Object>(parameters));
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x0002BCFC File Offset: 0x00029EFC
		// Note: this type is marked as 'beforefieldinit'.
		static BaseHelper()
		{
			Il2CppClassPointerStore<BaseHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "BaseHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr);
			BaseHelper.NativeFieldInfoPtr_ApplicationIsPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, "ApplicationIsPlaying");
			BaseHelper.NativeFieldInfoPtr__rnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, "_rnd");
			BaseHelper.NativeFieldInfoPtr__args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, "_args");
			BaseHelper.NativeFieldInfoPtr__androidAPILevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, "_androidAPILevel");
			BaseHelper.NativeMethodInfoPtr_get_BaseCulture_Public_Static_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664213);
			BaseHelper.NativeMethodInfoPtr_get_isEditorMode_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664214);
			BaseHelper.NativeMethodInfoPtr_get_isIL2CPP_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664215);
			BaseHelper.NativeMethodInfoPtr_get_CurrentPlatform_Public_Static_get_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664216);
			BaseHelper.NativeMethodInfoPtr_get_AndroidAPILevel_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664217);
			BaseHelper.NativeMethodInfoPtr_get_isWindowsPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664218);
			BaseHelper.NativeMethodInfoPtr_get_isMacOSPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664219);
			BaseHelper.NativeMethodInfoPtr_get_isLinuxPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664220);
			BaseHelper.NativeMethodInfoPtr_get_isStandalonePlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664221);
			BaseHelper.NativeMethodInfoPtr_get_isAndroidPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664222);
			BaseHelper.NativeMethodInfoPtr_get_isIOSPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664223);
			BaseHelper.NativeMethodInfoPtr_get_isTvOSPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664224);
			BaseHelper.NativeMethodInfoPtr_get_isWSAPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664225);
			BaseHelper.NativeMethodInfoPtr_get_isXboxOnePlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664226);
			BaseHelper.NativeMethodInfoPtr_get_isPS4Platform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664227);
			BaseHelper.NativeMethodInfoPtr_get_isWebGLPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664228);
			BaseHelper.NativeMethodInfoPtr_get_isWebPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664229);
			BaseHelper.NativeMethodInfoPtr_get_isWindowsBasedPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664230);
			BaseHelper.NativeMethodInfoPtr_get_isWSABasedPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664231);
			BaseHelper.NativeMethodInfoPtr_get_isAppleBasedPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664232);
			BaseHelper.NativeMethodInfoPtr_get_isIOSBasedPlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664233);
			BaseHelper.NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664234);
			BaseHelper.NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664235);
			BaseHelper.NativeMethodInfoPtr_get_isWindowsEditor_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664236);
			BaseHelper.NativeMethodInfoPtr_get_isMacOSEditor_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664237);
			BaseHelper.NativeMethodInfoPtr_get_isLinuxEditor_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664238);
			BaseHelper.NativeMethodInfoPtr_initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664239);
			BaseHelper.NativeMethodInfoPtr_CreateString_Public_Static_String_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664240);
			BaseHelper.NativeMethodInfoPtr_SplitStringToLines_Public_Static_List_1_String_String_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664241);
			BaseHelper.NativeMethodInfoPtr_FormatBytesToHRF_Public_Static_String_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664242);
			BaseHelper.NativeMethodInfoPtr_FormatSecondsToHRF_Public_Static_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664243);
			BaseHelper.NativeMethodInfoPtr_HSVToRGB_Public_Static_Color_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664244);
			BaseHelper.NativeMethodInfoPtr_GenerateLoremIpsum_Public_Static_String_Int32_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664245);
			BaseHelper.NativeMethodInfoPtr_LanguageToISO639_Public_Static_String_SystemLanguage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664246);
			BaseHelper.NativeMethodInfoPtr_ISO639ToLanguage_Public_Static_SystemLanguage_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664247);
			BaseHelper.NativeMethodInfoPtr_InvokeMethod_Public_Static_Object_String_String_BindingFlags_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664248);
			BaseHelper.NativeMethodInfoPtr_GetArgument_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664249);
			BaseHelper.NativeMethodInfoPtr_GetArguments_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664250);
			BaseHelper.NativeMethodInfoPtr_ParseJSON_Public_Static_Dictionary_2_String_List_1_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664251);
			BaseHelper.NativeMethodInfoPtr_addLeadingZero_Private_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664252);
			BaseHelper.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, 100664253);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x000027A0 File Offset: 0x000009A0
		public BaseHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0002C0B0 File Offset: 0x0002A2B0
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0002C0CE File Offset: 0x0002A2CE
		public unsafe static bool ApplicationIsPlaying
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BaseHelper.NativeFieldInfoPtr_ApplicationIsPlaying, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseHelper.NativeFieldInfoPtr_ApplicationIsPlaying, (void*)(&value));
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0002C0E0 File Offset: 0x0002A2E0
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0002C10B File Offset: 0x0002A30B
		public unsafe static global::Il2CppSystem.Random _rnd
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseHelper.NativeFieldInfoPtr__rnd, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Random>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseHelper.NativeFieldInfoPtr__rnd, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0002C120 File Offset: 0x0002A320
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0002C14B File Offset: 0x0002A34B
		public unsafe static Il2CppStringArray _args
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseHelper.NativeFieldInfoPtr__args, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseHelper.NativeFieldInfoPtr__args, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0002C160 File Offset: 0x0002A360
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0002C17E File Offset: 0x0002A37E
		public unsafe static int _androidAPILevel
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseHelper.NativeFieldInfoPtr__androidAPILevel, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseHelper.NativeFieldInfoPtr__androidAPILevel, (void*)(&value));
			}
		}

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeFieldInfoPtr_ApplicationIsPlaying;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeFieldInfoPtr__rnd;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeFieldInfoPtr__args;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeFieldInfoPtr__androidAPILevel;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseCulture_Public_Static_get_CultureInfo_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr_get_isEditorMode_Public_Static_get_Boolean_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_get_isIL2CPP_Public_Static_get_Boolean_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentPlatform_Public_Static_get_Platform_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_get_AndroidAPILevel_Public_Static_get_Int32_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_get_isWindowsPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_get_isMacOSPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_get_isLinuxPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_get_isStandalonePlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_get_isAndroidPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_get_isIOSPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_get_isTvOSPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_get_isWSAPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_get_isXboxOnePlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_get_isPS4Platform_Public_Static_get_Boolean_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_get_isWebGLPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_get_isWebPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_get_isWindowsBasedPlatform_Public_Static_get_Boolean_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_get_isWSABasedPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_get_isAppleBasedPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_get_isIOSBasedPlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr_get_isMobilePlatform_Public_Static_get_Boolean_0;

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeMethodInfoPtr_get_isEditor_Public_Static_get_Boolean_0;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeMethodInfoPtr_get_isWindowsEditor_Public_Static_get_Boolean_0;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeMethodInfoPtr_get_isMacOSEditor_Public_Static_get_Boolean_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeMethodInfoPtr_get_isLinuxEditor_Public_Static_get_Boolean_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeMethodInfoPtr_initialize_Private_Static_Void_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeMethodInfoPtr_CreateString_Public_Static_String_String_Int32_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeMethodInfoPtr_SplitStringToLines_Public_Static_List_1_String_String_Boolean_Int32_Int32_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_FormatBytesToHRF_Public_Static_String_Int64_Boolean_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_FormatSecondsToHRF_Public_Static_String_Double_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr_HSVToRGB_Public_Static_Color_Single_Single_Single_Single_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_GenerateLoremIpsum_Public_Static_String_Int32_Int32_Int32_Int32_Int32_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_LanguageToISO639_Public_Static_String_SystemLanguage_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_ISO639ToLanguage_Public_Static_SystemLanguage_String_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_InvokeMethod_Public_Static_Object_String_String_BindingFlags_Il2CppReferenceArray_1_Object_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_GetArgument_Public_Static_String_String_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_GetArguments_Public_Static_Il2CppStringArray_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_ParseJSON_Public_Static_Dictionary_2_String_List_1_String_String_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_addLeadingZero_Private_Static_String_Int32_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("Crosstales.Common.Util.BaseHelper/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600097C RID: 2428 RVA: 0x0002C190 File Offset: 0x0002A390
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600097D RID: 2429 RVA: 0x0002C1DC File Offset: 0x0002A3DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036844, XrefRangeEnd = 1036845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Type> _InvokeMethod_b__65_0(Assembly assembly)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(assembly);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__InvokeMethod_b__65_0_Internal_IEnumerable_1_Type_Assembly_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Type>>(intPtr3) : null;
				}
			}

			// Token: 0x0600097E RID: 2430 RVA: 0x0002C24C File Offset: 0x0002A44C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique()
			{
				Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseHelper>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr);
				BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, "<>9");
				BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__65_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, "<>9__65_0");
				BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, 100664256);
				BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeMethodInfoPtr__InvokeMethod_b__65_0_Internal_IEnumerable_1_Type_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>.NativeClassPtr, 100664257);
			}

			// Token: 0x0600097F RID: 2431 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002C2C8 File Offset: 0x0002A4C8
			// (set) Token: 0x06000981 RID: 2433 RVA: 0x0002C2F3 File Offset: 0x0002A4F3
			public unsafe static BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002C308 File Offset: 0x0002A508
			// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002C333 File Offset: 0x0002A533
			public unsafe static Func<Assembly, IEnumerable<Type>> __9__65_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__65_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Assembly, IEnumerable<Type>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BaseHelper.ObjectCompilerGeneratedNPrivateSealedObFu2AsIE1TyUnique.NativeFieldInfoPtr___9__65_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040006A0 RID: 1696
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040006A1 RID: 1697
			private static readonly IntPtr NativeFieldInfoPtr___9__65_0;

			// Token: 0x040006A2 RID: 1698
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040006A3 RID: 1699
			private static readonly IntPtr NativeMethodInfoPtr__InvokeMethod_b__65_0_Internal_IEnumerable_1_Type_Assembly_0;
		}
	}
}
