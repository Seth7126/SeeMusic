using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Runtime.InteropServices;
using Il2CppSystem.Threading.Tasks;
using VideoKit.Internal;
using VideoKit.Utilities;

namespace VideoKit.Devices
{
	// Token: 0x02000049 RID: 73
	public sealed class AudioDevice : MediaDevice
	{
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000369 RID: 873 RVA: 0x000119A8 File Offset: 0x0000FBA8
		public unsafe bool echoCancellationSupported
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111348, XrefRangeEnd = 1111349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_get_echoCancellationSupported_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600036A RID: 874 RVA: 0x000119F8 File Offset: 0x0000FBF8
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00011A48 File Offset: 0x0000FC48
		public unsafe bool echoCancellation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111349, XrefRangeEnd = 1111351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_get_echoCancellation_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111351, XrefRangeEnd = 1111353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_set_echoCancellation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00011A9C File Offset: 0x0000FC9C
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00011AEC File Offset: 0x0000FCEC
		public unsafe int sampleRate
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111353, XrefRangeEnd = 1111355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111355, XrefRangeEnd = 1111357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_set_sampleRate_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00011B40 File Offset: 0x0000FD40
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00011B90 File Offset: 0x0000FD90
		public unsafe int channelCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111357, XrefRangeEnd = 1111359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_get_channelCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111359, XrefRangeEnd = 1111361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_set_channelCount_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00011BE4 File Offset: 0x0000FDE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111389, RefRangeEnd = 1111390, XrefRangeStart = 1111361, XrefRangeEnd = 1111389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartRunning(Action<AudioBuffer> handler)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_AudioBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00011C40 File Offset: 0x0000FE40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111390, XrefRangeEnd = 1111401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopRunning()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00011C84 File Offset: 0x0000FE84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111402, RefRangeEnd = 1111403, XrefRangeStart = 1111401, XrefRangeEnd = 1111402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaDevice.PermissionStatus> CheckPermissions(bool request = true)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref request;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaDevice.PermissionStatus>>(intPtr3) : null;
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00011CE0 File Offset: 0x0000FEE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1111416, RefRangeEnd = 1111418, XrefRangeStart = 1111403, XrefRangeEnd = 1111416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<AudioDevice>> Discover(bool configureAudioSession = true)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref configureAudioSession;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<AudioDevice>>>(intPtr3) : null;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00011D3C File Offset: 0x0000FF3C
		public unsafe int priority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_get_priority_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00011D8C File Offset: 0x0000FF8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111418, XrefRangeEnd = 1111422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00011DD8 File Offset: 0x0000FFD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1111443, RefRangeEnd = 1111444, XrefRangeStart = 1111422, XrefRangeEnd = 1111443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<Il2CppReferenceArray<AudioDevice>> DiscoverNative()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Il2CppReferenceArray<AudioDevice>>>(intPtr3) : null;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00011E20 File Offset: 0x00010020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111444, XrefRangeEnd = 1111488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnDiscoverMicrophones(IntPtr context, IntPtr devices, int count)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref devices;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_OnDiscoverMicrophones_Private_Static_Void_IntPtr_IntPtr_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00011E8C File Offset: 0x0001008C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111488, XrefRangeEnd = 1111497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnAudioBuffer(IntPtr context, IntPtr sampleBuffer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleBuffer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.NativeMethodInfoPtr_OnAudioBuffer_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00011EE4 File Offset: 0x000100E4
		// Note: this type is marked as 'beforefieldinit'.
		static AudioDevice()
		{
			Il2CppClassPointerStore<AudioDevice>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Devices", "AudioDevice");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr);
			AudioDevice.NativeFieldInfoPtr_streamHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "streamHandle");
			AudioDevice.NativeFieldInfoPtr_lifecycleHelper = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "lifecycleHelper");
			AudioDevice.NativeMethodInfoPtr_get_echoCancellationSupported_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663629);
			AudioDevice.NativeMethodInfoPtr_get_echoCancellation_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663630);
			AudioDevice.NativeMethodInfoPtr_set_echoCancellation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663631);
			AudioDevice.NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663632);
			AudioDevice.NativeMethodInfoPtr_set_sampleRate_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663633);
			AudioDevice.NativeMethodInfoPtr_get_channelCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663634);
			AudioDevice.NativeMethodInfoPtr_set_channelCount_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663635);
			AudioDevice.NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_AudioBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663636);
			AudioDevice.NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663637);
			AudioDevice.NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663638);
			AudioDevice.NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663639);
			AudioDevice.NativeMethodInfoPtr_get_priority_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663640);
			AudioDevice.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663642);
			AudioDevice.NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663643);
			AudioDevice.NativeMethodInfoPtr_OnDiscoverMicrophones_Private_Static_Void_IntPtr_IntPtr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663644);
			AudioDevice.NativeMethodInfoPtr_OnAudioBuffer_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, 100663645);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0001207C File Offset: 0x0001027C
		public AudioDevice(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00012088 File Offset: 0x00010288
		// (set) Token: 0x0600037C RID: 892 RVA: 0x000120B0 File Offset: 0x000102B0
		public unsafe GCHandle streamHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.NativeFieldInfoPtr_streamHandle);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.NativeFieldInfoPtr_streamHandle)) = value;
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600037D RID: 893 RVA: 0x000120D4 File Offset: 0x000102D4
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00012108 File Offset: 0x00010308
		public unsafe LifecycleHelper lifecycleHelper
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.NativeFieldInfoPtr_lifecycleHelper);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LifecycleHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.NativeFieldInfoPtr_lifecycleHelper), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeFieldInfoPtr_streamHandle;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeFieldInfoPtr_lifecycleHelper;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_get_echoCancellationSupported_Public_get_Boolean_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_get_echoCancellation_Public_get_Boolean_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_set_echoCancellation_Public_set_Void_Boolean_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_get_sampleRate_Public_get_Int32_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_set_sampleRate_Public_set_Void_Int32_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_get_channelCount_Public_get_Int32_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_set_channelCount_Public_set_Void_Int32_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_StartRunning_Public_Void_Action_1_AudioBuffer_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_StopRunning_Public_Virtual_Void_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_CheckPermissions_Public_Static_Task_1_PermissionStatus_Boolean_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_Discover_Public_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_Boolean_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_get_priority_Private_get_Int32_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_DiscoverNative_Private_Static_Task_1_Il2CppReferenceArray_1_AudioDevice_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_OnDiscoverMicrophones_Private_Static_Void_IntPtr_IntPtr_Int32_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_OnAudioBuffer_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x0200004A RID: 74
		[ObfuscatedName("VideoKit.Devices.AudioDevice/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique : Object
		{
			// Token: 0x0600037F RID: 895 RVA: 0x00012130 File Offset: 0x00010330
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000380 RID: 896 RVA: 0x0001217C File Offset: 0x0001037C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111304, XrefRangeEnd = 1111305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _StartRunning_b__0(IntPtr sampleBuffer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sampleBuffer;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000381 RID: 897 RVA: 0x000121D0 File Offset: 0x000103D0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique()
			{
				Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_handler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr, "handler");
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_field_Public_AudioDevice_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr, "<>4__this");
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr, 100663646);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique>.NativeClassPtr, 100663647);
			}

			// Token: 0x06000382 RID: 898 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x06000383 RID: 899 RVA: 0x0001224C File Offset: 0x0001044C
			// (set) Token: 0x06000384 RID: 900 RVA: 0x00012280 File Offset: 0x00010480
			public unsafe Action<AudioBuffer> handler
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_handler);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AudioBuffer>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_handler), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x06000385 RID: 901 RVA: 0x000122A8 File Offset: 0x000104A8
			// (set) Token: 0x06000386 RID: 902 RVA: 0x000122DC File Offset: 0x000104DC
			public unsafe AudioDevice field_Public_AudioDevice_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_field_Public_AudioDevice_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioDevice>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedAc1AuhaAuUnique.NativeFieldInfoPtr_field_Public_AudioDevice_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002B7 RID: 695
			private static readonly IntPtr NativeFieldInfoPtr_handler;

			// Token: 0x040002B8 RID: 696
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_AudioDevice_0;

			// Token: 0x040002B9 RID: 697
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002BA RID: 698
			private static readonly IntPtr NativeMethodInfoPtr__StartRunning_b__0_Internal_Void_IntPtr_0;
		}

		// Token: 0x0200004B RID: 75
		[ObfuscatedName("VideoKit.Devices.AudioDevice/<Discover>d__14")]
		public sealed class _Discover_d__14 : ValueType
		{
			// Token: 0x06000387 RID: 903 RVA: 0x00012304 File Offset: 0x00010504
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111305, XrefRangeEnd = 1111337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice._Discover_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000388 RID: 904 RVA: 0x0001234C File Offset: 0x0001054C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111337, XrefRangeEnd = 1111343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice._Discover_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000389 RID: 905 RVA: 0x000123AC File Offset: 0x000105AC
			// Note: this type is marked as 'beforefieldinit'.
			static _Discover_d__14()
			{
				Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "<Discover>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr);
				AudioDevice._Discover_d__14.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, "<>1__state");
				AudioDevice._Discover_d__14.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, "<>t__builder");
				AudioDevice._Discover_d__14.NativeFieldInfoPtr_configureAudioSession = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, "configureAudioSession");
				AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, "<>u__1");
				AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, "<>u__2");
				AudioDevice._Discover_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, 100663648);
				AudioDevice._Discover_d__14.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr, 100663649);
			}

			// Token: 0x0600038A RID: 906 RVA: 0x000033EF File Offset: 0x000015EF
			public _Discover_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600038B RID: 907 RVA: 0x00012463 File Offset: 0x00010663
			public _Discover_d__14()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDevice._Discover_d__14>.NativeClassPtr))
			{
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x0600038C RID: 908 RVA: 0x00012478 File Offset: 0x00010678
			// (set) Token: 0x0600038D RID: 909 RVA: 0x000124A0 File Offset: 0x000106A0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x0600038E RID: 910 RVA: 0x000124C4 File Offset: 0x000106C4
			// (set) Token: 0x0600038F RID: 911 RVA: 0x000124F8 File Offset: 0x000106F8
			public unsafe AsyncTaskMethodBuilder<Il2CppReferenceArray<AudioDevice>> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<Il2CppReferenceArray<AudioDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000390 RID: 912 RVA: 0x00012520 File Offset: 0x00010720
			// (set) Token: 0x06000391 RID: 913 RVA: 0x00012548 File Offset: 0x00010748
			public unsafe bool configureAudioSession
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr_configureAudioSession);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr_configureAudioSession)) = value;
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000392 RID: 914 RVA: 0x0001256C File Offset: 0x0001076C
			// (set) Token: 0x06000393 RID: 915 RVA: 0x000125A0 File Offset: 0x000107A0
			public unsafe TaskAwaiter<VideoKit.Status> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<VideoKit.Status>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x06000394 RID: 916 RVA: 0x000125C8 File Offset: 0x000107C8
			// (set) Token: 0x06000395 RID: 917 RVA: 0x000125FC File Offset: 0x000107FC
			public unsafe TaskAwaiter<Il2CppReferenceArray<AudioDevice>> __u__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<Il2CppReferenceArray<AudioDevice>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice._Discover_d__14.NativeFieldInfoPtr___u__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002BB RID: 699
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040002BC RID: 700
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040002BD RID: 701
			private static readonly IntPtr NativeFieldInfoPtr_configureAudioSession;

			// Token: 0x040002BE RID: 702
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040002BF RID: 703
			private static readonly IntPtr NativeFieldInfoPtr___u__2;

			// Token: 0x040002C0 RID: 704
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002C1 RID: 705
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x0200004C RID: 76
		[ObfuscatedName("VideoKit.Devices.AudioDevice/<>c__DisplayClass22_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedIndeUnique : Object
		{
			// Token: 0x06000396 RID: 918 RVA: 0x00012624 File Offset: 0x00010824
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedIndeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000397 RID: 919 RVA: 0x00012670 File Offset: 0x00010870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111343, XrefRangeEnd = 1111348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AudioDevice _OnDiscoverMicrophones_b__0(int idx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref idx;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__OnDiscoverMicrophones_b__0_Internal_AudioDevice_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioDevice>(intPtr3) : null;
				}
			}

			// Token: 0x06000398 RID: 920 RVA: 0x000126D8 File Offset: 0x000108D8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedIndeUnique()
			{
				Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, "devices");
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, 100663650);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeMethodInfoPtr__OnDiscoverMicrophones_b__0_Internal_AudioDevice_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique>.NativeClassPtr, 100663651);
			}

			// Token: 0x06000399 RID: 921 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedIndeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x0600039A RID: 922 RVA: 0x00012740 File Offset: 0x00010940
			// (set) Token: 0x0600039B RID: 923 RVA: 0x00012768 File Offset: 0x00010968
			public unsafe IntPtr devices
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioDevice.ObjectCompilerGeneratedNPrivateSealedIndeUnique.NativeFieldInfoPtr_devices)) = value;
				}
			}

			// Token: 0x040002C2 RID: 706
			private static readonly IntPtr NativeFieldInfoPtr_devices;

			// Token: 0x040002C3 RID: 707
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002C4 RID: 708
			private static readonly IntPtr NativeMethodInfoPtr__OnDiscoverMicrophones_b__0_Internal_AudioDevice_Int32_0;
		}

		// Token: 0x0200004D RID: 77
		[ObfuscatedName("VideoKit.Devices.AudioDevice/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique : Object
		{
			// Token: 0x0600039C RID: 924 RVA: 0x0001278C File Offset: 0x0001098C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600039D RID: 925 RVA: 0x000127D8 File Offset: 0x000109D8
			[CallerCount(0)]
			public unsafe int _OnDiscoverMicrophones_b__22_1(AudioDevice microphone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(microphone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeMethodInfoPtr__OnDiscoverMicrophones_b__22_1_Internal_Int32_AudioDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600039E RID: 926 RVA: 0x00012840 File Offset: 0x00010A40
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique()
			{
				Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioDevice>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr, "<>9");
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9__22_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr, "<>9__22_1");
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr, 100663653);
				AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeMethodInfoPtr__OnDiscoverMicrophones_b__22_1_Internal_Int32_AudioDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>.NativeClassPtr, 100663654);
			}

			// Token: 0x0600039F RID: 927 RVA: 0x000030C0 File Offset: 0x000012C0
			public ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x060003A0 RID: 928 RVA: 0x000128BC File Offset: 0x00010ABC
			// (set) Token: 0x060003A1 RID: 929 RVA: 0x000128E7 File Offset: 0x00010AE7
			public unsafe static AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x060003A2 RID: 930 RVA: 0x000128FC File Offset: 0x00010AFC
			// (set) Token: 0x060003A3 RID: 931 RVA: 0x00012927 File Offset: 0x00010B27
			public unsafe static Func<AudioDevice, int> __9__22_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9__22_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AudioDevice, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AudioDevice.ObjectCompilerGeneratedNPrivateSealedObFu2AuInUnique.NativeFieldInfoPtr___9__22_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002C5 RID: 709
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002C6 RID: 710
			private static readonly IntPtr NativeFieldInfoPtr___9__22_1;

			// Token: 0x040002C7 RID: 711
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002C8 RID: 712
			private static readonly IntPtr NativeMethodInfoPtr__OnDiscoverMicrophones_b__22_1_Internal_Int32_AudioDevice_0;
		}
	}
}
