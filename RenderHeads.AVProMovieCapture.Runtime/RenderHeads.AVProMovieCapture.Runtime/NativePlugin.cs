using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200002A RID: 42
	public class NativePlugin : Object
	{
		// Token: 0x0600031B RID: 795 RVA: 0x0000FE30 File Offset: 0x0000E030
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051727, RefRangeEnd = 1051728, XrefRangeStart = 1051725, XrefRangeEnd = 1051727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr AddAmbisonicSourceInstance(int maxCoefficients)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref maxCoefficients;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_AddAmbisonicSourceInstance_Public_Static_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000FE84 File Offset: 0x0000E084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051730, RefRangeEnd = 1051731, XrefRangeStart = 1051728, XrefRangeEnd = 1051730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveAmbisonicSourceInstance(IntPtr instance)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_RemoveAmbisonicSourceInstance_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000FECC File Offset: 0x0000E0CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051733, RefRangeEnd = 1051734, XrefRangeStart = 1051731, XrefRangeEnd = 1051733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateAmbisonicWeights(IntPtr instance, float azimuth, float elevation, AmbisonicOrder order, AmbisonicChannelOrder channelOrder, Il2CppStructArray<float> normalisationWeights)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref azimuth;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref elevation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref order;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelOrder;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(normalisationWeights);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_UpdateAmbisonicWeights_Public_Static_Void_IntPtr_Single_Single_AmbisonicOrder_AmbisonicChannelOrder_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000FF78 File Offset: 0x0000E178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051736, RefRangeEnd = 1051737, XrefRangeStart = 1051734, XrefRangeEnd = 1051736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EncodeMonoToAmbisonic(IntPtr instance, Il2CppStructArray<float> inSamples, int inSamplesOffset, int inFrameCount, int inChannelCount, Il2CppStructArray<float> outSamples, int outSamplesOffset, int outSamplesLength, AmbisonicOrder order)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref instance;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inSamples);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inSamplesOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inFrameCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inChannelCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(outSamples);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outSamplesOffset;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outSamplesLength;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref order;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_EncodeMonoToAmbisonic_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_Int32_Il2CppStructArray_1_Single_Int32_Int32_AmbisonicOrder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00010060 File Offset: 0x0000E260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051737, XrefRangeEnd = 1051744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPixelFormatName(NativePlugin.PixelFormat pixelFormat)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pixelFormat;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetPixelFormatName_Public_Static_String_PixelFormat_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000320 RID: 800 RVA: 0x000100B0 File Offset: 0x0000E2B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1051781, RefRangeEnd = 1051783, XrefRangeStart = 1051744, XrefRangeEnd = 1051781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RenderThreadEvent(NativePlugin.PluginEvent renderEvent, int handle)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref renderEvent;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handle;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_RenderThreadEvent_Public_Static_Void_PluginEvent_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00010108 File Offset: 0x0000E308
		public unsafe static IntPtr RenderCaptureEventFunction
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051783, XrefRangeEnd = 1051798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_get_RenderCaptureEventFunction_Private_Static_get_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001014C File Offset: 0x0000E34C
		public unsafe static IntPtr RenderFreeEventFunction
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051798, XrefRangeEnd = 1051813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_get_RenderFreeEventFunction_Private_Static_get_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x00010190 File Offset: 0x0000E390
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051813, XrefRangeEnd = 1051815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetRenderEventFunc()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetRenderEventFunc_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000324 RID: 804 RVA: 0x000101D4 File Offset: 0x0000E3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051815, XrefRangeEnd = 1051817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetFreeResourcesEventFunc()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetFreeResourcesEventFunc_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00010218 File Offset: 0x0000E418
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051819, RefRangeEnd = 1051822, XrefRangeStart = 1051817, XrefRangeEnd = 1051819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_Init_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0001025C File Offset: 0x0000E45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051822, XrefRangeEnd = 1051824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Deinit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_Deinit_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00010290 File Offset: 0x0000E490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051824, XrefRangeEnd = 1051826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMicrophoneRecordingHint(bool enabled, NativePlugin.MicrophoneRecordingOptions options = NativePlugin.MicrophoneRecordingOptions.None)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Static_Void_Boolean_MicrophoneRecordingOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000102E8 File Offset: 0x0000E4E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051835, RefRangeEnd = 1051838, XrefRangeStart = 1051826, XrefRangeEnd = 1051835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetPluginVersionString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetPluginVersionString_Public_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00010324 File Offset: 0x0000E524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051838, XrefRangeEnd = 1051840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsTrialVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00010368 File Offset: 0x0000E568
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051847, RefRangeEnd = 1051848, XrefRangeStart = 1051840, XrefRangeEnd = 1051847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBasicEdition()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsBasicEdition_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x000103AC File Offset: 0x0000E5AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051848, XrefRangeEnd = 1051850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetVideoCodecCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetVideoCodecCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000103F0 File Offset: 0x0000E5F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051850, XrefRangeEnd = 1051852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConfigureVideoCodecSupported(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsConfigureVideoCodecSupported_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00010444 File Offset: 0x0000E644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051852, XrefRangeEnd = 1051854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaApi GetVideoCodecMediaApi(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetVideoCodecMediaApi_Public_Static_MediaApi_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00010498 File Offset: 0x0000E698
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1051856, RefRangeEnd = 1051866, XrefRangeStart = 1051854, XrefRangeEnd = 1051856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureVideoCodec(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_ConfigureVideoCodec_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x000104E0 File Offset: 0x0000E6E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051866, XrefRangeEnd = 1051880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetVideoCodecName(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetVideoCodecName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00010530 File Offset: 0x0000E730
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051880, XrefRangeEnd = 1051882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAudioCodecCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioCodecCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010574 File Offset: 0x0000E774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051882, XrefRangeEnd = 1051884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConfigureAudioCodecSupported(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsConfigureAudioCodecSupported_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x000105C8 File Offset: 0x0000E7C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051884, XrefRangeEnd = 1051886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaApi GetAudioCodecMediaApi(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioCodecMediaApi_Public_Static_MediaApi_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0001061C File Offset: 0x0000E81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051886, XrefRangeEnd = 1051888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ConfigureAudioCodec(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_ConfigureAudioCodec_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00010664 File Offset: 0x0000E864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051888, XrefRangeEnd = 1051902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAudioCodecName(int codecIndex)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref codecIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioCodecName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000106B4 File Offset: 0x0000E8B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051904, RefRangeEnd = 1051905, XrefRangeStart = 1051902, XrefRangeEnd = 1051904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetAudioInputDeviceCount()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceCount_Public_Static_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x000106F8 File Offset: 0x0000E8F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051919, RefRangeEnd = 1051920, XrefRangeStart = 1051905, XrefRangeEnd = 1051919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetAudioInputDeviceName(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceName_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00010748 File Offset: 0x0000E948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051920, XrefRangeEnd = 1051922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaApi GetAudioInputDeviceMediaApi(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceMediaApi_Public_Static_MediaApi_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0001079C File Offset: 0x0000E99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051922, XrefRangeEnd = 1051941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray GetContainerFileExtensions(int videoCodecIndex, int audioCodecIndex = -1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref videoCodecIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioCodecIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetContainerFileExtensions_Public_Static_Il2CppStringArray_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00010808 File Offset: 0x0000EA08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051941, XrefRangeEnd = 1051943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CreateRecorderVideo(string filename, uint width, uint height, float frameRate, int format, bool isRealTime, bool isTopDown, int videoCodecIndex, AudioCaptureSource audioSource, int audioSampleRate, int audioChannelCount, int audioInputDeviceIndex, int audioCodecIndex, bool forceGpuFlush, VideoEncoderHints hints)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRealTime;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTopDown;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoCodecIndex;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioSource;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioSampleRate;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioChannelCount;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioInputDeviceIndex;
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioCodecIndex;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGpuFlush;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hints);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_CreateRecorderVideo_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_AudioCaptureSource_Int32_Int32_Int32_Int32_Boolean_VideoEncoderHints_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00010978 File Offset: 0x0000EB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051943, XrefRangeEnd = 1051945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CreateRecorderImages(string filename, uint width, uint height, float frameRate, int format, bool isRealTime, bool isTopDown, int imageFormatType, bool forceGpuFlush, int startFrame, ImageEncoderHints hints)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isRealTime;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTopDown;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref imageFormatType;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGpuFlush;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startFrame;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(hints);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_CreateRecorderImages_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_Boolean_Int32_ImageEncoderHints_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00010A98 File Offset: 0x0000EC98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051945, XrefRangeEnd = 1051947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CreateRecorderPipe(string filename, uint width, uint height, float frameRate, int format, bool isTopDown, int transparencyMode, bool forceGpuFlush)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(filename);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isTopDown;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref transparencyMode;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceGpuFlush;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_CreateRecorderPipe_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00010B78 File Offset: 0x0000ED78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051949, RefRangeEnd = 1051952, XrefRangeStart = 1051947, XrefRangeEnd = 1051949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Start(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_Start_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x00010BCC File Offset: 0x0000EDCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051952, XrefRangeEnd = 1051954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNewFrameDue(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsNewFrameDue_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00010C20 File Offset: 0x0000EE20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051954, XrefRangeEnd = 1051956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int SetEncodedFrameLimit(int handle, uint encodedFrameLimit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref encodedFrameLimit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_SetEncodedFrameLimit_Public_Static_Int32_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00010C88 File Offset: 0x0000EE88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051958, RefRangeEnd = 1051959, XrefRangeStart = 1051956, XrefRangeEnd = 1051958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EncodeFrame(int handle, IntPtr data)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_EncodeFrame_Public_Static_Void_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00010CE0 File Offset: 0x0000EEE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051961, RefRangeEnd = 1051964, XrefRangeStart = 1051959, XrefRangeEnd = 1051961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EncodeAudio(int handle, IntPtr data, uint length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref data;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_EncodeAudio_Public_Static_Void_Int32_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00010D4C File Offset: 0x0000EF4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051964, XrefRangeEnd = 1051966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EncodeFrameWithAudio(int handle, IntPtr videoData, IntPtr audioData, uint audioLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoData;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioData;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_EncodeFrameWithAudio_Public_Static_Void_Int32_IntPtr_IntPtr_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00010DCC File Offset: 0x0000EFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051966, XrefRangeEnd = 1051968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Pause(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_Pause_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x00010E14 File Offset: 0x0000F014
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051968, XrefRangeEnd = 1051970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Stop(int handle, bool skipPendingFrames)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipPendingFrames;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_Stop_Public_Static_Void_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x00010E6C File Offset: 0x0000F06C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1051972, RefRangeEnd = 1051974, XrefRangeStart = 1051970, XrefRangeEnd = 1051972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFileWritingComplete(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_IsFileWritingComplete_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00010EC0 File Offset: 0x0000F0C0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1051976, RefRangeEnd = 1051984, XrefRangeStart = 1051974, XrefRangeEnd = 1051976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetTexturePointer(int handle, IntPtr texture)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref texture;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_SetTexturePointer_Public_Static_Void_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00010F18 File Offset: 0x0000F118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051984, XrefRangeEnd = 1051986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FreeRecorder(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_FreeRecorder_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00010F60 File Offset: 0x0000F160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051986, XrefRangeEnd = 1051988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetNumDroppedFrames(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetNumDroppedFrames_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051988, XrefRangeEnd = 1051990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetNumDroppedEncoderFrames(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetNumDroppedEncoderFrames_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00011008 File Offset: 0x0000F208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051990, XrefRangeEnd = 1051992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetNumEncodedFrames(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetNumEncodedFrames_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001105C File Offset: 0x0000F25C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051992, XrefRangeEnd = 1051994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetEncodedSeconds(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetEncodedSeconds_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000110B0 File Offset: 0x0000F2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051994, XrefRangeEnd = 1051996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetFileSize(int handle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetFileSize_Public_Static_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00011104 File Offset: 0x0000F304
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051996, XrefRangeEnd = 1051998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetPluginVersion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetPluginVersion_Private_Static_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00011148 File Offset: 0x0000F348
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051998, XrefRangeEnd = 1052002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetVideoCodecName(int index, StringBuilder name, int nameBufferLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameBufferLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetVideoCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034E RID: 846 RVA: 0x000111C8 File Offset: 0x0000F3C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052002, XrefRangeEnd = 1052006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetAudioCodecName(int index, StringBuilder name, int nameBufferLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameBufferLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00011248 File Offset: 0x0000F448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052006, XrefRangeEnd = 1052010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetAudioInputDeviceName(int index, StringBuilder name, int nameBufferLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nameBufferLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceName_Private_Static_Boolean_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x000112C8 File Offset: 0x0000F4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052010, XrefRangeEnd = 1052014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetContainerFileExtensions(int videoCodecIndex, int audioCodecIndex, StringBuilder extensions, int extensionsBufferLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref videoCodecIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioCodecIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(extensions);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref extensionsBufferLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_GetContainerFileExtensions_Private_Static_Boolean_Int32_Int32_StringBuilder_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0001135C File Offset: 0x0000F55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052014, XrefRangeEnd = 1052016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLogFunction(IntPtr fn)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref fn;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_SetLogFunction_Public_Static_Void_IntPtr_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000352 RID: 850 RVA: 0x000113A4 File Offset: 0x0000F5A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052016, XrefRangeEnd = 1052018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetErrorHandler(int handle, IntPtr handler)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref handle;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handler;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr_SetErrorHandler_Public_Static_Void_Int32_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000353 RID: 851 RVA: 0x000113FC File Offset: 0x0000F5FC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NativePlugin()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x00011448 File Offset: 0x0000F648
		// Note: this type is marked as 'beforefieldinit'.
		static NativePlugin()
		{
			Il2CppClassPointerStore<NativePlugin>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "NativePlugin");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr);
			NativePlugin.NativeFieldInfoPtr_ScriptVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "ScriptVersion");
			NativePlugin.NativeFieldInfoPtr_ExpectedPluginVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "ExpectedPluginVersion");
			NativePlugin.NativeFieldInfoPtr_PluginName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "PluginName");
			NativePlugin.NativeFieldInfoPtr_PlatformNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "PlatformNames");
			NativePlugin.NativeFieldInfoPtr_VideoCodecNamesMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "VideoCodecNamesMacOS");
			NativePlugin.NativeFieldInfoPtr_AudioCodecNamesMacOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "AudioCodecNamesMacOS");
			NativePlugin.NativeFieldInfoPtr_VideoCodecNamesIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "VideoCodecNamesIOS");
			NativePlugin.NativeFieldInfoPtr_AudioCodecNamesIOS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "AudioCodecNamesIOS");
			NativePlugin.NativeFieldInfoPtr_VideoCodecNamesAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "VideoCodecNamesAndroid");
			NativePlugin.NativeFieldInfoPtr_AudioCodecNamesAndroid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "AudioCodecNamesAndroid");
			NativePlugin.NativeFieldInfoPtr_MaxRenderWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "MaxRenderWidth");
			NativePlugin.NativeFieldInfoPtr_MaxRenderHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "MaxRenderHeight");
			NativePlugin.NativeFieldInfoPtr_PluginID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "PluginID");
			NativePlugin.NativeFieldInfoPtr__renderEventFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "_renderEventFunction");
			NativePlugin.NativeFieldInfoPtr__freeEventFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "_freeEventFunction");
			NativePlugin.NativeMethodInfoPtr_AddAmbisonicSourceInstance_Public_Static_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663640);
			NativePlugin.NativeMethodInfoPtr_RemoveAmbisonicSourceInstance_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663641);
			NativePlugin.NativeMethodInfoPtr_UpdateAmbisonicWeights_Public_Static_Void_IntPtr_Single_Single_AmbisonicOrder_AmbisonicChannelOrder_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663642);
			NativePlugin.NativeMethodInfoPtr_EncodeMonoToAmbisonic_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_Int32_Il2CppStructArray_1_Single_Int32_Int32_AmbisonicOrder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663643);
			NativePlugin.NativeMethodInfoPtr_GetPixelFormatName_Public_Static_String_PixelFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663644);
			NativePlugin.NativeMethodInfoPtr_RenderThreadEvent_Public_Static_Void_PluginEvent_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663645);
			NativePlugin.NativeMethodInfoPtr_get_RenderCaptureEventFunction_Private_Static_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663646);
			NativePlugin.NativeMethodInfoPtr_get_RenderFreeEventFunction_Private_Static_get_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663647);
			NativePlugin.NativeMethodInfoPtr_GetRenderEventFunc_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663648);
			NativePlugin.NativeMethodInfoPtr_GetFreeResourcesEventFunc_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663649);
			NativePlugin.NativeMethodInfoPtr_Init_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663650);
			NativePlugin.NativeMethodInfoPtr_Deinit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663651);
			NativePlugin.NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Static_Void_Boolean_MicrophoneRecordingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663652);
			NativePlugin.NativeMethodInfoPtr_GetPluginVersionString_Public_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663653);
			NativePlugin.NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663654);
			NativePlugin.NativeMethodInfoPtr_IsBasicEdition_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663655);
			NativePlugin.NativeMethodInfoPtr_GetVideoCodecCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663656);
			NativePlugin.NativeMethodInfoPtr_IsConfigureVideoCodecSupported_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663657);
			NativePlugin.NativeMethodInfoPtr_GetVideoCodecMediaApi_Public_Static_MediaApi_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663658);
			NativePlugin.NativeMethodInfoPtr_ConfigureVideoCodec_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663659);
			NativePlugin.NativeMethodInfoPtr_GetVideoCodecName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663660);
			NativePlugin.NativeMethodInfoPtr_GetAudioCodecCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663661);
			NativePlugin.NativeMethodInfoPtr_IsConfigureAudioCodecSupported_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663662);
			NativePlugin.NativeMethodInfoPtr_GetAudioCodecMediaApi_Public_Static_MediaApi_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663663);
			NativePlugin.NativeMethodInfoPtr_ConfigureAudioCodec_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663664);
			NativePlugin.NativeMethodInfoPtr_GetAudioCodecName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663665);
			NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceCount_Public_Static_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663666);
			NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceName_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663667);
			NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceMediaApi_Public_Static_MediaApi_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663668);
			NativePlugin.NativeMethodInfoPtr_GetContainerFileExtensions_Public_Static_Il2CppStringArray_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663669);
			NativePlugin.NativeMethodInfoPtr_CreateRecorderVideo_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_AudioCaptureSource_Int32_Int32_Int32_Int32_Boolean_VideoEncoderHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663670);
			NativePlugin.NativeMethodInfoPtr_CreateRecorderImages_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_Boolean_Int32_ImageEncoderHints_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663671);
			NativePlugin.NativeMethodInfoPtr_CreateRecorderPipe_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663672);
			NativePlugin.NativeMethodInfoPtr_Start_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663673);
			NativePlugin.NativeMethodInfoPtr_IsNewFrameDue_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663674);
			NativePlugin.NativeMethodInfoPtr_SetEncodedFrameLimit_Public_Static_Int32_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663675);
			NativePlugin.NativeMethodInfoPtr_EncodeFrame_Public_Static_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663676);
			NativePlugin.NativeMethodInfoPtr_EncodeAudio_Public_Static_Void_Int32_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663677);
			NativePlugin.NativeMethodInfoPtr_EncodeFrameWithAudio_Public_Static_Void_Int32_IntPtr_IntPtr_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663678);
			NativePlugin.NativeMethodInfoPtr_Pause_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663679);
			NativePlugin.NativeMethodInfoPtr_Stop_Public_Static_Void_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663680);
			NativePlugin.NativeMethodInfoPtr_IsFileWritingComplete_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663681);
			NativePlugin.NativeMethodInfoPtr_SetTexturePointer_Public_Static_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663682);
			NativePlugin.NativeMethodInfoPtr_FreeRecorder_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663683);
			NativePlugin.NativeMethodInfoPtr_GetNumDroppedFrames_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663684);
			NativePlugin.NativeMethodInfoPtr_GetNumDroppedEncoderFrames_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663685);
			NativePlugin.NativeMethodInfoPtr_GetNumEncodedFrames_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663686);
			NativePlugin.NativeMethodInfoPtr_GetEncodedSeconds_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663687);
			NativePlugin.NativeMethodInfoPtr_GetFileSize_Public_Static_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663688);
			NativePlugin.NativeMethodInfoPtr_GetPluginVersion_Private_Static_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663689);
			NativePlugin.NativeMethodInfoPtr_GetVideoCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663690);
			NativePlugin.NativeMethodInfoPtr_GetAudioCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663691);
			NativePlugin.NativeMethodInfoPtr_GetAudioInputDeviceName_Private_Static_Boolean_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663692);
			NativePlugin.NativeMethodInfoPtr_GetContainerFileExtensions_Private_Static_Boolean_Int32_Int32_StringBuilder_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663693);
			NativePlugin.NativeMethodInfoPtr_SetLogFunction_Public_Static_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663694);
			NativePlugin.NativeMethodInfoPtr_SetErrorHandler_Public_Static_Void_Int32_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663695);
			NativePlugin.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, 100663696);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0000714F File Offset: 0x0000534F
		public NativePlugin(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00011A18 File Offset: 0x0000FC18
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00011A38 File Offset: 0x0000FC38
		public unsafe static string ScriptVersion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_ScriptVersion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_ScriptVersion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00011A50 File Offset: 0x0000FC50
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00011A70 File Offset: 0x0000FC70
		public unsafe static string ExpectedPluginVersion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_ExpectedPluginVersion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_ExpectedPluginVersion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00011A88 File Offset: 0x0000FC88
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00011AA8 File Offset: 0x0000FCA8
		public unsafe static string PluginName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_PluginName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_PluginName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00011AC0 File Offset: 0x0000FCC0
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00011AEB File Offset: 0x0000FCEB
		public unsafe static Il2CppStringArray PlatformNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_PlatformNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_PlatformNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00011B00 File Offset: 0x0000FD00
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00011B2B File Offset: 0x0000FD2B
		public unsafe static Il2CppStringArray VideoCodecNamesMacOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesMacOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesMacOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00011B40 File Offset: 0x0000FD40
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00011B6B File Offset: 0x0000FD6B
		public unsafe static Il2CppStringArray AudioCodecNamesMacOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesMacOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesMacOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00011B80 File Offset: 0x0000FD80
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00011BAB File Offset: 0x0000FDAB
		public unsafe static Il2CppStringArray VideoCodecNamesIOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesIOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesIOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00011BC0 File Offset: 0x0000FDC0
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00011BEB File Offset: 0x0000FDEB
		public unsafe static Il2CppStringArray AudioCodecNamesIOS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesIOS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesIOS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00011C00 File Offset: 0x0000FE00
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00011C2B File Offset: 0x0000FE2B
		public unsafe static Il2CppStringArray VideoCodecNamesAndroid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesAndroid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_VideoCodecNamesAndroid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00011C40 File Offset: 0x0000FE40
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00011C6B File Offset: 0x0000FE6B
		public unsafe static Il2CppStringArray AudioCodecNamesAndroid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesAndroid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_AudioCodecNamesAndroid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00011C80 File Offset: 0x0000FE80
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00011C9E File Offset: 0x0000FE9E
		public unsafe static int MaxRenderWidth
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_MaxRenderWidth, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_MaxRenderWidth, (void*)(&value));
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00011CB0 File Offset: 0x0000FEB0
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00011CCE File Offset: 0x0000FECE
		public unsafe static int MaxRenderHeight
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_MaxRenderHeight, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_MaxRenderHeight, (void*)(&value));
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00011CE0 File Offset: 0x0000FEE0
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00011CFE File Offset: 0x0000FEFE
		public unsafe static int PluginID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr_PluginID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr_PluginID, (void*)(&value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00011D10 File Offset: 0x0000FF10
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00011D2E File Offset: 0x0000FF2E
		public unsafe static IntPtr _renderEventFunction
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr__renderEventFunction, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr__renderEventFunction, (void*)(&value));
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00011D40 File Offset: 0x0000FF40
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00011D5E File Offset: 0x0000FF5E
		public unsafe static IntPtr _freeEventFunction
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NativePlugin.NativeFieldInfoPtr__freeEventFunction, (void*)(&intPtr));
				return intPtr;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NativePlugin.NativeFieldInfoPtr__freeEventFunction, (void*)(&value));
			}
		}

		// Token: 0x04000243 RID: 579
		private static readonly IntPtr NativeFieldInfoPtr_ScriptVersion;

		// Token: 0x04000244 RID: 580
		private static readonly IntPtr NativeFieldInfoPtr_ExpectedPluginVersion;

		// Token: 0x04000245 RID: 581
		private static readonly IntPtr NativeFieldInfoPtr_PluginName;

		// Token: 0x04000246 RID: 582
		private static readonly IntPtr NativeFieldInfoPtr_PlatformNames;

		// Token: 0x04000247 RID: 583
		private static readonly IntPtr NativeFieldInfoPtr_VideoCodecNamesMacOS;

		// Token: 0x04000248 RID: 584
		private static readonly IntPtr NativeFieldInfoPtr_AudioCodecNamesMacOS;

		// Token: 0x04000249 RID: 585
		private static readonly IntPtr NativeFieldInfoPtr_VideoCodecNamesIOS;

		// Token: 0x0400024A RID: 586
		private static readonly IntPtr NativeFieldInfoPtr_AudioCodecNamesIOS;

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_VideoCodecNamesAndroid;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_AudioCodecNamesAndroid;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_MaxRenderWidth;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_MaxRenderHeight;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_PluginID;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr__renderEventFunction;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr__freeEventFunction;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeMethodInfoPtr_AddAmbisonicSourceInstance_Public_Static_IntPtr_Int32_0;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAmbisonicSourceInstance_Public_Static_Void_IntPtr_0;

		// Token: 0x04000254 RID: 596
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAmbisonicWeights_Public_Static_Void_IntPtr_Single_Single_AmbisonicOrder_AmbisonicChannelOrder_Il2CppStructArray_1_Single_0;

		// Token: 0x04000255 RID: 597
		private static readonly IntPtr NativeMethodInfoPtr_EncodeMonoToAmbisonic_Public_Static_Void_IntPtr_Il2CppStructArray_1_Single_Int32_Int32_Int32_Il2CppStructArray_1_Single_Int32_Int32_AmbisonicOrder_0;

		// Token: 0x04000256 RID: 598
		private static readonly IntPtr NativeMethodInfoPtr_GetPixelFormatName_Public_Static_String_PixelFormat_0;

		// Token: 0x04000257 RID: 599
		private static readonly IntPtr NativeMethodInfoPtr_RenderThreadEvent_Public_Static_Void_PluginEvent_Int32_0;

		// Token: 0x04000258 RID: 600
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderCaptureEventFunction_Private_Static_get_IntPtr_0;

		// Token: 0x04000259 RID: 601
		private static readonly IntPtr NativeMethodInfoPtr_get_RenderFreeEventFunction_Private_Static_get_IntPtr_0;

		// Token: 0x0400025A RID: 602
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderEventFunc_Private_Static_IntPtr_0;

		// Token: 0x0400025B RID: 603
		private static readonly IntPtr NativeMethodInfoPtr_GetFreeResourcesEventFunc_Private_Static_IntPtr_0;

		// Token: 0x0400025C RID: 604
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Boolean_0;

		// Token: 0x0400025D RID: 605
		private static readonly IntPtr NativeMethodInfoPtr_Deinit_Public_Static_Void_0;

		// Token: 0x0400025E RID: 606
		private static readonly IntPtr NativeMethodInfoPtr_SetMicrophoneRecordingHint_Public_Static_Void_Boolean_MicrophoneRecordingOptions_0;

		// Token: 0x0400025F RID: 607
		private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersionString_Public_Static_String_0;

		// Token: 0x04000260 RID: 608
		private static readonly IntPtr NativeMethodInfoPtr_IsTrialVersion_Public_Static_Boolean_0;

		// Token: 0x04000261 RID: 609
		private static readonly IntPtr NativeMethodInfoPtr_IsBasicEdition_Public_Static_Boolean_0;

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoCodecCount_Public_Static_Int32_0;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeMethodInfoPtr_IsConfigureVideoCodecSupported_Public_Static_Boolean_Int32_0;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoCodecMediaApi_Public_Static_MediaApi_Int32_0;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureVideoCodec_Public_Static_Void_Int32_0;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoCodecName_Public_Static_String_Int32_0;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioCodecCount_Public_Static_Int32_0;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeMethodInfoPtr_IsConfigureAudioCodecSupported_Public_Static_Boolean_Int32_0;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioCodecMediaApi_Public_Static_MediaApi_Int32_0;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeMethodInfoPtr_ConfigureAudioCodec_Public_Static_Void_Int32_0;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioCodecName_Public_Static_String_Int32_0;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioInputDeviceCount_Public_Static_Int32_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioInputDeviceName_Public_Static_String_Int32_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioInputDeviceMediaApi_Public_Static_MediaApi_Int32_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_GetContainerFileExtensions_Public_Static_Il2CppStringArray_Int32_Int32_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr_CreateRecorderVideo_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_AudioCaptureSource_Int32_Int32_Int32_Int32_Boolean_VideoEncoderHints_0;

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeMethodInfoPtr_CreateRecorderImages_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Boolean_Int32_Boolean_Int32_ImageEncoderHints_0;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeMethodInfoPtr_CreateRecorderPipe_Public_Static_Int32_String_UInt32_UInt32_Single_Int32_Boolean_Int32_Boolean_0;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Static_Boolean_Int32_0;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr_IsNewFrameDue_Public_Static_Boolean_Int32_0;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeMethodInfoPtr_SetEncodedFrameLimit_Public_Static_Int32_Int32_UInt32_0;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeMethodInfoPtr_EncodeFrame_Public_Static_Void_Int32_IntPtr_0;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_EncodeAudio_Public_Static_Void_Int32_IntPtr_UInt32_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr_EncodeFrameWithAudio_Public_Static_Void_Int32_IntPtr_IntPtr_UInt32_0;

		// Token: 0x04000279 RID: 633
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Static_Void_Int32_0;

		// Token: 0x0400027A RID: 634
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Static_Void_Int32_Boolean_0;

		// Token: 0x0400027B RID: 635
		private static readonly IntPtr NativeMethodInfoPtr_IsFileWritingComplete_Public_Static_Boolean_Int32_0;

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeMethodInfoPtr_SetTexturePointer_Public_Static_Void_Int32_IntPtr_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeMethodInfoPtr_FreeRecorder_Public_Static_Void_Int32_0;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeMethodInfoPtr_GetNumDroppedFrames_Public_Static_UInt32_Int32_0;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeMethodInfoPtr_GetNumDroppedEncoderFrames_Public_Static_UInt32_Int32_0;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeMethodInfoPtr_GetNumEncodedFrames_Public_Static_UInt32_Int32_0;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeMethodInfoPtr_GetEncodedSeconds_Public_Static_UInt32_Int32_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeMethodInfoPtr_GetFileSize_Public_Static_UInt32_Int32_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_GetPluginVersion_Private_Static_IntPtr_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioCodecName_Private_Static_Boolean_Int32_StringBuilder_Int32_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioInputDeviceName_Private_Static_Boolean_Int32_StringBuilder_Int32_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_GetContainerFileExtensions_Private_Static_Boolean_Int32_Int32_StringBuilder_Int32_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_SetLogFunction_Public_Static_Void_IntPtr_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_SetErrorHandler_Public_Static_Void_Int32_IntPtr_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200002B RID: 43
		public enum Platform
		{
			// Token: 0x0400028C RID: 652
			Unknown = -2,
			// Token: 0x0400028D RID: 653
			Current,
			// Token: 0x0400028E RID: 654
			First,
			// Token: 0x0400028F RID: 655
			Windows = 0,
			// Token: 0x04000290 RID: 656
			macOS,
			// Token: 0x04000291 RID: 657
			iOS,
			// Token: 0x04000292 RID: 658
			Android,
			// Token: 0x04000293 RID: 659
			Count
		}

		// Token: 0x0200002C RID: 44
		public enum PixelFormat
		{
			// Token: 0x04000295 RID: 661
			RGBA32,
			// Token: 0x04000296 RID: 662
			BGRA32,
			// Token: 0x04000297 RID: 663
			YCbCr422_YUY2,
			// Token: 0x04000298 RID: 664
			YCbCr422_UYVY,
			// Token: 0x04000299 RID: 665
			YCbCr422_HDYC
		}

		// Token: 0x0200002D RID: 45
		public enum PluginEvent
		{
			// Token: 0x0400029B RID: 667
			CaptureFrameBuffer,
			// Token: 0x0400029C RID: 668
			FreeResources,
			// Token: 0x0400029D RID: 669
			Setup
		}

		// Token: 0x0200002E RID: 46
		[Flags]
		public enum MicrophoneRecordingOptions
		{
			// Token: 0x0400029F RID: 671
			None = 0,
			// Token: 0x040002A0 RID: 672
			MixWithOthers = 1,
			// Token: 0x040002A1 RID: 673
			DefaultToSpeaker = 2,
			// Token: 0x040002A2 RID: 674
			AllowBluetooth = 4
		}

		// Token: 0x0200002F RID: 47
		public sealed class ErrorHandlerDelegate : MulticastDelegate
		{
			// Token: 0x06000374 RID: 884 RVA: 0x00011D70 File Offset: 0x0000FF70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051711, XrefRangeEnd = 1051717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ErrorHandlerDelegate(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000375 RID: 885 RVA: 0x00011DE8 File Offset: 0x0000FFE8
			[CallerCount(0)]
			public unsafe void Invoke(int handle, int domain, int code, [In] string message)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref handle;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref domain;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000376 RID: 886 RVA: 0x00011E7C File Offset: 0x0001007C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051717, XrefRangeEnd = 1051725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int handle, int domain, int code, [In] string message, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref handle;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref domain;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(message);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_String_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000377 RID: 887 RVA: 0x00011F54 File Offset: 0x00010154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000378 RID: 888 RVA: 0x00011FB0 File Offset: 0x000101B0
			// Note: this type is marked as 'beforefieldinit'.
			static ErrorHandlerDelegate()
			{
				Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NativePlugin>.NativeClassPtr, "ErrorHandlerDelegate");
				NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr, 100663698);
				NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr, 100663699);
				NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_String_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr, 100663700);
				NativePlugin.ErrorHandlerDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NativePlugin.ErrorHandlerDelegate>.NativeClassPtr, 100663701);
			}

			// Token: 0x06000379 RID: 889 RVA: 0x00012021 File Offset: 0x00010221
			public ErrorHandlerDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600037A RID: 890 RVA: 0x0001202A File Offset: 0x0001022A
			public static implicit operator NativePlugin.ErrorHandlerDelegate(Action<int, int, int, string> A_0)
			{
				return DelegateSupport.ConvertDelegate<NativePlugin.ErrorHandlerDelegate>(A_0);
			}

			// Token: 0x0600037B RID: 891 RVA: 0x00012032 File Offset: 0x00010232
			public static NativePlugin.ErrorHandlerDelegate operator +(NativePlugin.ErrorHandlerDelegate A_0, NativePlugin.ErrorHandlerDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<NativePlugin.ErrorHandlerDelegate>();
			}

			// Token: 0x0600037C RID: 892 RVA: 0x00012040 File Offset: 0x00010240
			public static NativePlugin.ErrorHandlerDelegate operator -(NativePlugin.ErrorHandlerDelegate A_0, NativePlugin.ErrorHandlerDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<NativePlugin.ErrorHandlerDelegate>();
				}
				return delegate2;
			}

			// Token: 0x040002A3 RID: 675
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040002A4 RID: 676
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_Int32_String_0;

			// Token: 0x040002A5 RID: 677
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_Int32_String_AsyncCallback_Object_0;

			// Token: 0x040002A6 RID: 678
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
