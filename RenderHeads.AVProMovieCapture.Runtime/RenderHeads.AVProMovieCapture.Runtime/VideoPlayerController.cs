using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x02000022 RID: 34
	public class VideoPlayerController : MonoBehaviour
	{
		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000EC24 File Offset: 0x0000CE24
		// (set) Token: 0x060002DE RID: 734 RVA: 0x0000EC74 File Offset: 0x0000CE74
		public unsafe VideoPlayerController.ScanFrequencyMode ScanFrequency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051504, XrefRangeEnd = 1051505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x0000ECC8 File Offset: 0x0000CEC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051505, XrefRangeEnd = 1051506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000ED0C File Offset: 0x0000CF0C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000ED50 File Offset: 0x0000CF50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000ED94 File Offset: 0x0000CF94
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000EDD8 File Offset: 0x0000CFD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051524, RefRangeEnd = 1051525, XrefRangeStart = 1051506, XrefRangeEnd = 1051524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_UpdateFrame_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000EE1C File Offset: 0x0000D01C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051542, RefRangeEnd = 1051543, XrefRangeStart = 1051525, XrefRangeEnd = 1051542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanContinue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_CanContinue_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000EE6C File Offset: 0x0000D06C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051543, XrefRangeEnd = 1051548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator WaitforSeekCompletes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_WaitforSeekCompletes_Internal_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000EEC4 File Offset: 0x0000D0C4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WaitforSeekCompletes2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_WaitforSeekCompletes2_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000EF08 File Offset: 0x0000D108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051574, RefRangeEnd = 1051575, XrefRangeStart = 1051548, XrefRangeEnd = 1051574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_StartCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x0000EF4C File Offset: 0x0000D14C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1051595, RefRangeEnd = 1051597, XrefRangeStart = 1051575, XrefRangeEnd = 1051595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_StopCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000EF90 File Offset: 0x0000D190
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051649, RefRangeEnd = 1051652, XrefRangeStart = 1051597, XrefRangeEnd = 1051649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanForVideoPlayers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_ScanForVideoPlayers_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000EFD4 File Offset: 0x0000D1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051652, XrefRangeEnd = 1051664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EB RID: 747 RVA: 0x0000F018 File Offset: 0x0000D218
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051681, RefRangeEnd = 1051684, XrefRangeStart = 1051664, XrefRangeEnd = 1051681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetSceneLoading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0000F05C File Offset: 0x0000D25C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051684, XrefRangeEnd = 1051685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scene;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000F0C4 File Offset: 0x0000D2C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051685, XrefRangeEnd = 1051694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoPlayerController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000F110 File Offset: 0x0000D310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051694, XrefRangeEnd = 1051711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _WaitforSeekCompletes_b__13_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.NativeMethodInfoPtr__WaitforSeekCompletes_b__13_0_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0000F160 File Offset: 0x0000D360
		// Note: this type is marked as 'beforefieldinit'.
		static VideoPlayerController()
		{
			Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "VideoPlayerController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr);
			VideoPlayerController.NativeFieldInfoPtr__scanFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, "_scanFrequency");
			VideoPlayerController.NativeFieldInfoPtr__instances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, "_instances");
			VideoPlayerController.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663606);
			VideoPlayerController.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663607);
			VideoPlayerController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663608);
			VideoPlayerController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663609);
			VideoPlayerController.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663610);
			VideoPlayerController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663611);
			VideoPlayerController.NativeMethodInfoPtr_UpdateFrame_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663612);
			VideoPlayerController.NativeMethodInfoPtr_CanContinue_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663613);
			VideoPlayerController.NativeMethodInfoPtr_WaitforSeekCompletes_Internal_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663614);
			VideoPlayerController.NativeMethodInfoPtr_WaitforSeekCompletes2_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663615);
			VideoPlayerController.NativeMethodInfoPtr_StartCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663616);
			VideoPlayerController.NativeMethodInfoPtr_StopCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663617);
			VideoPlayerController.NativeMethodInfoPtr_ScanForVideoPlayers_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663618);
			VideoPlayerController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663619);
			VideoPlayerController.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663620);
			VideoPlayerController.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663621);
			VideoPlayerController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663622);
			VideoPlayerController.NativeMethodInfoPtr__WaitforSeekCompletes_b__13_0_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, 100663623);
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x00002638 File Offset: 0x00000838
		public VideoPlayerController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000F320 File Offset: 0x0000D520
		// (set) Token: 0x060002F2 RID: 754 RVA: 0x0000F348 File Offset: 0x0000D548
		public unsafe VideoPlayerController.ScanFrequencyMode _scanFrequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.NativeFieldInfoPtr__scanFrequency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.NativeFieldInfoPtr__scanFrequency)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x0000F36C File Offset: 0x0000D56C
		// (set) Token: 0x060002F4 RID: 756 RVA: 0x0000F3A0 File Offset: 0x0000D5A0
		public unsafe List<VideoPlayerController.VideoPlayerInstance> _instances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.NativeFieldInfoPtr__instances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VideoPlayerController.VideoPlayerInstance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.NativeFieldInfoPtr__instances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeFieldInfoPtr__scanFrequency;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeFieldInfoPtr__instances;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400020B RID: 523
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400020C RID: 524
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x0400020D RID: 525
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400020E RID: 526
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Internal_Void_0;

		// Token: 0x0400020F RID: 527
		private static readonly IntPtr NativeMethodInfoPtr_CanContinue_Public_Boolean_0;

		// Token: 0x04000210 RID: 528
		private static readonly IntPtr NativeMethodInfoPtr_WaitforSeekCompletes_Internal_IEnumerator_0;

		// Token: 0x04000211 RID: 529
		private static readonly IntPtr NativeMethodInfoPtr_WaitforSeekCompletes2_Internal_Void_0;

		// Token: 0x04000212 RID: 530
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Internal_Void_0;

		// Token: 0x04000213 RID: 531
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Internal_Void_0;

		// Token: 0x04000214 RID: 532
		private static readonly IntPtr NativeMethodInfoPtr_ScanForVideoPlayers_Public_Void_0;

		// Token: 0x04000215 RID: 533
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000216 RID: 534
		private static readonly IntPtr NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0;

		// Token: 0x04000217 RID: 535
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0;

		// Token: 0x04000218 RID: 536
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000219 RID: 537
		private static readonly IntPtr NativeMethodInfoPtr__WaitforSeekCompletes_b__13_0_Private_Boolean_0;

		// Token: 0x02000023 RID: 35
		public enum ScanFrequencyMode
		{
			// Token: 0x0400021B RID: 539
			SceneLoad,
			// Token: 0x0400021C RID: 540
			Frame
		}

		// Token: 0x02000024 RID: 36
		public class VideoPlayerInstance : global::Il2CppSystem.Object
		{
			// Token: 0x060002F5 RID: 757 RVA: 0x0000F3C8 File Offset: 0x0000D5C8
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VideoPlayerInstance(VideoPlayer videoPlayer)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(videoPlayer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr__ctor_Internal_Void_VideoPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002F6 RID: 758 RVA: 0x0000F42C File Offset: 0x0000D62C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1051335, RefRangeEnd = 1051336, XrefRangeStart = 1051331, XrefRangeEnd = 1051335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Is(VideoPlayer videoPlayer)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(videoPlayer);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_Is_Internal_Boolean_VideoPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002F7 RID: 759 RVA: 0x0000F494 File Offset: 0x0000D694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051336, XrefRangeEnd = 1051341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StartCapture()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_StartCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002F8 RID: 760 RVA: 0x0000F4D8 File Offset: 0x0000D6D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051341, XrefRangeEnd = 1051342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsSeekPending()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_IsSeekPending_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060002F9 RID: 761 RVA: 0x0000F528 File Offset: 0x0000D728
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1051397, RefRangeEnd = 1051400, XrefRangeStart = 1051342, XrefRangeEnd = 1051397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void TryTakeControl()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_TryTakeControl_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FA RID: 762 RVA: 0x0000F56C File Offset: 0x0000D76C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051400, XrefRangeEnd = 1051409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void VideoFrameReady(VideoPlayer source, long frameIdx)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIdx;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_VideoFrameReady_Private_Void_VideoPlayer_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FB RID: 763 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051409, XrefRangeEnd = 1051423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void VideoSeekCompleted(VideoPlayer source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_VideoSeekCompleted_Private_Void_VideoPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002FC RID: 764 RVA: 0x0000F634 File Offset: 0x0000D834
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1051431, RefRangeEnd = 1051434, XrefRangeStart = 1051423, XrefRangeEnd = 1051431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ReleaseControl()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_ReleaseControl_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FD RID: 765 RVA: 0x0000F678 File Offset: 0x0000D878
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1051487, RefRangeEnd = 1051488, XrefRangeStart = 1051434, XrefRangeEnd = 1051487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Update(float deltaTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref deltaTime;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_Update_Internal_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002FE RID: 766 RVA: 0x0000F6DC File Offset: 0x0000D8DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051488, XrefRangeEnd = 1051494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StopCapture()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_StopCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002FF RID: 767 RVA: 0x0000F720 File Offset: 0x0000D920
			// Note: this type is marked as 'beforefieldinit'.
			static VideoPlayerInstance()
			{
				Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, "VideoPlayerInstance");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr);
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_videoPlayer");
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isCapturing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_isCapturing");
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isControlling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_isControlling");
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isSeekPending = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_isSeekPending");
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_videoTime");
				VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__postSeekTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, "_postSeekTimer");
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr__ctor_Internal_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663624);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_Is_Internal_Boolean_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663625);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_StartCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663626);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_IsSeekPending_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663627);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_TryTakeControl_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663628);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_VideoFrameReady_Private_Void_VideoPlayer_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663629);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_VideoSeekCompleted_Private_Void_VideoPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663630);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_ReleaseControl_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663631);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_Update_Internal_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663632);
				VideoPlayerController.VideoPlayerInstance.NativeMethodInfoPtr_StopCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController.VideoPlayerInstance>.NativeClassPtr, 100663633);
			}

			// Token: 0x06000300 RID: 768 RVA: 0x0000714F File Offset: 0x0000534F
			public VideoPlayerInstance(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000301 RID: 769 RVA: 0x0000F88C File Offset: 0x0000DA8C
			// (set) Token: 0x06000302 RID: 770 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
			public unsafe VideoPlayer _videoPlayer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoPlayer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F8 RID: 248
			// (get) Token: 0x06000303 RID: 771 RVA: 0x0000F8E8 File Offset: 0x0000DAE8
			// (set) Token: 0x06000304 RID: 772 RVA: 0x0000F910 File Offset: 0x0000DB10
			public unsafe bool _isCapturing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isCapturing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isCapturing)) = value;
				}
			}

			// Token: 0x170000F9 RID: 249
			// (get) Token: 0x06000305 RID: 773 RVA: 0x0000F934 File Offset: 0x0000DB34
			// (set) Token: 0x06000306 RID: 774 RVA: 0x0000F95C File Offset: 0x0000DB5C
			public unsafe bool _isControlling
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isControlling);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isControlling)) = value;
				}
			}

			// Token: 0x170000FA RID: 250
			// (get) Token: 0x06000307 RID: 775 RVA: 0x0000F980 File Offset: 0x0000DB80
			// (set) Token: 0x06000308 RID: 776 RVA: 0x0000F9A8 File Offset: 0x0000DBA8
			public unsafe bool _isSeekPending
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isSeekPending);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__isSeekPending)) = value;
				}
			}

			// Token: 0x170000FB RID: 251
			// (get) Token: 0x06000309 RID: 777 RVA: 0x0000F9CC File Offset: 0x0000DBCC
			// (set) Token: 0x0600030A RID: 778 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
			public unsafe double _videoTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__videoTime)) = value;
				}
			}

			// Token: 0x170000FC RID: 252
			// (get) Token: 0x0600030B RID: 779 RVA: 0x0000FA18 File Offset: 0x0000DC18
			// (set) Token: 0x0600030C RID: 780 RVA: 0x0000FA40 File Offset: 0x0000DC40
			public unsafe float _postSeekTimer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__postSeekTimer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController.VideoPlayerInstance.NativeFieldInfoPtr__postSeekTimer)) = value;
				}
			}

			// Token: 0x0400021D RID: 541
			private static readonly IntPtr NativeFieldInfoPtr__videoPlayer;

			// Token: 0x0400021E RID: 542
			private static readonly IntPtr NativeFieldInfoPtr__isCapturing;

			// Token: 0x0400021F RID: 543
			private static readonly IntPtr NativeFieldInfoPtr__isControlling;

			// Token: 0x04000220 RID: 544
			private static readonly IntPtr NativeFieldInfoPtr__isSeekPending;

			// Token: 0x04000221 RID: 545
			private static readonly IntPtr NativeFieldInfoPtr__videoTime;

			// Token: 0x04000222 RID: 546
			private static readonly IntPtr NativeFieldInfoPtr__postSeekTimer;

			// Token: 0x04000223 RID: 547
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_VideoPlayer_0;

			// Token: 0x04000224 RID: 548
			private static readonly IntPtr NativeMethodInfoPtr_Is_Internal_Boolean_VideoPlayer_0;

			// Token: 0x04000225 RID: 549
			private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Internal_Void_0;

			// Token: 0x04000226 RID: 550
			private static readonly IntPtr NativeMethodInfoPtr_IsSeekPending_Internal_Boolean_0;

			// Token: 0x04000227 RID: 551
			private static readonly IntPtr NativeMethodInfoPtr_TryTakeControl_Internal_Void_0;

			// Token: 0x04000228 RID: 552
			private static readonly IntPtr NativeMethodInfoPtr_VideoFrameReady_Private_Void_VideoPlayer_Int64_0;

			// Token: 0x04000229 RID: 553
			private static readonly IntPtr NativeMethodInfoPtr_VideoSeekCompleted_Private_Void_VideoPlayer_0;

			// Token: 0x0400022A RID: 554
			private static readonly IntPtr NativeMethodInfoPtr_ReleaseControl_Internal_Void_0;

			// Token: 0x0400022B RID: 555
			private static readonly IntPtr NativeMethodInfoPtr_Update_Internal_Boolean_Single_0;

			// Token: 0x0400022C RID: 556
			private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Internal_Void_0;
		}

		// Token: 0x02000025 RID: 37
		[ObfuscatedName("RenderHeads.Media.AVProMovieCapture.VideoPlayerController/<WaitforSeekCompletes>d__13")]
		public sealed class _WaitforSeekCompletes_d__13 : global::Il2CppSystem.Object
		{
			// Token: 0x0600030D RID: 781 RVA: 0x0000FA64 File Offset: 0x0000DC64
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _WaitforSeekCompletes_d__13(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600030E RID: 782 RVA: 0x0000FAC4 File Offset: 0x0000DCC4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600030F RID: 783 RVA: 0x0000FB08 File Offset: 0x0000DD08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051494, XrefRangeEnd = 1051498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000100 RID: 256
			// (get) Token: 0x06000310 RID: 784 RVA: 0x0000FB58 File Offset: 0x0000DD58
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000311 RID: 785 RVA: 0x0000FBB0 File Offset: 0x0000DDB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051498, XrefRangeEnd = 1051504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000101 RID: 257
			// (get) Token: 0x06000312 RID: 786 RVA: 0x0000FBF4 File Offset: 0x0000DDF4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000313 RID: 787 RVA: 0x0000FC4C File Offset: 0x0000DE4C
			// Note: this type is marked as 'beforefieldinit'.
			static _WaitforSeekCompletes_d__13()
			{
				Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoPlayerController>.NativeClassPtr, "<WaitforSeekCompletes>d__13");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, "<>1__state");
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, "<>2__current");
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Public_VideoPlayerController_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, "<>4__this");
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663634);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663635);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663636);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663637);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663638);
				VideoPlayerController._WaitforSeekCompletes_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoPlayerController._WaitforSeekCompletes_d__13>.NativeClassPtr, 100663639);
			}

			// Token: 0x06000314 RID: 788 RVA: 0x0000714F File Offset: 0x0000534F
			public _WaitforSeekCompletes_d__13(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000FD RID: 253
			// (get) Token: 0x06000315 RID: 789 RVA: 0x0000FD2C File Offset: 0x0000DF2C
			// (set) Token: 0x06000316 RID: 790 RVA: 0x0000FD54 File Offset: 0x0000DF54
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000FE RID: 254
			// (get) Token: 0x06000317 RID: 791 RVA: 0x0000FD78 File Offset: 0x0000DF78
			// (set) Token: 0x06000318 RID: 792 RVA: 0x0000FDAC File Offset: 0x0000DFAC
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000FF RID: 255
			// (get) Token: 0x06000319 RID: 793 RVA: 0x0000FDD4 File Offset: 0x0000DFD4
			// (set) Token: 0x0600031A RID: 794 RVA: 0x0000FE08 File Offset: 0x0000E008
			public unsafe VideoPlayerController field_Public_VideoPlayerController_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Public_VideoPlayerController_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoPlayerController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoPlayerController._WaitforSeekCompletes_d__13.NativeFieldInfoPtr_field_Public_VideoPlayerController_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400022D RID: 557
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400022E RID: 558
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400022F RID: 559
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoPlayerController_0;

			// Token: 0x04000230 RID: 560
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000231 RID: 561
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000232 RID: 562
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000233 RID: 563
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000234 RID: 564
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000235 RID: 565
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
