using System;
using ForieroEngine.Pooling;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace ForieroEngine.MIDIUnified
{
	// Token: 0x020000B6 RID: 182
	public class MIDIPercussion : MonoBehaviour
	{
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x000434F8 File Offset: 0x000416F8
		public unsafe static MIDIPercussionSettings settings
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952780, XrefRangeEnd = 952790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_get_settings_Public_Static_get_MIDIPercussionSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MIDIPercussionSettings>(intPtr3) : null;
			}
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00043540 File Offset: 0x00041740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952790, XrefRangeEnd = 952806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00043584 File Offset: 0x00041784
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952806, XrefRangeEnd = 952829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x000435C8 File Offset: 0x000417C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952829, XrefRangeEnd = 952831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x0004360C File Offset: 0x0004180C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952831, XrefRangeEnd = 952832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00043650 File Offset: 0x00041850
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 952889, RefRangeEnd = 952890, XrefRangeStart = 952832, XrefRangeEnd = 952889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitAudioSourcePool()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_InitAudioSourcePool_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EDA RID: 3802 RVA: 0x00043694 File Offset: 0x00041894
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 952940, RefRangeEnd = 952941, XrefRangeStart = 952890, XrefRangeEnd = 952940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAudioSourcePool()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_UpdateAudioSourcePool_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EDB RID: 3803 RVA: 0x000436D8 File Offset: 0x000418D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952941, XrefRangeEnd = 952963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Percussion(PercussionEnum percussionEnum, int volume)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref percussionEnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_Percussion_Private_Static_Int32_PercussionEnum_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EDC RID: 3804 RVA: 0x00043740 File Offset: 0x00041940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952963, XrefRangeEnd = 952990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Mute()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_Mute_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x00043774 File Offset: 0x00041974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952990, XrefRangeEnd = 953017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UnMute()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_UnMute_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x000437A8 File Offset: 0x000419A8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 953087, RefRangeEnd = 953093, XrefRangeStart = 953017, XrefRangeEnd = 953087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double SchedulePercussion(PercussionEnum percussionEnum, int volume, double scheduleTime = 0.0, bool absoluteDspTime = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref percussionEnum;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scheduleTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref absoluteDspTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x00043834 File Offset: 0x00041A34
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 953116, RefRangeEnd = 953118, XrefRangeStart = 953093, XrefRangeEnd = 953116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CancelScheduledPercussion()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_CancelScheduledPercussion_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x00043868 File Offset: 0x00041A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PercussionDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr_PercussionDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x000438AC File Offset: 0x00041AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 953118, XrefRangeEnd = 953139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MIDIPercussion()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x000438F8 File Offset: 0x00041AF8
		// Note: this type is marked as 'beforefieldinit'.
		static MIDIPercussion()
		{
			Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified", "MIDIPercussion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr);
			MIDIPercussion.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "instance");
			MIDIPercussion.NativeFieldInfoPtr__audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_audioSource");
			MIDIPercussion.NativeFieldInfoPtr__audioObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_audioObject");
			MIDIPercussion.NativeFieldInfoPtr__scheduledPercussion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_scheduledPercussion");
			MIDIPercussion.NativeFieldInfoPtr__percussionAudioClip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_percussionAudioClip");
			MIDIPercussion.NativeFieldInfoPtr__audioObjectPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_audioObjectPool");
			MIDIPercussion.NativeFieldInfoPtr__scheduledPercussionItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_scheduledPercussionItems");
			MIDIPercussion.NativeFieldInfoPtr__playingPercussionItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_playingPercussionItems");
			MIDIPercussion.NativeFieldInfoPtr__percussionItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "_percussionItems");
			MIDIPercussion.NativeMethodInfoPtr_get_settings_Public_Static_get_MIDIPercussionSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664826);
			MIDIPercussion.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664827);
			MIDIPercussion.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664828);
			MIDIPercussion.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664829);
			MIDIPercussion.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664830);
			MIDIPercussion.NativeMethodInfoPtr_InitAudioSourcePool_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664831);
			MIDIPercussion.NativeMethodInfoPtr_UpdateAudioSourcePool_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664832);
			MIDIPercussion.NativeMethodInfoPtr_Percussion_Private_Static_Int32_PercussionEnum_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664833);
			MIDIPercussion.NativeMethodInfoPtr_Mute_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664834);
			MIDIPercussion.NativeMethodInfoPtr_UnMute_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664835);
			MIDIPercussion.NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664836);
			MIDIPercussion.NativeMethodInfoPtr_CancelScheduledPercussion_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664837);
			MIDIPercussion.NativeMethodInfoPtr_PercussionDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664838);
			MIDIPercussion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, 100664839);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x00002160 File Offset: 0x00000360
		public MIDIPercussion(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00043AF4 File Offset: 0x00041CF4
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x00043B1F File Offset: 0x00041D1F
		public unsafe static MIDIPercussion instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIPercussion>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x00043B34 File Offset: 0x00041D34
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x00043B68 File Offset: 0x00041D68
		public unsafe AudioSource _audioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x00043B90 File Offset: 0x00041D90
		// (set) Token: 0x06000EE9 RID: 3817 RVA: 0x00043BC4 File Offset: 0x00041DC4
		public unsafe MIDIPercussion.AudioObject _audioObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIPercussion.AudioObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00043BEC File Offset: 0x00041DEC
		// (set) Token: 0x06000EEB RID: 3819 RVA: 0x00043C1E File Offset: 0x00041E1E
		public MIDIPercussion.ScheduledPercussion _scheduledPercussion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__scheduledPercussion);
				return new MIDIPercussion.ScheduledPercussion(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__scheduledPercussion), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x00043C54 File Offset: 0x00041E54
		// (set) Token: 0x06000EED RID: 3821 RVA: 0x00043C88 File Offset: 0x00041E88
		public unsafe AudioClip _percussionAudioClip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__percussionAudioClip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__percussionAudioClip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00043CB0 File Offset: 0x00041EB0
		// (set) Token: 0x06000EEF RID: 3823 RVA: 0x00043CE4 File Offset: 0x00041EE4
		public unsafe ObjectPool<MIDIPercussion.AudioObject> _audioObjectPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioObjectPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectPool<MIDIPercussion.AudioObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__audioObjectPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x00043D0C File Offset: 0x00041F0C
		// (set) Token: 0x06000EF1 RID: 3825 RVA: 0x00043D40 File Offset: 0x00041F40
		public unsafe List<MIDIPercussion.ScheduledPercussion> _scheduledPercussionItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__scheduledPercussionItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MIDIPercussion.ScheduledPercussion>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__scheduledPercussionItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00043D68 File Offset: 0x00041F68
		// (set) Token: 0x06000EF3 RID: 3827 RVA: 0x00043D9C File Offset: 0x00041F9C
		public unsafe List<MIDIPercussion.AudioObject> _playingPercussionItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__playingPercussionItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MIDIPercussion.AudioObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__playingPercussionItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x06000EF4 RID: 3828 RVA: 0x00043DC4 File Offset: 0x00041FC4
		// (set) Token: 0x06000EF5 RID: 3829 RVA: 0x00043DF8 File Offset: 0x00041FF8
		public unsafe List<MIDIPercussion.AudioObject> _percussionItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__percussionItems);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MIDIPercussion.AudioObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.NativeFieldInfoPtr__percussionItems), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000BD3 RID: 3027
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x04000BD4 RID: 3028
		private static readonly IntPtr NativeFieldInfoPtr__audioSource;

		// Token: 0x04000BD5 RID: 3029
		private static readonly IntPtr NativeFieldInfoPtr__audioObject;

		// Token: 0x04000BD6 RID: 3030
		private static readonly IntPtr NativeFieldInfoPtr__scheduledPercussion;

		// Token: 0x04000BD7 RID: 3031
		private static readonly IntPtr NativeFieldInfoPtr__percussionAudioClip;

		// Token: 0x04000BD8 RID: 3032
		private static readonly IntPtr NativeFieldInfoPtr__audioObjectPool;

		// Token: 0x04000BD9 RID: 3033
		private static readonly IntPtr NativeFieldInfoPtr__scheduledPercussionItems;

		// Token: 0x04000BDA RID: 3034
		private static readonly IntPtr NativeFieldInfoPtr__playingPercussionItems;

		// Token: 0x04000BDB RID: 3035
		private static readonly IntPtr NativeFieldInfoPtr__percussionItems;

		// Token: 0x04000BDC RID: 3036
		private static readonly IntPtr NativeMethodInfoPtr_get_settings_Public_Static_get_MIDIPercussionSettings_0;

		// Token: 0x04000BDD RID: 3037
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000BDE RID: 3038
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000BDF RID: 3039
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000BE0 RID: 3040
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000BE1 RID: 3041
		private static readonly IntPtr NativeMethodInfoPtr_InitAudioSourcePool_Private_Void_0;

		// Token: 0x04000BE2 RID: 3042
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAudioSourcePool_Private_Void_0;

		// Token: 0x04000BE3 RID: 3043
		private static readonly IntPtr NativeMethodInfoPtr_Percussion_Private_Static_Int32_PercussionEnum_Int32_0;

		// Token: 0x04000BE4 RID: 3044
		private static readonly IntPtr NativeMethodInfoPtr_Mute_Public_Static_Void_0;

		// Token: 0x04000BE5 RID: 3045
		private static readonly IntPtr NativeMethodInfoPtr_UnMute_Public_Static_Void_0;

		// Token: 0x04000BE6 RID: 3046
		private static readonly IntPtr NativeMethodInfoPtr_SchedulePercussion_Public_Static_Double_PercussionEnum_Int32_Double_Boolean_0;

		// Token: 0x04000BE7 RID: 3047
		private static readonly IntPtr NativeMethodInfoPtr_CancelScheduledPercussion_Public_Static_Void_0;

		// Token: 0x04000BE8 RID: 3048
		private static readonly IntPtr NativeMethodInfoPtr_PercussionDestroy_Private_Void_0;

		// Token: 0x04000BE9 RID: 3049
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000B7 RID: 183
		public sealed class ScheduledPercussion : ValueType
		{
			// Token: 0x06000EF6 RID: 3830 RVA: 0x00043E20 File Offset: 0x00042020
			// Note: this type is marked as 'beforefieldinit'.
			static ScheduledPercussion()
			{
				Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "ScheduledPercussion");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr);
				MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_clip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr, "clip");
				MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_volume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr, "volume");
				MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_dspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr, "dspTime");
			}

			// Token: 0x06000EF7 RID: 3831 RVA: 0x00043E87 File Offset: 0x00042087
			public ScheduledPercussion(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000EF8 RID: 3832 RVA: 0x00043E90 File Offset: 0x00042090
			public ScheduledPercussion()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIPercussion.ScheduledPercussion>.NativeClassPtr))
			{
			}

			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x06000EF9 RID: 3833 RVA: 0x00043EA4 File Offset: 0x000420A4
			// (set) Token: 0x06000EFA RID: 3834 RVA: 0x00043ED8 File Offset: 0x000420D8
			public unsafe AudioClip clip
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_clip);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_clip), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06000EFB RID: 3835 RVA: 0x00043F00 File Offset: 0x00042100
			// (set) Token: 0x06000EFC RID: 3836 RVA: 0x00043F28 File Offset: 0x00042128
			public unsafe float volume
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_volume);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_volume)) = value;
				}
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x06000EFD RID: 3837 RVA: 0x00043F4C File Offset: 0x0004214C
			// (set) Token: 0x06000EFE RID: 3838 RVA: 0x00043F74 File Offset: 0x00042174
			public unsafe double dspTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_dspTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.ScheduledPercussion.NativeFieldInfoPtr_dspTime)) = value;
				}
			}

			// Token: 0x04000BEA RID: 3050
			private static readonly IntPtr NativeFieldInfoPtr_clip;

			// Token: 0x04000BEB RID: 3051
			private static readonly IntPtr NativeFieldInfoPtr_volume;

			// Token: 0x04000BEC RID: 3052
			private static readonly IntPtr NativeFieldInfoPtr_dspTime;
		}

		// Token: 0x020000B8 RID: 184
		public class AudioObject : global::Il2CppSystem.Object
		{
			// Token: 0x06000EFF RID: 3839 RVA: 0x00043F98 File Offset: 0x00042198
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 952761, RefRangeEnd = 952762, XrefRangeStart = 952757, XrefRangeEnd = 952761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool IsPlaying()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.AudioObject.NativeMethodInfoPtr_IsPlaying_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000F00 RID: 3840 RVA: 0x00043FE8 File Offset: 0x000421E8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 952769, RefRangeEnd = 952770, XrefRangeStart = 952762, XrefRangeEnd = 952769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Schedule(MIDIPercussion.ScheduledPercussion scheduledPercussion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(scheduledPercussion));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.AudioObject.NativeMethodInfoPtr_Schedule_Public_Void_ScheduledPercussion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F01 RID: 3841 RVA: 0x00044048 File Offset: 0x00042248
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AudioObject()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.AudioObject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F02 RID: 3842 RVA: 0x00044094 File Offset: 0x00042294
			// Note: this type is marked as 'beforefieldinit'.
			static AudioObject()
			{
				Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "AudioObject");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr);
				MIDIPercussion.AudioObject.NativeFieldInfoPtr_audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr, "audioSource");
				MIDIPercussion.AudioObject.NativeFieldInfoPtr_dspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr, "dspTime");
				MIDIPercussion.AudioObject.NativeMethodInfoPtr_IsPlaying_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr, 100664840);
				MIDIPercussion.AudioObject.NativeMethodInfoPtr_Schedule_Public_Void_ScheduledPercussion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr, 100664841);
				MIDIPercussion.AudioObject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.AudioObject>.NativeClassPtr, 100664842);
			}

			// Token: 0x06000F03 RID: 3843 RVA: 0x000024BB File Offset: 0x000006BB
			public AudioObject(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x06000F04 RID: 3844 RVA: 0x00044124 File Offset: 0x00042324
			// (set) Token: 0x06000F05 RID: 3845 RVA: 0x00044158 File Offset: 0x00042358
			public unsafe AudioSource audioSource
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.AudioObject.NativeFieldInfoPtr_audioSource);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioSource>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.AudioObject.NativeFieldInfoPtr_audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00044180 File Offset: 0x00042380
			// (set) Token: 0x06000F07 RID: 3847 RVA: 0x000441A8 File Offset: 0x000423A8
			public unsafe double dspTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.AudioObject.NativeFieldInfoPtr_dspTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MIDIPercussion.AudioObject.NativeFieldInfoPtr_dspTime)) = value;
				}
			}

			// Token: 0x04000BED RID: 3053
			private static readonly IntPtr NativeFieldInfoPtr_audioSource;

			// Token: 0x04000BEE RID: 3054
			private static readonly IntPtr NativeFieldInfoPtr_dspTime;

			// Token: 0x04000BEF RID: 3055
			private static readonly IntPtr NativeMethodInfoPtr_IsPlaying_Public_Boolean_0;

			// Token: 0x04000BF0 RID: 3056
			private static readonly IntPtr NativeMethodInfoPtr_Schedule_Public_Void_ScheduledPercussion_0;

			// Token: 0x04000BF1 RID: 3057
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000B9 RID: 185
		[ObfuscatedName("ForieroEngine.MIDIUnified.MIDIPercussion/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000F08 RID: 3848 RVA: 0x000441CC File Offset: 0x000423CC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000F09 RID: 3849 RVA: 0x00044218 File Offset: 0x00042418
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952770, XrefRangeEnd = 952774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MIDIPercussion.AudioObject _InitAudioSourcePool_b__16_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__InitAudioSourcePool_b__16_0_Internal_AudioObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MIDIPercussion.AudioObject>(intPtr3) : null;
			}

			// Token: 0x06000F0A RID: 3850 RVA: 0x00044270 File Offset: 0x00042470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952774, XrefRangeEnd = 952775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _UpdateAudioSourcePool_b__17_0(MIDIPercussion.AudioObject a, MIDIPercussion.AudioObject b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__UpdateAudioSourcePool_b__17_0_Internal_Int32_AudioObject_AudioObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000F0B RID: 3851 RVA: 0x000442F0 File Offset: 0x000424F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952775, XrefRangeEnd = 952777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Mute_b__19_0(MIDIPercussion.AudioObject p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__Mute_b__19_0_Internal_Void_AudioObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F0C RID: 3852 RVA: 0x0004434C File Offset: 0x0004254C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952777, XrefRangeEnd = 952779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _UnMute_b__20_0(MIDIPercussion.AudioObject p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__UnMute_b__20_0_Internal_Void_AudioObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000F0D RID: 3853 RVA: 0x000443A8 File Offset: 0x000425A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 952779, XrefRangeEnd = 952780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _SchedulePercussion_b__21_0(MIDIPercussion.ScheduledPercussion a, MIDIPercussion.ScheduledPercussion b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__SchedulePercussion_b__21_0_Internal_Int32_ScheduledPercussion_ScheduledPercussion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000F0E RID: 3854 RVA: 0x00044434 File Offset: 0x00042634
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique()
			{
				Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MIDIPercussion>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9__16_0");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9__17_0");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9__19_0");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9__20_0");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, "<>9__21_0");
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664844);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__InitAudioSourcePool_b__16_0_Internal_AudioObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664845);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__UpdateAudioSourcePool_b__17_0_Internal_Int32_AudioObject_AudioObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664846);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__Mute_b__19_0_Internal_Void_AudioObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664847);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__UnMute_b__20_0_Internal_Void_AudioObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664848);
				MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeMethodInfoPtr__SchedulePercussion_b__21_0_Internal_Int32_ScheduledPercussion_ScheduledPercussion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>.NativeClassPtr, 100664849);
			}

			// Token: 0x06000F0F RID: 3855 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00044550 File Offset: 0x00042750
			// (set) Token: 0x06000F11 RID: 3857 RVA: 0x0004457B File Offset: 0x0004277B
			public unsafe static MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A5 RID: 1189
			// (get) Token: 0x06000F12 RID: 3858 RVA: 0x00044590 File Offset: 0x00042790
			// (set) Token: 0x06000F13 RID: 3859 RVA: 0x000445BB File Offset: 0x000427BB
			public unsafe static Func<MIDIPercussion.AudioObject> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MIDIPercussion.AudioObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A6 RID: 1190
			// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000445D0 File Offset: 0x000427D0
			// (set) Token: 0x06000F15 RID: 3861 RVA: 0x000445FB File Offset: 0x000427FB
			public unsafe static Comparison<MIDIPercussion.AudioObject> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<MIDIPercussion.AudioObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A7 RID: 1191
			// (get) Token: 0x06000F16 RID: 3862 RVA: 0x00044610 File Offset: 0x00042810
			// (set) Token: 0x06000F17 RID: 3863 RVA: 0x0004463B File Offset: 0x0004283B
			public unsafe static Action<MIDIPercussion.AudioObject> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MIDIPercussion.AudioObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A8 RID: 1192
			// (get) Token: 0x06000F18 RID: 3864 RVA: 0x00044650 File Offset: 0x00042850
			// (set) Token: 0x06000F19 RID: 3865 RVA: 0x0004467B File Offset: 0x0004287B
			public unsafe static Action<MIDIPercussion.AudioObject> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MIDIPercussion.AudioObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004A9 RID: 1193
			// (get) Token: 0x06000F1A RID: 3866 RVA: 0x00044690 File Offset: 0x00042890
			// (set) Token: 0x06000F1B RID: 3867 RVA: 0x000446BB File Offset: 0x000428BB
			public unsafe static Comparison<MIDIPercussion.ScheduledPercussion> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<MIDIPercussion.ScheduledPercussion>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MIDIPercussion.ObjectCompilerGeneratedNPrivateSealedObFu1AuCoAc1AuScAcUnique.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000BF2 RID: 3058
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000BF3 RID: 3059
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x04000BF4 RID: 3060
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x04000BF5 RID: 3061
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x04000BF6 RID: 3062
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x04000BF7 RID: 3063
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x04000BF8 RID: 3064
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000BF9 RID: 3065
			private static readonly IntPtr NativeMethodInfoPtr__InitAudioSourcePool_b__16_0_Internal_AudioObject_0;

			// Token: 0x04000BFA RID: 3066
			private static readonly IntPtr NativeMethodInfoPtr__UpdateAudioSourcePool_b__17_0_Internal_Int32_AudioObject_AudioObject_0;

			// Token: 0x04000BFB RID: 3067
			private static readonly IntPtr NativeMethodInfoPtr__Mute_b__19_0_Internal_Void_AudioObject_0;

			// Token: 0x04000BFC RID: 3068
			private static readonly IntPtr NativeMethodInfoPtr__UnMute_b__20_0_Internal_Void_AudioObject_0;

			// Token: 0x04000BFD RID: 3069
			private static readonly IntPtr NativeMethodInfoPtr__SchedulePercussion_b__21_0_Internal_Int32_ScheduledPercussion_ScheduledPercussion_0;
		}
	}
}
