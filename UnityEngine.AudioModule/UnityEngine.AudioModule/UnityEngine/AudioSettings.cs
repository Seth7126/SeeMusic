using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	public sealed class AudioSettings : Object
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020F8 File Offset: 0x000002F8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1170197, RefRangeEnd = 1170204, XrefRangeStart = 1170195, XrefRangeEnd = 1170197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioSpeakerMode GetSpeakerMode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_GetSpeakerMode_Private_Static_AudioSpeakerMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000213C File Offset: 0x0000033C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170204, XrefRangeEnd = 1170206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetConfiguration(AudioConfiguration config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_SetConfiguration_Private_Static_Boolean_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002190 File Offset: 0x00000390
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1170208, RefRangeEnd = 1170240, XrefRangeStart = 1170206, XrefRangeEnd = 1170208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetSampleRate()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_GetSampleRate_Private_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000006 RID: 6 RVA: 0x000021D4 File Offset: 0x000003D4
		public unsafe static AudioSpeakerMode driverCapabilities
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1170242, RefRangeEnd = 1170246, XrefRangeStart = 1170240, XrefRangeEnd = 1170242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_get_driverCapabilities_Public_Static_get_AudioSpeakerMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002218 File Offset: 0x00000418
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002884 File Offset: 0x00000A84
		public unsafe static AudioSpeakerMode speakerMode
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1170197, RefRangeEnd = 1170204, XrefRangeStart = 1170197, XrefRangeEnd = 1170204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_get_speakerMode_Public_Static_get_AudioSpeakerMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Debug.LogWarning("Setting AudioSettings.speakerMode is deprecated and has been replaced by audio project settings and the AudioSettings.GetConfiguration/AudioSettings.Reset API.");
				AudioConfiguration configuration = AudioSettings.GetConfiguration();
				configuration.speakerMode = value;
				bool flag = !AudioSettings.SetConfiguration(configuration);
				if (flag)
				{
					Debug.LogWarning("Setting AudioSettings.speakerMode failed");
				}
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000225C File Offset: 0x0000045C
		public unsafe static double dspTime
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 1170248, RefRangeEnd = 1170266, XrefRangeStart = 1170246, XrefRangeEnd = 1170248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_get_dspTime_Public_Static_get_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000022A0 File Offset: 0x000004A0
		// (set) Token: 0x0600001E RID: 30 RVA: 0x000028D0 File Offset: 0x00000AD0
		public unsafe static int outputSampleRate
		{
			[CallerCount(32)]
			[CachedScanResults(RefRangeStart = 1170208, RefRangeEnd = 1170240, XrefRangeStart = 1170208, XrefRangeEnd = 1170240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_get_outputSampleRate_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				Debug.LogWarning("Setting AudioSettings.outputSampleRate is deprecated and has been replaced by audio project settings and the AudioSettings.GetConfiguration/AudioSettings.Reset API.");
				AudioConfiguration configuration = AudioSettings.GetConfiguration();
				configuration.sampleRate = value;
				bool flag = !AudioSettings.SetConfiguration(configuration);
				if (flag)
				{
					Debug.LogWarning("Setting AudioSettings.outputSampleRate failed");
				}
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022E4 File Offset: 0x000004E4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1170268, RefRangeEnd = 1170272, XrefRangeStart = 1170266, XrefRangeEnd = 1170268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetDSPBufferSize(out int bufferLength, out int numBuffers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &bufferLength;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &numBuffers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_GetDSPBufferSize_Public_Static_Void_byref_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002340 File Offset: 0x00000540
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1170274, RefRangeEnd = 1170280, XrefRangeStart = 1170272, XrefRangeEnd = 1170274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioConfiguration GetConfiguration()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_GetConfiguration_Public_Static_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002384 File Offset: 0x00000584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1170282, RefRangeEnd = 1170283, XrefRangeStart = 1170280, XrefRangeEnd = 1170282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Reset(AudioConfiguration config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_Reset_Public_Static_Boolean_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x000023D8 File Offset: 0x000005D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1170290, RefRangeEnd = 1170292, XrefRangeStart = 1170283, XrefRangeEnd = 1170290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnAudioConfigurationChanged(AudioSettings.AudioConfigurationChangeHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_add_OnAudioConfigurationChanged_Public_Static_add_Void_AudioConfigurationChangeHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00002424 File Offset: 0x00000624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170292, XrefRangeEnd = 1170299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnAudioConfigurationChanged(AudioSettings.AudioConfigurationChangeHandler value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_remove_OnAudioConfigurationChanged_Public_Static_rem_Void_AudioConfigurationChangeHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002470 File Offset: 0x00000670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170299, XrefRangeEnd = 1170301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnAudioConfigurationChanged(bool deviceWasChanged)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceWasChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_InvokeOnAudioConfigurationChanged_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000024B8 File Offset: 0x000006B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170301, XrefRangeEnd = 1170303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnAudioSystemShuttingDown()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_InvokeOnAudioSystemShuttingDown_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000024EC File Offset: 0x000006EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170303, XrefRangeEnd = 1170305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InvokeOnAudioSystemStartedUp()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_InvokeOnAudioSystemStartedUp_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002520 File Offset: 0x00000720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170305, XrefRangeEnd = 1170307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetConfiguration_Injected(ref AudioConfiguration config)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &config;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_SetConfiguration_Injected_Private_Static_Boolean_byref_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002574 File Offset: 0x00000774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170307, XrefRangeEnd = 1170309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetConfiguration_Injected(out AudioConfiguration ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.NativeMethodInfoPtr_GetConfiguration_Injected_Private_Static_Void_byref_AudioConfiguration_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025BC File Offset: 0x000007BC
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSettings()
		{
			Il2CppClassPointerStore<AudioSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr);
			AudioSettings.NativeFieldInfoPtr_OnAudioConfigurationChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, "OnAudioConfigurationChanged");
			AudioSettings.NativeFieldInfoPtr_OnAudioSystemShuttingDown = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, "OnAudioSystemShuttingDown");
			AudioSettings.NativeFieldInfoPtr_OnAudioSystemStartedUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, "OnAudioSystemStartedUp");
			AudioSettings.NativeMethodInfoPtr_GetSpeakerMode_Private_Static_AudioSpeakerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663297);
			AudioSettings.NativeMethodInfoPtr_SetConfiguration_Private_Static_Boolean_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663298);
			AudioSettings.NativeMethodInfoPtr_GetSampleRate_Private_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663299);
			AudioSettings.NativeMethodInfoPtr_get_driverCapabilities_Public_Static_get_AudioSpeakerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663300);
			AudioSettings.NativeMethodInfoPtr_get_speakerMode_Public_Static_get_AudioSpeakerMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663301);
			AudioSettings.NativeMethodInfoPtr_get_dspTime_Public_Static_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663302);
			AudioSettings.NativeMethodInfoPtr_get_outputSampleRate_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663303);
			AudioSettings.NativeMethodInfoPtr_GetDSPBufferSize_Public_Static_Void_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663304);
			AudioSettings.NativeMethodInfoPtr_GetConfiguration_Public_Static_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663305);
			AudioSettings.NativeMethodInfoPtr_Reset_Public_Static_Boolean_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663306);
			AudioSettings.NativeMethodInfoPtr_add_OnAudioConfigurationChanged_Public_Static_add_Void_AudioConfigurationChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663307);
			AudioSettings.NativeMethodInfoPtr_remove_OnAudioConfigurationChanged_Public_Static_rem_Void_AudioConfigurationChangeHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663308);
			AudioSettings.NativeMethodInfoPtr_InvokeOnAudioConfigurationChanged_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663309);
			AudioSettings.NativeMethodInfoPtr_InvokeOnAudioSystemShuttingDown_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663310);
			AudioSettings.NativeMethodInfoPtr_InvokeOnAudioSystemStartedUp_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663311);
			AudioSettings.NativeMethodInfoPtr_SetConfiguration_Injected_Private_Static_Boolean_byref_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663312);
			AudioSettings.NativeMethodInfoPtr_GetConfiguration_Injected_Private_Static_Void_byref_AudioConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, 100663313);
			AudioSettings.get_profilerCaptureFlagsDelegateField = IL2CPP.ResolveICall<AudioSettings.get_profilerCaptureFlagsDelegate>("UnityEngine.AudioSettings::get_profilerCaptureFlags");
			AudioSettings.GetSpatializerPluginNameDelegateField = IL2CPP.ResolveICall<AudioSettings.GetSpatializerPluginNameDelegate>("UnityEngine.AudioSettings::GetSpatializerPluginName");
			AudioSettings.get_unityAudioDisabledDelegateField = IL2CPP.ResolveICall<AudioSettings.get_unityAudioDisabledDelegate>("UnityEngine.AudioSettings::get_unityAudioDisabled");
			AudioSettings.GetAmbisonicDecoderPluginNameDelegateField = IL2CPP.ResolveICall<AudioSettings.GetAmbisonicDecoderPluginNameDelegate>("UnityEngine.AudioSettings::GetAmbisonicDecoderPluginName");
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000027B8 File Offset: 0x000009B8
		public AudioSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000027C4 File Offset: 0x000009C4
		// (set) Token: 0x06000017 RID: 23 RVA: 0x000027EF File Offset: 0x000009EF
		public unsafe static AudioSettings.AudioConfigurationChangeHandler OnAudioConfigurationChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AudioSettings.NativeFieldInfoPtr_OnAudioConfigurationChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSettings.AudioConfigurationChangeHandler>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioSettings.NativeFieldInfoPtr_OnAudioConfigurationChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002804 File Offset: 0x00000A04
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000282F File Offset: 0x00000A2F
		public unsafe static Action OnAudioSystemShuttingDown
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AudioSettings.NativeFieldInfoPtr_OnAudioSystemShuttingDown, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioSettings.NativeFieldInfoPtr_OnAudioSystemShuttingDown, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002844 File Offset: 0x00000A44
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000286F File Offset: 0x00000A6F
		public unsafe static Action OnAudioSystemStartedUp
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AudioSettings.NativeFieldInfoPtr_OnAudioSystemStartedUp, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AudioSettings.NativeFieldInfoPtr_OnAudioSystemStartedUp, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001D RID: 29 RVA: 0x000028C3 File Offset: 0x00000AC3
		public static int profilerCaptureFlags
		{
			get
			{
				return AudioSettings.get_profilerCaptureFlagsDelegateField();
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002910 File Offset: 0x00000B10
		public static void SetDSPBufferSize(int bufferLength, int numBuffers)
		{
			Debug.LogWarning("AudioSettings.SetDSPBufferSize is deprecated and has been replaced by audio project settings and the AudioSettings.GetConfiguration/AudioSettings.Reset API.");
			AudioConfiguration configuration = AudioSettings.GetConfiguration();
			configuration.dspBufferSize = bufferLength;
			bool flag = !AudioSettings.SetConfiguration(configuration);
			if (flag)
			{
				Debug.LogWarning("SetDSPBufferSize failed");
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002950 File Offset: 0x00000B50
		public static string GetSpatializerPluginName()
		{
			IntPtr intPtr = AudioSettings.GetSpatializerPluginNameDelegateField();
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002974 File Offset: 0x00000B74
		public static bool unityAudioDisabled
		{
			get
			{
				return AudioSettings.get_unityAudioDisabledDelegateField();
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002980 File Offset: 0x00000B80
		public static string GetAmbisonicDecoderPluginName()
		{
			IntPtr intPtr = AudioSettings.GetAmbisonicDecoderPluginNameDelegateField();
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeFieldInfoPtr_OnAudioConfigurationChanged;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeFieldInfoPtr_OnAudioSystemShuttingDown;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeFieldInfoPtr_OnAudioSystemStartedUp;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_GetSpeakerMode_Private_Static_AudioSpeakerMode_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_SetConfiguration_Private_Static_Boolean_AudioConfiguration_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_GetSampleRate_Private_Static_Int32_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_get_driverCapabilities_Public_Static_get_AudioSpeakerMode_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_get_speakerMode_Public_Static_get_AudioSpeakerMode_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_get_dspTime_Public_Static_get_Double_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_get_outputSampleRate_Public_Static_get_Int32_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_GetDSPBufferSize_Public_Static_Void_byref_Int32_byref_Int32_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_GetConfiguration_Public_Static_AudioConfiguration_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Static_Boolean_AudioConfiguration_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_add_OnAudioConfigurationChanged_Public_Static_add_Void_AudioConfigurationChangeHandler_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnAudioConfigurationChanged_Public_Static_rem_Void_AudioConfigurationChangeHandler_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnAudioConfigurationChanged_Internal_Static_Void_Boolean_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnAudioSystemShuttingDown_Internal_Static_Void_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_InvokeOnAudioSystemStartedUp_Internal_Static_Void_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_SetConfiguration_Injected_Private_Static_Boolean_byref_AudioConfiguration_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_GetConfiguration_Injected_Private_Static_Void_byref_AudioConfiguration_0;

		// Token: 0x04000055 RID: 85
		private static readonly AudioSettings.get_profilerCaptureFlagsDelegate get_profilerCaptureFlagsDelegateField;

		// Token: 0x04000056 RID: 86
		private static readonly AudioSettings.GetSpatializerPluginNameDelegate GetSpatializerPluginNameDelegateField;

		// Token: 0x04000057 RID: 87
		private static readonly AudioSettings.get_unityAudioDisabledDelegate get_unityAudioDisabledDelegateField;

		// Token: 0x04000058 RID: 88
		private static readonly AudioSettings.GetAmbisonicDecoderPluginNameDelegate GetAmbisonicDecoderPluginNameDelegateField;

		// Token: 0x02000009 RID: 9
		public sealed class AudioConfigurationChangeHandler : MulticastDelegate
		{
			// Token: 0x06000023 RID: 35 RVA: 0x000029A4 File Offset: 0x00000BA4
			[CallerCount(104)]
			[CachedScanResults(RefRangeStart = 187585, RefRangeEnd = 187689, XrefRangeStart = 187585, XrefRangeEnd = 187689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AudioConfigurationChangeHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSettings.AudioConfigurationChangeHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.AudioConfigurationChangeHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00002A1C File Offset: 0x00000C1C
			[CallerCount(0)]
			public unsafe void Invoke(bool deviceWasChanged)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref deviceWasChanged;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSettings.AudioConfigurationChangeHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000025 RID: 37 RVA: 0x00002A70 File Offset: 0x00000C70
			// Note: this type is marked as 'beforefieldinit'.
			static AudioConfigurationChangeHandler()
			{
				Il2CppClassPointerStore<AudioSettings.AudioConfigurationChangeHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioSettings>.NativeClassPtr, "AudioConfigurationChangeHandler");
				AudioSettings.AudioConfigurationChangeHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings.AudioConfigurationChangeHandler>.NativeClassPtr, 100663314);
				AudioSettings.AudioConfigurationChangeHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSettings.AudioConfigurationChangeHandler>.NativeClassPtr, 100663315);
			}

			// Token: 0x06000026 RID: 38 RVA: 0x00002AAE File Offset: 0x00000CAE
			public AudioConfigurationChangeHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000027 RID: 39 RVA: 0x00002AB7 File Offset: 0x00000CB7
			public static implicit operator AudioSettings.AudioConfigurationChangeHandler(Action<bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<AudioSettings.AudioConfigurationChangeHandler>(A_0);
			}

			// Token: 0x06000028 RID: 40 RVA: 0x00002ABF File Offset: 0x00000CBF
			public static AudioSettings.AudioConfigurationChangeHandler operator +(AudioSettings.AudioConfigurationChangeHandler A_0, AudioSettings.AudioConfigurationChangeHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AudioSettings.AudioConfigurationChangeHandler>();
			}

			// Token: 0x06000029 RID: 41 RVA: 0x00002ACD File Offset: 0x00000CCD
			public static AudioSettings.AudioConfigurationChangeHandler operator -(AudioSettings.AudioConfigurationChangeHandler A_0, AudioSettings.AudioConfigurationChangeHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AudioSettings.AudioConfigurationChangeHandler>();
				}
				return delegate2;
			}

			// Token: 0x04000059 RID: 89
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400005A RID: 90
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Boolean_0;
		}

		// Token: 0x0200000A RID: 10
		public static class Mobile
		{
		}

		// Token: 0x0200000B RID: 11
		// (Invoke) Token: 0x0600002B RID: 43
		private delegate int get_profilerCaptureFlagsDelegate();

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x0600002D RID: 45
		private delegate IntPtr GetSpatializerPluginNameDelegate();

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x0600002F RID: 47
		private delegate bool get_unityAudioDisabledDelegate();

		// Token: 0x0200000E RID: 14
		// (Invoke) Token: 0x06000031 RID: 49
		private delegate IntPtr GetAmbisonicDecoderPluginNameDelegate();
	}
}
