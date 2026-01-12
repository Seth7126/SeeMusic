using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x0200006B RID: 107
	public sealed class WindowsRtMediaPlayer : BaseMediaPlayer
	{
		// Token: 0x060007D6 RID: 2006 RVA: 0x00029744 File Offset: 0x00027944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060173, XrefRangeEnd = 1060196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsRtMediaPlayer(MediaPlayer.OptionsWindows options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D7 RID: 2007 RVA: 0x000297A8 File Offset: 0x000279A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060196, XrefRangeEnd = 1060219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WindowsRtMediaPlayer(MediaPlayer.OptionsWindowsUWP options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007D8 RID: 2008 RVA: 0x0002980C File Offset: 0x00027A0C
		[CallerCount(0)]
		public unsafe override bool CanPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002985C File Offset: 0x00027A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060219, XrefRangeEnd = 1060239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x000298A0 File Offset: 0x00027AA0
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool PlayerSupportsLinearColorSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x000298F0 File Offset: 0x00027AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060239, XrefRangeEnd = 1060241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double GetCurrentTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00029940 File Offset: 0x00027B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060241, XrefRangeEnd = 1060242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override double GetDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00029990 File Offset: 0x00027B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060242, XrefRangeEnd = 1060244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetPlaybackRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x000299E0 File Offset: 0x00027BE0
		[CallerCount(0)]
		public unsafe override Texture GetTexture(int index = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x060007DF RID: 2015 RVA: 0x00029A48 File Offset: 0x00027C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060244, XrefRangeEnd = 1060248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetTextureCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E0 RID: 2016 RVA: 0x00029A98 File Offset: 0x00027C98
		[CallerCount(0)]
		public unsafe override int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x00029AE8 File Offset: 0x00027CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060248, XrefRangeEnd = 1060250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override StereoPacking InternalGetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x00029B38 File Offset: 0x00027D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060250, XrefRangeEnd = 1060254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x00029B84 File Offset: 0x00027D84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060254, XrefRangeEnd = 1060256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetExpectedVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x00029BD0 File Offset: 0x00027DD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060256, XrefRangeEnd = 1060258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetVideoFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x00029C20 File Offset: 0x00027E20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060258, XrefRangeEnd = 1060262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x00029C70 File Offset: 0x00027E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060262, XrefRangeEnd = 1060266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetVideoHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00029CC0 File Offset: 0x00027EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060266, XrefRangeEnd = 1060268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00029D10 File Offset: 0x00027F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060268, XrefRangeEnd = 1060270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetBalance(float balance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref balance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00029D64 File Offset: 0x00027F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060270, XrefRangeEnd = 1060272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float GetBalance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00029DB4 File Offset: 0x00027FB4
		[CallerCount(0)]
		public unsafe override bool HasAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00029E04 File Offset: 0x00028004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060272, XrefRangeEnd = 1060273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasMetaData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00029E54 File Offset: 0x00028054
		[CallerCount(0)]
		public unsafe override bool HasVideo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00029EA4 File Offset: 0x000280A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060273, XrefRangeEnd = 1060274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsBuffering()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00029EF4 File Offset: 0x000280F4
		[CallerCount(0)]
		public unsafe override bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00029F44 File Offset: 0x00028144
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060274, XrefRangeEnd = 1060276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsLooping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00029F94 File Offset: 0x00028194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060276, XrefRangeEnd = 1060278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00029FE4 File Offset: 0x000281E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060278, XrefRangeEnd = 1060279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x0002A034 File Offset: 0x00028234
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060279, XrefRangeEnd = 1060280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x0002A084 File Offset: 0x00028284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060280, XrefRangeEnd = 1060281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSeeking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002A0D4 File Offset: 0x000282D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060281, XrefRangeEnd = 1060283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void MuteAudio(bool bMuted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bMuted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x0002A128 File Offset: 0x00028328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060283, XrefRangeEnd = 1060297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x0002A1F4 File Offset: 0x000283F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060297, XrefRangeEnd = 1060300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x0002A238 File Offset: 0x00028438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060300, XrefRangeEnd = 1060302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x0002A27C File Offset: 0x0002847C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060302, XrefRangeEnd = 1060304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0002A2C0 File Offset: 0x000284C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x0002A304 File Offset: 0x00028504
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060343, RefRangeEnd = 1060344, XrefRangeStart = 1060304, XrefRangeEnd = 1060343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update_Textures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Update_Textures_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0002A348 File Offset: 0x00028548
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x0002A3A0 File Offset: 0x000285A0
		public unsafe AuthData AuthenticationData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_get_AuthenticationData_Public_get_AuthData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AuthData>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060344, XrefRangeEnd = 1060346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_set_AuthenticationData_Public_set_Void_AuthData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x0002A3FC File Offset: 0x000285FC
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0002A44C File Offset: 0x0002864C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060346, XrefRangeEnd = 1060348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Seek(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0002A4A0 File Offset: 0x000286A0
		[CallerCount(0)]
		public unsafe override void SeekFast(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0002A4F4 File Offset: 0x000286F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060348, XrefRangeEnd = 1060350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetLooping(bool bLooping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bLooping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0002A548 File Offset: 0x00028748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060350, XrefRangeEnd = 1060352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetPlaybackRate(float rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0002A59C File Offset: 0x0002879C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060352, XrefRangeEnd = 1060354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0002A5F0 File Offset: 0x000287F0
		[CallerCount(0)]
		public unsafe override void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x0002A634 File Offset: 0x00028834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060354, XrefRangeEnd = 1060359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimeRanges()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0002A678 File Offset: 0x00028878
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1060365, RefRangeEnd = 1060369, XrefRangeStart = 1060359, XrefRangeEnd = 1060365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimeRange(ref Il2CppStructArray<TimeRange> range, WindowsRtMediaPlayer.Native.TimeRangeTypes timeRangeType)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x0002A6E8 File Offset: 0x000288E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060369, XrefRangeEnd = 1060375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DateTime GetProgramDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0002A738 File Offset: 0x00028938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060375, XrefRangeEnd = 1060441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x0002A77C File Offset: 0x0002897C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060441, XrefRangeEnd = 1060445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetKeyServerAuthToken(string token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x0002A7D8 File Offset: 0x000289D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060445, XrefRangeEnd = 1060449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetOverrideDecryptionKey(Il2CppStructArray<byte> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x0002A834 File Offset: 0x00028A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060449, XrefRangeEnd = 1060451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x0002A8AC File Offset: 0x00028AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060451, XrefRangeEnd = 1060453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTracks(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x0002A910 File Offset: 0x00028B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060453, XrefRangeEnd = 1060455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int InternalGetTrackCount(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002A974 File Offset: 0x00028B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060455, XrefRangeEnd = 1060483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackBase>(intPtr3) : null;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0002AA04 File Offset: 0x00028C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060483, XrefRangeEnd = 1060485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool InternalIsChangedTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002AA54 File Offset: 0x00028C54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060485, XrefRangeEnd = 1060494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string InternalGetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0002AAA0 File Offset: 0x00028CA0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060534, RefRangeEnd = 1060536, XrefRangeStart = 1060494, XrefRangeEnd = 1060534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool InitialisePlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0002AAE4 File Offset: 0x00028CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060540, RefRangeEnd = 1060541, XrefRangeStart = 1060536, XrefRangeEnd = 1060540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeinitPlatform()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0002AB18 File Offset: 0x00028D18
		// Note: this type is marked as 'beforefieldinit'.
		static WindowsRtMediaPlayer()
		{
			Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "WindowsRtMediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr);
			WindowsRtMediaPlayer.NativeFieldInfoPtr__isMediaLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_isMediaLoaded");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__use10BitTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_use10BitTextures");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__useLowLiveLatency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_useLowLiveLatency");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__nextAuthData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_nextAuthData");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__isInitialised = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_isInitialised");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_version");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__frameTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_frameTimeStamp");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__playerInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_playerInstance");
			WindowsRtMediaPlayer.NativeFieldInfoPtr__eyeTextures = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "_eyeTextures");
			WindowsRtMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664344);
			WindowsRtMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664345);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664346);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664347);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664348);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664349);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664350);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664351);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664352);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664353);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664354);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664355);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664356);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664357);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664358);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664359);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664360);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664361);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664362);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664363);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664364);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664365);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664366);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664367);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664368);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664369);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664370);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664371);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664372);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664373);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664374);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664375);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664376);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Pause_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664377);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Play_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664378);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Render_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664379);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Update_Textures_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664380);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_get_AuthenticationData_Public_get_AuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664381);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_set_AuthenticationData_Public_set_Void_AuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664382);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664383);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664384);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664385);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664386);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664387);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664388);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Stop_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664389);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664390);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664391);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664392);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_Update_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664393);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664394);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664395);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664396);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664397);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664398);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664399);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664400);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664401);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664402);
			WindowsRtMediaPlayer.NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, 100664403);
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x000228C8 File Offset: 0x00020AC8
		public WindowsRtMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0002B0AC File Offset: 0x000292AC
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0002B0D4 File Offset: 0x000292D4
		public unsafe bool _isMediaLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__isMediaLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__isMediaLoaded)) = value;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0002B0F8 File Offset: 0x000292F8
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0002B120 File Offset: 0x00029320
		public unsafe bool _use10BitTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__use10BitTextures);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__use10BitTextures)) = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0002B144 File Offset: 0x00029344
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0002B16C File Offset: 0x0002936C
		public unsafe bool _useLowLiveLatency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__useLowLiveLatency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__useLowLiveLatency)) = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0002B190 File Offset: 0x00029390
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0002B1C4 File Offset: 0x000293C4
		public unsafe AuthData _nextAuthData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__nextAuthData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AuthData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__nextAuthData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0002B1EC File Offset: 0x000293EC
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x0002B20A File Offset: 0x0002940A
		public unsafe static bool _isInitialised
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(WindowsRtMediaPlayer.NativeFieldInfoPtr__isInitialised, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsRtMediaPlayer.NativeFieldInfoPtr__isInitialised, (void*)(&value));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0002B21C File Offset: 0x0002941C
		// (set) Token: 0x0600081F RID: 2079 RVA: 0x0002B23C File Offset: 0x0002943C
		public unsafe static string _version
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(WindowsRtMediaPlayer.NativeFieldInfoPtr__version, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(WindowsRtMediaPlayer.NativeFieldInfoPtr__version, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0002B254 File Offset: 0x00029454
		// (set) Token: 0x06000821 RID: 2081 RVA: 0x0002B27C File Offset: 0x0002947C
		public unsafe ulong _frameTimeStamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__frameTimeStamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__frameTimeStamp)) = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0002B2A0 File Offset: 0x000294A0
		// (set) Token: 0x06000823 RID: 2083 RVA: 0x0002B2C8 File Offset: 0x000294C8
		public unsafe IntPtr _playerInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__playerInstance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__playerInstance)) = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0002B2EC File Offset: 0x000294EC
		// (set) Token: 0x06000825 RID: 2085 RVA: 0x0002B320 File Offset: 0x00029520
		public unsafe Il2CppReferenceArray<WindowsRtMediaPlayer.EyeTexture> _eyeTextures
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__eyeTextures);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<WindowsRtMediaPlayer.EyeTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.NativeFieldInfoPtr__eyeTextures), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400073D RID: 1853
		private static readonly IntPtr NativeFieldInfoPtr__isMediaLoaded;

		// Token: 0x0400073E RID: 1854
		private static readonly IntPtr NativeFieldInfoPtr__use10BitTextures;

		// Token: 0x0400073F RID: 1855
		private static readonly IntPtr NativeFieldInfoPtr__useLowLiveLatency;

		// Token: 0x04000740 RID: 1856
		private static readonly IntPtr NativeFieldInfoPtr__nextAuthData;

		// Token: 0x04000741 RID: 1857
		private static readonly IntPtr NativeFieldInfoPtr__isInitialised;

		// Token: 0x04000742 RID: 1858
		private static readonly IntPtr NativeFieldInfoPtr__version;

		// Token: 0x04000743 RID: 1859
		private static readonly IntPtr NativeFieldInfoPtr__frameTimeStamp;

		// Token: 0x04000744 RID: 1860
		private static readonly IntPtr NativeFieldInfoPtr__playerInstance;

		// Token: 0x04000745 RID: 1861
		private static readonly IntPtr NativeFieldInfoPtr__eyeTextures;

		// Token: 0x04000746 RID: 1862
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsWindows_0;

		// Token: 0x04000747 RID: 1863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsWindowsUWP_0;

		// Token: 0x04000748 RID: 1864
		private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Virtual_Boolean_0;

		// Token: 0x04000749 RID: 1865
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400074A RID: 1866
		private static readonly IntPtr NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_Boolean_0;

		// Token: 0x0400074B RID: 1867
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Virtual_Double_0;

		// Token: 0x0400074C RID: 1868
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Virtual_Double_0;

		// Token: 0x0400074D RID: 1869
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Virtual_Single_0;

		// Token: 0x0400074E RID: 1870
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Virtual_Texture_Int32_0;

		// Token: 0x0400074F RID: 1871
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureCount_Public_Virtual_Int32_0;

		// Token: 0x04000750 RID: 1872
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Virtual_Int32_0;

		// Token: 0x04000751 RID: 1873
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Virtual_StereoPacking_0;

		// Token: 0x04000752 RID: 1874
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Virtual_String_0;

		// Token: 0x04000753 RID: 1875
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedVersion_Public_Virtual_String_0;

		// Token: 0x04000754 RID: 1876
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFrameRate_Public_Virtual_Single_0;

		// Token: 0x04000755 RID: 1877
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Public_Virtual_Int32_0;

		// Token: 0x04000756 RID: 1878
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoHeight_Public_Virtual_Int32_0;

		// Token: 0x04000757 RID: 1879
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Virtual_Single_0;

		// Token: 0x04000758 RID: 1880
		private static readonly IntPtr NativeMethodInfoPtr_SetBalance_Public_Virtual_Void_Single_0;

		// Token: 0x04000759 RID: 1881
		private static readonly IntPtr NativeMethodInfoPtr_GetBalance_Public_Virtual_Single_0;

		// Token: 0x0400075A RID: 1882
		private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Virtual_Boolean_0;

		// Token: 0x0400075B RID: 1883
		private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Virtual_Boolean_0;

		// Token: 0x0400075C RID: 1884
		private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Virtual_Boolean_0;

		// Token: 0x0400075D RID: 1885
		private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Virtual_Boolean_0;

		// Token: 0x0400075E RID: 1886
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Virtual_Boolean_0;

		// Token: 0x0400075F RID: 1887
		private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Virtual_Boolean_0;

		// Token: 0x04000760 RID: 1888
		private static readonly IntPtr NativeMethodInfoPtr_IsMuted_Public_Virtual_Boolean_0;

		// Token: 0x04000761 RID: 1889
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Virtual_Boolean_0;

		// Token: 0x04000762 RID: 1890
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Virtual_Boolean_0;

		// Token: 0x04000763 RID: 1891
		private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Virtual_Boolean_0;

		// Token: 0x04000764 RID: 1892
		private static readonly IntPtr NativeMethodInfoPtr_MuteAudio_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000765 RID: 1893
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Virtual_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0;

		// Token: 0x04000766 RID: 1894
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Virtual_Void_0;

		// Token: 0x04000767 RID: 1895
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Void_0;

		// Token: 0x04000768 RID: 1896
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Void_0;

		// Token: 0x04000769 RID: 1897
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Virtual_Void_0;

		// Token: 0x0400076A RID: 1898
		private static readonly IntPtr NativeMethodInfoPtr_Update_Textures_Private_Void_0;

		// Token: 0x0400076B RID: 1899
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthenticationData_Public_get_AuthData_0;

		// Token: 0x0400076C RID: 1900
		private static readonly IntPtr NativeMethodInfoPtr_set_AuthenticationData_Public_set_Void_AuthData_0;

		// Token: 0x0400076D RID: 1901
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Virtual_Boolean_0;

		// Token: 0x0400076E RID: 1902
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Virtual_Void_Double_0;

		// Token: 0x0400076F RID: 1903
		private static readonly IntPtr NativeMethodInfoPtr_SeekFast_Public_Virtual_Void_Double_0;

		// Token: 0x04000770 RID: 1904
		private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Virtual_Void_Boolean_0;

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Virtual_Void_Single_0;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Virtual_Void_Single_0;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Void_0;

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeRanges_Private_Void_0;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimeRange_Private_Void_byref_Il2CppStructArray_1_TimeRange_TimeRangeTypes_0;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_DateTime_0;

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_0;

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_Void_String_0;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Virtual_Boolean_TrackType_Int32_0;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Virtual_Boolean_TrackType_0;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackCount_Internal_Virtual_Int32_TrackType_0;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Virtual_TrackBase_TrackType_Int32_byref_Boolean_0;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Virtual_Boolean_0;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Virtual_String_0;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeMethodInfoPtr_InitialisePlatform_Public_Static_Boolean_0;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeMethodInfoPtr_DeinitPlatform_Public_Static_Void_0;

		// Token: 0x0200006C RID: 108
		[StructLayout(2)]
		public struct Native
		{
			// Token: 0x06000826 RID: 2086 RVA: 0x0002B348 File Offset: 0x00029548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059981, XrefRangeEnd = 1059983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000827 RID: 2087 RVA: 0x0002B3B0 File Offset: 0x000295B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059983, XrefRangeEnd = 1059985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000828 RID: 2088 RVA: 0x0002B418 File Offset: 0x00029618
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059985, XrefRangeEnd = 1059992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000829 RID: 2089 RVA: 0x0002B510 File Offset: 0x00029710
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059992, XrefRangeEnd = 1059994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600082A RID: 2090 RVA: 0x0002B58C File Offset: 0x0002978C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059994, XrefRangeEnd = 1059996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsChangedTextCue(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600082B RID: 2091 RVA: 0x0002B5E0 File Offset: 0x000297E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059996, XrefRangeEnd = 1059998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetCurrentTextCue(IntPtr instance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref instance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600082C RID: 2092 RVA: 0x0002B634 File Offset: 0x00029834
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1059998, XrefRangeEnd = 1060000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetPluginVersionStringPointer()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersionStringPointer_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600082D RID: 2093 RVA: 0x0002B678 File Offset: 0x00029878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060000, XrefRangeEnd = 1060006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static string GetPluginVersion()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersion_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0600082E RID: 2094 RVA: 0x0002B6B4 File Offset: 0x000298B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060006, XrefRangeEnd = 1060008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr CreatePlayer()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_CreatePlayer_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600082F RID: 2095 RVA: 0x0002B6F8 File Offset: 0x000298F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060008, XrefRangeEnd = 1060010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void DestroyPlayer(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_DestroyPlayer_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000830 RID: 2096 RVA: 0x0002B740 File Offset: 0x00029940
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060010, XrefRangeEnd = 1060012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool OpenMedia(IntPtr playerInstance, string filePath, string httpHeader, FileFormat overrideFileFormat, bool startWithHighestBitrate, bool use10BitTextures)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filePath);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(httpHeader);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideFileFormat;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWithHighestBitrate;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref use10BitTextures;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_OpenMedia_Public_Static_Boolean_IntPtr_String_String_FileFormat_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000831 RID: 2097 RVA: 0x0002B7FC File Offset: 0x000299FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060012, XrefRangeEnd = 1060014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void CloseMedia(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_CloseMedia_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000832 RID: 2098 RVA: 0x0002B844 File Offset: 0x00029A44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060014, XrefRangeEnd = 1060016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Pause(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000833 RID: 2099 RVA: 0x0002B88C File Offset: 0x00029A8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060016, XrefRangeEnd = 1060018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Play(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000834 RID: 2100 RVA: 0x0002B8D4 File Offset: 0x00029AD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060018, XrefRangeEnd = 1060020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioVolume(IntPtr playerInstance, float volume)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioVolume_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000835 RID: 2101 RVA: 0x0002B92C File Offset: 0x00029B2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060020, XrefRangeEnd = 1060022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioBalance(IntPtr playerInstance, float balance)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref balance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioBalance_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000836 RID: 2102 RVA: 0x0002B984 File Offset: 0x00029B84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060022, XrefRangeEnd = 1060024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetPlaybackRate(IntPtr playerInstance, float rate)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000837 RID: 2103 RVA: 0x0002B9DC File Offset: 0x00029BDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060024, XrefRangeEnd = 1060026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetAudioMuted(IntPtr playerInstance, bool muted)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref muted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioMuted_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000838 RID: 2104 RVA: 0x0002BA34 File Offset: 0x00029C34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060026, XrefRangeEnd = 1060028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetAudioVolume(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetAudioVolume_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000839 RID: 2105 RVA: 0x0002BA88 File Offset: 0x00029C88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060028, XrefRangeEnd = 1060030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsAudioMuted(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsAudioMuted_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083A RID: 2106 RVA: 0x0002BADC File Offset: 0x00029CDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060030, XrefRangeEnd = 1060032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetAudioBalance(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetAudioBalance_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083B RID: 2107 RVA: 0x0002BB30 File Offset: 0x00029D30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060032, XrefRangeEnd = 1060034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float GetPlaybackRate(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083C RID: 2108 RVA: 0x0002BB84 File Offset: 0x00029D84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060034, XrefRangeEnd = 1060036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetLooping(IntPtr playerInstance, bool looping)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref looping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600083D RID: 2109 RVA: 0x0002BBDC File Offset: 0x00029DDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060036, XrefRangeEnd = 1060038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool IsLooping(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsLooping_Public_Static_Boolean_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083E RID: 2110 RVA: 0x0002BC30 File Offset: 0x00029E30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060038, XrefRangeEnd = 1060040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetLastErrorCode(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600083F RID: 2111 RVA: 0x0002BC84 File Offset: 0x00029E84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060040, XrefRangeEnd = 1060042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Update(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000840 RID: 2112 RVA: 0x0002BCCC File Offset: 0x00029ECC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1060044, RefRangeEnd = 1060046, XrefRangeStart = 1060042, XrefRangeEnd = 1060044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double GetDuration(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000841 RID: 2113 RVA: 0x0002BD20 File Offset: 0x00029F20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060046, XrefRangeEnd = 1060048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static StereoPacking GetStereoPacking(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000842 RID: 2114 RVA: 0x0002BD74 File Offset: 0x00029F74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060048, XrefRangeEnd = 1060050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double GetCurrentPosition(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentPosition_Public_Static_Double_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000843 RID: 2115 RVA: 0x0002BDC8 File Offset: 0x00029FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060050, XrefRangeEnd = 1060052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetLatestFrame(IntPtr playerInstance, out IntPtr leftEyeTexturePointer, out IntPtr rightEyeTexturePointer, out ulong frameTimeStamp, out int width, out int height)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &leftEyeTexturePointer;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rightEyeTexturePointer;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &frameTimeStamp;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &width;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &height;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetLatestFrame_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_byref_UInt64_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000844 RID: 2116 RVA: 0x0002BE80 File Offset: 0x0002A080
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1060054, RefRangeEnd = 1060058, XrefRangeStart = 1060052, XrefRangeEnd = 1060054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static PlaybackState GetPlaybackState(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackState_Public_Static_PlaybackState_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000845 RID: 2117 RVA: 0x0002BED4 File Offset: 0x0002A0D4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1060060, RefRangeEnd = 1060061, XrefRangeStart = 1060058, XrefRangeEnd = 1060060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetActiveVideoTrackInfo(IntPtr playerInstance, out WindowsRtMediaPlayer.Native.VideoTrack videoTrack)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &videoTrack;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetActiveVideoTrackInfo_Public_Static_Boolean_IntPtr_byref_VideoTrack_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000846 RID: 2118 RVA: 0x0002BF3C File Offset: 0x0002A13C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060061, XrefRangeEnd = 1060063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool GetActiveAudioTrackInfo(IntPtr playerInstance, out WindowsRtMediaPlayer.Native.AudioTrack audioTrack)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &audioTrack;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetActiveAudioTrackInfo_Public_Static_Boolean_IntPtr_byref_AudioTrack_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000847 RID: 2119 RVA: 0x0002BFA4 File Offset: 0x0002A1A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060063, XrefRangeEnd = 1060065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double GetCurrentDateTimeSecondsSince1970(IntPtr playerInstance)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentDateTimeSecondsSince1970_Public_Static_Double_IntPtr_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000848 RID: 2120 RVA: 0x0002BFF8 File Offset: 0x0002A1F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060065, XrefRangeEnd = 1060067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetLiveOffset(IntPtr playerInstance, double seconds)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref seconds;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetLiveOffset_Public_Static_Void_IntPtr_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000849 RID: 2121 RVA: 0x0002C050 File Offset: 0x0002A250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060067, XrefRangeEnd = 1060069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void DebugValues(IntPtr playerInstance, out int isD3D, out int isUnityD3D, out int isTexture, out int isSharedTexture, out int isSurface)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isD3D;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isUnityD3D;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isTexture;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isSharedTexture;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isSurface;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_DebugValues_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084A RID: 2122 RVA: 0x0002C0FC File Offset: 0x0002A2FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060069, XrefRangeEnd = 1060071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Seek(IntPtr playerInstance, ref WindowsRtMediaPlayer.Native.SeekParams seekParams)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &seekParams;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Seek_Public_Static_Void_IntPtr_byref_SeekParams_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084B RID: 2123 RVA: 0x0002C158 File Offset: 0x0002A358
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1060100, RefRangeEnd = 1060104, XrefRangeStart = 1060071, XrefRangeEnd = 1060100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetNextAuthData(IntPtr playerInstance, RenderHeads.Media.AVProVideo.AuthData srcAuthData)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(srcAuthData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetNextAuthData_Public_Static_Void_IntPtr_AuthData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084C RID: 2124 RVA: 0x0002C1B8 File Offset: 0x0002A3B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060104, XrefRangeEnd = 1060116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void SetNextAuthData(IntPtr playerInstance, ref WindowsRtMediaPlayer.Native.AuthData authData)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref playerInstance;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(authData);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetNextAuthData_Private_Static_Void_IntPtr_byref_AuthData_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600084D RID: 2125 RVA: 0x0002C218 File Offset: 0x0002A418
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1060122, RefRangeEnd = 1060124, XrefRangeStart = 1060116, XrefRangeEnd = 1060122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetTimeRanges(IntPtr playerInstance, [Out] Il2CppStructArray<TimeRange> ranges, int rangeCount, WindowsRtMediaPlayer.Native.TimeRangeTypes timeRangeType)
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
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0, 0, (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr;
				*ranges = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}

			// Token: 0x0600084E RID: 2126 RVA: 0x0002C2C0 File Offset: 0x0002A4C0
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1060126, RefRangeEnd = 1060130, XrefRangeStart = 1060124, XrefRangeEnd = 1060126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static IntPtr GetRenderEventFunc()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600084F RID: 2127 RVA: 0x0002C304 File Offset: 0x0002A504
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060130, XrefRangeEnd = 1060142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void IssueRenderThreadEvent_UpdateAllTextures()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IssueRenderThreadEvent_UpdateAllTextures_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000850 RID: 2128 RVA: 0x0002C338 File Offset: 0x0002A538
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060142, XrefRangeEnd = 1060154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void IssueRenderThreadEvent_FreeAllTextures()
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IssueRenderThreadEvent_FreeAllTextures_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000851 RID: 2129 RVA: 0x0002C36C File Offset: 0x0002A56C
			// Note: this type is marked as 'beforefieldinit'.
			static Native()
			{
				Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "Native");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr);
				WindowsRtMediaPlayer.Native.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, "_nativeFunction_UnityRenderEvent");
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664405);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664406);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664407);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664408);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664409);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664410);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersionStringPointer_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664411);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPluginVersion_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664412);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_CreatePlayer_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664413);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_DestroyPlayer_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664414);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_OpenMedia_Public_Static_Boolean_IntPtr_String_String_FileFormat_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664415);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_CloseMedia_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664416);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664417);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664418);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioVolume_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664419);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioBalance_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664420);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664421);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetAudioMuted_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664422);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetAudioVolume_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664423);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsAudioMuted_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664424);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetAudioBalance_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664425);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664426);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664427);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IsLooping_Public_Static_Boolean_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664428);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664429);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664430);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664431);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664432);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentPosition_Public_Static_Double_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664433);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetLatestFrame_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_byref_UInt64_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664434);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetPlaybackState_Public_Static_PlaybackState_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664435);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetActiveVideoTrackInfo_Public_Static_Boolean_IntPtr_byref_VideoTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664436);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetActiveAudioTrackInfo_Public_Static_Boolean_IntPtr_byref_AudioTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664437);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetCurrentDateTimeSecondsSince1970_Public_Static_Double_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664438);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetLiveOffset_Public_Static_Void_IntPtr_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664439);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_DebugValues_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664440);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_Seek_Public_Static_Void_IntPtr_byref_SeekParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664441);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetNextAuthData_Public_Static_Void_IntPtr_AuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664442);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_SetNextAuthData_Private_Static_Void_IntPtr_byref_AuthData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664443);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664444);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664445);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IssueRenderThreadEvent_UpdateAllTextures_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664446);
				WindowsRtMediaPlayer.Native.NativeMethodInfoPtr_IssueRenderThreadEvent_FreeAllTextures_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, 100664447);
			}

			// Token: 0x06000852 RID: 2130 RVA: 0x0002C707 File Offset: 0x0002A907
			public global::Il2CppSystem.Object BoxIl2CppObject()
			{
				return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, ref this));
			}

			// Token: 0x1700024A RID: 586
			// (get) Token: 0x06000853 RID: 2131 RVA: 0x0002C71C File Offset: 0x0002A91C
			// (set) Token: 0x06000854 RID: 2132 RVA: 0x0002C73A File Offset: 0x0002A93A
			public unsafe static IntPtr _nativeFunction_UnityRenderEvent
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WindowsRtMediaPlayer.Native.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent, (void*)(&intPtr));
					return intPtr;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WindowsRtMediaPlayer.Native.NativeFieldInfoPtr__nativeFunction_UnityRenderEvent, (void*)(&value));
				}
			}

			// Token: 0x04000782 RID: 1922
			private static readonly IntPtr NativeFieldInfoPtr__nativeFunction_UnityRenderEvent;

			// Token: 0x04000783 RID: 1923
			private static readonly IntPtr NativeMethodInfoPtr_IsChangedTracks_Public_Static_Boolean_IntPtr_TrackType_0;

			// Token: 0x04000784 RID: 1924
			private static readonly IntPtr NativeMethodInfoPtr_GetTrackCount_Public_Static_Int32_IntPtr_TrackType_0;

			// Token: 0x04000785 RID: 1925
			private static readonly IntPtr NativeMethodInfoPtr_GetTrackInfo_Public_Static_Boolean_IntPtr_TrackType_Int32_byref_Int32_byref_Boolean_StringBuilder_Int32_StringBuilder_Int32_0;

			// Token: 0x04000786 RID: 1926
			private static readonly IntPtr NativeMethodInfoPtr_SetActiveTrack_Public_Static_Boolean_IntPtr_TrackType_Int32_0;

			// Token: 0x04000787 RID: 1927
			private static readonly IntPtr NativeMethodInfoPtr_IsChangedTextCue_Public_Static_Boolean_IntPtr_0;

			// Token: 0x04000788 RID: 1928
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTextCue_Public_Static_IntPtr_IntPtr_0;

			// Token: 0x04000789 RID: 1929
			private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersionStringPointer_Private_Static_IntPtr_0;

			// Token: 0x0400078A RID: 1930
			private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersion_Public_Static_String_0;

			// Token: 0x0400078B RID: 1931
			private static readonly IntPtr NativeMethodInfoPtr_CreatePlayer_Public_Static_IntPtr_0;

			// Token: 0x0400078C RID: 1932
			private static readonly IntPtr NativeMethodInfoPtr_DestroyPlayer_Public_Static_Void_IntPtr_0;

			// Token: 0x0400078D RID: 1933
			private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Static_Boolean_IntPtr_String_String_FileFormat_Boolean_Boolean_0;

			// Token: 0x0400078E RID: 1934
			private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Static_Void_IntPtr_0;

			// Token: 0x0400078F RID: 1935
			private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Static_Void_IntPtr_0;

			// Token: 0x04000790 RID: 1936
			private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Static_Void_IntPtr_0;

			// Token: 0x04000791 RID: 1937
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioVolume_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x04000792 RID: 1938
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioBalance_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x04000793 RID: 1939
			private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Static_Void_IntPtr_Single_0;

			// Token: 0x04000794 RID: 1940
			private static readonly IntPtr NativeMethodInfoPtr_SetAudioMuted_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x04000795 RID: 1941
			private static readonly IntPtr NativeMethodInfoPtr_GetAudioVolume_Public_Static_Single_IntPtr_0;

			// Token: 0x04000796 RID: 1942
			private static readonly IntPtr NativeMethodInfoPtr_IsAudioMuted_Public_Static_Boolean_IntPtr_0;

			// Token: 0x04000797 RID: 1943
			private static readonly IntPtr NativeMethodInfoPtr_GetAudioBalance_Public_Static_Single_IntPtr_0;

			// Token: 0x04000798 RID: 1944
			private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Static_Single_IntPtr_0;

			// Token: 0x04000799 RID: 1945
			private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Static_Void_IntPtr_Boolean_0;

			// Token: 0x0400079A RID: 1946
			private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Static_Boolean_IntPtr_0;

			// Token: 0x0400079B RID: 1947
			private static readonly IntPtr NativeMethodInfoPtr_GetLastErrorCode_Public_Static_Int32_IntPtr_0;

			// Token: 0x0400079C RID: 1948
			private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Static_Void_IntPtr_0;

			// Token: 0x0400079D RID: 1949
			private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Static_Double_IntPtr_0;

			// Token: 0x0400079E RID: 1950
			private static readonly IntPtr NativeMethodInfoPtr_GetStereoPacking_Public_Static_StereoPacking_IntPtr_0;

			// Token: 0x0400079F RID: 1951
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentPosition_Public_Static_Double_IntPtr_0;

			// Token: 0x040007A0 RID: 1952
			private static readonly IntPtr NativeMethodInfoPtr_GetLatestFrame_Public_Static_Boolean_IntPtr_byref_IntPtr_byref_IntPtr_byref_UInt64_byref_Int32_byref_Int32_0;

			// Token: 0x040007A1 RID: 1953
			private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackState_Public_Static_PlaybackState_IntPtr_0;

			// Token: 0x040007A2 RID: 1954
			private static readonly IntPtr NativeMethodInfoPtr_GetActiveVideoTrackInfo_Public_Static_Boolean_IntPtr_byref_VideoTrack_0;

			// Token: 0x040007A3 RID: 1955
			private static readonly IntPtr NativeMethodInfoPtr_GetActiveAudioTrackInfo_Public_Static_Boolean_IntPtr_byref_AudioTrack_0;

			// Token: 0x040007A4 RID: 1956
			private static readonly IntPtr NativeMethodInfoPtr_GetCurrentDateTimeSecondsSince1970_Public_Static_Double_IntPtr_0;

			// Token: 0x040007A5 RID: 1957
			private static readonly IntPtr NativeMethodInfoPtr_SetLiveOffset_Public_Static_Void_IntPtr_Double_0;

			// Token: 0x040007A6 RID: 1958
			private static readonly IntPtr NativeMethodInfoPtr_DebugValues_Public_Static_Void_IntPtr_byref_Int32_byref_Int32_byref_Int32_byref_Int32_byref_Int32_0;

			// Token: 0x040007A7 RID: 1959
			private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Static_Void_IntPtr_byref_SeekParams_0;

			// Token: 0x040007A8 RID: 1960
			private static readonly IntPtr NativeMethodInfoPtr_SetNextAuthData_Public_Static_Void_IntPtr_AuthData_0;

			// Token: 0x040007A9 RID: 1961
			private static readonly IntPtr NativeMethodInfoPtr_SetNextAuthData_Private_Static_Void_IntPtr_byref_AuthData_0;

			// Token: 0x040007AA RID: 1962
			private static readonly IntPtr NativeMethodInfoPtr_GetTimeRanges_Public_Static_Int32_IntPtr_Il2CppStructArray_1_TimeRange_Int32_TimeRangeTypes_0;

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeMethodInfoPtr_GetRenderEventFunc_Public_Static_IntPtr_0;

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeMethodInfoPtr_IssueRenderThreadEvent_UpdateAllTextures_Public_Static_Void_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeMethodInfoPtr_IssueRenderThreadEvent_FreeAllTextures_Public_Static_Void_0;

			// Token: 0x0200006D RID: 109
			public enum SeekMode
			{
				// Token: 0x040007AF RID: 1967
				Fast,
				// Token: 0x040007B0 RID: 1968
				Accurate
			}

			// Token: 0x0200006E RID: 110
			[StructLayout(2)]
			public struct VideoTrack
			{
				// Token: 0x06000855 RID: 2133 RVA: 0x0002C74C File Offset: 0x0002A94C
				// Note: this type is marked as 'beforefieldinit'.
				static VideoTrack()
				{
					Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, "VideoTrack");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr);
					WindowsRtMediaPlayer.Native.VideoTrack.NativeFieldInfoPtr_trackIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, "trackIndex");
					WindowsRtMediaPlayer.Native.VideoTrack.NativeFieldInfoPtr_frameWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, "frameWidth");
					WindowsRtMediaPlayer.Native.VideoTrack.NativeFieldInfoPtr_frameHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, "frameHeight");
					WindowsRtMediaPlayer.Native.VideoTrack.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, "frameRate");
					WindowsRtMediaPlayer.Native.VideoTrack.NativeFieldInfoPtr_averageBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, "averageBitRate");
				}

				// Token: 0x06000856 RID: 2134 RVA: 0x0002C7DB File Offset: 0x0002A9DB
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.VideoTrack>.NativeClassPtr, ref this));
				}

				// Token: 0x040007B1 RID: 1969
				private static readonly IntPtr NativeFieldInfoPtr_trackIndex;

				// Token: 0x040007B2 RID: 1970
				private static readonly IntPtr NativeFieldInfoPtr_frameWidth;

				// Token: 0x040007B3 RID: 1971
				private static readonly IntPtr NativeFieldInfoPtr_frameHeight;

				// Token: 0x040007B4 RID: 1972
				private static readonly IntPtr NativeFieldInfoPtr_frameRate;

				// Token: 0x040007B5 RID: 1973
				private static readonly IntPtr NativeFieldInfoPtr_averageBitRate;

				// Token: 0x040007B6 RID: 1974
				[FieldOffset(0)]
				public int trackIndex;

				// Token: 0x040007B7 RID: 1975
				[FieldOffset(4)]
				public int frameWidth;

				// Token: 0x040007B8 RID: 1976
				[FieldOffset(8)]
				public int frameHeight;

				// Token: 0x040007B9 RID: 1977
				[FieldOffset(12)]
				public float frameRate;

				// Token: 0x040007BA RID: 1978
				[FieldOffset(16)]
				public uint averageBitRate;
			}

			// Token: 0x0200006F RID: 111
			[StructLayout(2)]
			public struct AudioTrack
			{
				// Token: 0x06000857 RID: 2135 RVA: 0x0002C7F0 File Offset: 0x0002A9F0
				// Note: this type is marked as 'beforefieldinit'.
				static AudioTrack()
				{
					Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, "AudioTrack");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr);
					WindowsRtMediaPlayer.Native.AudioTrack.NativeFieldInfoPtr_trackIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, "trackIndex");
					WindowsRtMediaPlayer.Native.AudioTrack.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, "channelCount");
					WindowsRtMediaPlayer.Native.AudioTrack.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, "sampleRate");
					WindowsRtMediaPlayer.Native.AudioTrack.NativeFieldInfoPtr_bitsPerSample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, "bitsPerSample");
					WindowsRtMediaPlayer.Native.AudioTrack.NativeFieldInfoPtr_averageBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, "averageBitRate");
				}

				// Token: 0x06000858 RID: 2136 RVA: 0x0002C87F File Offset: 0x0002AA7F
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AudioTrack>.NativeClassPtr, ref this));
				}

				// Token: 0x040007BB RID: 1979
				private static readonly IntPtr NativeFieldInfoPtr_trackIndex;

				// Token: 0x040007BC RID: 1980
				private static readonly IntPtr NativeFieldInfoPtr_channelCount;

				// Token: 0x040007BD RID: 1981
				private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

				// Token: 0x040007BE RID: 1982
				private static readonly IntPtr NativeFieldInfoPtr_bitsPerSample;

				// Token: 0x040007BF RID: 1983
				private static readonly IntPtr NativeFieldInfoPtr_averageBitRate;

				// Token: 0x040007C0 RID: 1984
				[FieldOffset(0)]
				public int trackIndex;

				// Token: 0x040007C1 RID: 1985
				[FieldOffset(4)]
				public uint channelCount;

				// Token: 0x040007C2 RID: 1986
				[FieldOffset(8)]
				public uint sampleRate;

				// Token: 0x040007C3 RID: 1987
				[FieldOffset(12)]
				public uint bitsPerSample;

				// Token: 0x040007C4 RID: 1988
				[FieldOffset(16)]
				public uint averageBitRate;
			}

			// Token: 0x02000070 RID: 112
			[StructLayout(2)]
			public struct SeekParams
			{
				// Token: 0x06000859 RID: 2137 RVA: 0x0002C894 File Offset: 0x0002AA94
				// Note: this type is marked as 'beforefieldinit'.
				static SeekParams()
				{
					Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.SeekParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, "SeekParams");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.SeekParams>.NativeClassPtr);
					WindowsRtMediaPlayer.Native.SeekParams.NativeFieldInfoPtr_timeSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.SeekParams>.NativeClassPtr, "timeSeconds");
					WindowsRtMediaPlayer.Native.SeekParams.NativeFieldInfoPtr_mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.SeekParams>.NativeClassPtr, "mode");
				}

				// Token: 0x0600085A RID: 2138 RVA: 0x0002C8E7 File Offset: 0x0002AAE7
				public global::Il2CppSystem.Object BoxIl2CppObject()
				{
					return new global::Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.SeekParams>.NativeClassPtr, ref this));
				}

				// Token: 0x040007C5 RID: 1989
				private static readonly IntPtr NativeFieldInfoPtr_timeSeconds;

				// Token: 0x040007C6 RID: 1990
				private static readonly IntPtr NativeFieldInfoPtr_mode;

				// Token: 0x040007C7 RID: 1991
				[FieldOffset(0)]
				public double timeSeconds;

				// Token: 0x040007C8 RID: 1992
				[FieldOffset(8)]
				public WindowsRtMediaPlayer.Native.SeekMode mode;
			}

			// Token: 0x02000071 RID: 113
			public sealed class AuthData : ValueType
			{
				// Token: 0x0600085B RID: 2139 RVA: 0x0002C8FC File Offset: 0x0002AAFC
				// Note: this type is marked as 'beforefieldinit'.
				static AuthData()
				{
					Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native>.NativeClassPtr, "AuthData");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr);
					WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr, "url");
					WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr, "token");
					WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr, "keyBytes");
					WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytesLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr, "keyBytesLength");
				}

				// Token: 0x0600085C RID: 2140 RVA: 0x0002C977 File Offset: 0x0002AB77
				public AuthData(IntPtr pointer)
					: base(pointer)
				{
				}

				// Token: 0x0600085D RID: 2141 RVA: 0x0002C980 File Offset: 0x0002AB80
				public AuthData()
					: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsRtMediaPlayer.Native.AuthData>.NativeClassPtr))
				{
				}

				// Token: 0x1700024B RID: 587
				// (get) Token: 0x0600085E RID: 2142 RVA: 0x0002C994 File Offset: 0x0002AB94
				// (set) Token: 0x0600085F RID: 2143 RVA: 0x0002C9BD File Offset: 0x0002ABBD
				public unsafe string url
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_url);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x1700024C RID: 588
				// (get) Token: 0x06000860 RID: 2144 RVA: 0x0002C9E4 File Offset: 0x0002ABE4
				// (set) Token: 0x06000861 RID: 2145 RVA: 0x0002CA0D File Offset: 0x0002AC0D
				public unsafe string token
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_token);
						return IL2CPP.Il2CppStringToManaged(*intPtr);
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_token), IL2CPP.ManagedStringToIl2Cpp(value));
					}
				}

				// Token: 0x1700024D RID: 589
				// (get) Token: 0x06000862 RID: 2146 RVA: 0x0002CA34 File Offset: 0x0002AC34
				// (set) Token: 0x06000863 RID: 2147 RVA: 0x0002CA5C File Offset: 0x0002AC5C
				public unsafe IntPtr keyBytes
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytes);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytes)) = value;
					}
				}

				// Token: 0x1700024E RID: 590
				// (get) Token: 0x06000864 RID: 2148 RVA: 0x0002CA80 File Offset: 0x0002AC80
				// (set) Token: 0x06000865 RID: 2149 RVA: 0x0002CAA8 File Offset: 0x0002ACA8
				public unsafe int keyBytesLength
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytesLength);
						return *intPtr;
					}
					set
					{
						*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.Native.AuthData.NativeFieldInfoPtr_keyBytesLength)) = value;
					}
				}

				// Token: 0x040007C9 RID: 1993
				private static readonly IntPtr NativeFieldInfoPtr_url;

				// Token: 0x040007CA RID: 1994
				private static readonly IntPtr NativeFieldInfoPtr_token;

				// Token: 0x040007CB RID: 1995
				private static readonly IntPtr NativeFieldInfoPtr_keyBytes;

				// Token: 0x040007CC RID: 1996
				private static readonly IntPtr NativeFieldInfoPtr_keyBytesLength;
			}

			// Token: 0x02000072 RID: 114
			public enum TimeRangeTypes
			{
				// Token: 0x040007CE RID: 1998
				Seekable,
				// Token: 0x040007CF RID: 1999
				Buffered
			}
		}

		// Token: 0x02000073 RID: 115
		public class EyeTexture : global::Il2CppSystem.Object
		{
			// Token: 0x06000866 RID: 2150 RVA: 0x0002CACC File Offset: 0x0002ACCC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1060168, RefRangeEnd = 1060170, XrefRangeStart = 1060154, XrefRangeEnd = 1060168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.EyeTexture.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000867 RID: 2151 RVA: 0x0002CB10 File Offset: 0x0002AD10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060170, XrefRangeEnd = 1060173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EyeTexture()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WindowsRtMediaPlayer.EyeTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000868 RID: 2152 RVA: 0x0002CB5C File Offset: 0x0002AD5C
			// Note: this type is marked as 'beforefieldinit'.
			static EyeTexture()
			{
				Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WindowsRtMediaPlayer>.NativeClassPtr, "EyeTexture");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr);
				WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr, "texture");
				WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_nativePointer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr, "nativePointer");
				WindowsRtMediaPlayer.EyeTexture.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr, 100664448);
				WindowsRtMediaPlayer.EyeTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WindowsRtMediaPlayer.EyeTexture>.NativeClassPtr, 100664449);
			}

			// Token: 0x06000869 RID: 2153 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public EyeTexture(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700024F RID: 591
			// (get) Token: 0x0600086A RID: 2154 RVA: 0x0002CBD8 File Offset: 0x0002ADD8
			// (set) Token: 0x0600086B RID: 2155 RVA: 0x0002CC0C File Offset: 0x0002AE0C
			public unsafe Texture2D texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000250 RID: 592
			// (get) Token: 0x0600086C RID: 2156 RVA: 0x0002CC34 File Offset: 0x0002AE34
			// (set) Token: 0x0600086D RID: 2157 RVA: 0x0002CC5C File Offset: 0x0002AE5C
			public unsafe IntPtr nativePointer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_nativePointer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WindowsRtMediaPlayer.EyeTexture.NativeFieldInfoPtr_nativePointer)) = value;
				}
			}

			// Token: 0x040007D0 RID: 2000
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x040007D1 RID: 2001
			private static readonly IntPtr NativeFieldInfoPtr_nativePointer;

			// Token: 0x040007D2 RID: 2002
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

			// Token: 0x040007D3 RID: 2003
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
