using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using Unity.Collections;
using VideoKit.Internal;

namespace VideoKit
{
	// Token: 0x02000007 RID: 7
	public sealed class MediaRecorder : Object
	{
		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023F4 File Offset: 0x000005F4
		public unsafe ValueTuple<int, int> frameSize
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1108877, RefRangeEnd = 1108882, XrefRangeStart = 1108871, XrefRangeEnd = 1108877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_get_frameSize_Public_get_ValueTuple_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ValueTuple<int, int>(intPtr);
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002440 File Offset: 0x00000640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1108884, RefRangeEnd = 1108885, XrefRangeStart = 1108882, XrefRangeEnd = 1108884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitFrame<T>(Il2CppArrayBase<T> pixelBuffer, long timestamp) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.MethodInfoStoreGeneric_CommitFrame_Public_Void_Il2CppArrayBase_1_T_Int64_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000024AC File Offset: 0x000006AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1108886, RefRangeEnd = 1108888, XrefRangeStart = 1108885, XrefRangeEnd = 1108886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitFrame<T>(NativeArray<T> pixelBuffer, long timestamp) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.MethodInfoStoreGeneric_CommitFrame_Public_Void_NativeArray_1_T_Int64_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002518 File Offset: 0x00000718
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1108891, RefRangeEnd = 1108895, XrefRangeStart = 1108888, XrefRangeEnd = 1108891, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitFrame(void* pixelBuffer, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pixelBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_ptr_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002584 File Offset: 0x00000784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1108897, RefRangeEnd = 1108898, XrefRangeStart = 1108895, XrefRangeEnd = 1108897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitSamples(Il2CppStructArray<float> sampleBuffer, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000025F0 File Offset: 0x000007F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108898, XrefRangeEnd = 1108902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitSamples(NativeArray<float> sampleBuffer, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_NativeArray_1_Single_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000265C File Offset: 0x0000085C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1108905, RefRangeEnd = 1108910, XrefRangeStart = 1108902, XrefRangeEnd = 1108905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitSamples(float* sampleBuffer, int sampleCount, long timestamp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timestamp;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_ptr_Single_Int32_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000026DC File Offset: 0x000008DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1108935, RefRangeEnd = 1108938, XrefRangeStart = 1108910, XrefRangeEnd = 1108935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<string> FinishWriting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_FinishWriting_Public_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002734 File Offset: 0x00000934
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1108952, RefRangeEnd = 1108955, XrefRangeStart = 1108938, XrefRangeEnd = 1108952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<MediaRecorder> Create(MediaFormat format, int width = 0, int height = 0, float frameRate = 0f, int sampleRate = 0, int channelCount = 0, int videoBitRate = 10000000, int keyframeInterval = 2, float compressionQuality = 0.8f, int audioBitRate = 64000, string prefix = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref format;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref compressionQuality;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_Create_Public_Static_Task_1_MediaRecorder_MediaFormat_Int32_Int32_Single_Int32_Int32_Int32_Int32_Single_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<MediaRecorder>>(intPtr3) : null;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002854 File Offset: 0x00000A54
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1108959, RefRangeEnd = 1108971, XrefRangeStart = 1108955, XrefRangeEnd = 1108959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MediaRecorder(IntPtr recorder, MediaFormat format)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recorder;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_MediaFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000028C4 File Offset: 0x00000AC4
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 524847, RefRangeEnd = 524889, XrefRangeStart = 524847, XrefRangeEnd = 524889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator IntPtr(MediaRecorder recorder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(recorder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaRecorder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000291C File Offset: 0x00000B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108971, XrefRangeEnd = 1108984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateMP4(int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitRate, int keyframeInterval, int audioBitRate, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateMP4_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002A14 File Offset: 0x00000C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108984, XrefRangeEnd = 1108997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateHEVC(int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitRate, int keyframeInterval, int audioBitRate, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateHEVC_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002B0C File Offset: 0x00000D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108997, XrefRangeEnd = 1109010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateGIF(int width, int height, float frameRate, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateGIF_Private_Static_MediaRecorder_Int32_Int32_Single_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002BA4 File Offset: 0x00000DA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109010, XrefRangeEnd = 1109023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateWAV(int sampleRate, int channelCount, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sampleRate;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateWAV_Private_Static_MediaRecorder_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002C28 File Offset: 0x00000E28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109023, XrefRangeEnd = 1109036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateWEBM(int width, int height, float frameRate, int sampleRate, int channelCount, int videoBitRate, int keyframeInterval, int audioBitRate, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameRate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref videoBitRate;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyframeInterval;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioBitRate;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateWEBM_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002D20 File Offset: 0x00000F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109036, XrefRangeEnd = 1109047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MediaRecorder CreateJPEG(int width, int height, float quality, string prefix)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref quality;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreateJPEG_Private_Static_MediaRecorder_Int32_Int32_Single_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaRecorder>(intPtr3) : null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002DB8 File Offset: 0x00000FB8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1109075, RefRangeEnd = 1109087, XrefRangeStart = 1109047, XrefRangeEnd = 1109075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string CreatePath(string extension = null, string prefix = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(extension);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_CreatePath_Internal_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002E24 File Offset: 0x00001024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109087, XrefRangeEnd = 1109112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnInitialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002E58 File Offset: 0x00001058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1109112, XrefRangeEnd = 1109132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void OnFinishWriting(IntPtr context, IntPtr path)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref context;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref path;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder.NativeMethodInfoPtr_OnFinishWriting_Private_Static_Void_IntPtr_IntPtr_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002EB0 File Offset: 0x000010B0
		// Note: this type is marked as 'beforefieldinit'.
		static MediaRecorder()
		{
			Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit", "MediaRecorder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr);
			MediaRecorder.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, "format");
			MediaRecorder.NativeFieldInfoPtr_recorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, "recorder");
			MediaRecorder.NativeFieldInfoPtr_directory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, "directory");
			MediaRecorder.NativeFieldInfoPtr_ValidSampleRates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, "ValidSampleRates");
			MediaRecorder.NativeMethodInfoPtr_get_frameSize_Public_get_ValueTuple_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663302);
			MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_Il2CppArrayBase_1_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663303);
			MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_NativeArray_1_T_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663304);
			MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_ptr_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663305);
			MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663306);
			MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_NativeArray_1_Single_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663307);
			MediaRecorder.NativeMethodInfoPtr_CommitSamples_Public_Void_ptr_Single_Int32_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663308);
			MediaRecorder.NativeMethodInfoPtr_FinishWriting_Public_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663309);
			MediaRecorder.NativeMethodInfoPtr_Create_Public_Static_Task_1_MediaRecorder_MediaFormat_Int32_Int32_Single_Int32_Int32_Int32_Int32_Single_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663310);
			MediaRecorder.NativeMethodInfoPtr__ctor_Private_Void_IntPtr_MediaFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663311);
			MediaRecorder.NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaRecorder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663312);
			MediaRecorder.NativeMethodInfoPtr_CreateMP4_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663313);
			MediaRecorder.NativeMethodInfoPtr_CreateHEVC_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663314);
			MediaRecorder.NativeMethodInfoPtr_CreateGIF_Private_Static_MediaRecorder_Int32_Int32_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663315);
			MediaRecorder.NativeMethodInfoPtr_CreateWAV_Private_Static_MediaRecorder_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663316);
			MediaRecorder.NativeMethodInfoPtr_CreateWEBM_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663317);
			MediaRecorder.NativeMethodInfoPtr_CreateJPEG_Private_Static_MediaRecorder_Int32_Int32_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663318);
			MediaRecorder.NativeMethodInfoPtr_CreatePath_Internal_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663319);
			MediaRecorder.NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663320);
			MediaRecorder.NativeMethodInfoPtr_OnFinishWriting_Private_Static_Void_IntPtr_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, 100663321);
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000030C0 File Offset: 0x000012C0
		public MediaRecorder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000030CC File Offset: 0x000012CC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000030F4 File Offset: 0x000012F4
		public unsafe MediaFormat format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder.NativeFieldInfoPtr_format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder.NativeFieldInfoPtr_format)) = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00003118 File Offset: 0x00001318
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00003140 File Offset: 0x00001340
		public unsafe IntPtr recorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder.NativeFieldInfoPtr_recorder);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder.NativeFieldInfoPtr_recorder)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00003164 File Offset: 0x00001364
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00003184 File Offset: 0x00001384
		public unsafe static string directory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MediaRecorder.NativeFieldInfoPtr_directory, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaRecorder.NativeFieldInfoPtr_directory, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002E RID: 46 RVA: 0x0000319C File Offset: 0x0000139C
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000031C7 File Offset: 0x000013C7
		public unsafe static Il2CppStructArray<int> ValidSampleRates
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MediaRecorder.NativeFieldInfoPtr_ValidSampleRates, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MediaRecorder.NativeFieldInfoPtr_ValidSampleRates, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_format;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_recorder;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeFieldInfoPtr_directory;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeFieldInfoPtr_ValidSampleRates;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_frameSize_Public_get_ValueTuple_2_Int32_Int32_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Void_Il2CppArrayBase_1_T_Int64_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Void_NativeArray_1_T_Int64_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_CommitFrame_Public_Void_ptr_Void_Int64_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_CommitSamples_Public_Void_Il2CppStructArray_1_Single_Int64_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_CommitSamples_Public_Void_NativeArray_1_Single_Int64_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_CommitSamples_Public_Void_ptr_Single_Int32_Int64_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_FinishWriting_Public_Task_1_String_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Task_1_MediaRecorder_MediaFormat_Int32_Int32_Single_Int32_Int32_Int32_Int32_Single_Int32_String_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_IntPtr_MediaFormat_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_IntPtr_MediaRecorder_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_CreateMP4_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_CreateHEVC_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_CreateGIF_Private_Static_MediaRecorder_Int32_Int32_Single_String_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_CreateWAV_Private_Static_MediaRecorder_Int32_Int32_String_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_CreateWEBM_Private_Static_MediaRecorder_Int32_Int32_Single_Int32_Int32_Int32_Int32_Int32_String_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_CreateJPEG_Private_Static_MediaRecorder_Int32_Int32_Single_String_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_CreatePath_Internal_Static_String_String_String_0;

		// Token: 0x04000025 RID: 37
		private static readonly IntPtr NativeMethodInfoPtr_OnInitialize_Private_Static_Void_0;

		// Token: 0x04000026 RID: 38
		private static readonly IntPtr NativeMethodInfoPtr_OnFinishWriting_Private_Static_Void_IntPtr_IntPtr_0;

		// Token: 0x02000008 RID: 8
		[ObfuscatedName("VideoKit.MediaRecorder/<Create>d__10")]
		public sealed class _Create_d__10 : ValueType
		{
			// Token: 0x06000030 RID: 48 RVA: 0x000031DC File Offset: 0x000013DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108725, XrefRangeEnd = 1108865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder._Create_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000031 RID: 49 RVA: 0x00003224 File Offset: 0x00001424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1108865, XrefRangeEnd = 1108871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MediaRecorder._Create_d__10.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000032 RID: 50 RVA: 0x00003284 File Offset: 0x00001484
			// Note: this type is marked as 'beforefieldinit'.
			static _Create_d__10()
			{
				Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr, "<Create>d__10");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr);
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "<>1__state");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "<>t__builder");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "format");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "width");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "height");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "sampleRate");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "channelCount");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_frameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "frameRate");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_videoBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "videoBitRate");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_keyframeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "keyframeInterval");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_audioBitRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "audioBitRate");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "prefix");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr_compressionQuality = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "compressionQuality");
				MediaRecorder._Create_d__10.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, "<>u__1");
				MediaRecorder._Create_d__10.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, 100663323);
				MediaRecorder._Create_d__10.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr, 100663324);
			}

			// Token: 0x06000033 RID: 51 RVA: 0x000033EF File Offset: 0x000015EF
			public _Create_d__10(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000034 RID: 52 RVA: 0x000033F8 File Offset: 0x000015F8
			public _Create_d__10()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MediaRecorder._Create_d__10>.NativeClassPtr))
			{
			}

			// Token: 0x17000008 RID: 8
			// (get) Token: 0x06000035 RID: 53 RVA: 0x0000340C File Offset: 0x0000160C
			// (set) Token: 0x06000036 RID: 54 RVA: 0x00003434 File Offset: 0x00001634
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x17000009 RID: 9
			// (get) Token: 0x06000037 RID: 55 RVA: 0x00003458 File Offset: 0x00001658
			// (set) Token: 0x06000038 RID: 56 RVA: 0x0000348C File Offset: 0x0000168C
			public unsafe AsyncTaskMethodBuilder<MediaRecorder> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<MediaRecorder>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000A RID: 10
			// (get) Token: 0x06000039 RID: 57 RVA: 0x000034B4 File Offset: 0x000016B4
			// (set) Token: 0x0600003A RID: 58 RVA: 0x000034DC File Offset: 0x000016DC
			public unsafe MediaFormat format
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_format);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_format)) = value;
				}
			}

			// Token: 0x1700000B RID: 11
			// (get) Token: 0x0600003B RID: 59 RVA: 0x00003500 File Offset: 0x00001700
			// (set) Token: 0x0600003C RID: 60 RVA: 0x00003528 File Offset: 0x00001728
			public unsafe int width
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_width);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_width)) = value;
				}
			}

			// Token: 0x1700000C RID: 12
			// (get) Token: 0x0600003D RID: 61 RVA: 0x0000354C File Offset: 0x0000174C
			// (set) Token: 0x0600003E RID: 62 RVA: 0x00003574 File Offset: 0x00001774
			public unsafe int height
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_height);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_height)) = value;
				}
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x0600003F RID: 63 RVA: 0x00003598 File Offset: 0x00001798
			// (set) Token: 0x06000040 RID: 64 RVA: 0x000035C0 File Offset: 0x000017C0
			public unsafe int sampleRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_sampleRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_sampleRate)) = value;
				}
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x06000041 RID: 65 RVA: 0x000035E4 File Offset: 0x000017E4
			// (set) Token: 0x06000042 RID: 66 RVA: 0x0000360C File Offset: 0x0000180C
			public unsafe int channelCount
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_channelCount);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_channelCount)) = value;
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x06000043 RID: 67 RVA: 0x00003630 File Offset: 0x00001830
			// (set) Token: 0x06000044 RID: 68 RVA: 0x00003658 File Offset: 0x00001858
			public unsafe float frameRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_frameRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_frameRate)) = value;
				}
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x06000045 RID: 69 RVA: 0x0000367C File Offset: 0x0000187C
			// (set) Token: 0x06000046 RID: 70 RVA: 0x000036A4 File Offset: 0x000018A4
			public unsafe int videoBitRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_videoBitRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_videoBitRate)) = value;
				}
			}

			// Token: 0x17000011 RID: 17
			// (get) Token: 0x06000047 RID: 71 RVA: 0x000036C8 File Offset: 0x000018C8
			// (set) Token: 0x06000048 RID: 72 RVA: 0x000036F0 File Offset: 0x000018F0
			public unsafe int keyframeInterval
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_keyframeInterval);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_keyframeInterval)) = value;
				}
			}

			// Token: 0x17000012 RID: 18
			// (get) Token: 0x06000049 RID: 73 RVA: 0x00003714 File Offset: 0x00001914
			// (set) Token: 0x0600004A RID: 74 RVA: 0x0000373C File Offset: 0x0000193C
			public unsafe int audioBitRate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_audioBitRate);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_audioBitRate)) = value;
				}
			}

			// Token: 0x17000013 RID: 19
			// (get) Token: 0x0600004B RID: 75 RVA: 0x00003760 File Offset: 0x00001960
			// (set) Token: 0x0600004C RID: 76 RVA: 0x00003789 File Offset: 0x00001989
			public unsafe string prefix
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_prefix);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_prefix), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600004D RID: 77 RVA: 0x000037B0 File Offset: 0x000019B0
			// (set) Token: 0x0600004E RID: 78 RVA: 0x000037D8 File Offset: 0x000019D8
			public unsafe float compressionQuality
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_compressionQuality);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr_compressionQuality)) = value;
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600004F RID: 79 RVA: 0x000037FC File Offset: 0x000019FC
			// (set) Token: 0x06000050 RID: 80 RVA: 0x00003830 File Offset: 0x00001A30
			public unsafe TaskAwaiter<VideoKit.Status> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<VideoKit.Status>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MediaRecorder._Create_d__10.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000027 RID: 39
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000028 RID: 40
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000029 RID: 41
			private static readonly IntPtr NativeFieldInfoPtr_format;

			// Token: 0x0400002A RID: 42
			private static readonly IntPtr NativeFieldInfoPtr_width;

			// Token: 0x0400002B RID: 43
			private static readonly IntPtr NativeFieldInfoPtr_height;

			// Token: 0x0400002C RID: 44
			private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

			// Token: 0x0400002D RID: 45
			private static readonly IntPtr NativeFieldInfoPtr_channelCount;

			// Token: 0x0400002E RID: 46
			private static readonly IntPtr NativeFieldInfoPtr_frameRate;

			// Token: 0x0400002F RID: 47
			private static readonly IntPtr NativeFieldInfoPtr_videoBitRate;

			// Token: 0x04000030 RID: 48
			private static readonly IntPtr NativeFieldInfoPtr_keyframeInterval;

			// Token: 0x04000031 RID: 49
			private static readonly IntPtr NativeFieldInfoPtr_audioBitRate;

			// Token: 0x04000032 RID: 50
			private static readonly IntPtr NativeFieldInfoPtr_prefix;

			// Token: 0x04000033 RID: 51
			private static readonly IntPtr NativeFieldInfoPtr_compressionQuality;

			// Token: 0x04000034 RID: 52
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000035 RID: 53
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000036 RID: 54
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000009 RID: 9
		private sealed class MethodInfoStoreGeneric_CommitFrame_Public_Void_Il2CppArrayBase_1_T_Int64_0<T>
		{
			// Token: 0x04000037 RID: 55
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_Il2CppArrayBase_1_T_Int64_0, Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000A RID: 10
		private sealed class MethodInfoStoreGeneric_CommitFrame_Public_Void_NativeArray_1_T_Int64_0<T>
		{
			// Token: 0x04000038 RID: 56
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MediaRecorder.NativeMethodInfoPtr_CommitFrame_Public_Void_NativeArray_1_T_Int64_0, Il2CppClassPointerStore<MediaRecorder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
