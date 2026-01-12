using System;
using ForieroEngine.MIDIUnified;
using ForieroEngine.MIDIUnified.Interfaces;
using ForieroEngine.MIDIUnified.Midi;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Timers;
using UnityEngine;

// Token: 0x02000023 RID: 35
public class MidiSeqKaraoke : global::Il2CppSystem.Object
{
	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000270 RID: 624 RVA: 0x0000CF00 File Offset: 0x0000B100
	public unsafe MidiSeqKaraoke.AudioSourceWrapper MusicInterface
	{
		[CallerCount(55)]
		[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_MusicInterface_Public_get_AudioSourceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke.AudioSourceWrapper>(intPtr3) : null;
		}
	}

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000271 RID: 625 RVA: 0x0000CF58 File Offset: 0x0000B158
	public unsafe MidiSeqKaraoke.AudioSourceWrapper VocalsInterface
	{
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_VocalsInterface_Public_get_AudioSourceWrapper_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke.AudioSourceWrapper>(intPtr3) : null;
		}
	}

	// Token: 0x06000272 RID: 626 RVA: 0x0000CFB0 File Offset: 0x0000B1B0
	[CallerCount(0)]
	public unsafe int GetBeatCount(double ticks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref ticks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetBeatCount_Private_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000273 RID: 627 RVA: 0x0000D014 File Offset: 0x0000B214
	[CallerCount(0)]
	public unsafe int GetBeat(int beatCount)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref beatCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetBeat_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000274 RID: 628 RVA: 0x0000D078 File Offset: 0x0000B278
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943595, RefRangeEnd = 943596, XrefRangeStart = 943500, XrefRangeEnd = 943595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateBars()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_UpdateBars_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000275 RID: 629 RVA: 0x0000D0BC File Offset: 0x0000B2BC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 943643, RefRangeEnd = 943645, XrefRangeStart = 943596, XrefRangeEnd = 943643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetBar(int aBarNr, bool play, bool pickUpBar = true)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aBarNr;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref play;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pickUpBar;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000276 RID: 630 RVA: 0x0000D138 File Offset: 0x0000B338
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943669, RefRangeEnd = 943670, XrefRangeStart = 943645, XrefRangeEnd = 943669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void PickUpBar()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_PickUpBar_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000277 RID: 631 RVA: 0x0000D17C File Offset: 0x0000B37C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943670, XrefRangeEnd = 943671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Play()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0000D1C0 File Offset: 0x0000B3C0
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 943717, RefRangeEnd = 943722, XrefRangeStart = 943671, XrefRangeEnd = 943717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Play(bool aPickUpBar)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aPickUpBar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Play_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000279 RID: 633 RVA: 0x0000D214 File Offset: 0x0000B414
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943736, RefRangeEnd = 943737, XrefRangeStart = 943722, XrefRangeEnd = 943736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Continue()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600027A RID: 634 RVA: 0x0000D258 File Offset: 0x0000B458
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943737, XrefRangeEnd = 943740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void CancelPickUpBarCounting()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_CancelPickUpBarCounting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600027B RID: 635 RVA: 0x0000D29C File Offset: 0x0000B49C
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 943753, RefRangeEnd = 943755, XrefRangeStart = 943740, XrefRangeEnd = 943753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Pause()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x0000D2E0 File Offset: 0x0000B4E0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943773, RefRangeEnd = 943774, XrefRangeStart = 943755, XrefRangeEnd = 943773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetVocals(bool v)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref v;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetVocals_Public_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600027D RID: 637 RVA: 0x0000D344 File Offset: 0x0000B544
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 943792, RefRangeEnd = 943793, XrefRangeStart = 943774, XrefRangeEnd = 943792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool SetMusic(bool m)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600027E RID: 638 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
	[CallerCount(4)]
	[CachedScanResults(RefRangeStart = 943834, RefRangeEnd = 943838, XrefRangeStart = 943793, XrefRangeEnd = 943834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void ResetSequencer()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_ResetSequencer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0000D3EC File Offset: 0x0000B5EC
	[CallerCount(8)]
	[CachedScanResults(RefRangeStart = 943854, RefRangeEnd = 943862, XrefRangeStart = 943838, XrefRangeEnd = 943854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Stop()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000280 RID: 640 RVA: 0x0000D430 File Offset: 0x0000B630
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 943869, RefRangeEnd = 943874, XrefRangeStart = 943862, XrefRangeEnd = 943869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe float SetSpeed(float speed)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref speed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0000D494 File Offset: 0x0000B694
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 943880, RefRangeEnd = 943883, XrefRangeStart = 943874, XrefRangeEnd = 943880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int SetSemitone(int semitone)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref semitone;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000125 RID: 293
	// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
	public unsafe virtual string Id
	{
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x17000126 RID: 294
	// (get) Token: 0x06000283 RID: 643 RVA: 0x0000D544 File Offset: 0x0000B744
	// (set) Token: 0x06000284 RID: 644 RVA: 0x0000D590 File Offset: 0x0000B790
	public unsafe string Name
	{
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000285 RID: 645 RVA: 0x0000D5EC File Offset: 0x0000B7EC
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 943946, RefRangeEnd = 943948, XrefRangeStart = 943883, XrefRangeEnd = 943946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraoke(string name = null)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr))
	{
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000286 RID: 646 RVA: 0x0000D650 File Offset: 0x0000B850
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944016, RefRangeEnd = 944017, XrefRangeStart = 943948, XrefRangeEnd = 944016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraoke(string id, string name = null)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000287 RID: 647 RVA: 0x0000D6CC File Offset: 0x0000B8CC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944088, RefRangeEnd = 944089, XrefRangeStart = 944017, XrefRangeEnd = 944088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe MidiSeqKaraoke(IAudioSource m, IAudioSource v)
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr))
	{
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_IAudioSource_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000288 RID: 648 RVA: 0x0000D748 File Offset: 0x0000B948
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944089, XrefRangeEnd = 944098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public new unsafe void Finalize()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000289 RID: 649 RVA: 0x0000D798 File Offset: 0x0000B998
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944106, RefRangeEnd = 944107, XrefRangeStart = 944098, XrefRangeEnd = 944106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void Dispose()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x17000127 RID: 295
	// (get) Token: 0x0600028A RID: 650 RVA: 0x0000D7DC File Offset: 0x0000B9DC
	// (set) Token: 0x0600028B RID: 651 RVA: 0x0000D82C File Offset: 0x0000BA2C
	public unsafe virtual MidiSeqStates State
	{
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 944107, RefRangeEnd = 944119, XrefRangeStart = 944107, XrefRangeEnd = 944107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000128 RID: 296
	// (get) Token: 0x0600028C RID: 652 RVA: 0x0000D880 File Offset: 0x0000BA80
	// (set) Token: 0x0600028D RID: 653 RVA: 0x0000D8D0 File Offset: 0x0000BAD0
	public unsafe bool midiOut
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000129 RID: 297
	// (get) Token: 0x0600028E RID: 654 RVA: 0x0000D924 File Offset: 0x0000BB24
	// (set) Token: 0x0600028F RID: 655 RVA: 0x0000D974 File Offset: 0x0000BB74
	public unsafe bool midiThrough
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012A RID: 298
	// (get) Token: 0x06000290 RID: 656 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
	// (set) Token: 0x06000291 RID: 657 RVA: 0x0000DA18 File Offset: 0x0000BC18
	public unsafe bool music
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_music_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 944119, RefRangeEnd = 944121, XrefRangeStart = 944119, XrefRangeEnd = 944119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012B RID: 299
	// (get) Token: 0x06000292 RID: 658 RVA: 0x0000DA6C File Offset: 0x0000BC6C
	// (set) Token: 0x06000293 RID: 659 RVA: 0x0000DAC4 File Offset: 0x0000BCC4
	public unsafe AudioClip musicClip
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_musicClip_Private_set_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x06000294 RID: 660 RVA: 0x0000DB20 File Offset: 0x0000BD20
	// (set) Token: 0x06000295 RID: 661 RVA: 0x0000DB6C File Offset: 0x0000BD6C
	public unsafe string musicClipId
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_musicClipId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x06000296 RID: 662 RVA: 0x0000DBC8 File Offset: 0x0000BDC8
	// (set) Token: 0x06000297 RID: 663 RVA: 0x0000DC18 File Offset: 0x0000BE18
	public unsafe float musicVolume
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000298 RID: 664 RVA: 0x0000DC6C File Offset: 0x0000BE6C
	// (set) Token: 0x06000299 RID: 665 RVA: 0x0000DCBC File Offset: 0x0000BEBC
	public unsafe bool vocals
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_vocals_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 944121, RefRangeEnd = 944123, XrefRangeStart = 944121, XrefRangeEnd = 944121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_vocals_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x0600029A RID: 666 RVA: 0x0000DD10 File Offset: 0x0000BF10
	// (set) Token: 0x0600029B RID: 667 RVA: 0x0000DD68 File Offset: 0x0000BF68
	public unsafe AudioClip vocalsClip
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsClip_Public_get_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsClip_Private_set_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x0600029C RID: 668 RVA: 0x0000DDC4 File Offset: 0x0000BFC4
	// (set) Token: 0x0600029D RID: 669 RVA: 0x0000DE10 File Offset: 0x0000C010
	public unsafe string vocalsClipId
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsClipId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsClipId_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x0600029E RID: 670 RVA: 0x0000DE6C File Offset: 0x0000C06C
	// (set) Token: 0x0600029F RID: 671 RVA: 0x0000DEBC File Offset: 0x0000C0BC
	public unsafe float vocalsVolume
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsVolume_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsVolume_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000DF10 File Offset: 0x0000C110
	// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000DF60 File Offset: 0x0000C160
	public unsafe float speed
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_speed_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000DFB4 File Offset: 0x0000C1B4
	// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000E004 File Offset: 0x0000C204
	public unsafe int semitone
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_semitone_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000E058 File Offset: 0x0000C258
	// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000E0A8 File Offset: 0x0000C2A8
	public unsafe double ticks
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_ticks_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_ticks_Private_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x060002A6 RID: 678 RVA: 0x0000E0FC File Offset: 0x0000C2FC
	// (set) Token: 0x060002A7 RID: 679 RVA: 0x0000E14C File Offset: 0x0000C34C
	public unsafe double time
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_time_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
	public unsafe string timeString
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 944130, RefRangeEnd = 944131, XrefRangeStart = 944123, XrefRangeEnd = 944130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_timeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000E1EC File Offset: 0x0000C3EC
	// (set) Token: 0x060002AA RID: 682 RVA: 0x0000E23C File Offset: 0x0000C43C
	public unsafe double timelineStartTime
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x060002AB RID: 683 RVA: 0x0000E290 File Offset: 0x0000C490
	public unsafe string timelineStartTimeString
	{
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944131, XrefRangeEnd = 944138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x060002AC RID: 684 RVA: 0x0000E2DC File Offset: 0x0000C4DC
	// (set) Token: 0x060002AD RID: 685 RVA: 0x0000E32C File Offset: 0x0000C52C
	public unsafe double duration
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_duration_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_duration_Private_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x060002AE RID: 686 RVA: 0x0000E380 File Offset: 0x0000C580
	public unsafe string durationString
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 944145, RefRangeEnd = 944146, XrefRangeStart = 944138, XrefRangeEnd = 944145, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_durationString_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}
	}

	// Token: 0x060002AF RID: 687 RVA: 0x0000E3CC File Offset: 0x0000C5CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944146, XrefRangeEnd = 944175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double GetCumulativeTonesDuration()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetCumulativeTonesDuration_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000E41C File Offset: 0x0000C61C
	// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000E46C File Offset: 0x0000C66C
	public unsafe double markerTimeThreshold
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
	// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000E510 File Offset: 0x0000C710
	public unsafe int beat
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_beat_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_beat_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000E564 File Offset: 0x0000C764
	// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
	public unsafe int beatCount
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_beatCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000E608 File Offset: 0x0000C808
	// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000E658 File Offset: 0x0000C858
	public unsafe bool metronome
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000E6AC File Offset: 0x0000C8AC
	// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000E6FC File Offset: 0x0000C8FC
	public unsafe int bar
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_bar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_bar_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x060002BA RID: 698 RVA: 0x0000E750 File Offset: 0x0000C950
	// (set) Token: 0x060002BB RID: 699 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
	public unsafe int barCount
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_barCount_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x060002BC RID: 700 RVA: 0x0000E7F4 File Offset: 0x0000C9F4
	// (set) Token: 0x060002BD RID: 701 RVA: 0x0000E844 File Offset: 0x0000CA44
	public unsafe bool pickUpBar
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x060002BE RID: 702 RVA: 0x0000E898 File Offset: 0x0000CA98
	// (set) Token: 0x060002BF RID: 703 RVA: 0x0000E8E8 File Offset: 0x0000CAE8
	public unsafe bool pickUpBarOnRepeat
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000E93C File Offset: 0x0000CB3C
	// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000E98C File Offset: 0x0000CB8C
	public unsafe bool forceTrackAsChannel
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000E9E0 File Offset: 0x0000CBE0
	// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000EA30 File Offset: 0x0000CC30
	public unsafe int timeSignatureNumerator
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_timeSignatureNumerator_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000145 RID: 325
	// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000EA84 File Offset: 0x0000CC84
	// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000EAD4 File Offset: 0x0000CCD4
	public unsafe int timeSignatureDenominator
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_timeSignatureDenominator_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000EB28 File Offset: 0x0000CD28
	// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000EB78 File Offset: 0x0000CD78
	public unsafe int prop_Int32_0
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000EBCC File Offset: 0x0000CDCC
	// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000EC1C File Offset: 0x0000CE1C
	public unsafe float tempo
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_tempo_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_tempo_Private_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x060002CA RID: 714 RVA: 0x0000EC70 File Offset: 0x0000CE70
	public unsafe float tempoTicks
	{
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 944175, RefRangeEnd = 944176, XrefRangeStart = 944175, XrefRangeEnd = 944175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x060002CB RID: 715 RVA: 0x0000ECC0 File Offset: 0x0000CEC0
	// (set) Token: 0x060002CC RID: 716 RVA: 0x0000ED10 File Offset: 0x0000CF10
	public unsafe int keyMajorMinor
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_keyMajorMinor_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x060002CD RID: 717 RVA: 0x0000ED64 File Offset: 0x0000CF64
	// (set) Token: 0x060002CE RID: 718 RVA: 0x0000EDB4 File Offset: 0x0000CFB4
	public unsafe int keySharpsFlats
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_keySharpsFlats_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x060002CF RID: 719 RVA: 0x0000EE08 File Offset: 0x0000D008
	// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000EE60 File Offset: 0x0000D060
	public unsafe List<IList<MidiEvent>> tracks
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IList<MidiEvent>>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_tracks_Private_set_Void_List_1_IList_1_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x060002D1 RID: 721 RVA: 0x0000EEBC File Offset: 0x0000D0BC
	// (set) Token: 0x060002D2 RID: 722 RVA: 0x0000EF14 File Offset: 0x0000D114
	public unsafe Il2CppStructArray<int> eventPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_eventPos_Private_set_Void_Il2CppStructArray_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000EF70 File Offset: 0x0000D170
	// (set) Token: 0x060002D4 RID: 724 RVA: 0x0000EFC8 File Offset: 0x0000D1C8
	public unsafe Il2CppStructArray<bool> endOfTrack
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_endOfTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000F024 File Offset: 0x0000D224
	// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000F07C File Offset: 0x0000D27C
	public unsafe Il2CppStructArray<bool> muteTrack
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_muteTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x060002D7 RID: 727 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
	// (set) Token: 0x060002D8 RID: 728 RVA: 0x0000F128 File Offset: 0x0000D328
	public unsafe bool repeatBarSelection
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x060002D9 RID: 729 RVA: 0x0000F17C File Offset: 0x0000D37C
	// (set) Token: 0x060002DA RID: 730 RVA: 0x0000F1CC File Offset: 0x0000D3CC
	public unsafe int startBar
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_startBar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x060002DB RID: 731 RVA: 0x0000F220 File Offset: 0x0000D420
	// (set) Token: 0x060002DC RID: 732 RVA: 0x0000F270 File Offset: 0x0000D470
	public unsafe int endBar
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_endBar_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 843477, RefRangeEnd = 843483, XrefRangeStart = 843477, XrefRangeEnd = 843483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x060002DD RID: 733 RVA: 0x0000F2C4 File Offset: 0x0000D4C4
	// (set) Token: 0x060002DE RID: 734 RVA: 0x0000F314 File Offset: 0x0000D514
	public unsafe bool initialized
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_initialized_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x060002DF RID: 735 RVA: 0x0000F368 File Offset: 0x0000D568
	// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
	public unsafe MidiFile MidiFile
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_MidiFile_Private_get_MidiFile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MidiFile>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_MidiFile_Private_set_Void_MidiFile_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060002E1 RID: 737 RVA: 0x0000F41C File Offset: 0x0000D61C
	// (set) Token: 0x060002E2 RID: 738 RVA: 0x0000F474 File Offset: 0x0000D674
	public unsafe Il2CppStructArray<byte> MidiBytes
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_MidiBytes_Private_get_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_MidiBytes_Private_set_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060002E3 RID: 739 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
	// (set) Token: 0x060002E4 RID: 740 RVA: 0x0000F520 File Offset: 0x0000D720
	public unsafe bool midiFinished
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_midiFinished_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000F574 File Offset: 0x0000D774
	// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000F5C4 File Offset: 0x0000D7C4
	public unsafe bool musicFinished
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_musicFinished_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000F618 File Offset: 0x0000D818
	// (set) Token: 0x060002E8 RID: 744 RVA: 0x0000F668 File Offset: 0x0000D868
	public unsafe bool vocalsFinished
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsFinished_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x060002E9 RID: 745 RVA: 0x0000F6BC File Offset: 0x0000D8BC
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944180, RefRangeEnd = 944181, XrefRangeStart = 944176, XrefRangeEnd = 944180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EA RID: 746 RVA: 0x0000F718 File Offset: 0x0000D918
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944185, RefRangeEnd = 944186, XrefRangeStart = 944181, XrefRangeEnd = 944185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_ShortMessageEvent(ShortMessageEventHandler value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EB RID: 747 RVA: 0x0000F774 File Offset: 0x0000D974
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944186, XrefRangeEnd = 944190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EC RID: 748 RVA: 0x0000F7D0 File Offset: 0x0000D9D0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944190, XrefRangeEnd = 944194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnInitialized(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002ED RID: 749 RVA: 0x0000F82C File Offset: 0x0000DA2C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944194, XrefRangeEnd = 944199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EE RID: 750 RVA: 0x0000F888 File Offset: 0x0000DA88
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944199, XrefRangeEnd = 944204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWord(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002EF RID: 751 RVA: 0x0000F8E4 File Offset: 0x0000DAE4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944204, XrefRangeEnd = 944208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F0 RID: 752 RVA: 0x0000F940 File Offset: 0x0000DB40
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944208, XrefRangeEnd = 944212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F1 RID: 753 RVA: 0x0000F99C File Offset: 0x0000DB9C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944212, XrefRangeEnd = 944217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F2 RID: 754 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944217, XrefRangeEnd = 944222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F3 RID: 755 RVA: 0x0000FA54 File Offset: 0x0000DC54
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944222, XrefRangeEnd = 944226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F4 RID: 756 RVA: 0x0000FAB0 File Offset: 0x0000DCB0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944226, XrefRangeEnd = 944230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnWordOffsetFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F5 RID: 757 RVA: 0x0000FB0C File Offset: 0x0000DD0C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944230, XrefRangeEnd = 944235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F6 RID: 758 RVA: 0x0000FB68 File Offset: 0x0000DD68
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944235, XrefRangeEnd = 944240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F7 RID: 759 RVA: 0x0000FBC4 File Offset: 0x0000DDC4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944240, XrefRangeEnd = 944245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F8 RID: 760 RVA: 0x0000FC20 File Offset: 0x0000DE20
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944245, XrefRangeEnd = 944250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002F9 RID: 761 RVA: 0x0000FC7C File Offset: 0x0000DE7C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944250, XrefRangeEnd = 944254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FA RID: 762 RVA: 0x0000FCD8 File Offset: 0x0000DED8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944254, XrefRangeEnd = 944258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnFinished(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FB RID: 763 RVA: 0x0000FD34 File Offset: 0x0000DF34
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944258, XrefRangeEnd = 944262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FC RID: 764 RVA: 0x0000FD90 File Offset: 0x0000DF90
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944262, XrefRangeEnd = 944266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPlay(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FD RID: 765 RVA: 0x0000FDEC File Offset: 0x0000DFEC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944266, XrefRangeEnd = 944270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FE RID: 766 RVA: 0x0000FE48 File Offset: 0x0000E048
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944270, XrefRangeEnd = 944274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnResume(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x060002FF RID: 767 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944274, XrefRangeEnd = 944278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000300 RID: 768 RVA: 0x0000FF00 File Offset: 0x0000E100
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944278, XrefRangeEnd = 944282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnStop(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000301 RID: 769 RVA: 0x0000FF5C File Offset: 0x0000E15C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944282, XrefRangeEnd = 944286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000302 RID: 770 RVA: 0x0000FFB8 File Offset: 0x0000E1B8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944286, XrefRangeEnd = 944290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPause(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000303 RID: 771 RVA: 0x00010014 File Offset: 0x0000E214
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944290, XrefRangeEnd = 944295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000304 RID: 772 RVA: 0x00010070 File Offset: 0x0000E270
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944295, XrefRangeEnd = 944300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnRepeat(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000305 RID: 773 RVA: 0x000100CC File Offset: 0x0000E2CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944300, XrefRangeEnd = 944305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000306 RID: 774 RVA: 0x00010128 File Offset: 0x0000E328
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944305, XrefRangeEnd = 944310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickUpBar(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x00010184 File Offset: 0x0000E384
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944310, XrefRangeEnd = 944315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000308 RID: 776 RVA: 0x000101E0 File Offset: 0x0000E3E0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944315, XrefRangeEnd = 944320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarBegin(Action<int> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000309 RID: 777 RVA: 0x0001023C File Offset: 0x0000E43C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944320, XrefRangeEnd = 944324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030A RID: 778 RVA: 0x00010298 File Offset: 0x0000E498
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944324, XrefRangeEnd = 944328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnPickupBarEnd(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030B RID: 779 RVA: 0x000102F4 File Offset: 0x0000E4F4
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944328, XrefRangeEnd = 944332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030C RID: 780 RVA: 0x00010350 File Offset: 0x0000E550
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944332, XrefRangeEnd = 944336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnMidiLoaded(Action value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030D RID: 781 RVA: 0x000103AC File Offset: 0x0000E5AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944336, XrefRangeEnd = 944341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void add_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030E RID: 782 RVA: 0x00010408 File Offset: 0x0000E608
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944341, XrefRangeEnd = 944346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe virtual void remove_OnTempoChange(Action<float> value)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600030F RID: 783 RVA: 0x00010464 File Offset: 0x0000E664
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944487, RefRangeEnd = 944488, XrefRangeStart = 944346, XrefRangeEnd = 944487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool CallEvents()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_CallEvents_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000310 RID: 784 RVA: 0x000104B4 File Offset: 0x0000E6B4
	[CallerCount(0)]
	public unsafe double TimeToTicks(double t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000311 RID: 785 RVA: 0x00010518 File Offset: 0x0000E718
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 944488, RefRangeEnd = 944490, XrefRangeStart = 944488, XrefRangeEnd = 944488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double TicksToTime(double t)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000312 RID: 786 RVA: 0x0001057C File Offset: 0x0000E77C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944827, RefRangeEnd = 944828, XrefRangeStart = 944490, XrefRangeEnd = 944827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool InitializeMidiFile()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_InitializeMidiFile_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x06000313 RID: 787 RVA: 0x000105CC File Offset: 0x0000E7CC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944828, XrefRangeEnd = 944830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetMusicSource(IAudioSource s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetMusicSource_Public_Void_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000314 RID: 788 RVA: 0x00010628 File Offset: 0x0000E828
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944830, XrefRangeEnd = 944832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetVocalsSource(IAudioSource s)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetVocalsSource_Public_Void_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000315 RID: 789 RVA: 0x00010684 File Offset: 0x0000E884
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944832, XrefRangeEnd = 944839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(TextAsset midiTextAsset)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiTextAsset);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000316 RID: 790 RVA: 0x000106E0 File Offset: 0x0000E8E0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944841, RefRangeEnd = 944842, XrefRangeStart = 944839, XrefRangeEnd = 944841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiBytes)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiBytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x06000317 RID: 791 RVA: 0x0001073C File Offset: 0x0000E93C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944842, XrefRangeEnd = 944860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(TextAsset midiTextAsset, AudioClip vClip, AudioClip mClip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiTextAsset);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vClip);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mClip);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000318 RID: 792 RVA: 0x000107C8 File Offset: 0x0000E9C8
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944861, RefRangeEnd = 944862, XrefRangeStart = 944860, XrefRangeEnd = 944861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiRawBytes, string vClipId, string mClipId)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiRawBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(vClipId);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(mClipId);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000319 RID: 793 RVA: 0x00010854 File Offset: 0x0000EA54
	[CallerCount(3)]
	[CachedScanResults(RefRangeStart = 944875, RefRangeEnd = 944878, XrefRangeStart = 944862, XrefRangeEnd = 944875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Initialize(Il2CppStructArray<byte> midiRawBytes, AudioClip vClip, AudioClip mClip)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiRawBytes);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vClip);
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mClip);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600031A RID: 794 RVA: 0x000108E0 File Offset: 0x0000EAE0
	[CallerCount(5)]
	[CachedScanResults(RefRangeStart = 944882, RefRangeEnd = 944887, XrefRangeStart = 944878, XrefRangeEnd = 944882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void InitializeCommon(Il2CppStructArray<byte> midiRawBytes)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(midiRawBytes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_InitializeCommon_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x0600031B RID: 795 RVA: 0x0001093C File Offset: 0x0000EB3C
	// (set) Token: 0x0600031C RID: 796 RVA: 0x0001098C File Offset: 0x0000EB8C
	public unsafe int lyricTrack
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_lyricTrack_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_lyricTrack_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x0600031D RID: 797 RVA: 0x000109E0 File Offset: 0x0000EBE0
	// (set) Token: 0x0600031E RID: 798 RVA: 0x00010A30 File Offset: 0x0000EC30
	public unsafe int wordPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_wordPos_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x0600031F RID: 799 RVA: 0x00010A84 File Offset: 0x0000EC84
	// (set) Token: 0x06000320 RID: 800 RVA: 0x00010AD4 File Offset: 0x0000ECD4
	public unsafe int wordOffsetPos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_wordOffsetPos_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x06000321 RID: 801 RVA: 0x00010B28 File Offset: 0x0000ED28
	// (set) Token: 0x06000322 RID: 802 RVA: 0x00010B80 File Offset: 0x0000ED80
	public unsafe List<MidiSeqKaraoke.WordText> words
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.WordText>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944887, XrefRangeEnd = 944888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_words_Private_set_Void_List_1_WordText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06000323 RID: 803 RVA: 0x00010BDC File Offset: 0x0000EDDC
	// (set) Token: 0x06000324 RID: 804 RVA: 0x00010C2C File Offset: 0x0000EE2C
	public unsafe float wordTimeOffset
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_wordTimeOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_wordTimeOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06000325 RID: 805 RVA: 0x00010C80 File Offset: 0x0000EE80
	// (set) Token: 0x06000326 RID: 806 RVA: 0x00010CD0 File Offset: 0x0000EED0
	public unsafe float wordTimeFinishedOffset
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_wordTimeFinishedOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_wordTimeFinishedOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x06000327 RID: 807 RVA: 0x00010D24 File Offset: 0x0000EF24
	// (set) Token: 0x06000328 RID: 808 RVA: 0x00010D74 File Offset: 0x0000EF74
	public unsafe bool forceSentences
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_forceSentences_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_forceSentences_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000329 RID: 809 RVA: 0x00010DC8 File Offset: 0x0000EFC8
	// (set) Token: 0x0600032A RID: 810 RVA: 0x00010E18 File Offset: 0x0000F018
	public unsafe bool forceSentenceNewLine
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_forceSentenceNewLine_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_forceSentenceNewLine_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x0600032B RID: 811 RVA: 0x00010E6C File Offset: 0x0000F06C
	// (set) Token: 0x0600032C RID: 812 RVA: 0x00010EBC File Offset: 0x0000F0BC
	public unsafe bool forceCommaNewLine
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_forceCommaNewLine_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_forceCommaNewLine_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x0600032D RID: 813 RVA: 0x00010F10 File Offset: 0x0000F110
	// (set) Token: 0x0600032E RID: 814 RVA: 0x00010F60 File Offset: 0x0000F160
	public unsafe int sentencePos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_sentencePos_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x0600032F RID: 815 RVA: 0x00010FB4 File Offset: 0x0000F1B4
	// (set) Token: 0x06000330 RID: 816 RVA: 0x0001100C File Offset: 0x0000F20C
	public unsafe List<MidiSeqKaraoke.SentenceText> sentences
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.SentenceText>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944888, XrefRangeEnd = 944889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_sentences_Private_set_Void_List_1_SentenceText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000331 RID: 817 RVA: 0x00011068 File Offset: 0x0000F268
	// (set) Token: 0x06000332 RID: 818 RVA: 0x000110B8 File Offset: 0x0000F2B8
	public unsafe float senteceTimeOffset
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_senteceTimeOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_senteceTimeOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x06000333 RID: 819 RVA: 0x0001110C File Offset: 0x0000F30C
	// (set) Token: 0x06000334 RID: 820 RVA: 0x0001115C File Offset: 0x0000F35C
	public unsafe int versePos
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_versePos_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_versePos_Private_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x06000335 RID: 821 RVA: 0x000111B0 File Offset: 0x0000F3B0
	// (set) Token: 0x06000336 RID: 822 RVA: 0x00011208 File Offset: 0x0000F408
	public unsafe List<MidiSeqKaraoke.MidiText> verses
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.MidiText>>(intPtr3) : null;
		}
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944889, XrefRangeEnd = 944890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		set
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_verses_Private_set_Void_List_1_MidiText_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x06000337 RID: 823 RVA: 0x00011264 File Offset: 0x0000F464
	// (set) Token: 0x06000338 RID: 824 RVA: 0x000112B4 File Offset: 0x0000F4B4
	public unsafe float versetTimeOffset
	{
		[CallerCount(0)]
		get
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_get_versetTimeOffset_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_set_versetTimeOffset_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}
	}

	// Token: 0x06000339 RID: 825 RVA: 0x00011308 File Offset: 0x0000F508
	[CallerCount(2)]
	[CachedScanResults(RefRangeStart = 944890, RefRangeEnd = 944892, XrefRangeStart = 944890, XrefRangeEnd = 944890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void SetSyncContext()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_SetSyncContext_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0001134C File Offset: 0x0000F54C
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944892, XrefRangeEnd = 944893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe double DSPTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_DSPTime_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0001139C File Offset: 0x0000F59C
	[CallerCount(7)]
	[CachedScanResults(RefRangeStart = 944921, RefRangeEnd = 944928, XrefRangeStart = 944893, XrefRangeEnd = 944921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update(double manualTime = 0.0)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref manualTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_Update_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}
	}

	// Token: 0x0600033C RID: 828 RVA: 0x000113F0 File Offset: 0x0000F5F0
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944930, RefRangeEnd = 944931, XrefRangeStart = 944928, XrefRangeEnd = 944930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void UpdateTime()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_UpdateTime_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x0600033D RID: 829 RVA: 0x00011434 File Offset: 0x0000F634
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944931, XrefRangeEnd = 944943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetTrackEventPosFromAbsoluteTicks(int aTrackIndex, double aAbsoluteTicks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aTrackIndex;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aAbsoluteTicks;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Private_Int32_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		return *IL2CPP.il2cpp_object_unbox(intPtr);
	}

	// Token: 0x0600033E RID: 830 RVA: 0x000114AC File Offset: 0x0000F6AC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944943, XrefRangeEnd = 944948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetNextBarFromAbsoluteTicks(double aAbsoluteTicks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aAbsoluteTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetNextBarFromAbsoluteTicks_Private_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x0600033F RID: 831 RVA: 0x00011510 File Offset: 0x0000F710
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944948, XrefRangeEnd = 944952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetPrevBarFromAbsoluteTicks(double aAbsoluteTicks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aAbsoluteTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetPrevBarFromAbsoluteTicks_Private_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000340 RID: 832 RVA: 0x00011574 File Offset: 0x0000F774
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944952, XrefRangeEnd = 944961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe int GetCurrentBarFromAbsoluteTicks(double aAbsoluteTicks)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aAbsoluteTicks;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr_GetCurrentBarFromAbsoluteTicks_Private_Int32_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000341 RID: 833 RVA: 0x000115D8 File Offset: 0x0000F7D8
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 944961, XrefRangeEnd = 944962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void __ctor_b__36_0(global::Il2CppSystem.Object sender, ElapsedEventArgs args)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr___ctor_b__36_0_Private_Void_Object_ElapsedEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x06000342 RID: 834 RVA: 0x0001164C File Offset: 0x0000F84C
	[CallerCount(1)]
	[CachedScanResults(RefRangeStart = 944965, RefRangeEnd = 944966, XrefRangeStart = 944962, XrefRangeEnd = 944965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe bool _Update_g__CheckMarkerTreshold_397_0(double currentAudioTime)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		checked
		{
			IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref currentAudioTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.NativeMethodInfoPtr__Update_g__CheckMarkerTreshold_397_0_Private_Boolean_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}
	}

	// Token: 0x06000343 RID: 835 RVA: 0x000116B0 File Offset: 0x0000F8B0
	// Note: this type is marked as 'beforefieldinit'.
	static MidiSeqKaraoke()
	{
		Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "MidiSeqKaraoke");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr);
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<MusicInterface>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<VocalsInterface>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_bars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "bars");
		MidiSeqKaraoke.NativeFieldInfoPtr_pickupBarTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "pickupBarTimer");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<Id>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<Name>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_debug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "debug");
		MidiSeqKaraoke.NativeFieldInfoPtr_synchronizationContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "synchronizationContext");
		MidiSeqKaraoke.NativeFieldInfoPtr_playingDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "playingDelay");
		MidiSeqKaraoke.NativeFieldInfoPtr__playingDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "_playingDelay");
		MidiSeqKaraoke.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "_state");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<midiOut>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<midiThrough>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<musicClip>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<musicClipId>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<musicVolume>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<vocalsClip>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<vocalsClipId>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<vocalsVolume>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<speed>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<semitone>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<ticks>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<time>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<timelineStartTime>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<duration>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_eventsOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "eventsOffset");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<markerTimeThreshold>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<beat>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<beatCount>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<metronome>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<bar>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<barCount>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<pickUpBar>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<pickUpBarOnRepeat>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<forceTrackAsChannel>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<timeSignatureNumerator>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<timeSignatureDenominator>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<PPQN>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_PPQNMinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "PPQNMinValue");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<tempo>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<keyMajorMinor>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<keySharpsFlats>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<tracks>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<eventPos>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<endOfTrack>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<muteTrack>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<repeatBarSelection>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<startBar>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<endBar>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<initialized>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_MidiFile_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<MidiFile>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<MidiBytes>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr__timeSignatureDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "_timeSignatureDenominator");
		MidiSeqKaraoke.NativeFieldInfoPtr_barTmp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "barTmp");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTimeResolution");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTimeNumerator");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeRest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTimeRest");
		MidiSeqKaraoke.NativeFieldInfoPtr_pickUpBarCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "pickUpBarCounter");
		MidiSeqKaraoke.NativeFieldInfoPtr_onPickupBarBeginFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "onPickupBarBeginFired");
		MidiSeqKaraoke.NativeFieldInfoPtr_fractionalTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "fractionalTicks");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastTime");
		MidiSeqKaraoke.NativeFieldInfoPtr_dspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "dspTime");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastDspTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastDspTime");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastDeltaTime");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastDeltaTicks");
		MidiSeqKaraoke.NativeFieldInfoPtr_command = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "command");
		MidiSeqKaraoke.NativeFieldInfoPtr_midiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "midiEvent");
		MidiSeqKaraoke.NativeFieldInfoPtr_metaEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "metaEvent");
		MidiSeqKaraoke.NativeFieldInfoPtr_cancelUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "cancelUpdate");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTime");
		MidiSeqKaraoke.NativeFieldInfoPtr_periodResolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "periodResolution");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTicks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTicks");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<midiFinished>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<musicFinished>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<vocalsFinished>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeIterator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "deltaTimeIterator");
		MidiSeqKaraoke.NativeFieldInfoPtr_ShortMessageEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "ShortMessageEvent");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnInitialized");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnWord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnWord");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnWordFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnWordFinished");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnWordOffset");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffsetFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnWordOffsetFinished");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnSentence");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnVerse");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnFinished = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnFinished");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnPlay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnPlay");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnResume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnResume");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnStop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnStop");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnPause");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnRepeat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnRepeat");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnPickUpBar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnPickUpBar");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarBegin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnPickupBarBegin");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnPickupBarEnd");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnMidiLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnMidiLoaded");
		MidiSeqKaraoke.NativeFieldInfoPtr_OnTempoChange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "OnTempoChange");
		MidiSeqKaraoke.NativeFieldInfoPtr_data1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "data1");
		MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMinute = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "MicrosecondsPerMinute");
		MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "MicrosecondsPerSecond");
		MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMillisecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "MicrosecondsPerMillisecond");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<lyricTrack>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<wordPos>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<wordOffsetPos>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_WordText_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<words>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<wordTimeOffset>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<wordTimeFinishedOffset>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<forceSentences>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<forceSentenceNewLine>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<forceCommaNewLine>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<sentencePos>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_SentenceText_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<sentences>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<senteceTimeOffset>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<versePos>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_MidiText_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<verses>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<versetTimeOffset>k__BackingField");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastSpeed");
		MidiSeqKaraoke.NativeFieldInfoPtr_lastSemitone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "lastSemitone");
		MidiSeqKaraoke.NativeFieldInfoPtr_syncContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "syncContext");
		MidiSeqKaraoke.NativeFieldInfoPtr__time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "_time");
		MidiSeqKaraoke.NativeMethodInfoPtr_get_MusicInterface_Public_get_AudioSourceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663567);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_VocalsInterface_Public_get_AudioSourceWrapper_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663568);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetBeatCount_Private_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663569);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetBeat_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663570);
		MidiSeqKaraoke.NativeMethodInfoPtr_UpdateBars_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663571);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663572);
		MidiSeqKaraoke.NativeMethodInfoPtr_PickUpBar_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663573);
		MidiSeqKaraoke.NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663574);
		MidiSeqKaraoke.NativeMethodInfoPtr_Play_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663575);
		MidiSeqKaraoke.NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663576);
		MidiSeqKaraoke.NativeMethodInfoPtr_CancelPickUpBarCounting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663577);
		MidiSeqKaraoke.NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663578);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetVocals_Public_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663579);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663580);
		MidiSeqKaraoke.NativeMethodInfoPtr_ResetSequencer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663581);
		MidiSeqKaraoke.NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663582);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663583);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663584);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663585);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663586);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663587);
		MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663588);
		MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663589);
		MidiSeqKaraoke.NativeMethodInfoPtr__ctor_Public_Void_IAudioSource_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663590);
		MidiSeqKaraoke.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663591);
		MidiSeqKaraoke.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663592);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663593);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663594);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663595);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663596);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663597);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663598);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_music_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663599);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663600);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663601);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_musicClip_Private_set_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663602);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_musicClipId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663603);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663604);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663605);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663606);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_vocals_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663607);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_vocals_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663608);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsClip_Public_get_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663609);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsClip_Private_set_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663610);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsClipId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663611);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsClipId_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663612);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsVolume_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663613);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsVolume_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663614);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_speed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663615);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663616);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_semitone_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663617);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_semitone_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663618);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_ticks_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663619);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_ticks_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663620);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_time_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663621);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_time_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663622);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_timeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663623);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663624);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663625);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663626);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_duration_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663627);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_duration_Private_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663628);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_durationString_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663629);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetCumulativeTonesDuration_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663630);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663631);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663632);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_beat_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663633);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_beat_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663634);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663635);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_beatCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663636);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663637);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663638);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_bar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663639);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_bar_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663640);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_barCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663641);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_barCount_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663642);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663643);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663644);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663645);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663646);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663647);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663648);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663649);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_timeSignatureNumerator_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663650);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663651);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_timeSignatureDenominator_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663652);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663653);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663654);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_tempo_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663655);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_tempo_Private_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663656);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663657);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663658);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_keyMajorMinor_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663659);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663660);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_keySharpsFlats_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663661);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663662);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_tracks_Private_set_Void_List_1_IList_1_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663663);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663664);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_eventPos_Private_set_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663665);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663666);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_endOfTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663667);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663668);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_muteTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663669);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663670);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663671);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_startBar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663672);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663673);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_endBar_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663674);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663675);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663676);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_initialized_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663677);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_MidiFile_Private_get_MidiFile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663678);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_MidiFile_Private_set_Void_MidiFile_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663679);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_MidiBytes_Private_get_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663680);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_MidiBytes_Private_set_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663681);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663682);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_midiFinished_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663683);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663684);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_musicFinished_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663685);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663686);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_vocalsFinished_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663687);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663688);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663689);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663690);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663691);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663692);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663693);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663694);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663695);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663696);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663697);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663698);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663699);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663700);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663701);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663702);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663703);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663704);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663705);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663706);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663707);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663708);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663709);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663710);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663711);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663712);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663713);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663714);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663715);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663716);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663717);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663718);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663719);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663720);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663721);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663722);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663723);
		MidiSeqKaraoke.NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663724);
		MidiSeqKaraoke.NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663725);
		MidiSeqKaraoke.NativeMethodInfoPtr_CallEvents_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663726);
		MidiSeqKaraoke.NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663727);
		MidiSeqKaraoke.NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663728);
		MidiSeqKaraoke.NativeMethodInfoPtr_InitializeMidiFile_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663729);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetMusicSource_Public_Void_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663730);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetVocalsSource_Public_Void_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663731);
		MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663732);
		MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663733);
		MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663734);
		MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663735);
		MidiSeqKaraoke.NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663736);
		MidiSeqKaraoke.NativeMethodInfoPtr_InitializeCommon_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663737);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_lyricTrack_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663738);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_lyricTrack_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663739);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663740);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_wordPos_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663741);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663742);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_wordOffsetPos_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663743);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663744);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_words_Private_set_Void_List_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663745);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_wordTimeOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663746);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_wordTimeOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663747);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_wordTimeFinishedOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663748);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_wordTimeFinishedOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663749);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_forceSentences_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663750);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_forceSentences_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663751);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_forceSentenceNewLine_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663752);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_forceSentenceNewLine_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663753);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_forceCommaNewLine_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663754);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_forceCommaNewLine_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663755);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663756);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_sentencePos_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663757);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663758);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_sentences_Private_set_Void_List_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663759);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_senteceTimeOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663760);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_senteceTimeOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663761);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_versePos_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663762);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_versePos_Private_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663763);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663764);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_verses_Private_set_Void_List_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663765);
		MidiSeqKaraoke.NativeMethodInfoPtr_get_versetTimeOffset_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663766);
		MidiSeqKaraoke.NativeMethodInfoPtr_set_versetTimeOffset_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663767);
		MidiSeqKaraoke.NativeMethodInfoPtr_SetSyncContext_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663768);
		MidiSeqKaraoke.NativeMethodInfoPtr_DSPTime_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663769);
		MidiSeqKaraoke.NativeMethodInfoPtr_Update_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663770);
		MidiSeqKaraoke.NativeMethodInfoPtr_UpdateTime_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663771);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Private_Int32_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663772);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetNextBarFromAbsoluteTicks_Private_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663773);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetPrevBarFromAbsoluteTicks_Private_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663774);
		MidiSeqKaraoke.NativeMethodInfoPtr_GetCurrentBarFromAbsoluteTicks_Private_Int32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663775);
		MidiSeqKaraoke.NativeMethodInfoPtr___ctor_b__36_0_Private_Void_Object_ElapsedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663776);
		MidiSeqKaraoke.NativeMethodInfoPtr__Update_g__CheckMarkerTreshold_397_0_Private_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, 100663777);
	}

	// Token: 0x06000344 RID: 836 RVA: 0x000024BB File Offset: 0x000006BB
	public MidiSeqKaraoke(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x170000AD RID: 173
	// (get) Token: 0x06000345 RID: 837 RVA: 0x00013094 File Offset: 0x00011294
	// (set) Token: 0x06000346 RID: 838 RVA: 0x000130C8 File Offset: 0x000112C8
	public unsafe MidiSeqKaraoke.AudioSourceWrapper field_Private_AudioSourceWrapper_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke.AudioSourceWrapper>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x06000347 RID: 839 RVA: 0x000130F0 File Offset: 0x000112F0
	// (set) Token: 0x06000348 RID: 840 RVA: 0x00013124 File Offset: 0x00011324
	public unsafe MidiSeqKaraoke.AudioSourceWrapper field_Private_AudioSourceWrapper_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke.AudioSourceWrapper>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioSourceWrapper_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000AF RID: 175
	// (get) Token: 0x06000349 RID: 841 RVA: 0x0001314C File Offset: 0x0001134C
	// (set) Token: 0x0600034A RID: 842 RVA: 0x00013180 File Offset: 0x00011380
	public unsafe List<MidiSeqKaraoke.Bar> bars
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_bars);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.Bar>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_bars), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600034B RID: 843 RVA: 0x000131A8 File Offset: 0x000113A8
	// (set) Token: 0x0600034C RID: 844 RVA: 0x000131DC File Offset: 0x000113DC
	public unsafe Timer pickupBarTimer
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_pickupBarTimer);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Timer>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_pickupBarTimer), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x0600034D RID: 845 RVA: 0x00013204 File Offset: 0x00011404
	// (set) Token: 0x0600034E RID: 846 RVA: 0x0001322D File Offset: 0x0001142D
	public unsafe string field_Private_String_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_0);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x0600034F RID: 847 RVA: 0x00013254 File Offset: 0x00011454
	// (set) Token: 0x06000350 RID: 848 RVA: 0x0001327D File Offset: 0x0001147D
	public unsafe string field_Private_String_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_1);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_1), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000351 RID: 849 RVA: 0x000132A4 File Offset: 0x000114A4
	// (set) Token: 0x06000352 RID: 850 RVA: 0x000132CC File Offset: 0x000114CC
	public unsafe bool debug
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_debug);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_debug)) = value;
		}
	}

	// Token: 0x170000B4 RID: 180
	// (get) Token: 0x06000353 RID: 851 RVA: 0x000132F0 File Offset: 0x000114F0
	// (set) Token: 0x06000354 RID: 852 RVA: 0x00013318 File Offset: 0x00011518
	public unsafe MidiSeqKaraoke.SynchronizationContext synchronizationContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_synchronizationContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_synchronizationContext)) = value;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x06000355 RID: 853 RVA: 0x0001333C File Offset: 0x0001153C
	// (set) Token: 0x06000356 RID: 854 RVA: 0x00013364 File Offset: 0x00011564
	public unsafe float playingDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_playingDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_playingDelay)) = value;
		}
	}

	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x06000357 RID: 855 RVA: 0x00013388 File Offset: 0x00011588
	// (set) Token: 0x06000358 RID: 856 RVA: 0x000133B0 File Offset: 0x000115B0
	public unsafe float _playingDelay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__playingDelay);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__playingDelay)) = value;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x06000359 RID: 857 RVA: 0x000133D4 File Offset: 0x000115D4
	// (set) Token: 0x0600035A RID: 858 RVA: 0x000133FC File Offset: 0x000115FC
	public unsafe MidiSeqStates _state
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__state);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__state)) = value;
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x0600035B RID: 859 RVA: 0x00013420 File Offset: 0x00011620
	// (set) Token: 0x0600035C RID: 860 RVA: 0x00013448 File Offset: 0x00011648
	public unsafe bool field_Private_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
		}
	}

	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x0600035D RID: 861 RVA: 0x0001346C File Offset: 0x0001166C
	// (set) Token: 0x0600035E RID: 862 RVA: 0x00013494 File Offset: 0x00011694
	public unsafe bool field_Private_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
		}
	}

	// Token: 0x170000BA RID: 186
	// (get) Token: 0x0600035F RID: 863 RVA: 0x000134B8 File Offset: 0x000116B8
	// (set) Token: 0x06000360 RID: 864 RVA: 0x000134EC File Offset: 0x000116EC
	public unsafe AudioClip field_Private_AudioClip_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000BB RID: 187
	// (get) Token: 0x06000361 RID: 865 RVA: 0x00013514 File Offset: 0x00011714
	// (set) Token: 0x06000362 RID: 866 RVA: 0x0001353D File Offset: 0x0001173D
	public unsafe string field_Private_String_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_2);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_2), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000BC RID: 188
	// (get) Token: 0x06000363 RID: 867 RVA: 0x00013564 File Offset: 0x00011764
	// (set) Token: 0x06000364 RID: 868 RVA: 0x0001358C File Offset: 0x0001178C
	public unsafe float field_Private_Single_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_0)) = value;
		}
	}

	// Token: 0x170000BD RID: 189
	// (get) Token: 0x06000365 RID: 869 RVA: 0x000135B0 File Offset: 0x000117B0
	// (set) Token: 0x06000366 RID: 870 RVA: 0x000135E4 File Offset: 0x000117E4
	public unsafe AudioClip field_Private_AudioClip_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClip>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_AudioClip_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000BE RID: 190
	// (get) Token: 0x06000367 RID: 871 RVA: 0x0001360C File Offset: 0x0001180C
	// (set) Token: 0x06000368 RID: 872 RVA: 0x00013635 File Offset: 0x00011835
	public unsafe string field_Private_String_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_3);
			return IL2CPP.Il2CppStringToManaged(*intPtr);
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_String_3), IL2CPP.ManagedStringToIl2Cpp(value));
		}
	}

	// Token: 0x170000BF RID: 191
	// (get) Token: 0x06000369 RID: 873 RVA: 0x0001365C File Offset: 0x0001185C
	// (set) Token: 0x0600036A RID: 874 RVA: 0x00013684 File Offset: 0x00011884
	public unsafe float field_Private_Single_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_1)) = value;
		}
	}

	// Token: 0x170000C0 RID: 192
	// (get) Token: 0x0600036B RID: 875 RVA: 0x000136A8 File Offset: 0x000118A8
	// (set) Token: 0x0600036C RID: 876 RVA: 0x000136D0 File Offset: 0x000118D0
	public unsafe float field_Private_Single_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_2)) = value;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x0600036D RID: 877 RVA: 0x000136F4 File Offset: 0x000118F4
	// (set) Token: 0x0600036E RID: 878 RVA: 0x0001371C File Offset: 0x0001191C
	public unsafe int field_Private_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
		}
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x0600036F RID: 879 RVA: 0x00013740 File Offset: 0x00011940
	// (set) Token: 0x06000370 RID: 880 RVA: 0x00013768 File Offset: 0x00011968
	public unsafe double field_Private_Double_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_0);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_0)) = value;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x06000371 RID: 881 RVA: 0x0001378C File Offset: 0x0001198C
	// (set) Token: 0x06000372 RID: 882 RVA: 0x000137B4 File Offset: 0x000119B4
	public unsafe double field_Private_Double_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_1)) = value;
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x06000373 RID: 883 RVA: 0x000137D8 File Offset: 0x000119D8
	// (set) Token: 0x06000374 RID: 884 RVA: 0x00013800 File Offset: 0x00011A00
	public unsafe double field_Private_Double_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_2)) = value;
		}
	}

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x06000375 RID: 885 RVA: 0x00013824 File Offset: 0x00011A24
	// (set) Token: 0x06000376 RID: 886 RVA: 0x0001384C File Offset: 0x00011A4C
	public unsafe double field_Private_Double_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_3)) = value;
		}
	}

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x06000377 RID: 887 RVA: 0x00013870 File Offset: 0x00011A70
	// (set) Token: 0x06000378 RID: 888 RVA: 0x00013898 File Offset: 0x00011A98
	public unsafe float eventsOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_eventsOffset);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_eventsOffset)) = value;
		}
	}

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x06000379 RID: 889 RVA: 0x000138BC File Offset: 0x00011ABC
	// (set) Token: 0x0600037A RID: 890 RVA: 0x000138E4 File Offset: 0x00011AE4
	public unsafe double field_Private_Double_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Double_4)) = value;
		}
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x0600037B RID: 891 RVA: 0x00013908 File Offset: 0x00011B08
	// (set) Token: 0x0600037C RID: 892 RVA: 0x00013930 File Offset: 0x00011B30
	public unsafe int field_Private_Int32_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
		}
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x0600037D RID: 893 RVA: 0x00013954 File Offset: 0x00011B54
	// (set) Token: 0x0600037E RID: 894 RVA: 0x0001397C File Offset: 0x00011B7C
	public unsafe int field_Private_Int32_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_2)) = value;
		}
	}

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x0600037F RID: 895 RVA: 0x000139A0 File Offset: 0x00011BA0
	// (set) Token: 0x06000380 RID: 896 RVA: 0x000139C8 File Offset: 0x00011BC8
	public unsafe bool field_Private_Boolean_2
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_2);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_2)) = value;
		}
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000381 RID: 897 RVA: 0x000139EC File Offset: 0x00011BEC
	// (set) Token: 0x06000382 RID: 898 RVA: 0x00013A14 File Offset: 0x00011C14
	public unsafe int field_Private_Int32_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_3)) = value;
		}
	}

	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000383 RID: 899 RVA: 0x00013A38 File Offset: 0x00011C38
	// (set) Token: 0x06000384 RID: 900 RVA: 0x00013A60 File Offset: 0x00011C60
	public unsafe int field_Private_Int32_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_4)) = value;
		}
	}

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000385 RID: 901 RVA: 0x00013A84 File Offset: 0x00011C84
	// (set) Token: 0x06000386 RID: 902 RVA: 0x00013AAC File Offset: 0x00011CAC
	public unsafe bool field_Private_Boolean_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_3)) = value;
		}
	}

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000387 RID: 903 RVA: 0x00013AD0 File Offset: 0x00011CD0
	// (set) Token: 0x06000388 RID: 904 RVA: 0x00013AF8 File Offset: 0x00011CF8
	public unsafe bool field_Private_Boolean_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_4)) = value;
		}
	}

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000389 RID: 905 RVA: 0x00013B1C File Offset: 0x00011D1C
	// (set) Token: 0x0600038A RID: 906 RVA: 0x00013B44 File Offset: 0x00011D44
	public unsafe bool field_Private_Boolean_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_5)) = value;
		}
	}

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x0600038B RID: 907 RVA: 0x00013B68 File Offset: 0x00011D68
	// (set) Token: 0x0600038C RID: 908 RVA: 0x00013B90 File Offset: 0x00011D90
	public unsafe int field_Private_Int32_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_5)) = value;
		}
	}

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x0600038D RID: 909 RVA: 0x00013BB4 File Offset: 0x00011DB4
	// (set) Token: 0x0600038E RID: 910 RVA: 0x00013BDC File Offset: 0x00011DDC
	public unsafe int field_Private_Int32_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_6)) = value;
		}
	}

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x0600038F RID: 911 RVA: 0x00013C00 File Offset: 0x00011E00
	// (set) Token: 0x06000390 RID: 912 RVA: 0x00013C28 File Offset: 0x00011E28
	public unsafe int field_Private_Int32_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_7)) = value;
		}
	}

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x06000391 RID: 913 RVA: 0x00013C4C File Offset: 0x00011E4C
	// (set) Token: 0x06000392 RID: 914 RVA: 0x00013C74 File Offset: 0x00011E74
	public unsafe int PPQNMinValue
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_PPQNMinValue);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_PPQNMinValue)) = value;
		}
	}

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000393 RID: 915 RVA: 0x00013C98 File Offset: 0x00011E98
	// (set) Token: 0x06000394 RID: 916 RVA: 0x00013CC0 File Offset: 0x00011EC0
	public unsafe float field_Private_Single_3
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_3);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_3)) = value;
		}
	}

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000395 RID: 917 RVA: 0x00013CE4 File Offset: 0x00011EE4
	// (set) Token: 0x06000396 RID: 918 RVA: 0x00013D0C File Offset: 0x00011F0C
	public unsafe int field_Private_Int32_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_8)) = value;
		}
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000397 RID: 919 RVA: 0x00013D30 File Offset: 0x00011F30
	// (set) Token: 0x06000398 RID: 920 RVA: 0x00013D58 File Offset: 0x00011F58
	public unsafe int field_Private_Int32_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_9)) = value;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000399 RID: 921 RVA: 0x00013D7C File Offset: 0x00011F7C
	// (set) Token: 0x0600039A RID: 922 RVA: 0x00013DB0 File Offset: 0x00011FB0
	public unsafe List<IList<MidiEvent>> field_Private_List_1_IList_1_MidiEvent_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_IList_1_MidiEvent_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IList<MidiEvent>>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_IList_1_MidiEvent_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x0600039B RID: 923 RVA: 0x00013DD8 File Offset: 0x00011FD8
	// (set) Token: 0x0600039C RID: 924 RVA: 0x00013E0C File Offset: 0x0001200C
	public unsafe Il2CppStructArray<int> field_Private_Il2CppStructArray_1_Int32_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x0600039D RID: 925 RVA: 0x00013E34 File Offset: 0x00012034
	// (set) Token: 0x0600039E RID: 926 RVA: 0x00013E68 File Offset: 0x00012068
	public unsafe Il2CppStructArray<bool> field_Private_Il2CppStructArray_1_Boolean_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600039F RID: 927 RVA: 0x00013E90 File Offset: 0x00012090
	// (set) Token: 0x060003A0 RID: 928 RVA: 0x00013EC4 File Offset: 0x000120C4
	public unsafe Il2CppStructArray<bool> field_Private_Il2CppStructArray_1_Boolean_1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x060003A1 RID: 929 RVA: 0x00013EEC File Offset: 0x000120EC
	// (set) Token: 0x060003A2 RID: 930 RVA: 0x00013F14 File Offset: 0x00012114
	public unsafe bool field_Private_Boolean_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_6)) = value;
		}
	}

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x060003A3 RID: 931 RVA: 0x00013F38 File Offset: 0x00012138
	// (set) Token: 0x060003A4 RID: 932 RVA: 0x00013F60 File Offset: 0x00012160
	public unsafe int field_Private_Int32_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_10)) = value;
		}
	}

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x060003A5 RID: 933 RVA: 0x00013F84 File Offset: 0x00012184
	// (set) Token: 0x060003A6 RID: 934 RVA: 0x00013FAC File Offset: 0x000121AC
	public unsafe int field_Private_Int32_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_11)) = value;
		}
	}

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x060003A7 RID: 935 RVA: 0x00013FD0 File Offset: 0x000121D0
	// (set) Token: 0x060003A8 RID: 936 RVA: 0x00013FF8 File Offset: 0x000121F8
	public unsafe bool field_Private_Boolean_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_7)) = value;
		}
	}

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x060003A9 RID: 937 RVA: 0x0001401C File Offset: 0x0001221C
	// (set) Token: 0x060003AA RID: 938 RVA: 0x00014050 File Offset: 0x00012250
	public unsafe MidiFile field_Private_MidiFile_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_MidiFile_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiFile>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_MidiFile_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x060003AB RID: 939 RVA: 0x00014078 File Offset: 0x00012278
	// (set) Token: 0x060003AC RID: 940 RVA: 0x000140AC File Offset: 0x000122AC
	public unsafe Il2CppStructArray<byte> field_Private_Il2CppStructArray_1_Byte_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x060003AD RID: 941 RVA: 0x000140D4 File Offset: 0x000122D4
	// (set) Token: 0x060003AE RID: 942 RVA: 0x000140FC File Offset: 0x000122FC
	public unsafe int _timeSignatureDenominator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__timeSignatureDenominator);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__timeSignatureDenominator)) = value;
		}
	}

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x060003AF RID: 943 RVA: 0x00014120 File Offset: 0x00012320
	// (set) Token: 0x060003B0 RID: 944 RVA: 0x00014148 File Offset: 0x00012348
	public unsafe int barTmp
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_barTmp);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_barTmp)) = value;
		}
	}

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x060003B1 RID: 945 RVA: 0x0001416C File Offset: 0x0001236C
	// (set) Token: 0x060003B2 RID: 946 RVA: 0x00014194 File Offset: 0x00012394
	public unsafe float deltaTimeResolution
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeResolution);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeResolution)) = value;
		}
	}

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x060003B3 RID: 947 RVA: 0x000141B8 File Offset: 0x000123B8
	// (set) Token: 0x060003B4 RID: 948 RVA: 0x000141E0 File Offset: 0x000123E0
	public unsafe double deltaTimeNumerator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeNumerator);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeNumerator)) = value;
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x060003B5 RID: 949 RVA: 0x00014204 File Offset: 0x00012404
	// (set) Token: 0x060003B6 RID: 950 RVA: 0x0001422C File Offset: 0x0001242C
	public unsafe double deltaTimeRest
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeRest);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeRest)) = value;
		}
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x060003B7 RID: 951 RVA: 0x00014250 File Offset: 0x00012450
	// (set) Token: 0x060003B8 RID: 952 RVA: 0x00014278 File Offset: 0x00012478
	public unsafe int pickUpBarCounter
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_pickUpBarCounter);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_pickUpBarCounter)) = value;
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x060003B9 RID: 953 RVA: 0x0001429C File Offset: 0x0001249C
	// (set) Token: 0x060003BA RID: 954 RVA: 0x000142C4 File Offset: 0x000124C4
	public unsafe bool onPickupBarBeginFired
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_onPickupBarBeginFired);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_onPickupBarBeginFired)) = value;
		}
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x060003BB RID: 955 RVA: 0x000142E8 File Offset: 0x000124E8
	// (set) Token: 0x060003BC RID: 956 RVA: 0x00014310 File Offset: 0x00012510
	public unsafe double fractionalTicks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_fractionalTicks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_fractionalTicks)) = value;
		}
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x060003BD RID: 957 RVA: 0x00014334 File Offset: 0x00012534
	// (set) Token: 0x060003BE RID: 958 RVA: 0x0001435C File Offset: 0x0001255C
	public unsafe double lastTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastTime)) = value;
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x060003BF RID: 959 RVA: 0x00014380 File Offset: 0x00012580
	// (set) Token: 0x060003C0 RID: 960 RVA: 0x000143A8 File Offset: 0x000125A8
	public unsafe double dspTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_dspTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_dspTime)) = value;
		}
	}

	// Token: 0x170000EB RID: 235
	// (get) Token: 0x060003C1 RID: 961 RVA: 0x000143CC File Offset: 0x000125CC
	// (set) Token: 0x060003C2 RID: 962 RVA: 0x000143F4 File Offset: 0x000125F4
	public unsafe double lastDspTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDspTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDspTime)) = value;
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x060003C3 RID: 963 RVA: 0x00014418 File Offset: 0x00012618
	// (set) Token: 0x060003C4 RID: 964 RVA: 0x00014440 File Offset: 0x00012640
	public unsafe double lastDeltaTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTime)) = value;
		}
	}

	// Token: 0x170000ED RID: 237
	// (get) Token: 0x060003C5 RID: 965 RVA: 0x00014464 File Offset: 0x00012664
	// (set) Token: 0x060003C6 RID: 966 RVA: 0x0001448C File Offset: 0x0001268C
	public unsafe double lastDeltaTicks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTicks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastDeltaTicks)) = value;
		}
	}

	// Token: 0x170000EE RID: 238
	// (get) Token: 0x060003C7 RID: 967 RVA: 0x000144B0 File Offset: 0x000126B0
	// (set) Token: 0x060003C8 RID: 968 RVA: 0x000144D8 File Offset: 0x000126D8
	public unsafe MidiCommandCode command
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_command);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_command)) = value;
		}
	}

	// Token: 0x170000EF RID: 239
	// (get) Token: 0x060003C9 RID: 969 RVA: 0x000144FC File Offset: 0x000126FC
	// (set) Token: 0x060003CA RID: 970 RVA: 0x00014530 File Offset: 0x00012730
	public unsafe MidiEvent midiEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_midiEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvent>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_midiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x060003CB RID: 971 RVA: 0x00014558 File Offset: 0x00012758
	// (set) Token: 0x060003CC RID: 972 RVA: 0x0001458C File Offset: 0x0001278C
	public unsafe MetaEvent metaEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_metaEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaEvent>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_metaEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x060003CD RID: 973 RVA: 0x000145B4 File Offset: 0x000127B4
	// (set) Token: 0x060003CE RID: 974 RVA: 0x000145DC File Offset: 0x000127DC
	public unsafe bool cancelUpdate
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_cancelUpdate);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_cancelUpdate)) = value;
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x060003CF RID: 975 RVA: 0x00014600 File Offset: 0x00012800
	// (set) Token: 0x060003D0 RID: 976 RVA: 0x00014628 File Offset: 0x00012828
	public unsafe double deltaTime
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTime);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTime)) = value;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x060003D1 RID: 977 RVA: 0x0001464C File Offset: 0x0001284C
	// (set) Token: 0x060003D2 RID: 978 RVA: 0x00014674 File Offset: 0x00012874
	public unsafe double periodResolution
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_periodResolution);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_periodResolution)) = value;
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x060003D3 RID: 979 RVA: 0x00014698 File Offset: 0x00012898
	// (set) Token: 0x060003D4 RID: 980 RVA: 0x000146C0 File Offset: 0x000128C0
	public unsafe double deltaTicks
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTicks);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTicks)) = value;
		}
	}

	// Token: 0x170000F5 RID: 245
	// (get) Token: 0x060003D5 RID: 981 RVA: 0x000146E4 File Offset: 0x000128E4
	// (set) Token: 0x060003D6 RID: 982 RVA: 0x0001470C File Offset: 0x0001290C
	public unsafe bool field_Private_Boolean_8
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_8);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_8)) = value;
		}
	}

	// Token: 0x170000F6 RID: 246
	// (get) Token: 0x060003D7 RID: 983 RVA: 0x00014730 File Offset: 0x00012930
	// (set) Token: 0x060003D8 RID: 984 RVA: 0x00014758 File Offset: 0x00012958
	public unsafe bool field_Private_Boolean_9
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_9);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_9)) = value;
		}
	}

	// Token: 0x170000F7 RID: 247
	// (get) Token: 0x060003D9 RID: 985 RVA: 0x0001477C File Offset: 0x0001297C
	// (set) Token: 0x060003DA RID: 986 RVA: 0x000147A4 File Offset: 0x000129A4
	public unsafe bool field_Private_Boolean_10
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_10);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_10)) = value;
		}
	}

	// Token: 0x170000F8 RID: 248
	// (get) Token: 0x060003DB RID: 987 RVA: 0x000147C8 File Offset: 0x000129C8
	// (set) Token: 0x060003DC RID: 988 RVA: 0x000147F0 File Offset: 0x000129F0
	public unsafe int deltaTimeIterator
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeIterator);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_deltaTimeIterator)) = value;
		}
	}

	// Token: 0x170000F9 RID: 249
	// (get) Token: 0x060003DD RID: 989 RVA: 0x00014814 File Offset: 0x00012A14
	// (set) Token: 0x060003DE RID: 990 RVA: 0x00014848 File Offset: 0x00012A48
	public unsafe ShortMessageEventHandler ShortMessageEvent
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_ShortMessageEvent);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<ShortMessageEventHandler>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_ShortMessageEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FA RID: 250
	// (get) Token: 0x060003DF RID: 991 RVA: 0x00014870 File Offset: 0x00012A70
	// (set) Token: 0x060003E0 RID: 992 RVA: 0x000148A4 File Offset: 0x00012AA4
	public unsafe Action OnInitialized
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnInitialized);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnInitialized), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x060003E1 RID: 993 RVA: 0x000148CC File Offset: 0x00012ACC
	// (set) Token: 0x060003E2 RID: 994 RVA: 0x00014900 File Offset: 0x00012B00
	public unsafe Action<MidiSeqKaraoke.WordText> OnWord
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWord);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWord), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x060003E3 RID: 995 RVA: 0x00014928 File Offset: 0x00012B28
	// (set) Token: 0x060003E4 RID: 996 RVA: 0x0001495C File Offset: 0x00012B5C
	public unsafe Action OnWordFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x060003E5 RID: 997 RVA: 0x00014984 File Offset: 0x00012B84
	// (set) Token: 0x060003E6 RID: 998 RVA: 0x000149B8 File Offset: 0x00012BB8
	public unsafe Action<MidiSeqKaraoke.WordText> OnWordOffset
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffset);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffset), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x060003E7 RID: 999 RVA: 0x000149E0 File Offset: 0x00012BE0
	// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00014A14 File Offset: 0x00012C14
	public unsafe Action OnWordOffsetFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffsetFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnWordOffsetFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00014A3C File Offset: 0x00012C3C
	// (set) Token: 0x060003EA RID: 1002 RVA: 0x00014A70 File Offset: 0x00012C70
	public unsafe Action<MidiSeqKaraoke.SentenceText> OnSentence
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnSentence);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.SentenceText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnSentence), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000100 RID: 256
	// (get) Token: 0x060003EB RID: 1003 RVA: 0x00014A98 File Offset: 0x00012C98
	// (set) Token: 0x060003EC RID: 1004 RVA: 0x00014ACC File Offset: 0x00012CCC
	public unsafe Action<MidiSeqKaraoke.MidiText> OnVerse
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnVerse);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MidiSeqKaraoke.MidiText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnVerse), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000101 RID: 257
	// (get) Token: 0x060003ED RID: 1005 RVA: 0x00014AF4 File Offset: 0x00012CF4
	// (set) Token: 0x060003EE RID: 1006 RVA: 0x00014B28 File Offset: 0x00012D28
	public unsafe Action OnFinished
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnFinished);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnFinished), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000102 RID: 258
	// (get) Token: 0x060003EF RID: 1007 RVA: 0x00014B50 File Offset: 0x00012D50
	// (set) Token: 0x060003F0 RID: 1008 RVA: 0x00014B84 File Offset: 0x00012D84
	public unsafe Action OnPlay
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPlay);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPlay), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000103 RID: 259
	// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00014BAC File Offset: 0x00012DAC
	// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00014BE0 File Offset: 0x00012DE0
	public unsafe Action OnResume
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnResume);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnResume), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000104 RID: 260
	// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00014C08 File Offset: 0x00012E08
	// (set) Token: 0x060003F4 RID: 1012 RVA: 0x00014C3C File Offset: 0x00012E3C
	public unsafe Action OnStop
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnStop);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnStop), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000105 RID: 261
	// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00014C64 File Offset: 0x00012E64
	// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00014C98 File Offset: 0x00012E98
	public unsafe Action OnPause
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPause);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPause), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000106 RID: 262
	// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00014CC0 File Offset: 0x00012EC0
	// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00014CF4 File Offset: 0x00012EF4
	public unsafe Action<int> OnRepeat
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnRepeat);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnRepeat), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000107 RID: 263
	// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00014D1C File Offset: 0x00012F1C
	// (set) Token: 0x060003FA RID: 1018 RVA: 0x00014D50 File Offset: 0x00012F50
	public unsafe Action<int> OnPickUpBar
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickUpBar);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickUpBar), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000108 RID: 264
	// (get) Token: 0x060003FB RID: 1019 RVA: 0x00014D78 File Offset: 0x00012F78
	// (set) Token: 0x060003FC RID: 1020 RVA: 0x00014DAC File Offset: 0x00012FAC
	public unsafe Action<int> OnPickupBarBegin
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarBegin);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarBegin), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000109 RID: 265
	// (get) Token: 0x060003FD RID: 1021 RVA: 0x00014DD4 File Offset: 0x00012FD4
	// (set) Token: 0x060003FE RID: 1022 RVA: 0x00014E08 File Offset: 0x00013008
	public unsafe Action OnPickupBarEnd
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarEnd);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnPickupBarEnd), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700010A RID: 266
	// (get) Token: 0x060003FF RID: 1023 RVA: 0x00014E30 File Offset: 0x00013030
	// (set) Token: 0x06000400 RID: 1024 RVA: 0x00014E64 File Offset: 0x00013064
	public unsafe Action OnMidiLoaded
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnMidiLoaded);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnMidiLoaded), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700010B RID: 267
	// (get) Token: 0x06000401 RID: 1025 RVA: 0x00014E8C File Offset: 0x0001308C
	// (set) Token: 0x06000402 RID: 1026 RVA: 0x00014EC0 File Offset: 0x000130C0
	public unsafe Action<float> OnTempoChange
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnTempoChange);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_OnTempoChange), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700010C RID: 268
	// (get) Token: 0x06000403 RID: 1027 RVA: 0x00014EE8 File Offset: 0x000130E8
	// (set) Token: 0x06000404 RID: 1028 RVA: 0x00014F10 File Offset: 0x00013110
	public unsafe int data1
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_data1);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_data1)) = value;
		}
	}

	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06000405 RID: 1029 RVA: 0x00014F34 File Offset: 0x00013134
	// (set) Token: 0x06000406 RID: 1030 RVA: 0x00014F52 File Offset: 0x00013152
	public unsafe static int MicrosecondsPerMinute
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMinute, (void*)(&value));
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06000407 RID: 1031 RVA: 0x00014F64 File Offset: 0x00013164
	// (set) Token: 0x06000408 RID: 1032 RVA: 0x00014F82 File Offset: 0x00013182
	public unsafe static int MicrosecondsPerSecond
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerSecond, (void*)(&value));
		}
	}

	// Token: 0x1700010F RID: 271
	// (get) Token: 0x06000409 RID: 1033 RVA: 0x00014F94 File Offset: 0x00013194
	// (set) Token: 0x0600040A RID: 1034 RVA: 0x00014FB2 File Offset: 0x000131B2
	public unsafe static int MicrosecondsPerMillisecond
	{
		get
		{
			int num;
			IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&num));
			return num;
		}
		set
		{
			IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.NativeFieldInfoPtr_MicrosecondsPerMillisecond, (void*)(&value));
		}
	}

	// Token: 0x17000110 RID: 272
	// (get) Token: 0x0600040B RID: 1035 RVA: 0x00014FC4 File Offset: 0x000131C4
	// (set) Token: 0x0600040C RID: 1036 RVA: 0x00014FEC File Offset: 0x000131EC
	public unsafe int field_Private_Int32_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_12)) = value;
		}
	}

	// Token: 0x17000111 RID: 273
	// (get) Token: 0x0600040D RID: 1037 RVA: 0x00015010 File Offset: 0x00013210
	// (set) Token: 0x0600040E RID: 1038 RVA: 0x00015038 File Offset: 0x00013238
	public unsafe int field_Private_Int32_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_13)) = value;
		}
	}

	// Token: 0x17000112 RID: 274
	// (get) Token: 0x0600040F RID: 1039 RVA: 0x0001505C File Offset: 0x0001325C
	// (set) Token: 0x06000410 RID: 1040 RVA: 0x00015084 File Offset: 0x00013284
	public unsafe int field_Private_Int32_14
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_14);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_14)) = value;
		}
	}

	// Token: 0x17000113 RID: 275
	// (get) Token: 0x06000411 RID: 1041 RVA: 0x000150A8 File Offset: 0x000132A8
	// (set) Token: 0x06000412 RID: 1042 RVA: 0x000150DC File Offset: 0x000132DC
	public unsafe List<MidiSeqKaraoke.WordText> field_Private_List_1_WordText_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_WordText_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.WordText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_WordText_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000114 RID: 276
	// (get) Token: 0x06000413 RID: 1043 RVA: 0x00015104 File Offset: 0x00013304
	// (set) Token: 0x06000414 RID: 1044 RVA: 0x0001512C File Offset: 0x0001332C
	public unsafe float field_Private_Single_4
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_4);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_4)) = value;
		}
	}

	// Token: 0x17000115 RID: 277
	// (get) Token: 0x06000415 RID: 1045 RVA: 0x00015150 File Offset: 0x00013350
	// (set) Token: 0x06000416 RID: 1046 RVA: 0x00015178 File Offset: 0x00013378
	public unsafe float field_Private_Single_5
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_5);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_5)) = value;
		}
	}

	// Token: 0x17000116 RID: 278
	// (get) Token: 0x06000417 RID: 1047 RVA: 0x0001519C File Offset: 0x0001339C
	// (set) Token: 0x06000418 RID: 1048 RVA: 0x000151C4 File Offset: 0x000133C4
	public unsafe bool field_Private_Boolean_11
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_11);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_11)) = value;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x06000419 RID: 1049 RVA: 0x000151E8 File Offset: 0x000133E8
	// (set) Token: 0x0600041A RID: 1050 RVA: 0x00015210 File Offset: 0x00013410
	public unsafe bool field_Private_Boolean_12
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_12);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_12)) = value;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x0600041B RID: 1051 RVA: 0x00015234 File Offset: 0x00013434
	// (set) Token: 0x0600041C RID: 1052 RVA: 0x0001525C File Offset: 0x0001345C
	public unsafe bool field_Private_Boolean_13
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_13);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Boolean_13)) = value;
		}
	}

	// Token: 0x17000119 RID: 281
	// (get) Token: 0x0600041D RID: 1053 RVA: 0x00015280 File Offset: 0x00013480
	// (set) Token: 0x0600041E RID: 1054 RVA: 0x000152A8 File Offset: 0x000134A8
	public unsafe int field_Private_Int32_15
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_15);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_15)) = value;
		}
	}

	// Token: 0x1700011A RID: 282
	// (get) Token: 0x0600041F RID: 1055 RVA: 0x000152CC File Offset: 0x000134CC
	// (set) Token: 0x06000420 RID: 1056 RVA: 0x00015300 File Offset: 0x00013500
	public unsafe List<MidiSeqKaraoke.SentenceText> field_Private_List_1_SentenceText_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_SentenceText_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.SentenceText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_SentenceText_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000421 RID: 1057 RVA: 0x00015328 File Offset: 0x00013528
	// (set) Token: 0x06000422 RID: 1058 RVA: 0x00015350 File Offset: 0x00013550
	public unsafe float field_Private_Single_6
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_6);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_6)) = value;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000423 RID: 1059 RVA: 0x00015374 File Offset: 0x00013574
	// (set) Token: 0x06000424 RID: 1060 RVA: 0x0001539C File Offset: 0x0001359C
	public unsafe int field_Private_Int32_16
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_16);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Int32_16)) = value;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000425 RID: 1061 RVA: 0x000153C0 File Offset: 0x000135C0
	// (set) Token: 0x06000426 RID: 1062 RVA: 0x000153F4 File Offset: 0x000135F4
	public unsafe List<MidiSeqKaraoke.MidiText> field_Private_List_1_MidiText_0
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_MidiText_0);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MidiSeqKaraoke.MidiText>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_List_1_MidiText_0), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000427 RID: 1063 RVA: 0x0001541C File Offset: 0x0001361C
	// (set) Token: 0x06000428 RID: 1064 RVA: 0x00015444 File Offset: 0x00013644
	public unsafe float field_Private_Single_7
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_7);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_field_Private_Single_7)) = value;
		}
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000429 RID: 1065 RVA: 0x00015468 File Offset: 0x00013668
	// (set) Token: 0x0600042A RID: 1066 RVA: 0x00015490 File Offset: 0x00013690
	public unsafe float lastSpeed
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastSpeed);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastSpeed)) = value;
		}
	}

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x0600042B RID: 1067 RVA: 0x000154B4 File Offset: 0x000136B4
	// (set) Token: 0x0600042C RID: 1068 RVA: 0x000154DC File Offset: 0x000136DC
	public unsafe int lastSemitone
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastSemitone);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_lastSemitone)) = value;
		}
	}

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x0600042D RID: 1069 RVA: 0x00015500 File Offset: 0x00013700
	// (set) Token: 0x0600042E RID: 1070 RVA: 0x00015528 File Offset: 0x00013728
	public unsafe MidiSeqKaraoke.SynchronizationContext syncContext
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_syncContext);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr_syncContext)) = value;
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x0600042F RID: 1071 RVA: 0x0001554C File Offset: 0x0001374C
	// (set) Token: 0x06000430 RID: 1072 RVA: 0x00015574 File Offset: 0x00013774
	public unsafe double _time
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__time);
			return *intPtr;
		}
		set
		{
			*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.NativeFieldInfoPtr__time)) = value;
		}
	}

	// Token: 0x040001A8 RID: 424
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioSourceWrapper_0;

	// Token: 0x040001A9 RID: 425
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioSourceWrapper_1;

	// Token: 0x040001AA RID: 426
	private static readonly IntPtr NativeFieldInfoPtr_bars;

	// Token: 0x040001AB RID: 427
	private static readonly IntPtr NativeFieldInfoPtr_pickupBarTimer;

	// Token: 0x040001AC RID: 428
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

	// Token: 0x040001AD RID: 429
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_1;

	// Token: 0x040001AE RID: 430
	private static readonly IntPtr NativeFieldInfoPtr_debug;

	// Token: 0x040001AF RID: 431
	private static readonly IntPtr NativeFieldInfoPtr_synchronizationContext;

	// Token: 0x040001B0 RID: 432
	private static readonly IntPtr NativeFieldInfoPtr_playingDelay;

	// Token: 0x040001B1 RID: 433
	private static readonly IntPtr NativeFieldInfoPtr__playingDelay;

	// Token: 0x040001B2 RID: 434
	private static readonly IntPtr NativeFieldInfoPtr__state;

	// Token: 0x040001B3 RID: 435
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

	// Token: 0x040001B4 RID: 436
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

	// Token: 0x040001B5 RID: 437
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioClip_0;

	// Token: 0x040001B6 RID: 438
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_2;

	// Token: 0x040001B7 RID: 439
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_0;

	// Token: 0x040001B8 RID: 440
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_AudioClip_1;

	// Token: 0x040001B9 RID: 441
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_3;

	// Token: 0x040001BA RID: 442
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_1;

	// Token: 0x040001BB RID: 443
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_2;

	// Token: 0x040001BC RID: 444
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

	// Token: 0x040001BD RID: 445
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_0;

	// Token: 0x040001BE RID: 446
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_1;

	// Token: 0x040001BF RID: 447
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_2;

	// Token: 0x040001C0 RID: 448
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_3;

	// Token: 0x040001C1 RID: 449
	private static readonly IntPtr NativeFieldInfoPtr_eventsOffset;

	// Token: 0x040001C2 RID: 450
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Double_4;

	// Token: 0x040001C3 RID: 451
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

	// Token: 0x040001C4 RID: 452
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_2;

	// Token: 0x040001C5 RID: 453
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_2;

	// Token: 0x040001C6 RID: 454
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_3;

	// Token: 0x040001C7 RID: 455
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_4;

	// Token: 0x040001C8 RID: 456
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_3;

	// Token: 0x040001C9 RID: 457
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_4;

	// Token: 0x040001CA RID: 458
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_5;

	// Token: 0x040001CB RID: 459
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_5;

	// Token: 0x040001CC RID: 460
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_6;

	// Token: 0x040001CD RID: 461
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_7;

	// Token: 0x040001CE RID: 462
	private static readonly IntPtr NativeFieldInfoPtr_PPQNMinValue;

	// Token: 0x040001CF RID: 463
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_3;

	// Token: 0x040001D0 RID: 464
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_8;

	// Token: 0x040001D1 RID: 465
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_9;

	// Token: 0x040001D2 RID: 466
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_IList_1_MidiEvent_0;

	// Token: 0x040001D3 RID: 467
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Int32_0;

	// Token: 0x040001D4 RID: 468
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_0;

	// Token: 0x040001D5 RID: 469
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Boolean_1;

	// Token: 0x040001D6 RID: 470
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_6;

	// Token: 0x040001D7 RID: 471
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_10;

	// Token: 0x040001D8 RID: 472
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_11;

	// Token: 0x040001D9 RID: 473
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_7;

	// Token: 0x040001DA RID: 474
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_MidiFile_0;

	// Token: 0x040001DB RID: 475
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppStructArray_1_Byte_0;

	// Token: 0x040001DC RID: 476
	private static readonly IntPtr NativeFieldInfoPtr__timeSignatureDenominator;

	// Token: 0x040001DD RID: 477
	private static readonly IntPtr NativeFieldInfoPtr_barTmp;

	// Token: 0x040001DE RID: 478
	private static readonly IntPtr NativeFieldInfoPtr_deltaTimeResolution;

	// Token: 0x040001DF RID: 479
	private static readonly IntPtr NativeFieldInfoPtr_deltaTimeNumerator;

	// Token: 0x040001E0 RID: 480
	private static readonly IntPtr NativeFieldInfoPtr_deltaTimeRest;

	// Token: 0x040001E1 RID: 481
	private static readonly IntPtr NativeFieldInfoPtr_pickUpBarCounter;

	// Token: 0x040001E2 RID: 482
	private static readonly IntPtr NativeFieldInfoPtr_onPickupBarBeginFired;

	// Token: 0x040001E3 RID: 483
	private static readonly IntPtr NativeFieldInfoPtr_fractionalTicks;

	// Token: 0x040001E4 RID: 484
	private static readonly IntPtr NativeFieldInfoPtr_lastTime;

	// Token: 0x040001E5 RID: 485
	private static readonly IntPtr NativeFieldInfoPtr_dspTime;

	// Token: 0x040001E6 RID: 486
	private static readonly IntPtr NativeFieldInfoPtr_lastDspTime;

	// Token: 0x040001E7 RID: 487
	private static readonly IntPtr NativeFieldInfoPtr_lastDeltaTime;

	// Token: 0x040001E8 RID: 488
	private static readonly IntPtr NativeFieldInfoPtr_lastDeltaTicks;

	// Token: 0x040001E9 RID: 489
	private static readonly IntPtr NativeFieldInfoPtr_command;

	// Token: 0x040001EA RID: 490
	private static readonly IntPtr NativeFieldInfoPtr_midiEvent;

	// Token: 0x040001EB RID: 491
	private static readonly IntPtr NativeFieldInfoPtr_metaEvent;

	// Token: 0x040001EC RID: 492
	private static readonly IntPtr NativeFieldInfoPtr_cancelUpdate;

	// Token: 0x040001ED RID: 493
	private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

	// Token: 0x040001EE RID: 494
	private static readonly IntPtr NativeFieldInfoPtr_periodResolution;

	// Token: 0x040001EF RID: 495
	private static readonly IntPtr NativeFieldInfoPtr_deltaTicks;

	// Token: 0x040001F0 RID: 496
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_8;

	// Token: 0x040001F1 RID: 497
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_9;

	// Token: 0x040001F2 RID: 498
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_10;

	// Token: 0x040001F3 RID: 499
	private static readonly IntPtr NativeFieldInfoPtr_deltaTimeIterator;

	// Token: 0x040001F4 RID: 500
	private static readonly IntPtr NativeFieldInfoPtr_ShortMessageEvent;

	// Token: 0x040001F5 RID: 501
	private static readonly IntPtr NativeFieldInfoPtr_OnInitialized;

	// Token: 0x040001F6 RID: 502
	private static readonly IntPtr NativeFieldInfoPtr_OnWord;

	// Token: 0x040001F7 RID: 503
	private static readonly IntPtr NativeFieldInfoPtr_OnWordFinished;

	// Token: 0x040001F8 RID: 504
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffset;

	// Token: 0x040001F9 RID: 505
	private static readonly IntPtr NativeFieldInfoPtr_OnWordOffsetFinished;

	// Token: 0x040001FA RID: 506
	private static readonly IntPtr NativeFieldInfoPtr_OnSentence;

	// Token: 0x040001FB RID: 507
	private static readonly IntPtr NativeFieldInfoPtr_OnVerse;

	// Token: 0x040001FC RID: 508
	private static readonly IntPtr NativeFieldInfoPtr_OnFinished;

	// Token: 0x040001FD RID: 509
	private static readonly IntPtr NativeFieldInfoPtr_OnPlay;

	// Token: 0x040001FE RID: 510
	private static readonly IntPtr NativeFieldInfoPtr_OnResume;

	// Token: 0x040001FF RID: 511
	private static readonly IntPtr NativeFieldInfoPtr_OnStop;

	// Token: 0x04000200 RID: 512
	private static readonly IntPtr NativeFieldInfoPtr_OnPause;

	// Token: 0x04000201 RID: 513
	private static readonly IntPtr NativeFieldInfoPtr_OnRepeat;

	// Token: 0x04000202 RID: 514
	private static readonly IntPtr NativeFieldInfoPtr_OnPickUpBar;

	// Token: 0x04000203 RID: 515
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarBegin;

	// Token: 0x04000204 RID: 516
	private static readonly IntPtr NativeFieldInfoPtr_OnPickupBarEnd;

	// Token: 0x04000205 RID: 517
	private static readonly IntPtr NativeFieldInfoPtr_OnMidiLoaded;

	// Token: 0x04000206 RID: 518
	private static readonly IntPtr NativeFieldInfoPtr_OnTempoChange;

	// Token: 0x04000207 RID: 519
	private static readonly IntPtr NativeFieldInfoPtr_data1;

	// Token: 0x04000208 RID: 520
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMinute;

	// Token: 0x04000209 RID: 521
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerSecond;

	// Token: 0x0400020A RID: 522
	private static readonly IntPtr NativeFieldInfoPtr_MicrosecondsPerMillisecond;

	// Token: 0x0400020B RID: 523
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_12;

	// Token: 0x0400020C RID: 524
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_13;

	// Token: 0x0400020D RID: 525
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_14;

	// Token: 0x0400020E RID: 526
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_WordText_0;

	// Token: 0x0400020F RID: 527
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_4;

	// Token: 0x04000210 RID: 528
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_5;

	// Token: 0x04000211 RID: 529
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_11;

	// Token: 0x04000212 RID: 530
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_12;

	// Token: 0x04000213 RID: 531
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_13;

	// Token: 0x04000214 RID: 532
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_15;

	// Token: 0x04000215 RID: 533
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_SentenceText_0;

	// Token: 0x04000216 RID: 534
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_6;

	// Token: 0x04000217 RID: 535
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_16;

	// Token: 0x04000218 RID: 536
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_List_1_MidiText_0;

	// Token: 0x04000219 RID: 537
	private static readonly IntPtr NativeFieldInfoPtr_field_Private_Single_7;

	// Token: 0x0400021A RID: 538
	private static readonly IntPtr NativeFieldInfoPtr_lastSpeed;

	// Token: 0x0400021B RID: 539
	private static readonly IntPtr NativeFieldInfoPtr_lastSemitone;

	// Token: 0x0400021C RID: 540
	private static readonly IntPtr NativeFieldInfoPtr_syncContext;

	// Token: 0x0400021D RID: 541
	private static readonly IntPtr NativeFieldInfoPtr__time;

	// Token: 0x0400021E RID: 542
	private static readonly IntPtr NativeMethodInfoPtr_get_MusicInterface_Public_get_AudioSourceWrapper_0;

	// Token: 0x0400021F RID: 543
	private static readonly IntPtr NativeMethodInfoPtr_get_VocalsInterface_Public_get_AudioSourceWrapper_0;

	// Token: 0x04000220 RID: 544
	private static readonly IntPtr NativeMethodInfoPtr_GetBeatCount_Private_Int32_Double_0;

	// Token: 0x04000221 RID: 545
	private static readonly IntPtr NativeMethodInfoPtr_GetBeat_Private_Int32_Int32_0;

	// Token: 0x04000222 RID: 546
	private static readonly IntPtr NativeMethodInfoPtr_UpdateBars_Private_Void_0;

	// Token: 0x04000223 RID: 547
	private static readonly IntPtr NativeMethodInfoPtr_SetBar_Public_Void_Int32_Boolean_Boolean_0;

	// Token: 0x04000224 RID: 548
	private static readonly IntPtr NativeMethodInfoPtr_PickUpBar_Private_Void_0;

	// Token: 0x04000225 RID: 549
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000226 RID: 550
	private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_Boolean_0;

	// Token: 0x04000227 RID: 551
	private static readonly IntPtr NativeMethodInfoPtr_Continue_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000228 RID: 552
	private static readonly IntPtr NativeMethodInfoPtr_CancelPickUpBarCounting_Private_Void_0;

	// Token: 0x04000229 RID: 553
	private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400022A RID: 554
	private static readonly IntPtr NativeMethodInfoPtr_SetVocals_Public_Boolean_Boolean_0;

	// Token: 0x0400022B RID: 555
	private static readonly IntPtr NativeMethodInfoPtr_SetMusic_Public_Boolean_Boolean_0;

	// Token: 0x0400022C RID: 556
	private static readonly IntPtr NativeMethodInfoPtr_ResetSequencer_Private_Void_0;

	// Token: 0x0400022D RID: 557
	private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Virtual_Final_New_Void_0;

	// Token: 0x0400022E RID: 558
	private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Single_Single_0;

	// Token: 0x0400022F RID: 559
	private static readonly IntPtr NativeMethodInfoPtr_SetSemitone_Public_Int32_Int32_0;

	// Token: 0x04000230 RID: 560
	private static readonly IntPtr NativeMethodInfoPtr_get_Id_Public_Virtual_Final_New_get_String_0;

	// Token: 0x04000231 RID: 561
	private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

	// Token: 0x04000232 RID: 562
	private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

	// Token: 0x04000233 RID: 563
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

	// Token: 0x04000234 RID: 564
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

	// Token: 0x04000235 RID: 565
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IAudioSource_IAudioSource_0;

	// Token: 0x04000236 RID: 566
	private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

	// Token: 0x04000237 RID: 567
	private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

	// Token: 0x04000238 RID: 568
	private static readonly IntPtr NativeMethodInfoPtr_get_State_Public_Virtual_Final_New_get_MidiSeqStates_0;

	// Token: 0x04000239 RID: 569
	private static readonly IntPtr NativeMethodInfoPtr_set_State_Private_set_Void_MidiSeqStates_0;

	// Token: 0x0400023A RID: 570
	private static readonly IntPtr NativeMethodInfoPtr_get_midiOut_Public_get_Boolean_0;

	// Token: 0x0400023B RID: 571
	private static readonly IntPtr NativeMethodInfoPtr_set_midiOut_Public_set_Void_Boolean_0;

	// Token: 0x0400023C RID: 572
	private static readonly IntPtr NativeMethodInfoPtr_get_midiThrough_Public_get_Boolean_0;

	// Token: 0x0400023D RID: 573
	private static readonly IntPtr NativeMethodInfoPtr_set_midiThrough_Public_set_Void_Boolean_0;

	// Token: 0x0400023E RID: 574
	private static readonly IntPtr NativeMethodInfoPtr_get_music_Public_get_Boolean_0;

	// Token: 0x0400023F RID: 575
	private static readonly IntPtr NativeMethodInfoPtr_set_music_Public_set_Void_Boolean_0;

	// Token: 0x04000240 RID: 576
	private static readonly IntPtr NativeMethodInfoPtr_get_musicClip_Public_get_AudioClip_0;

	// Token: 0x04000241 RID: 577
	private static readonly IntPtr NativeMethodInfoPtr_set_musicClip_Private_set_Void_AudioClip_0;

	// Token: 0x04000242 RID: 578
	private static readonly IntPtr NativeMethodInfoPtr_get_musicClipId_Public_get_String_0;

	// Token: 0x04000243 RID: 579
	private static readonly IntPtr NativeMethodInfoPtr_set_musicClipId_Public_set_Void_String_0;

	// Token: 0x04000244 RID: 580
	private static readonly IntPtr NativeMethodInfoPtr_get_musicVolume_Public_get_Single_0;

	// Token: 0x04000245 RID: 581
	private static readonly IntPtr NativeMethodInfoPtr_set_musicVolume_Public_set_Void_Single_0;

	// Token: 0x04000246 RID: 582
	private static readonly IntPtr NativeMethodInfoPtr_get_vocals_Public_get_Boolean_0;

	// Token: 0x04000247 RID: 583
	private static readonly IntPtr NativeMethodInfoPtr_set_vocals_Public_set_Void_Boolean_0;

	// Token: 0x04000248 RID: 584
	private static readonly IntPtr NativeMethodInfoPtr_get_vocalsClip_Public_get_AudioClip_0;

	// Token: 0x04000249 RID: 585
	private static readonly IntPtr NativeMethodInfoPtr_set_vocalsClip_Private_set_Void_AudioClip_0;

	// Token: 0x0400024A RID: 586
	private static readonly IntPtr NativeMethodInfoPtr_get_vocalsClipId_Public_get_String_0;

	// Token: 0x0400024B RID: 587
	private static readonly IntPtr NativeMethodInfoPtr_set_vocalsClipId_Public_set_Void_String_0;

	// Token: 0x0400024C RID: 588
	private static readonly IntPtr NativeMethodInfoPtr_get_vocalsVolume_Public_get_Single_0;

	// Token: 0x0400024D RID: 589
	private static readonly IntPtr NativeMethodInfoPtr_set_vocalsVolume_Public_set_Void_Single_0;

	// Token: 0x0400024E RID: 590
	private static readonly IntPtr NativeMethodInfoPtr_get_speed_Public_get_Single_0;

	// Token: 0x0400024F RID: 591
	private static readonly IntPtr NativeMethodInfoPtr_set_speed_Public_set_Void_Single_0;

	// Token: 0x04000250 RID: 592
	private static readonly IntPtr NativeMethodInfoPtr_get_semitone_Public_get_Int32_0;

	// Token: 0x04000251 RID: 593
	private static readonly IntPtr NativeMethodInfoPtr_set_semitone_Private_set_Void_Int32_0;

	// Token: 0x04000252 RID: 594
	private static readonly IntPtr NativeMethodInfoPtr_get_ticks_Public_get_Double_0;

	// Token: 0x04000253 RID: 595
	private static readonly IntPtr NativeMethodInfoPtr_set_ticks_Private_set_Void_Double_0;

	// Token: 0x04000254 RID: 596
	private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Double_0;

	// Token: 0x04000255 RID: 597
	private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_set_Void_Double_0;

	// Token: 0x04000256 RID: 598
	private static readonly IntPtr NativeMethodInfoPtr_get_timeString_Public_get_String_0;

	// Token: 0x04000257 RID: 599
	private static readonly IntPtr NativeMethodInfoPtr_get_timelineStartTime_Public_get_Double_0;

	// Token: 0x04000258 RID: 600
	private static readonly IntPtr NativeMethodInfoPtr_set_timelineStartTime_Public_set_Void_Double_0;

	// Token: 0x04000259 RID: 601
	private static readonly IntPtr NativeMethodInfoPtr_get_timelineStartTimeString_Public_get_String_0;

	// Token: 0x0400025A RID: 602
	private static readonly IntPtr NativeMethodInfoPtr_get_duration_Public_get_Double_0;

	// Token: 0x0400025B RID: 603
	private static readonly IntPtr NativeMethodInfoPtr_set_duration_Private_set_Void_Double_0;

	// Token: 0x0400025C RID: 604
	private static readonly IntPtr NativeMethodInfoPtr_get_durationString_Public_get_String_0;

	// Token: 0x0400025D RID: 605
	private static readonly IntPtr NativeMethodInfoPtr_GetCumulativeTonesDuration_Public_Double_0;

	// Token: 0x0400025E RID: 606
	private static readonly IntPtr NativeMethodInfoPtr_get_markerTimeThreshold_Public_get_Double_0;

	// Token: 0x0400025F RID: 607
	private static readonly IntPtr NativeMethodInfoPtr_set_markerTimeThreshold_Public_set_Void_Double_0;

	// Token: 0x04000260 RID: 608
	private static readonly IntPtr NativeMethodInfoPtr_get_beat_Public_get_Int32_0;

	// Token: 0x04000261 RID: 609
	private static readonly IntPtr NativeMethodInfoPtr_set_beat_Private_set_Void_Int32_0;

	// Token: 0x04000262 RID: 610
	private static readonly IntPtr NativeMethodInfoPtr_get_beatCount_Public_get_Int32_0;

	// Token: 0x04000263 RID: 611
	private static readonly IntPtr NativeMethodInfoPtr_set_beatCount_Private_set_Void_Int32_0;

	// Token: 0x04000264 RID: 612
	private static readonly IntPtr NativeMethodInfoPtr_get_metronome_Public_get_Boolean_0;

	// Token: 0x04000265 RID: 613
	private static readonly IntPtr NativeMethodInfoPtr_set_metronome_Public_set_Void_Boolean_0;

	// Token: 0x04000266 RID: 614
	private static readonly IntPtr NativeMethodInfoPtr_get_bar_Public_get_Int32_0;

	// Token: 0x04000267 RID: 615
	private static readonly IntPtr NativeMethodInfoPtr_set_bar_Private_set_Void_Int32_0;

	// Token: 0x04000268 RID: 616
	private static readonly IntPtr NativeMethodInfoPtr_get_barCount_Public_get_Int32_0;

	// Token: 0x04000269 RID: 617
	private static readonly IntPtr NativeMethodInfoPtr_set_barCount_Private_set_Void_Int32_0;

	// Token: 0x0400026A RID: 618
	private static readonly IntPtr NativeMethodInfoPtr_get_pickUpBar_Public_get_Boolean_0;

	// Token: 0x0400026B RID: 619
	private static readonly IntPtr NativeMethodInfoPtr_set_pickUpBar_Public_set_Void_Boolean_0;

	// Token: 0x0400026C RID: 620
	private static readonly IntPtr NativeMethodInfoPtr_get_pickUpBarOnRepeat_Public_get_Boolean_0;

	// Token: 0x0400026D RID: 621
	private static readonly IntPtr NativeMethodInfoPtr_set_pickUpBarOnRepeat_Public_set_Void_Boolean_0;

	// Token: 0x0400026E RID: 622
	private static readonly IntPtr NativeMethodInfoPtr_get_forceTrackAsChannel_Public_get_Boolean_0;

	// Token: 0x0400026F RID: 623
	private static readonly IntPtr NativeMethodInfoPtr_set_forceTrackAsChannel_Public_set_Void_Boolean_0;

	// Token: 0x04000270 RID: 624
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureNumerator_Public_get_Int32_0;

	// Token: 0x04000271 RID: 625
	private static readonly IntPtr NativeMethodInfoPtr_set_timeSignatureNumerator_Private_set_Void_Int32_0;

	// Token: 0x04000272 RID: 626
	private static readonly IntPtr NativeMethodInfoPtr_get_timeSignatureDenominator_Public_get_Int32_0;

	// Token: 0x04000273 RID: 627
	private static readonly IntPtr NativeMethodInfoPtr_set_timeSignatureDenominator_Private_set_Void_Int32_0;

	// Token: 0x04000274 RID: 628
	private static readonly IntPtr NativeMethodInfoPtr_get_PPQN_Public_get_Int32_0;

	// Token: 0x04000275 RID: 629
	private static readonly IntPtr NativeMethodInfoPtr_set_PPQN_Public_set_Void_Int32_0;

	// Token: 0x04000276 RID: 630
	private static readonly IntPtr NativeMethodInfoPtr_get_tempo_Public_get_Single_0;

	// Token: 0x04000277 RID: 631
	private static readonly IntPtr NativeMethodInfoPtr_set_tempo_Private_set_Void_Single_0;

	// Token: 0x04000278 RID: 632
	private static readonly IntPtr NativeMethodInfoPtr_get_tempoTicks_Public_get_Single_0;

	// Token: 0x04000279 RID: 633
	private static readonly IntPtr NativeMethodInfoPtr_get_keyMajorMinor_Public_get_Int32_0;

	// Token: 0x0400027A RID: 634
	private static readonly IntPtr NativeMethodInfoPtr_set_keyMajorMinor_Private_set_Void_Int32_0;

	// Token: 0x0400027B RID: 635
	private static readonly IntPtr NativeMethodInfoPtr_get_keySharpsFlats_Public_get_Int32_0;

	// Token: 0x0400027C RID: 636
	private static readonly IntPtr NativeMethodInfoPtr_set_keySharpsFlats_Private_set_Void_Int32_0;

	// Token: 0x0400027D RID: 637
	private static readonly IntPtr NativeMethodInfoPtr_get_tracks_Public_get_List_1_IList_1_MidiEvent_0;

	// Token: 0x0400027E RID: 638
	private static readonly IntPtr NativeMethodInfoPtr_set_tracks_Private_set_Void_List_1_IList_1_MidiEvent_0;

	// Token: 0x0400027F RID: 639
	private static readonly IntPtr NativeMethodInfoPtr_get_eventPos_Public_get_Il2CppStructArray_1_Int32_0;

	// Token: 0x04000280 RID: 640
	private static readonly IntPtr NativeMethodInfoPtr_set_eventPos_Private_set_Void_Il2CppStructArray_1_Int32_0;

	// Token: 0x04000281 RID: 641
	private static readonly IntPtr NativeMethodInfoPtr_get_endOfTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04000282 RID: 642
	private static readonly IntPtr NativeMethodInfoPtr_set_endOfTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04000283 RID: 643
	private static readonly IntPtr NativeMethodInfoPtr_get_muteTrack_Public_get_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04000284 RID: 644
	private static readonly IntPtr NativeMethodInfoPtr_set_muteTrack_Private_set_Void_Il2CppStructArray_1_Boolean_0;

	// Token: 0x04000285 RID: 645
	private static readonly IntPtr NativeMethodInfoPtr_get_repeatBarSelection_Public_get_Boolean_0;

	// Token: 0x04000286 RID: 646
	private static readonly IntPtr NativeMethodInfoPtr_set_repeatBarSelection_Public_set_Void_Boolean_0;

	// Token: 0x04000287 RID: 647
	private static readonly IntPtr NativeMethodInfoPtr_get_startBar_Public_get_Int32_0;

	// Token: 0x04000288 RID: 648
	private static readonly IntPtr NativeMethodInfoPtr_set_startBar_Public_set_Void_Int32_0;

	// Token: 0x04000289 RID: 649
	private static readonly IntPtr NativeMethodInfoPtr_get_endBar_Public_get_Int32_0;

	// Token: 0x0400028A RID: 650
	private static readonly IntPtr NativeMethodInfoPtr_set_endBar_Public_set_Void_Int32_0;

	// Token: 0x0400028B RID: 651
	private static readonly IntPtr NativeMethodInfoPtr_get_initialized_Public_get_Boolean_0;

	// Token: 0x0400028C RID: 652
	private static readonly IntPtr NativeMethodInfoPtr_set_initialized_Private_set_Void_Boolean_0;

	// Token: 0x0400028D RID: 653
	private static readonly IntPtr NativeMethodInfoPtr_get_MidiFile_Private_get_MidiFile_0;

	// Token: 0x0400028E RID: 654
	private static readonly IntPtr NativeMethodInfoPtr_set_MidiFile_Private_set_Void_MidiFile_0;

	// Token: 0x0400028F RID: 655
	private static readonly IntPtr NativeMethodInfoPtr_get_MidiBytes_Private_get_Il2CppStructArray_1_Byte_0;

	// Token: 0x04000290 RID: 656
	private static readonly IntPtr NativeMethodInfoPtr_set_MidiBytes_Private_set_Void_Il2CppStructArray_1_Byte_0;

	// Token: 0x04000291 RID: 657
	private static readonly IntPtr NativeMethodInfoPtr_get_midiFinished_Public_get_Boolean_0;

	// Token: 0x04000292 RID: 658
	private static readonly IntPtr NativeMethodInfoPtr_set_midiFinished_Private_set_Void_Boolean_0;

	// Token: 0x04000293 RID: 659
	private static readonly IntPtr NativeMethodInfoPtr_get_musicFinished_Public_get_Boolean_0;

	// Token: 0x04000294 RID: 660
	private static readonly IntPtr NativeMethodInfoPtr_set_musicFinished_Private_set_Void_Boolean_0;

	// Token: 0x04000295 RID: 661
	private static readonly IntPtr NativeMethodInfoPtr_get_vocalsFinished_Public_get_Boolean_0;

	// Token: 0x04000296 RID: 662
	private static readonly IntPtr NativeMethodInfoPtr_set_vocalsFinished_Private_set_Void_Boolean_0;

	// Token: 0x04000297 RID: 663
	private static readonly IntPtr NativeMethodInfoPtr_add_ShortMessageEvent_Public_Virtual_Final_New_add_Void_ShortMessageEventHandler_0;

	// Token: 0x04000298 RID: 664
	private static readonly IntPtr NativeMethodInfoPtr_remove_ShortMessageEvent_Public_Virtual_Final_New_rem_Void_ShortMessageEventHandler_0;

	// Token: 0x04000299 RID: 665
	private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x0400029A RID: 666
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x0400029B RID: 667
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWord_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x0400029C RID: 668
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWord_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x0400029D RID: 669
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x0400029E RID: 670
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x0400029F RID: 671
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffset_Public_Virtual_Final_New_add_Void_Action_1_WordText_0;

	// Token: 0x040002A0 RID: 672
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffset_Public_Virtual_Final_New_rem_Void_Action_1_WordText_0;

	// Token: 0x040002A1 RID: 673
	private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002A2 RID: 674
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002A3 RID: 675
	private static readonly IntPtr NativeMethodInfoPtr_add_OnSentence_Public_Virtual_Final_New_add_Void_Action_1_SentenceText_0;

	// Token: 0x040002A4 RID: 676
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnSentence_Public_Virtual_Final_New_rem_Void_Action_1_SentenceText_0;

	// Token: 0x040002A5 RID: 677
	private static readonly IntPtr NativeMethodInfoPtr_add_OnVerse_Public_Virtual_Final_New_add_Void_Action_1_MidiText_0;

	// Token: 0x040002A6 RID: 678
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnVerse_Public_Virtual_Final_New_rem_Void_Action_1_MidiText_0;

	// Token: 0x040002A7 RID: 679
	private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002A8 RID: 680
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002A9 RID: 681
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002AA RID: 682
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002AB RID: 683
	private static readonly IntPtr NativeMethodInfoPtr_add_OnResume_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002AC RID: 684
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnResume_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002AD RID: 685
	private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002AE RID: 686
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002AF RID: 687
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002B0 RID: 688
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002B1 RID: 689
	private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x040002B2 RID: 690
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x040002B3 RID: 691
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x040002B4 RID: 692
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x040002B5 RID: 693
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

	// Token: 0x040002B6 RID: 694
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

	// Token: 0x040002B7 RID: 695
	private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002B8 RID: 696
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002B9 RID: 697
	private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_Virtual_Final_New_add_Void_Action_0;

	// Token: 0x040002BA RID: 698
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Virtual_Final_New_rem_Void_Action_0;

	// Token: 0x040002BB RID: 699
	private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_Virtual_Final_New_add_Void_Action_1_Single_0;

	// Token: 0x040002BC RID: 700
	private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_Virtual_Final_New_rem_Void_Action_1_Single_0;

	// Token: 0x040002BD RID: 701
	private static readonly IntPtr NativeMethodInfoPtr_CallEvents_Private_Boolean_0;

	// Token: 0x040002BE RID: 702
	private static readonly IntPtr NativeMethodInfoPtr_TimeToTicks_Public_Double_Double_0;

	// Token: 0x040002BF RID: 703
	private static readonly IntPtr NativeMethodInfoPtr_TicksToTime_Public_Double_Double_0;

	// Token: 0x040002C0 RID: 704
	private static readonly IntPtr NativeMethodInfoPtr_InitializeMidiFile_Private_Boolean_0;

	// Token: 0x040002C1 RID: 705
	private static readonly IntPtr NativeMethodInfoPtr_SetMusicSource_Public_Void_IAudioSource_0;

	// Token: 0x040002C2 RID: 706
	private static readonly IntPtr NativeMethodInfoPtr_SetVocalsSource_Public_Void_IAudioSource_0;

	// Token: 0x040002C3 RID: 707
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_0;

	// Token: 0x040002C4 RID: 708
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_0;

	// Token: 0x040002C5 RID: 709
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_TextAsset_AudioClip_AudioClip_0;

	// Token: 0x040002C6 RID: 710
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_String_String_0;

	// Token: 0x040002C7 RID: 711
	private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_Il2CppStructArray_1_Byte_AudioClip_AudioClip_0;

	// Token: 0x040002C8 RID: 712
	private static readonly IntPtr NativeMethodInfoPtr_InitializeCommon_Private_Void_Il2CppStructArray_1_Byte_0;

	// Token: 0x040002C9 RID: 713
	private static readonly IntPtr NativeMethodInfoPtr_get_lyricTrack_Public_get_Int32_0;

	// Token: 0x040002CA RID: 714
	private static readonly IntPtr NativeMethodInfoPtr_set_lyricTrack_Public_set_Void_Int32_0;

	// Token: 0x040002CB RID: 715
	private static readonly IntPtr NativeMethodInfoPtr_get_wordPos_Public_get_Int32_0;

	// Token: 0x040002CC RID: 716
	private static readonly IntPtr NativeMethodInfoPtr_set_wordPos_Private_set_Void_Int32_0;

	// Token: 0x040002CD RID: 717
	private static readonly IntPtr NativeMethodInfoPtr_get_wordOffsetPos_Public_get_Int32_0;

	// Token: 0x040002CE RID: 718
	private static readonly IntPtr NativeMethodInfoPtr_set_wordOffsetPos_Private_set_Void_Int32_0;

	// Token: 0x040002CF RID: 719
	private static readonly IntPtr NativeMethodInfoPtr_get_words_Public_get_List_1_WordText_0;

	// Token: 0x040002D0 RID: 720
	private static readonly IntPtr NativeMethodInfoPtr_set_words_Private_set_Void_List_1_WordText_0;

	// Token: 0x040002D1 RID: 721
	private static readonly IntPtr NativeMethodInfoPtr_get_wordTimeOffset_Public_get_Single_0;

	// Token: 0x040002D2 RID: 722
	private static readonly IntPtr NativeMethodInfoPtr_set_wordTimeOffset_Public_set_Void_Single_0;

	// Token: 0x040002D3 RID: 723
	private static readonly IntPtr NativeMethodInfoPtr_get_wordTimeFinishedOffset_Public_get_Single_0;

	// Token: 0x040002D4 RID: 724
	private static readonly IntPtr NativeMethodInfoPtr_set_wordTimeFinishedOffset_Public_set_Void_Single_0;

	// Token: 0x040002D5 RID: 725
	private static readonly IntPtr NativeMethodInfoPtr_get_forceSentences_Public_get_Boolean_0;

	// Token: 0x040002D6 RID: 726
	private static readonly IntPtr NativeMethodInfoPtr_set_forceSentences_Public_set_Void_Boolean_0;

	// Token: 0x040002D7 RID: 727
	private static readonly IntPtr NativeMethodInfoPtr_get_forceSentenceNewLine_Public_get_Boolean_0;

	// Token: 0x040002D8 RID: 728
	private static readonly IntPtr NativeMethodInfoPtr_set_forceSentenceNewLine_Public_set_Void_Boolean_0;

	// Token: 0x040002D9 RID: 729
	private static readonly IntPtr NativeMethodInfoPtr_get_forceCommaNewLine_Public_get_Boolean_0;

	// Token: 0x040002DA RID: 730
	private static readonly IntPtr NativeMethodInfoPtr_set_forceCommaNewLine_Public_set_Void_Boolean_0;

	// Token: 0x040002DB RID: 731
	private static readonly IntPtr NativeMethodInfoPtr_get_sentencePos_Public_get_Int32_0;

	// Token: 0x040002DC RID: 732
	private static readonly IntPtr NativeMethodInfoPtr_set_sentencePos_Public_set_Void_Int32_0;

	// Token: 0x040002DD RID: 733
	private static readonly IntPtr NativeMethodInfoPtr_get_sentences_Public_get_List_1_SentenceText_0;

	// Token: 0x040002DE RID: 734
	private static readonly IntPtr NativeMethodInfoPtr_set_sentences_Private_set_Void_List_1_SentenceText_0;

	// Token: 0x040002DF RID: 735
	private static readonly IntPtr NativeMethodInfoPtr_get_senteceTimeOffset_Public_get_Single_0;

	// Token: 0x040002E0 RID: 736
	private static readonly IntPtr NativeMethodInfoPtr_set_senteceTimeOffset_Public_set_Void_Single_0;

	// Token: 0x040002E1 RID: 737
	private static readonly IntPtr NativeMethodInfoPtr_get_versePos_Public_get_Int32_0;

	// Token: 0x040002E2 RID: 738
	private static readonly IntPtr NativeMethodInfoPtr_set_versePos_Private_set_Void_Int32_0;

	// Token: 0x040002E3 RID: 739
	private static readonly IntPtr NativeMethodInfoPtr_get_verses_Public_get_List_1_MidiText_0;

	// Token: 0x040002E4 RID: 740
	private static readonly IntPtr NativeMethodInfoPtr_set_verses_Private_set_Void_List_1_MidiText_0;

	// Token: 0x040002E5 RID: 741
	private static readonly IntPtr NativeMethodInfoPtr_get_versetTimeOffset_Public_get_Single_0;

	// Token: 0x040002E6 RID: 742
	private static readonly IntPtr NativeMethodInfoPtr_set_versetTimeOffset_Public_set_Void_Single_0;

	// Token: 0x040002E7 RID: 743
	private static readonly IntPtr NativeMethodInfoPtr_SetSyncContext_Private_Void_0;

	// Token: 0x040002E8 RID: 744
	private static readonly IntPtr NativeMethodInfoPtr_DSPTime_Private_Double_0;

	// Token: 0x040002E9 RID: 745
	private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_Double_0;

	// Token: 0x040002EA RID: 746
	private static readonly IntPtr NativeMethodInfoPtr_UpdateTime_Private_Void_0;

	// Token: 0x040002EB RID: 747
	private static readonly IntPtr NativeMethodInfoPtr_GetTrackEventPosFromAbsoluteTicks_Private_Int32_Int32_Double_0;

	// Token: 0x040002EC RID: 748
	private static readonly IntPtr NativeMethodInfoPtr_GetNextBarFromAbsoluteTicks_Private_Int32_Double_0;

	// Token: 0x040002ED RID: 749
	private static readonly IntPtr NativeMethodInfoPtr_GetPrevBarFromAbsoluteTicks_Private_Int32_Double_0;

	// Token: 0x040002EE RID: 750
	private static readonly IntPtr NativeMethodInfoPtr_GetCurrentBarFromAbsoluteTicks_Private_Int32_Double_0;

	// Token: 0x040002EF RID: 751
	private static readonly IntPtr NativeMethodInfoPtr___ctor_b__36_0_Private_Void_Object_ElapsedEventArgs_0;

	// Token: 0x040002F0 RID: 752
	private static readonly IntPtr NativeMethodInfoPtr__Update_g__CheckMarkerTreshold_397_0_Private_Boolean_Double_0;

	// Token: 0x02000024 RID: 36
	public class AudioSourceWrapper : global::Il2CppSystem.Object
	{
		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00015598 File Offset: 0x00013798
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000155E8 File Offset: 0x000137E8
		public unsafe bool Enabled
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 52551, RefRangeEnd = 52559, XrefRangeStart = 52551, XrefRangeEnd = 52559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x0001563C File Offset: 0x0001383C
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00015694 File Offset: 0x00013894
		public unsafe IAudioSource AudioInterface
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_AudioInterface_Public_get_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_set_AudioInterface_Public_set_Void_IAudioSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x000156F0 File Offset: 0x000138F0
		public unsafe bool IsValid
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00015740 File Offset: 0x00013940
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 943437, RefRangeEnd = 943439, XrefRangeStart = 943434, XrefRangeEnd = 943437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSourceState GetState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetState_Public_AudioSourceState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000437 RID: 1079 RVA: 0x00015790 File Offset: 0x00013990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 943442, RefRangeEnd = 943444, XrefRangeStart = 943439, XrefRangeEnd = 943442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Play()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Play_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000438 RID: 1080 RVA: 0x000157D4 File Offset: 0x000139D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943444, XrefRangeEnd = 943447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Stop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Stop_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x00015818 File Offset: 0x00013A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943447, XrefRangeEnd = 943450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pause()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Pause_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001585C File Offset: 0x00013A5C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 943453, RefRangeEnd = 943455, XrefRangeStart = 943450, XrefRangeEnd = 943453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetTime_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x000158AC File Offset: 0x00013AAC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 943458, RefRangeEnd = 943464, XrefRangeStart = 943455, XrefRangeEnd = 943458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTime(double t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetTime_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00015900 File Offset: 0x00013B00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943464, XrefRangeEnd = 943467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Mute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Mute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x00015944 File Offset: 0x00013B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943467, XrefRangeEnd = 943470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnMute()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_UnMute_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00015988 File Offset: 0x00013B88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 943473, RefRangeEnd = 943475, XrefRangeStart = 943470, XrefRangeEnd = 943473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetVolume(float volume)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref volume;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetVolume_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000159DC File Offset: 0x00013BDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943475, XrefRangeEnd = 943478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetVolume()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetVolume_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00015A2C File Offset: 0x00013C2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 943481, RefRangeEnd = 943485, XrefRangeStart = 943478, XrefRangeEnd = 943481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClip(AudioClip clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetClip_Public_Void_AudioClip_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x00015A88 File Offset: 0x00013C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943485, XrefRangeEnd = 943488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetClip(string clip)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(clip);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetClip_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x00015AE4 File Offset: 0x00013CE4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 943491, RefRangeEnd = 943495, XrefRangeStart = 943488, XrefRangeEnd = 943491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSemitone(int t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00015B38 File Offset: 0x00013D38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943495, XrefRangeEnd = 943498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSpeed(float s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref s;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00015B8C File Offset: 0x00013D8C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AudioSourceWrapper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00015BD8 File Offset: 0x00013DD8
		// Note: this type is marked as 'beforefieldinit'.
		static AudioSourceWrapper()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "AudioSourceWrapper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr);
			MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, "<Enabled>k__BackingField");
			MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_IAudioSource_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, "<AudioInterface>k__BackingField");
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663778);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663779);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_AudioInterface_Public_get_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663780);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_set_AudioInterface_Public_set_Void_IAudioSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663781);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663782);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetState_Public_AudioSourceState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663783);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Play_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663784);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Stop_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663785);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Pause_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663786);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetTime_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663787);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetTime_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663788);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_Mute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663789);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_UnMute_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663790);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetVolume_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663791);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_GetVolume_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663792);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetClip_Public_Void_AudioClip_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663793);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetClip_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663794);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663795);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663796);
			MidiSeqKaraoke.AudioSourceWrapper.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.AudioSourceWrapper>.NativeClassPtr, 100663797);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000024BB File Offset: 0x000006BB
		public AudioSourceWrapper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00015DBC File Offset: 0x00013FBC
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00015DE4 File Offset: 0x00013FE4
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00015E08 File Offset: 0x00014008
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00015E3C File Offset: 0x0001403C
		public unsafe IAudioSource field_Private_IAudioSource_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_IAudioSource_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.AudioSourceWrapper.NativeFieldInfoPtr_field_Private_IAudioSource_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_IAudioSource_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_get_Enabled_Public_get_Boolean_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_set_Enabled_Public_set_Void_Boolean_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_get_AudioInterface_Public_get_IAudioSource_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_set_AudioInterface_Public_set_Void_IAudioSource_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValid_Public_get_Boolean_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Public_AudioSourceState_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_Play_Public_Void_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_Stop_Public_Void_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_Pause_Public_Void_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_GetTime_Public_Double_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_SetTime_Public_Void_Double_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_Mute_Public_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_UnMute_Public_Void_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_SetVolume_Public_Void_Single_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_GetVolume_Public_Single_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_SetClip_Public_Void_AudioClip_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_SetClip_Public_Void_String_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_SetSemitone_Public_Void_Int32_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_SetSpeed_Public_Void_Single_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000025 RID: 37
	public class Bar : global::Il2CppSystem.Object
	{
		// Token: 0x0600044B RID: 1099 RVA: 0x00015E64 File Offset: 0x00014064
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Bar()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.Bar.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00015EB0 File Offset: 0x000140B0
		// Note: this type is marked as 'beforefieldinit'.
		static Bar()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "Bar");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr);
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "time");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "ticks");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "timeDuration");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticksDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "ticksDuration");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureNumerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "timeSignatureNumerator");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureDenominator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "timeSignatureDenominator");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_majorMinor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "majorMinor");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_sharpsFlats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "sharpsFlats");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_tempo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "tempo");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_eventPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "eventPos");
			MidiSeqKaraoke.Bar.NativeFieldInfoPtr_endOfTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, "endOfTrack");
			MidiSeqKaraoke.Bar.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.Bar>.NativeClassPtr, 100663798);
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x000024BB File Offset: 0x000006BB
		public Bar(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x00015FCC File Offset: 0x000141CC
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x00015FF4 File Offset: 0x000141F4
		public unsafe double time
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_time);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_time)) = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x00016018 File Offset: 0x00014218
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x00016040 File Offset: 0x00014240
		public unsafe double ticks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticks)) = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00016064 File Offset: 0x00014264
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0001608C File Offset: 0x0001428C
		public unsafe double timeDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeDuration)) = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x000160B0 File Offset: 0x000142B0
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x000160D8 File Offset: 0x000142D8
		public unsafe double ticksDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticksDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_ticksDuration)) = value;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x000160FC File Offset: 0x000142FC
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00016124 File Offset: 0x00014324
		public unsafe int timeSignatureNumerator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureNumerator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureNumerator)) = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00016148 File Offset: 0x00014348
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00016170 File Offset: 0x00014370
		public unsafe int timeSignatureDenominator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureDenominator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_timeSignatureDenominator)) = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00016194 File Offset: 0x00014394
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x000161BC File Offset: 0x000143BC
		public unsafe int majorMinor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_majorMinor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_majorMinor)) = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x000161E0 File Offset: 0x000143E0
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00016208 File Offset: 0x00014408
		public unsafe int sharpsFlats
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_sharpsFlats);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_sharpsFlats)) = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x0001622C File Offset: 0x0001442C
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00016254 File Offset: 0x00014454
		public unsafe float tempo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_tempo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_tempo)) = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00016278 File Offset: 0x00014478
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000162AC File Offset: 0x000144AC
		public unsafe Il2CppStructArray<int> eventPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_eventPos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_eventPos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000162D4 File Offset: 0x000144D4
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00016308 File Offset: 0x00014508
		public unsafe Il2CppStructArray<bool> endOfTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_endOfTrack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.Bar.NativeFieldInfoPtr_endOfTrack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeFieldInfoPtr_time;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeFieldInfoPtr_ticks;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeFieldInfoPtr_timeDuration;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeFieldInfoPtr_ticksDuration;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeFieldInfoPtr_timeSignatureNumerator;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeFieldInfoPtr_timeSignatureDenominator;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeFieldInfoPtr_majorMinor;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeFieldInfoPtr_sharpsFlats;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeFieldInfoPtr_tempo;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeFieldInfoPtr_eventPos;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeFieldInfoPtr_endOfTrack;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x02000026 RID: 38
	public enum SynchronizationContext
	{
		// Token: 0x04000314 RID: 788
		Midi,
		// Token: 0x04000315 RID: 789
		Music,
		// Token: 0x04000316 RID: 790
		Vocal,
		// Token: 0x04000317 RID: 791
		Manual
	}

	// Token: 0x02000027 RID: 39
	public class IMidiSeqKaraokeEvents : Il2CppObjectBase
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x00016330 File Offset: 0x00014530
		[CallerCount(0)]
		public unsafe virtual void add_OnInitialized(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnInitialized_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x00016394 File Offset: 0x00014594
		[CallerCount(0)]
		public unsafe virtual void remove_OnInitialized(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnInitialized_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x000163F8 File Offset: 0x000145F8
		[CallerCount(0)]
		public unsafe virtual void add_OnWord(Action<MidiSeqKaraoke.WordText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWord_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001645C File Offset: 0x0001465C
		[CallerCount(0)]
		public unsafe virtual void remove_OnWord(Action<MidiSeqKaraoke.WordText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWord_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x000164C0 File Offset: 0x000146C0
		[CallerCount(0)]
		public unsafe virtual void add_OnWordFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordFinished_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x00016524 File Offset: 0x00014724
		[CallerCount(0)]
		public unsafe virtual void remove_OnWordFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordFinished_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x00016588 File Offset: 0x00014788
		[CallerCount(0)]
		public unsafe virtual void add_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordOffset_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000165EC File Offset: 0x000147EC
		[CallerCount(0)]
		public unsafe virtual void remove_OnWordOffset(Action<MidiSeqKaraoke.WordText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordOffset_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x00016650 File Offset: 0x00014850
		[CallerCount(0)]
		public unsafe virtual void add_OnWordOffsetFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000166B4 File Offset: 0x000148B4
		[CallerCount(0)]
		public unsafe virtual void remove_OnWordOffsetFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x00016718 File Offset: 0x00014918
		[CallerCount(0)]
		public unsafe virtual void add_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnSentence_Public_Abstract_Virtual_New_add_Void_Action_1_SentenceText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0001677C File Offset: 0x0001497C
		[CallerCount(0)]
		public unsafe virtual void remove_OnSentence(Action<MidiSeqKaraoke.SentenceText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnSentence_Public_Abstract_Virtual_New_rem_Void_Action_1_SentenceText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x000167E0 File Offset: 0x000149E0
		[CallerCount(0)]
		public unsafe virtual void add_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnVerse_Public_Abstract_Virtual_New_add_Void_Action_1_MidiText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00016844 File Offset: 0x00014A44
		[CallerCount(0)]
		public unsafe virtual void remove_OnVerse(Action<MidiSeqKaraoke.MidiText> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnVerse_Public_Abstract_Virtual_New_rem_Void_Action_1_MidiText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000168A8 File Offset: 0x00014AA8
		[CallerCount(0)]
		public unsafe virtual void add_OnFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnFinished_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0001690C File Offset: 0x00014B0C
		[CallerCount(0)]
		public unsafe virtual void remove_OnFinished(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnFinished_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00016970 File Offset: 0x00014B70
		[CallerCount(0)]
		public unsafe virtual void add_OnPlay(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPlay_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x000169D4 File Offset: 0x00014BD4
		[CallerCount(0)]
		public unsafe virtual void remove_OnPlay(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPlay_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00016A38 File Offset: 0x00014C38
		[CallerCount(0)]
		public unsafe virtual void add_OnResume(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnResume_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00016A9C File Offset: 0x00014C9C
		[CallerCount(0)]
		public unsafe virtual void remove_OnResume(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnResume_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x00016B00 File Offset: 0x00014D00
		[CallerCount(0)]
		public unsafe virtual void add_OnStop(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnStop_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x00016B64 File Offset: 0x00014D64
		[CallerCount(0)]
		public unsafe virtual void remove_OnStop(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnStop_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00016BC8 File Offset: 0x00014DC8
		[CallerCount(0)]
		public unsafe virtual void add_OnPause(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPause_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00016C2C File Offset: 0x00014E2C
		[CallerCount(0)]
		public unsafe virtual void remove_OnPause(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPause_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00016C90 File Offset: 0x00014E90
		[CallerCount(0)]
		public unsafe virtual void add_OnRepeat(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnRepeat_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016CF4 File Offset: 0x00014EF4
		[CallerCount(0)]
		public unsafe virtual void remove_OnRepeat(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnRepeat_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x00016D58 File Offset: 0x00014F58
		[CallerCount(0)]
		public unsafe virtual void add_OnPickUpBar(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickUpBar_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00016DBC File Offset: 0x00014FBC
		[CallerCount(0)]
		public unsafe virtual void remove_OnPickUpBar(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00016E20 File Offset: 0x00015020
		[CallerCount(0)]
		public unsafe virtual void add_OnPickupBarBegin(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00016E84 File Offset: 0x00015084
		[CallerCount(0)]
		public unsafe virtual void remove_OnPickupBarBegin(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00016EE8 File Offset: 0x000150E8
		[CallerCount(0)]
		public unsafe virtual void add_OnPickupBarEnd(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00016F4C File Offset: 0x0001514C
		[CallerCount(0)]
		public unsafe virtual void remove_OnPickupBarEnd(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016FB0 File Offset: 0x000151B0
		[CallerCount(0)]
		public unsafe virtual void add_OnMidiLoaded(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Abstract_Virtual_New_add_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00017014 File Offset: 0x00015214
		[CallerCount(0)]
		public unsafe virtual void remove_OnMidiLoaded(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Abstract_Virtual_New_rem_Void_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x00017078 File Offset: 0x00015278
		[CallerCount(0)]
		public unsafe virtual void add_OnTempoChange(Action<float> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnTempoChange_Public_Abstract_Virtual_New_add_Void_Action_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x000170DC File Offset: 0x000152DC
		[CallerCount(0)]
		public unsafe virtual void remove_OnTempoChange(Action<float> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnTempoChange_Public_Abstract_Virtual_New_rem_Void_Action_1_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x00017140 File Offset: 0x00015340
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiSeqKaraokeEvents()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "IMidiSeqKaraokeEvents");
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnInitialized_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663799);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnInitialized_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663800);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWord_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663801);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWord_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663802);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordFinished_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663803);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordFinished_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663804);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordOffset_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663805);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordOffset_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663806);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663807);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663808);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnSentence_Public_Abstract_Virtual_New_add_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663809);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnSentence_Public_Abstract_Virtual_New_rem_Void_Action_1_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663810);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnVerse_Public_Abstract_Virtual_New_add_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663811);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnVerse_Public_Abstract_Virtual_New_rem_Void_Action_1_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663812);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnFinished_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663813);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnFinished_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663814);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPlay_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663815);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPlay_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663816);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnResume_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663817);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnResume_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663818);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnStop_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663819);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnStop_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663820);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPause_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663821);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPause_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663822);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnRepeat_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663823);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnRepeat_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663824);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickUpBar_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663825);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickUpBar_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663826);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663827);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663828);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663829);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663830);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnMidiLoaded_Public_Abstract_Virtual_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663831);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Abstract_Virtual_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663832);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_add_OnTempoChange_Public_Abstract_Virtual_New_add_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663833);
			MidiSeqKaraoke.IMidiSeqKaraokeEvents.NativeMethodInfoPtr_remove_OnTempoChange_Public_Abstract_Virtual_New_rem_Void_Action_1_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeEvents>.NativeClassPtr, 100663834);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiSeqKaraokeEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_add_OnInitialized_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnInitialized_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_add_OnWord_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnWord_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_add_OnWordFinished_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordFinished_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffset_Public_Abstract_Virtual_New_add_Void_Action_1_WordText_0;

		// Token: 0x0400031F RID: 799
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffset_Public_Abstract_Virtual_New_rem_Void_Action_1_WordText_0;

		// Token: 0x04000320 RID: 800
		private static readonly IntPtr NativeMethodInfoPtr_add_OnWordOffsetFinished_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000321 RID: 801
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnWordOffsetFinished_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x04000322 RID: 802
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSentence_Public_Abstract_Virtual_New_add_Void_Action_1_SentenceText_0;

		// Token: 0x04000323 RID: 803
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSentence_Public_Abstract_Virtual_New_rem_Void_Action_1_SentenceText_0;

		// Token: 0x04000324 RID: 804
		private static readonly IntPtr NativeMethodInfoPtr_add_OnVerse_Public_Abstract_Virtual_New_add_Void_Action_1_MidiText_0;

		// Token: 0x04000325 RID: 805
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnVerse_Public_Abstract_Virtual_New_rem_Void_Action_1_MidiText_0;

		// Token: 0x04000326 RID: 806
		private static readonly IntPtr NativeMethodInfoPtr_add_OnFinished_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000327 RID: 807
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnFinished_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x04000328 RID: 808
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPlay_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000329 RID: 809
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPlay_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400032A RID: 810
		private static readonly IntPtr NativeMethodInfoPtr_add_OnResume_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x0400032B RID: 811
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnResume_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeMethodInfoPtr_add_OnStop_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnStop_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPause_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPause_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_add_OnRepeat_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnRepeat_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPickUpBar_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickUpBar_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarBegin_Public_Abstract_Virtual_New_add_Void_Action_1_Int32_0;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarBegin_Public_Abstract_Virtual_New_rem_Void_Action_1_Int32_0;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPickupBarEnd_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPickupBarEnd_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeMethodInfoPtr_add_OnMidiLoaded_Public_Abstract_Virtual_New_add_Void_Action_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnMidiLoaded_Public_Abstract_Virtual_New_rem_Void_Action_0;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeMethodInfoPtr_add_OnTempoChange_Public_Abstract_Virtual_New_add_Void_Action_1_Single_0;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnTempoChange_Public_Abstract_Virtual_New_rem_Void_Action_1_Single_0;
	}

	// Token: 0x02000028 RID: 40
	public class IMidiSeqKaraokeCallbacks : Il2CppObjectBase
	{
		// Token: 0x0600048A RID: 1162 RVA: 0x0001743C File Offset: 0x0001563C
		[CallerCount(0)]
		public unsafe virtual void OnInitializedCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnInitializedCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0001748C File Offset: 0x0001568C
		[CallerCount(0)]
		public unsafe virtual void OnWordCallback(MidiSeqKaraoke.WordText w)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordCallback_Public_Abstract_Virtual_New_Void_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x000174F0 File Offset: 0x000156F0
		[CallerCount(0)]
		public unsafe virtual void OnWordFinishedCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordFinishedCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x00017540 File Offset: 0x00015740
		[CallerCount(0)]
		public unsafe virtual void OnWordOffsetCallback(MidiSeqKaraoke.WordText w)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordOffsetCallback_Public_Abstract_Virtual_New_Void_WordText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x000175A4 File Offset: 0x000157A4
		[CallerCount(0)]
		public unsafe virtual void OnWordOffsetFinishedCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000175F4 File Offset: 0x000157F4
		[CallerCount(0)]
		public unsafe virtual void OnSentenceCallback(MidiSeqKaraoke.SentenceText s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnSentenceCallback_Public_Abstract_Virtual_New_Void_SentenceText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x00017658 File Offset: 0x00015858
		[CallerCount(0)]
		public unsafe virtual void OnVerseCallback(MidiSeqKaraoke.MidiText t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnVerseCallback_Public_Abstract_Virtual_New_Void_MidiText_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x000176BC File Offset: 0x000158BC
		[CallerCount(0)]
		public unsafe virtual void OnFinishedCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnFinishedCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0001770C File Offset: 0x0001590C
		[CallerCount(0)]
		public unsafe virtual void OnPlayCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPlayCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0001775C File Offset: 0x0001595C
		[CallerCount(0)]
		public unsafe virtual void OnContinueCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnContinueCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x000177AC File Offset: 0x000159AC
		[CallerCount(0)]
		public unsafe virtual void OnStopCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnStopCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x000177FC File Offset: 0x000159FC
		[CallerCount(0)]
		public unsafe virtual void OnPauseCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPauseCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001784C File Offset: 0x00015A4C
		[CallerCount(0)]
		public unsafe virtual void OnRepeatCallback(int r)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref r;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnRepeatCallback_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x000178AC File Offset: 0x00015AAC
		[CallerCount(0)]
		public unsafe virtual void OnPickUpBarCallback(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickUpBarCallback_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001790C File Offset: 0x00015B0C
		[CallerCount(0)]
		public unsafe virtual void OnPickupBarBeginCallback(int p)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref p;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001796C File Offset: 0x00015B6C
		[CallerCount(0)]
		public unsafe virtual void OnPickupBarEndCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000179BC File Offset: 0x00015BBC
		[CallerCount(0)]
		public unsafe virtual void OnMidiLoadedCallback()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x00017A0C File Offset: 0x00015C0C
		[CallerCount(0)]
		public unsafe virtual void OnTempoChangeCallback(float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnTempoChangeCallback_Public_Abstract_Virtual_New_Void_Single_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00017A6C File Offset: 0x00015C6C
		// Note: this type is marked as 'beforefieldinit'.
		static IMidiSeqKaraokeCallbacks()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "IMidiSeqKaraokeCallbacks");
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnInitializedCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663835);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordCallback_Public_Abstract_Virtual_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663836);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordFinishedCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663837);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordOffsetCallback_Public_Abstract_Virtual_New_Void_WordText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663838);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663839);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnSentenceCallback_Public_Abstract_Virtual_New_Void_SentenceText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663840);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnVerseCallback_Public_Abstract_Virtual_New_Void_MidiText_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663841);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnFinishedCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663842);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPlayCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663843);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnContinueCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663844);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnStopCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663845);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPauseCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663846);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnRepeatCallback_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663847);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickUpBarCallback_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663848);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663849);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663850);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663851);
			MidiSeqKaraoke.IMidiSeqKaraokeCallbacks.NativeMethodInfoPtr_OnTempoChangeCallback_Public_Abstract_Virtual_New_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.IMidiSeqKaraokeCallbacks>.NativeClassPtr, 100663852);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00017431 File Offset: 0x00015631
		public IMidiSeqKaraokeCallbacks(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_OnInitializedCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_OnWordCallback_Public_Abstract_Virtual_New_Void_WordText_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_OnWordFinishedCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_OnWordOffsetCallback_Public_Abstract_Virtual_New_Void_WordText_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_OnWordOffsetFinishedCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr_OnSentenceCallback_Public_Abstract_Virtual_New_Void_SentenceText_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_OnVerseCallback_Public_Abstract_Virtual_New_Void_MidiText_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_OnFinishedCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_OnPlayCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_OnContinueCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_OnStopCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_OnPauseCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_OnRepeatCallback_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_OnPickUpBarCallback_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarBeginCallback_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_OnPickupBarEndCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_OnMidiLoadedCallback_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_OnTempoChangeCallback_Public_Abstract_Virtual_New_Void_Single_0;
	}

	// Token: 0x02000029 RID: 41
	public class MidiText : global::Il2CppSystem.Object
	{
		// Token: 0x0600049E RID: 1182 RVA: 0x00017BF8 File Offset: 0x00015DF8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MidiText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.MidiText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x00017C44 File Offset: 0x00015E44
		// Note: this type is marked as 'beforefieldinit'.
		static MidiText()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "MidiText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr);
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "text");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "absoluteStartTime");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "absoluteEndTime");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_deltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "deltaTime");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "finishFired");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishOffsetFired = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "finishOffsetFired");
			MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_commands = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, "commands");
			MidiSeqKaraoke.MidiText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.MidiText>.NativeClassPtr, 100663853);
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x000024BB File Offset: 0x000006BB
		public MidiText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x00017D10 File Offset: 0x00015F10
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00017D39 File Offset: 0x00015F39
		public unsafe string text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00017D60 File Offset: 0x00015F60
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x00017D88 File Offset: 0x00015F88
		public unsafe long absoluteStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteStartTime)) = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00017DAC File Offset: 0x00015FAC
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x00017DD4 File Offset: 0x00015FD4
		public unsafe long absoluteEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_absoluteEndTime)) = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00017DF8 File Offset: 0x00015FF8
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x00017E20 File Offset: 0x00016020
		public unsafe int deltaTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_deltaTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_deltaTime)) = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x00017E44 File Offset: 0x00016044
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00017E6C File Offset: 0x0001606C
		public unsafe bool finishFired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishFired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishFired)) = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00017E90 File Offset: 0x00016090
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x00017EB8 File Offset: 0x000160B8
		public unsafe bool finishOffsetFired
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishOffsetFired);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_finishOffsetFired)) = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x00017EDC File Offset: 0x000160DC
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x00017F10 File Offset: 0x00016110
		public unsafe List<string> commands
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_commands);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.MidiText.NativeFieldInfoPtr_commands), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_text;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr_absoluteStartTime;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr_absoluteEndTime;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr_deltaTime;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr_finishFired;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr_finishOffsetFired;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeFieldInfoPtr_commands;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200002A RID: 42
	public class WordText : MidiSeqKaraoke.MidiText
	{
		// Token: 0x060004AF RID: 1199 RVA: 0x00017F38 File Offset: 0x00016138
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WordText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.WordText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x00017F84 File Offset: 0x00016184
		// Note: this type is marked as 'beforefieldinit'.
		static WordText()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "WordText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr);
			MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newSentence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr, "newSentence");
			MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr, "newVerse");
			MidiSeqKaraoke.WordText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.WordText>.NativeClassPtr, 100663854);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x00017FEB File Offset: 0x000161EB
		public WordText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00017FF4 File Offset: 0x000161F4
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x0001801C File Offset: 0x0001621C
		public unsafe bool newSentence
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newSentence);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newSentence)) = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x00018040 File Offset: 0x00016240
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00018068 File Offset: 0x00016268
		public unsafe bool newVerse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newVerse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.WordText.NativeFieldInfoPtr_newVerse)) = value;
			}
		}

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeFieldInfoPtr_newSentence;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeFieldInfoPtr_newVerse;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200002B RID: 43
	public class SentenceText : MidiSeqKaraoke.MidiText
	{
		// Token: 0x060004B6 RID: 1206 RVA: 0x0001808C File Offset: 0x0001628C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SentenceText()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.SentenceText>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.SentenceText.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000180D8 File Offset: 0x000162D8
		// Note: this type is marked as 'beforefieldinit'.
		static SentenceText()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.SentenceText>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "SentenceText");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.SentenceText>.NativeClassPtr);
			MidiSeqKaraoke.SentenceText.NativeFieldInfoPtr_newVerse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.SentenceText>.NativeClassPtr, "newVerse");
			MidiSeqKaraoke.SentenceText.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.SentenceText>.NativeClassPtr, 100663855);
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00017FEB File Offset: 0x000161EB
		public SentenceText(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x0001812C File Offset: 0x0001632C
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00018154 File Offset: 0x00016354
		public unsafe bool newVerse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.SentenceText.NativeFieldInfoPtr_newVerse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MidiSeqKaraoke.SentenceText.NativeFieldInfoPtr_newVerse)) = value;
			}
		}

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeFieldInfoPtr_newVerse;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}

	// Token: 0x0200002C RID: 44
	[ObfuscatedName("MidiSeqKaraoke/<>c")]
	[Serializable]
	public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique : global::Il2CppSystem.Object
	{
		// Token: 0x060004BB RID: 1211 RVA: 0x00018178 File Offset: 0x00016378
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x000181C4 File Offset: 0x000163C4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _UpdateBars_b__11_0(bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__UpdateBars_b__11_0_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00018228 File Offset: 0x00016428
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 124676, RefRangeEnd = 124686, XrefRangeStart = 124676, XrefRangeEnd = 124686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _CallEvents_b__311_0(bool b)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__CallEvents_b__311_0_Internal_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0001828C File Offset: 0x0001648C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 943498, XrefRangeEnd = 943500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _InitializeMidiFile_b__317_0(MidiEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__InitializeMidiFile_b__317_0_Internal_Boolean_MidiEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000182F4 File Offset: 0x000164F4
		// Note: this type is marked as 'beforefieldinit'.
		static ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique()
		{
			Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MidiSeqKaraoke>.NativeClassPtr, "<>c");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr);
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, "<>9");
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, "<>9__11_0");
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__311_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, "<>9__311_0");
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__317_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, "<>9__317_0");
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, 100663857);
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__UpdateBars_b__11_0_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, 100663858);
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__CallEvents_b__311_0_Internal_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, 100663859);
			MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeMethodInfoPtr__InitializeMidiFile_b__317_0_Internal_Boolean_MidiEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>.NativeClassPtr, 100663860);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x000024BB File Offset: 0x000006BB
		public ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000183C0 File Offset: 0x000165C0
		// (set) Token: 0x060004C2 RID: 1218 RVA: 0x000183EB File Offset: 0x000165EB
		public unsafe static MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique __9
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x00018400 File Offset: 0x00016600
		// (set) Token: 0x060004C4 RID: 1220 RVA: 0x0001842B File Offset: 0x0001662B
		public unsafe static Func<bool, bool> __9__11_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00018440 File Offset: 0x00016640
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0001846B File Offset: 0x0001666B
		public unsafe static Func<bool, bool> __9__311_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__311_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__311_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00018480 File Offset: 0x00016680
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x000184AB File Offset: 0x000166AB
		public unsafe static Func<MidiEvent, bool> __9__317_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__317_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MidiEvent, bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MidiSeqKaraoke.ObjectCompilerGeneratedNPrivateSealedObFu2BoMiBoFu2BoFuUnique.NativeFieldInfoPtr___9__317_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeFieldInfoPtr___9;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeFieldInfoPtr___9__311_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeFieldInfoPtr___9__317_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeMethodInfoPtr__UpdateBars_b__11_0_Internal_Boolean_Boolean_0;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeMethodInfoPtr__CallEvents_b__311_0_Internal_Boolean_Boolean_0;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeMethodInfoPtr__InitializeMidiFile_b__317_0_Internal_Boolean_MidiEvent_0;
	}
}
