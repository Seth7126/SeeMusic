using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace RenderHeads.Media.AVProMovieCapture
{
	// Token: 0x0200001E RID: 30
	public class TimelineController : MonoBehaviour
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000DDE0 File Offset: 0x0000BFE0
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000DE30 File Offset: 0x0000C030
		public unsafe TimelineController.ScanFrequencyMode ScanFrequency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051171, XrefRangeEnd = 1051172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000DE84 File Offset: 0x0000C084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051172, XrefRangeEnd = 1051173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000DEC8 File Offset: 0x0000C0C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000DF0C File Offset: 0x0000C10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051173, XrefRangeEnd = 1051174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFrame()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_UpdateFrame_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000DF50 File Offset: 0x0000C150
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1051199, RefRangeEnd = 1051200, XrefRangeStart = 1051174, XrefRangeEnd = 1051199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_StartCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000DF94 File Offset: 0x0000C194
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1051222, RefRangeEnd = 1051224, XrefRangeStart = 1051200, XrefRangeEnd = 1051222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopCapture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_StopCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000DFD8 File Offset: 0x0000C1D8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1051265, RefRangeEnd = 1051269, XrefRangeStart = 1051224, XrefRangeEnd = 1051265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanForPlayableDirectors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_ScanForPlayableDirectors_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000E01C File Offset: 0x0000C21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051269, XrefRangeEnd = 1051281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000E060 File Offset: 0x0000C260
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1051298, RefRangeEnd = 1051301, XrefRangeStart = 1051281, XrefRangeEnd = 1051298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetSceneLoading()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000E0A4 File Offset: 0x0000C2A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051301, XrefRangeEnd = 1051302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000E10C File Offset: 0x0000C30C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051302, XrefRangeEnd = 1051311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimelineController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000E158 File Offset: 0x0000C358
		// Note: this type is marked as 'beforefieldinit'.
		static TimelineController()
		{
			Il2CppClassPointerStore<TimelineController>.NativeClassPtr = IL2CPP.GetIl2CppClass("RenderHeads.AVProMovieCapture.Runtime.dll", "RenderHeads.Media.AVProMovieCapture", "TimelineController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineController>.NativeClassPtr);
			TimelineController.NativeFieldInfoPtr__scanFrequency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, "_scanFrequency");
			TimelineController.NativeFieldInfoPtr__timelines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, "_timelines");
			TimelineController.NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663577);
			TimelineController.NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663578);
			TimelineController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663579);
			TimelineController.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663580);
			TimelineController.NativeMethodInfoPtr_UpdateFrame_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663581);
			TimelineController.NativeMethodInfoPtr_StartCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663582);
			TimelineController.NativeMethodInfoPtr_StopCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663583);
			TimelineController.NativeMethodInfoPtr_ScanForPlayableDirectors_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663584);
			TimelineController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663585);
			TimelineController.NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663586);
			TimelineController.NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663587);
			TimelineController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, 100663588);
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00002638 File Offset: 0x00000838
		public TimelineController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000E2A0 File Offset: 0x0000C4A0
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
		public unsafe TimelineController.ScanFrequencyMode _scanFrequency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.NativeFieldInfoPtr__scanFrequency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.NativeFieldInfoPtr__scanFrequency)) = value;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000E320 File Offset: 0x0000C520
		public unsafe List<TimelineController.TimelineInstance> _timelines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.NativeFieldInfoPtr__timelines);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<TimelineController.TimelineInstance>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.NativeFieldInfoPtr__timelines), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001E0 RID: 480
		private static readonly IntPtr NativeFieldInfoPtr__scanFrequency;

		// Token: 0x040001E1 RID: 481
		private static readonly IntPtr NativeFieldInfoPtr__timelines;

		// Token: 0x040001E2 RID: 482
		private static readonly IntPtr NativeMethodInfoPtr_get_ScanFrequency_Public_get_ScanFrequencyMode_0;

		// Token: 0x040001E3 RID: 483
		private static readonly IntPtr NativeMethodInfoPtr_set_ScanFrequency_Public_set_Void_ScanFrequencyMode_0;

		// Token: 0x040001E4 RID: 484
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040001E5 RID: 485
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x040001E6 RID: 486
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFrame_Internal_Void_0;

		// Token: 0x040001E7 RID: 487
		private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Internal_Void_0;

		// Token: 0x040001E8 RID: 488
		private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Internal_Void_0;

		// Token: 0x040001E9 RID: 489
		private static readonly IntPtr NativeMethodInfoPtr_ScanForPlayableDirectors_Public_Void_0;

		// Token: 0x040001EA RID: 490
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x040001EB RID: 491
		private static readonly IntPtr NativeMethodInfoPtr_ResetSceneLoading_Private_Void_0;

		// Token: 0x040001EC RID: 492
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneLoaded_Private_Void_Scene_LoadSceneMode_0;

		// Token: 0x040001ED RID: 493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200001F RID: 31
		public enum ScanFrequencyMode
		{
			// Token: 0x040001EF RID: 495
			SceneLoad,
			// Token: 0x040001F0 RID: 496
			Frame
		}

		// Token: 0x02000020 RID: 32
		public class TimelineInstance : global::Il2CppSystem.Object
		{
			// Token: 0x060002C0 RID: 704 RVA: 0x0000E348 File Offset: 0x0000C548
			[CallerCount(194)]
			[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimelineInstance(PlayableDirector director)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.TimelineInstance.NativeMethodInfoPtr__ctor_Internal_Void_PlayableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060002C1 RID: 705 RVA: 0x0000E3AC File Offset: 0x0000C5AC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1051152, RefRangeEnd = 1051153, XrefRangeStart = 1051148, XrefRangeEnd = 1051152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Is(PlayableDirector director)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.TimelineInstance.NativeMethodInfoPtr_Is_Internal_Boolean_PlayableDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060002C2 RID: 706 RVA: 0x0000E414 File Offset: 0x0000C614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051153, XrefRangeEnd = 1051163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StartCapture()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.TimelineInstance.NativeMethodInfoPtr_StartCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002C3 RID: 707 RVA: 0x0000E458 File Offset: 0x0000C658
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1051163, XrefRangeEnd = 1051171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StopCapture()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimelineController.TimelineInstance.NativeMethodInfoPtr_StopCapture_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002C4 RID: 708 RVA: 0x0000E49C File Offset: 0x0000C69C
			// Note: this type is marked as 'beforefieldinit'.
			static TimelineInstance()
			{
				Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimelineController>.NativeClassPtr, "TimelineInstance");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr);
				TimelineController.TimelineInstance.NativeFieldInfoPtr__director = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, "_director");
				TimelineController.TimelineInstance.NativeFieldInfoPtr__originalTimeUpdateMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, "_originalTimeUpdateMode");
				TimelineController.TimelineInstance.NativeFieldInfoPtr__isControlling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, "_isControlling");
				TimelineController.TimelineInstance.NativeFieldInfoPtr__isCapturing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, "_isCapturing");
				TimelineController.TimelineInstance.NativeMethodInfoPtr__ctor_Internal_Void_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, 100663589);
				TimelineController.TimelineInstance.NativeMethodInfoPtr_Is_Internal_Boolean_PlayableDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, 100663590);
				TimelineController.TimelineInstance.NativeMethodInfoPtr_StartCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, 100663591);
				TimelineController.TimelineInstance.NativeMethodInfoPtr_StopCapture_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimelineController.TimelineInstance>.NativeClassPtr, 100663592);
			}

			// Token: 0x060002C5 RID: 709 RVA: 0x0000714F File Offset: 0x0000534F
			public TimelineInstance(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000E568 File Offset: 0x0000C768
			// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000E59C File Offset: 0x0000C79C
			public unsafe PlayableDirector _director
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__director);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayableDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__director), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
			// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000E5EC File Offset: 0x0000C7EC
			public unsafe DirectorUpdateMode _originalTimeUpdateMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__originalTimeUpdateMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__originalTimeUpdateMode)) = value;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x060002CA RID: 714 RVA: 0x0000E610 File Offset: 0x0000C810
			// (set) Token: 0x060002CB RID: 715 RVA: 0x0000E638 File Offset: 0x0000C838
			public unsafe bool _isControlling
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__isControlling);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__isControlling)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x060002CC RID: 716 RVA: 0x0000E65C File Offset: 0x0000C85C
			// (set) Token: 0x060002CD RID: 717 RVA: 0x0000E684 File Offset: 0x0000C884
			public unsafe bool _isCapturing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__isCapturing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimelineController.TimelineInstance.NativeFieldInfoPtr__isCapturing)) = value;
				}
			}

			// Token: 0x040001F1 RID: 497
			private static readonly IntPtr NativeFieldInfoPtr__director;

			// Token: 0x040001F2 RID: 498
			private static readonly IntPtr NativeFieldInfoPtr__originalTimeUpdateMode;

			// Token: 0x040001F3 RID: 499
			private static readonly IntPtr NativeFieldInfoPtr__isControlling;

			// Token: 0x040001F4 RID: 500
			private static readonly IntPtr NativeFieldInfoPtr__isCapturing;

			// Token: 0x040001F5 RID: 501
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_PlayableDirector_0;

			// Token: 0x040001F6 RID: 502
			private static readonly IntPtr NativeMethodInfoPtr_Is_Internal_Boolean_PlayableDirector_0;

			// Token: 0x040001F7 RID: 503
			private static readonly IntPtr NativeMethodInfoPtr_StartCapture_Internal_Void_0;

			// Token: 0x040001F8 RID: 504
			private static readonly IntPtr NativeMethodInfoPtr_StopCapture_Internal_Void_0;
		}
	}
}
