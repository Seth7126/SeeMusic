using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000032 RID: 50
	public static class Helper : global::Il2CppSystem.Object
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0001AD34 File Offset: 0x00018F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058334, XrefRangeEnd = 1058339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPath(MediaPathType location)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref location;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetPath_Public_Static_String_MediaPathType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001AD84 File Offset: 0x00018F84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058344, RefRangeEnd = 1058345, XrefRangeStart = 1058339, XrefRangeEnd = 1058344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFilePath(string path, MediaPathType location)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref location;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetFilePath_Public_Static_String_String_MediaPathType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001ADEC File Offset: 0x00018FEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058345, XrefRangeEnd = 1058413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetFriendlyResolutionName(int width, int height, float fps)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fps;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetFriendlyResolutionName_Public_Static_String_Int32_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001AE60 File Offset: 0x00019060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058413, XrefRangeEnd = 1058422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetErrorMessage(ErrorCode code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_ErrorCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001AEB0 File Offset: 0x000190B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058422, XrefRangeEnd = 1058427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPlatformName(Platform platform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetPlatformName_Public_Static_String_Platform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001AF00 File Offset: 0x00019100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058427, XrefRangeEnd = 1058487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetPlatformNames()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetPlatformNames_Public_Static_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001AF48 File Offset: 0x00019148
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1058502, RefRangeEnd = 1058510, XrefRangeStart = 1058487, XrefRangeEnd = 1058502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogInfo(string message, global::UnityEngine.Object context = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(message);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(context);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_LogInfo_Public_Static_Void_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001AFAC File Offset: 0x000191AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058511, RefRangeEnd = 1058514, XrefRangeStart = 1058510, XrefRangeEnd = 1058511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUnityAudioSampleRate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetUnityAudioSampleRate_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001AFF0 File Offset: 0x000191F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058514, XrefRangeEnd = 1058515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetUnityAudioSpeakerCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetUnityAudioSpeakerCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001B034 File Offset: 0x00019234
		[CallerCount(0)]
		public unsafe static TimeRange GetTimelineRange(double duration, TimeRanges seekable)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref duration;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(seekable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetTimelineRange_Public_Static_TimeRange_Double_TimeRanges_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001B0A0 File Offset: 0x000192A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058515, XrefRangeEnd = 1058576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTimeString(double timeSeconds, bool showMilliseconds = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref timeSeconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref showMilliseconds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetTimeString_Public_Static_String_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001B104 File Offset: 0x00019304
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058576, RefRangeEnd = 1058579, XrefRangeStart = 1058576, XrefRangeEnd = 1058576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Orientation GetOrientation(Il2CppStructArray<float> t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetOrientation_Public_Static_Orientation_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001B15C File Offset: 0x0001935C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058579, XrefRangeEnd = 1058584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 GetMatrixForOrientation(Orientation ori)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ori;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetMatrixForOrientation_Public_Static_Matrix4x4_Orientation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001B1B0 File Offset: 0x000193B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058584, XrefRangeEnd = 1058585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Matrix4x4 Matrix4x4FromAffineTransform(Il2CppStructArray<float> affineXfrm)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(affineXfrm);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_Matrix4x4FromAffineTransform_Public_Static_Matrix4x4_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001B208 File Offset: 0x00019408
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1058590, RefRangeEnd = 1058594, XrefRangeStart = 1058585, XrefRangeEnd = 1058590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ConvertTimeSecondsToFrame(double seconds, float frameRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_ConvertTimeSecondsToFrame_Public_Static_Int32_Double_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001B270 File Offset: 0x00019470
		[CallerCount(0)]
		public unsafe static double ConvertFrameToTimeSeconds(int frame, float frameRate)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frame;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_ConvertFrameToTimeSeconds_Public_Static_Double_Int32_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001B2D8 File Offset: 0x000194D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058594, XrefRangeEnd = 1058606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double FindNextKeyFrameTimeSeconds(double seconds, float frameRate, int keyFrameInterval)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seconds;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyFrameInterval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_FindNextKeyFrameTimeSeconds_Public_Static_Double_Double_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001B354 File Offset: 0x00019554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058615, RefRangeEnd = 1058616, XrefRangeStart = 1058606, XrefRangeEnd = 1058615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ConvertSecondsSince1970ToDateTime(double secondsSince1970)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref secondsSince1970;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_ConvertSecondsSince1970ToDateTime_Public_Static_DateTime_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001B3A8 File Offset: 0x000195A8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1058621, RefRangeEnd = 1058625, XrefRangeStart = 1058616, XrefRangeEnd = 1058621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetShortPathName(string pathName, StringBuilder shortName, int cbShortName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(pathName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(shortName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref cbShortName;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetShortPathName_Private_Static_Int32_String_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001B42C File Offset: 0x0001962C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058654, RefRangeEnd = 1058655, XrefRangeStart = 1058625, XrefRangeEnd = 1058654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ConvertLongPathToShortDOS83Path(string path)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_ConvertLongPathToShortDOS83Path_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001B480 File Offset: 0x00019680
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058686, RefRangeEnd = 1058688, XrefRangeStart = 1058655, XrefRangeEnd = 1058686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D GetReadableTexture(Texture inputTexture, bool requiresVerticalFlip, Orientation ori, Texture2D targetTexture = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputTexture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requiresVerticalFlip;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ori;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_Texture_Boolean_Orientation_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001B51C File Offset: 0x0001971C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058688, XrefRangeEnd = 1058705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Texture2D GetReadableTexture(RenderTexture inputTexture, Texture2D targetTexture = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inputTexture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_RenderTexture_Texture2D_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr3) : null;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001B594 File Offset: 0x00019794
		// Note: this type is marked as 'beforefieldinit'.
		static Helper()
		{
			Il2CppClassPointerStore<Helper>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "Helper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Helper>.NativeClassPtr);
			Helper.NativeFieldInfoPtr_AVProVideoVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "AVProVideoVersion");
			Helper.NativeFieldInfoPtr_UnityBaseTextureName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "UnityBaseTextureName");
			Helper.NativeFieldInfoPtr_UnityBaseTextureName_URP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "UnityBaseTextureName_URP");
			Helper.NativeFieldInfoPtr_UnityBaseTextureName_HDRP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "UnityBaseTextureName_HDRP");
			Helper.NativeFieldInfoPtr_SecondsToHNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "SecondsToHNS");
			Helper.NativeFieldInfoPtr_MilliSecondsToHNS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "MilliSecondsToHNS");
			Helper.NativeFieldInfoPtr_PortraitMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "PortraitMatrix");
			Helper.NativeFieldInfoPtr_PortraitFlippedMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "PortraitFlippedMatrix");
			Helper.NativeFieldInfoPtr_LandscapeFlippedMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper>.NativeClassPtr, "LandscapeFlippedMatrix");
			Helper.NativeMethodInfoPtr_GetPath_Public_Static_String_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663926);
			Helper.NativeMethodInfoPtr_GetFilePath_Public_Static_String_String_MediaPathType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663927);
			Helper.NativeMethodInfoPtr_GetFriendlyResolutionName_Public_Static_String_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663928);
			Helper.NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663929);
			Helper.NativeMethodInfoPtr_GetPlatformName_Public_Static_String_Platform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663930);
			Helper.NativeMethodInfoPtr_GetPlatformNames_Public_Static_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663931);
			Helper.NativeMethodInfoPtr_LogInfo_Public_Static_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663932);
			Helper.NativeMethodInfoPtr_GetUnityAudioSampleRate_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663933);
			Helper.NativeMethodInfoPtr_GetUnityAudioSpeakerCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663934);
			Helper.NativeMethodInfoPtr_GetTimelineRange_Public_Static_TimeRange_Double_TimeRanges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663935);
			Helper.NativeMethodInfoPtr_GetTimeString_Public_Static_String_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663936);
			Helper.NativeMethodInfoPtr_GetOrientation_Public_Static_Orientation_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663937);
			Helper.NativeMethodInfoPtr_GetMatrixForOrientation_Public_Static_Matrix4x4_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663938);
			Helper.NativeMethodInfoPtr_Matrix4x4FromAffineTransform_Public_Static_Matrix4x4_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663939);
			Helper.NativeMethodInfoPtr_ConvertTimeSecondsToFrame_Public_Static_Int32_Double_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663940);
			Helper.NativeMethodInfoPtr_ConvertFrameToTimeSeconds_Public_Static_Double_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663941);
			Helper.NativeMethodInfoPtr_FindNextKeyFrameTimeSeconds_Public_Static_Double_Double_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663942);
			Helper.NativeMethodInfoPtr_ConvertSecondsSince1970ToDateTime_Public_Static_DateTime_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663943);
			Helper.NativeMethodInfoPtr_GetShortPathName_Private_Static_Int32_String_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663944);
			Helper.NativeMethodInfoPtr_ConvertLongPathToShortDOS83Path_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663945);
			Helper.NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_Texture_Boolean_Orientation_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663946);
			Helper.NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_RenderTexture_Texture2D_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100663947);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public Helper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0001B830 File Offset: 0x00019A30
		// (set) Token: 0x06000544 RID: 1348 RVA: 0x0001B850 File Offset: 0x00019A50
		public unsafe static string AVProVideoVersion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_AVProVideoVersion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_AVProVideoVersion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0001B868 File Offset: 0x00019A68
		// (set) Token: 0x06000546 RID: 1350 RVA: 0x0001B888 File Offset: 0x00019A88
		public unsafe static string UnityBaseTextureName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001B8A0 File Offset: 0x00019AA0
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001B8C0 File Offset: 0x00019AC0
		public unsafe static string UnityBaseTextureName_URP
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName_URP, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName_URP, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0001B8D8 File Offset: 0x00019AD8
		// (set) Token: 0x0600054A RID: 1354 RVA: 0x0001B8F8 File Offset: 0x00019AF8
		public unsafe static string UnityBaseTextureName_HDRP
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName_HDRP, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_UnityBaseTextureName_HDRP, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0001B910 File Offset: 0x00019B10
		// (set) Token: 0x0600054C RID: 1356 RVA: 0x0001B92E File Offset: 0x00019B2E
		public unsafe static double SecondsToHNS
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_SecondsToHNS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_SecondsToHNS, (void*)(&value));
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0001B940 File Offset: 0x00019B40
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0001B95E File Offset: 0x00019B5E
		public unsafe static double MilliSecondsToHNS
		{
			get
			{
				double num;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_MilliSecondsToHNS, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_MilliSecondsToHNS, (void*)(&value));
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0001B970 File Offset: 0x00019B70
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0001B98E File Offset: 0x00019B8E
		public unsafe static Matrix4x4 PortraitMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_PortraitMatrix, (void*)(&matrix4x));
				return matrix4x;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_PortraitMatrix, (void*)(&value));
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x0001B9BE File Offset: 0x00019BBE
		public unsafe static Matrix4x4 PortraitFlippedMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_PortraitFlippedMatrix, (void*)(&matrix4x));
				return matrix4x;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_PortraitFlippedMatrix, (void*)(&value));
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x0001B9D0 File Offset: 0x00019BD0
		// (set) Token: 0x06000554 RID: 1364 RVA: 0x0001B9EE File Offset: 0x00019BEE
		public unsafe static Matrix4x4 LandscapeFlippedMatrix
		{
			get
			{
				Matrix4x4 matrix4x;
				IL2CPP.il2cpp_field_static_get_value(Helper.NativeFieldInfoPtr_LandscapeFlippedMatrix, (void*)(&matrix4x));
				return matrix4x;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Helper.NativeFieldInfoPtr_LandscapeFlippedMatrix, (void*)(&value));
			}
		}

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeFieldInfoPtr_AVProVideoVersion;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeFieldInfoPtr_UnityBaseTextureName;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeFieldInfoPtr_UnityBaseTextureName_URP;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeFieldInfoPtr_UnityBaseTextureName_HDRP;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeFieldInfoPtr_SecondsToHNS;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeFieldInfoPtr_MilliSecondsToHNS;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeFieldInfoPtr_PortraitMatrix;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeFieldInfoPtr_PortraitFlippedMatrix;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeFieldInfoPtr_LandscapeFlippedMatrix;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_GetPath_Public_Static_String_MediaPathType_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_GetFilePath_Public_Static_String_String_MediaPathType_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_GetFriendlyResolutionName_Public_Static_String_Int32_Int32_Single_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_GetErrorMessage_Public_Static_String_ErrorCode_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformName_Public_Static_String_Platform_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr_GetPlatformNames_Public_Static_Il2CppStringArray_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr_LogInfo_Public_Static_Void_String_Object_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityAudioSampleRate_Public_Static_Int32_0;

		// Token: 0x0400044C RID: 1100
		private static readonly IntPtr NativeMethodInfoPtr_GetUnityAudioSpeakerCount_Public_Static_Int32_0;

		// Token: 0x0400044D RID: 1101
		private static readonly IntPtr NativeMethodInfoPtr_GetTimelineRange_Public_Static_TimeRange_Double_TimeRanges_0;

		// Token: 0x0400044E RID: 1102
		private static readonly IntPtr NativeMethodInfoPtr_GetTimeString_Public_Static_String_Double_Boolean_0;

		// Token: 0x0400044F RID: 1103
		private static readonly IntPtr NativeMethodInfoPtr_GetOrientation_Public_Static_Orientation_Il2CppStructArray_1_Single_0;

		// Token: 0x04000450 RID: 1104
		private static readonly IntPtr NativeMethodInfoPtr_GetMatrixForOrientation_Public_Static_Matrix4x4_Orientation_0;

		// Token: 0x04000451 RID: 1105
		private static readonly IntPtr NativeMethodInfoPtr_Matrix4x4FromAffineTransform_Public_Static_Matrix4x4_Il2CppStructArray_1_Single_0;

		// Token: 0x04000452 RID: 1106
		private static readonly IntPtr NativeMethodInfoPtr_ConvertTimeSecondsToFrame_Public_Static_Int32_Double_Single_0;

		// Token: 0x04000453 RID: 1107
		private static readonly IntPtr NativeMethodInfoPtr_ConvertFrameToTimeSeconds_Public_Static_Double_Int32_Single_0;

		// Token: 0x04000454 RID: 1108
		private static readonly IntPtr NativeMethodInfoPtr_FindNextKeyFrameTimeSeconds_Public_Static_Double_Double_Single_Int32_0;

		// Token: 0x04000455 RID: 1109
		private static readonly IntPtr NativeMethodInfoPtr_ConvertSecondsSince1970ToDateTime_Public_Static_DateTime_Double_0;

		// Token: 0x04000456 RID: 1110
		private static readonly IntPtr NativeMethodInfoPtr_GetShortPathName_Private_Static_Int32_String_StringBuilder_Int32_0;

		// Token: 0x04000457 RID: 1111
		private static readonly IntPtr NativeMethodInfoPtr_ConvertLongPathToShortDOS83Path_Internal_Static_String_String_0;

		// Token: 0x04000458 RID: 1112
		private static readonly IntPtr NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_Texture_Boolean_Orientation_Texture2D_0;

		// Token: 0x04000459 RID: 1113
		private static readonly IntPtr NativeMethodInfoPtr_GetReadableTexture_Public_Static_Texture2D_RenderTexture_Texture2D_0;

		// Token: 0x02000033 RID: 51
		public sealed class ExpectedPluginVersion : global::Il2CppSystem.Object
		{
			// Token: 0x06000555 RID: 1365 RVA: 0x0001BA00 File Offset: 0x00019C00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ExpectedPluginVersion()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.ExpectedPluginVersion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x0001BA4C File Offset: 0x00019C4C
			// Note: this type is marked as 'beforefieldinit'.
			static ExpectedPluginVersion()
			{
				Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Helper>.NativeClassPtr, "ExpectedPluginVersion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr);
				Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Windows = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr, "Windows");
				Helper.ExpectedPluginVersion.NativeFieldInfoPtr_WinRT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr, "WinRT");
				Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Android = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr, "Android");
				Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Apple = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr, "Apple");
				Helper.ExpectedPluginVersion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper.ExpectedPluginVersion>.NativeClassPtr, 100663949);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public ExpectedPluginVersion(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001BADC File Offset: 0x00019CDC
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x0001BAFC File Offset: 0x00019CFC
			public unsafe static string Windows
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Windows, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Windows, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001C7 RID: 455
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001BB14 File Offset: 0x00019D14
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001BB34 File Offset: 0x00019D34
			public unsafe static string WinRT
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_WinRT, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_WinRT, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001C8 RID: 456
			// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001BB4C File Offset: 0x00019D4C
			// (set) Token: 0x0600055D RID: 1373 RVA: 0x0001BB6C File Offset: 0x00019D6C
			public unsafe static string Android
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Android, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Android, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001C9 RID: 457
			// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001BB84 File Offset: 0x00019D84
			// (set) Token: 0x0600055F RID: 1375 RVA: 0x0001BBA4 File Offset: 0x00019DA4
			public unsafe static string Apple
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Apple, (void*)(&intPtr));
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Helper.ExpectedPluginVersion.NativeFieldInfoPtr_Apple, IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400045A RID: 1114
			private static readonly IntPtr NativeFieldInfoPtr_Windows;

			// Token: 0x0400045B RID: 1115
			private static readonly IntPtr NativeFieldInfoPtr_WinRT;

			// Token: 0x0400045C RID: 1116
			private static readonly IntPtr NativeFieldInfoPtr_Android;

			// Token: 0x0400045D RID: 1117
			private static readonly IntPtr NativeFieldInfoPtr_Apple;

			// Token: 0x0400045E RID: 1118
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
