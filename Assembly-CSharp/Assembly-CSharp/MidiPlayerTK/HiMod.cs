using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x020002C8 RID: 712
	public class HiMod : Object
	{
		// Token: 0x06007FB5 RID: 32693 RVA: 0x002A64FC File Offset: 0x002A46FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 294215, RefRangeEnd = 294220, XrefRangeStart = 294100, XrefRangeEnd = 294215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float fluid_mod_get_value(fluid_channel chan, int key, int vel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chan);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref vel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiMod.NativeMethodInfoPtr_fluid_mod_get_value_Public_Single_fluid_channel_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06007FB6 RID: 32694 RVA: 0x002A658C File Offset: 0x002A478C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294220, XrefRangeEnd = 294253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HiMod.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06007FB7 RID: 32695 RVA: 0x002A65E4 File Offset: 0x002A47E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294253, XrefRangeEnd = 294272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DebugLog(string info, List<HiMod> mods)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(mods);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiMod.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_List_1_HiMod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007FB8 RID: 32696 RVA: 0x002A6648 File Offset: 0x002A4848
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiMod()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiMod>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiMod.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06007FB9 RID: 32697 RVA: 0x002A6694 File Offset: 0x002A4894
		// Note: this type is marked as 'beforefieldinit'.
		static HiMod()
		{
			Il2CppClassPointerStore<HiMod>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiMod");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiMod>.NativeClassPtr);
			HiMod.NativeFieldInfoPtr_FLUID_NUM_MOD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "FLUID_NUM_MOD");
			HiMod.NativeFieldInfoPtr_Dest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Dest");
			HiMod.NativeFieldInfoPtr_Src1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Src1");
			HiMod.NativeFieldInfoPtr_Flags1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Flags1");
			HiMod.NativeFieldInfoPtr_Src2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Src2");
			HiMod.NativeFieldInfoPtr_Flags2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Flags2");
			HiMod.NativeFieldInfoPtr_Amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "Amount");
			HiMod.NativeFieldInfoPtr_SfSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "SfSrc");
			HiMod.NativeFieldInfoPtr_SfAmtSrc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "SfAmtSrc");
			HiMod.NativeFieldInfoPtr_SfTrans = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiMod>.NativeClassPtr, "SfTrans");
			HiMod.NativeMethodInfoPtr_fluid_mod_get_value_Public_Single_fluid_channel_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiMod>.NativeClassPtr, 100683492);
			HiMod.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiMod>.NativeClassPtr, 100683493);
			HiMod.NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_List_1_HiMod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiMod>.NativeClassPtr, 100683494);
			HiMod.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiMod>.NativeClassPtr, 100683495);
		}

		// Token: 0x06007FBA RID: 32698 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiMod(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001914 RID: 6420
		// (get) Token: 0x06007FBB RID: 32699 RVA: 0x002A67DC File Offset: 0x002A49DC
		// (set) Token: 0x06007FBC RID: 32700 RVA: 0x002A67FA File Offset: 0x002A49FA
		public unsafe static int FLUID_NUM_MOD
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(HiMod.NativeFieldInfoPtr_FLUID_NUM_MOD, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HiMod.NativeFieldInfoPtr_FLUID_NUM_MOD, (void*)(&value));
			}
		}

		// Token: 0x17001915 RID: 6421
		// (get) Token: 0x06007FBD RID: 32701 RVA: 0x002A680C File Offset: 0x002A4A0C
		// (set) Token: 0x06007FBE RID: 32702 RVA: 0x002A6834 File Offset: 0x002A4A34
		public unsafe byte Dest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Dest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Dest)) = value;
			}
		}

		// Token: 0x17001916 RID: 6422
		// (get) Token: 0x06007FBF RID: 32703 RVA: 0x002A6858 File Offset: 0x002A4A58
		// (set) Token: 0x06007FC0 RID: 32704 RVA: 0x002A6880 File Offset: 0x002A4A80
		public unsafe byte Src1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Src1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Src1)) = value;
			}
		}

		// Token: 0x17001917 RID: 6423
		// (get) Token: 0x06007FC1 RID: 32705 RVA: 0x002A68A4 File Offset: 0x002A4AA4
		// (set) Token: 0x06007FC2 RID: 32706 RVA: 0x002A68CC File Offset: 0x002A4ACC
		public unsafe byte Flags1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Flags1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Flags1)) = value;
			}
		}

		// Token: 0x17001918 RID: 6424
		// (get) Token: 0x06007FC3 RID: 32707 RVA: 0x002A68F0 File Offset: 0x002A4AF0
		// (set) Token: 0x06007FC4 RID: 32708 RVA: 0x002A6918 File Offset: 0x002A4B18
		public unsafe byte Src2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Src2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Src2)) = value;
			}
		}

		// Token: 0x17001919 RID: 6425
		// (get) Token: 0x06007FC5 RID: 32709 RVA: 0x002A693C File Offset: 0x002A4B3C
		// (set) Token: 0x06007FC6 RID: 32710 RVA: 0x002A6964 File Offset: 0x002A4B64
		public unsafe byte Flags2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Flags2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Flags2)) = value;
			}
		}

		// Token: 0x1700191A RID: 6426
		// (get) Token: 0x06007FC7 RID: 32711 RVA: 0x002A6988 File Offset: 0x002A4B88
		// (set) Token: 0x06007FC8 RID: 32712 RVA: 0x002A69B0 File Offset: 0x002A4BB0
		public unsafe float Amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Amount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_Amount)) = value;
			}
		}

		// Token: 0x1700191B RID: 6427
		// (get) Token: 0x06007FC9 RID: 32713 RVA: 0x002A69D4 File Offset: 0x002A4BD4
		// (set) Token: 0x06007FCA RID: 32714 RVA: 0x002A69FC File Offset: 0x002A4BFC
		public unsafe ushort SfSrc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfSrc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfSrc)) = value;
			}
		}

		// Token: 0x1700191C RID: 6428
		// (get) Token: 0x06007FCB RID: 32715 RVA: 0x002A6A20 File Offset: 0x002A4C20
		// (set) Token: 0x06007FCC RID: 32716 RVA: 0x002A6A48 File Offset: 0x002A4C48
		public unsafe ushort SfAmtSrc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfAmtSrc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfAmtSrc)) = value;
			}
		}

		// Token: 0x1700191D RID: 6429
		// (get) Token: 0x06007FCD RID: 32717 RVA: 0x002A6A6C File Offset: 0x002A4C6C
		// (set) Token: 0x06007FCE RID: 32718 RVA: 0x002A6A94 File Offset: 0x002A4C94
		public unsafe ushort SfTrans
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfTrans);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiMod.NativeFieldInfoPtr_SfTrans)) = value;
			}
		}

		// Token: 0x0400673D RID: 26429
		private static readonly IntPtr NativeFieldInfoPtr_FLUID_NUM_MOD;

		// Token: 0x0400673E RID: 26430
		private static readonly IntPtr NativeFieldInfoPtr_Dest;

		// Token: 0x0400673F RID: 26431
		private static readonly IntPtr NativeFieldInfoPtr_Src1;

		// Token: 0x04006740 RID: 26432
		private static readonly IntPtr NativeFieldInfoPtr_Flags1;

		// Token: 0x04006741 RID: 26433
		private static readonly IntPtr NativeFieldInfoPtr_Src2;

		// Token: 0x04006742 RID: 26434
		private static readonly IntPtr NativeFieldInfoPtr_Flags2;

		// Token: 0x04006743 RID: 26435
		private static readonly IntPtr NativeFieldInfoPtr_Amount;

		// Token: 0x04006744 RID: 26436
		private static readonly IntPtr NativeFieldInfoPtr_SfSrc;

		// Token: 0x04006745 RID: 26437
		private static readonly IntPtr NativeFieldInfoPtr_SfAmtSrc;

		// Token: 0x04006746 RID: 26438
		private static readonly IntPtr NativeFieldInfoPtr_SfTrans;

		// Token: 0x04006747 RID: 26439
		private static readonly IntPtr NativeMethodInfoPtr_fluid_mod_get_value_Public_Single_fluid_channel_Int32_Int32_0;

		// Token: 0x04006748 RID: 26440
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04006749 RID: 26441
		private static readonly IntPtr NativeMethodInfoPtr_DebugLog_Public_Static_Void_String_List_1_HiMod_0;

		// Token: 0x0400674A RID: 26442
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
