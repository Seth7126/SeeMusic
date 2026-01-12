using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000085 RID: 133
	public class Resampler : global::Il2CppSystem.Object
	{
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x0002FE0C File Offset: 0x0002E00C
		public unsafe int DroppedFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_DroppedFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x0002FE5C File Offset: 0x0002E05C
		public unsafe int FrameDisplayedTimer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_FrameDisplayedTimer_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x0002FEAC File Offset: 0x0002E0AC
		// (set) Token: 0x0600090F RID: 2319 RVA: 0x0002FEFC File Offset: 0x0002E0FC
		public unsafe long BaseTimestamp
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_BaseTimestamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_set_BaseTimestamp_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0002FF50 File Offset: 0x0002E150
		// (set) Token: 0x06000911 RID: 2321 RVA: 0x0002FFA0 File Offset: 0x0002E1A0
		public unsafe float ElapsedTimeSinceBase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_ElapsedTimeSinceBase_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_set_ElapsedTimeSinceBase_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x0002FFF4 File Offset: 0x0002E1F4
		// (set) Token: 0x06000913 RID: 2323 RVA: 0x00030044 File Offset: 0x0002E244
		public unsafe float LastT
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_LastT_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_set_LastT_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00030098 File Offset: 0x0002E298
		// (set) Token: 0x06000915 RID: 2325 RVA: 0x000300E8 File Offset: 0x0002E2E8
		public unsafe long TextureTimeStamp
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_TextureTimeStamp_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_set_TextureTimeStamp_Private_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x0003013C File Offset: 0x0002E33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060721, XrefRangeEnd = 1060724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnVideoEvent(MediaPlayer mp, MediaPlayerEvent.EventType et, ErrorCode errorCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mp);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref et;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref errorCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x000301BC File Offset: 0x0002E3BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060780, RefRangeEnd = 1060782, XrefRangeStart = 1060724, XrefRangeEnd = 1060780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Resampler(MediaPlayer player, string name, int bufferSize = 2, Resampler.ResampleMode resampleMode = Resampler.ResampleMode.EnumValue1)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Resampler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferSize;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref resampleMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr__ctor_Public_Void_MediaPlayer_String_Int32_ResampleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x0003025C File Offset: 0x0002E45C
		public unsafe Il2CppReferenceArray<Texture> OutputTexture
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_get_OutputTexture_Public_get_Il2CppReferenceArray_1_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Texture>>(intPtr3) : null;
			}
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x000302B4 File Offset: 0x0002E4B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060783, RefRangeEnd = 1060784, XrefRangeStart = 1060782, XrefRangeEnd = 1060783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x000302F8 File Offset: 0x0002E4F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060795, RefRangeEnd = 1060797, XrefRangeStart = 1060784, XrefRangeEnd = 1060795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091B RID: 2331 RVA: 0x0003033C File Offset: 0x0002E53C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060822, RefRangeEnd = 1060824, XrefRangeStart = 1060797, XrefRangeEnd = 1060822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseRenderTextures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_ReleaseRenderTextures_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00030380 File Offset: 0x0002E580
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060874, RefRangeEnd = 1060875, XrefRangeStart = 1060824, XrefRangeEnd = 1060874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConstructRenderTextures()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_ConstructRenderTextures_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x000303C4 File Offset: 0x0002E5C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060897, RefRangeEnd = 1060898, XrefRangeStart = 1060875, XrefRangeEnd = 1060897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckRenderTexturesValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_CheckRenderTexturesValid_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00030414 File Offset: 0x0002E614
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060907, RefRangeEnd = 1060908, XrefRangeStart = 1060898, XrefRangeEnd = 1060907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindBeforeFrameIndex(int frameIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_FindBeforeFrameIndex_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00030478 File Offset: 0x0002E678
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1060908, XrefRangeEnd = 1060917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindClosestFrame(int frameIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_FindClosestFrame_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x000304DC File Offset: 0x0002E6DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060938, RefRangeEnd = 1060939, XrefRangeStart = 1060917, XrefRangeEnd = 1060938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PointUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_PointUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00030520 File Offset: 0x0002E720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060949, RefRangeEnd = 1060951, XrefRangeStart = 1060939, XrefRangeEnd = 1060949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SampleFrame(int frameIdx, int bufferIdx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bufferIdx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_SampleFrame_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00030588 File Offset: 0x0002E788
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060970, RefRangeEnd = 1060971, XrefRangeStart = 1060951, XrefRangeEnd = 1060970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SampleFrames(int bufferIdx, int frameIdx1, int frameIdx2, float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bufferIdx;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIdx1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIdx2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_SampleFrames_Private_Void_Int32_Int32_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00030618 File Offset: 0x0002E818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1060986, RefRangeEnd = 1060987, XrefRangeStart = 1060971, XrefRangeEnd = 1060986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LinearUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_LinearUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003065C File Offset: 0x0002E85C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1060995, RefRangeEnd = 1060997, XrefRangeStart = 1060987, XrefRangeEnd = 1060995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvalidateBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_InvalidateBuffer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000306A0 File Offset: 0x0002E8A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1061015, RefRangeEnd = 1061016, XrefRangeStart = 1060997, XrefRangeEnd = 1061015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GuessFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_GuessFrameRate_Private_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x000306F0 File Offset: 0x0002E8F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061099, RefRangeEnd = 1061101, XrefRangeStart = 1061016, XrefRangeEnd = 1061099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x00030734 File Offset: 0x0002E934
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1061101, RefRangeEnd = 1061103, XrefRangeStart = 1061101, XrefRangeEnd = 1061101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTimestamp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.NativeMethodInfoPtr_UpdateTimestamp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x00030778 File Offset: 0x0002E978
		// Note: this type is marked as 'beforefieldinit'.
		static Resampler()
		{
			Il2CppClassPointerStore<Resampler>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "Resampler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Resampler>.NativeClassPtr);
			Resampler.NativeFieldInfoPtr__buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_buffer");
			Resampler.NativeFieldInfoPtr__mediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_mediaPlayer");
			Resampler.NativeFieldInfoPtr__outputTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_outputTexture");
			Resampler.NativeFieldInfoPtr__start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_start");
			Resampler.NativeFieldInfoPtr__end = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_end");
			Resampler.NativeFieldInfoPtr__bufferSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_bufferSize");
			Resampler.NativeFieldInfoPtr__baseTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_baseTimestamp");
			Resampler.NativeFieldInfoPtr__elapsedTimeSinceBase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_elapsedTimeSinceBase");
			Resampler.NativeFieldInfoPtr__blendMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_blendMat");
			Resampler.NativeFieldInfoPtr__resampleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_resampleMode");
			Resampler.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_name");
			Resampler.NativeFieldInfoPtr__lastTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_lastTimeStamp");
			Resampler.NativeFieldInfoPtr__droppedFrames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_droppedFrames");
			Resampler.NativeFieldInfoPtr__lastDisplayedTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_lastDisplayedTimestamp");
			Resampler.NativeFieldInfoPtr__frameDisplayedTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_frameDisplayedTimer");
			Resampler.NativeFieldInfoPtr__currentDisplayedTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_currentDisplayedTimestamp");
			Resampler.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "<LastT>k__BackingField");
			Resampler.NativeFieldInfoPtr_field_Private_Int64_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "<TextureTimeStamp>k__BackingField");
			Resampler.NativeFieldInfoPtr_ShaderPropT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "ShaderPropT");
			Resampler.NativeFieldInfoPtr_ShaderPropAftertex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "ShaderPropAftertex");
			Resampler.NativeFieldInfoPtr__propAfterTex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_propAfterTex");
			Resampler.NativeFieldInfoPtr__propT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_propT");
			Resampler.NativeFieldInfoPtr__videoFrameRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "_videoFrameRate");
			Resampler.NativeMethodInfoPtr_get_DroppedFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664537);
			Resampler.NativeMethodInfoPtr_get_FrameDisplayedTimer_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664538);
			Resampler.NativeMethodInfoPtr_get_BaseTimestamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664539);
			Resampler.NativeMethodInfoPtr_set_BaseTimestamp_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664540);
			Resampler.NativeMethodInfoPtr_get_ElapsedTimeSinceBase_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664541);
			Resampler.NativeMethodInfoPtr_set_ElapsedTimeSinceBase_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664542);
			Resampler.NativeMethodInfoPtr_get_LastT_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664543);
			Resampler.NativeMethodInfoPtr_set_LastT_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664544);
			Resampler.NativeMethodInfoPtr_get_TextureTimeStamp_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664545);
			Resampler.NativeMethodInfoPtr_set_TextureTimeStamp_Private_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664546);
			Resampler.NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664547);
			Resampler.NativeMethodInfoPtr__ctor_Public_Void_MediaPlayer_String_Int32_ResampleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664548);
			Resampler.NativeMethodInfoPtr_get_OutputTexture_Public_get_Il2CppReferenceArray_1_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664549);
			Resampler.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664550);
			Resampler.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664551);
			Resampler.NativeMethodInfoPtr_ReleaseRenderTextures_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664552);
			Resampler.NativeMethodInfoPtr_ConstructRenderTextures_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664553);
			Resampler.NativeMethodInfoPtr_CheckRenderTexturesValid_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664554);
			Resampler.NativeMethodInfoPtr_FindBeforeFrameIndex_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664555);
			Resampler.NativeMethodInfoPtr_FindClosestFrame_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664556);
			Resampler.NativeMethodInfoPtr_PointUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664557);
			Resampler.NativeMethodInfoPtr_SampleFrame_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664558);
			Resampler.NativeMethodInfoPtr_SampleFrames_Private_Void_Int32_Int32_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664559);
			Resampler.NativeMethodInfoPtr_LinearUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664560);
			Resampler.NativeMethodInfoPtr_InvalidateBuffer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664561);
			Resampler.NativeMethodInfoPtr_GuessFrameRate_Private_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664562);
			Resampler.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664563);
			Resampler.NativeMethodInfoPtr_UpdateTimestamp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler>.NativeClassPtr, 100664564);
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public Resampler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00030BA4 File Offset: 0x0002EDA4
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x00030BD8 File Offset: 0x0002EDD8
		public unsafe List<Il2CppReferenceArray<Resampler.TimestampedRenderTexture>> _buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Il2CppReferenceArray<Resampler.TimestampedRenderTexture>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00030C00 File Offset: 0x0002EE00
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x00030C34 File Offset: 0x0002EE34
		public unsafe MediaPlayer _mediaPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__mediaPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__mediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00030C5C File Offset: 0x0002EE5C
		// (set) Token: 0x0600092F RID: 2351 RVA: 0x00030C90 File Offset: 0x0002EE90
		public unsafe Il2CppReferenceArray<RenderTexture> _outputTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__outputTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RenderTexture>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__outputTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00030CB8 File Offset: 0x0002EEB8
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x00030CE0 File Offset: 0x0002EEE0
		public unsafe int _start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__start)) = value;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00030D04 File Offset: 0x0002EF04
		// (set) Token: 0x06000933 RID: 2355 RVA: 0x00030D2C File Offset: 0x0002EF2C
		public unsafe int _end
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__end);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__end)) = value;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x00030D50 File Offset: 0x0002EF50
		// (set) Token: 0x06000935 RID: 2357 RVA: 0x00030D78 File Offset: 0x0002EF78
		public unsafe int _bufferSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__bufferSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__bufferSize)) = value;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00030D9C File Offset: 0x0002EF9C
		// (set) Token: 0x06000937 RID: 2359 RVA: 0x00030DC4 File Offset: 0x0002EFC4
		public unsafe long _baseTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__baseTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__baseTimestamp)) = value;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x00030DE8 File Offset: 0x0002EFE8
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x00030E10 File Offset: 0x0002F010
		public unsafe float _elapsedTimeSinceBase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__elapsedTimeSinceBase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__elapsedTimeSinceBase)) = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x00030E34 File Offset: 0x0002F034
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x00030E68 File Offset: 0x0002F068
		public unsafe Material _blendMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__blendMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__blendMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00030E90 File Offset: 0x0002F090
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x00030EB8 File Offset: 0x0002F0B8
		public unsafe Resampler.ResampleMode _resampleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__resampleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__resampleMode)) = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00030EDC File Offset: 0x0002F0DC
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00030F05 File Offset: 0x0002F105
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00030F2C File Offset: 0x0002F12C
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x00030F54 File Offset: 0x0002F154
		public unsafe long _lastTimeStamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__lastTimeStamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__lastTimeStamp)) = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00030F78 File Offset: 0x0002F178
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00030FA0 File Offset: 0x0002F1A0
		public unsafe int _droppedFrames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__droppedFrames);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__droppedFrames)) = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00030FC4 File Offset: 0x0002F1C4
		// (set) Token: 0x06000945 RID: 2373 RVA: 0x00030FEC File Offset: 0x0002F1EC
		public unsafe long _lastDisplayedTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__lastDisplayedTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__lastDisplayedTimestamp)) = value;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00031010 File Offset: 0x0002F210
		// (set) Token: 0x06000947 RID: 2375 RVA: 0x00031038 File Offset: 0x0002F238
		public unsafe int _frameDisplayedTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__frameDisplayedTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__frameDisplayedTimer)) = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0003105C File Offset: 0x0002F25C
		// (set) Token: 0x06000949 RID: 2377 RVA: 0x00031084 File Offset: 0x0002F284
		public unsafe long _currentDisplayedTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__currentDisplayedTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__currentDisplayedTimestamp)) = value;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x000310A8 File Offset: 0x0002F2A8
		// (set) Token: 0x0600094B RID: 2379 RVA: 0x000310D0 File Offset: 0x0002F2D0
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x000310F4 File Offset: 0x0002F2F4
		// (set) Token: 0x0600094D RID: 2381 RVA: 0x0003111C File Offset: 0x0002F31C
		public unsafe long field_Private_Int64_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr_field_Private_Int64_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr_field_Private_Int64_0)) = value;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00031140 File Offset: 0x0002F340
		// (set) Token: 0x0600094F RID: 2383 RVA: 0x00031160 File Offset: 0x0002F360
		public unsafe static string ShaderPropT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Resampler.NativeFieldInfoPtr_ShaderPropT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Resampler.NativeFieldInfoPtr_ShaderPropT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00031178 File Offset: 0x0002F378
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00031198 File Offset: 0x0002F398
		public unsafe static string ShaderPropAftertex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Resampler.NativeFieldInfoPtr_ShaderPropAftertex, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Resampler.NativeFieldInfoPtr_ShaderPropAftertex, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x000311B0 File Offset: 0x0002F3B0
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x000311D8 File Offset: 0x0002F3D8
		public unsafe int _propAfterTex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__propAfterTex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__propAfterTex)) = value;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x000311FC File Offset: 0x0002F3FC
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x00031224 File Offset: 0x0002F424
		public unsafe int _propT
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__propT);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__propT)) = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x00031248 File Offset: 0x0002F448
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x00031270 File Offset: 0x0002F470
		public unsafe float _videoFrameRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__videoFrameRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.NativeFieldInfoPtr__videoFrameRate)) = value;
			}
		}

		// Token: 0x04000842 RID: 2114
		private static readonly IntPtr NativeFieldInfoPtr__buffer;

		// Token: 0x04000843 RID: 2115
		private static readonly IntPtr NativeFieldInfoPtr__mediaPlayer;

		// Token: 0x04000844 RID: 2116
		private static readonly IntPtr NativeFieldInfoPtr__outputTexture;

		// Token: 0x04000845 RID: 2117
		private static readonly IntPtr NativeFieldInfoPtr__start;

		// Token: 0x04000846 RID: 2118
		private static readonly IntPtr NativeFieldInfoPtr__end;

		// Token: 0x04000847 RID: 2119
		private static readonly IntPtr NativeFieldInfoPtr__bufferSize;

		// Token: 0x04000848 RID: 2120
		private static readonly IntPtr NativeFieldInfoPtr__baseTimestamp;

		// Token: 0x04000849 RID: 2121
		private static readonly IntPtr NativeFieldInfoPtr__elapsedTimeSinceBase;

		// Token: 0x0400084A RID: 2122
		private static readonly IntPtr NativeFieldInfoPtr__blendMat;

		// Token: 0x0400084B RID: 2123
		private static readonly IntPtr NativeFieldInfoPtr__resampleMode;

		// Token: 0x0400084C RID: 2124
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400084D RID: 2125
		private static readonly IntPtr NativeFieldInfoPtr__lastTimeStamp;

		// Token: 0x0400084E RID: 2126
		private static readonly IntPtr NativeFieldInfoPtr__droppedFrames;

		// Token: 0x0400084F RID: 2127
		private static readonly IntPtr NativeFieldInfoPtr__lastDisplayedTimestamp;

		// Token: 0x04000850 RID: 2128
		private static readonly IntPtr NativeFieldInfoPtr__frameDisplayedTimer;

		// Token: 0x04000851 RID: 2129
		private static readonly IntPtr NativeFieldInfoPtr__currentDisplayedTimestamp;

		// Token: 0x04000852 RID: 2130
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x04000853 RID: 2131
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int64_0;

		// Token: 0x04000854 RID: 2132
		private static readonly IntPtr NativeFieldInfoPtr_ShaderPropT;

		// Token: 0x04000855 RID: 2133
		private static readonly IntPtr NativeFieldInfoPtr_ShaderPropAftertex;

		// Token: 0x04000856 RID: 2134
		private static readonly IntPtr NativeFieldInfoPtr__propAfterTex;

		// Token: 0x04000857 RID: 2135
		private static readonly IntPtr NativeFieldInfoPtr__propT;

		// Token: 0x04000858 RID: 2136
		private static readonly IntPtr NativeFieldInfoPtr__videoFrameRate;

		// Token: 0x04000859 RID: 2137
		private static readonly IntPtr NativeMethodInfoPtr_get_DroppedFrames_Public_get_Int32_0;

		// Token: 0x0400085A RID: 2138
		private static readonly IntPtr NativeMethodInfoPtr_get_FrameDisplayedTimer_Public_get_Int32_0;

		// Token: 0x0400085B RID: 2139
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseTimestamp_Public_get_Int64_0;

		// Token: 0x0400085C RID: 2140
		private static readonly IntPtr NativeMethodInfoPtr_set_BaseTimestamp_Public_set_Void_Int64_0;

		// Token: 0x0400085D RID: 2141
		private static readonly IntPtr NativeMethodInfoPtr_get_ElapsedTimeSinceBase_Public_get_Single_0;

		// Token: 0x0400085E RID: 2142
		private static readonly IntPtr NativeMethodInfoPtr_set_ElapsedTimeSinceBase_Public_set_Void_Single_0;

		// Token: 0x0400085F RID: 2143
		private static readonly IntPtr NativeMethodInfoPtr_get_LastT_Public_get_Single_0;

		// Token: 0x04000860 RID: 2144
		private static readonly IntPtr NativeMethodInfoPtr_set_LastT_Private_set_Void_Single_0;

		// Token: 0x04000861 RID: 2145
		private static readonly IntPtr NativeMethodInfoPtr_get_TextureTimeStamp_Public_get_Int64_0;

		// Token: 0x04000862 RID: 2146
		private static readonly IntPtr NativeMethodInfoPtr_set_TextureTimeStamp_Private_set_Void_Int64_0;

		// Token: 0x04000863 RID: 2147
		private static readonly IntPtr NativeMethodInfoPtr_OnVideoEvent_Public_Void_MediaPlayer_EventType_ErrorCode_0;

		// Token: 0x04000864 RID: 2148
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MediaPlayer_String_Int32_ResampleMode_0;

		// Token: 0x04000865 RID: 2149
		private static readonly IntPtr NativeMethodInfoPtr_get_OutputTexture_Public_get_Il2CppReferenceArray_1_Texture_0;

		// Token: 0x04000866 RID: 2150
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000867 RID: 2151
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04000868 RID: 2152
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseRenderTextures_Private_Void_0;

		// Token: 0x04000869 RID: 2153
		private static readonly IntPtr NativeMethodInfoPtr_ConstructRenderTextures_Private_Void_0;

		// Token: 0x0400086A RID: 2154
		private static readonly IntPtr NativeMethodInfoPtr_CheckRenderTexturesValid_Private_Boolean_0;

		// Token: 0x0400086B RID: 2155
		private static readonly IntPtr NativeMethodInfoPtr_FindBeforeFrameIndex_Private_Int32_Int32_0;

		// Token: 0x0400086C RID: 2156
		private static readonly IntPtr NativeMethodInfoPtr_FindClosestFrame_Private_Int32_Int32_0;

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeMethodInfoPtr_PointUpdate_Private_Void_0;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeMethodInfoPtr_SampleFrame_Private_Void_Int32_Int32_0;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeMethodInfoPtr_SampleFrames_Private_Void_Int32_Int32_Int32_Single_0;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeMethodInfoPtr_LinearUpdate_Private_Void_0;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeMethodInfoPtr_InvalidateBuffer_Private_Void_0;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr_GuessFrameRate_Private_Single_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTimestamp_Public_Void_0;

		// Token: 0x02000086 RID: 134
		public class TimestampedRenderTexture : global::Il2CppSystem.Object
		{
			// Token: 0x06000958 RID: 2392 RVA: 0x00031294 File Offset: 0x0002F494
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimestampedRenderTexture()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Resampler.TimestampedRenderTexture.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000959 RID: 2393 RVA: 0x000312E0 File Offset: 0x0002F4E0
			// Note: this type is marked as 'beforefieldinit'.
			static TimestampedRenderTexture()
			{
				Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Resampler>.NativeClassPtr, "TimestampedRenderTexture");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr);
				Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr, "texture");
				Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_timestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr, "timestamp");
				Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_used = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr, "used");
				Resampler.TimestampedRenderTexture.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Resampler.TimestampedRenderTexture>.NativeClassPtr, 100664565);
			}

			// Token: 0x0600095A RID: 2394 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
			public TimestampedRenderTexture(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000295 RID: 661
			// (get) Token: 0x0600095B RID: 2395 RVA: 0x0003135C File Offset: 0x0002F55C
			// (set) Token: 0x0600095C RID: 2396 RVA: 0x00031390 File Offset: 0x0002F590
			public unsafe RenderTexture texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000296 RID: 662
			// (get) Token: 0x0600095D RID: 2397 RVA: 0x000313B8 File Offset: 0x0002F5B8
			// (set) Token: 0x0600095E RID: 2398 RVA: 0x000313E0 File Offset: 0x0002F5E0
			public unsafe long timestamp
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_timestamp);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_timestamp)) = value;
				}
			}

			// Token: 0x17000297 RID: 663
			// (get) Token: 0x0600095F RID: 2399 RVA: 0x00031404 File Offset: 0x0002F604
			// (set) Token: 0x06000960 RID: 2400 RVA: 0x0003142C File Offset: 0x0002F62C
			public unsafe bool used
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_used);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Resampler.TimestampedRenderTexture.NativeFieldInfoPtr_used)) = value;
				}
			}

			// Token: 0x04000875 RID: 2165
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x04000876 RID: 2166
			private static readonly IntPtr NativeFieldInfoPtr_timestamp;

			// Token: 0x04000877 RID: 2167
			private static readonly IntPtr NativeFieldInfoPtr_used;

			// Token: 0x04000878 RID: 2168
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000087 RID: 135
		public enum ResampleMode
		{
			// Token: 0x0400087A RID: 2170
			EnumValue0,
			// Token: 0x0400087B RID: 2171
			EnumValue1
		}
	}
}
