using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using NatML.Types;
using Unity.Collections;
using UnityEngine;

namespace NatML.Features
{
	// Token: 0x02000030 RID: 48
	public sealed class MLAudioFeature : MLFeature
	{
		// Token: 0x06000223 RID: 547 RVA: 0x0000C410 File Offset: 0x0000A610
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121608, XrefRangeEnd = 1121621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(AudioClip clip, float duration = -1f)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_AudioClip_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x0000C488 File Offset: 0x0000A688
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1121628, RefRangeEnd = 1121632, XrefRangeStart = 1121621, XrefRangeEnd = 1121628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(Il2CppStructArray<float> sampleBuffer, int sampleRate, int channelCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x0000C510 File Offset: 0x0000A710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121632, XrefRangeEnd = 1121636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(NativeArray<float> sampleBuffer, int sampleRate, int channelCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000C598 File Offset: 0x0000A798
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1121642, RefRangeEnd = 1121644, XrefRangeStart = 1121636, XrefRangeEnd = 1121642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(float* sampleBuffer, int sampleRate, int channelCount, int sampleCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_ptr_Single_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000C634 File Offset: 0x0000A834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121644, XrefRangeEnd = 1121646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(IEnumerable<Il2CppStructArray<float>> bufferList, int sampleRate, int channelCount)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferList);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sampleRate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Il2CppStructArray_1_Single_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000C6BC File Offset: 0x0000A8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121646, XrefRangeEnd = 1121653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature(string path)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000C720 File Offset: 0x0000A920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121653, XrefRangeEnd = 1121695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLAudioFeature Contiguous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_Contiguous_Public_MLAudioFeature_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLAudioFeature>(intPtr3) : null;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0000C778 File Offset: 0x0000A978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121695, XrefRangeEnd = 1121697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(Il2CppStructArray<float> sampleBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121697, XrefRangeEnd = 1121701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(NativeArray<float> sampleBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_NativeArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000C830 File Offset: 0x0000AA30
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1121715, RefRangeEnd = 1121720, XrefRangeStart = 1121701, XrefRangeEnd = 1121715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyTo(float* sampleBuffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sampleBuffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_ptr_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000C88C File Offset: 0x0000AA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121720, XrefRangeEnd = 1121733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioClip ToAudioClip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_ToAudioClip_Public_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}

		// Token: 0x0600022E RID: 558 RVA: 0x0000C8E4 File Offset: 0x0000AAE4
		[CallerCount(0)]
		public unsafe ref float GetPinnableReference()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_GetPinnableReference_Public_byref_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref float>(intPtr3) : null;
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000C93C File Offset: 0x0000AB3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121733, XrefRangeEnd = 1121754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLEdgeFeature NatML_Features_IMLEdgeFeature_Create(MLFeatureType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C9A4 File Offset: 0x0000ABA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121754, XrefRangeEnd = 1121802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MLCloudFeature NatML_Features_IMLCloudFeature_Create(MLFeatureType _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MLCloudFeature(intPtr);
			}
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000CA08 File Offset: 0x0000AC08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121802, XrefRangeEnd = 1121807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator<ValueTuple<MLAudioFeature, long>> System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLAudioFeature_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ValueTuple<MLAudioFeature, long>>>(intPtr3) : null;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000CA60 File Offset: 0x0000AC60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121807, XrefRangeEnd = 1121810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000CAB8 File Offset: 0x0000ACB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121810, XrefRangeEnd = 1121820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Extract(AudioClip clip, float duration = -1f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_Extract_Private_Static_Il2CppStructArray_1_Single_AudioClip_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000CB2C File Offset: 0x0000AD2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121862, RefRangeEnd = 1121863, XrefRangeStart = 1121820, XrefRangeEnd = 1121862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<float> Flatten(IEnumerable<Il2CppStructArray<float>> bufferList)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufferList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_Flatten_Private_Static_Il2CppStructArray_1_Single_IEnumerable_1_Il2CppStructArray_1_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000CB8C File Offset: 0x0000AD8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1121876, RefRangeEnd = 1121877, XrefRangeStart = 1121863, XrefRangeEnd = 1121876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MLAudioFeature CreateAudioFeature(IntPtr feature, MLAudioType audioType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref feature;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(audioType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.NativeMethodInfoPtr_CreateAudioFeature_Private_Static_MLAudioFeature_IntPtr_MLAudioType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MLAudioFeature>(intPtr3) : null;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000CC00 File Offset: 0x0000AE00
		// Note: this type is marked as 'beforefieldinit'.
		static MLAudioFeature()
		{
			Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Features", "MLAudioFeature");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr);
			MLAudioFeature.NativeFieldInfoPtr_sampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "sampleRate");
			MLAudioFeature.NativeFieldInfoPtr_channelCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "channelCount");
			MLAudioFeature.NativeFieldInfoPtr_mean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "mean");
			MLAudioFeature.NativeFieldInfoPtr_std = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "std");
			MLAudioFeature.NativeFieldInfoPtr_sampleBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "sampleBuffer");
			MLAudioFeature.NativeFieldInfoPtr_nativeBuffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "nativeBuffer");
			MLAudioFeature.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "path");
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663521);
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663522);
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663523);
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_ptr_Single_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663524);
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663525);
			MLAudioFeature.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663526);
			MLAudioFeature.NativeMethodInfoPtr_Contiguous_Public_MLAudioFeature_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663527);
			MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663528);
			MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_NativeArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663529);
			MLAudioFeature.NativeMethodInfoPtr_CopyTo_Public_Void_ptr_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663530);
			MLAudioFeature.NativeMethodInfoPtr_ToAudioClip_Public_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663531);
			MLAudioFeature.NativeMethodInfoPtr_GetPinnableReference_Public_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663532);
			MLAudioFeature.NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663533);
			MLAudioFeature.NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663534);
			MLAudioFeature.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLAudioFeature_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663535);
			MLAudioFeature.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663536);
			MLAudioFeature.NativeMethodInfoPtr_Extract_Private_Static_Il2CppStructArray_1_Single_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663537);
			MLAudioFeature.NativeMethodInfoPtr_Flatten_Private_Static_Il2CppStructArray_1_Single_IEnumerable_1_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663538);
			MLAudioFeature.NativeMethodInfoPtr_CreateAudioFeature_Private_Static_MLAudioFeature_IntPtr_MLAudioType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, 100663539);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000BB9B File Offset: 0x00009D9B
		public MLAudioFeature(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0000CE38 File Offset: 0x0000B038
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000CE60 File Offset: 0x0000B060
		public unsafe int sampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_sampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_sampleRate)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600023A RID: 570 RVA: 0x0000CE84 File Offset: 0x0000B084
		// (set) Token: 0x0600023B RID: 571 RVA: 0x0000CEAC File Offset: 0x0000B0AC
		public unsafe int channelCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_channelCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_channelCount)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x0600023C RID: 572 RVA: 0x0000CED0 File Offset: 0x0000B0D0
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		public unsafe float mean
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_mean);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_mean)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x0600023E RID: 574 RVA: 0x0000CF1C File Offset: 0x0000B11C
		// (set) Token: 0x0600023F RID: 575 RVA: 0x0000CF44 File Offset: 0x0000B144
		public unsafe float std
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_std);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_std)) = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x06000240 RID: 576 RVA: 0x0000CF68 File Offset: 0x0000B168
		// (set) Token: 0x06000241 RID: 577 RVA: 0x0000CF9C File Offset: 0x0000B19C
		public unsafe Il2CppStructArray<float> sampleBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_sampleBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_sampleBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000242 RID: 578 RVA: 0x0000CFC4 File Offset: 0x0000B1C4
		// (set) Token: 0x06000243 RID: 579 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		public unsafe float* nativeBuffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_nativeBuffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<float*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_nativeBuffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000244 RID: 580 RVA: 0x0000D020 File Offset: 0x0000B220
		// (set) Token: 0x06000245 RID: 581 RVA: 0x0000D049 File Offset: 0x0000B249
		public unsafe string path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000153 RID: 339
		private static readonly IntPtr NativeFieldInfoPtr_sampleRate;

		// Token: 0x04000154 RID: 340
		private static readonly IntPtr NativeFieldInfoPtr_channelCount;

		// Token: 0x04000155 RID: 341
		private static readonly IntPtr NativeFieldInfoPtr_mean;

		// Token: 0x04000156 RID: 342
		private static readonly IntPtr NativeFieldInfoPtr_std;

		// Token: 0x04000157 RID: 343
		private static readonly IntPtr NativeFieldInfoPtr_sampleBuffer;

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeFieldInfoPtr_nativeBuffer;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeFieldInfoPtr_path;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AudioClip_Single_0;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_NativeArray_1_Single_Int32_Int32_0;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ptr_Single_Int32_Int32_Int32_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x0400015F RID: 351
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x04000160 RID: 352
		private static readonly IntPtr NativeMethodInfoPtr_Contiguous_Public_MLAudioFeature_0;

		// Token: 0x04000161 RID: 353
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_Il2CppStructArray_1_Single_0;

		// Token: 0x04000162 RID: 354
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_NativeArray_1_Single_0;

		// Token: 0x04000163 RID: 355
		private static readonly IntPtr NativeMethodInfoPtr_CopyTo_Public_Void_ptr_Single_0;

		// Token: 0x04000164 RID: 356
		private static readonly IntPtr NativeMethodInfoPtr_ToAudioClip_Public_AudioClip_0;

		// Token: 0x04000165 RID: 357
		private static readonly IntPtr NativeMethodInfoPtr_GetPinnableReference_Public_byref_Single_0;

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLEdgeFeature_Create_Private_Virtual_Final_New_MLEdgeFeature_MLFeatureType_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_NatML_Features_IMLCloudFeature_Create_Private_Virtual_Final_New_MLCloudFeature_MLFeatureType_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ValueTuple_2_MLAudioFeature_Int64_0;

		// Token: 0x04000169 RID: 361
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x0400016A RID: 362
		private static readonly IntPtr NativeMethodInfoPtr_Extract_Private_Static_Il2CppStructArray_1_Single_AudioClip_Single_0;

		// Token: 0x0400016B RID: 363
		private static readonly IntPtr NativeMethodInfoPtr_Flatten_Private_Static_Il2CppStructArray_1_Single_IEnumerable_1_Il2CppStructArray_1_Single_0;

		// Token: 0x0400016C RID: 364
		private static readonly IntPtr NativeMethodInfoPtr_CreateAudioFeature_Private_Static_MLAudioFeature_IntPtr_MLAudioType_0;

		// Token: 0x02000031 RID: 49
		[ObfuscatedName("NatML.Features.MLAudioFeature/<System-Collections-Generic-IEnumerable<(NatML-Features-MLAudioFeaturefeature,System-Int64timestamp)>-GetEnumerator>d__21")]
		public sealed class _System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21 : global::Il2CppSystem.Object
		{
			// Token: 0x06000246 RID: 582 RVA: 0x0000D070 File Offset: 0x0000B270
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000247 RID: 583 RVA: 0x0000D0D0 File Offset: 0x0000B2D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121560, XrefRangeEnd = 1121565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000248 RID: 584 RVA: 0x0000D114 File Offset: 0x0000B314
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121565, XrefRangeEnd = 1121597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000249 RID: 585 RVA: 0x0000D164 File Offset: 0x0000B364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121597, XrefRangeEnd = 1121599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600024A RID: 586 RVA: 0x0000D1A8 File Offset: 0x0000B3A8
			public unsafe ValueTuple<MLAudioFeature, long> System.Collections.Generic.IEnumerator<(NatML.Features.MLAudioFeature,System.Int64)>.Current
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLAudioFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLAudioFeature_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ValueTuple<MLAudioFeature, long>(intPtr);
				}
			}

			// Token: 0x0600024B RID: 587 RVA: 0x0000D1F4 File Offset: 0x0000B3F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121599, XrefRangeEnd = 1121605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x0600024C RID: 588 RVA: 0x0000D238 File Offset: 0x0000B438
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121605, XrefRangeEnd = 1121608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600024D RID: 589 RVA: 0x0000D290 File Offset: 0x0000B490
			// Note: this type is marked as 'beforefieldinit'.
			static _System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21()
			{
				Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "<System-Collections-Generic-IEnumerable<(NatML-Features-MLAudioFeaturefeature,System-Int64timestamp)>-GetEnumerator>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<>1__state");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLAudioFeature_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<>2__current");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Public_MLAudioFeature_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<>4__this");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__reader_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<reader>5__2");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__feature_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<feature>5__3");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__type_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, "<type>5__4");
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663540);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663541);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663542);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663543);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLAudioFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLAudioFeature_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663544);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663545);
				MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21>.NativeClassPtr, 100663546);
			}

			// Token: 0x0600024E RID: 590 RVA: 0x00002833 File Offset: 0x00000A33
			public _System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x0600024F RID: 591 RVA: 0x0000D3C0 File Offset: 0x0000B5C0
			// (set) Token: 0x06000250 RID: 592 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x06000251 RID: 593 RVA: 0x0000D40C File Offset: 0x0000B60C
			// (set) Token: 0x06000252 RID: 594 RVA: 0x0000D43E File Offset: 0x0000B63E
			public ValueTuple<MLAudioFeature, long> field_Private_ValueTuple_2_MLAudioFeature_Int64_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLAudioFeature_Int64_0);
					return new ValueTuple<MLAudioFeature, long>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ValueTuple<MLAudioFeature, long>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Private_ValueTuple_2_MLAudioFeature_Int64_0), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<ValueTuple<MLAudioFeature, long>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x06000253 RID: 595 RVA: 0x0000D474 File Offset: 0x0000B674
			// (set) Token: 0x06000254 RID: 596 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
			public unsafe MLAudioFeature field_Public_MLAudioFeature_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Public_MLAudioFeature_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLAudioFeature>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr_field_Public_MLAudioFeature_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000098 RID: 152
			// (get) Token: 0x06000255 RID: 597 RVA: 0x0000D4D0 File Offset: 0x0000B6D0
			// (set) Token: 0x06000256 RID: 598 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
			public unsafe IntPtr _reader_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__reader_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__reader_5__2)) = value;
				}
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x06000257 RID: 599 RVA: 0x0000D51C File Offset: 0x0000B71C
			// (set) Token: 0x06000258 RID: 600 RVA: 0x0000D544 File Offset: 0x0000B744
			public unsafe IntPtr _feature_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__feature_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__feature_5__3)) = value;
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x06000259 RID: 601 RVA: 0x0000D568 File Offset: 0x0000B768
			// (set) Token: 0x0600025A RID: 602 RVA: 0x0000D59C File Offset: 0x0000B79C
			public unsafe MLAudioType _type_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__type_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLAudioType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MLAudioFeature._System_Collections_Generic_IEnumerable__NatML_Features_MLAudioFeaturefeature_System_Int64timestamp___GetEnumerator_d__21.NativeFieldInfoPtr__type_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400016D RID: 365
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400016E RID: 366
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_ValueTuple_2_MLAudioFeature_Int64_0;

			// Token: 0x0400016F RID: 367
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_MLAudioFeature_0;

			// Token: 0x04000170 RID: 368
			private static readonly IntPtr NativeFieldInfoPtr__reader_5__2;

			// Token: 0x04000171 RID: 369
			private static readonly IntPtr NativeFieldInfoPtr__feature_5__3;

			// Token: 0x04000172 RID: 370
			private static readonly IntPtr NativeFieldInfoPtr__type_5__4;

			// Token: 0x04000173 RID: 371
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000174 RID: 372
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000175 RID: 373
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000176 RID: 374
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04000177 RID: 375
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator__NatML_Features_MLAudioFeature_System_Int64___get_Current_Private_Virtual_Final_New_get_ValueTuple_2_MLAudioFeature_Int64_0;

			// Token: 0x04000178 RID: 376
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000179 RID: 377
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000032 RID: 50
		[ObfuscatedName("NatML.Features.MLAudioFeature/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique : global::Il2CppSystem.Object
		{
			// Token: 0x0600025B RID: 603 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600025C RID: 604 RVA: 0x0000D610 File Offset: 0x0000B810
			[CallerCount(0)]
			public unsafe int _Flatten_b__24_0(Il2CppStructArray<float> s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeMethodInfoPtr__Flatten_b__24_0_Internal_Int32_Il2CppStructArray_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600025D RID: 605 RVA: 0x0000D678 File Offset: 0x0000B878
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique()
			{
				Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MLAudioFeature>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr);
				MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr, "<>9");
				MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr, "<>9__24_0");
				MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr, 100663548);
				MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeMethodInfoPtr__Flatten_b__24_0_Internal_Int32_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>.NativeClassPtr, 100663549);
			}

			// Token: 0x0600025E RID: 606 RVA: 0x00002833 File Offset: 0x00000A33
			public ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x0600025F RID: 607 RVA: 0x0000D6F4 File Offset: 0x0000B8F4
			// (set) Token: 0x06000260 RID: 608 RVA: 0x0000D71F File Offset: 0x0000B91F
			public unsafe static MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000261 RID: 609 RVA: 0x0000D734 File Offset: 0x0000B934
			// (set) Token: 0x06000262 RID: 610 RVA: 0x0000D75F File Offset: 0x0000B95F
			public unsafe static Func<Il2CppStructArray<float>, int> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Il2CppStructArray<float>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MLAudioFeature.ObjectCompilerGeneratedNPrivateSealedObFu2SiInUnique.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400017A RID: 378
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400017B RID: 379
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x0400017C RID: 380
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400017D RID: 381
			private static readonly IntPtr NativeMethodInfoPtr__Flatten_b__24_0_Internal_Int32_Il2CppStructArray_1_Single_0;
		}
	}
}
