using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020002E0 RID: 736
	public class HiGen : Object
	{
		// Token: 0x06008427 RID: 33831 RVA: 0x002C00D0 File Offset: 0x002BE2D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305913, RefRangeEnd = 305914, XrefRangeStart = 305909, XrefRangeEnd = 305913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void fluid_gen_init(Il2CppReferenceArray<HiGen> gens, fluid_channel channel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gens);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(channel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGen.NativeMethodInfoPtr_fluid_gen_init_Public_Static_Void_Il2CppReferenceArray_1_HiGen_fluid_channel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008428 RID: 33832 RVA: 0x002C0134 File Offset: 0x002BE334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305914, XrefRangeEnd = 305939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HiGen.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06008429 RID: 33833 RVA: 0x002C018C File Offset: 0x002BE38C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiGen()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiGen>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiGen.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600842A RID: 33834 RVA: 0x002C01D8 File Offset: 0x002BE3D8
		// Note: this type is marked as 'beforefieldinit'.
		static HiGen()
		{
			Il2CppClassPointerStore<HiGen>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiGen");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiGen>.NativeClassPtr);
			HiGen.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGen>.NativeClassPtr, "type");
			HiGen.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGen>.NativeClassPtr, "flags");
			HiGen.NativeFieldInfoPtr_Val = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGen>.NativeClassPtr, "Val");
			HiGen.NativeFieldInfoPtr_Mod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGen>.NativeClassPtr, "Mod");
			HiGen.NativeFieldInfoPtr_Amount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiGen>.NativeClassPtr, "Amount");
			HiGen.NativeMethodInfoPtr_fluid_gen_init_Public_Static_Void_Il2CppReferenceArray_1_HiGen_fluid_channel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGen>.NativeClassPtr, 100684338);
			HiGen.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGen>.NativeClassPtr, 100684339);
			HiGen.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiGen>.NativeClassPtr, 100684340);
		}

		// Token: 0x0600842B RID: 33835 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiGen(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170019A1 RID: 6561
		// (get) Token: 0x0600842C RID: 33836 RVA: 0x002C02A8 File Offset: 0x002BE4A8
		// (set) Token: 0x0600842D RID: 33837 RVA: 0x002C02D0 File Offset: 0x002BE4D0
		public unsafe fluid_gen_type type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_type)) = value;
			}
		}

		// Token: 0x170019A2 RID: 6562
		// (get) Token: 0x0600842E RID: 33838 RVA: 0x002C02F4 File Offset: 0x002BE4F4
		// (set) Token: 0x0600842F RID: 33839 RVA: 0x002C031C File Offset: 0x002BE51C
		public unsafe fluid_gen_flags flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x170019A3 RID: 6563
		// (get) Token: 0x06008430 RID: 33840 RVA: 0x002C0340 File Offset: 0x002BE540
		// (set) Token: 0x06008431 RID: 33841 RVA: 0x002C0368 File Offset: 0x002BE568
		public unsafe float Val
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Val);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Val)) = value;
			}
		}

		// Token: 0x170019A4 RID: 6564
		// (get) Token: 0x06008432 RID: 33842 RVA: 0x002C038C File Offset: 0x002BE58C
		// (set) Token: 0x06008433 RID: 33843 RVA: 0x002C03B4 File Offset: 0x002BE5B4
		public unsafe float Mod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Mod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Mod)) = value;
			}
		}

		// Token: 0x170019A5 RID: 6565
		// (get) Token: 0x06008434 RID: 33844 RVA: 0x002C03D8 File Offset: 0x002BE5D8
		// (set) Token: 0x06008435 RID: 33845 RVA: 0x002C040C File Offset: 0x002BE60C
		public unsafe HiGenAmount Amount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Amount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HiGenAmount>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiGen.NativeFieldInfoPtr_Amount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04006B73 RID: 27507
		private static readonly IntPtr NativeFieldInfoPtr_type;

		// Token: 0x04006B74 RID: 27508
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04006B75 RID: 27509
		private static readonly IntPtr NativeFieldInfoPtr_Val;

		// Token: 0x04006B76 RID: 27510
		private static readonly IntPtr NativeFieldInfoPtr_Mod;

		// Token: 0x04006B77 RID: 27511
		private static readonly IntPtr NativeFieldInfoPtr_Amount;

		// Token: 0x04006B78 RID: 27512
		private static readonly IntPtr NativeMethodInfoPtr_fluid_gen_init_Public_Static_Void_Il2CppReferenceArray_1_HiGen_fluid_channel_0;

		// Token: 0x04006B79 RID: 27513
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04006B7A RID: 27514
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
