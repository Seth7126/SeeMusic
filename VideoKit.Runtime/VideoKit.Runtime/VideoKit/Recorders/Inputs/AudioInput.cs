using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using VideoKit.Recorders.Clocks;

namespace VideoKit.Recorders.Inputs
{
	// Token: 0x0200006D RID: 109
	public sealed class AudioInput : global::Il2CppSystem.Object
	{
		// Token: 0x06000511 RID: 1297 RVA: 0x000190DC File Offset: 0x000172DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112533, XrefRangeEnd = 1112536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioInput(MediaRecorder recorder, IClock clock, AudioListener listener)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(listener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00019170 File Offset: 0x00017370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112536, XrefRangeEnd = 1112538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioInput(MediaRecorder recorder, AudioListener listener)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(listener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000191EC File Offset: 0x000173EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioInput(MediaRecorder recorder, IClock clock, AudioSource source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00019280 File Offset: 0x00017480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioInput(MediaRecorder recorder, AudioSource source)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000192FC File Offset: 0x000174FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112538, XrefRangeEnd = 1112542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00019340 File Offset: 0x00017540
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1112557, RefRangeEnd = 1112562, XrefRangeStart = 1112542, XrefRangeEnd = 1112557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioInput(MediaRecorder recorder, IClock clock, GameObject gameObject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clock);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr__ctor_Private_Void_MediaRecorder_IClock_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000193D4 File Offset: 0x000175D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1112562, XrefRangeEnd = 1112568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSampleBuffer(Il2CppStructArray<float> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.NativeMethodInfoPtr_OnSampleBuffer_Private_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00019430 File Offset: 0x00017630
		// Note: this type is marked as 'beforefieldinit'.
		static AudioInput()
		{
			Il2CppClassPointerStore<AudioInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Recorders.Inputs", "AudioInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioInput>.NativeClassPtr);
			AudioInput.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, "recorder");
			AudioInput.NativeFieldInfoPtr_clock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, "clock");
			AudioInput.NativeFieldInfoPtr_attachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, "attachment");
			AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663806);
			AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663807);
			AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663808);
			AudioInput.NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663809);
			AudioInput.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663810);
			AudioInput.NativeMethodInfoPtr__ctor_Private_Void_MediaRecorder_IClock_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663811);
			AudioInput.NativeMethodInfoPtr_OnSampleBuffer_Private_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, 100663812);
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x000030C0 File Offset: 0x000012C0
		public AudioInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x00019528 File Offset: 0x00017728
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001955C File Offset: 0x0001775C
		public unsafe MediaRecorder recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_recorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_recorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00019584 File Offset: 0x00017784
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x000195B8 File Offset: 0x000177B8
		public unsafe IClock clock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_clock);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IClock>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_clock), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x000195E0 File Offset: 0x000177E0
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x00019614 File Offset: 0x00017814
		public unsafe AudioInput.AudioInputAttachment attachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_attachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioInput.AudioInputAttachment>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.NativeFieldInfoPtr_attachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeFieldInfoPtr_clock;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeFieldInfoPtr_attachment;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioListener_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioListener_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_IClock_AudioSource_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaRecorder_AudioSource_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_MediaRecorder_IClock_GameObject_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_OnSampleBuffer_Private_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x0200006E RID: 110
		public class AudioInputAttachment : MonoBehaviour
		{
			// Token: 0x06000520 RID: 1312 RVA: 0x0001963C File Offset: 0x0001783C
			[CallerCount(0)]
			public unsafe void OnAudioFilterRead(Il2CppStructArray<float> data, int channels)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.AudioInputAttachment.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000521 RID: 1313 RVA: 0x000196A8 File Offset: 0x000178A8
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AudioInputAttachment()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioInput.AudioInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000522 RID: 1314 RVA: 0x000196F4 File Offset: 0x000178F4
			// Note: this type is marked as 'beforefieldinit'.
			static AudioInputAttachment()
			{
				Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioInput>.NativeClassPtr, "AudioInputAttachment");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr);
				AudioInput.AudioInputAttachment.NativeFieldInfoPtr_sampleBufferDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr, "sampleBufferDelegate");
				AudioInput.AudioInputAttachment.NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr, 100663813);
				AudioInput.AudioInputAttachment.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioInput.AudioInputAttachment>.NativeClassPtr, 100663814);
			}

			// Token: 0x06000523 RID: 1315 RVA: 0x00005DA7 File Offset: 0x00003FA7
			public AudioInputAttachment(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001975C File Offset: 0x0001795C
			// (set) Token: 0x06000525 RID: 1317 RVA: 0x00019790 File Offset: 0x00017990
			public unsafe Action<Il2CppStructArray<float>> sampleBufferDelegate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.AudioInputAttachment.NativeFieldInfoPtr_sampleBufferDelegate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppStructArray<float>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioInput.AudioInputAttachment.NativeFieldInfoPtr_sampleBufferDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003DC RID: 988
			private static readonly IntPtr NativeFieldInfoPtr_sampleBufferDelegate;

			// Token: 0x040003DD RID: 989
			private static readonly IntPtr NativeMethodInfoPtr_OnAudioFilterRead_Private_Void_Il2CppStructArray_1_Single_Int32_0;

			// Token: 0x040003DE RID: 990
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
