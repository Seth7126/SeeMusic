using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020000C9 RID: 201
	public class HiPreset : Object
	{
		// Token: 0x060021CB RID: 8651 RVA: 0x000BED70 File Offset: 0x000BCF70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 94057, XrefRangeEnd = 94063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Description()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiPreset.NativeMethodInfoPtr_Description_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x000BEDBC File Offset: 0x000BCFBC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiPreset()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiPreset>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiPreset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x000BEE08 File Offset: 0x000BD008
		// Note: this type is marked as 'beforefieldinit'.
		static HiPreset()
		{
			Il2CppClassPointerStore<HiPreset>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiPreset");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiPreset>.NativeClassPtr);
			HiPreset.NativeFieldInfoPtr_ItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "ItemId");
			HiPreset.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Name");
			HiPreset.NativeFieldInfoPtr_Bank = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Bank");
			HiPreset.NativeFieldInfoPtr_Num = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Num");
			HiPreset.NativeFieldInfoPtr_Libr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Libr");
			HiPreset.NativeFieldInfoPtr_Genre = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Genre");
			HiPreset.NativeFieldInfoPtr_Morph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Morph");
			HiPreset.NativeFieldInfoPtr_GlobalZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "GlobalZone");
			HiPreset.NativeFieldInfoPtr_Zone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, "Zone");
			HiPreset.NativeMethodInfoPtr_Description_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, 100669040);
			HiPreset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiPreset>.NativeClassPtr, 100669041);
		}

		// Token: 0x060021CE RID: 8654 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiPreset(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x000BEF14 File Offset: 0x000BD114
		// (set) Token: 0x060021D0 RID: 8656 RVA: 0x000BEF3C File Offset: 0x000BD13C
		public unsafe int ItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_ItemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_ItemId)) = value;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x000BEF60 File Offset: 0x000BD160
		// (set) Token: 0x060021D2 RID: 8658 RVA: 0x000BEF89 File Offset: 0x000BD189
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000BEFB0 File Offset: 0x000BD1B0
		// (set) Token: 0x060021D4 RID: 8660 RVA: 0x000BEFD8 File Offset: 0x000BD1D8
		public unsafe int Bank
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Bank);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Bank)) = value;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000BEFFC File Offset: 0x000BD1FC
		// (set) Token: 0x060021D6 RID: 8662 RVA: 0x000BF024 File Offset: 0x000BD224
		public unsafe int Num
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Num);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Num)) = value;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000BF048 File Offset: 0x000BD248
		// (set) Token: 0x060021D8 RID: 8664 RVA: 0x000BF070 File Offset: 0x000BD270
		public unsafe uint Libr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Libr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Libr)) = value;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000BF094 File Offset: 0x000BD294
		// (set) Token: 0x060021DA RID: 8666 RVA: 0x000BF0BC File Offset: 0x000BD2BC
		public unsafe uint Genre
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Genre);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Genre)) = value;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000BF0E0 File Offset: 0x000BD2E0
		// (set) Token: 0x060021DC RID: 8668 RVA: 0x000BF108 File Offset: 0x000BD308
		public unsafe uint Morph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Morph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Morph)) = value;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000BF12C File Offset: 0x000BD32C
		// (set) Token: 0x060021DE RID: 8670 RVA: 0x000BF160 File Offset: 0x000BD360
		public unsafe HiZone GlobalZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_GlobalZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiZone>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_GlobalZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000BF188 File Offset: 0x000BD388
		// (set) Token: 0x060021E0 RID: 8672 RVA: 0x000BF1BC File Offset: 0x000BD3BC
		public unsafe Il2CppReferenceArray<HiZone> Zone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Zone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<HiZone>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiPreset.NativeFieldInfoPtr_Zone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001C0E RID: 7182
		private static readonly IntPtr NativeFieldInfoPtr_ItemId;

		// Token: 0x04001C0F RID: 7183
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04001C10 RID: 7184
		private static readonly IntPtr NativeFieldInfoPtr_Bank;

		// Token: 0x04001C11 RID: 7185
		private static readonly IntPtr NativeFieldInfoPtr_Num;

		// Token: 0x04001C12 RID: 7186
		private static readonly IntPtr NativeFieldInfoPtr_Libr;

		// Token: 0x04001C13 RID: 7187
		private static readonly IntPtr NativeFieldInfoPtr_Genre;

		// Token: 0x04001C14 RID: 7188
		private static readonly IntPtr NativeFieldInfoPtr_Morph;

		// Token: 0x04001C15 RID: 7189
		private static readonly IntPtr NativeFieldInfoPtr_GlobalZone;

		// Token: 0x04001C16 RID: 7190
		private static readonly IntPtr NativeFieldInfoPtr_Zone;

		// Token: 0x04001C17 RID: 7191
		private static readonly IntPtr NativeMethodInfoPtr_Description_Public_String_0;

		// Token: 0x04001C18 RID: 7192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
