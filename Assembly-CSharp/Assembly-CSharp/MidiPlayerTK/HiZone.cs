using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x0200028F RID: 655
	public class HiZone : Object
	{
		// Token: 0x06007687 RID: 30343 RVA: 0x0027573C File Offset: 0x0027393C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 270336, RefRangeEnd = 270338, XrefRangeStart = 270335, XrefRangeEnd = 270336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiZone()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiZone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiZone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007688 RID: 30344 RVA: 0x00275788 File Offset: 0x00273988
		// Note: this type is marked as 'beforefieldinit'.
		static HiZone()
		{
			Il2CppClassPointerStore<HiZone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiZone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiZone>.NativeClassPtr);
			HiZone.NativeFieldInfoPtr_ItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "ItemId");
			HiZone.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "Index");
			HiZone.NativeFieldInfoPtr_KeyLo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "KeyLo");
			HiZone.NativeFieldInfoPtr_KeyHi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "KeyHi");
			HiZone.NativeFieldInfoPtr_VelLo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "VelLo");
			HiZone.NativeFieldInfoPtr_VelHi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "VelHi");
			HiZone.NativeFieldInfoPtr_gens = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "gens");
			HiZone.NativeFieldInfoPtr_mods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiZone>.NativeClassPtr, "mods");
			HiZone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiZone>.NativeClassPtr, 100681946);
		}

		// Token: 0x06007689 RID: 30345 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiZone(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x0600768A RID: 30346 RVA: 0x0027586C File Offset: 0x00273A6C
		// (set) Token: 0x0600768B RID: 30347 RVA: 0x00275894 File Offset: 0x00273A94
		public unsafe int ItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_ItemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_ItemId)) = value;
			}
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x0600768C RID: 30348 RVA: 0x002758B8 File Offset: 0x00273AB8
		// (set) Token: 0x0600768D RID: 30349 RVA: 0x002758E0 File Offset: 0x00273AE0
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x0600768E RID: 30350 RVA: 0x00275904 File Offset: 0x00273B04
		// (set) Token: 0x0600768F RID: 30351 RVA: 0x0027592C File Offset: 0x00273B2C
		public unsafe int KeyLo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_KeyLo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_KeyLo)) = value;
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x06007690 RID: 30352 RVA: 0x00275950 File Offset: 0x00273B50
		// (set) Token: 0x06007691 RID: 30353 RVA: 0x00275978 File Offset: 0x00273B78
		public unsafe int KeyHi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_KeyHi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_KeyHi)) = value;
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x06007692 RID: 30354 RVA: 0x0027599C File Offset: 0x00273B9C
		// (set) Token: 0x06007693 RID: 30355 RVA: 0x002759C4 File Offset: 0x00273BC4
		public unsafe int VelLo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_VelLo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_VelLo)) = value;
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x06007694 RID: 30356 RVA: 0x002759E8 File Offset: 0x00273BE8
		// (set) Token: 0x06007695 RID: 30357 RVA: 0x00275A10 File Offset: 0x00273C10
		public unsafe int VelHi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_VelHi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_VelHi)) = value;
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x06007696 RID: 30358 RVA: 0x00275A34 File Offset: 0x00273C34
		// (set) Token: 0x06007697 RID: 30359 RVA: 0x00275A68 File Offset: 0x00273C68
		public unsafe Il2CppReferenceArray<HiGen> gens
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_gens);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiGen>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_gens), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x06007698 RID: 30360 RVA: 0x00275A90 File Offset: 0x00273C90
		// (set) Token: 0x06007699 RID: 30361 RVA: 0x00275AC4 File Offset: 0x00273CC4
		public unsafe Il2CppReferenceArray<HiMod> mods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_mods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiMod>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiZone.NativeFieldInfoPtr_mods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005FBC RID: 24508
		private static readonly IntPtr NativeFieldInfoPtr_ItemId;

		// Token: 0x04005FBD RID: 24509
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04005FBE RID: 24510
		private static readonly IntPtr NativeFieldInfoPtr_KeyLo;

		// Token: 0x04005FBF RID: 24511
		private static readonly IntPtr NativeFieldInfoPtr_KeyHi;

		// Token: 0x04005FC0 RID: 24512
		private static readonly IntPtr NativeFieldInfoPtr_VelLo;

		// Token: 0x04005FC1 RID: 24513
		private static readonly IntPtr NativeFieldInfoPtr_VelHi;

		// Token: 0x04005FC2 RID: 24514
		private static readonly IntPtr NativeFieldInfoPtr_gens;

		// Token: 0x04005FC3 RID: 24515
		private static readonly IntPtr NativeFieldInfoPtr_mods;

		// Token: 0x04005FC4 RID: 24516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
