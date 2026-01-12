using System;
using ForieroEngine.MIDIUnified.Interfaces;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

// Token: 0x02000002 RID: 2
public class AudioSourceFMOD : MonoBehaviour
{
	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
	public unsafe virtual bool IsPlaying
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_IsPlaying_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000002 RID: 2 RVA: 0x000020A0 File Offset: 0x000002A0
	// (set) Token: 0x06000003 RID: 3 RVA: 0x000020F0 File Offset: 0x000002F0
	public unsafe virtual AudioSourceState State
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_AudioSourceState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_State_Public_set_Void_AudioSourceState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000004 RID: 4 RVA: 0x00002144 File Offset: 0x00000344
	// (set) Token: 0x06000005 RID: 5 RVA: 0x00002194 File Offset: 0x00000394
	public unsafe virtual bool PlayOnAwake
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_PlayOnAwake_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_PlayOnAwake_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000006 RID: 6 RVA: 0x000021E8 File Offset: 0x000003E8
	// (set) Token: 0x06000007 RID: 7 RVA: 0x00002238 File Offset: 0x00000438
	public unsafe virtual float Time
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Time_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 652552, RefRangeEnd = 652555, XrefRangeStart = 652552, XrefRangeEnd = 652555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Time_Public_Virtual_Final_New_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x06000008 RID: 8 RVA: 0x0000228C File Offset: 0x0000048C
	// (set) Token: 0x06000009 RID: 9 RVA: 0x000022DC File Offset: 0x000004DC
	public unsafe virtual float Speed
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Speed_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 634537, RefRangeEnd = 634540, XrefRangeStart = 634537, XrefRangeEnd = 634540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Speed_Public_Virtual_Final_New_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600000A RID: 10 RVA: 0x00002330 File Offset: 0x00000530
	// (set) Token: 0x0600000B RID: 11 RVA: 0x00002380 File Offset: 0x00000580
	public unsafe virtual int Semitone
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54349, RefRangeEnd = 54350, XrefRangeStart = 54349, XrefRangeEnd = 54350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Semitone_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Semitone_Public_Virtual_Final_New_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x0600000C RID: 12 RVA: 0x000023D4 File Offset: 0x000005D4
	// (set) Token: 0x0600000D RID: 13 RVA: 0x00002424 File Offset: 0x00000624
	public unsafe virtual float Volume
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Volume_Public_Virtual_Final_New_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 485537, RefRangeEnd = 485542, XrefRangeStart = 485537, XrefRangeEnd = 485542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Volume_Public_Virtual_Final_New_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x0600000E RID: 14 RVA: 0x00002478 File Offset: 0x00000678
	// (set) Token: 0x0600000F RID: 15 RVA: 0x000024C8 File Offset: 0x000006C8
	public unsafe virtual bool Mute
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Mute_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Mute_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x0000251C File Offset: 0x0000071C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114343, XrefRangeEnd = 1114349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000011 RID: 17 RVA: 0x00002560 File Offset: 0x00000760
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114349, XrefRangeEnd = 1114355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000012 RID: 18 RVA: 0x000025A4 File Offset: 0x000007A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114355, XrefRangeEnd = 1114361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Resume()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000013 RID: 19 RVA: 0x000025E8 File Offset: 0x000007E8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114361, XrefRangeEnd = 1114367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000014 RID: 20 RVA: 0x0000262C File Offset: 0x0000082C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114367, XrefRangeEnd = 1114373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Init(AudioClip clip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00002688 File Offset: 0x00000888
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114373, XrefRangeEnd = 1114379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Init(string clip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000016 RID: 22 RVA: 0x000026E4 File Offset: 0x000008E4
	// (set) Token: 0x06000017 RID: 23 RVA: 0x00002734 File Offset: 0x00000934
	public unsafe virtual bool Initialized
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_set_Initialized_Public_Virtual_Final_New_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000018 RID: 24 RVA: 0x00002788 File Offset: 0x00000988
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114379, XrefRangeEnd = 1114385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void PlayOneShot(AudioClip clip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000027E4 File Offset: 0x000009E4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114385, XrefRangeEnd = 1114391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void PlayOneShot(AudioClip clip, float volume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00002850 File Offset: 0x00000A50
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114391, XrefRangeEnd = 1114397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void PlayOneShot(string clip, float volume)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(clip);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref volume;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x000028BC File Offset: 0x00000ABC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1114397, XrefRangeEnd = 1114403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Release()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr_Release_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001C RID: 28 RVA: 0x00002900 File Offset: 0x00000B00
	[CallerCount(28)]
	[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe AudioSourceFMOD()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AudioSourceFMOD.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600001D RID: 29 RVA: 0x0000294C File Offset: 0x00000B4C
	// Note: this type is marked as 'beforefieldinit'.
	static AudioSourceFMOD()
	{
		Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "", "AudioSourceFMOD");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr);
		AudioSourceFMOD.NativeFieldInfoPtr_clipId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "clipId");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<IsPlaying>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_AudioSourceState_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<State>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<PlayOnAwake>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Time>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Speed>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Semitone>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Volume>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Mute>k__BackingField");
		AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, "<Initialized>k__BackingField");
		AudioSourceFMOD.NativeMethodInfoPtr_get_IsPlaying_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663297);
		AudioSourceFMOD.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_AudioSourceState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663298);
		AudioSourceFMOD.NativeMethodInfoPtr_set_State_Public_set_Void_AudioSourceState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663299);
		AudioSourceFMOD.NativeMethodInfoPtr_get_PlayOnAwake_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663300);
		AudioSourceFMOD.NativeMethodInfoPtr_set_PlayOnAwake_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663301);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Time_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663302);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Time_Public_Virtual_Final_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663303);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Speed_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663304);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Speed_Public_Virtual_Final_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663305);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Semitone_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663306);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Semitone_Public_Virtual_Final_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663307);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Volume_Public_Virtual_Final_New_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663308);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Volume_Public_Virtual_Final_New_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663309);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Mute_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663310);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Mute_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663311);
		AudioSourceFMOD.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663312);
		AudioSourceFMOD.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663313);
		AudioSourceFMOD.NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663314);
		AudioSourceFMOD.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663315);
		AudioSourceFMOD.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663316);
		AudioSourceFMOD.NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663317);
		AudioSourceFMOD.NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663318);
		AudioSourceFMOD.NativeMethodInfoPtr_set_Initialized_Public_Virtual_Final_New_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663319);
		AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663320);
		AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663321);
		AudioSourceFMOD.NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663322);
		AudioSourceFMOD.NativeMethodInfoPtr_Release_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663323);
		AudioSourceFMOD.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AudioSourceFMOD>.NativeClassPtr, 100663324);
	}

	// Token: 0x0600001E RID: 30 RVA: 0x00002C74 File Offset: 0x00000E74
	public AudioSourceFMOD(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600001F RID: 31 RVA: 0x00002C80 File Offset: 0x00000E80
	// (set) Token: 0x06000020 RID: 32 RVA: 0x00002CA9 File Offset: 0x00000EA9
	public unsafe string clipId
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_clipId);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_clipId), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x17000002 RID: 2
	// (get) Token: 0x06000021 RID: 33 RVA: 0x00002CD0 File Offset: 0x00000ED0
	// (set) Token: 0x06000022 RID: 34 RVA: 0x00002CF8 File Offset: 0x00000EF8
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x17000003 RID: 3
	// (get) Token: 0x06000023 RID: 35 RVA: 0x00002D1C File Offset: 0x00000F1C
	// (set) Token: 0x06000024 RID: 36 RVA: 0x00002D44 File Offset: 0x00000F44
	public unsafe AudioSourceState field_Private_AudioSourceState_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_AudioSourceState_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_AudioSourceState_0)) = value;
		}
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000025 RID: 37 RVA: 0x00002D68 File Offset: 0x00000F68
	// (set) Token: 0x06000026 RID: 38 RVA: 0x00002D90 File Offset: 0x00000F90
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000027 RID: 39 RVA: 0x00002DB4 File Offset: 0x00000FB4
	// (set) Token: 0x06000028 RID: 40 RVA: 0x00002DDC File Offset: 0x00000FDC
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000029 RID: 41 RVA: 0x00002E00 File Offset: 0x00001000
	// (set) Token: 0x0600002A RID: 42 RVA: 0x00002E28 File Offset: 0x00001028
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600002B RID: 43 RVA: 0x00002E4C File Offset: 0x0000104C
	// (set) Token: 0x0600002C RID: 44 RVA: 0x00002E74 File Offset: 0x00001074
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600002D RID: 45 RVA: 0x00002E98 File Offset: 0x00001098
	// (set) Token: 0x0600002E RID: 46 RVA: 0x00002EC0 File Offset: 0x000010C0
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600002F RID: 47 RVA: 0x00002EE4 File Offset: 0x000010E4
	// (set) Token: 0x06000030 RID: 48 RVA: 0x00002F0C File Offset: 0x0000110C
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000031 RID: 49 RVA: 0x00002F30 File Offset: 0x00001130
	// (set) Token: 0x06000032 RID: 50 RVA: 0x00002F58 File Offset: 0x00001158
	public unsafe bool field_Private_Boolean_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AudioSourceFMOD.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
		}
	}

	// Token: 0x04000001 RID: 1
	private static readonly IntPtr NativeFieldInfoPtr_clipId;

	// Token: 0x04000002 RID: 2
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x04000003 RID: 3
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioSourceState_0;

	// Token: 0x04000004 RID: 4
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x04000005 RID: 5
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x04000006 RID: 6
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x04000007 RID: 7
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x04000008 RID: 8
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x04000009 RID: 9
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x0400000A RID: 10
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

	// Token: 0x0400000B RID: 11
	private static readonly IntPtr NativeMethodInfoPtr_get_IsPlaying_Public_Virtual_Final_New_get_Boolean_0;

	// Token: 0x0400000C RID: 12
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_AudioSourceState_0;

	// Token: 0x0400000D RID: 13
	private static readonly IntPtr NativeMethodInfoPtr_set_State_Public_set_Void_AudioSourceState_0;

	// Token: 0x0400000E RID: 14
	private static readonly IntPtr NativeMethodInfoPtr_get_PlayOnAwake_Public_Virtual_Final_New_get_Boolean_0;

	// Token: 0x0400000F RID: 15
	private static readonly IntPtr NativeMethodInfoPtr_set_PlayOnAwake_Public_Virtual_Final_New_set_Void_Boolean_0;

	// Token: 0x04000010 RID: 16
	private static readonly IntPtr NativeMethodInfoPtr_get_Time_Public_Virtual_Final_New_get_Single_0;

	// Token: 0x04000011 RID: 17
	private static readonly IntPtr NativeMethodInfoPtr_set_Time_Public_Virtual_Final_New_set_Void_Single_0;

	// Token: 0x04000012 RID: 18
	private static readonly IntPtr NativeMethodInfoPtr_get_Speed_Public_Virtual_Final_New_get_Single_0;

	// Token: 0x04000013 RID: 19
	private static readonly IntPtr NativeMethodInfoPtr_set_Speed_Public_Virtual_Final_New_set_Void_Single_0;

	// Token: 0x04000014 RID: 20
	private static readonly IntPtr NativeMethodInfoPtr_get_Semitone_Public_Virtual_Final_New_get_Int32_0;

	// Token: 0x04000015 RID: 21
	private static readonly IntPtr NativeMethodInfoPtr_set_Semitone_Public_Virtual_Final_New_set_Void_Int32_0;

	// Token: 0x04000016 RID: 22
	private static readonly IntPtr NativeMethodInfoPtr_get_Volume_Public_Virtual_Final_New_get_Single_0;

	// Token: 0x04000017 RID: 23
	private static readonly IntPtr NativeMethodInfoPtr_set_Volume_Public_Virtual_Final_New_set_Void_Single_0;

	// Token: 0x04000018 RID: 24
	private static readonly IntPtr NativeMethodInfoPtr_get_Mute_Public_Virtual_Final_New_get_Boolean_0;

	// Token: 0x04000019 RID: 25
	private static readonly IntPtr NativeMethodInfoPtr_set_Mute_Public_Virtual_Final_New_set_Void_Boolean_0;

	// Token: 0x0400001A RID: 26
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400001B RID: 27
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400001C RID: 28
	private static readonly IntPtr NativeMethodInfoPtr_Resume_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400001D RID: 29
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400001E RID: 30
	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_AudioClip_0;

	// Token: 0x0400001F RID: 31
	private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Final_New_Void_String_0;

	// Token: 0x04000020 RID: 32
	private static readonly IntPtr NativeMethodInfoPtr_get_Initialized_Public_Virtual_Final_New_get_Boolean_0;

	// Token: 0x04000021 RID: 33
	private static readonly IntPtr NativeMethodInfoPtr_set_Initialized_Public_Virtual_Final_New_set_Void_Boolean_0;

	// Token: 0x04000022 RID: 34
	private static readonly IntPtr NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_0;

	// Token: 0x04000023 RID: 35
	private static readonly IntPtr NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_AudioClip_Single_0;

	// Token: 0x04000024 RID: 36
	private static readonly IntPtr NativeMethodInfoPtr_PlayOneShot_Public_Virtual_Final_New_Void_String_Single_0;

	// Token: 0x04000025 RID: 37
	private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000026 RID: 38
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
}
