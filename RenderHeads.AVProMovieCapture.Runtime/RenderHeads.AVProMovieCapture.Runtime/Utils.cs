using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000063 RID: 99
	public class Utils : global::Il2CppSystem.Object
	{
		// Token: 0x060006D7 RID: 1751 RVA: 0x00020A6C File Offset: 0x0001EC6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054964, RefRangeEnd = 1054965, XrefRangeStart = 1054957, XrefRangeEnd = 1054964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetNativeImageSequenceFormatNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetNativeImageSequenceFormatNames_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00020AB4 File Offset: 0x0001ECB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054965, XrefRangeEnd = 1054966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasAlphaChannel(RenderTextureFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_HasAlphaChannel_Public_Static_Boolean_RenderTextureFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00020B08 File Offset: 0x0001ED08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054966, XrefRangeEnd = 1054976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RenderTextureFormat GetBestRenderTextureFormat(bool supportHDR, bool supportTransparency, bool favourSpeedOverQuality)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref supportHDR;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref supportTransparency;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref favourSpeedOverQuality;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetBestRenderTextureFormat_Public_Static_RenderTextureFormat_Boolean_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00020B84 File Offset: 0x0001ED84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054976, XrefRangeEnd = 1054993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Camera GetUltimateRenderCamera()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetUltimateRenderCamera_Public_Static_Camera_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00020BCC File Offset: 0x0001EDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1054998, RefRangeEnd = 1054999, XrefRangeStart = 1054993, XrefRangeEnd = 1054998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasContributingCameras(Camera parentCamera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentCamera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_HasContributingCameras_Public_Static_Boolean_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00020C24 File Offset: 0x0001EE24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1055072, RefRangeEnd = 1055073, XrefRangeStart = 1054999, XrefRangeEnd = 1055072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Camera> FindContributingCameras(Camera parentCamera)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(parentCamera);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_FindContributingCameras_Public_Static_Il2CppReferenceArray_1_Camera_Camera_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr3) : null;
			}
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00020C84 File Offset: 0x0001EE84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055073, XrefRangeEnd = 1055249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string URLEscapePathByPercentEncoding(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_URLEscapePathByPercentEncoding_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00020CD8 File Offset: 0x0001EED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1055263, RefRangeEnd = 1055264, XrefRangeStart = 1055249, XrefRangeEnd = 1055263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShowInExplorer(string itemPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_ShowInExplorer_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00020D30 File Offset: 0x0001EF30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1055276, RefRangeEnd = 1055277, XrefRangeStart = 1055264, XrefRangeEnd = 1055276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool OpenInDefaultApp(string itemPath)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(itemPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_OpenInDefaultApp_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00020D88 File Offset: 0x0001EF88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055277, XrefRangeEnd = 1055283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetFileSize(string filename)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetFileSize_Public_Static_Int64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00020DE0 File Offset: 0x0001EFE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055283, XrefRangeEnd = 1055286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetDiskFreeSpaceEx(string lpDirectoryName, out ulong lpFreeBytesAvailable, out ulong lpTotalNumberOfBytes, out ulong lpTotalNumberOfFreeBytes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(lpDirectoryName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpFreeBytesAvailable;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpTotalNumberOfBytes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lpTotalNumberOfFreeBytes;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetDiskFreeSpaceEx_Private_Static_Boolean_String_byref_UInt64_byref_UInt64_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00020E74 File Offset: 0x0001F074
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055286, XrefRangeEnd = 1055298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DriveFreeBytes(string folderName, out ulong freespace)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(folderName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &freespace;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_DriveFreeBytes_Public_Static_Boolean_String_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00020EE0 File Offset: 0x0001F0E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055298, XrefRangeEnd = 1055305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetImageFileExtension(ImageSequenceFormat format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr_GetImageFileExtension_Public_Static_String_ImageSequenceFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x00020F30 File Offset: 0x0001F130
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Utils()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Utils>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00020F7C File Offset: 0x0001F17C
		// Note: this type is marked as 'beforefieldinit'.
		static Utils()
		{
			Il2CppClassPointerStore<Utils>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "Utils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utils>.NativeClassPtr);
			Utils.NativeFieldInfoPtr_WindowsImageSequenceFormatNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "WindowsImageSequenceFormatNames");
			Utils.NativeFieldInfoPtr_MacOSImageSequenceFormatNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "MacOSImageSequenceFormatNames");
			Utils.NativeFieldInfoPtr_IOSImageSequenceFormatNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "IOSImageSequenceFormatNames");
			Utils.NativeFieldInfoPtr_AndroidImageSequenceFormatNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils>.NativeClassPtr, "AndroidImageSequenceFormatNames");
			Utils.NativeMethodInfoPtr_GetNativeImageSequenceFormatNames_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664042);
			Utils.NativeMethodInfoPtr_HasAlphaChannel_Public_Static_Boolean_RenderTextureFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664043);
			Utils.NativeMethodInfoPtr_GetBestRenderTextureFormat_Public_Static_RenderTextureFormat_Boolean_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664044);
			Utils.NativeMethodInfoPtr_GetUltimateRenderCamera_Public_Static_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664045);
			Utils.NativeMethodInfoPtr_HasContributingCameras_Public_Static_Boolean_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664046);
			Utils.NativeMethodInfoPtr_FindContributingCameras_Public_Static_Il2CppReferenceArray_1_Camera_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664047);
			Utils.NativeMethodInfoPtr_URLEscapePathByPercentEncoding_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664048);
			Utils.NativeMethodInfoPtr_ShowInExplorer_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664049);
			Utils.NativeMethodInfoPtr_OpenInDefaultApp_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664050);
			Utils.NativeMethodInfoPtr_GetFileSize_Public_Static_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664051);
			Utils.NativeMethodInfoPtr_GetDiskFreeSpaceEx_Private_Static_Boolean_String_byref_UInt64_byref_UInt64_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664052);
			Utils.NativeMethodInfoPtr_DriveFreeBytes_Public_Static_Boolean_String_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664053);
			Utils.NativeMethodInfoPtr_GetImageFileExtension_Public_Static_String_ImageSequenceFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664054);
			Utils.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils>.NativeClassPtr, 100664055);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0000714F File Offset: 0x0000534F
		public Utils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x00021114 File Offset: 0x0001F314
		// (set) Token: 0x060006E8 RID: 1768 RVA: 0x0002113F File Offset: 0x0001F33F
		public unsafe static Il2CppStringArray WindowsImageSequenceFormatNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_WindowsImageSequenceFormatNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_WindowsImageSequenceFormatNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x00021154 File Offset: 0x0001F354
		// (set) Token: 0x060006EA RID: 1770 RVA: 0x0002117F File Offset: 0x0001F37F
		public unsafe static Il2CppStringArray MacOSImageSequenceFormatNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_MacOSImageSequenceFormatNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_MacOSImageSequenceFormatNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x00021194 File Offset: 0x0001F394
		// (set) Token: 0x060006EC RID: 1772 RVA: 0x000211BF File Offset: 0x0001F3BF
		public unsafe static Il2CppStringArray IOSImageSequenceFormatNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_IOSImageSequenceFormatNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_IOSImageSequenceFormatNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x000211D4 File Offset: 0x0001F3D4
		// (set) Token: 0x060006EE RID: 1774 RVA: 0x000211FF File Offset: 0x0001F3FF
		public unsafe static Il2CppStringArray AndroidImageSequenceFormatNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Utils.NativeFieldInfoPtr_AndroidImageSequenceFormatNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Utils.NativeFieldInfoPtr_AndroidImageSequenceFormatNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000597 RID: 1431
		private static readonly IntPtr NativeFieldInfoPtr_WindowsImageSequenceFormatNames;

		// Token: 0x04000598 RID: 1432
		private static readonly IntPtr NativeFieldInfoPtr_MacOSImageSequenceFormatNames;

		// Token: 0x04000599 RID: 1433
		private static readonly IntPtr NativeFieldInfoPtr_IOSImageSequenceFormatNames;

		// Token: 0x0400059A RID: 1434
		private static readonly IntPtr NativeFieldInfoPtr_AndroidImageSequenceFormatNames;

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeMethodInfoPtr_GetNativeImageSequenceFormatNames_Public_Static_Il2CppStringArray_0;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeMethodInfoPtr_HasAlphaChannel_Public_Static_Boolean_RenderTextureFormat_0;

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeMethodInfoPtr_GetBestRenderTextureFormat_Public_Static_RenderTextureFormat_Boolean_Boolean_Boolean_0;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeMethodInfoPtr_GetUltimateRenderCamera_Public_Static_Camera_0;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeMethodInfoPtr_HasContributingCameras_Public_Static_Boolean_Camera_0;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeMethodInfoPtr_FindContributingCameras_Public_Static_Il2CppReferenceArray_1_Camera_Camera_0;

		// Token: 0x040005A1 RID: 1441
		private static readonly IntPtr NativeMethodInfoPtr_URLEscapePathByPercentEncoding_Private_Static_String_String_0;

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeMethodInfoPtr_ShowInExplorer_Public_Static_Boolean_String_0;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeMethodInfoPtr_OpenInDefaultApp_Public_Static_Boolean_String_0;

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeMethodInfoPtr_GetFileSize_Public_Static_Int64_String_0;

		// Token: 0x040005A5 RID: 1445
		private static readonly IntPtr NativeMethodInfoPtr_GetDiskFreeSpaceEx_Private_Static_Boolean_String_byref_UInt64_byref_UInt64_byref_UInt64_0;

		// Token: 0x040005A6 RID: 1446
		private static readonly IntPtr NativeMethodInfoPtr_DriveFreeBytes_Public_Static_Boolean_String_byref_UInt64_0;

		// Token: 0x040005A7 RID: 1447
		private static readonly IntPtr NativeMethodInfoPtr_GetImageFileExtension_Public_Static_String_ImageSequenceFormat_0;

		// Token: 0x040005A8 RID: 1448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.Utils/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique : global::Il2CppSystem.Object
		{
			// Token: 0x060006EF RID: 1775 RVA: 0x00021214 File Offset: 0x0001F414
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F0 RID: 1776 RVA: 0x00021260 File Offset: 0x0001F460
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1054914, XrefRangeEnd = 1054957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _FindContributingCameras_b__9_0(Camera a, Camera b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__FindContributingCameras_b__9_0_Internal_Int32_Camera_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x000212E0 File Offset: 0x0001F4E0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique()
			{
				Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Utils>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr);
				Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9");
				Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, "<>9__9_0");
				Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100664058);
				Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeMethodInfoPtr__FindContributingCameras_b__9_0_Internal_Int32_Camera_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>.NativeClassPtr, 100664059);
			}

			// Token: 0x060006F2 RID: 1778 RVA: 0x0000714F File Offset: 0x0000534F
			public ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000266 RID: 614
			// (get) Token: 0x060006F3 RID: 1779 RVA: 0x0002135C File Offset: 0x0001F55C
			// (set) Token: 0x060006F4 RID: 1780 RVA: 0x00021387 File Offset: 0x0001F587
			public unsafe static Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000267 RID: 615
			// (get) Token: 0x060006F5 RID: 1781 RVA: 0x0002139C File Offset: 0x0001F59C
			// (set) Token: 0x060006F6 RID: 1782 RVA: 0x000213C7 File Offset: 0x0001F5C7
			public unsafe static Comparison<Camera> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Camera>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Utils.ObjectCompilerGeneratedNPrivateSealedObCo1CaUnique.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005A9 RID: 1449
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040005AA RID: 1450
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x040005AB RID: 1451
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040005AC RID: 1452
			private static readonly IntPtr NativeMethodInfoPtr__FindContributingCameras_b__9_0_Internal_Int32_Camera_Camera_0;
		}
	}
}
