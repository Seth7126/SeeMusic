using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000063 RID: 99
	public class PlaybackQualityStats : Object
	{
		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x00020810 File Offset: 0x0001EA10
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x00020860 File Offset: 0x0001EA60
		public unsafe int SkippedFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_SkippedFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_SkippedFrames_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x000208B4 File Offset: 0x0001EAB4
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x00020904 File Offset: 0x0001EB04
		public unsafe int DuplicateFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_DuplicateFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_DuplicateFrames_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00020958 File Offset: 0x0001EB58
		// (set) Token: 0x0600063D RID: 1597 RVA: 0x000209A8 File Offset: 0x0001EBA8
		public unsafe int UnityDroppedFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_UnityDroppedFrames_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_UnityDroppedFrames_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x000209FC File Offset: 0x0001EBFC
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x00020A4C File Offset: 0x0001EC4C
		public unsafe float PerfectFramesT
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_PerfectFramesT_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 936963, RefRangeEnd = 936970, XrefRangeStart = 936963, XrefRangeEnd = 936970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_PerfectFramesT_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x00020AEC File Offset: 0x0001ECEC
		public unsafe string VSyncStatus
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_VSyncStatus_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_VSyncStatus_Private_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x00020B48 File Offset: 0x0001ED48
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x00020B98 File Offset: 0x0001ED98
		public unsafe int PerfectFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_PerfectFrames_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_PerfectFrames_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x00020BEC File Offset: 0x0001EDEC
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x00020C3C File Offset: 0x0001EE3C
		public unsafe int TotalFrames
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_TotalFrames_Private_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_TotalFrames_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x00020C90 File Offset: 0x0001EE90
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x00020CE0 File Offset: 0x0001EEE0
		public unsafe bool LogIssues
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_get_LogIssues_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_set_LogIssues_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x00020D34 File Offset: 0x0001EF34
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x00020D78 File Offset: 0x0001EF78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058845, RefRangeEnd = 1058846, XrefRangeStart = 1058814, XrefRangeEnd = 1058845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start(BaseMediaPlayer player)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_Start_Internal_Void_BaseMediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x00020DD4 File Offset: 0x0001EFD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1058933, RefRangeEnd = 1058934, XrefRangeStart = 1058846, XrefRangeEnd = 1058933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_Update_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x00020E18 File Offset: 0x0001F018
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGameViewVSyncEnabled()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr_IsGameViewVSyncEnabled_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x00020E5C File Offset: 0x0001F05C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlaybackQualityStats()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlaybackQualityStats.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x00020EA8 File Offset: 0x0001F0A8
		// Note: this type is marked as 'beforefieldinit'.
		static PlaybackQualityStats()
		{
			Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "PlaybackQualityStats");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr);
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<SkippedFrames>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<DuplicateFrames>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<UnityDroppedFrames>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<PerfectFramesT>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<VSyncStatus>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<PerfectFrames>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<TotalFrames>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "<LogIssues>k__BackingField");
			PlaybackQualityStats.NativeFieldInfoPtr__sameFrameCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "_sameFrameCount");
			PlaybackQualityStats.NativeFieldInfoPtr__lastTimeStamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "_lastTimeStamp");
			PlaybackQualityStats.NativeFieldInfoPtr__player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, "_player");
			PlaybackQualityStats.NativeMethodInfoPtr_get_SkippedFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664093);
			PlaybackQualityStats.NativeMethodInfoPtr_set_SkippedFrames_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664094);
			PlaybackQualityStats.NativeMethodInfoPtr_get_DuplicateFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664095);
			PlaybackQualityStats.NativeMethodInfoPtr_set_DuplicateFrames_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664096);
			PlaybackQualityStats.NativeMethodInfoPtr_get_UnityDroppedFrames_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664097);
			PlaybackQualityStats.NativeMethodInfoPtr_set_UnityDroppedFrames_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664098);
			PlaybackQualityStats.NativeMethodInfoPtr_get_PerfectFramesT_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664099);
			PlaybackQualityStats.NativeMethodInfoPtr_set_PerfectFramesT_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664100);
			PlaybackQualityStats.NativeMethodInfoPtr_get_VSyncStatus_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664101);
			PlaybackQualityStats.NativeMethodInfoPtr_set_VSyncStatus_Private_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664102);
			PlaybackQualityStats.NativeMethodInfoPtr_get_PerfectFrames_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664103);
			PlaybackQualityStats.NativeMethodInfoPtr_set_PerfectFrames_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664104);
			PlaybackQualityStats.NativeMethodInfoPtr_get_TotalFrames_Private_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664105);
			PlaybackQualityStats.NativeMethodInfoPtr_set_TotalFrames_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664106);
			PlaybackQualityStats.NativeMethodInfoPtr_get_LogIssues_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664107);
			PlaybackQualityStats.NativeMethodInfoPtr_set_LogIssues_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664108);
			PlaybackQualityStats.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664109);
			PlaybackQualityStats.NativeMethodInfoPtr_Start_Internal_Void_BaseMediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664110);
			PlaybackQualityStats.NativeMethodInfoPtr_Update_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664111);
			PlaybackQualityStats.NativeMethodInfoPtr_IsGameViewVSyncEnabled_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664112);
			PlaybackQualityStats.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlaybackQualityStats>.NativeClassPtr, 100664113);
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0000C5A7 File Offset: 0x0000A7A7
		public PlaybackQualityStats(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x00021158 File Offset: 0x0001F358
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x00021180 File Offset: 0x0001F380
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x000211A4 File Offset: 0x0001F3A4
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x000211CC File Offset: 0x0001F3CC
		public unsafe int field_Private_Int32_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x000211F0 File Offset: 0x0001F3F0
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x00021218 File Offset: 0x0001F418
		public unsafe int field_Private_Int32_2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0002123C File Offset: 0x0001F43C
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x00021264 File Offset: 0x0001F464
		public unsafe float field_Private_Single_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Single_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Single_0)) = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00021288 File Offset: 0x0001F488
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x000212B1 File Offset: 0x0001F4B1
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x000212D8 File Offset: 0x0001F4D8
		// (set) Token: 0x0600065A RID: 1626 RVA: 0x00021300 File Offset: 0x0001F500
		public unsafe int field_Private_Int32_3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x00021324 File Offset: 0x0001F524
		// (set) Token: 0x0600065C RID: 1628 RVA: 0x0002134C File Offset: 0x0001F54C
		public unsafe int field_Private_Int32_4
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_4);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x00021370 File Offset: 0x0001F570
		// (set) Token: 0x0600065E RID: 1630 RVA: 0x00021398 File Offset: 0x0001F598
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x000213BC File Offset: 0x0001F5BC
		// (set) Token: 0x06000660 RID: 1632 RVA: 0x000213E4 File Offset: 0x0001F5E4
		public unsafe int _sameFrameCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__sameFrameCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__sameFrameCount)) = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00021408 File Offset: 0x0001F608
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x00021430 File Offset: 0x0001F630
		public unsafe long _lastTimeStamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__lastTimeStamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__lastTimeStamp)) = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x00021454 File Offset: 0x0001F654
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x00021488 File Offset: 0x0001F688
		public unsafe BaseMediaPlayer _player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseMediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlaybackQualityStats.NativeFieldInfoPtr__player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040005E6 RID: 1510
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x040005E7 RID: 1511
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

		// Token: 0x040005E8 RID: 1512
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeFieldInfoPtr__sameFrameCount;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeFieldInfoPtr__lastTimeStamp;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeFieldInfoPtr__player;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeMethodInfoPtr_get_SkippedFrames_Public_get_Int32_0;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeMethodInfoPtr_set_SkippedFrames_Private_set_Void_Int32_0;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeMethodInfoPtr_get_DuplicateFrames_Public_get_Int32_0;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeMethodInfoPtr_set_DuplicateFrames_Private_set_Void_Int32_0;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeMethodInfoPtr_get_UnityDroppedFrames_Public_get_Int32_0;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeMethodInfoPtr_set_UnityDroppedFrames_Private_set_Void_Int32_0;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeMethodInfoPtr_get_PerfectFramesT_Public_get_Single_0;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeMethodInfoPtr_set_PerfectFramesT_Private_set_Void_Single_0;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeMethodInfoPtr_get_VSyncStatus_Public_get_String_0;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_set_VSyncStatus_Private_set_Void_String_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_get_PerfectFrames_Private_get_Int32_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr_set_PerfectFrames_Private_set_Void_Int32_0;

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeMethodInfoPtr_get_TotalFrames_Private_get_Int32_0;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeMethodInfoPtr_set_TotalFrames_Private_set_Void_Int32_0;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeMethodInfoPtr_get_LogIssues_Public_get_Boolean_0;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeMethodInfoPtr_set_LogIssues_Public_set_Void_Boolean_0;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeMethodInfoPtr_Start_Internal_Void_BaseMediaPlayer_0;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeMethodInfoPtr_Update_Internal_Void_0;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeMethodInfoPtr_IsGameViewVSyncEnabled_Private_Static_Boolean_0;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
