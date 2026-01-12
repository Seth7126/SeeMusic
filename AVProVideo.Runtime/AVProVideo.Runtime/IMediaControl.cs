using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000038 RID: 56
	public class IMediaControl : Il2CppObjectBase
	{
		// Token: 0x06000574 RID: 1396 RVA: 0x0001C25C File Offset: 0x0001A45C
		[CallerCount(0)]
		public unsafe virtual bool OpenMedia(string path, long offset, string customHttpHeaders, MediaHints mediahints, int forceFileFormat = 0, bool startWithHighestBitrate = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(customHttpHeaders);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediahints;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceFileFormat;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWithHighestBitrate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001C334 File Offset: 0x0001A534
		[CallerCount(0)]
		public unsafe virtual bool OpenMediaFromBuffer(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		[CallerCount(0)]
		public unsafe virtual bool StartOpenMediaFromBuffer(ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001C418 File Offset: 0x0001A618
		[CallerCount(0)]
		public unsafe virtual bool AddChunkToMediaBuffer(Il2CppStructArray<byte> chunk, ulong offset, ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x0001C4B0 File Offset: 0x0001A6B0
		[CallerCount(0)]
		public unsafe virtual bool EndOpenMediaFromBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001C50C File Offset: 0x0001A70C
		[CallerCount(0)]
		public unsafe virtual void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_CloseMedia_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0001C55C File Offset: 0x0001A75C
		[CallerCount(0)]
		public unsafe virtual void SetLooping(bool bLooping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bLooping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x0001C5BC File Offset: 0x0001A7BC
		[CallerCount(0)]
		public unsafe virtual bool IsLooping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001C618 File Offset: 0x0001A818
		[CallerCount(0)]
		public unsafe virtual bool HasMetaData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x0001C674 File Offset: 0x0001A874
		[CallerCount(0)]
		public unsafe virtual bool CanPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x0001C6D0 File Offset: 0x0001A8D0
		[CallerCount(0)]
		public unsafe virtual bool IsPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0001C72C File Offset: 0x0001A92C
		[CallerCount(0)]
		public unsafe virtual bool IsSeeking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001C788 File Offset: 0x0001A988
		[CallerCount(0)]
		public unsafe virtual bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001C7E4 File Offset: 0x0001A9E4
		[CallerCount(0)]
		public unsafe virtual bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x0001C840 File Offset: 0x0001AA40
		[CallerCount(0)]
		public unsafe virtual bool IsBuffering()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x0001C89C File Offset: 0x0001AA9C
		[CallerCount(0)]
		public unsafe virtual void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001C8EC File Offset: 0x0001AAEC
		[CallerCount(0)]
		public unsafe virtual void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x0001C93C File Offset: 0x0001AB3C
		[CallerCount(0)]
		public unsafe virtual void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001C98C File Offset: 0x0001AB8C
		[CallerCount(0)]
		public unsafe virtual void Rewind()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_Rewind_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x0001C9DC File Offset: 0x0001ABDC
		[CallerCount(0)]
		public unsafe virtual void Seek(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x0001CA3C File Offset: 0x0001AC3C
		[CallerCount(0)]
		public unsafe virtual void SeekFast(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		[CallerCount(0)]
		public unsafe virtual void SeekWithTolerance(double time, double timeDeltaBefore, double timeDeltaAfter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeDeltaBefore;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeDeltaAfter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SeekWithTolerance_Public_Abstract_Virtual_New_Void_Double_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0001CB24 File Offset: 0x0001AD24
		[CallerCount(0)]
		public unsafe virtual void SeekToFrame(int frame, float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frame;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideFrameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SeekToFrame_Public_Abstract_Virtual_New_Void_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0001CB98 File Offset: 0x0001AD98
		[CallerCount(0)]
		public unsafe virtual void SeekToFrameRelative(int frameOffset, float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideFrameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SeekToFrameRelative_Public_Abstract_Virtual_New_Void_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x0001CC0C File Offset: 0x0001AE0C
		[CallerCount(0)]
		public unsafe virtual double GetCurrentTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x0001CC68 File Offset: 0x0001AE68
		[CallerCount(0)]
		public unsafe virtual int GetCurrentTimeFrames(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Abstract_Virtual_New_Int32_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001CCD8 File Offset: 0x0001AED8
		[CallerCount(0)]
		public unsafe virtual DateTime GetProgramDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetProgramDateTime_Public_Abstract_Virtual_New_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001CD34 File Offset: 0x0001AF34
		[CallerCount(0)]
		public unsafe virtual float GetPlaybackRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001CD90 File Offset: 0x0001AF90
		[CallerCount(0)]
		public unsafe virtual void SetPlaybackRate(float rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0001CDF0 File Offset: 0x0001AFF0
		[CallerCount(0)]
		public unsafe virtual void MuteAudio(bool bMute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bMute;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001CE50 File Offset: 0x0001B050
		[CallerCount(0)]
		public unsafe virtual bool IsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001CEAC File Offset: 0x0001B0AC
		[CallerCount(0)]
		public unsafe virtual void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001CF0C File Offset: 0x0001B10C
		[CallerCount(0)]
		public unsafe virtual void SetBalance(float balance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref balance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetBalance_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001CF6C File Offset: 0x0001B16C
		[CallerCount(0)]
		public unsafe virtual float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x0001CFC8 File Offset: 0x0001B1C8
		[CallerCount(0)]
		public unsafe virtual float GetBalance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetBalance_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x0001D024 File Offset: 0x0001B224
		[CallerCount(0)]
		public unsafe virtual TimeRanges GetSeekableTimes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetSeekableTimes_Public_Abstract_Virtual_New_TimeRanges_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr3) : null;
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x0001D088 File Offset: 0x0001B288
		[CallerCount(0)]
		public unsafe virtual TimeRanges GetBufferedTimes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetBufferedTimes_Public_Abstract_Virtual_New_TimeRanges_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr3) : null;
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x0001D0EC File Offset: 0x0001B2EC
		[CallerCount(0)]
		public unsafe virtual ErrorCode GetLastError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetLastError_Public_Abstract_Virtual_New_ErrorCode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001D148 File Offset: 0x0001B348
		[CallerCount(0)]
		public unsafe virtual long GetLastExtendedErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Abstract_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x0001D1A4 File Offset: 0x0001B3A4
		[CallerCount(0)]
		public unsafe virtual void SetTextureProperties(FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int anisoLevel = 1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref filterMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wrapMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anisoLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetTextureProperties_Public_Abstract_Virtual_New_Void_FilterMode_TextureWrapMode_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001D22C File Offset: 0x0001B42C
		[CallerCount(0)]
		public unsafe virtual void GetTextureProperties(out FilterMode filterMode, out TextureWrapMode wrapMode, out int anisoLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &filterMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &wrapMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &anisoLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetTextureProperties_Public_Abstract_Virtual_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001D2B4 File Offset: 0x0001B4B4
		[CallerCount(0)]
		public unsafe virtual int GrabAudio(Il2CppStructArray<float> buffer, int sampleCount, int channelCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GrabAudio_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001D34C File Offset: 0x0001B54C
		[CallerCount(0)]
		public unsafe virtual int GetAudioBufferedSampleCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001D3A8 File Offset: 0x0001B5A8
		[CallerCount(0)]
		public unsafe virtual int GetAudioChannelCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetAudioChannelCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001D404 File Offset: 0x0001B604
		[CallerCount(0)]
		public unsafe virtual AudioChannelMaskFlags GetAudioChannelMask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_GetAudioChannelMask_Public_Abstract_Virtual_New_AudioChannelMaskFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001D460 File Offset: 0x0001B660
		[CallerCount(0)]
		public unsafe virtual void AudioConfigurationChanged(bool deviceChanged)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_AudioConfigurationChanged_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
		[CallerCount(0)]
		public unsafe virtual void SetAudioChannelMode(Audio360ChannelMode channelMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channelMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAudioChannelMode_Public_Abstract_Virtual_New_Void_Audio360ChannelMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001D520 File Offset: 0x0001B720
		[CallerCount(0)]
		public unsafe virtual void SetAudioHeadRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Abstract_Virtual_New_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001D580 File Offset: 0x0001B780
		[CallerCount(0)]
		public unsafe virtual void ResetAudioHeadRotation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001D5D0 File Offset: 0x0001B7D0
		[CallerCount(0)]
		public unsafe virtual void SetAudioFocusEnabled(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001D630 File Offset: 0x0001B830
		[CallerCount(0)]
		public unsafe virtual void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offFocusLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthDegrees;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Abstract_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		[CallerCount(0)]
		public unsafe virtual void SetAudioFocusRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Abstract_Virtual_New_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001D704 File Offset: 0x0001B904
		[CallerCount(0)]
		public unsafe virtual void ResetAudioFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_ResetAudioFocus_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001D754 File Offset: 0x0001B954
		[CallerCount(0)]
		public unsafe virtual bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dummyCamera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref previousFrameCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_WaitForNextFrame_Public_Abstract_Virtual_New_Boolean_Camera_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001D7DC File Offset: 0x0001B9DC
		[CallerCount(0)]
		public unsafe virtual void SetPlayWithoutBuffering(bool playWithoutBuffering)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playWithoutBuffering;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001D83C File Offset: 0x0001BA3C
		[CallerCount(0)]
		public unsafe virtual void SetKeyServerAuthToken(string token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Abstract_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001D8A0 File Offset: 0x0001BAA0
		[CallerCount(0)]
		public unsafe virtual void SetOverrideDecryptionKey(Il2CppStructArray<byte> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001D904 File Offset: 0x0001BB04
		[CallerCount(0)]
		public unsafe virtual bool IsExternalPlaybackActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001D960 File Offset: 0x0001BB60
		[CallerCount(0)]
		public unsafe virtual void SetAllowsExternalPlayback(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001D9C0 File Offset: 0x0001BBC0
		[CallerCount(0)]
		public unsafe virtual void SetExternalPlaybackVideoGravity(ExternalPlaybackVideoGravity gravity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gravity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMediaControl.NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Abstract_Virtual_New_Void_ExternalPlaybackVideoGravity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001DA20 File Offset: 0x0001BC20
		// Note: this type is marked as 'beforefieldinit'.
		static IMediaControl()
		{
			Il2CppClassPointerStore<IMediaControl>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "IMediaControl");
			IMediaControl.NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663964);
			IMediaControl.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663965);
			IMediaControl.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663966);
			IMediaControl.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663967);
			IMediaControl.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663968);
			IMediaControl.NativeMethodInfoPtr_CloseMedia_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663969);
			IMediaControl.NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663970);
			IMediaControl.NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663971);
			IMediaControl.NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663972);
			IMediaControl.NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663973);
			IMediaControl.NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663974);
			IMediaControl.NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663975);
			IMediaControl.NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663976);
			IMediaControl.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663977);
			IMediaControl.NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663978);
			IMediaControl.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663979);
			IMediaControl.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663980);
			IMediaControl.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663981);
			IMediaControl.NativeMethodInfoPtr_Rewind_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663982);
			IMediaControl.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663983);
			IMediaControl.NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663984);
			IMediaControl.NativeMethodInfoPtr_SeekWithTolerance_Public_Abstract_Virtual_New_Void_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663985);
			IMediaControl.NativeMethodInfoPtr_SeekToFrame_Public_Abstract_Virtual_New_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663986);
			IMediaControl.NativeMethodInfoPtr_SeekToFrameRelative_Public_Abstract_Virtual_New_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663987);
			IMediaControl.NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663988);
			IMediaControl.NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Abstract_Virtual_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663989);
			IMediaControl.NativeMethodInfoPtr_GetProgramDateTime_Public_Abstract_Virtual_New_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663990);
			IMediaControl.NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663991);
			IMediaControl.NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663992);
			IMediaControl.NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663993);
			IMediaControl.NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663994);
			IMediaControl.NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663995);
			IMediaControl.NativeMethodInfoPtr_SetBalance_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663996);
			IMediaControl.NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663997);
			IMediaControl.NativeMethodInfoPtr_GetBalance_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663998);
			IMediaControl.NativeMethodInfoPtr_GetSeekableTimes_Public_Abstract_Virtual_New_TimeRanges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100663999);
			IMediaControl.NativeMethodInfoPtr_GetBufferedTimes_Public_Abstract_Virtual_New_TimeRanges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664000);
			IMediaControl.NativeMethodInfoPtr_GetLastError_Public_Abstract_Virtual_New_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664001);
			IMediaControl.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Abstract_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664002);
			IMediaControl.NativeMethodInfoPtr_SetTextureProperties_Public_Abstract_Virtual_New_Void_FilterMode_TextureWrapMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664003);
			IMediaControl.NativeMethodInfoPtr_GetTextureProperties_Public_Abstract_Virtual_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664004);
			IMediaControl.NativeMethodInfoPtr_GrabAudio_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664005);
			IMediaControl.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664006);
			IMediaControl.NativeMethodInfoPtr_GetAudioChannelCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664007);
			IMediaControl.NativeMethodInfoPtr_GetAudioChannelMask_Public_Abstract_Virtual_New_AudioChannelMaskFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664008);
			IMediaControl.NativeMethodInfoPtr_AudioConfigurationChanged_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664009);
			IMediaControl.NativeMethodInfoPtr_SetAudioChannelMode_Public_Abstract_Virtual_New_Void_Audio360ChannelMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664010);
			IMediaControl.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Abstract_Virtual_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664011);
			IMediaControl.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664012);
			IMediaControl.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664013);
			IMediaControl.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Abstract_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664014);
			IMediaControl.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Abstract_Virtual_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664015);
			IMediaControl.NativeMethodInfoPtr_ResetAudioFocus_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664016);
			IMediaControl.NativeMethodInfoPtr_WaitForNextFrame_Public_Abstract_Virtual_New_Boolean_Camera_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664017);
			IMediaControl.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664018);
			IMediaControl.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Abstract_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664019);
			IMediaControl.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664020);
			IMediaControl.NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664021);
			IMediaControl.NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664022);
			IMediaControl.NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Abstract_Virtual_New_Void_ExternalPlaybackVideoGravity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMediaControl>.NativeClassPtr, 100664023);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001BE46 File Offset: 0x0001A046
		public IMediaControl(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000476 RID: 1142
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0;

		// Token: 0x04000477 RID: 1143
		private static readonly IntPtr NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000478 RID: 1144
		private static readonly IntPtr NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_UInt64_0;

		// Token: 0x04000479 RID: 1145
		private static readonly IntPtr NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Abstract_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

		// Token: 0x0400047A RID: 1146
		private static readonly IntPtr NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400047B RID: 1147
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400047C RID: 1148
		private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_Rewind_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_SeekWithTolerance_Public_Abstract_Virtual_New_Void_Double_Double_Double_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_SeekToFrame_Public_Abstract_Virtual_New_Void_Int32_Single_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_SeekToFrameRelative_Public_Abstract_Virtual_New_Void_Int32_Single_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Abstract_Virtual_New_Int32_Single_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramDateTime_Public_Abstract_Virtual_New_DateTime_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_SetBalance_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_GetBalance_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_GetSeekableTimes_Public_Abstract_Virtual_New_TimeRanges_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferedTimes_Public_Abstract_Virtual_New_TimeRanges_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_GetLastError_Public_Abstract_Virtual_New_ErrorCode_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Abstract_Virtual_New_Int64_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureProperties_Public_Abstract_Virtual_New_Void_FilterMode_TextureWrapMode_Int32_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureProperties_Public_Abstract_Virtual_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_GrabAudio_Public_Abstract_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelMask_Public_Abstract_Virtual_New_AudioChannelMaskFlags_0;

		// Token: 0x040004A3 RID: 1187
		private static readonly IntPtr NativeMethodInfoPtr_AudioConfigurationChanged_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x040004A4 RID: 1188
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioChannelMode_Public_Abstract_Virtual_New_Void_Audio360ChannelMode_0;

		// Token: 0x040004A5 RID: 1189
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioHeadRotation_Public_Abstract_Virtual_New_Void_Quaternion_0;

		// Token: 0x040004A6 RID: 1190
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040004A7 RID: 1191
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x040004A8 RID: 1192
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusProperties_Public_Abstract_Virtual_New_Void_Single_Single_0;

		// Token: 0x040004A9 RID: 1193
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusRotation_Public_Abstract_Virtual_New_Void_Quaternion_0;

		// Token: 0x040004AA RID: 1194
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioFocus_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040004AB RID: 1195
		private static readonly IntPtr NativeMethodInfoPtr_WaitForNextFrame_Public_Abstract_Virtual_New_Boolean_Camera_Int32_0;

		// Token: 0x040004AC RID: 1196
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x040004AD RID: 1197
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Abstract_Virtual_New_Void_String_0;

		// Token: 0x040004AE RID: 1198
		private static readonly IntPtr NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Abstract_Virtual_New_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040004AF RID: 1199
		private static readonly IntPtr NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040004B0 RID: 1200
		private static readonly IntPtr NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x040004B1 RID: 1201
		private static readonly IntPtr NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Abstract_Virtual_New_Void_ExternalPlaybackVideoGravity_0;
	}
}
