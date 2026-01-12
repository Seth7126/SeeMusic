using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Unity.Collections;

namespace UnityEngine.Experimental.Audio
{
	// Token: 0x020000AE RID: 174
	public class AudioSampleProvider : Object
	{
		// Token: 0x060002C1 RID: 705 RVA: 0x000081F0 File Offset: 0x000063F0
		[CallerCount(0)]
		public unsafe void InvokeSampleFramesAvailable(int sampleFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleFrameCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSampleProvider.NativeMethodInfoPtr_InvokeSampleFramesAvailable_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x00008244 File Offset: 0x00006444
		[CallerCount(0)]
		public unsafe void InvokeSampleFramesOverflow(int droppedSampleFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref droppedSampleFrameCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSampleProvider.NativeMethodInfoPtr_InvokeSampleFramesOverflow_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00008298 File Offset: 0x00006498
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSampleProvider()
		{
			Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine.Experimental.Audio", "AudioSampleProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr);
			AudioSampleProvider.NativeFieldInfoPtr_sampleFramesAvailable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr, "sampleFramesAvailable");
			AudioSampleProvider.NativeFieldInfoPtr_sampleFramesOverflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr, "sampleFramesOverflow");
			AudioSampleProvider.NativeMethodInfoPtr_InvokeSampleFramesAvailable_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr, 100663433);
			AudioSampleProvider.NativeMethodInfoPtr_InvokeSampleFramesOverflow_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr, 100663434);
			AudioSampleProvider.InternalCreateSampleProviderDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalCreateSampleProviderDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalCreateSampleProvider");
			AudioSampleProvider.InternalRemoveDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalRemoveDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalRemove");
			AudioSampleProvider.InternalGetFormatInfoDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetFormatInfoDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetFormatInfo");
			AudioSampleProvider.InternalGetScriptingPtrDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetScriptingPtrDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetScriptingPtr");
			AudioSampleProvider.InternalSetScriptingPtrDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetScriptingPtrDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetScriptingPtr");
			AudioSampleProvider.InternalIsValidDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalIsValidDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalIsValid");
			AudioSampleProvider.InternalGetMaxSampleFrameCountDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetMaxSampleFrameCountDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetMaxSampleFrameCount");
			AudioSampleProvider.InternalGetAvailableSampleFrameCountDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetAvailableSampleFrameCountDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetAvailableSampleFrameCount");
			AudioSampleProvider.InternalGetFreeSampleFrameCountDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetFreeSampleFrameCountDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetFreeSampleFrameCount");
			AudioSampleProvider.InternalGetFreeSampleFrameCountLowThresholdDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetFreeSampleFrameCountLowThresholdDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetFreeSampleFrameCountLowThreshold");
			AudioSampleProvider.InternalSetFreeSampleFrameCountLowThresholdDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetFreeSampleFrameCountLowThresholdDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetFreeSampleFrameCountLowThreshold");
			AudioSampleProvider.InternalGetEnableSampleFramesAvailableEventsDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetEnableSampleFramesAvailableEventsDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetEnableSampleFramesAvailableEvents");
			AudioSampleProvider.InternalSetEnableSampleFramesAvailableEventsDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetEnableSampleFramesAvailableEventsDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetEnableSampleFramesAvailableEvents");
			AudioSampleProvider.InternalSetSampleFramesAvailableNativeHandlerDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetSampleFramesAvailableNativeHandlerDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetSampleFramesAvailableNativeHandler");
			AudioSampleProvider.InternalClearSampleFramesAvailableNativeHandlerDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalClearSampleFramesAvailableNativeHandlerDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalClearSampleFramesAvailableNativeHandler");
			AudioSampleProvider.InternalSetSampleFramesOverflowNativeHandlerDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetSampleFramesOverflowNativeHandlerDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetSampleFramesOverflowNativeHandler");
			AudioSampleProvider.InternalClearSampleFramesOverflowNativeHandlerDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalClearSampleFramesOverflowNativeHandlerDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalClearSampleFramesOverflowNativeHandler");
			AudioSampleProvider.InternalGetEnableSilencePaddingDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetEnableSilencePaddingDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetEnableSilencePadding");
			AudioSampleProvider.InternalSetEnableSilencePaddingDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalSetEnableSilencePaddingDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalSetEnableSilencePadding");
			AudioSampleProvider.InternalGetConsumeSampleFramesNativeFunctionPtrDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalGetConsumeSampleFramesNativeFunctionPtrDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalGetConsumeSampleFramesNativeFunctionPtr");
			AudioSampleProvider.InternalQueueSampleFramesDelegateField = IL2CPP.ResolveICall<AudioSampleProvider.InternalQueueSampleFramesDelegate>("UnityEngine.Experimental.Audio.AudioSampleProvider::InternalQueueSampleFrames");
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x000027B8 File Offset: 0x000009B8
		public AudioSampleProvider(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x00008454 File Offset: 0x00006654
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x00008488 File Offset: 0x00006688
		public unsafe AudioSampleProvider.SampleFramesHandler sampleFramesAvailable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSampleProvider.NativeFieldInfoPtr_sampleFramesAvailable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSampleProvider.SampleFramesHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSampleProvider.NativeFieldInfoPtr_sampleFramesAvailable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x000084B0 File Offset: 0x000066B0
		// (set) Token: 0x060002C8 RID: 712 RVA: 0x000084E4 File Offset: 0x000066E4
		public unsafe AudioSampleProvider.SampleFramesHandler sampleFramesOverflow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSampleProvider.NativeFieldInfoPtr_sampleFramesOverflow);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSampleProvider.SampleFramesHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSampleProvider.NativeFieldInfoPtr_sampleFramesOverflow), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000850C File Offset: 0x0000670C
		public static AudioSampleProvider Lookup(uint providerId, Object ownerObj, ushort trackIndex)
		{
			AudioSampleProvider audioSampleProvider = AudioSampleProvider.InternalGetScriptingPtr(providerId);
			bool flag = audioSampleProvider != null || !AudioSampleProvider.InternalIsValid(providerId);
			AudioSampleProvider audioSampleProvider2;
			if (flag)
			{
				audioSampleProvider2 = audioSampleProvider;
			}
			else
			{
				audioSampleProvider2 = new AudioSampleProvider(providerId, ownerObj, trackIndex);
			}
			return audioSampleProvider2;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x00008544 File Offset: 0x00006744
		public static AudioSampleProvider Create(ushort channelCount, uint sampleRate)
		{
			uint num = AudioSampleProvider.InternalCreateSampleProvider(channelCount, sampleRate);
			bool flag = !AudioSampleProvider.InternalIsValid(num);
			AudioSampleProvider audioSampleProvider;
			if (flag)
			{
				audioSampleProvider = null;
			}
			else
			{
				audioSampleProvider = new AudioSampleProvider(num, null, 0);
			}
			return audioSampleProvider;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x00008577 File Offset: 0x00006777
		public override void Finalize()
		{
			this.owner = null;
			this.Dispose();
		}

		// Token: 0x060002CC RID: 716 RVA: 0x00008594 File Offset: 0x00006794
		public void Dispose()
		{
			bool flag = this.id > 0U;
			if (flag)
			{
				AudioSampleProvider.InternalSetScriptingPtr(this.id, null);
				bool flag2 = this.owner == null;
				if (flag2)
				{
					AudioSampleProvider.InternalRemove(this.id);
				}
				this.id = 0U;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002CD RID: 717 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060002CE RID: 718 RVA: 0x00006B6F File Offset: 0x00004D6F
		public uint id
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x00006B6F File Offset: 0x00004D6F
		public ushort trackIndex
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00006B6F File Offset: 0x00004D6F
		public Object owner
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x000085EC File Offset: 0x000067EC
		public bool valid
		{
			get
			{
				return AudioSampleProvider.InternalIsValid(this.id);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x00006B6F File Offset: 0x00004D6F
		public ushort channelCount
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x00006B6F File Offset: 0x00004D6F
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x00006B6F File Offset: 0x00004D6F
		public uint sampleRate
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000860C File Offset: 0x0000680C
		public uint maxSampleFrameCount
		{
			get
			{
				return AudioSampleProvider.InternalGetMaxSampleFrameCount(this.id);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000862C File Offset: 0x0000682C
		public uint availableSampleFrameCount
		{
			get
			{
				return AudioSampleProvider.InternalGetAvailableSampleFrameCount(this.id);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000864C File Offset: 0x0000684C
		public uint freeSampleFrameCount
		{
			get
			{
				return AudioSampleProvider.InternalGetFreeSampleFrameCount(this.id);
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000866C File Offset: 0x0000686C
		// (set) Token: 0x060002DC RID: 732 RVA: 0x00008689 File Offset: 0x00006889
		public uint freeSampleFrameCountLowThreshold
		{
			get
			{
				return AudioSampleProvider.InternalGetFreeSampleFrameCountLowThreshold(this.id);
			}
			set
			{
				AudioSampleProvider.InternalSetFreeSampleFrameCountLowThreshold(this.id, value);
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000869C File Offset: 0x0000689C
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000086B9 File Offset: 0x000068B9
		public bool enableSampleFramesAvailableEvents
		{
			get
			{
				return AudioSampleProvider.InternalGetEnableSampleFramesAvailableEvents(this.id);
			}
			set
			{
				AudioSampleProvider.InternalSetEnableSampleFramesAvailableEvents(this.id, value);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000086CC File Offset: 0x000068CC
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x000086E9 File Offset: 0x000068E9
		public bool enableSilencePadding
		{
			get
			{
				return AudioSampleProvider.InternalGetEnableSilencePadding(this.id);
			}
			set
			{
				AudioSampleProvider.InternalSetEnableSilencePadding(this.id, value);
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00006B6F File Offset: 0x00004D6F
		public uint ConsumeSampleFrames(NativeArray<float> sampleFrames)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x00006B6F File Offset: 0x00004D6F
		public uint QueueSampleFrames(NativeArray<float> sampleFrames)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x00006B6F File Offset: 0x00004D6F
		public void add_sampleFramesAvailable(AudioSampleProvider.SampleFramesHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x00006B6F File Offset: 0x00004D6F
		public void remove_sampleFramesAvailable(AudioSampleProvider.SampleFramesHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00006B6F File Offset: 0x00004D6F
		public void add_sampleFramesOverflow(AudioSampleProvider.SampleFramesHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x00006B6F File Offset: 0x00004D6F
		public void remove_sampleFramesOverflow(AudioSampleProvider.SampleFramesHandler value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x000086F9 File Offset: 0x000068F9
		public void ClearSampleFramesAvailableNativeHandler()
		{
			AudioSampleProvider.InternalClearSampleFramesAvailableNativeHandler(this.id);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00008708 File Offset: 0x00006908
		public void ClearSampleFramesOverflowNativeHandler()
		{
			AudioSampleProvider.InternalClearSampleFramesOverflowNativeHandler(this.id);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00008717 File Offset: 0x00006917
		public static uint InternalCreateSampleProvider(ushort channelCount, uint sampleRate)
		{
			return AudioSampleProvider.InternalCreateSampleProviderDelegateField(channelCount, sampleRate);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000872B File Offset: 0x0000692B
		public static void InternalRemove(uint providerId)
		{
			AudioSampleProvider.InternalRemoveDelegateField(providerId);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000873B File Offset: 0x0000693B
		public static void InternalGetFormatInfo(uint providerId, out ushort chCount, out uint sRate)
		{
			AudioSampleProvider.InternalGetFormatInfoDelegateField(providerId, out chCount, out sRate);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x00008754 File Offset: 0x00006954
		public static AudioSampleProvider InternalGetScriptingPtr(uint providerId)
		{
			IntPtr intPtr = AudioSampleProvider.InternalGetScriptingPtrDelegateField(providerId);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSampleProvider>(intPtr2) : null;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00008787 File Offset: 0x00006987
		public static void InternalSetScriptingPtr(uint providerId, AudioSampleProvider provider)
		{
			AudioSampleProvider.InternalSetScriptingPtrDelegateField(providerId, IL2CPP.Il2CppObjectBaseToPtr(provider));
		}

		// Token: 0x060002EE RID: 750 RVA: 0x000087A0 File Offset: 0x000069A0
		public static bool InternalIsValid(uint providerId)
		{
			return AudioSampleProvider.InternalIsValidDelegateField(providerId);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x000087B0 File Offset: 0x000069B0
		public static uint InternalGetMaxSampleFrameCount(uint providerId)
		{
			return AudioSampleProvider.InternalGetMaxSampleFrameCountDelegateField(providerId);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x000087C0 File Offset: 0x000069C0
		public static uint InternalGetAvailableSampleFrameCount(uint providerId)
		{
			return AudioSampleProvider.InternalGetAvailableSampleFrameCountDelegateField(providerId);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x000087D0 File Offset: 0x000069D0
		public static uint InternalGetFreeSampleFrameCount(uint providerId)
		{
			return AudioSampleProvider.InternalGetFreeSampleFrameCountDelegateField(providerId);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x000087E0 File Offset: 0x000069E0
		public static uint InternalGetFreeSampleFrameCountLowThreshold(uint providerId)
		{
			return AudioSampleProvider.InternalGetFreeSampleFrameCountLowThresholdDelegateField(providerId);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x000087F0 File Offset: 0x000069F0
		public static void InternalSetFreeSampleFrameCountLowThreshold(uint providerId, uint sampleFrameCount)
		{
			AudioSampleProvider.InternalSetFreeSampleFrameCountLowThresholdDelegateField(providerId, sampleFrameCount);
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x00008804 File Offset: 0x00006A04
		public static bool InternalGetEnableSampleFramesAvailableEvents(uint providerId)
		{
			return AudioSampleProvider.InternalGetEnableSampleFramesAvailableEventsDelegateField(providerId);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x00008814 File Offset: 0x00006A14
		public static void InternalSetEnableSampleFramesAvailableEvents(uint providerId, bool enable)
		{
			AudioSampleProvider.InternalSetEnableSampleFramesAvailableEventsDelegateField(providerId, enable);
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x00008828 File Offset: 0x00006A28
		public static void InternalSetSampleFramesAvailableNativeHandler(uint providerId, IntPtr handler, IntPtr userData)
		{
			AudioSampleProvider.InternalSetSampleFramesAvailableNativeHandlerDelegateField(providerId, handler, userData);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x00008840 File Offset: 0x00006A40
		public static void InternalClearSampleFramesAvailableNativeHandler(uint providerId)
		{
			AudioSampleProvider.InternalClearSampleFramesAvailableNativeHandlerDelegateField(providerId);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x00008850 File Offset: 0x00006A50
		public static void InternalSetSampleFramesOverflowNativeHandler(uint providerId, IntPtr handler, IntPtr userData)
		{
			AudioSampleProvider.InternalSetSampleFramesOverflowNativeHandlerDelegateField(providerId, handler, userData);
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x00008868 File Offset: 0x00006A68
		public static void InternalClearSampleFramesOverflowNativeHandler(uint providerId)
		{
			AudioSampleProvider.InternalClearSampleFramesOverflowNativeHandlerDelegateField(providerId);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x00008878 File Offset: 0x00006A78
		public static bool InternalGetEnableSilencePadding(uint id)
		{
			return AudioSampleProvider.InternalGetEnableSilencePaddingDelegateField(id);
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00008888 File Offset: 0x00006A88
		public static void InternalSetEnableSilencePadding(uint id, bool enabled)
		{
			AudioSampleProvider.InternalSetEnableSilencePaddingDelegateField(id, enabled);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000889C File Offset: 0x00006A9C
		public static IntPtr InternalGetConsumeSampleFramesNativeFunctionPtr()
		{
			return AudioSampleProvider.InternalGetConsumeSampleFramesNativeFunctionPtrDelegateField();
		}

		// Token: 0x060002FD RID: 765 RVA: 0x000088A8 File Offset: 0x00006AA8
		public static uint InternalQueueSampleFrames(uint id, IntPtr interleavedSampleFrames, uint sampleFrameCount)
		{
			return AudioSampleProvider.InternalQueueSampleFramesDelegateField(id, interleavedSampleFrames, sampleFrameCount);
		}

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeFieldInfoPtr_sampleFramesAvailable;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeFieldInfoPtr_sampleFramesOverflow;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_InvokeSampleFramesAvailable_Private_Void_Int32_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_InvokeSampleFramesOverflow_Private_Void_Int32_0;

		// Token: 0x04000169 RID: 361
		private static readonly AudioSampleProvider.InternalCreateSampleProviderDelegate InternalCreateSampleProviderDelegateField;

		// Token: 0x0400016A RID: 362
		private static readonly AudioSampleProvider.InternalRemoveDelegate InternalRemoveDelegateField;

		// Token: 0x0400016B RID: 363
		private static readonly AudioSampleProvider.InternalGetFormatInfoDelegate InternalGetFormatInfoDelegateField;

		// Token: 0x0400016C RID: 364
		private static readonly AudioSampleProvider.InternalGetScriptingPtrDelegate InternalGetScriptingPtrDelegateField;

		// Token: 0x0400016D RID: 365
		private static readonly AudioSampleProvider.InternalSetScriptingPtrDelegate InternalSetScriptingPtrDelegateField;

		// Token: 0x0400016E RID: 366
		private static readonly AudioSampleProvider.InternalIsValidDelegate InternalIsValidDelegateField;

		// Token: 0x0400016F RID: 367
		private static readonly AudioSampleProvider.InternalGetMaxSampleFrameCountDelegate InternalGetMaxSampleFrameCountDelegateField;

		// Token: 0x04000170 RID: 368
		private static readonly AudioSampleProvider.InternalGetAvailableSampleFrameCountDelegate InternalGetAvailableSampleFrameCountDelegateField;

		// Token: 0x04000171 RID: 369
		private static readonly AudioSampleProvider.InternalGetFreeSampleFrameCountDelegate InternalGetFreeSampleFrameCountDelegateField;

		// Token: 0x04000172 RID: 370
		private static readonly AudioSampleProvider.InternalGetFreeSampleFrameCountLowThresholdDelegate InternalGetFreeSampleFrameCountLowThresholdDelegateField;

		// Token: 0x04000173 RID: 371
		private static readonly AudioSampleProvider.InternalSetFreeSampleFrameCountLowThresholdDelegate InternalSetFreeSampleFrameCountLowThresholdDelegateField;

		// Token: 0x04000174 RID: 372
		private static readonly AudioSampleProvider.InternalGetEnableSampleFramesAvailableEventsDelegate InternalGetEnableSampleFramesAvailableEventsDelegateField;

		// Token: 0x04000175 RID: 373
		private static readonly AudioSampleProvider.InternalSetEnableSampleFramesAvailableEventsDelegate InternalSetEnableSampleFramesAvailableEventsDelegateField;

		// Token: 0x04000176 RID: 374
		private static readonly AudioSampleProvider.InternalSetSampleFramesAvailableNativeHandlerDelegate InternalSetSampleFramesAvailableNativeHandlerDelegateField;

		// Token: 0x04000177 RID: 375
		private static readonly AudioSampleProvider.InternalClearSampleFramesAvailableNativeHandlerDelegate InternalClearSampleFramesAvailableNativeHandlerDelegateField;

		// Token: 0x04000178 RID: 376
		private static readonly AudioSampleProvider.InternalSetSampleFramesOverflowNativeHandlerDelegate InternalSetSampleFramesOverflowNativeHandlerDelegateField;

		// Token: 0x04000179 RID: 377
		private static readonly AudioSampleProvider.InternalClearSampleFramesOverflowNativeHandlerDelegate InternalClearSampleFramesOverflowNativeHandlerDelegateField;

		// Token: 0x0400017A RID: 378
		private static readonly AudioSampleProvider.InternalGetEnableSilencePaddingDelegate InternalGetEnableSilencePaddingDelegateField;

		// Token: 0x0400017B RID: 379
		private static readonly AudioSampleProvider.InternalSetEnableSilencePaddingDelegate InternalSetEnableSilencePaddingDelegateField;

		// Token: 0x0400017C RID: 380
		private static readonly AudioSampleProvider.InternalGetConsumeSampleFramesNativeFunctionPtrDelegate InternalGetConsumeSampleFramesNativeFunctionPtrDelegateField;

		// Token: 0x0400017D RID: 381
		private static readonly AudioSampleProvider.InternalQueueSampleFramesDelegate InternalQueueSampleFramesDelegateField;

		// Token: 0x020000AF RID: 175
		public sealed class SampleFramesHandler : MulticastDelegate
		{
			// Token: 0x060002FE RID: 766 RVA: 0x000088C0 File Offset: 0x00006AC0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 623833, RefRangeEnd = 623838, XrefRangeStart = 623833, XrefRangeEnd = 623838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SampleFramesHandler(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSampleProvider.SampleFramesHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSampleProvider.SampleFramesHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FF RID: 767 RVA: 0x00008938 File Offset: 0x00006B38
			[CallerCount(0)]
			public unsafe void Invoke(AudioSampleProvider provider, uint sampleFrameCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleFrameCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSampleProvider.SampleFramesHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AudioSampleProvider_UInt32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x000089A4 File Offset: 0x00006BA4
			// Note: this type is marked as 'beforefieldinit'.
			static SampleFramesHandler()
			{
				Il2CppClassPointerStore<AudioSampleProvider.SampleFramesHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioSampleProvider>.NativeClassPtr, "SampleFramesHandler");
				AudioSampleProvider.SampleFramesHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSampleProvider.SampleFramesHandler>.NativeClassPtr, 100663435);
				AudioSampleProvider.SampleFramesHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AudioSampleProvider_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSampleProvider.SampleFramesHandler>.NativeClassPtr, 100663436);
			}

			// Token: 0x06000301 RID: 769 RVA: 0x00002AAE File Offset: 0x00000CAE
			public SampleFramesHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000302 RID: 770 RVA: 0x000089E2 File Offset: 0x00006BE2
			public static implicit operator AudioSampleProvider.SampleFramesHandler(Action<AudioSampleProvider, uint> A_0)
			{
				return DelegateSupport.ConvertDelegate<AudioSampleProvider.SampleFramesHandler>(A_0);
			}

			// Token: 0x06000303 RID: 771 RVA: 0x000089EA File Offset: 0x00006BEA
			public static AudioSampleProvider.SampleFramesHandler operator +(AudioSampleProvider.SampleFramesHandler A_0, AudioSampleProvider.SampleFramesHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AudioSampleProvider.SampleFramesHandler>();
			}

			// Token: 0x06000304 RID: 772 RVA: 0x000089F8 File Offset: 0x00006BF8
			public static AudioSampleProvider.SampleFramesHandler operator -(AudioSampleProvider.SampleFramesHandler A_0, AudioSampleProvider.SampleFramesHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AudioSampleProvider.SampleFramesHandler>();
				}
				return delegate2;
			}

			// Token: 0x0400017E RID: 382
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400017F RID: 383
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AudioSampleProvider_UInt32_0;
		}

		// Token: 0x020000B0 RID: 176
		// (Invoke) Token: 0x06000306 RID: 774
		private delegate uint InternalCreateSampleProviderDelegate(ushort channelCount, uint sampleRate);

		// Token: 0x020000B1 RID: 177
		// (Invoke) Token: 0x06000308 RID: 776
		private delegate void InternalRemoveDelegate(uint providerId);

		// Token: 0x020000B2 RID: 178
		// (Invoke) Token: 0x0600030A RID: 778
		private delegate void InternalGetFormatInfoDelegate(uint providerId, [Out] IntPtr chCount, [Out] IntPtr sRate);

		// Token: 0x020000B3 RID: 179
		// (Invoke) Token: 0x0600030C RID: 780
		private delegate IntPtr InternalGetScriptingPtrDelegate(uint providerId);

		// Token: 0x020000B4 RID: 180
		// (Invoke) Token: 0x0600030E RID: 782
		private delegate void InternalSetScriptingPtrDelegate(uint providerId, IntPtr provider);

		// Token: 0x020000B5 RID: 181
		// (Invoke) Token: 0x06000310 RID: 784
		private delegate bool InternalIsValidDelegate(uint providerId);

		// Token: 0x020000B6 RID: 182
		// (Invoke) Token: 0x06000312 RID: 786
		private delegate uint InternalGetMaxSampleFrameCountDelegate(uint providerId);

		// Token: 0x020000B7 RID: 183
		// (Invoke) Token: 0x06000314 RID: 788
		private delegate uint InternalGetAvailableSampleFrameCountDelegate(uint providerId);

		// Token: 0x020000B8 RID: 184
		// (Invoke) Token: 0x06000316 RID: 790
		private delegate uint InternalGetFreeSampleFrameCountDelegate(uint providerId);

		// Token: 0x020000B9 RID: 185
		// (Invoke) Token: 0x06000318 RID: 792
		private delegate uint InternalGetFreeSampleFrameCountLowThresholdDelegate(uint providerId);

		// Token: 0x020000BA RID: 186
		// (Invoke) Token: 0x0600031A RID: 794
		private delegate void InternalSetFreeSampleFrameCountLowThresholdDelegate(uint providerId, uint sampleFrameCount);

		// Token: 0x020000BB RID: 187
		// (Invoke) Token: 0x0600031C RID: 796
		private delegate bool InternalGetEnableSampleFramesAvailableEventsDelegate(uint providerId);

		// Token: 0x020000BC RID: 188
		// (Invoke) Token: 0x0600031E RID: 798
		private delegate void InternalSetEnableSampleFramesAvailableEventsDelegate(uint providerId, bool enable);

		// Token: 0x020000BD RID: 189
		// (Invoke) Token: 0x06000320 RID: 800
		private delegate void InternalSetSampleFramesAvailableNativeHandlerDelegate(uint providerId, IntPtr handler, IntPtr userData);

		// Token: 0x020000BE RID: 190
		// (Invoke) Token: 0x06000322 RID: 802
		private delegate void InternalClearSampleFramesAvailableNativeHandlerDelegate(uint providerId);

		// Token: 0x020000BF RID: 191
		// (Invoke) Token: 0x06000324 RID: 804
		private delegate void InternalSetSampleFramesOverflowNativeHandlerDelegate(uint providerId, IntPtr handler, IntPtr userData);

		// Token: 0x020000C0 RID: 192
		// (Invoke) Token: 0x06000326 RID: 806
		private delegate void InternalClearSampleFramesOverflowNativeHandlerDelegate(uint providerId);

		// Token: 0x020000C1 RID: 193
		// (Invoke) Token: 0x06000328 RID: 808
		private delegate bool InternalGetEnableSilencePaddingDelegate(uint id);

		// Token: 0x020000C2 RID: 194
		// (Invoke) Token: 0x0600032A RID: 810
		private delegate void InternalSetEnableSilencePaddingDelegate(uint id, bool enabled);

		// Token: 0x020000C3 RID: 195
		// (Invoke) Token: 0x0600032C RID: 812
		private delegate IntPtr InternalGetConsumeSampleFramesNativeFunctionPtrDelegate();

		// Token: 0x020000C4 RID: 196
		// (Invoke) Token: 0x0600032E RID: 814
		private delegate uint InternalQueueSampleFramesDelegate(uint id, IntPtr interleavedSampleFrames, uint sampleFrameCount);
	}
}
