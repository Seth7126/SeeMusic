using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200000F RID: 15
	public sealed class AudioClip : Object
	{
		// Token: 0x06000032 RID: 50 RVA: 0x00002AE0 File Offset: 0x00000CE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170309, XrefRangeEnd = 1170315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClip()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioClip>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002B2C File Offset: 0x00000D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170315, XrefRangeEnd = 1170317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetData(AudioClip clip, [Out] Il2CppStructArray<float> data, int numSamples, int samplesOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numSamples;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samplesOffset;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_GetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			*data = ((intPtr4 == 0) ? null : new Il2CppStructArray(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002BDC File Offset: 0x00000DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170317, XrefRangeEnd = 1170319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SetData(AudioClip clip, Il2CppStructArray<float> data, int numsamples, int samplesOffset)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numsamples;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref samplesOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_SetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002C74 File Offset: 0x00000E74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170319, XrefRangeEnd = 1170321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip Construct_Internal()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_Construct_Internal_Private_Static_AudioClip_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002CBC File Offset: 0x00000EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170321, XrefRangeEnd = 1170323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_GetName_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002D08 File Offset: 0x00000F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1170323, XrefRangeEnd = 1170325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateUserSound(string name, int lengthSamples, int channels, int frequency, bool stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthSamples;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frequency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_CreateUserSound_Private_Void_String_Int32_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000038 RID: 56 RVA: 0x00002DB0 File Offset: 0x00000FB0
		public unsafe float length
		{
			[CallerCount(41)]
			[CachedScanResults(RefRangeStart = 1170327, RefRangeEnd = 1170368, XrefRangeStart = 1170325, XrefRangeEnd = 1170327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_get_length_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00002E00 File Offset: 0x00001000
		public unsafe int samples
		{
			[CallerCount(208)]
			[CachedScanResults(RefRangeStart = 1170370, RefRangeEnd = 1170578, XrefRangeStart = 1170368, XrefRangeEnd = 1170370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_get_samples_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600003A RID: 58 RVA: 0x00002E50 File Offset: 0x00001050
		public unsafe int channels
		{
			[CallerCount(287)]
			[CachedScanResults(RefRangeStart = 1170580, RefRangeEnd = 1170867, XrefRangeStart = 1170578, XrefRangeEnd = 1170580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_get_channels_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00002EA0 File Offset: 0x000010A0
		public unsafe int frequency
		{
			[CallerCount(80)]
			[CachedScanResults(RefRangeStart = 1170869, RefRangeEnd = 1170949, XrefRangeStart = 1170867, XrefRangeEnd = 1170869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_get_frequency_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002EF0 File Offset: 0x000010F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1170951, RefRangeEnd = 1170952, XrefRangeStart = 1170949, XrefRangeEnd = 1170951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UnloadAudioData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_UnloadAudioData_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00002F40 File Offset: 0x00001140
		public unsafe AudioDataLoadState loadState
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1170954, RefRangeEnd = 1170957, XrefRangeStart = 1170952, XrefRangeEnd = 1170954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_get_loadState_Public_get_AudioDataLoadState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002F90 File Offset: 0x00001190
		[CallerCount(85)]
		[CachedScanResults(RefRangeStart = 1170975, RefRangeEnd = 1171060, XrefRangeStart = 1170957, XrefRangeEnd = 1170975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetData(Il2CppStructArray<float> data, int offsetSamples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_GetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600003F RID: 63 RVA: 0x0000300C File Offset: 0x0000120C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 1171079, RefRangeEnd = 1171107, XrefRangeStart = 1171060, XrefRangeEnd = 1171079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetData(Il2CppStructArray<float> data, int offsetSamples)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offsetSamples;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_SetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00003088 File Offset: 0x00001288
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 1171108, RefRangeEnd = 1171137, XrefRangeStart = 1171107, XrefRangeEnd = 1171108, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthSamples;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frequency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003134 File Offset: 0x00001334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1171149, RefRangeEnd = 1171150, XrefRangeStart = 1171137, XrefRangeEnd = 1171149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, AudioClip.PCMReaderCallback pcmreadercallback, AudioClip.PCMSetPositionCallback pcmsetpositioncallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthSamples;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channels;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frequency;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stream;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pcmreadercallback);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pcmsetpositioncallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_PCMReaderCallback_PCMSetPositionCallback_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x06000042 RID: 66 RVA: 0x00003210 File Offset: 0x00001410
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171150, XrefRangeEnd = 1171154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_m_PCMReaderCallback(AudioClip.PCMReaderCallback value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_add_m_PCMReaderCallback_Private_add_Void_PCMReaderCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000326C File Offset: 0x0000146C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171154, XrefRangeEnd = 1171158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_m_PCMReaderCallback(AudioClip.PCMReaderCallback value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_remove_m_PCMReaderCallback_Private_rem_Void_PCMReaderCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x000032C8 File Offset: 0x000014C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171158, XrefRangeEnd = 1171162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_add_m_PCMSetPositionCallback_Private_add_Void_PCMSetPositionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00003324 File Offset: 0x00001524
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1171162, XrefRangeEnd = 1171166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_m_PCMSetPositionCallback(AudioClip.PCMSetPositionCallback value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_remove_m_PCMSetPositionCallback_Private_rem_Void_PCMSetPositionCallback_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00003380 File Offset: 0x00001580
		[CallerCount(0)]
		public unsafe void InvokePCMReaderCallback_Internal(Il2CppStructArray<float> data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_InvokePCMReaderCallback_Internal_Private_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x000033DC File Offset: 0x000015DC
		[CallerCount(0)]
		public unsafe void InvokePCMSetPositionCallback_Internal(int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref position;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.NativeMethodInfoPtr_InvokePCMSetPositionCallback_Internal_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003430 File Offset: 0x00001630
		// Note: this type is marked as 'beforefieldinit'.
		static AudioClip()
		{
			Il2CppClassPointerStore<AudioClip>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AudioModule.dll", "UnityEngine", "AudioClip");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioClip>.NativeClassPtr);
			AudioClip.NativeFieldInfoPtr_m_PCMReaderCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, "m_PCMReaderCallback");
			AudioClip.NativeFieldInfoPtr_m_PCMSetPositionCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, "m_PCMSetPositionCallback");
			AudioClip.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663316);
			AudioClip.NativeMethodInfoPtr_GetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663317);
			AudioClip.NativeMethodInfoPtr_SetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663318);
			AudioClip.NativeMethodInfoPtr_Construct_Internal_Private_Static_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663319);
			AudioClip.NativeMethodInfoPtr_GetName_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663320);
			AudioClip.NativeMethodInfoPtr_CreateUserSound_Private_Void_String_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663321);
			AudioClip.NativeMethodInfoPtr_get_length_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663322);
			AudioClip.NativeMethodInfoPtr_get_samples_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663323);
			AudioClip.NativeMethodInfoPtr_get_channels_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663324);
			AudioClip.NativeMethodInfoPtr_get_frequency_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663325);
			AudioClip.NativeMethodInfoPtr_UnloadAudioData_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663326);
			AudioClip.NativeMethodInfoPtr_get_loadState_Public_get_AudioDataLoadState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663327);
			AudioClip.NativeMethodInfoPtr_GetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663328);
			AudioClip.NativeMethodInfoPtr_SetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663329);
			AudioClip.NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663330);
			AudioClip.NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_PCMReaderCallback_PCMSetPositionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663331);
			AudioClip.NativeMethodInfoPtr_add_m_PCMReaderCallback_Private_add_Void_PCMReaderCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663332);
			AudioClip.NativeMethodInfoPtr_remove_m_PCMReaderCallback_Private_rem_Void_PCMReaderCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663333);
			AudioClip.NativeMethodInfoPtr_add_m_PCMSetPositionCallback_Private_add_Void_PCMSetPositionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663334);
			AudioClip.NativeMethodInfoPtr_remove_m_PCMSetPositionCallback_Private_rem_Void_PCMSetPositionCallback_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663335);
			AudioClip.NativeMethodInfoPtr_InvokePCMReaderCallback_Internal_Private_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663336);
			AudioClip.NativeMethodInfoPtr_InvokePCMSetPositionCallback_Internal_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, 100663337);
			AudioClip.get_isReadyToPlayDelegateField = IL2CPP.ResolveICall<AudioClip.get_isReadyToPlayDelegate>("UnityEngine.AudioClip::get_isReadyToPlay");
			AudioClip.get_loadTypeDelegateField = IL2CPP.ResolveICall<AudioClip.get_loadTypeDelegate>("UnityEngine.AudioClip::get_loadType");
			AudioClip.LoadAudioDataDelegateField = IL2CPP.ResolveICall<AudioClip.LoadAudioDataDelegate>("UnityEngine.AudioClip::LoadAudioData");
			AudioClip.get_preloadAudioDataDelegateField = IL2CPP.ResolveICall<AudioClip.get_preloadAudioDataDelegate>("UnityEngine.AudioClip::get_preloadAudioData");
			AudioClip.get_ambisonicDelegateField = IL2CPP.ResolveICall<AudioClip.get_ambisonicDelegate>("UnityEngine.AudioClip::get_ambisonic");
			AudioClip.get_loadInBackgroundDelegateField = IL2CPP.ResolveICall<AudioClip.get_loadInBackgroundDelegate>("UnityEngine.AudioClip::get_loadInBackground");
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000369A File Offset: 0x0000189A
		public AudioClip(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600004A RID: 74 RVA: 0x000036A4 File Offset: 0x000018A4
		// (set) Token: 0x0600004B RID: 75 RVA: 0x000036D8 File Offset: 0x000018D8
		public unsafe AudioClip.PCMReaderCallback m_PCMReaderCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClip.NativeFieldInfoPtr_m_PCMReaderCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip.PCMReaderCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClip.NativeFieldInfoPtr_m_PCMReaderCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00003700 File Offset: 0x00001900
		// (set) Token: 0x0600004D RID: 77 RVA: 0x00003734 File Offset: 0x00001934
		public unsafe AudioClip.PCMSetPositionCallback m_PCMSetPositionCallback
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClip.NativeFieldInfoPtr_m_PCMSetPositionCallback);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip.PCMSetPositionCallback>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioClip.NativeFieldInfoPtr_m_PCMSetPositionCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00003759 File Offset: 0x00001959
		public bool isReadyToPlay
		{
			get
			{
				return AudioClip.get_isReadyToPlayDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600004F RID: 79 RVA: 0x0000376B File Offset: 0x0000196B
		public AudioClipLoadType loadType
		{
			get
			{
				return AudioClip.get_loadTypeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000377D File Offset: 0x0000197D
		public bool LoadAudioData()
		{
			return AudioClip.LoadAudioDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000051 RID: 81 RVA: 0x0000378F File Offset: 0x0000198F
		public bool preloadAudioData
		{
			get
			{
				return AudioClip.get_preloadAudioDataDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000037A1 File Offset: 0x000019A1
		public bool ambisonic
		{
			get
			{
				return AudioClip.get_ambisonicDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000053 RID: 83 RVA: 0x000037B3 File Offset: 0x000019B3
		public bool loadInBackground
		{
			get
			{
				return AudioClip.get_loadInBackgroundDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000037C8 File Offset: 0x000019C8
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream)
		{
			return AudioClip.Create(name, lengthSamples, channels, frequency, stream);
		}

		// Token: 0x06000055 RID: 85 RVA: 0x000037E8 File Offset: 0x000019E8
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, AudioClip.PCMReaderCallback pcmreadercallback)
		{
			return AudioClip.Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, null);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00003808 File Offset: 0x00001A08
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool _3D, bool stream, AudioClip.PCMReaderCallback pcmreadercallback, AudioClip.PCMSetPositionCallback pcmsetpositioncallback)
		{
			return AudioClip.Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, pcmsetpositioncallback);
		}

		// Token: 0x06000057 RID: 87 RVA: 0x0000382C File Offset: 0x00001A2C
		public static AudioClip Create(string name, int lengthSamples, int channels, int frequency, bool stream, AudioClip.PCMReaderCallback pcmreadercallback)
		{
			return AudioClip.Create(name, lengthSamples, channels, frequency, stream, pcmreadercallback, null);
		}

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr_m_PCMReaderCallback;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_m_PCMSetPositionCallback;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Private_Static_Boolean_AudioClip_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeMethodInfoPtr_Construct_Internal_Private_Static_AudioClip_0;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Private_String_0;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeMethodInfoPtr_CreateUserSound_Private_Void_String_Int32_Int32_Int32_Boolean_0;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeMethodInfoPtr_get_length_Public_get_Single_0;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeMethodInfoPtr_get_samples_Public_get_Int32_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_get_channels_Public_get_Int32_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_frequency_Public_get_Int32_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_UnloadAudioData_Public_Boolean_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_get_loadState_Public_get_AudioDataLoadState_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_GetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Boolean_Il2CppStructArray_1_Single_Int32_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_AudioClip_String_Int32_Int32_Int32_Boolean_PCMReaderCallback_PCMSetPositionCallback_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_add_m_PCMReaderCallback_Private_add_Void_PCMReaderCallback_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_remove_m_PCMReaderCallback_Private_rem_Void_PCMReaderCallback_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_add_m_PCMSetPositionCallback_Private_add_Void_PCMSetPositionCallback_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_remove_m_PCMSetPositionCallback_Private_rem_Void_PCMSetPositionCallback_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_InvokePCMReaderCallback_Internal_Private_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_InvokePCMSetPositionCallback_Internal_Private_Void_Int32_0;

		// Token: 0x04000073 RID: 115
		private static readonly AudioClip.get_isReadyToPlayDelegate get_isReadyToPlayDelegateField;

		// Token: 0x04000074 RID: 116
		private static readonly AudioClip.get_loadTypeDelegate get_loadTypeDelegateField;

		// Token: 0x04000075 RID: 117
		private static readonly AudioClip.LoadAudioDataDelegate LoadAudioDataDelegateField;

		// Token: 0x04000076 RID: 118
		private static readonly AudioClip.get_preloadAudioDataDelegate get_preloadAudioDataDelegateField;

		// Token: 0x04000077 RID: 119
		private static readonly AudioClip.get_ambisonicDelegate get_ambisonicDelegateField;

		// Token: 0x04000078 RID: 120
		private static readonly AudioClip.get_loadInBackgroundDelegate get_loadInBackgroundDelegateField;

		// Token: 0x02000010 RID: 16
		public sealed class PCMReaderCallback : MulticastDelegate
		{
			// Token: 0x06000058 RID: 88 RVA: 0x00003850 File Offset: 0x00001A50
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PCMReaderCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioClip.PCMReaderCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.PCMReaderCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000059 RID: 89 RVA: 0x000038C8 File Offset: 0x00001AC8
			[CallerCount(0)]
			public unsafe void Invoke(Il2CppStructArray<float> data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.PCMReaderCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600005A RID: 90 RVA: 0x00003921 File Offset: 0x00001B21
			// Note: this type is marked as 'beforefieldinit'.
			static PCMReaderCallback()
			{
				Il2CppClassPointerStore<AudioClip.PCMReaderCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, "PCMReaderCallback");
				AudioClip.PCMReaderCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip.PCMReaderCallback>.NativeClassPtr, 100663338);
				AudioClip.PCMReaderCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip.PCMReaderCallback>.NativeClassPtr, 100663339);
			}

			// Token: 0x0600005B RID: 91 RVA: 0x00002AAE File Offset: 0x00000CAE
			public PCMReaderCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600005C RID: 92 RVA: 0x0000395F File Offset: 0x00001B5F
			public static implicit operator AudioClip.PCMReaderCallback(Action<Il2CppStructArray<float>> A_0)
			{
				return DelegateSupport.ConvertDelegate<AudioClip.PCMReaderCallback>(A_0);
			}

			// Token: 0x0600005D RID: 93 RVA: 0x00003967 File Offset: 0x00001B67
			public static AudioClip.PCMReaderCallback operator +(AudioClip.PCMReaderCallback A_0, AudioClip.PCMReaderCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AudioClip.PCMReaderCallback>();
			}

			// Token: 0x0600005E RID: 94 RVA: 0x00003975 File Offset: 0x00001B75
			public static AudioClip.PCMReaderCallback operator -(AudioClip.PCMReaderCallback A_0, AudioClip.PCMReaderCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AudioClip.PCMReaderCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000079 RID: 121
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400007A RID: 122
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Il2CppStructArray_1_Single_0;
		}

		// Token: 0x02000011 RID: 17
		public sealed class PCMSetPositionCallback : MulticastDelegate
		{
			// Token: 0x0600005F RID: 95 RVA: 0x00003988 File Offset: 0x00001B88
			[CallerCount(188)]
			[CachedScanResults(RefRangeStart = 343958, RefRangeEnd = 344146, XrefRangeStart = 343958, XrefRangeEnd = 344146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PCMSetPositionCallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioClip.PCMSetPositionCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.PCMSetPositionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000060 RID: 96 RVA: 0x00003A00 File Offset: 0x00001C00
			[CallerCount(0)]
			public unsafe void Invoke(int position)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref position;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioClip.PCMSetPositionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000061 RID: 97 RVA: 0x00003A54 File Offset: 0x00001C54
			// Note: this type is marked as 'beforefieldinit'.
			static PCMSetPositionCallback()
			{
				Il2CppClassPointerStore<AudioClip.PCMSetPositionCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AudioClip>.NativeClassPtr, "PCMSetPositionCallback");
				AudioClip.PCMSetPositionCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip.PCMSetPositionCallback>.NativeClassPtr, 100663340);
				AudioClip.PCMSetPositionCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioClip.PCMSetPositionCallback>.NativeClassPtr, 100663341);
			}

			// Token: 0x06000062 RID: 98 RVA: 0x00002AAE File Offset: 0x00000CAE
			public PCMSetPositionCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000063 RID: 99 RVA: 0x00003A92 File Offset: 0x00001C92
			public static implicit operator AudioClip.PCMSetPositionCallback(Action<int> A_0)
			{
				return DelegateSupport.ConvertDelegate<AudioClip.PCMSetPositionCallback>(A_0);
			}

			// Token: 0x06000064 RID: 100 RVA: 0x00003A9A File Offset: 0x00001C9A
			public static AudioClip.PCMSetPositionCallback operator +(AudioClip.PCMSetPositionCallback A_0, AudioClip.PCMSetPositionCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AudioClip.PCMSetPositionCallback>();
			}

			// Token: 0x06000065 RID: 101 RVA: 0x00003AA8 File Offset: 0x00001CA8
			public static AudioClip.PCMSetPositionCallback operator -(AudioClip.PCMSetPositionCallback A_0, AudioClip.PCMSetPositionCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AudioClip.PCMSetPositionCallback>();
				}
				return delegate2;
			}

			// Token: 0x0400007B RID: 123
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400007C RID: 124
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_0;
		}

		// Token: 0x02000012 RID: 18
		// (Invoke) Token: 0x06000067 RID: 103
		private delegate bool get_isReadyToPlayDelegate(IntPtr @this);

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000069 RID: 105
		private delegate AudioClipLoadType get_loadTypeDelegate(IntPtr @this);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x0600006B RID: 107
		private delegate bool LoadAudioDataDelegate(IntPtr @this);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600006D RID: 109
		private delegate bool get_preloadAudioDataDelegate(IntPtr @this);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x0600006F RID: 111
		private delegate bool get_ambisonicDelegate(IntPtr @this);

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000071 RID: 113
		private delegate bool get_loadInBackgroundDelegate(IntPtr @this);
	}
}
