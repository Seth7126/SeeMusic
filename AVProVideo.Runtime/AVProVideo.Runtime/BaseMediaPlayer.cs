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
	// Token: 0x0200002E RID: 46
	public class BaseMediaPlayer : global::Il2CppSystem.Object
	{
		// Token: 0x06000460 RID: 1120 RVA: 0x00015F68 File Offset: 0x00014168
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1058129, RefRangeEnd = 1058134, XrefRangeStart = 1058078, XrefRangeEnd = 1058129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseMediaPlayer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00015FB4 File Offset: 0x000141B4
		[CallerCount(0)]
		public unsafe virtual string GetVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x0001600C File Offset: 0x0001420C
		[CallerCount(0)]
		public unsafe virtual string GetExpectedVersion()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x00016064 File Offset: 0x00014264
		[CallerCount(0)]
		public unsafe virtual bool OpenMedia(string path, long offset, string customHttpHeaders, MediaHints mediaHints, int forceFileFormat = 0, bool startWithHighestBitrate = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(path);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(customHttpHeaders);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mediaHints;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceFileFormat;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWithHighestBitrate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x0001613C File Offset: 0x0001433C
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool OpenMediaFromBuffer(Il2CppStructArray<byte> buffer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x000161B0 File Offset: 0x000143B0
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool StartOpenMediaFromBuffer(ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_New_Boolean_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00016220 File Offset: 0x00014420
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool AddChunkToMediaBuffer(Il2CppStructArray<byte> chunk, ulong offset, ulong length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chunk);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x000162B8 File Offset: 0x000144B8
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool EndOpenMediaFromBuffer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00016314 File Offset: 0x00014514
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058135, RefRangeEnd = 1058138, XrefRangeStart = 1058134, XrefRangeEnd = 1058135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CloseMedia()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00016364 File Offset: 0x00014564
		[CallerCount(0)]
		public unsafe virtual void SetLooping(bool looping)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref looping;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x000163C4 File Offset: 0x000145C4
		[CallerCount(0)]
		public unsafe virtual bool IsLooping()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x00016420 File Offset: 0x00014620
		[CallerCount(0)]
		public unsafe virtual bool HasMetaData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0001647C File Offset: 0x0001467C
		[CallerCount(0)]
		public unsafe virtual bool CanPlay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000164D8 File Offset: 0x000146D8
		[CallerCount(0)]
		public unsafe virtual void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016528 File Offset: 0x00014728
		[CallerCount(0)]
		public unsafe virtual void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x00016578 File Offset: 0x00014778
		[CallerCount(0)]
		public unsafe virtual void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000165C8 File Offset: 0x000147C8
		[CallerCount(0)]
		public unsafe virtual void Rewind()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Rewind_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016618 File Offset: 0x00014818
		[CallerCount(0)]
		public unsafe virtual void Seek(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00016678 File Offset: 0x00014878
		[CallerCount(0)]
		public unsafe virtual void SeekFast(double time)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x000166D8 File Offset: 0x000148D8
		[CallerCount(0)]
		public unsafe virtual void SeekWithTolerance(double time, double timeDeltaBefore, double timeDeltaAfter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeDeltaBefore;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref timeDeltaAfter;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SeekWithTolerance_Public_Virtual_New_Void_Double_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00016760 File Offset: 0x00014960
		[CallerCount(0)]
		public unsafe virtual double GetCurrentTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000167BC File Offset: 0x000149BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058138, XrefRangeEnd = 1058142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DateTime GetProgramDateTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_New_DateTime_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00016818 File Offset: 0x00014A18
		[CallerCount(0)]
		public unsafe virtual float GetPlaybackRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00016874 File Offset: 0x00014A74
		[CallerCount(0)]
		public unsafe virtual void SetPlaybackRate(float rate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x000168D4 File Offset: 0x00014AD4
		[CallerCount(0)]
		public unsafe virtual double GetDuration()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00016930 File Offset: 0x00014B30
		[CallerCount(0)]
		public unsafe virtual int GetVideoWidth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0001698C File Offset: 0x00014B8C
		[CallerCount(0)]
		public unsafe virtual int GetVideoHeight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000169E8 File Offset: 0x00014BE8
		[CallerCount(0)]
		public unsafe virtual float GetVideoFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00016A44 File Offset: 0x00014C44
		[CallerCount(0)]
		public unsafe virtual float GetVideoDisplayRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016AA0 File Offset: 0x00014CA0
		[CallerCount(0)]
		public unsafe virtual bool HasAudio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00016AFC File Offset: 0x00014CFC
		[CallerCount(0)]
		public unsafe virtual bool HasVideo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00016B58 File Offset: 0x00014D58
		[CallerCount(0)]
		public unsafe bool IsVideoStereo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_IsVideoStereo_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00016BA8 File Offset: 0x00014DA8
		[CallerCount(0)]
		public unsafe virtual bool IsSeeking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00016C04 File Offset: 0x00014E04
		[CallerCount(0)]
		public unsafe virtual bool IsPlaying()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00016C60 File Offset: 0x00014E60
		[CallerCount(0)]
		public unsafe virtual bool IsPaused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00016CBC File Offset: 0x00014EBC
		[CallerCount(0)]
		public unsafe virtual bool IsFinished()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016D18 File Offset: 0x00014F18
		[CallerCount(0)]
		public unsafe virtual bool IsBuffering()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016D74 File Offset: 0x00014F74
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool WaitForNextFrame(Camera dummyCamera, int previousFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dummyCamera);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref previousFrameCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_New_Boolean_Camera_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00016DFC File Offset: 0x00014FFC
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetTextureCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016E58 File Offset: 0x00015058
		[CallerCount(0)]
		public unsafe virtual Texture GetTexture(int index = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00016ECC File Offset: 0x000150CC
		[CallerCount(0)]
		public unsafe virtual int GetTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016F28 File Offset: 0x00015128
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool SupportsTextureFrameCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x00016F84 File Offset: 0x00015184
		[CallerCount(0)]
		public unsafe virtual long GetTextureTimeStamp()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x00016FE0 File Offset: 0x000151E0
		[CallerCount(0)]
		public unsafe virtual bool RequiresVerticalFlip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0001703C File Offset: 0x0001523C
		[CallerCount(0)]
		public unsafe virtual float GetTexturePixelAspectRatio()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00017098 File Offset: 0x00015298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058142, XrefRangeEnd = 1058144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Matrix4x4 GetYpCbCrTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_New_Matrix4x4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000170F4 File Offset: 0x000152F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058144, XrefRangeEnd = 1058147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Il2CppStructArray<float> GetAffineTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00017158 File Offset: 0x00015358
		[CallerCount(0)]
		public unsafe virtual Il2CppStructArray<float> GetTextureTransform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr3) : null;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x000171BC File Offset: 0x000153BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058147, XrefRangeEnd = 1058148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Matrix4x4 GetTextureMatrix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_New_Matrix4x4_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00017218 File Offset: 0x00015418
		[CallerCount(0)]
		public unsafe virtual StereoPacking GetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x00017268 File Offset: 0x00015468
		[CallerCount(0)]
		public unsafe virtual StereoPacking InternalGetTextureStereoPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Abstract_Virtual_New_StereoPacking_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x000172C4 File Offset: 0x000154C4
		[CallerCount(0)]
		public unsafe virtual TransparencyMode GetTextureTransparency()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_New_TransparencyMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00017320 File Offset: 0x00015520
		[CallerCount(0)]
		public unsafe virtual AlphaPacking GetTextureAlphaPacking()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00017370 File Offset: 0x00015570
		[CallerCount(0)]
		public unsafe virtual void MuteAudio(bool bMuted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref bMuted;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x000173D0 File Offset: 0x000155D0
		[CallerCount(0)]
		public unsafe virtual bool IsMuted()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001742C File Offset: 0x0001562C
		[CallerCount(0)]
		public unsafe virtual void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001748C File Offset: 0x0001568C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetBalance(float balance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref balance;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x000174EC File Offset: 0x000156EC
		[CallerCount(0)]
		public unsafe virtual float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x00017548 File Offset: 0x00015748
		[CallerCount(0)]
		public unsafe virtual float GetBalance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_New_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x000175A4 File Offset: 0x000157A4
		[CallerCount(0)]
		public unsafe virtual int GetAudioChannelCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00017600 File Offset: 0x00015800
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AudioChannelMaskFlags GetAudioChannelMask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_New_AudioChannelMaskFlags_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001765C File Offset: 0x0001585C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GrabAudio(Il2CppStructArray<float> audioData, int audioDataFloatCount, int channelCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(audioData);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref audioDataFloatCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref channelCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GrabAudio_Public_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x000176F4 File Offset: 0x000158F4
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetAudioBufferedSampleCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00017750 File Offset: 0x00015950
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AudioConfigurationChanged(bool deviceChanged)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref deviceChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_AudioConfigurationChanged_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000177B0 File Offset: 0x000159B0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAudioHeadRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_New_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00017810 File Offset: 0x00015A10
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetAudioHeadRotation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x00017860 File Offset: 0x00015A60
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAudioChannelMode(Audio360ChannelMode channelMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref channelMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_New_Void_Audio360ChannelMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000178C0 File Offset: 0x00015AC0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAudioFocusEnabled(bool enabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x00017920 File Offset: 0x00015B20
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAudioFocusProperties(float offFocusLevel, float widthDegrees)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offFocusLevel;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthDegrees;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_New_Void_Single_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00017994 File Offset: 0x00015B94
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAudioFocusRotation(Quaternion q)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref q;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_New_Void_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x000179F4 File Offset: 0x00015BF4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResetAudioFocus()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00017A44 File Offset: 0x00015C44
		[CallerCount(0)]
		public unsafe virtual long GetEstimatedTotalBandwidthUsed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x00017AA0 File Offset: 0x00015CA0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetPlayWithoutBuffering(bool playWithoutBuffering)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref playWithoutBuffering;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00017B00 File Offset: 0x00015D00
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsMediaCachingSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsMediaCachingSupported_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00017B5C File Offset: 0x00015D5C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void AddMediaToCache(string url, string headers, MediaCachingOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(headers);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_AddMediaToCache_Public_Virtual_New_Void_String_String_MediaCachingOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00017BF0 File Offset: 0x00015DF0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CancelDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00017C54 File Offset: 0x00015E54
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PauseDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x00017CB8 File Offset: 0x00015EB8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ResumeDownloadOfMediaToCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x00017D1C File Offset: 0x00015F1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RemoveMediaFromCache(string url)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_RemoveMediaFromCache_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x00017D80 File Offset: 0x00015F80
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CachedMediaStatus GetCachedMediaStatus(string url, ref float progress)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &progress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetCachedMediaStatus_Public_Virtual_New_CachedMediaStatus_String_byref_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00017E08 File Offset: 0x00016008
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsExternalPlaybackSupported()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00017E64 File Offset: 0x00016064
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsExternalPlaybackActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x00017EC0 File Offset: 0x000160C0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetAllowsExternalPlayback(bool enable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enable;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00017F20 File Offset: 0x00016120
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetExternalPlaybackVideoGravity(ExternalPlaybackVideoGravity gravity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref gravity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Virtual_New_Void_ExternalPlaybackVideoGravity_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017F80 File Offset: 0x00016180
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetKeyServerAuthToken(string token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00017FE4 File Offset: 0x000161E4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetOverrideDecryptionKey(Il2CppStructArray<byte> key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00018048 File Offset: 0x00016248
		[CallerCount(0)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00018098 File Offset: 0x00016298
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void BeginRender()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000180E8 File Offset: 0x000162E8
		[CallerCount(0)]
		public unsafe virtual void Render()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00018138 File Offset: 0x00016338
		[CallerCount(0)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00018188 File Offset: 0x00016388
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool GetDecoderPerformance(ref int activeDecodeThreadCount, ref int decodedFrameCount, ref int droppedFrameCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &activeDecodeThreadCount;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &decodedFrameCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &droppedFrameCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00018220 File Offset: 0x00016420
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void EndUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00018270 File Offset: 0x00016470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058148, XrefRangeEnd = 1058150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IntPtr GetNativePlayerHandle()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetNativePlayerHandle_Public_Virtual_New_IntPtr_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x000182CC File Offset: 0x000164CC
		[CallerCount(0)]
		public unsafe virtual ErrorCode GetLastError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetLastError_Public_Virtual_Final_New_ErrorCode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001831C File Offset: 0x0001651C
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long GetLastExtendedErrorCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00018378 File Offset: 0x00016578
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetPlayerDescription()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetPlayerDescription_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000183C4 File Offset: 0x000165C4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool PlayerSupportsLinearColorSpace()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00018420 File Offset: 0x00016620
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TimeRanges GetSeekableTimes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetSeekableTimes_Public_Virtual_Final_New_TimeRanges_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr3) : null;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00018478 File Offset: 0x00016678
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TimeRanges GetBufferedTimes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetBufferedTimes_Public_Virtual_Final_New_TimeRanges_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr3) : null;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000184D0 File Offset: 0x000166D0
		[CallerCount(0)]
		public unsafe virtual void GetTextureProperties(out FilterMode filterMode, out TextureWrapMode wrapMode, out int anisoLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &filterMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &wrapMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &anisoLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetTextureProperties_Public_Virtual_Final_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00018550 File Offset: 0x00016750
		[CallerCount(0)]
		public unsafe virtual void SetTextureProperties(FilterMode filterMode = FilterMode.Bilinear, TextureWrapMode wrapMode = TextureWrapMode.Clamp, int anisoLevel = 0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref filterMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wrapMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref anisoLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SetTextureProperties_Public_Virtual_Final_New_Void_FilterMode_TextureWrapMode_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x000185CC File Offset: 0x000167CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058150, XrefRangeEnd = 1058157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ApplyTextureProperties(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_ApplyTextureProperties_Protected_Virtual_New_Void_Texture_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00018630 File Offset: 0x00016830
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058158, RefRangeEnd = 1058160, XrefRangeStart = 1058157, XrefRangeEnd = 1058158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateDisplayFrameRate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_UpdateDisplayFrameRate_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00018674 File Offset: 0x00016874
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058160, XrefRangeEnd = 1058161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsExpectingNewVideoFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_IsExpectingNewVideoFrame_Protected_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000186C4 File Offset: 0x000168C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058167, RefRangeEnd = 1058168, XrefRangeStart = 1058161, XrefRangeEnd = 1058167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPlaybackStalled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00018720 File Offset: 0x00016920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058168, XrefRangeEnd = 1058173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool LoadSubtitlesSRT(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x00018788 File Offset: 0x00016988
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058173, XrefRangeEnd = 1058184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateSubtitles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_UpdateSubtitles_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000187D8 File Offset: 0x000169D8
		[CallerCount(0)]
		public unsafe virtual int GetSubtitleIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetSubtitleIndex_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00018834 File Offset: 0x00016A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058184, XrefRangeEnd = 1058186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetSubtitleText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetSubtitleText_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001888C File Offset: 0x00016A8C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x000188DC File Offset: 0x00016ADC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058186, XrefRangeEnd = 1058192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetCurrentTimeFrames(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Virtual_Final_New_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00018940 File Offset: 0x00016B40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1058196, RefRangeEnd = 1058202, XrefRangeStart = 1058192, XrefRangeEnd = 1058196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetDurationFrames(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetDurationFrames_Public_Virtual_Final_New_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x000189A4 File Offset: 0x00016BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058202, XrefRangeEnd = 1058203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetMaxFrameNumber(float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref overrideFrameRate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetMaxFrameNumber_Public_Virtual_Final_New_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00018A08 File Offset: 0x00016C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058203, XrefRangeEnd = 1058209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SeekToFrameRelative(int frameOffset, float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideFrameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SeekToFrameRelative_Public_Virtual_Final_New_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x00018A70 File Offset: 0x00016C70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058209, XrefRangeEnd = 1058214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SeekToFrame(int frame, float overrideFrameRate = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frame;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideFrameRate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SeekToFrame_Public_Virtual_Final_New_Void_Int32_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00018AD8 File Offset: 0x00016CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058216, RefRangeEnd = 1058217, XrefRangeStart = 1058214, XrefRangeEnd = 1058216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long UpdateBufferedDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Virtual_Final_New_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x00018B28 File Offset: 0x00016D28
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual long InternalUpdateBufferedDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_New_Int64_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x00018B84 File Offset: 0x00016D84
		[CallerCount(0)]
		public unsafe virtual BufferedFramesState GetBufferedFramesState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_New_BufferedFramesState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x00018BE0 File Offset: 0x00016DE0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetSlaves(Il2CppReferenceArray<IBufferedDisplay> slaves)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(slaves);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetSlaves_Public_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x00018C44 File Offset: 0x00016E44
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetBufferedDisplayMode(BufferedFrameSelectionMode mode, IBufferedDisplay master = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(master);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x00018CBC File Offset: 0x00016EBC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetBufferedDisplayOptions(bool pauseOnPrerollComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseOnPrerollComplete;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x00018D1C File Offset: 0x00016F1C
		[CallerCount(0)]
		public unsafe virtual PlaybackQualityStats GetPlaybackQualityStats()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Virtual_Final_New_PlaybackQualityStats_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlaybackQualityStats>(intPtr3) : null;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x00018D74 File Offset: 0x00016F74
		[CallerCount(0)]
		public unsafe virtual TextCue GetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTextCue_Public_Virtual_Final_New_TextCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextCue>(intPtr3) : null;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x00018DCC File Offset: 0x00016FCC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058224, RefRangeEnd = 1058226, XrefRangeStart = 1058217, XrefRangeEnd = 1058224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UpdateTextCue(bool force = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref force;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_UpdateTextCue_Protected_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x00018E30 File Offset: 0x00017030
		[CallerCount(0)]
		public unsafe virtual bool InternalIsChangedTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x00018E8C File Offset: 0x0001708C
		[CallerCount(0)]
		public unsafe virtual string InternalGetCurrentTextCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x00018EE4 File Offset: 0x000170E4
		[CallerCount(0)]
		public unsafe virtual VideoTracks GetVideoTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetVideoTracks_Public_Virtual_Final_New_VideoTracks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoTracks>(intPtr3) : null;
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x00018F3C File Offset: 0x0001713C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 365693, RefRangeEnd = 365699, XrefRangeStart = 365693, XrefRangeEnd = 365699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AudioTracks GetAudioTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetAudioTracks_Public_Virtual_Final_New_AudioTracks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioTracks>(intPtr3) : null;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x00018F94 File Offset: 0x00017194
		[CallerCount(0)]
		public unsafe virtual TextTracks GetTextTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetTextTracks_Public_Virtual_Final_New_TextTracks_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextTracks>(intPtr3) : null;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x00018FEC File Offset: 0x000171EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058226, XrefRangeEnd = 1058227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual VideoTrack GetActiveVideoTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetActiveVideoTrack_Public_Virtual_Final_New_VideoTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoTrack>(intPtr3) : null;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x00019044 File Offset: 0x00017244
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058227, XrefRangeEnd = 1058228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AudioTrack GetActiveAudioTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetActiveAudioTrack_Public_Virtual_Final_New_AudioTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioTrack>(intPtr3) : null;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001909C File Offset: 0x0001729C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058228, XrefRangeEnd = 1058229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TextTrack GetActiveTextTrack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_GetActiveTextTrack_Public_Virtual_Final_New_TextTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TextTrack>(intPtr3) : null;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x000190F4 File Offset: 0x000172F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058229, XrefRangeEnd = 1058230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetActiveVideoTrack(VideoTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SetActiveVideoTrack_Public_Virtual_Final_New_Void_VideoTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x00019150 File Offset: 0x00017350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058230, XrefRangeEnd = 1058231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetActiveAudioTrack(AudioTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SetActiveAudioTrack_Public_Virtual_Final_New_Void_AudioTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x000191AC File Offset: 0x000173AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058231, XrefRangeEnd = 1058232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetActiveTextTrack(TextTrack track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SetActiveTextTrack_Public_Virtual_Final_New_Void_TextTrack_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x00019208 File Offset: 0x00017408
		[CallerCount(0)]
		public unsafe virtual bool InternalIsChangedTracks(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Abstract_Virtual_New_Boolean_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x00019278 File Offset: 0x00017478
		[CallerCount(0)]
		public unsafe virtual int InternalGetTrackCount(TrackType trackType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Abstract_Virtual_New_Int32_TrackType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x000192E8 File Offset: 0x000174E8
		[CallerCount(0)]
		public unsafe virtual bool InternalSetActiveTrack(TrackType trackType, int trackUid)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackUid;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackType_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x00019368 File Offset: 0x00017568
		[CallerCount(0)]
		public unsafe virtual TrackBase InternalGetTrackInfo(TrackType trackType, int trackIndex, ref bool isActiveTrack)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref trackType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref trackIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isActiveTrack;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Abstract_Virtual_New_TrackBase_TrackType_Int32_byref_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TrackBase>(intPtr3) : null;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x00019404 File Offset: 0x00017604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1058232, XrefRangeEnd = 1058250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_InitTracks_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00019448 File Offset: 0x00017648
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1058252, RefRangeEnd = 1058254, XrefRangeStart = 1058250, XrefRangeEnd = 1058252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTracks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_UpdateTracks_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001948C File Offset: 0x0001768C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058268, RefRangeEnd = 1058269, XrefRangeStart = 1058254, XrefRangeEnd = 1058268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateTrackCollection(TrackCollection collection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_PopulateTrackCollection_Private_Void_TrackCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x000194E8 File Offset: 0x000176E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1058276, RefRangeEnd = 1058279, XrefRangeStart = 1058269, XrefRangeEnd = 1058276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetActiveTrack(TrackCollection collection, TrackBase track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(collection);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(track);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseMediaPlayer.NativeMethodInfoPtr_SetActiveTrack_Private_Void_TrackCollection_TrackBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001955C File Offset: 0x0001775C
		// Note: this type is marked as 'beforefieldinit'.
		static BaseMediaPlayer()
		{
			Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "BaseMediaPlayer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr);
			BaseMediaPlayer.NativeFieldInfoPtr__playerDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_playerDescription");
			BaseMediaPlayer.NativeFieldInfoPtr__lastError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_lastError");
			BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureFilterMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_defaultTextureFilterMode");
			BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureWrapMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_defaultTextureWrapMode");
			BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureAnisoLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_defaultTextureAnisoLevel");
			BaseMediaPlayer.NativeFieldInfoPtr__mediaHints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_mediaHints");
			BaseMediaPlayer.NativeFieldInfoPtr__seekableTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_seekableTimes");
			BaseMediaPlayer.NativeFieldInfoPtr__bufferedTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_bufferedTimes");
			BaseMediaPlayer.NativeFieldInfoPtr__displayRateTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_displayRateTimer");
			BaseMediaPlayer.NativeFieldInfoPtr__displayRateLastFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_displayRateLastFrameCount");
			BaseMediaPlayer.NativeFieldInfoPtr__displayRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_displayRate");
			BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_stallDetectionTimer");
			BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_stallDetectionFrame");
			BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionGuard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_stallDetectionGuard");
			BaseMediaPlayer.NativeFieldInfoPtr__subtitles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_subtitles");
			BaseMediaPlayer.NativeFieldInfoPtr__currentSubtitle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_currentSubtitle");
			BaseMediaPlayer.NativeFieldInfoPtr__unityFrameCountBufferedDisplayGuard = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_unityFrameCountBufferedDisplayGuard");
			BaseMediaPlayer.NativeFieldInfoPtr__playbackQualityStats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_playbackQualityStats");
			BaseMediaPlayer.NativeFieldInfoPtr__currentTextCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_currentTextCue");
			BaseMediaPlayer.NativeFieldInfoPtr__videoTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_videoTracks");
			BaseMediaPlayer.NativeFieldInfoPtr__audioTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_audioTracks");
			BaseMediaPlayer.NativeFieldInfoPtr__textTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_textTracks");
			BaseMediaPlayer.NativeFieldInfoPtr__trackCollections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, "_trackCollections");
			BaseMediaPlayer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663777);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVersion_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663778);
			BaseMediaPlayer.NativeMethodInfoPtr_GetExpectedVersion_Public_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663779);
			BaseMediaPlayer.NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663780);
			BaseMediaPlayer.NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663781);
			BaseMediaPlayer.NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_New_Boolean_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663782);
			BaseMediaPlayer.NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663783);
			BaseMediaPlayer.NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663784);
			BaseMediaPlayer.NativeMethodInfoPtr_CloseMedia_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663785);
			BaseMediaPlayer.NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663786);
			BaseMediaPlayer.NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663787);
			BaseMediaPlayer.NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663788);
			BaseMediaPlayer.NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663789);
			BaseMediaPlayer.NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663790);
			BaseMediaPlayer.NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663791);
			BaseMediaPlayer.NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663792);
			BaseMediaPlayer.NativeMethodInfoPtr_Rewind_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663793);
			BaseMediaPlayer.NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663794);
			BaseMediaPlayer.NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663795);
			BaseMediaPlayer.NativeMethodInfoPtr_SeekWithTolerance_Public_Virtual_New_Void_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663796);
			BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663797);
			BaseMediaPlayer.NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_New_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663798);
			BaseMediaPlayer.NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663799);
			BaseMediaPlayer.NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663800);
			BaseMediaPlayer.NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663801);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663802);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663803);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663804);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663805);
			BaseMediaPlayer.NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663806);
			BaseMediaPlayer.NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663807);
			BaseMediaPlayer.NativeMethodInfoPtr_IsVideoStereo_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663808);
			BaseMediaPlayer.NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663809);
			BaseMediaPlayer.NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663810);
			BaseMediaPlayer.NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663811);
			BaseMediaPlayer.NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663812);
			BaseMediaPlayer.NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663813);
			BaseMediaPlayer.NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_New_Boolean_Camera_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663814);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureCount_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663815);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663816);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663817);
			BaseMediaPlayer.NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663818);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663819);
			BaseMediaPlayer.NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663820);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663821);
			BaseMediaPlayer.NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663822);
			BaseMediaPlayer.NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663823);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663824);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_New_Matrix4x4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663825);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663826);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Abstract_Virtual_New_StereoPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663827);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_New_TransparencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663828);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663829);
			BaseMediaPlayer.NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663830);
			BaseMediaPlayer.NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663831);
			BaseMediaPlayer.NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663832);
			BaseMediaPlayer.NativeMethodInfoPtr_SetBalance_Public_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663833);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663834);
			BaseMediaPlayer.NativeMethodInfoPtr_GetBalance_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663835);
			BaseMediaPlayer.NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663836);
			BaseMediaPlayer.NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_New_AudioChannelMaskFlags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663837);
			BaseMediaPlayer.NativeMethodInfoPtr_GrabAudio_Public_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663838);
			BaseMediaPlayer.NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663839);
			BaseMediaPlayer.NativeMethodInfoPtr_AudioConfigurationChanged_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663840);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663841);
			BaseMediaPlayer.NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663842);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_New_Void_Audio360ChannelMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663843);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663844);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_New_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663845);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_New_Void_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663846);
			BaseMediaPlayer.NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663847);
			BaseMediaPlayer.NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663848);
			BaseMediaPlayer.NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663849);
			BaseMediaPlayer.NativeMethodInfoPtr_IsMediaCachingSupported_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663850);
			BaseMediaPlayer.NativeMethodInfoPtr_AddMediaToCache_Public_Virtual_New_Void_String_String_MediaCachingOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663851);
			BaseMediaPlayer.NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663852);
			BaseMediaPlayer.NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663853);
			BaseMediaPlayer.NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663854);
			BaseMediaPlayer.NativeMethodInfoPtr_RemoveMediaFromCache_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663855);
			BaseMediaPlayer.NativeMethodInfoPtr_GetCachedMediaStatus_Public_Virtual_New_CachedMediaStatus_String_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663856);
			BaseMediaPlayer.NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663857);
			BaseMediaPlayer.NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663858);
			BaseMediaPlayer.NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663859);
			BaseMediaPlayer.NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Virtual_New_Void_ExternalPlaybackVideoGravity_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663860);
			BaseMediaPlayer.NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663861);
			BaseMediaPlayer.NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663862);
			BaseMediaPlayer.NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663863);
			BaseMediaPlayer.NativeMethodInfoPtr_BeginRender_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663864);
			BaseMediaPlayer.NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663865);
			BaseMediaPlayer.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663866);
			BaseMediaPlayer.NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663867);
			BaseMediaPlayer.NativeMethodInfoPtr_EndUpdate_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663868);
			BaseMediaPlayer.NativeMethodInfoPtr_GetNativePlayerHandle_Public_Virtual_New_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663869);
			BaseMediaPlayer.NativeMethodInfoPtr_GetLastError_Public_Virtual_Final_New_ErrorCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663870);
			BaseMediaPlayer.NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663871);
			BaseMediaPlayer.NativeMethodInfoPtr_GetPlayerDescription_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663872);
			BaseMediaPlayer.NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663873);
			BaseMediaPlayer.NativeMethodInfoPtr_GetSeekableTimes_Public_Virtual_Final_New_TimeRanges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663874);
			BaseMediaPlayer.NativeMethodInfoPtr_GetBufferedTimes_Public_Virtual_Final_New_TimeRanges_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663875);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextureProperties_Public_Virtual_Final_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663876);
			BaseMediaPlayer.NativeMethodInfoPtr_SetTextureProperties_Public_Virtual_Final_New_Void_FilterMode_TextureWrapMode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663877);
			BaseMediaPlayer.NativeMethodInfoPtr_ApplyTextureProperties_Protected_Virtual_New_Void_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663878);
			BaseMediaPlayer.NativeMethodInfoPtr_UpdateDisplayFrameRate_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663879);
			BaseMediaPlayer.NativeMethodInfoPtr_IsExpectingNewVideoFrame_Protected_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663880);
			BaseMediaPlayer.NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663881);
			BaseMediaPlayer.NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663882);
			BaseMediaPlayer.NativeMethodInfoPtr_UpdateSubtitles_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663883);
			BaseMediaPlayer.NativeMethodInfoPtr_GetSubtitleIndex_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663884);
			BaseMediaPlayer.NativeMethodInfoPtr_GetSubtitleText_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663885);
			BaseMediaPlayer.NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663886);
			BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Virtual_Final_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663887);
			BaseMediaPlayer.NativeMethodInfoPtr_GetDurationFrames_Public_Virtual_Final_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663888);
			BaseMediaPlayer.NativeMethodInfoPtr_GetMaxFrameNumber_Public_Virtual_Final_New_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663889);
			BaseMediaPlayer.NativeMethodInfoPtr_SeekToFrameRelative_Public_Virtual_Final_New_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663890);
			BaseMediaPlayer.NativeMethodInfoPtr_SeekToFrame_Public_Virtual_Final_New_Void_Int32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663891);
			BaseMediaPlayer.NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Virtual_Final_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663892);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_New_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663893);
			BaseMediaPlayer.NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_New_BufferedFramesState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663894);
			BaseMediaPlayer.NativeMethodInfoPtr_SetSlaves_Public_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663895);
			BaseMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663896);
			BaseMediaPlayer.NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663897);
			BaseMediaPlayer.NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Virtual_Final_New_PlaybackQualityStats_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663898);
			BaseMediaPlayer.NativeMethodInfoPtr_GetCurrentTextCue_Public_Virtual_Final_New_TextCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663899);
			BaseMediaPlayer.NativeMethodInfoPtr_UpdateTextCue_Protected_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663900);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663901);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663902);
			BaseMediaPlayer.NativeMethodInfoPtr_GetVideoTracks_Public_Virtual_Final_New_VideoTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663903);
			BaseMediaPlayer.NativeMethodInfoPtr_GetAudioTracks_Public_Virtual_Final_New_AudioTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663904);
			BaseMediaPlayer.NativeMethodInfoPtr_GetTextTracks_Public_Virtual_Final_New_TextTracks_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663905);
			BaseMediaPlayer.NativeMethodInfoPtr_GetActiveVideoTrack_Public_Virtual_Final_New_VideoTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663906);
			BaseMediaPlayer.NativeMethodInfoPtr_GetActiveAudioTrack_Public_Virtual_Final_New_AudioTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663907);
			BaseMediaPlayer.NativeMethodInfoPtr_GetActiveTextTrack_Public_Virtual_Final_New_TextTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663908);
			BaseMediaPlayer.NativeMethodInfoPtr_SetActiveVideoTrack_Public_Virtual_Final_New_Void_VideoTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663909);
			BaseMediaPlayer.NativeMethodInfoPtr_SetActiveAudioTrack_Public_Virtual_Final_New_Void_AudioTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663910);
			BaseMediaPlayer.NativeMethodInfoPtr_SetActiveTextTrack_Public_Virtual_Final_New_Void_TextTrack_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663911);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Abstract_Virtual_New_Boolean_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663912);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTrackCount_Internal_Abstract_Virtual_New_Int32_TrackType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663913);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663914);
			BaseMediaPlayer.NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Abstract_Virtual_New_TrackBase_TrackType_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663915);
			BaseMediaPlayer.NativeMethodInfoPtr_InitTracks_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663916);
			BaseMediaPlayer.NativeMethodInfoPtr_UpdateTracks_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663917);
			BaseMediaPlayer.NativeMethodInfoPtr_PopulateTrackCollection_Private_Void_TrackCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663918);
			BaseMediaPlayer.NativeMethodInfoPtr_SetActiveTrack_Private_Void_TrackCollection_TrackBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseMediaPlayer>.NativeClassPtr, 100663919);
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public BaseMediaPlayer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001A284 File Offset: 0x00018484
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0001A2AD File Offset: 0x000184AD
		public unsafe string _playerDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__playerDescription);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__playerDescription), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0001A2D4 File Offset: 0x000184D4
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0001A2FC File Offset: 0x000184FC
		public unsafe ErrorCode _lastError
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__lastError);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__lastError)) = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0001A320 File Offset: 0x00018520
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0001A348 File Offset: 0x00018548
		public unsafe FilterMode _defaultTextureFilterMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureFilterMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureFilterMode)) = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0001A36C File Offset: 0x0001856C
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0001A394 File Offset: 0x00018594
		public unsafe TextureWrapMode _defaultTextureWrapMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureWrapMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureWrapMode)) = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0001A3B8 File Offset: 0x000185B8
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0001A3E0 File Offset: 0x000185E0
		public unsafe int _defaultTextureAnisoLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureAnisoLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__defaultTextureAnisoLevel)) = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0001A404 File Offset: 0x00018604
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0001A42C File Offset: 0x0001862C
		public unsafe MediaHints _mediaHints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__mediaHints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__mediaHints)) = value;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0001A450 File Offset: 0x00018650
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0001A484 File Offset: 0x00018684
		public unsafe TimeRanges _seekableTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__seekableTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__seekableTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0001A4AC File Offset: 0x000186AC
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0001A4E0 File Offset: 0x000186E0
		public unsafe TimeRanges _bufferedTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__bufferedTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeRanges>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__bufferedTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0001A508 File Offset: 0x00018708
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0001A530 File Offset: 0x00018730
		public unsafe float _displayRateTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRateTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRateTimer)) = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0001A554 File Offset: 0x00018754
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0001A57C File Offset: 0x0001877C
		public unsafe int _displayRateLastFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRateLastFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRateLastFrameCount)) = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0001A5A0 File Offset: 0x000187A0
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0001A5C8 File Offset: 0x000187C8
		public unsafe float _displayRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__displayRate)) = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001A5EC File Offset: 0x000187EC
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0001A614 File Offset: 0x00018814
		public unsafe float _stallDetectionTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionTimer)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001A638 File Offset: 0x00018838
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0001A660 File Offset: 0x00018860
		public unsafe int _stallDetectionFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionFrame)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001A684 File Offset: 0x00018884
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0001A6AC File Offset: 0x000188AC
		public unsafe int _stallDetectionGuard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionGuard);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__stallDetectionGuard)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001A6D0 File Offset: 0x000188D0
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0001A704 File Offset: 0x00018904
		public unsafe List<Subtitle> _subtitles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__subtitles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Subtitle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__subtitles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001A72C File Offset: 0x0001892C
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0001A760 File Offset: 0x00018960
		public unsafe Subtitle _currentSubtitle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__currentSubtitle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Subtitle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__currentSubtitle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001A788 File Offset: 0x00018988
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0001A7B0 File Offset: 0x000189B0
		public unsafe int _unityFrameCountBufferedDisplayGuard
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__unityFrameCountBufferedDisplayGuard);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__unityFrameCountBufferedDisplayGuard)) = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0001A7D4 File Offset: 0x000189D4
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0001A808 File Offset: 0x00018A08
		public unsafe PlaybackQualityStats _playbackQualityStats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__playbackQualityStats);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlaybackQualityStats>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__playbackQualityStats), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0001A830 File Offset: 0x00018A30
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0001A864 File Offset: 0x00018A64
		public unsafe TextCue _currentTextCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__currentTextCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__currentTextCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001A88C File Offset: 0x00018A8C
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001A8C0 File Offset: 0x00018AC0
		public unsafe VideoTracks _videoTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__videoTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__videoTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001A8E8 File Offset: 0x00018AE8
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0001A91C File Offset: 0x00018B1C
		public unsafe AudioTracks _audioTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__audioTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__audioTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0001A944 File Offset: 0x00018B44
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0001A978 File Offset: 0x00018B78
		public unsafe TextTracks _textTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__textTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextTracks>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__textTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0001A9A0 File Offset: 0x00018BA0
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0001A9D4 File Offset: 0x00018BD4
		public unsafe Il2CppReferenceArray<TrackCollection> _trackCollections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__trackCollections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackCollection>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseMediaPlayer.NativeFieldInfoPtr__trackCollections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000377 RID: 887
		private static readonly IntPtr NativeFieldInfoPtr__playerDescription;

		// Token: 0x04000378 RID: 888
		private static readonly IntPtr NativeFieldInfoPtr__lastError;

		// Token: 0x04000379 RID: 889
		private static readonly IntPtr NativeFieldInfoPtr__defaultTextureFilterMode;

		// Token: 0x0400037A RID: 890
		private static readonly IntPtr NativeFieldInfoPtr__defaultTextureWrapMode;

		// Token: 0x0400037B RID: 891
		private static readonly IntPtr NativeFieldInfoPtr__defaultTextureAnisoLevel;

		// Token: 0x0400037C RID: 892
		private static readonly IntPtr NativeFieldInfoPtr__mediaHints;

		// Token: 0x0400037D RID: 893
		private static readonly IntPtr NativeFieldInfoPtr__seekableTimes;

		// Token: 0x0400037E RID: 894
		private static readonly IntPtr NativeFieldInfoPtr__bufferedTimes;

		// Token: 0x0400037F RID: 895
		private static readonly IntPtr NativeFieldInfoPtr__displayRateTimer;

		// Token: 0x04000380 RID: 896
		private static readonly IntPtr NativeFieldInfoPtr__displayRateLastFrameCount;

		// Token: 0x04000381 RID: 897
		private static readonly IntPtr NativeFieldInfoPtr__displayRate;

		// Token: 0x04000382 RID: 898
		private static readonly IntPtr NativeFieldInfoPtr__stallDetectionTimer;

		// Token: 0x04000383 RID: 899
		private static readonly IntPtr NativeFieldInfoPtr__stallDetectionFrame;

		// Token: 0x04000384 RID: 900
		private static readonly IntPtr NativeFieldInfoPtr__stallDetectionGuard;

		// Token: 0x04000385 RID: 901
		private static readonly IntPtr NativeFieldInfoPtr__subtitles;

		// Token: 0x04000386 RID: 902
		private static readonly IntPtr NativeFieldInfoPtr__currentSubtitle;

		// Token: 0x04000387 RID: 903
		private static readonly IntPtr NativeFieldInfoPtr__unityFrameCountBufferedDisplayGuard;

		// Token: 0x04000388 RID: 904
		private static readonly IntPtr NativeFieldInfoPtr__playbackQualityStats;

		// Token: 0x04000389 RID: 905
		private static readonly IntPtr NativeFieldInfoPtr__currentTextCue;

		// Token: 0x0400038A RID: 906
		private static readonly IntPtr NativeFieldInfoPtr__videoTracks;

		// Token: 0x0400038B RID: 907
		private static readonly IntPtr NativeFieldInfoPtr__audioTracks;

		// Token: 0x0400038C RID: 908
		private static readonly IntPtr NativeFieldInfoPtr__textTracks;

		// Token: 0x0400038D RID: 909
		private static readonly IntPtr NativeFieldInfoPtr__trackCollections;

		// Token: 0x0400038E RID: 910
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400038F RID: 911
		private static readonly IntPtr NativeMethodInfoPtr_GetVersion_Public_Abstract_Virtual_New_String_0;

		// Token: 0x04000390 RID: 912
		private static readonly IntPtr NativeMethodInfoPtr_GetExpectedVersion_Public_Abstract_Virtual_New_String_0;

		// Token: 0x04000391 RID: 913
		private static readonly IntPtr NativeMethodInfoPtr_OpenMedia_Public_Abstract_Virtual_New_Boolean_String_Int64_String_MediaHints_Int32_Boolean_0;

		// Token: 0x04000392 RID: 914
		private static readonly IntPtr NativeMethodInfoPtr_OpenMediaFromBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000393 RID: 915
		private static readonly IntPtr NativeMethodInfoPtr_StartOpenMediaFromBuffer_Public_Virtual_New_Boolean_UInt64_0;

		// Token: 0x04000394 RID: 916
		private static readonly IntPtr NativeMethodInfoPtr_AddChunkToMediaBuffer_Public_Virtual_New_Boolean_Il2CppStructArray_1_Byte_UInt64_UInt64_0;

		// Token: 0x04000395 RID: 917
		private static readonly IntPtr NativeMethodInfoPtr_EndOpenMediaFromBuffer_Public_Virtual_New_Boolean_0;

		// Token: 0x04000396 RID: 918
		private static readonly IntPtr NativeMethodInfoPtr_CloseMedia_Public_Virtual_New_Void_0;

		// Token: 0x04000397 RID: 919
		private static readonly IntPtr NativeMethodInfoPtr_SetLooping_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x04000398 RID: 920
		private static readonly IntPtr NativeMethodInfoPtr_IsLooping_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x04000399 RID: 921
		private static readonly IntPtr NativeMethodInfoPtr_HasMetaData_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400039A RID: 922
		private static readonly IntPtr NativeMethodInfoPtr_CanPlay_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400039B RID: 923
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400039C RID: 924
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400039D RID: 925
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400039E RID: 926
		private static readonly IntPtr NativeMethodInfoPtr_Rewind_Public_Virtual_New_Void_0;

		// Token: 0x0400039F RID: 927
		private static readonly IntPtr NativeMethodInfoPtr_Seek_Public_Abstract_Virtual_New_Void_Double_0;

		// Token: 0x040003A0 RID: 928
		private static readonly IntPtr NativeMethodInfoPtr_SeekFast_Public_Abstract_Virtual_New_Void_Double_0;

		// Token: 0x040003A1 RID: 929
		private static readonly IntPtr NativeMethodInfoPtr_SeekWithTolerance_Public_Virtual_New_Void_Double_Double_Double_0;

		// Token: 0x040003A2 RID: 930
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTime_Public_Abstract_Virtual_New_Double_0;

		// Token: 0x040003A3 RID: 931
		private static readonly IntPtr NativeMethodInfoPtr_GetProgramDateTime_Public_Virtual_New_DateTime_0;

		// Token: 0x040003A4 RID: 932
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackRate_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040003A5 RID: 933
		private static readonly IntPtr NativeMethodInfoPtr_SetPlaybackRate_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x040003A6 RID: 934
		private static readonly IntPtr NativeMethodInfoPtr_GetDuration_Public_Abstract_Virtual_New_Double_0;

		// Token: 0x040003A7 RID: 935
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoWidth_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040003A8 RID: 936
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoHeight_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040003A9 RID: 937
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoFrameRate_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040003AA RID: 938
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoDisplayRate_Public_Virtual_New_Single_0;

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeMethodInfoPtr_HasAudio_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeMethodInfoPtr_HasVideo_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeMethodInfoPtr_IsVideoStereo_Public_Boolean_0;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeMethodInfoPtr_IsSeeking_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_IsPaused_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr_IsFinished_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003B2 RID: 946
		private static readonly IntPtr NativeMethodInfoPtr_IsBuffering_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003B3 RID: 947
		private static readonly IntPtr NativeMethodInfoPtr_WaitForNextFrame_Public_Virtual_New_Boolean_Camera_Int32_0;

		// Token: 0x040003B4 RID: 948
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureCount_Public_Virtual_New_Int32_0;

		// Token: 0x040003B5 RID: 949
		private static readonly IntPtr NativeMethodInfoPtr_GetTexture_Public_Abstract_Virtual_New_Texture_Int32_0;

		// Token: 0x040003B6 RID: 950
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureFrameCount_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x040003B7 RID: 951
		private static readonly IntPtr NativeMethodInfoPtr_SupportsTextureFrameCount_Public_Virtual_New_Boolean_0;

		// Token: 0x040003B8 RID: 952
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTimeStamp_Public_Virtual_New_Int64_0;

		// Token: 0x040003B9 RID: 953
		private static readonly IntPtr NativeMethodInfoPtr_RequiresVerticalFlip_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003BA RID: 954
		private static readonly IntPtr NativeMethodInfoPtr_GetTexturePixelAspectRatio_Public_Virtual_New_Single_0;

		// Token: 0x040003BB RID: 955
		private static readonly IntPtr NativeMethodInfoPtr_GetYpCbCrTransform_Public_Virtual_New_Matrix4x4_0;

		// Token: 0x040003BC RID: 956
		private static readonly IntPtr NativeMethodInfoPtr_GetAffineTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0;

		// Token: 0x040003BD RID: 957
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTransform_Public_Virtual_New_Il2CppStructArray_1_Single_0;

		// Token: 0x040003BE RID: 958
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureMatrix_Public_Virtual_New_Matrix4x4_0;

		// Token: 0x040003BF RID: 959
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureStereoPacking_Public_Virtual_Final_New_StereoPacking_0;

		// Token: 0x040003C0 RID: 960
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTextureStereoPacking_Internal_Abstract_Virtual_New_StereoPacking_0;

		// Token: 0x040003C1 RID: 961
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureTransparency_Public_Virtual_New_TransparencyMode_0;

		// Token: 0x040003C2 RID: 962
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureAlphaPacking_Public_Virtual_Final_New_AlphaPacking_0;

		// Token: 0x040003C3 RID: 963
		private static readonly IntPtr NativeMethodInfoPtr_MuteAudio_Public_Abstract_Virtual_New_Void_Boolean_0;

		// Token: 0x040003C4 RID: 964
		private static readonly IntPtr NativeMethodInfoPtr_IsMuted_Public_Abstract_Virtual_New_Boolean_0;

		// Token: 0x040003C5 RID: 965
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Abstract_Virtual_New_Void_Single_0;

		// Token: 0x040003C6 RID: 966
		private static readonly IntPtr NativeMethodInfoPtr_SetBalance_Public_Virtual_New_Void_Single_0;

		// Token: 0x040003C7 RID: 967
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Abstract_Virtual_New_Single_0;

		// Token: 0x040003C8 RID: 968
		private static readonly IntPtr NativeMethodInfoPtr_GetBalance_Public_Virtual_New_Single_0;

		// Token: 0x040003C9 RID: 969
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelCount_Public_Virtual_New_Int32_0;

		// Token: 0x040003CA RID: 970
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioChannelMask_Public_Virtual_New_AudioChannelMaskFlags_0;

		// Token: 0x040003CB RID: 971
		private static readonly IntPtr NativeMethodInfoPtr_GrabAudio_Public_Virtual_New_Int32_Il2CppStructArray_1_Single_Int32_Int32_0;

		// Token: 0x040003CC RID: 972
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioBufferedSampleCount_Public_Virtual_New_Int32_0;

		// Token: 0x040003CD RID: 973
		private static readonly IntPtr NativeMethodInfoPtr_AudioConfigurationChanged_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x040003CE RID: 974
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioHeadRotation_Public_Virtual_New_Void_Quaternion_0;

		// Token: 0x040003CF RID: 975
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioHeadRotation_Public_Virtual_New_Void_0;

		// Token: 0x040003D0 RID: 976
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioChannelMode_Public_Virtual_New_Void_Audio360ChannelMode_0;

		// Token: 0x040003D1 RID: 977
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusEnabled_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x040003D2 RID: 978
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusProperties_Public_Virtual_New_Void_Single_Single_0;

		// Token: 0x040003D3 RID: 979
		private static readonly IntPtr NativeMethodInfoPtr_SetAudioFocusRotation_Public_Virtual_New_Void_Quaternion_0;

		// Token: 0x040003D4 RID: 980
		private static readonly IntPtr NativeMethodInfoPtr_ResetAudioFocus_Public_Virtual_New_Void_0;

		// Token: 0x040003D5 RID: 981
		private static readonly IntPtr NativeMethodInfoPtr_GetEstimatedTotalBandwidthUsed_Public_Virtual_New_Int64_0;

		// Token: 0x040003D6 RID: 982
		private static readonly IntPtr NativeMethodInfoPtr_SetPlayWithoutBuffering_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeMethodInfoPtr_IsMediaCachingSupported_Public_Virtual_New_Boolean_0;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeMethodInfoPtr_AddMediaToCache_Public_Virtual_New_Void_String_String_MediaCachingOptions_0;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeMethodInfoPtr_CancelDownloadOfMediaToCache_Public_Virtual_New_Void_String_0;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_PauseDownloadOfMediaToCache_Public_Virtual_New_Void_String_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_ResumeDownloadOfMediaToCache_Public_Virtual_New_Void_String_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_RemoveMediaFromCache_Public_Virtual_New_Void_String_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedMediaStatus_Public_Virtual_New_CachedMediaStatus_String_byref_Single_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_IsExternalPlaybackSupported_Public_Virtual_New_Boolean_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_IsExternalPlaybackActive_Public_Virtual_New_Boolean_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_SetAllowsExternalPlayback_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_SetExternalPlaybackVideoGravity_Public_Virtual_New_Void_ExternalPlaybackVideoGravity_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_SetKeyServerAuthToken_Public_Virtual_New_Void_String_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_SetOverrideDecryptionKey_Public_Virtual_New_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_BeginRender_Public_Virtual_New_Void_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_Render_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_GetDecoderPerformance_Public_Virtual_New_Boolean_byref_Int32_byref_Int32_byref_Int32_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_EndUpdate_Public_Virtual_New_Void_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_GetNativePlayerHandle_Public_Virtual_New_IntPtr_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_GetLastError_Public_Virtual_Final_New_ErrorCode_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_GetLastExtendedErrorCode_Public_Virtual_New_Int64_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_GetPlayerDescription_Public_Virtual_Final_New_String_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_PlayerSupportsLinearColorSpace_Public_Virtual_New_Boolean_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_GetSeekableTimes_Public_Virtual_Final_New_TimeRanges_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferedTimes_Public_Virtual_Final_New_TimeRanges_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureProperties_Public_Virtual_Final_New_Void_byref_FilterMode_byref_TextureWrapMode_byref_Int32_0;

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeMethodInfoPtr_SetTextureProperties_Public_Virtual_Final_New_Void_FilterMode_TextureWrapMode_Int32_0;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_ApplyTextureProperties_Protected_Virtual_New_Void_Texture_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_UpdateDisplayFrameRate_Protected_Void_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_IsExpectingNewVideoFrame_Protected_Boolean_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_IsPlaybackStalled_Public_Virtual_New_Boolean_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_LoadSubtitlesSRT_Public_Virtual_Final_New_Boolean_String_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_UpdateSubtitles_Public_Virtual_New_Void_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtitleIndex_Public_Virtual_New_Int32_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_GetSubtitleText_Public_Virtual_New_String_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Virtual_New_Void_0;

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTimeFrames_Public_Virtual_Final_New_Int32_Single_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_GetDurationFrames_Public_Virtual_Final_New_Int32_Single_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxFrameNumber_Public_Virtual_Final_New_Int32_Single_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_SeekToFrameRelative_Public_Virtual_Final_New_Void_Int32_Single_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr_SeekToFrame_Public_Virtual_Final_New_Void_Int32_Single_0;

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBufferedDisplay_Public_Virtual_Final_New_Int64_0;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeMethodInfoPtr_InternalUpdateBufferedDisplay_Internal_Virtual_New_Int64_0;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeMethodInfoPtr_GetBufferedFramesState_Public_Virtual_New_BufferedFramesState_0;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeMethodInfoPtr_SetSlaves_Public_Virtual_New_Void_Il2CppReferenceArray_1_IBufferedDisplay_0;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayMode_Public_Virtual_New_Void_BufferedFrameSelectionMode_IBufferedDisplay_0;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_SetBufferedDisplayOptions_Public_Virtual_New_Void_Boolean_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_GetPlaybackQualityStats_Public_Virtual_Final_New_PlaybackQualityStats_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTextCue_Public_Virtual_Final_New_TextCue_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTextCue_Protected_Boolean_Boolean_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTextCue_Internal_Abstract_Virtual_New_Boolean_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetCurrentTextCue_Internal_Abstract_Virtual_New_String_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_GetVideoTracks_Public_Virtual_Final_New_VideoTracks_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_GetAudioTracks_Public_Virtual_Final_New_AudioTracks_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_GetTextTracks_Public_Virtual_Final_New_TextTracks_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveVideoTrack_Public_Virtual_Final_New_VideoTrack_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveAudioTrack_Public_Virtual_Final_New_AudioTrack_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_GetActiveTextTrack_Public_Virtual_Final_New_TextTrack_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveVideoTrack_Public_Virtual_Final_New_Void_VideoTrack_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveAudioTrack_Public_Virtual_Final_New_Void_AudioTrack_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveTextTrack_Public_Virtual_Final_New_Void_TextTrack_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_InternalIsChangedTracks_Internal_Abstract_Virtual_New_Boolean_TrackType_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackCount_Internal_Abstract_Virtual_New_Int32_TrackType_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_InternalSetActiveTrack_Internal_Abstract_Virtual_New_Boolean_TrackType_Int32_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_InternalGetTrackInfo_Internal_Abstract_Virtual_New_TrackBase_TrackType_Int32_byref_Boolean_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_InitTracks_Private_Void_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTracks_Protected_Void_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_PopulateTrackCollection_Private_Void_TrackCollection_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_SetActiveTrack_Private_Void_TrackCollection_TrackBase_0;
	}
}
