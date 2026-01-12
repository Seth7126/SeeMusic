using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;
using UnityEngine;

namespace VideoKit.Devices.Outputs
{
	// Token: 0x02000060 RID: 96
	public sealed class AudioClipOutput : AudioOutput
	{
		// Token: 0x0600045C RID: 1116 RVA: 0x00015F78 File Offset: 0x00014178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111967, XrefRangeEnd = 1111979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClipOutput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipOutput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00015FC4 File Offset: 0x000141C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111979, XrefRangeEnd = 1111994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Update(AudioBuffer audioBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(audioBuffer));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00016024 File Offset: 0x00014224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111994, XrefRangeEnd = 1111999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00016068 File Offset: 0x00014268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1112021, RefRangeEnd = 1112023, XrefRangeStart = 1111999, XrefRangeEnd = 1112021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClip ToClip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClipOutput.NativeMethodInfoPtr_ToClip_Public_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x000160C0 File Offset: 0x000142C0
		// Note: this type is marked as 'beforefieldinit'.
		static AudioClipOutput()
		{
			Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices.Outputs", "AudioClipOutput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr);
			AudioClipOutput.NativeFieldInfoPtr_sampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, "sampleBuffer");
			AudioClipOutput.NativeFieldInfoPtr_fence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, "fence");
			AudioClipOutput.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, "sampleRate");
			AudioClipOutput.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, "channelCount");
			AudioClipOutput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, 100663741);
			AudioClipOutput.NativeMethodInfoPtr_Update_Public_Virtual_Void_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, 100663742);
			AudioClipOutput.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, 100663743);
			AudioClipOutput.NativeMethodInfoPtr_ToClip_Public_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClipOutput>.NativeClassPtr, 100663744);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00016190 File Offset: 0x00014390
		public AudioClipOutput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0001619C File Offset: 0x0001439C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000161D0 File Offset: 0x000143D0
		public unsafe MemoryStream sampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_sampleBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MemoryStream>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_sampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000161F8 File Offset: 0x000143F8
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0001622C File Offset: 0x0001442C
		public unsafe global::Il2CppSystem.Object fence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_fence);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_fence), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00016254 File Offset: 0x00014454
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0001627C File Offset: 0x0001447C
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x000162A0 File Offset: 0x000144A0
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000162C8 File Offset: 0x000144C8
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClipOutput.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeFieldInfoPtr_sampleBuffer;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeFieldInfoPtr_fence;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_Void_AudioBuffer_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_ToClip_Public_AudioClip_0;
	}
}
