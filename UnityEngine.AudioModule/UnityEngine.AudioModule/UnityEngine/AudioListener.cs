using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace UnityEngine
{
	// Token: 0x02000019 RID: 25
	public sealed class AudioListener : AudioBehaviour
	{
		// Token: 0x06000074 RID: 116 RVA: 0x00003AE8 File Offset: 0x00001CE8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1171168, RefRangeEnd = 1171178, XrefRangeStart = 1171166, XrefRangeEnd = 1171168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetOutputDataHelper([Out] Il2CppStructArray<float> samples, int channel)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_GetOutputDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*samples = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003B5C File Offset: 0x00001D5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171180, RefRangeEnd = 1171181, XrefRangeStart = 1171178, XrefRangeEnd = 1171180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSpectrumDataHelper([Out] Il2CppStructArray<float> samples, int channel, FFTWindow window)
		{
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = 0;
				ptr2 = &intPtr;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref window;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*samples = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003E3D File Offset: 0x0000203D
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00003BE4 File Offset: 0x00001DE4
		public unsafe static float volume
		{
			get
			{
				return AudioListener.get_volumeDelegateField();
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1171183, RefRangeEnd = 1171185, XrefRangeStart = 1171181, XrefRangeEnd = 1171183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_set_volume_Public_Static_set_Void_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003E65 File Offset: 0x00002065
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00003C2C File Offset: 0x00001E2C
		public unsafe AudioVelocityUpdateMode velocityUpdateMode
		{
			get
			{
				return AudioListener.get_velocityUpdateModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171185, XrefRangeEnd = 1171187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_set_velocityUpdateMode_Public_set_Void_AudioVelocityUpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003C80 File Offset: 0x00001E80
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1171168, RefRangeEnd = 1171178, XrefRangeStart = 1171168, XrefRangeEnd = 1171178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetOutputData(Il2CppStructArray<float> samples, int channel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_GetOutputData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003CE0 File Offset: 0x00001EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171180, RefRangeEnd = 1171181, XrefRangeStart = 1171180, XrefRangeEnd = 1171181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetSpectrumData(Il2CppStructArray<float> samples, int channel, FFTWindow window)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(samples);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channel;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref window;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioListener.NativeMethodInfoPtr_GetSpectrumData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003D50 File Offset: 0x00001F50
		// Note: this type is marked as 'beforefieldinit'.
		static AudioListener()
		{
			Il2CppClassPointerStore<AudioListener>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioListener");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioListener>.NativeClassPtr);
			AudioListener.NativeMethodInfoPtr_GetOutputDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663342);
			AudioListener.NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663343);
			AudioListener.NativeMethodInfoPtr_set_volume_Public_Static_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663344);
			AudioListener.NativeMethodInfoPtr_set_velocityUpdateMode_Public_set_Void_AudioVelocityUpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663345);
			AudioListener.NativeMethodInfoPtr_GetOutputData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663346);
			AudioListener.NativeMethodInfoPtr_GetSpectrumData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioListener>.NativeClassPtr, 100663347);
			AudioListener.get_volumeDelegateField = IL2CPP.ResolveICall<AudioListener.get_volumeDelegate>("UnityEngine.AudioListener::get_volume");
			AudioListener.get_pauseDelegateField = IL2CPP.ResolveICall<AudioListener.get_pauseDelegate>("UnityEngine.AudioListener::get_pause");
			AudioListener.set_pauseDelegateField = IL2CPP.ResolveICall<AudioListener.set_pauseDelegate>("UnityEngine.AudioListener::set_pause");
			AudioListener.get_velocityUpdateModeDelegateField = IL2CPP.ResolveICall<AudioListener.get_velocityUpdateModeDelegate>("UnityEngine.AudioListener::get_velocityUpdateMode");
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003E34 File Offset: 0x00002034
		public AudioListener(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003E49 File Offset: 0x00002049
		// (set) Token: 0x0600007E RID: 126 RVA: 0x00003E55 File Offset: 0x00002055
		public static bool pause
		{
			get
			{
				return AudioListener.get_pauseDelegateField();
			}
			set
			{
				AudioListener.set_pauseDelegateField(value);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003E78 File Offset: 0x00002078
		public static Il2CppStructArray<float> GetOutputData(int numSamples, int channel)
		{
			Il2CppStructArray<float> il2CppStructArray = new float[numSamples];
			AudioListener.GetOutputDataHelper(il2CppStructArray, channel);
			return il2CppStructArray;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003E9C File Offset: 0x0000209C
		public static Il2CppStructArray<float> GetSpectrumData(int numSamples, int channel, FFTWindow window)
		{
			Il2CppStructArray<float> il2CppStructArray = new float[numSamples];
			AudioListener.GetSpectrumDataHelper(il2CppStructArray, channel, window);
			return il2CppStructArray;
		}

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_GetOutputDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_GetSpectrumDataHelper_Private_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_set_volume_Public_Static_set_Void_Single_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_velocityUpdateMode_Public_set_Void_AudioVelocityUpdateMode_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_GetOutputData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_GetSpectrumData_Public_Static_Void_Il2CppStructArray_1_Single_Int32_FFTWindow_0;

		// Token: 0x04000083 RID: 131
		private static readonly AudioListener.get_volumeDelegate get_volumeDelegateField;

		// Token: 0x04000084 RID: 132
		private static readonly AudioListener.get_pauseDelegate get_pauseDelegateField;

		// Token: 0x04000085 RID: 133
		private static readonly AudioListener.set_pauseDelegate set_pauseDelegateField;

		// Token: 0x04000086 RID: 134
		private static readonly AudioListener.get_velocityUpdateModeDelegate get_velocityUpdateModeDelegateField;

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x06000083 RID: 131
		private delegate float get_volumeDelegate();

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000085 RID: 133
		private delegate bool get_pauseDelegate();

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000087 RID: 135
		private delegate void set_pauseDelegate(bool value);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000089 RID: 137
		private delegate AudioVelocityUpdateMode get_velocityUpdateModeDelegate(IntPtr @this);
	}
}
