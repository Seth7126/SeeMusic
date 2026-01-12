using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000039 RID: 57
	public class IMediaInfo : Il2CppObjectBase
	{
		// Token: 0x060005B2 RID: 1458 RVA: 0x0001DEF8 File Offset: 0x0001C0F8
		[CallerCount(0)]
		public unsafe virtual double GetDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001DF54 File Offset: 0x0001C154
		[CallerCount(0)]
		public unsafe virtual int GetDurationFrames(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetDurationFrames_Public_Abstract_Virtual_New_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001DFC4 File Offset: 0x0001C1C4
		[CallerCount(0)]
		public unsafe virtual int GetMaxFrameNumber(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetMaxFrameNumber_Public_Abstract_Virtual_New_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001E034 File Offset: 0x0001C234
		[CallerCount(0)]
		public unsafe virtual int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001E090 File Offset: 0x0001C290
		[CallerCount(0)]
		public unsafe virtual int GetVideoHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001E0EC File Offset: 0x0001C2EC
		[CallerCount(0)]
		public unsafe virtual float GetVideoFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001E148 File Offset: 0x0001C348
		[CallerCount(0)]
		public unsafe virtual float GetVideoDisplayRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001E1A4 File Offset: 0x0001C3A4
		[CallerCount(0)]
		public unsafe virtual bool HasVideo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001E200 File Offset: 0x0001C400
		[CallerCount(0)]
		public unsafe virtual bool HasAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001E25C File Offset: 0x0001C45C
		[CallerCount(0)]
		public unsafe virtual string GetPlayerDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetPlayerDescription_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001E2B4 File Offset: 0x0001C4B4
		[CallerCount(0)]
		public unsafe virtual bool PlayerSupportsLinearColorSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001E310 File Offset: 0x0001C510
		[CallerCount(0)]
		public unsafe virtual bool IsPlaybackStalled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_IsPlaybackStalled_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001E36C File Offset: 0x0001C56C
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<float> GetTextureTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetTextureTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		[CallerCount(0)]
		public unsafe virtual long GetEstimatedTotalBandwidthUsed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Abstract_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001E42C File Offset: 0x0001C62C
		[CallerCount(0)]
		public unsafe virtual bool IsExternalPlaybackSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001E488 File Offset: 0x0001C688
		[CallerCount(0)]
		public unsafe virtual bool GetDecoderPerformance(ref int activeDecodeThreadCount, ref int decodedFrameCount, ref int droppedFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &activeDecodeThreadCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &decodedFrameCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &droppedFrameCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetDecoderPerformance_Public_Abstract_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001E520 File Offset: 0x0001C720
		[CallerCount(0)]
		public unsafe virtual PlaybackQualityStats GetPlaybackQualityStats()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaInfo.NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Abstract_Virtual_New_PlaybackQualityStats_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlaybackQualityStats>(intPtr3) : null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001E584 File Offset: 0x0001C784
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaInfo()
		{
			Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IMediaInfo");
			IMediaInfo.NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664024);
			IMediaInfo.NativeMethodInfoPtr_GetDurationFrames_Public_Abstract_Virtual_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664025);
			IMediaInfo.NativeMethodInfoPtr_GetMaxFrameNumber_Public_Abstract_Virtual_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664026);
			IMediaInfo.NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664027);
			IMediaInfo.NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664028);
			IMediaInfo.NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664029);
			IMediaInfo.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664030);
			IMediaInfo.NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664031);
			IMediaInfo.NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664032);
			IMediaInfo.NativeMethodInfoPtr_GetPlayerDescription_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664033);
			IMediaInfo.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664034);
			IMediaInfo.NativeMethodInfoPtr_IsPlaybackStalled_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664035);
			IMediaInfo.NativeMethodInfoPtr_GetTextureTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664036);
			IMediaInfo.NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Abstract_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664037);
			IMediaInfo.NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664038);
			IMediaInfo.NativeMethodInfoPtr_GetDecoderPerformance_Public_Abstract_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664039);
			IMediaInfo.NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Abstract_Virtual_New_PlaybackQualityStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaInfo>.NativeClassPtr, 100664040);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IMediaInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040004B2 RID: 1202
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0;

		// Token: 0x040004B3 RID: 1203
		private static readonly IntPtr NativeMethodInfoPtr_GetDurationFrames_Public_Abstract_Virtual_New_Int32_Single_0;

		// Token: 0x040004B4 RID: 1204
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxFrameNumber_Public_Abstract_Virtual_New_Int32_Single_0;

		// Token: 0x040004B5 RID: 1205
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004B6 RID: 1206
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004B7 RID: 1207
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040004B8 RID: 1208
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoDisplayRate_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040004B9 RID: 1209
		private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004BA RID: 1210
		private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004BB RID: 1211
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayerDescription_Public_Abstract_Virtual_New_String_0;

		// Token: 0x040004BC RID: 1212
		private static readonly IntPtr NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004BD RID: 1213
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaybackStalled_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004BE RID: 1214
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTransform_Public_Abstract_Virtual_New_Il2CppStructArray_1_Single_0;

		// Token: 0x040004BF RID: 1215
		private static readonly IntPtr NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Abstract_Virtual_New_Int64_0;

		// Token: 0x040004C0 RID: 1216
		private static readonly IntPtr NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004C1 RID: 1217
		private static readonly IntPtr NativeMethodInfoPtr_GetDecoderPerformance_Public_Abstract_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040004C2 RID: 1218
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Abstract_Virtual_New_PlaybackQualityStats_0;
	}
}
