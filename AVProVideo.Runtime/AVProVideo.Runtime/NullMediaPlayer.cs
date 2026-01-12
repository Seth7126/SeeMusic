using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000064 RID: 100
	public sealed class NullMediaPlayer : BaseMediaPlayer
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x000214B0 File Offset: 0x0001F6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058934, XrefRangeEnd = 1058936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x000214FC File Offset: 0x0001F6FC
		[CallerCount(0)]
		public unsafe override string GetExpectedVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00021548 File Offset: 0x0001F748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058936, XrefRangeEnd = 1058956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OpenMedia(string path, long offset, string httpHeader, MediaHints mediaHints, int forceFileFormat = 0, bool startWithHighestBitrate = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(httpHeader);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaHints;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceFileFormat;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWithHighestBitrate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00021614 File Offset: 0x0001F814
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058956, XrefRangeEnd = 1058959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00021658 File Offset: 0x0001F858
		[CallerCount(0)]
		public unsafe override void SetLooping(bool bLooping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bLooping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000216AC File Offset: 0x0001F8AC
		[CallerCount(0)]
		public unsafe override bool IsLooping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x000216FC File Offset: 0x0001F8FC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasMetaData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0002174C File Offset: 0x0001F94C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0002179C File Offset: 0x0001F99C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x000217EC File Offset: 0x0001F9EC
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasVideo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0002183C File Offset: 0x0001FA3C
		[CallerCount(0)]
		public unsafe override void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00021880 File Offset: 0x0001FA80
		[CallerCount(0)]
		public unsafe override void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x000218C4 File Offset: 0x0001FAC4
		[CallerCount(0)]
		public unsafe override void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00021908 File Offset: 0x0001FB08
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSeeking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00021958 File Offset: 0x0001FB58
		[CallerCount(0)]
		public unsafe override bool IsPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000219A8 File Offset: 0x0001FBA8
		[CallerCount(0)]
		public unsafe override bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x000219F8 File Offset: 0x0001FBF8
		[CallerCount(0)]
		public unsafe override bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00021A48 File Offset: 0x0001FC48
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsBuffering()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00021A98 File Offset: 0x0001FC98
		[CallerCount(0)]
		public unsafe override double GetDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00021AE8 File Offset: 0x0001FCE8
		[CallerCount(0)]
		public unsafe override int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00021B38 File Offset: 0x0001FD38
		[CallerCount(0)]
		public unsafe override int GetVideoHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00021B88 File Offset: 0x0001FD88
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 737621, RefRangeEnd = 737624, XrefRangeStart = 737621, XrefRangeEnd = 737624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetVideoDisplayRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00021BD8 File Offset: 0x0001FDD8
		[CallerCount(0)]
		public unsafe override Texture GetTexture(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00021C40 File Offset: 0x0001FE40
		[CallerCount(0)]
		public unsafe override int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00021C90 File Offset: 0x0001FE90
		[CallerCount(0)]
		public unsafe override StereoPacking InternalGetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00021CE0 File Offset: 0x0001FEE0
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x00021D30 File Offset: 0x0001FF30
		[CallerCount(0)]
		public unsafe override void Seek(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x00021D84 File Offset: 0x0001FF84
		[CallerCount(0)]
		public unsafe override void SeekFast(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00021DD8 File Offset: 0x0001FFD8
		[CallerCount(0)]
		public unsafe override double GetCurrentTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00021E28 File Offset: 0x00020028
		[CallerCount(0)]
		public unsafe override void SetPlaybackRate(float rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00021E7C File Offset: 0x0002007C
		[CallerCount(0)]
		public unsafe override float GetPlaybackRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00021ECC File Offset: 0x000200CC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MuteAudio(bool bMuted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bMuted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x00021F20 File Offset: 0x00020120
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x00021F70 File Offset: 0x00020170
		[CallerCount(0)]
		public unsafe override void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00021FC4 File Offset: 0x000201C4
		[CallerCount(0)]
		public unsafe override float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x00022014 File Offset: 0x00020214
		[CallerCount(0)]
		public unsafe override float GetVideoFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x00022064 File Offset: 0x00020264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058959, XrefRangeEnd = 1058967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x000220A8 File Offset: 0x000202A8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x000220EC File Offset: 0x000202EC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00022130 File Offset: 0x00020330
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalSetActiveTrack(TrackType trackType, int trackUid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackUid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000221A8 File Offset: 0x000203A8
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTracks(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0002220C File Offset: 0x0002040C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int InternalGetTrackCount(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00022270 File Offset: 0x00020470
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override TrackBase InternalGetTrackInfo(TrackType trackType, int index, ref bool isActiveTrack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isActiveTrack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackBase>(intPtr3) : null;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00022300 File Offset: 0x00020500
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00022350 File Offset: 0x00020550
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string InternalGetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0002239C File Offset: 0x0002059C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058968, RefRangeEnd = 1058969, XrefRangeStart = 1058967, XrefRangeEnd = 1058968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NullMediaPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NullMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x000223E8 File Offset: 0x000205E8
		// Note: this type is marked as 'beforefieldinit'.
		static NullMediaPlayer()
		{
			Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "NullMediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr);
			NullMediaPlayer.NativeFieldInfoPtr__isPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_isPlaying");
			NullMediaPlayer.NativeFieldInfoPtr__isPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_isPaused");
			NullMediaPlayer.NativeFieldInfoPtr__currentTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_currentTime");
			NullMediaPlayer.NativeFieldInfoPtr__volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_volume");
			NullMediaPlayer.NativeFieldInfoPtr__playbackRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_playbackRate");
			NullMediaPlayer.NativeFieldInfoPtr__bLoop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_bLoop");
			NullMediaPlayer.NativeFieldInfoPtr__Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_Width");
			NullMediaPlayer.NativeFieldInfoPtr__height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_height");
			NullMediaPlayer.NativeFieldInfoPtr__texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_texture");
			NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_texture_AVPro");
			NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_texture_AVPro1");
			NullMediaPlayer.NativeFieldInfoPtr__fakeFlipTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_fakeFlipTime");
			NullMediaPlayer.NativeFieldInfoPtr__frameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "_frameCount");
			NullMediaPlayer.NativeFieldInfoPtr_FrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, "FrameRate");
			NullMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664114);
			NullMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664115);
			NullMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664116);
			NullMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664117);
			NullMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664118);
			NullMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664119);
			NullMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664120);
			NullMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664121);
			NullMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664122);
			NullMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664123);
			NullMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664124);
			NullMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664125);
			NullMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664126);
			NullMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664127);
			NullMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664128);
			NullMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664129);
			NullMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664130);
			NullMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664131);
			NullMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664132);
			NullMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664133);
			NullMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664134);
			NullMediaPlayer.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664135);
			NullMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664136);
			NullMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664137);
			NullMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664138);
			NullMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664139);
			NullMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664140);
			NullMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664141);
			NullMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664142);
			NullMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664143);
			NullMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664144);
			NullMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664145);
			NullMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664146);
			NullMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664147);
			NullMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664148);
			NullMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664149);
			NullMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664150);
			NullMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664151);
			NullMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664152);
			NullMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664153);
			NullMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664154);
			NullMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664155);
			NullMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664156);
			NullMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664157);
			NullMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664158);
			NullMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NullMediaPlayer>.NativeClassPtr, 100664159);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x000228C8 File Offset: 0x00020AC8
		public NullMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000695 RID: 1685 RVA: 0x000228D4 File Offset: 0x00020AD4
		// (set) Token: 0x06000696 RID: 1686 RVA: 0x000228FC File Offset: 0x00020AFC
		public unsafe bool _isPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__isPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__isPlaying)) = value;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000697 RID: 1687 RVA: 0x00022920 File Offset: 0x00020B20
		// (set) Token: 0x06000698 RID: 1688 RVA: 0x00022948 File Offset: 0x00020B48
		public unsafe bool _isPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__isPaused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__isPaused)) = value;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000699 RID: 1689 RVA: 0x0002296C File Offset: 0x00020B6C
		// (set) Token: 0x0600069A RID: 1690 RVA: 0x00022994 File Offset: 0x00020B94
		public unsafe double _currentTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__currentTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__currentTime)) = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x0600069B RID: 1691 RVA: 0x000229B8 File Offset: 0x00020BB8
		// (set) Token: 0x0600069C RID: 1692 RVA: 0x000229E0 File Offset: 0x00020BE0
		public unsafe float _volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__volume)) = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x00022A04 File Offset: 0x00020C04
		// (set) Token: 0x0600069E RID: 1694 RVA: 0x00022A2C File Offset: 0x00020C2C
		public unsafe float _playbackRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__playbackRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__playbackRate)) = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x00022A50 File Offset: 0x00020C50
		// (set) Token: 0x060006A0 RID: 1696 RVA: 0x00022A78 File Offset: 0x00020C78
		public unsafe bool _bLoop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__bLoop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__bLoop)) = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x00022A9C File Offset: 0x00020C9C
		// (set) Token: 0x060006A2 RID: 1698 RVA: 0x00022AC4 File Offset: 0x00020CC4
		public unsafe int _Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__Width)) = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x00022AE8 File Offset: 0x00020CE8
		// (set) Token: 0x060006A4 RID: 1700 RVA: 0x00022B10 File Offset: 0x00020D10
		public unsafe int _height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__height)) = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x00022B34 File Offset: 0x00020D34
		// (set) Token: 0x060006A6 RID: 1702 RVA: 0x00022B68 File Offset: 0x00020D68
		public unsafe Texture2D _texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00022B90 File Offset: 0x00020D90
		// (set) Token: 0x060006A8 RID: 1704 RVA: 0x00022BC4 File Offset: 0x00020DC4
		public unsafe Texture2D _texture_AVPro
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x00022BEC File Offset: 0x00020DEC
		// (set) Token: 0x060006AA RID: 1706 RVA: 0x00022C20 File Offset: 0x00020E20
		public unsafe Texture2D _texture_AVPro1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__texture_AVPro1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x00022C48 File Offset: 0x00020E48
		// (set) Token: 0x060006AC RID: 1708 RVA: 0x00022C70 File Offset: 0x00020E70
		public unsafe float _fakeFlipTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__fakeFlipTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__fakeFlipTime)) = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060006AD RID: 1709 RVA: 0x00022C94 File Offset: 0x00020E94
		// (set) Token: 0x060006AE RID: 1710 RVA: 0x00022CBC File Offset: 0x00020EBC
		public unsafe int _frameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__frameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NullMediaPlayer.NativeFieldInfoPtr__frameCount)) = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060006AF RID: 1711 RVA: 0x00022CE0 File Offset: 0x00020EE0
		// (set) Token: 0x060006B0 RID: 1712 RVA: 0x00022CFE File Offset: 0x00020EFE
		public unsafe static float FrameRate
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(NullMediaPlayer.NativeFieldInfoPtr_FrameRate, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NullMediaPlayer.NativeFieldInfoPtr_FrameRate, (void*)(&value));
			}
		}

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeFieldInfoPtr__isPlaying;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr__isPaused;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr__currentTime;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr__volume;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeFieldInfoPtr__playbackRate;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeFieldInfoPtr__bLoop;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeFieldInfoPtr__Width;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeFieldInfoPtr__height;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeFieldInfoPtr__texture;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeFieldInfoPtr__texture_AVPro;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeFieldInfoPtr__texture_AVPro1;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeFieldInfoPtr__fakeFlipTime;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeFieldInfoPtr__frameCount;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeFieldInfoPtr_FrameRate;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0;

		// Token: 0x0400061C RID: 1564
		private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0;

		// Token: 0x0400061D RID: 1565
		private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0;

		// Token: 0x0400061E RID: 1566
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Void_0;

		// Token: 0x0400061F RID: 1567
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Void_0;

		// Token: 0x04000620 RID: 1568
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_0;

		// Token: 0x04000621 RID: 1569
		private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0;

		// Token: 0x04000622 RID: 1570
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0;

		// Token: 0x04000623 RID: 1571
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0;

		// Token: 0x04000624 RID: 1572
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0;

		// Token: 0x04000625 RID: 1573
		private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0;

		// Token: 0x04000626 RID: 1574
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0;

		// Token: 0x04000627 RID: 1575
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0;

		// Token: 0x04000628 RID: 1576
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0;

		// Token: 0x04000629 RID: 1577
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_Single_0;

		// Token: 0x0400062A RID: 1578
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0;

		// Token: 0x0400062B RID: 1579
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0;

		// Token: 0x0400062C RID: 1580
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0;

		// Token: 0x0400062D RID: 1581
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0;

		// Token: 0x0400062E RID: 1582
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0;

		// Token: 0x0400062F RID: 1583
		private static readonly IntPtr NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0;

		// Token: 0x04000630 RID: 1584
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0;

		// Token: 0x04000631 RID: 1585
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0;

		// Token: 0x04000632 RID: 1586
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0;

		// Token: 0x04000633 RID: 1587
		private static readonly IntPtr NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000634 RID: 1588
		private static readonly IntPtr NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0;

		// Token: 0x04000635 RID: 1589
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0;

		// Token: 0x04000636 RID: 1590
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0;

		// Token: 0x04000637 RID: 1591
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0;

		// Token: 0x04000638 RID: 1592
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x04000639 RID: 1593
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Virtual_Void_0;

		// Token: 0x0400063A RID: 1594
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400063B RID: 1595
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0;

		// Token: 0x0400063C RID: 1596
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0;

		// Token: 0x0400063D RID: 1597
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0;

		// Token: 0x0400063E RID: 1598
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0;

		// Token: 0x0400063F RID: 1599
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0;

		// Token: 0x04000640 RID: 1600
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0;

		// Token: 0x04000641 RID: 1601
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
