using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000032 RID: 50
	public class CaptureStats : Object
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00012724 File Offset: 0x00010924
		public unsafe float prop_Single_0
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_FPS_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00012774 File Offset: 0x00010974
		public unsafe float FramesTotal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_FramesTotal_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000396 RID: 918 RVA: 0x000127C4 File Offset: 0x000109C4
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00012814 File Offset: 0x00010A14
		public unsafe uint NumDroppedFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_NumDroppedFrames_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_NumDroppedFrames_Internal_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00012868 File Offset: 0x00010A68
		// (set) Token: 0x06000399 RID: 921 RVA: 0x000128B8 File Offset: 0x00010AB8
		public unsafe uint NumDroppedEncoderFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_NumDroppedEncoderFrames_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 442484, RefRangeEnd = 442492, XrefRangeStart = 442484, XrefRangeEnd = 442492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_NumDroppedEncoderFrames_Internal_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x0600039A RID: 922 RVA: 0x0001290C File Offset: 0x00010B0C
		// (set) Token: 0x0600039B RID: 923 RVA: 0x0001295C File Offset: 0x00010B5C
		public unsafe uint NumEncodedFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_NumEncodedFrames_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 29394, RefRangeEnd = 29396, XrefRangeStart = 29394, XrefRangeEnd = 29396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_NumEncodedFrames_Internal_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000129B0 File Offset: 0x00010BB0
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00012A00 File Offset: 0x00010C00
		public unsafe uint TotalEncodedSeconds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_TotalEncodedSeconds_Public_get_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_TotalEncodedSeconds_Internal_set_Void_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00012A54 File Offset: 0x00010C54
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00012AA4 File Offset: 0x00010CA4
		public unsafe AudioCaptureSource AudioCaptureSource
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_AudioCaptureSource_Internal_set_Void_AudioCaptureSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00012AF8 File Offset: 0x00010CF8
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00012B48 File Offset: 0x00010D48
		public unsafe int UnityAudioSampleRate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_UnityAudioSampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_UnityAudioSampleRate_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00012B9C File Offset: 0x00010D9C
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00012BEC File Offset: 0x00010DEC
		public unsafe int UnityAudioChannelCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_get_UnityAudioChannelCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_set_UnityAudioChannelCount_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00012C40 File Offset: 0x00010E40
		[CallerCount(0)]
		public unsafe void ResetFPS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_ResetFPS_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00012C84 File Offset: 0x00010E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052115, XrefRangeEnd = 1052116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFPS()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr_UpdateFPS_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00012CC8 File Offset: 0x00010EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1052116, XrefRangeEnd = 1052117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaptureStats()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaptureStats.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00012D14 File Offset: 0x00010F14
		// Note: this type is marked as 'beforefieldinit'.
		static CaptureStats()
		{
			Il2CppClassPointerStore<CaptureStats>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "CaptureStats");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr);
			CaptureStats.NativeFieldInfoPtr__numDroppedFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_numDroppedFrames");
			CaptureStats.NativeFieldInfoPtr__numDroppedEncoderFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_numDroppedEncoderFrames");
			CaptureStats.NativeFieldInfoPtr__numEncodedFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_numEncodedFrames");
			CaptureStats.NativeFieldInfoPtr__totalEncodedSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_totalEncodedSeconds");
			CaptureStats.NativeFieldInfoPtr__audioCaptureSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_audioCaptureSource");
			CaptureStats.NativeFieldInfoPtr__unityAudioSampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_unityAudioSampleRate");
			CaptureStats.NativeFieldInfoPtr__unityAudioChannelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_unityAudioChannelCount");
			CaptureStats.NativeFieldInfoPtr__fps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_fps");
			CaptureStats.NativeFieldInfoPtr__frameTotal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_frameTotal");
			CaptureStats.NativeFieldInfoPtr__frameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_frameCount");
			CaptureStats.NativeFieldInfoPtr__startFrameTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, "_startFrameTime");
			CaptureStats.NativeMethodInfoPtr_get_FPS_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663716);
			CaptureStats.NativeMethodInfoPtr_get_FramesTotal_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663717);
			CaptureStats.NativeMethodInfoPtr_get_NumDroppedFrames_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663718);
			CaptureStats.NativeMethodInfoPtr_set_NumDroppedFrames_Internal_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663719);
			CaptureStats.NativeMethodInfoPtr_get_NumDroppedEncoderFrames_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663720);
			CaptureStats.NativeMethodInfoPtr_set_NumDroppedEncoderFrames_Internal_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663721);
			CaptureStats.NativeMethodInfoPtr_get_NumEncodedFrames_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663722);
			CaptureStats.NativeMethodInfoPtr_set_NumEncodedFrames_Internal_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663723);
			CaptureStats.NativeMethodInfoPtr_get_TotalEncodedSeconds_Public_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663724);
			CaptureStats.NativeMethodInfoPtr_set_TotalEncodedSeconds_Internal_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663725);
			CaptureStats.NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663726);
			CaptureStats.NativeMethodInfoPtr_set_AudioCaptureSource_Internal_set_Void_AudioCaptureSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663727);
			CaptureStats.NativeMethodInfoPtr_get_UnityAudioSampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663728);
			CaptureStats.NativeMethodInfoPtr_set_UnityAudioSampleRate_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663729);
			CaptureStats.NativeMethodInfoPtr_get_UnityAudioChannelCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663730);
			CaptureStats.NativeMethodInfoPtr_set_UnityAudioChannelCount_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663731);
			CaptureStats.NativeMethodInfoPtr_ResetFPS_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663732);
			CaptureStats.NativeMethodInfoPtr_UpdateFPS_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663733);
			CaptureStats.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaptureStats>.NativeClassPtr, 100663734);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000714F File Offset: 0x0000534F
		public CaptureStats(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00012F9C File Offset: 0x0001119C
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00012FC4 File Offset: 0x000111C4
		public unsafe uint _numDroppedFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numDroppedFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numDroppedFrames)) = value;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00012FE8 File Offset: 0x000111E8
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00013010 File Offset: 0x00011210
		public unsafe uint _numDroppedEncoderFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numDroppedEncoderFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numDroppedEncoderFrames)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00013034 File Offset: 0x00011234
		// (set) Token: 0x060003AE RID: 942 RVA: 0x0001305C File Offset: 0x0001125C
		public unsafe uint _numEncodedFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numEncodedFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__numEncodedFrames)) = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00013080 File Offset: 0x00011280
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x000130A8 File Offset: 0x000112A8
		public unsafe uint _totalEncodedSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__totalEncodedSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__totalEncodedSeconds)) = value;
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x000130CC File Offset: 0x000112CC
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x000130F4 File Offset: 0x000112F4
		public unsafe AudioCaptureSource _audioCaptureSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__audioCaptureSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__audioCaptureSource)) = value;
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00013118 File Offset: 0x00011318
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00013140 File Offset: 0x00011340
		public unsafe int _unityAudioSampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__unityAudioSampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__unityAudioSampleRate)) = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00013164 File Offset: 0x00011364
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0001318C File Offset: 0x0001138C
		public unsafe int _unityAudioChannelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__unityAudioChannelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__unityAudioChannelCount)) = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x000131B0 File Offset: 0x000113B0
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x000131D8 File Offset: 0x000113D8
		public unsafe float _fps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__fps);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__fps)) = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x000131FC File Offset: 0x000113FC
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00013224 File Offset: 0x00011424
		public unsafe int _frameTotal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__frameTotal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__frameTotal)) = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00013248 File Offset: 0x00011448
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00013270 File Offset: 0x00011470
		public unsafe int _frameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__frameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__frameCount)) = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00013294 File Offset: 0x00011494
		// (set) Token: 0x060003BE RID: 958 RVA: 0x000132BC File Offset: 0x000114BC
		public unsafe float _startFrameTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__startFrameTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaptureStats.NativeFieldInfoPtr__startFrameTime)) = value;
			}
		}

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr__numDroppedFrames;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeFieldInfoPtr__numDroppedEncoderFrames;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeFieldInfoPtr__numEncodedFrames;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeFieldInfoPtr__totalEncodedSeconds;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeFieldInfoPtr__audioCaptureSource;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeFieldInfoPtr__unityAudioSampleRate;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeFieldInfoPtr__unityAudioChannelCount;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeFieldInfoPtr__fps;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeFieldInfoPtr__frameTotal;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeFieldInfoPtr__frameCount;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeFieldInfoPtr__startFrameTime;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_get_FPS_Public_get_Single_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_get_FramesTotal_Public_get_Single_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_get_NumDroppedFrames_Public_get_UInt32_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_set_NumDroppedFrames_Internal_set_Void_UInt32_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_get_NumDroppedEncoderFrames_Public_get_UInt32_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_set_NumDroppedEncoderFrames_Internal_set_Void_UInt32_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_get_NumEncodedFrames_Public_get_UInt32_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_set_NumEncodedFrames_Internal_set_Void_UInt32_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalEncodedSeconds_Public_get_UInt32_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_set_TotalEncodedSeconds_Internal_set_Void_UInt32_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioCaptureSource_Public_get_AudioCaptureSource_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioCaptureSource_Internal_set_Void_AudioCaptureSource_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_get_UnityAudioSampleRate_Public_get_Int32_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityAudioSampleRate_Internal_set_Void_Int32_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_get_UnityAudioChannelCount_Public_get_Int32_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityAudioChannelCount_Internal_set_Void_Int32_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_ResetFPS_Internal_Void_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFPS_Internal_Void_0;

		// Token: 0x040002D8 RID: 728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
