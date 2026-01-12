using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000065 RID: 101
	public class WindowsMediaPlayer : BaseMediaPlayer
	{
		// Token: 0x060006B1 RID: 1713 RVA: 0x00022D10 File Offset: 0x00020F10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1059225, RefRangeEnd = 1059227, XrefRangeStart = 1059165, XrefRangeEnd = 1059225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InitialisePlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x00022D54 File Offset: 0x00020F54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1059233, RefRangeEnd = 1059234, XrefRangeStart = 1059227, XrefRangeEnd = 1059233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeinitPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B3 RID: 1715 RVA: 0x00022D88 File Offset: 0x00020F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059234, XrefRangeEnd = 1059236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAudioChannelCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B4 RID: 1716 RVA: 0x00022DE4 File Offset: 0x00020FE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059236, XrefRangeEnd = 1059238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AudioChannelMaskFlags GetAudioChannelMask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_AudioChannelMaskFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00022E40 File Offset: 0x00021040
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1059253, RefRangeEnd = 1059255, XrefRangeStart = 1059238, XrefRangeEnd = 1059253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsMediaPlayer(MediaPlayer.OptionsWindows options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006B6 RID: 1718 RVA: 0x00022EA4 File Offset: 0x000210A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059255, XrefRangeEnd = 1059271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsMediaPlayer(MediaPlayer.OptionsWindowsUWP options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00022F08 File Offset: 0x00021108
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1059288, RefRangeEnd = 1059290, XrefRangeStart = 1059271, XrefRangeEnd = 1059288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOptions(Windows.VideoApi videoApi, Windows.AudioOutput audioOutput, bool useHardwareDecoding, bool useTextureMips, bool use10BitTextures, bool hintAlphaChannel, bool useLowLatency, string audioDeviceOutputName, List<string> preferredFilters, bool useCustomMovParser, int parallelFrameCount, int prerollFrameCount, bool useHapNotchLC, bool useStereoDetection, bool useTextTrackSupport, bool useFacebookAudio360Support, BufferedFrameSelectionMode bufferedFrameSelection, bool pauseOnPrerollComplete, bool useAudioDelay)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)19) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref videoApi;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioOutput;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useHardwareDecoding;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTextureMips;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use10BitTextures;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hintAlphaChannel;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useLowLatency;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(audioDeviceOutputName);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preferredFilters);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useCustomMovParser;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parallelFrameCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prerollFrameCount;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useHapNotchLC;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useStereoDetection;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useTextTrackSupport;
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useFacebookAudio360Support;
			ptr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferedFrameSelection;
			ptr[checked(unchecked((UIntPtr)17) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pauseOnPrerollComplete;
			ptr[checked(unchecked((UIntPtr)18) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useAudioDelay;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_SetOptions_Public_Void_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_List_1_String_Boolean_Int32_Int32_Boolean_Boolean_Boolean_Boolean_BufferedFrameSelectionMode_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000230C8 File Offset: 0x000212C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059290, XrefRangeEnd = 1059294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00023120 File Offset: 0x00021320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059294, XrefRangeEnd = 1059296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetExpectedVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x00023178 File Offset: 0x00021378
		[CallerCount(0)]
		public unsafe bool UseNativeMips()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_UseNativeMips_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x000231C8 File Offset: 0x000213C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059296, XrefRangeEnd = 1059345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x000232A0 File Offset: 0x000214A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059345, XrefRangeEnd = 1059373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OpenMediaFromBuffer(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00023314 File Offset: 0x00021514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059373, XrefRangeEnd = 1059378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool StartOpenMediaFromBuffer(ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_Boolean_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00023384 File Offset: 0x00021584
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059378, XrefRangeEnd = 1059380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool AddChunkToMediaBuffer(Il2CppStructArray<byte> chunk, ulong offset, ulong length)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x0002341C File Offset: 0x0002161C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059380, XrefRangeEnd = 1059408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool EndOpenMediaFromBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00023478 File Offset: 0x00021678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059408, XrefRangeEnd = 1059429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DisplayLoadFailureSuggestion(string path)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_DisplayLoadFailureSuggestion_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x000234D4 File Offset: 0x000216D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059429, XrefRangeEnd = 1059446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00023524 File Offset: 0x00021724
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059446, XrefRangeEnd = 1059448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLooping(bool looping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref looping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00023584 File Offset: 0x00021784
		[CallerCount(0)]
		public unsafe override bool IsLooping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C4 RID: 1732 RVA: 0x000235E0 File Offset: 0x000217E0
		[CallerCount(0)]
		public unsafe override bool HasMetaData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x0002363C File Offset: 0x0002183C
		[CallerCount(0)]
		public unsafe override bool HasAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C6 RID: 1734 RVA: 0x00023698 File Offset: 0x00021898
		[CallerCount(0)]
		public unsafe override bool HasVideo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x000236F4 File Offset: 0x000218F4
		[CallerCount(0)]
		public unsafe override bool CanPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00023750 File Offset: 0x00021950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059448, XrefRangeEnd = 1059450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x000237A0 File Offset: 0x000219A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059450, XrefRangeEnd = 1059451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000237F0 File Offset: 0x000219F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00023840 File Offset: 0x00021A40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059451, XrefRangeEnd = 1059453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSeeking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0002389C File Offset: 0x00021A9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059453, XrefRangeEnd = 1059454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000238F8 File Offset: 0x00021AF8
		[CallerCount(0)]
		public unsafe override bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00023954 File Offset: 0x00021B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059454, XrefRangeEnd = 1059455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000239B0 File Offset: 0x00021BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059455, XrefRangeEnd = 1059457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsBuffering()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00023A0C File Offset: 0x00021C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059457, XrefRangeEnd = 1059459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double GetDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00023A68 File Offset: 0x00021C68
		[CallerCount(0)]
		public unsafe override int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00023AC4 File Offset: 0x00021CC4
		[CallerCount(0)]
		public unsafe override int GetVideoHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00023B20 File Offset: 0x00021D20
		[CallerCount(0)]
		public unsafe override float GetVideoFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00023B7C File Offset: 0x00021D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059459, XrefRangeEnd = 1059463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Texture GetTexture(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00023BF0 File Offset: 0x00021DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059463, XrefRangeEnd = 1059464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00023C4C File Offset: 0x00021E4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059464, XrefRangeEnd = 1059466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long GetTextureTimeStamp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00023CA8 File Offset: 0x00021EA8
		[CallerCount(0)]
		public unsafe override float GetTexturePixelAspectRatio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x00023D04 File Offset: 0x00021F04
		[CallerCount(0)]
		public unsafe override bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00023D60 File Offset: 0x00021F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059466, XrefRangeEnd = 1059468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override StereoPacking InternalGetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00023DBC File Offset: 0x00021FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059468, XrefRangeEnd = 1059470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seek(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x00023E1C File Offset: 0x0002201C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059470, XrefRangeEnd = 1059472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SeekFast(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00023E7C File Offset: 0x0002207C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059472, XrefRangeEnd = 1059474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double GetCurrentTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00023ED8 File Offset: 0x000220D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059474, XrefRangeEnd = 1059476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetPlaybackRate(float rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00023F38 File Offset: 0x00022138
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059476, XrefRangeEnd = 1059478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetPlaybackRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00023F94 File Offset: 0x00022194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059478, XrefRangeEnd = 1059480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MuteAudio(bool bMuted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bMuted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00023FF4 File Offset: 0x000221F4
		[CallerCount(0)]
		public unsafe override bool IsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x00024050 File Offset: 0x00022250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059480, XrefRangeEnd = 1059482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x000240B0 File Offset: 0x000222B0
		[CallerCount(0)]
		public unsafe override float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0002410C File Offset: 0x0002230C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059482, XrefRangeEnd = 1059484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetBalance(float balance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref balance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002416C File Offset: 0x0002236C
		[CallerCount(0)]
		public unsafe override float GetBalance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x000241C8 File Offset: 0x000223C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059484, XrefRangeEnd = 1059487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsPlaybackStalled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x00024224 File Offset: 0x00022424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059487, XrefRangeEnd = 1059501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_Boolean_Camera_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000242AC File Offset: 0x000224AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059501, XrefRangeEnd = 1059503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetAudioChannelMode(Audio360ChannelMode channelMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channelMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_Void_Audio360ChannelMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0002430C File Offset: 0x0002250C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059503, XrefRangeEnd = 1059504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetAudioHeadRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0002436C File Offset: 0x0002256C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059504, XrefRangeEnd = 1059513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetAudioHeadRotation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000243BC File Offset: 0x000225BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059513, XrefRangeEnd = 1059514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetAudioFocusEnabled(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0002441C File Offset: 0x0002261C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059514, XrefRangeEnd = 1059515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00024490 File Offset: 0x00022690
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059515, XrefRangeEnd = 1059516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetAudioFocusRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x000244F0 File Offset: 0x000226F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059516, XrefRangeEnd = 1059519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ResetAudioFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00024540 File Offset: 0x00022740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059519, XrefRangeEnd = 1059616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00024590 File Offset: 0x00022790
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1059633, RefRangeEnd = 1059635, XrefRangeStart = 1059616, XrefRangeEnd = 1059633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_ReleaseTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000245D4 File Offset: 0x000227D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1059706, RefRangeEnd = 1059707, XrefRangeStart = 1059635, XrefRangeEnd = 1059706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTexture(IntPtr newPtr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref newPtr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTexture_Private_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00024628 File Offset: 0x00022828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059707, XrefRangeEnd = 1059709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void EndUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00024678 File Offset: 0x00022878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059709, XrefRangeEnd = 1059711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long GetLastExtendedErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000246D4 File Offset: 0x000228D4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTextureSizeChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_OnTextureSizeChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x00024718 File Offset: 0x00022918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059711, XrefRangeEnd = 1059723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BeginRender()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x00024768 File Offset: 0x00022968
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059723, XrefRangeEnd = 1059740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x000247B8 File Offset: 0x000229B8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00024808 File Offset: 0x00022A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059740, XrefRangeEnd = 1059742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GrabAudio(Il2CppStructArray<float> buffer, int sampleCount, int channelCount)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GrabAudio_Public_Virtual_Int32_Il2CppStructArray_1_Single_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000248A0 File Offset: 0x00022AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059742, XrefRangeEnd = 1059744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAudioBufferedSampleCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000248FC File Offset: 0x00022AFC
		[CallerCount(0)]
		public unsafe override bool PlayerSupportsLinearColorSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00024958 File Offset: 0x00022B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059744, XrefRangeEnd = 1059746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool GetDecoderPerformance(ref int activeDecodeThreadCount, ref int decodedFrameCount, ref int droppedFrameCount)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_Boolean_byref_Int32_byref_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x000249F0 File Offset: 0x00022BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059746, XrefRangeEnd = 1059759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void IssueRenderThreadEvent(WindowsMediaPlayer.Native.RenderThreadEvent renderEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderEvent;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_IssueRenderThreadEvent_Private_Static_Void_RenderThreadEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x00024A38 File Offset: 0x00022C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059759, XrefRangeEnd = 1059765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPluginVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_GetPluginVersion_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00024A74 File Offset: 0x00022C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059765, XrefRangeEnd = 1059767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00024AF4 File Offset: 0x00022CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059767, XrefRangeEnd = 1059769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00024B50 File Offset: 0x00022D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059769, XrefRangeEnd = 1059778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string InternalGetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00024BA8 File Offset: 0x00022DA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059778, XrefRangeEnd = 1059780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTracks(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00024C18 File Offset: 0x00022E18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059780, XrefRangeEnd = 1059782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int InternalGetTrackCount(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00024C88 File Offset: 0x00022E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059782, XrefRangeEnd = 1059804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override TrackBase InternalGetTrackInfo(TrackType trackType, int trackIndex, ref bool isActiveTrack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isActiveTrack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackBase>(intPtr3) : null;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00024D24 File Offset: 0x00022F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059804, XrefRangeEnd = 1059809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimeRanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x00024D68 File Offset: 0x00022F68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1059815, RefRangeEnd = 1059819, XrefRangeStart = 1059809, XrefRangeEnd = 1059815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimeRange(ref Il2CppStructArray<TimeRange> range, WindowsMediaPlayer.Native.TimeRangeTypes timeRangeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(range);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeRangeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x00024DD8 File Offset: 0x00022FD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1059828, RefRangeEnd = 1059831, XrefRangeStart = 1059819, XrefRangeEnd = 1059828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FlushFrameBuffering(bool releaseTexture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref releaseTexture;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_FlushFrameBuffering_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00024E2C File Offset: 0x0002302C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059831, XrefRangeEnd = 1059893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override long InternalUpdateBufferedDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00024E88 File Offset: 0x00023088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059893, XrefRangeEnd = 1059931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogBufferState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_LogBufferState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00024ECC File Offset: 0x000230CC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1059933, RefRangeEnd = 1059939, XrefRangeStart = 1059931, XrefRangeEnd = 1059933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetBufferedDisplayTime(BufferedFrameSelectionMode mode, long timeOfDesiredFrameToDisplay, bool ignorePreroll)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeOfDesiredFrameToDisplay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignorePreroll;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayTime_Private_Boolean_BufferedFrameSelectionMode_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00024F54 File Offset: 0x00023154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059939, XrefRangeEnd = 1059941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override BufferedFramesState GetBufferedFramesState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_BufferedFramesState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00024FB0 File Offset: 0x000231B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059941, XrefRangeEnd = 1059943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetBufferedDisplayMode(BufferedFrameSelectionMode mode, IBufferedDisplay master = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(master);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_Void_BufferedFrameSelectionMode_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00025028 File Offset: 0x00023228
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059943, XrefRangeEnd = 1059944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetBufferedDisplayOptions(bool pauseOnPrerollComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseOnPrerollComplete;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00025088 File Offset: 0x00023288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059944, XrefRangeEnd = 1059952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetSlaves(Il2CppReferenceArray<IBufferedDisplay> slaves)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slaves);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WindowsMediaPlayer.NativeMethodInfoPtr_SetSlaves_Public_Virtual_Void_Il2CppReferenceArray_1_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000250EC File Offset: 0x000232EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059952, XrefRangeEnd = 1059957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPrerollComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.NativeMethodInfoPtr_IsPrerollComplete_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0002513C File Offset: 0x0002333C
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsMediaPlayer()
		{
			Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "WindowsMediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr);
			WindowsMediaPlayer.NativeFieldInfoPtr__audioOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_audioOutput");
			WindowsMediaPlayer.NativeFieldInfoPtr__audioDeviceOutputName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_audioDeviceOutputName");
			WindowsMediaPlayer.NativeFieldInfoPtr__preferredFilters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_preferredFilters");
			WindowsMediaPlayer.NativeFieldInfoPtr__audio360ChannelMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_audio360ChannelMode");
			WindowsMediaPlayer.NativeFieldInfoPtr__useCustomMovParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useCustomMovParser");
			WindowsMediaPlayer.NativeFieldInfoPtr__useStereoDetection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useStereoDetection");
			WindowsMediaPlayer.NativeFieldInfoPtr__useHapNotchLC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useHapNotchLC");
			WindowsMediaPlayer.NativeFieldInfoPtr__useTextTrackSupport = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useTextTrackSupport");
			WindowsMediaPlayer.NativeFieldInfoPtr__useFacebookAudio360Support = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useFacebookAudio360Support");
			WindowsMediaPlayer.NativeFieldInfoPtr__useAudioDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useAudioDelay");
			WindowsMediaPlayer.NativeFieldInfoPtr__decoderParallelFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_decoderParallelFrameCount");
			WindowsMediaPlayer.NativeFieldInfoPtr__decodePrerollFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_decodePrerollFrameCount");
			WindowsMediaPlayer.NativeFieldInfoPtr__isPlaying = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_isPlaying");
			WindowsMediaPlayer.NativeFieldInfoPtr__isPaused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_isPaused");
			WindowsMediaPlayer.NativeFieldInfoPtr__audioMuted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_audioMuted");
			WindowsMediaPlayer.NativeFieldInfoPtr__volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_volume");
			WindowsMediaPlayer.NativeFieldInfoPtr__balance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_balance");
			WindowsMediaPlayer.NativeFieldInfoPtr__isLooping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_isLooping");
			WindowsMediaPlayer.NativeFieldInfoPtr__canPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_canPlay");
			WindowsMediaPlayer.NativeFieldInfoPtr__hasMetaData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_hasMetaData");
			WindowsMediaPlayer.NativeFieldInfoPtr__width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_width");
			WindowsMediaPlayer.NativeFieldInfoPtr__height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_height");
			WindowsMediaPlayer.NativeFieldInfoPtr__frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_frameRate");
			WindowsMediaPlayer.NativeFieldInfoPtr__hasAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_hasAudio");
			WindowsMediaPlayer.NativeFieldInfoPtr__hasVideo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_hasVideo");
			WindowsMediaPlayer.NativeFieldInfoPtr__isTextureTopDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_isTextureTopDown");
			WindowsMediaPlayer.NativeFieldInfoPtr__nativeTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_nativeTexture");
			WindowsMediaPlayer.NativeFieldInfoPtr__texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_texture");
			WindowsMediaPlayer.NativeFieldInfoPtr__resolvedTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_resolvedTexture");
			WindowsMediaPlayer.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_instance");
			WindowsMediaPlayer.NativeFieldInfoPtr__videoApi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_videoApi");
			WindowsMediaPlayer.NativeFieldInfoPtr__useHardwareDecoding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useHardwareDecoding");
			WindowsMediaPlayer.NativeFieldInfoPtr__useTextureMips = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useTextureMips");
			WindowsMediaPlayer.NativeFieldInfoPtr__use10BitTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_use10BitTextures");
			WindowsMediaPlayer.NativeFieldInfoPtr__hintAlphaChannel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_hintAlphaChannel");
			WindowsMediaPlayer.NativeFieldInfoPtr__useLowLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_useLowLatency");
			WindowsMediaPlayer.NativeFieldInfoPtr__supportsLinearColorSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_supportsLinearColorSpace");
			WindowsMediaPlayer.NativeFieldInfoPtr__textureFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_textureFrame");
			WindowsMediaPlayer.NativeFieldInfoPtr__isInitialised = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_isInitialised");
			WindowsMediaPlayer.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_version");
			WindowsMediaPlayer.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_nativeFunction_UnityRenderEvent");
			WindowsMediaPlayer.NativeFieldInfoPtr__lastUpdateAllTexturesFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_lastUpdateAllTexturesFrame");
			WindowsMediaPlayer.NativeFieldInfoPtr__frameSelectionMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_frameSelectionMode");
			WindowsMediaPlayer.NativeFieldInfoPtr__pauseOnPrerollComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_pauseOnPrerollComplete");
			WindowsMediaPlayer.NativeFieldInfoPtr__masterDisplay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_masterDisplay");
			WindowsMediaPlayer.NativeFieldInfoPtr__slaveDisplays = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_slaveDisplays");
			WindowsMediaPlayer.NativeFieldInfoPtr__displayClockTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_displayClockTime");
			WindowsMediaPlayer.NativeFieldInfoPtr__timeAccumulation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_timeAccumulation");
			WindowsMediaPlayer.NativeFieldInfoPtr__needsInitialFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "_needsInitialFrame");
			WindowsMediaPlayer.NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664160);
			WindowsMediaPlayer.NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664161);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664162);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_AudioChannelMaskFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664163);
			WindowsMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664164);
			WindowsMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664165);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetOptions_Public_Void_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_List_1_String_Boolean_Int32_Int32_Boolean_Boolean_Boolean_Boolean_BufferedFrameSelectionMode_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664166);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664167);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664168);
			WindowsMediaPlayer.NativeMethodInfoPtr_UseNativeMips_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664169);
			WindowsMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664170);
			WindowsMediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664171);
			WindowsMediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664172);
			WindowsMediaPlayer.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664173);
			WindowsMediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664174);
			WindowsMediaPlayer.NativeMethodInfoPtr_DisplayLoadFailureSuggestion_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664175);
			WindowsMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664176);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664177);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664178);
			WindowsMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664179);
			WindowsMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664180);
			WindowsMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664181);
			WindowsMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664182);
			WindowsMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664183);
			WindowsMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664184);
			WindowsMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664185);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664186);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664187);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664188);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664189);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664190);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664191);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664192);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664193);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664194);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664195);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664196);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664197);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664198);
			WindowsMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664199);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664200);
			WindowsMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664201);
			WindowsMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664202);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664203);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664204);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664205);
			WindowsMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664206);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664207);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664208);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664209);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664210);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664211);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664212);
			WindowsMediaPlayer.NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_Boolean_Camera_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664213);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_Void_Audio360ChannelMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664214);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664215);
			WindowsMediaPlayer.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664216);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664217);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664218);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664219);
			WindowsMediaPlayer.NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664220);
			WindowsMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664221);
			WindowsMediaPlayer.NativeMethodInfoPtr_ReleaseTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664222);
			WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTexture_Private_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664223);
			WindowsMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664224);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664225);
			WindowsMediaPlayer.NativeMethodInfoPtr_OnTextureSizeChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664226);
			WindowsMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664227);
			WindowsMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664228);
			WindowsMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664229);
			WindowsMediaPlayer.NativeMethodInfoPtr_GrabAudio_Public_Virtual_Int32_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664230);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664231);
			WindowsMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664232);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_Boolean_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664233);
			WindowsMediaPlayer.NativeMethodInfoPtr_IssueRenderThreadEvent_Private_Static_Void_RenderThreadEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664234);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetPluginVersion_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664235);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664236);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664237);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664238);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664239);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664240);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664241);
			WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664242);
			WindowsMediaPlayer.NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664243);
			WindowsMediaPlayer.NativeMethodInfoPtr_FlushFrameBuffering_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664244);
			WindowsMediaPlayer.NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664245);
			WindowsMediaPlayer.NativeMethodInfoPtr_LogBufferState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664246);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayTime_Private_Boolean_BufferedFrameSelectionMode_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664247);
			WindowsMediaPlayer.NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_BufferedFramesState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664248);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_Void_BufferedFrameSelectionMode_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664249);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664250);
			WindowsMediaPlayer.NativeMethodInfoPtr_SetSlaves_Public_Virtual_Void_Il2CppReferenceArray_1_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664251);
			WindowsMediaPlayer.NativeMethodInfoPtr_IsPrerollComplete_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, 100664252);
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x000228C8 File Offset: 0x00020AC8
		public WindowsMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x00025C84 File Offset: 0x00023E84
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00025CAC File Offset: 0x00023EAC
		public unsafe Windows.AudioOutput _audioOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioOutput);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioOutput)) = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00025CD0 File Offset: 0x00023ED0
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00025CF9 File Offset: 0x00023EF9
		public unsafe string _audioDeviceOutputName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioDeviceOutputName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioDeviceOutputName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00025D20 File Offset: 0x00023F20
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x00025D54 File Offset: 0x00023F54
		public unsafe List<string> _preferredFilters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__preferredFilters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__preferredFilters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00025D7C File Offset: 0x00023F7C
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00025DA4 File Offset: 0x00023FA4
		public unsafe Audio360ChannelMode _audio360ChannelMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audio360ChannelMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audio360ChannelMode)) = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00025DC8 File Offset: 0x00023FC8
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00025DF0 File Offset: 0x00023FF0
		public unsafe bool _useCustomMovParser
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useCustomMovParser);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useCustomMovParser)) = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00025E14 File Offset: 0x00024014
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00025E3C File Offset: 0x0002403C
		public unsafe bool _useStereoDetection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useStereoDetection);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useStereoDetection)) = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00025E60 File Offset: 0x00024060
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00025E88 File Offset: 0x00024088
		public unsafe bool _useHapNotchLC
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useHapNotchLC);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useHapNotchLC)) = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00025EAC File Offset: 0x000240AC
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00025ED4 File Offset: 0x000240D4
		public unsafe bool _useTextTrackSupport
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useTextTrackSupport);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useTextTrackSupport)) = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00025EF8 File Offset: 0x000240F8
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00025F20 File Offset: 0x00024120
		public unsafe bool _useFacebookAudio360Support
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useFacebookAudio360Support);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useFacebookAudio360Support)) = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00025F44 File Offset: 0x00024144
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00025F6C File Offset: 0x0002416C
		public unsafe bool _useAudioDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useAudioDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useAudioDelay)) = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00025F90 File Offset: 0x00024190
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00025FB8 File Offset: 0x000241B8
		public unsafe int _decoderParallelFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__decoderParallelFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__decoderParallelFrameCount)) = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00025FDC File Offset: 0x000241DC
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00026004 File Offset: 0x00024204
		public unsafe int _decodePrerollFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__decodePrerollFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__decodePrerollFrameCount)) = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00026028 File Offset: 0x00024228
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00026050 File Offset: 0x00024250
		public unsafe bool _isPlaying
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isPlaying);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isPlaying)) = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00026074 File Offset: 0x00024274
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0002609C File Offset: 0x0002429C
		public unsafe bool _isPaused
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isPaused);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isPaused)) = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x000260C0 File Offset: 0x000242C0
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x000260E8 File Offset: 0x000242E8
		public unsafe bool _audioMuted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioMuted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__audioMuted)) = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0002610C File Offset: 0x0002430C
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00026134 File Offset: 0x00024334
		public unsafe float _volume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__volume);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__volume)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00026158 File Offset: 0x00024358
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00026180 File Offset: 0x00024380
		public unsafe float _balance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__balance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__balance)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000261A4 File Offset: 0x000243A4
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x000261CC File Offset: 0x000243CC
		public unsafe bool _isLooping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isLooping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isLooping)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000261F0 File Offset: 0x000243F0
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x00026218 File Offset: 0x00024418
		public unsafe bool _canPlay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__canPlay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__canPlay)) = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0002623C File Offset: 0x0002443C
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00026264 File Offset: 0x00024464
		public unsafe bool _hasMetaData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasMetaData);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasMetaData)) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00026288 File Offset: 0x00024488
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x000262B0 File Offset: 0x000244B0
		public unsafe int _width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__width)) = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x000262D4 File Offset: 0x000244D4
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x000262FC File Offset: 0x000244FC
		public unsafe int _height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__height)) = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00026320 File Offset: 0x00024520
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00026348 File Offset: 0x00024548
		public unsafe float _frameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__frameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__frameRate)) = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0002636C File Offset: 0x0002456C
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00026394 File Offset: 0x00024594
		public unsafe bool _hasAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasAudio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasAudio)) = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x000263B8 File Offset: 0x000245B8
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x000263E0 File Offset: 0x000245E0
		public unsafe bool _hasVideo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasVideo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hasVideo)) = value;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00026404 File Offset: 0x00024604
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0002642C File Offset: 0x0002462C
		public unsafe bool _isTextureTopDown
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isTextureTopDown);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__isTextureTopDown)) = value;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00026450 File Offset: 0x00024650
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00026478 File Offset: 0x00024678
		public unsafe IntPtr _nativeTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__nativeTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__nativeTexture)) = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0002649C File Offset: 0x0002469C
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x000264D0 File Offset: 0x000246D0
		public unsafe Texture2D _texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000264F8 File Offset: 0x000246F8
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x0002652C File Offset: 0x0002472C
		public unsafe RenderTexture _resolvedTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__resolvedTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__resolvedTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00026554 File Offset: 0x00024754
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x0002657C File Offset: 0x0002477C
		public unsafe IntPtr _instance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__instance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__instance)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x000265A0 File Offset: 0x000247A0
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x000265C8 File Offset: 0x000247C8
		public unsafe Windows.VideoApi _videoApi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__videoApi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__videoApi)) = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000265EC File Offset: 0x000247EC
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x00026614 File Offset: 0x00024814
		public unsafe bool _useHardwareDecoding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useHardwareDecoding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useHardwareDecoding)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00026638 File Offset: 0x00024838
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00026660 File Offset: 0x00024860
		public unsafe bool _useTextureMips
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useTextureMips);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useTextureMips)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00026684 File Offset: 0x00024884
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x000266AC File Offset: 0x000248AC
		public unsafe bool _use10BitTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__use10BitTextures);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__use10BitTextures)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x000266D0 File Offset: 0x000248D0
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x000266F8 File Offset: 0x000248F8
		public unsafe bool _hintAlphaChannel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hintAlphaChannel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__hintAlphaChannel)) = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0002671C File Offset: 0x0002491C
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x00026744 File Offset: 0x00024944
		public unsafe bool _useLowLatency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useLowLatency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__useLowLatency)) = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00026768 File Offset: 0x00024968
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x00026790 File Offset: 0x00024990
		public unsafe bool _supportsLinearColorSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__supportsLinearColorSpace);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__supportsLinearColorSpace)) = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x000267B4 File Offset: 0x000249B4
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x000267DC File Offset: 0x000249DC
		public unsafe TextureFrame _textureFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__textureFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__textureFrame)) = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00026800 File Offset: 0x00024A00
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x0002681E File Offset: 0x00024A1E
		public unsafe static bool _isInitialised
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(WindowsMediaPlayer.NativeFieldInfoPtr__isInitialised, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsMediaPlayer.NativeFieldInfoPtr__isInitialised, (void*)(&value));
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00026830 File Offset: 0x00024A30
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00026850 File Offset: 0x00024A50
		public unsafe static string _version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WindowsMediaPlayer.NativeFieldInfoPtr__version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsMediaPlayer.NativeFieldInfoPtr__version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00026868 File Offset: 0x00024A68
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x00026886 File Offset: 0x00024A86
		public unsafe static IntPtr _nativeFunction_UnityRenderEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WindowsMediaPlayer.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsMediaPlayer.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent, (void*)(&value));
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x00026898 File Offset: 0x00024A98
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x000268B6 File Offset: 0x00024AB6
		public unsafe static int _lastUpdateAllTexturesFrame
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(WindowsMediaPlayer.NativeFieldInfoPtr__lastUpdateAllTexturesFrame, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsMediaPlayer.NativeFieldInfoPtr__lastUpdateAllTexturesFrame, (void*)(&value));
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x000268C8 File Offset: 0x00024AC8
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x000268F0 File Offset: 0x00024AF0
		public unsafe BufferedFrameSelectionMode _frameSelectionMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__frameSelectionMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__frameSelectionMode)) = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00026914 File Offset: 0x00024B14
		// (set) Token: 0x06000767 RID: 1895 RVA: 0x0002693C File Offset: 0x00024B3C
		public unsafe bool _pauseOnPrerollComplete
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__pauseOnPrerollComplete);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__pauseOnPrerollComplete)) = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x00026960 File Offset: 0x00024B60
		// (set) Token: 0x06000769 RID: 1897 RVA: 0x00026994 File Offset: 0x00024B94
		public unsafe IBufferedDisplay _masterDisplay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__masterDisplay);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IBufferedDisplay>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__masterDisplay), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x000269BC File Offset: 0x00024BBC
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x000269F0 File Offset: 0x00024BF0
		public unsafe Il2CppReferenceArray<IBufferedDisplay> _slaveDisplays
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__slaveDisplays);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IBufferedDisplay>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__slaveDisplays), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00026A18 File Offset: 0x00024C18
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x00026A40 File Offset: 0x00024C40
		public unsafe double _displayClockTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__displayClockTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__displayClockTime)) = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00026A64 File Offset: 0x00024C64
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x00026A8C File Offset: 0x00024C8C
		public unsafe double _timeAccumulation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__timeAccumulation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__timeAccumulation)) = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00026AB0 File Offset: 0x00024CB0
		// (set) Token: 0x06000771 RID: 1905 RVA: 0x00026AD8 File Offset: 0x00024CD8
		public unsafe bool _needsInitialFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__needsInitialFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsMediaPlayer.NativeFieldInfoPtr__needsInitialFrame)) = value;
			}
		}

		// Token: 0x04000642 RID: 1602
		private static readonly IntPtr NativeFieldInfoPtr__audioOutput;

		// Token: 0x04000643 RID: 1603
		private static readonly IntPtr NativeFieldInfoPtr__audioDeviceOutputName;

		// Token: 0x04000644 RID: 1604
		private static readonly IntPtr NativeFieldInfoPtr__preferredFilters;

		// Token: 0x04000645 RID: 1605
		private static readonly IntPtr NativeFieldInfoPtr__audio360ChannelMode;

		// Token: 0x04000646 RID: 1606
		private static readonly IntPtr NativeFieldInfoPtr__useCustomMovParser;

		// Token: 0x04000647 RID: 1607
		private static readonly IntPtr NativeFieldInfoPtr__useStereoDetection;

		// Token: 0x04000648 RID: 1608
		private static readonly IntPtr NativeFieldInfoPtr__useHapNotchLC;

		// Token: 0x04000649 RID: 1609
		private static readonly IntPtr NativeFieldInfoPtr__useTextTrackSupport;

		// Token: 0x0400064A RID: 1610
		private static readonly IntPtr NativeFieldInfoPtr__useFacebookAudio360Support;

		// Token: 0x0400064B RID: 1611
		private static readonly IntPtr NativeFieldInfoPtr__useAudioDelay;

		// Token: 0x0400064C RID: 1612
		private static readonly IntPtr NativeFieldInfoPtr__decoderParallelFrameCount;

		// Token: 0x0400064D RID: 1613
		private static readonly IntPtr NativeFieldInfoPtr__decodePrerollFrameCount;

		// Token: 0x0400064E RID: 1614
		private static readonly IntPtr NativeFieldInfoPtr__isPlaying;

		// Token: 0x0400064F RID: 1615
		private static readonly IntPtr NativeFieldInfoPtr__isPaused;

		// Token: 0x04000650 RID: 1616
		private static readonly IntPtr NativeFieldInfoPtr__audioMuted;

		// Token: 0x04000651 RID: 1617
		private static readonly IntPtr NativeFieldInfoPtr__volume;

		// Token: 0x04000652 RID: 1618
		private static readonly IntPtr NativeFieldInfoPtr__balance;

		// Token: 0x04000653 RID: 1619
		private static readonly IntPtr NativeFieldInfoPtr__isLooping;

		// Token: 0x04000654 RID: 1620
		private static readonly IntPtr NativeFieldInfoPtr__canPlay;

		// Token: 0x04000655 RID: 1621
		private static readonly IntPtr NativeFieldInfoPtr__hasMetaData;

		// Token: 0x04000656 RID: 1622
		private static readonly IntPtr NativeFieldInfoPtr__width;

		// Token: 0x04000657 RID: 1623
		private static readonly IntPtr NativeFieldInfoPtr__height;

		// Token: 0x04000658 RID: 1624
		private static readonly IntPtr NativeFieldInfoPtr__frameRate;

		// Token: 0x04000659 RID: 1625
		private static readonly IntPtr NativeFieldInfoPtr__hasAudio;

		// Token: 0x0400065A RID: 1626
		private static readonly IntPtr NativeFieldInfoPtr__hasVideo;

		// Token: 0x0400065B RID: 1627
		private static readonly IntPtr NativeFieldInfoPtr__isTextureTopDown;

		// Token: 0x0400065C RID: 1628
		private static readonly IntPtr NativeFieldInfoPtr__nativeTexture;

		// Token: 0x0400065D RID: 1629
		private static readonly IntPtr NativeFieldInfoPtr__texture;

		// Token: 0x0400065E RID: 1630
		private static readonly IntPtr NativeFieldInfoPtr__resolvedTexture;

		// Token: 0x0400065F RID: 1631
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000660 RID: 1632
		private static readonly IntPtr NativeFieldInfoPtr__videoApi;

		// Token: 0x04000661 RID: 1633
		private static readonly IntPtr NativeFieldInfoPtr__useHardwareDecoding;

		// Token: 0x04000662 RID: 1634
		private static readonly IntPtr NativeFieldInfoPtr__useTextureMips;

		// Token: 0x04000663 RID: 1635
		private static readonly IntPtr NativeFieldInfoPtr__use10BitTextures;

		// Token: 0x04000664 RID: 1636
		private static readonly IntPtr NativeFieldInfoPtr__hintAlphaChannel;

		// Token: 0x04000665 RID: 1637
		private static readonly IntPtr NativeFieldInfoPtr__useLowLatency;

		// Token: 0x04000666 RID: 1638
		private static readonly IntPtr NativeFieldInfoPtr__supportsLinearColorSpace;

		// Token: 0x04000667 RID: 1639
		private static readonly IntPtr NativeFieldInfoPtr__textureFrame;

		// Token: 0x04000668 RID: 1640
		private static readonly IntPtr NativeFieldInfoPtr__isInitialised;

		// Token: 0x04000669 RID: 1641
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x0400066A RID: 1642
		private static readonly IntPtr NativeFieldInfoPtr__nativeFunction_UnityRenderEvent;

		// Token: 0x0400066B RID: 1643
		private static readonly IntPtr NativeFieldInfoPtr__lastUpdateAllTexturesFrame;

		// Token: 0x0400066C RID: 1644
		private static readonly IntPtr NativeFieldInfoPtr__frameSelectionMode;

		// Token: 0x0400066D RID: 1645
		private static readonly IntPtr NativeFieldInfoPtr__pauseOnPrerollComplete;

		// Token: 0x0400066E RID: 1646
		private static readonly IntPtr NativeFieldInfoPtr__masterDisplay;

		// Token: 0x0400066F RID: 1647
		private static readonly IntPtr NativeFieldInfoPtr__slaveDisplays;

		// Token: 0x04000670 RID: 1648
		private static readonly IntPtr NativeFieldInfoPtr__displayClockTime;

		// Token: 0x04000671 RID: 1649
		private static readonly IntPtr NativeFieldInfoPtr__timeAccumulation;

		// Token: 0x04000672 RID: 1650
		private static readonly IntPtr NativeFieldInfoPtr__needsInitialFrame;

		// Token: 0x04000673 RID: 1651
		private static readonly IntPtr NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0;

		// Token: 0x04000674 RID: 1652
		private static readonly IntPtr NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0;

		// Token: 0x04000675 RID: 1653
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_Int32_0;

		// Token: 0x04000676 RID: 1654
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_AudioChannelMaskFlags_0;

		// Token: 0x04000677 RID: 1655
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0;

		// Token: 0x04000678 RID: 1656
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0;

		// Token: 0x04000679 RID: 1657
		private static readonly IntPtr NativeMethodInfoPtr_SetOptions_Public_Void_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_List_1_String_Boolean_Int32_Int32_Boolean_Boolean_Boolean_Boolean_BufferedFrameSelectionMode_Boolean_Boolean_0;

		// Token: 0x0400067A RID: 1658
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0;

		// Token: 0x0400067B RID: 1659
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0;

		// Token: 0x0400067C RID: 1660
		private static readonly IntPtr NativeMethodInfoPtr_UseNativeMips_Private_Boolean_0;

		// Token: 0x0400067D RID: 1661
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0;

		// Token: 0x0400067E RID: 1662
		private static readonly IntPtr NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400067F RID: 1663
		private static readonly IntPtr NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_Boolean_UInt64_0;

		// Token: 0x04000680 RID: 1664
		private static readonly IntPtr NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

		// Token: 0x04000681 RID: 1665
		private static readonly IntPtr NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_Boolean_0;

		// Token: 0x04000682 RID: 1666
		private static readonly IntPtr NativeMethodInfoPtr_DisplayLoadFailureSuggestion_Private_Void_String_0;

		// Token: 0x04000683 RID: 1667
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0;

		// Token: 0x04000684 RID: 1668
		private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000685 RID: 1669
		private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0;

		// Token: 0x04000686 RID: 1670
		private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0;

		// Token: 0x04000687 RID: 1671
		private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0;

		// Token: 0x04000688 RID: 1672
		private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0;

		// Token: 0x04000689 RID: 1673
		private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0;

		// Token: 0x0400068A RID: 1674
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Void_0;

		// Token: 0x0400068B RID: 1675
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Void_0;

		// Token: 0x0400068C RID: 1676
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_0;

		// Token: 0x0400068D RID: 1677
		private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0;

		// Token: 0x0400068E RID: 1678
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0;

		// Token: 0x0400068F RID: 1679
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0;

		// Token: 0x04000690 RID: 1680
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0;

		// Token: 0x04000691 RID: 1681
		private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0;

		// Token: 0x04000692 RID: 1682
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0;

		// Token: 0x04000693 RID: 1683
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0;

		// Token: 0x04000694 RID: 1684
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0;

		// Token: 0x04000695 RID: 1685
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0;

		// Token: 0x04000696 RID: 1686
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0;

		// Token: 0x04000697 RID: 1687
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0;

		// Token: 0x04000698 RID: 1688
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_Int64_0;

		// Token: 0x04000699 RID: 1689
		private static readonly IntPtr NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_Single_0;

		// Token: 0x0400069A RID: 1690
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0;

		// Token: 0x0400069B RID: 1691
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0;

		// Token: 0x0400069C RID: 1692
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0;

		// Token: 0x0400069D RID: 1693
		private static readonly IntPtr NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0;

		// Token: 0x0400069E RID: 1694
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0;

		// Token: 0x0400069F RID: 1695
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0;

		// Token: 0x040006A0 RID: 1696
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0;

		// Token: 0x040006A1 RID: 1697
		private static readonly IntPtr NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0;

		// Token: 0x040006A2 RID: 1698
		private static readonly IntPtr NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0;

		// Token: 0x040006A3 RID: 1699
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0;

		// Token: 0x040006A4 RID: 1700
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0;

		// Token: 0x040006A5 RID: 1701
		private static readonly IntPtr NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0;

		// Token: 0x040006A6 RID: 1702
		private static readonly IntPtr NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0;

		// Token: 0x040006A7 RID: 1703
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_Boolean_0;

		// Token: 0x040006A8 RID: 1704
		private static readonly IntPtr NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_Boolean_Camera_Int32_0;

		// Token: 0x040006A9 RID: 1705
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_Void_Audio360ChannelMode_0;

		// Token: 0x040006AA RID: 1706
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_Void_Quaternion_0;

		// Token: 0x040006AB RID: 1707
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_Void_0;

		// Token: 0x040006AC RID: 1708
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_Void_Boolean_0;

		// Token: 0x040006AD RID: 1709
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_Void_Single_Single_0;

		// Token: 0x040006AE RID: 1710
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_Void_Quaternion_0;

		// Token: 0x040006AF RID: 1711
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_Void_0;

		// Token: 0x040006B0 RID: 1712
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x040006B1 RID: 1713
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseTexture_Private_Void_0;

		// Token: 0x040006B2 RID: 1714
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Private_Void_IntPtr_0;

		// Token: 0x040006B3 RID: 1715
		private static readonly IntPtr NativeMethodInfoPtr_EndUpdate_Public_Virtual_Void_0;

		// Token: 0x040006B4 RID: 1716
		private static readonly IntPtr NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_Int64_0;

		// Token: 0x040006B5 RID: 1717
		private static readonly IntPtr NativeMethodInfoPtr_OnTextureSizeChanged_Private_Void_0;

		// Token: 0x040006B6 RID: 1718
		private static readonly IntPtr NativeMethodInfoPtr_BeginRender_Public_Virtual_Void_0;

		// Token: 0x040006B7 RID: 1719
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Virtual_Void_0;

		// Token: 0x040006B8 RID: 1720
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x040006B9 RID: 1721
		private static readonly IntPtr NativeMethodInfoPtr_GrabAudio_Public_Virtual_Int32_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040006BA RID: 1722
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_Int32_0;

		// Token: 0x040006BB RID: 1723
		private static readonly IntPtr NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0;

		// Token: 0x040006BC RID: 1724
		private static readonly IntPtr NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_Boolean_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040006BD RID: 1725
		private static readonly IntPtr NativeMethodInfoPtr_IssueRenderThreadEvent_Private_Static_Void_RenderThreadEvent_0;

		// Token: 0x040006BE RID: 1726
		private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersion_Private_Static_String_0;

		// Token: 0x040006BF RID: 1727
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0;

		// Token: 0x040006C0 RID: 1728
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0;

		// Token: 0x040006C1 RID: 1729
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0;

		// Token: 0x040006C2 RID: 1730
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0;

		// Token: 0x040006C3 RID: 1731
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0;

		// Token: 0x040006C4 RID: 1732
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0;

		// Token: 0x040006C5 RID: 1733
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0;

		// Token: 0x040006C6 RID: 1734
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0;

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeMethodInfoPtr_FlushFrameBuffering_Private_Void_Boolean_0;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_Int64_0;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeMethodInfoPtr_LogBufferState_Private_Void_0;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayTime_Private_Boolean_BufferedFrameSelectionMode_Int64_Boolean_0;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_BufferedFramesState_0;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_Void_BufferedFrameSelectionMode_IBufferedDisplay_0;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_Void_Boolean_0;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeMethodInfoPtr_SetSlaves_Public_Virtual_Void_Il2CppReferenceArray_1_IBufferedDisplay_0;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeMethodInfoPtr_IsPrerollComplete_Private_Boolean_0;

		// Token: 0x02000066 RID: 102
		[StructLayout(2)]
		public struct Native
		{
			// Token: 0x06000772 RID: 1906 RVA: 0x00026AFC File Offset: 0x00024CFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058969, XrefRangeEnd = 1058971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsChangedTracks(IntPtr instance, TrackType trackType)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000773 RID: 1907 RVA: 0x00026B64 File Offset: 0x00024D64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058971, XrefRangeEnd = 1058973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetTrackCount(IntPtr instance, TrackType trackType)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000774 RID: 1908 RVA: 0x00026BCC File Offset: 0x00024DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058973, XrefRangeEnd = 1058980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetTrackInfo(IntPtr instance, TrackType trackType, int index, ref int uid, ref bool isActive, StringBuilder name, int maxNameLength, StringBuilder language, int maxLanguageLength)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackType;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uid;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isActive;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxNameLength;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(language);
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxLanguageLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000775 RID: 1909 RVA: 0x00026CC4 File Offset: 0x00024EC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058980, XrefRangeEnd = 1058982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool SetActiveTrack(IntPtr instance, TrackType trackType, int trackUid)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackType;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackUid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000776 RID: 1910 RVA: 0x00026D40 File Offset: 0x00024F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058982, XrefRangeEnd = 1058984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsChangedTextCue(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000777 RID: 1911 RVA: 0x00026D94 File Offset: 0x00024F94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058984, XrefRangeEnd = 1058986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetCurrentTextCue(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000778 RID: 1912 RVA: 0x00026DE8 File Offset: 0x00024FE8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1058992, RefRangeEnd = 1058994, XrefRangeStart = 1058986, XrefRangeEnd = 1058992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetTimeRanges(IntPtr playerInstance, [Out] Il2CppStructArray<TimeRange> ranges, int rangeCount, WindowsMediaPlayer.Native.TimeRangeTypes timeRangeType)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr = 0;
				ptr2 = &intPtr;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rangeCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeRangeType;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				*ranges = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x06000779 RID: 1913 RVA: 0x00026E90 File Offset: 0x00025090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058994, XrefRangeEnd = 1058996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool Init(bool linearColorSpace)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref linearColorSpace;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_Init_Public_Static_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600077A RID: 1914 RVA: 0x00026EE4 File Offset: 0x000250E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058996, XrefRangeEnd = 1058998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Deinit()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_Deinit_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600077B RID: 1915 RVA: 0x00026F18 File Offset: 0x00025118
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058998, XrefRangeEnd = 1059000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetPluginVersion()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersion_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077C RID: 1916 RVA: 0x00026F5C File Offset: 0x0002515C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059000, XrefRangeEnd = 1059002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsTrialVersion()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077D RID: 1917 RVA: 0x00026FA0 File Offset: 0x000251A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059002, XrefRangeEnd = 1059005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr BeginOpenSource(IntPtr instance, Windows.VideoApi videoApi, Windows.AudioOutput audioOutput, bool useHardwareDecoding, bool generateTextureMips, bool hintAlphaChannel, bool useLowLatency, bool use10BitTextures, string forceAudioOutputDeviceName, int unitySampleRate, Il2CppStructArray<IntPtr> preferredFilter, uint numFilters, int audio360ChannelMode)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoApi;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioOutput;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useHardwareDecoding;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateTextureMips;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hintAlphaChannel;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useLowLatency;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use10BitTextures;
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(forceAudioOutputDeviceName);
				ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unitySampleRate;
				ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preferredFilter);
				ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numFilters;
				ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audio360ChannelMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_BeginOpenSource_Public_Static_IntPtr_IntPtr_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077E RID: 1918 RVA: 0x000270E8 File Offset: 0x000252E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059005, XrefRangeEnd = 1059007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr EndOpenSource(IntPtr instance, string path)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndOpenSource_Public_Static_IntPtr_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600077F RID: 1919 RVA: 0x00027154 File Offset: 0x00025354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059007, XrefRangeEnd = 1059010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr OpenSourceFromBuffer(IntPtr instance, Il2CppStructArray<byte> buffer, ulong bufferLength, Windows.VideoApi videoApi, Windows.AudioOutput audioOutput, bool useHardwareDecoding, bool generateTextureMips, bool hintAlphaChannel, bool useLowLatency, bool use10BitTextures, string forceAudioOutputDeviceName, int unitySampleRate, Il2CppStructArray<IntPtr> preferredFilter, uint numFilters)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLength;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoApi;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioOutput;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useHardwareDecoding;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateTextureMips;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hintAlphaChannel;
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useLowLatency;
				ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use10BitTextures;
				ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(forceAudioOutputDeviceName);
				ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unitySampleRate;
				ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preferredFilter);
				ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numFilters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_OpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_Il2CppStructArray_1_Byte_UInt64_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000780 RID: 1920 RVA: 0x000272B4 File Offset: 0x000254B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059010, XrefRangeEnd = 1059012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr StartOpenSourceFromBuffer(IntPtr instance, Windows.VideoApi videoApi, ulong bufferLength)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoApi;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_StartOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_VideoApi_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000781 RID: 1921 RVA: 0x00027330 File Offset: 0x00025530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059012, XrefRangeEnd = 1059014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool AddChunkToSourceBuffer(IntPtr instance, Il2CppStructArray<byte> buffer, ulong offset, ulong chunkLength)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chunkLength;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_AddChunkToSourceBuffer_Public_Static_Boolean_IntPtr_Il2CppStructArray_1_Byte_UInt64_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000782 RID: 1922 RVA: 0x000273C4 File Offset: 0x000255C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059014, XrefRangeEnd = 1059017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr EndOpenSourceFromBuffer(IntPtr instance, Windows.AudioOutput audioOutput, bool useHardwareDecoding, bool generateTextureMips, bool hintAlphaChannel, bool useLowLatency, bool use10BitTextures, string forceAudioOutputDeviceName, int unitySampleRate, Il2CppStructArray<IntPtr> preferredFilter, uint numFilters)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioOutput;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useHardwareDecoding;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref generateTextureMips;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hintAlphaChannel;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useLowLatency;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use10BitTextures;
				ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(forceAudioOutputDeviceName);
				ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unitySampleRate;
				ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(preferredFilter);
				ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numFilters;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000783 RID: 1923 RVA: 0x000274E4 File Offset: 0x000256E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059017, XrefRangeEnd = 1059019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void CloseSource(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_CloseSource_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000784 RID: 1924 RVA: 0x0002752C File Offset: 0x0002572C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059019, XrefRangeEnd = 1059021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetPlayerDescription(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPlayerDescription_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000785 RID: 1925 RVA: 0x00027580 File Offset: 0x00025780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059021, XrefRangeEnd = 1059023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetCustomMovParserEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetCustomMovParserEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000786 RID: 1926 RVA: 0x000275D8 File Offset: 0x000257D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059023, XrefRangeEnd = 1059025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetHapNotchLCEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetHapNotchLCEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000787 RID: 1927 RVA: 0x00027630 File Offset: 0x00025830
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1059027, RefRangeEnd = 1059028, XrefRangeStart = 1059025, XrefRangeEnd = 1059027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetFrameBufferingEnabled(IntPtr instance, bool enabled, bool pauseOnPrerollComplete)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pauseOnPrerollComplete;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetFrameBufferingEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000788 RID: 1928 RVA: 0x0002769C File Offset: 0x0002589C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059028, XrefRangeEnd = 1059030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetStereoDetectEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetStereoDetectEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000789 RID: 1929 RVA: 0x000276F4 File Offset: 0x000258F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059030, XrefRangeEnd = 1059032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetTextTrackSupportEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetTextTrackSupportEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078A RID: 1930 RVA: 0x0002774C File Offset: 0x0002594C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059032, XrefRangeEnd = 1059034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioDelayEnabled(IntPtr instance, bool enabled, bool isAutomatic, double timeSeconds)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isAutomatic;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeSeconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioDelayEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078B RID: 1931 RVA: 0x000277CC File Offset: 0x000259CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059034, XrefRangeEnd = 1059036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetFacebookAudio360SupportEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetFacebookAudio360SupportEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078C RID: 1932 RVA: 0x00027824 File Offset: 0x00025A24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059036, XrefRangeEnd = 1059038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetDecoderHints(IntPtr instance, int parallelFrameCount, int prerollFrameCount)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parallelFrameCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref prerollFrameCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetDecoderHints_Public_Static_Void_IntPtr_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600078D RID: 1933 RVA: 0x00027890 File Offset: 0x00025A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059038, XrefRangeEnd = 1059040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetDecoderPerformance(IntPtr instance, ref int activeDecodeThreadCount, ref int decodedFrameCount, ref int droppedFrameCount)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &activeDecodeThreadCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &decodedFrameCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &droppedFrameCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetDecoderPerformance_Public_Static_Boolean_IntPtr_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600078E RID: 1934 RVA: 0x00027920 File Offset: 0x00025B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059040, XrefRangeEnd = 1059042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetLastErrorCode(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600078F RID: 1935 RVA: 0x00027974 File Offset: 0x00025B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059042, XrefRangeEnd = 1059044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static long GetLastExtendedErrorCode(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Static_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000790 RID: 1936 RVA: 0x000279C8 File Offset: 0x00025BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059044, XrefRangeEnd = 1059046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Play(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000791 RID: 1937 RVA: 0x00027A10 File Offset: 0x00025C10
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059048, RefRangeEnd = 1059050, XrefRangeStart = 1059046, XrefRangeEnd = 1059048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Pause(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000792 RID: 1938 RVA: 0x00027A58 File Offset: 0x00025C58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059050, XrefRangeEnd = 1059052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetMuted(IntPtr instance, bool muted)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref muted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetMuted_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000793 RID: 1939 RVA: 0x00027AB0 File Offset: 0x00025CB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059052, XrefRangeEnd = 1059054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetVolume(IntPtr instance, float volume)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetVolume_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000794 RID: 1940 RVA: 0x00027B08 File Offset: 0x00025D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059054, XrefRangeEnd = 1059056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetBalance(IntPtr instance, float volume)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetBalance_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000795 RID: 1941 RVA: 0x00027B60 File Offset: 0x00025D60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059056, XrefRangeEnd = 1059058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetLooping(IntPtr instance, bool looping)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref looping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000796 RID: 1942 RVA: 0x00027BB8 File Offset: 0x00025DB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059058, XrefRangeEnd = 1059060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool HasVideo(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasVideo_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000797 RID: 1943 RVA: 0x00027C0C File Offset: 0x00025E0C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1059062, RefRangeEnd = 1059063, XrefRangeStart = 1059060, XrefRangeEnd = 1059062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool HasAudio(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasAudio_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000798 RID: 1944 RVA: 0x00027C60 File Offset: 0x00025E60
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059065, RefRangeEnd = 1059067, XrefRangeStart = 1059063, XrefRangeEnd = 1059065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetWidth(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetWidth_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000799 RID: 1945 RVA: 0x00027CB4 File Offset: 0x00025EB4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059069, RefRangeEnd = 1059071, XrefRangeStart = 1059067, XrefRangeEnd = 1059069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetHeight(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetHeight_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079A RID: 1946 RVA: 0x00027D08 File Offset: 0x00025F08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059071, XrefRangeEnd = 1059073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetFrameRate(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetFrameRate_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079B RID: 1947 RVA: 0x00027D5C File Offset: 0x00025F5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059073, XrefRangeEnd = 1059075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static StereoPacking GetStereoPacking(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079C RID: 1948 RVA: 0x00027DB0 File Offset: 0x00025FB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059075, XrefRangeEnd = 1059077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double GetDuration(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079D RID: 1949 RVA: 0x00027E04 File Offset: 0x00026004
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059077, XrefRangeEnd = 1059079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsPlaybackStalled(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsPlaybackStalled_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079E RID: 1950 RVA: 0x00027E58 File Offset: 0x00026058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059079, XrefRangeEnd = 1059081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool HasMetaData(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasMetaData_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600079F RID: 1951 RVA: 0x00027EAC File Offset: 0x000260AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059081, XrefRangeEnd = 1059083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool CanPlay(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_CanPlay_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A0 RID: 1952 RVA: 0x00027F00 File Offset: 0x00026100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059083, XrefRangeEnd = 1059085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsSeeking(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsSeeking_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A1 RID: 1953 RVA: 0x00027F54 File Offset: 0x00026154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059085, XrefRangeEnd = 1059087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsPlaying(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsPlaying_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A2 RID: 1954 RVA: 0x00027FA8 File Offset: 0x000261A8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059089, RefRangeEnd = 1059091, XrefRangeStart = 1059087, XrefRangeEnd = 1059089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsFinished(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsFinished_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A3 RID: 1955 RVA: 0x00027FFC File Offset: 0x000261FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059091, XrefRangeEnd = 1059093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsBuffering(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsBuffering_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A4 RID: 1956 RVA: 0x00028050 File Offset: 0x00026250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059093, XrefRangeEnd = 1059095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double GetCurrentTime(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTime_Public_Static_Double_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A5 RID: 1957 RVA: 0x000280A4 File Offset: 0x000262A4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059097, RefRangeEnd = 1059099, XrefRangeStart = 1059095, XrefRangeEnd = 1059097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetCurrentTime(IntPtr instance, double time, bool fast)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fast;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetCurrentTime_Public_Static_Void_IntPtr_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A6 RID: 1958 RVA: 0x00028110 File Offset: 0x00026310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059099, XrefRangeEnd = 1059101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetPlaybackRate(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007A7 RID: 1959 RVA: 0x00028164 File Offset: 0x00026364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059101, XrefRangeEnd = 1059103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetPlaybackRate(IntPtr instance, float rate)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007A8 RID: 1960 RVA: 0x000281BC File Offset: 0x000263BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059103, XrefRangeEnd = 1059105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void StartExtractFrame(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_StartExtractFrame_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007A9 RID: 1961 RVA: 0x00028204 File Offset: 0x00026404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059105, XrefRangeEnd = 1059107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void WaitForExtract(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_WaitForExtract_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007AA RID: 1962 RVA: 0x0002824C File Offset: 0x0002644C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059107, XrefRangeEnd = 1059109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Update(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007AB RID: 1963 RVA: 0x00028294 File Offset: 0x00026494
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059109, XrefRangeEnd = 1059111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void EndUpdate(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndUpdate_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007AC RID: 1964 RVA: 0x000282DC File Offset: 0x000264DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059111, XrefRangeEnd = 1059113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetTexturePointer(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTexturePointer_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007AD RID: 1965 RVA: 0x00028330 File Offset: 0x00026530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059113, XrefRangeEnd = 1059115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetTextureFormat(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureFormat_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007AE RID: 1966 RVA: 0x00028384 File Offset: 0x00026584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059115, XrefRangeEnd = 1059117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsTextureTopDown(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTextureTopDown_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007AF RID: 1967 RVA: 0x000283D8 File Offset: 0x000265D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059117, XrefRangeEnd = 1059119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsTextureSampleLinear(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTextureSampleLinear_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B0 RID: 1968 RVA: 0x0002842C File Offset: 0x0002662C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059121, RefRangeEnd = 1059123, XrefRangeStart = 1059119, XrefRangeEnd = 1059121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetTextureFrameCount(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureFrameCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B1 RID: 1969 RVA: 0x00028480 File Offset: 0x00026680
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059123, XrefRangeEnd = 1059125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static long GetTextureTimeStamp(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Static_Int64_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B2 RID: 1970 RVA: 0x000284D4 File Offset: 0x000266D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059125, XrefRangeEnd = 1059127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetTexturePixelAspectRatio(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B3 RID: 1971 RVA: 0x00028528 File Offset: 0x00026728
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059127, XrefRangeEnd = 1059129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetRenderEventFunc()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007B4 RID: 1972 RVA: 0x0002856C File Offset: 0x0002676C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059129, XrefRangeEnd = 1059131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GrabAudio(IntPtr instance, Il2CppStructArray<float> buffer, int sampleCount, int channelCount)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GrabAudio_Public_Static_Int32_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007B5 RID: 1973 RVA: 0x00028600 File Offset: 0x00026800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059131, XrefRangeEnd = 1059133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetAudioBufferedSampleCount(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B6 RID: 1974 RVA: 0x00028654 File Offset: 0x00026854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059133, XrefRangeEnd = 1059135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetAudioChannelCount(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioChannelCount_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B7 RID: 1975 RVA: 0x000286A8 File Offset: 0x000268A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059135, XrefRangeEnd = 1059137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetAudioChannelMask(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioChannelMask_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060007B8 RID: 1976 RVA: 0x000286FC File Offset: 0x000268FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059137, XrefRangeEnd = 1059139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int SetAudioChannelMode(IntPtr instance, int audio360ChannelMode)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audio360ChannelMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioChannelMode_Public_Static_Int32_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007B9 RID: 1977 RVA: 0x00028764 File Offset: 0x00026964
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059141, RefRangeEnd = 1059143, XrefRangeStart = 1059139, XrefRangeEnd = 1059141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetHeadOrientation(IntPtr instance, float x, float y, float z, float w)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetHeadOrientation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007BA RID: 1978 RVA: 0x000287F8 File Offset: 0x000269F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059145, RefRangeEnd = 1059147, XrefRangeStart = 1059143, XrefRangeEnd = 1059145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioFocusEnabled(IntPtr instance, bool enabled)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007BB RID: 1979 RVA: 0x00028850 File Offset: 0x00026A50
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059149, RefRangeEnd = 1059151, XrefRangeStart = 1059147, XrefRangeEnd = 1059149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioFocusProps(IntPtr instance, float offFocusLevel, float widthDegrees)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offFocusLevel;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthDegrees;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusProps_Public_Static_Void_IntPtr_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007BC RID: 1980 RVA: 0x000288BC File Offset: 0x00026ABC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1059153, RefRangeEnd = 1059155, XrefRangeStart = 1059151, XrefRangeEnd = 1059153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioFocusRotation(IntPtr instance, float x, float y, float z, float w)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref x;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref y;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref z;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref w;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007BD RID: 1981 RVA: 0x00028950 File Offset: 0x00026B50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059155, XrefRangeEnd = 1059157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetBufferedFramesState(IntPtr playerInstance, ref BufferedFramesState state)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetBufferedFramesState_Public_Static_Boolean_IntPtr_byref_BufferedFramesState_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007BE RID: 1982 RVA: 0x000289B8 File Offset: 0x00026BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059157, XrefRangeEnd = 1059159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool LockTextureFrame(IntPtr instance, BufferedFrameSelectionMode mode, long time, ref TextureFrame textureFrame, bool ignorePreroll)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref time;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &textureFrame;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignorePreroll;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_LockTextureFrame_Public_Static_Boolean_IntPtr_BufferedFrameSelectionMode_Int64_byref_TextureFrame_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060007BF RID: 1983 RVA: 0x00028A58 File Offset: 0x00026C58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059159, XrefRangeEnd = 1059161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void UnlockTextureFrame(IntPtr instance, ref TextureFrame textureFrame)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &textureFrame;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_UnlockTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C0 RID: 1984 RVA: 0x00028AB4 File Offset: 0x00026CB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059161, XrefRangeEnd = 1059163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void ReleaseTextureFrame(IntPtr instance, ref TextureFrame textureFrame)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &textureFrame;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_ReleaseTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060007C1 RID: 1985 RVA: 0x00028B10 File Offset: 0x00026D10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059163, XrefRangeEnd = 1059165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void FlushFrameBuffering(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsMediaPlayer.Native.NativeMethodInfoPtr_FlushFrameBuffering_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060007C2 RID: 1986 RVA: 0x00028B58 File Offset: 0x00026D58
			// Note: this type is marked as 'beforefieldinit'.
			static Native()
			{
				Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsMediaPlayer>.NativeClassPtr, "Native");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664254);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664255);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664256);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664257);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664258);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664259);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664260);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_Init_Public_Static_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664261);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_Deinit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664262);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersion_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664263);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664264);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_BeginOpenSource_Public_Static_IntPtr_IntPtr_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664265);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndOpenSource_Public_Static_IntPtr_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664266);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_OpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_Il2CppStructArray_1_Byte_UInt64_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664267);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_StartOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_VideoApi_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664268);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_AddChunkToSourceBuffer_Public_Static_Boolean_IntPtr_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664269);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664270);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_CloseSource_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664271);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPlayerDescription_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664272);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetCustomMovParserEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664273);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetHapNotchLCEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664274);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetFrameBufferingEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664275);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetStereoDetectEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664276);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetTextTrackSupportEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664277);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioDelayEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664278);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetFacebookAudio360SupportEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664279);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetDecoderHints_Public_Static_Void_IntPtr_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664280);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetDecoderPerformance_Public_Static_Boolean_IntPtr_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664281);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664282);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Static_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664283);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664284);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664285);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetMuted_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664286);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetVolume_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664287);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetBalance_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664288);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664289);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasVideo_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664290);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasAudio_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664291);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetWidth_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664292);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetHeight_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664293);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetFrameRate_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664294);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664295);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664296);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsPlaybackStalled_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664297);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_HasMetaData_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664298);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_CanPlay_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664299);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsSeeking_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664300);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsPlaying_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664301);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsFinished_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664302);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsBuffering_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664303);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTime_Public_Static_Double_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664304);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetCurrentTime_Public_Static_Void_IntPtr_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664305);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664306);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664307);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_StartExtractFrame_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664308);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_WaitForExtract_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664309);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664310);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_EndUpdate_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664311);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTexturePointer_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664312);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureFormat_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664313);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTextureTopDown_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664314);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_IsTextureSampleLinear_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664315);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureFrameCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664316);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Static_Int64_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664317);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664318);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664319);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GrabAudio_Public_Static_Int32_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664320);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664321);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioChannelCount_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664322);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetAudioChannelMask_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664323);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioChannelMode_Public_Static_Int32_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664324);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetHeadOrientation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664325);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664326);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusProps_Public_Static_Void_IntPtr_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664327);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664328);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_GetBufferedFramesState_Public_Static_Boolean_IntPtr_byref_BufferedFramesState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664329);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_LockTextureFrame_Public_Static_Boolean_IntPtr_BufferedFrameSelectionMode_Int64_byref_TextureFrame_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664330);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_UnlockTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664331);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_ReleaseTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664332);
				WindowsMediaPlayer.Native.NativeMethodInfoPtr_FlushFrameBuffering_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, 100664333);
			}

			// Token: 0x060007C3 RID: 1987 RVA: 0x000291C3 File Offset: 0x000273C3
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WindowsMediaPlayer.Native>.NativeClassPtr, ref this));
			}

			// Token: 0x040006D0 RID: 1744
			private static readonly IntPtr NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0;

			// Token: 0x040006D1 RID: 1745
			private static readonly IntPtr NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0;

			// Token: 0x040006D2 RID: 1746
			private static readonly IntPtr NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0;

			// Token: 0x040006D3 RID: 1747
			private static readonly IntPtr NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0;

			// Token: 0x040006D4 RID: 1748
			private static readonly IntPtr NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006D5 RID: 1749
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0;

			// Token: 0x040006D6 RID: 1750
			private static readonly IntPtr NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0;

			// Token: 0x040006D7 RID: 1751
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Boolean_Boolean_0;

			// Token: 0x040006D8 RID: 1752
			private static readonly IntPtr NativeMethodInfoPtr_Deinit_Public_Static_Void_0;

			// Token: 0x040006D9 RID: 1753
			private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersion_Public_Static_IntPtr_0;

			// Token: 0x040006DA RID: 1754
			private static readonly IntPtr NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0;

			// Token: 0x040006DB RID: 1755
			private static readonly IntPtr NativeMethodInfoPtr_BeginOpenSource_Public_Static_IntPtr_IntPtr_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_Int32_0;

			// Token: 0x040006DC RID: 1756
			private static readonly IntPtr NativeMethodInfoPtr_EndOpenSource_Public_Static_IntPtr_IntPtr_String_0;

			// Token: 0x040006DD RID: 1757
			private static readonly IntPtr NativeMethodInfoPtr_OpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_Il2CppStructArray_1_Byte_UInt64_VideoApi_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0;

			// Token: 0x040006DE RID: 1758
			private static readonly IntPtr NativeMethodInfoPtr_StartOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_VideoApi_UInt64_0;

			// Token: 0x040006DF RID: 1759
			private static readonly IntPtr NativeMethodInfoPtr_AddChunkToSourceBuffer_Public_Static_Boolean_IntPtr_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

			// Token: 0x040006E0 RID: 1760
			private static readonly IntPtr NativeMethodInfoPtr_EndOpenSourceFromBuffer_Public_Static_IntPtr_IntPtr_AudioOutput_Boolean_Boolean_Boolean_Boolean_Boolean_String_Int32_Il2CppStructArray_1_IntPtr_UInt32_0;

			// Token: 0x040006E1 RID: 1761
			private static readonly IntPtr NativeMethodInfoPtr_CloseSource_Public_Static_Void_IntPtr_0;

			// Token: 0x040006E2 RID: 1762
			private static readonly IntPtr NativeMethodInfoPtr_GetPlayerDescription_Public_Static_IntPtr_IntPtr_0;

			// Token: 0x040006E3 RID: 1763
			private static readonly IntPtr NativeMethodInfoPtr_SetCustomMovParserEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006E4 RID: 1764
			private static readonly IntPtr NativeMethodInfoPtr_SetHapNotchLCEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006E5 RID: 1765
			private static readonly IntPtr NativeMethodInfoPtr_SetFrameBufferingEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_0;

			// Token: 0x040006E6 RID: 1766
			private static readonly IntPtr NativeMethodInfoPtr_SetStereoDetectEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006E7 RID: 1767
			private static readonly IntPtr NativeMethodInfoPtr_SetTextTrackSupportEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006E8 RID: 1768
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioDelayEnabled_Public_Static_Void_IntPtr_Boolean_Boolean_Double_0;

			// Token: 0x040006E9 RID: 1769
			private static readonly IntPtr NativeMethodInfoPtr_SetFacebookAudio360SupportEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006EA RID: 1770
			private static readonly IntPtr NativeMethodInfoPtr_SetDecoderHints_Public_Static_Void_IntPtr_Int32_Int32_0;

			// Token: 0x040006EB RID: 1771
			private static readonly IntPtr NativeMethodInfoPtr_GetDecoderPerformance_Public_Static_Boolean_IntPtr_byref_Int32_byref_Int32_byref_Int32_0;

			// Token: 0x040006EC RID: 1772
			private static readonly IntPtr NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0;

			// Token: 0x040006ED RID: 1773
			private static readonly IntPtr NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Static_Int64_IntPtr_0;

			// Token: 0x040006EE RID: 1774
			private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0;

			// Token: 0x040006EF RID: 1775
			private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0;

			// Token: 0x040006F0 RID: 1776
			private static readonly IntPtr NativeMethodInfoPtr_SetMuted_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006F1 RID: 1777
			private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x040006F2 RID: 1778
			private static readonly IntPtr NativeMethodInfoPtr_SetBalance_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x040006F3 RID: 1779
			private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x040006F4 RID: 1780
			private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006F5 RID: 1781
			private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006F6 RID: 1782
			private static readonly IntPtr NativeMethodInfoPtr_GetWidth_Public_Static_Int32_IntPtr_0;

			// Token: 0x040006F7 RID: 1783
			private static readonly IntPtr NativeMethodInfoPtr_GetHeight_Public_Static_Int32_IntPtr_0;

			// Token: 0x040006F8 RID: 1784
			private static readonly IntPtr NativeMethodInfoPtr_GetFrameRate_Public_Static_Single_IntPtr_0;

			// Token: 0x040006F9 RID: 1785
			private static readonly IntPtr NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0;

			// Token: 0x040006FA RID: 1786
			private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0;

			// Token: 0x040006FB RID: 1787
			private static readonly IntPtr NativeMethodInfoPtr_IsPlaybackStalled_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006FC RID: 1788
			private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006FD RID: 1789
			private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006FE RID: 1790
			private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Static_Boolean_IntPtr_0;

			// Token: 0x040006FF RID: 1791
			private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Static_Boolean_IntPtr_0;

			// Token: 0x04000700 RID: 1792
			private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Static_Boolean_IntPtr_0;

			// Token: 0x04000701 RID: 1793
			private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Static_Boolean_IntPtr_0;

			// Token: 0x04000702 RID: 1794
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Static_Double_IntPtr_0;

			// Token: 0x04000703 RID: 1795
			private static readonly IntPtr NativeMethodInfoPtr_SetCurrentTime_Public_Static_Void_IntPtr_Double_Boolean_0;

			// Token: 0x04000704 RID: 1796
			private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0;

			// Token: 0x04000705 RID: 1797
			private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x04000706 RID: 1798
			private static readonly IntPtr NativeMethodInfoPtr_StartExtractFrame_Public_Static_Void_IntPtr_0;

			// Token: 0x04000707 RID: 1799
			private static readonly IntPtr NativeMethodInfoPtr_WaitForExtract_Public_Static_Void_IntPtr_0;

			// Token: 0x04000708 RID: 1800
			private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0;

			// Token: 0x04000709 RID: 1801
			private static readonly IntPtr NativeMethodInfoPtr_EndUpdate_Public_Static_Void_IntPtr_0;

			// Token: 0x0400070A RID: 1802
			private static readonly IntPtr NativeMethodInfoPtr_GetTexturePointer_Public_Static_IntPtr_IntPtr_0;

			// Token: 0x0400070B RID: 1803
			private static readonly IntPtr NativeMethodInfoPtr_GetTextureFormat_Public_Static_Int32_IntPtr_0;

			// Token: 0x0400070C RID: 1804
			private static readonly IntPtr NativeMethodInfoPtr_IsTextureTopDown_Public_Static_Boolean_IntPtr_0;

			// Token: 0x0400070D RID: 1805
			private static readonly IntPtr NativeMethodInfoPtr_IsTextureSampleLinear_Public_Static_Boolean_IntPtr_0;

			// Token: 0x0400070E RID: 1806
			private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Static_Int32_IntPtr_0;

			// Token: 0x0400070F RID: 1807
			private static readonly IntPtr NativeMethodInfoPtr_GetTextureTimeStamp_Public_Static_Int64_IntPtr_0;

			// Token: 0x04000710 RID: 1808
			private static readonly IntPtr NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Static_Single_IntPtr_0;

			// Token: 0x04000711 RID: 1809
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0;

			// Token: 0x04000712 RID: 1810
			private static readonly IntPtr NativeMethodInfoPtr_GrabAudio_Public_Static_Int32_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_0;

			// Token: 0x04000713 RID: 1811
			private static readonly IntPtr NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Static_Int32_IntPtr_0;

			// Token: 0x04000714 RID: 1812
			private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelCount_Public_Static_Int32_IntPtr_0;

			// Token: 0x04000715 RID: 1813
			private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelMask_Public_Static_Int32_IntPtr_0;

			// Token: 0x04000716 RID: 1814
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioChannelMode_Public_Static_Int32_IntPtr_Int32_0;

			// Token: 0x04000717 RID: 1815
			private static readonly IntPtr NativeMethodInfoPtr_SetHeadOrientation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0;

			// Token: 0x04000718 RID: 1816
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x04000719 RID: 1817
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusProps_Public_Static_Void_IntPtr_Single_Single_0;

			// Token: 0x0400071A RID: 1818
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusRotation_Public_Static_Void_IntPtr_Single_Single_Single_Single_0;

			// Token: 0x0400071B RID: 1819
			private static readonly IntPtr NativeMethodInfoPtr_GetBufferedFramesState_Public_Static_Boolean_IntPtr_byref_BufferedFramesState_0;

			// Token: 0x0400071C RID: 1820
			private static readonly IntPtr NativeMethodInfoPtr_LockTextureFrame_Public_Static_Boolean_IntPtr_BufferedFrameSelectionMode_Int64_byref_TextureFrame_Boolean_0;

			// Token: 0x0400071D RID: 1821
			private static readonly IntPtr NativeMethodInfoPtr_UnlockTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0;

			// Token: 0x0400071E RID: 1822
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseTextureFrame_Public_Static_Void_IntPtr_byref_TextureFrame_0;

			// Token: 0x0400071F RID: 1823
			private static readonly IntPtr NativeMethodInfoPtr_FlushFrameBuffering_Public_Static_Void_IntPtr_0;

			// Token: 0x02000067 RID: 103
			public enum TimeRangeTypes
			{
				// Token: 0x04000721 RID: 1825
				Seekable,
				// Token: 0x04000722 RID: 1826
				Buffered
			}

			// Token: 0x02000068 RID: 104
			public enum RenderThreadEvent
			{
				// Token: 0x04000724 RID: 1828
				BeginRender,
				// Token: 0x04000725 RID: 1829
				UpdateAllTextures,
				// Token: 0x04000726 RID: 1830
				FreeTextures,
				// Token: 0x04000727 RID: 1831
				WaitForNewFrame
			}
		}
	}
}
