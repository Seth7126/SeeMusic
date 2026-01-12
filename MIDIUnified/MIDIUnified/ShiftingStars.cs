using System;
using ForieroEngine.MIDIUnified;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

// Token: 0x0200000E RID: 14
public class ShiftingStars : MonoBehaviour
{
	// Token: 0x060000D2 RID: 210 RVA: 0x000054DC File Offset: 0x000036DC
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942387, XrefRangeEnd = 942396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Start()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShiftingStars.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00005520 File Offset: 0x00003720
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942396, XrefRangeEnd = 942411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void Update()
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShiftingStars.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x00005564 File Offset: 0x00003764
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942411, XrefRangeEnd = 942425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe ShiftingStars()
		: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr))
	{
		IntPtr* ptr = null;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShiftingStars.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000055B0 File Offset: 0x000037B0
	[CallerCount(0)]
	[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 942425, XrefRangeEnd = 942456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
	public unsafe void _Start_b__4_0(int aMidiId, int aValue, int aChannel)
	{
		IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
		IntPtr* ptr;
		checked
		{
			ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
			*ptr = ref aMidiId;
		}
		ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aValue;
		ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref aChannel;
		IntPtr intPtr2;
		IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShiftingStars.NativeMethodInfoPtr__Start_b__4_0_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
		Il2CppException.RaiseExceptionIfNecessary(intPtr2);
	}

	// Token: 0x060000D6 RID: 214 RVA: 0x0000562C File Offset: 0x0000382C
	// Note: this type is marked as 'beforefieldinit'.
	static ShiftingStars()
	{
		Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "", "ShiftingStars");
		IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr);
		ShiftingStars.NativeFieldInfoPtr_PREFAB_stars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, "PREFAB_stars");
		ShiftingStars.NativeFieldInfoPtr_seq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, "seq");
		ShiftingStars.NativeFieldInfoPtr_systems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, "systems");
		ShiftingStars.NativeFieldInfoPtr_midiEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, "midiEvents");
		ShiftingStars.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, 100663371);
		ShiftingStars.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, 100663372);
		ShiftingStars.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, 100663373);
		ShiftingStars.NativeMethodInfoPtr__Start_b__4_0_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShiftingStars>.NativeClassPtr, 100663374);
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00002160 File Offset: 0x00000360
	public ShiftingStars(IntPtr pointer)
		: base(pointer)
	{
	}

	// Token: 0x1700003D RID: 61
	// (get) Token: 0x060000D8 RID: 216 RVA: 0x000056FC File Offset: 0x000038FC
	// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005730 File Offset: 0x00003930
	public unsafe GameObject PREFAB_stars
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_PREFAB_stars);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_PREFAB_stars), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700003E RID: 62
	// (get) Token: 0x060000DA RID: 218 RVA: 0x00005758 File Offset: 0x00003958
	// (set) Token: 0x060000DB RID: 219 RVA: 0x0000578C File Offset: 0x0000398C
	public unsafe MidiSeqKaraokeScript seq
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_seq);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiSeqKaraokeScript>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_seq), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x1700003F RID: 63
	// (get) Token: 0x060000DC RID: 220 RVA: 0x000057B4 File Offset: 0x000039B4
	// (set) Token: 0x060000DD RID: 221 RVA: 0x000057E8 File Offset: 0x000039E8
	public unsafe List<ParticleSystem> systems
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_systems);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ParticleSystem>>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_systems), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x17000040 RID: 64
	// (get) Token: 0x060000DE RID: 222 RVA: 0x00005810 File Offset: 0x00003A10
	// (set) Token: 0x060000DF RID: 223 RVA: 0x00005844 File Offset: 0x00003A44
	public unsafe MidiEvents midiEvents
	{
		get
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_midiEvents);
			IntPtr intPtr2 = *intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<MidiEvents>(intPtr2) : null;
		}
		set
		{
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ShiftingStars.NativeFieldInfoPtr_midiEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
		}
	}

	// Token: 0x04000082 RID: 130
	private static readonly IntPtr NativeFieldInfoPtr_PREFAB_stars;

	// Token: 0x04000083 RID: 131
	private static readonly IntPtr NativeFieldInfoPtr_seq;

	// Token: 0x04000084 RID: 132
	private static readonly IntPtr NativeFieldInfoPtr_systems;

	// Token: 0x04000085 RID: 133
	private static readonly IntPtr NativeFieldInfoPtr_midiEvents;

	// Token: 0x04000086 RID: 134
	private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

	// Token: 0x04000087 RID: 135
	private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

	// Token: 0x04000088 RID: 136
	private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

	// Token: 0x04000089 RID: 137
	private static readonly IntPtr NativeMethodInfoPtr__Start_b__4_0_Private_Void_Int32_Int32_Int32_0;
}
