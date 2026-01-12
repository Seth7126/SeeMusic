using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020000D4 RID: 212
	public class HelperNoteRatio : Object
	{
		// Token: 0x060023C8 RID: 9160 RVA: 0x000C9160 File Offset: 0x000C7360
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 97585, XrefRangeEnd = 97590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Get(int delta, int finetune)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref delta;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finetune;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteRatio.NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060023C9 RID: 9161 RVA: 0x000C91C8 File Offset: 0x000C73C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 97590, XrefRangeEnd = 97608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteRatio.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CA RID: 9162 RVA: 0x000C91FC File Offset: 0x000C73FC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HelperNoteRatio()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteRatio.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x000C9248 File Offset: 0x000C7448
		// Note: this type is marked as 'beforefieldinit'.
		static HelperNoteRatio()
		{
			Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HelperNoteRatio");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr);
			HelperNoteRatio.NativeFieldInfoPtr_Delta = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, "Delta");
			HelperNoteRatio.NativeFieldInfoPtr_Ratio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, "Ratio");
			HelperNoteRatio.NativeFieldInfoPtr_Ratios = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, "Ratios");
			HelperNoteRatio.NativeFieldInfoPtr__ratioHalfTone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, "_ratioHalfTone");
			HelperNoteRatio.NativeFieldInfoPtr__rationCents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, "_rationCents");
			HelperNoteRatio.NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, 100669357);
			HelperNoteRatio.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, 100669358);
			HelperNoteRatio.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteRatio>.NativeClassPtr, 100669359);
		}

		// Token: 0x060023CC RID: 9164 RVA: 0x00003C40 File Offset: 0x00001E40
		public HelperNoteRatio(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x060023CD RID: 9165 RVA: 0x000C9318 File Offset: 0x000C7518
		// (set) Token: 0x060023CE RID: 9166 RVA: 0x000C9340 File Offset: 0x000C7540
		public unsafe int Delta
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteRatio.NativeFieldInfoPtr_Delta);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteRatio.NativeFieldInfoPtr_Delta)) = value;
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x060023CF RID: 9167 RVA: 0x000C9364 File Offset: 0x000C7564
		// (set) Token: 0x060023D0 RID: 9168 RVA: 0x000C938C File Offset: 0x000C758C
		public unsafe float Ratio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteRatio.NativeFieldInfoPtr_Ratio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteRatio.NativeFieldInfoPtr_Ratio)) = value;
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x060023D1 RID: 9169 RVA: 0x000C93B0 File Offset: 0x000C75B0
		// (set) Token: 0x060023D2 RID: 9170 RVA: 0x000C93DB File Offset: 0x000C75DB
		public unsafe static Il2CppStructArray<float> Ratios
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteRatio.NativeFieldInfoPtr_Ratios, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteRatio.NativeFieldInfoPtr_Ratios, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x060023D3 RID: 9171 RVA: 0x000C93F0 File Offset: 0x000C75F0
		// (set) Token: 0x060023D4 RID: 9172 RVA: 0x000C940E File Offset: 0x000C760E
		public unsafe static float _ratioHalfTone
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteRatio.NativeFieldInfoPtr__ratioHalfTone, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteRatio.NativeFieldInfoPtr__ratioHalfTone, (void*)(&value));
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x060023D5 RID: 9173 RVA: 0x000C9420 File Offset: 0x000C7620
		// (set) Token: 0x060023D6 RID: 9174 RVA: 0x000C943E File Offset: 0x000C763E
		public unsafe static float _rationCents
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteRatio.NativeFieldInfoPtr__rationCents, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteRatio.NativeFieldInfoPtr__rationCents, (void*)(&value));
			}
		}

		// Token: 0x04001DA8 RID: 7592
		private static readonly IntPtr NativeFieldInfoPtr_Delta;

		// Token: 0x04001DA9 RID: 7593
		private static readonly IntPtr NativeFieldInfoPtr_Ratio;

		// Token: 0x04001DAA RID: 7594
		private static readonly IntPtr NativeFieldInfoPtr_Ratios;

		// Token: 0x04001DAB RID: 7595
		private static readonly IntPtr NativeFieldInfoPtr__ratioHalfTone;

		// Token: 0x04001DAC RID: 7596
		private static readonly IntPtr NativeFieldInfoPtr__rationCents;

		// Token: 0x04001DAD RID: 7597
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Static_Single_Int32_Int32_0;

		// Token: 0x04001DAE RID: 7598
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x04001DAF RID: 7599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
