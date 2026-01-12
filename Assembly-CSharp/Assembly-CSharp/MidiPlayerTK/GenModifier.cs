using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000218 RID: 536
	public class GenModifier : Object
	{
		// Token: 0x060063F4 RID: 25588 RVA: 0x0021E918 File Offset: 0x0021CB18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 232687, XrefRangeEnd = 232691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float DefaultNormalizedVal(fluid_gen_type genType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref genType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenModifier.NativeMethodInfoPtr_DefaultNormalizedVal_Public_Static_Single_fluid_gen_type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060063F5 RID: 25589 RVA: 0x0021E96C File Offset: 0x0021CB6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 232726, RefRangeEnd = 232730, XrefRangeStart = 232691, XrefRangeEnd = 232726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitListGenerator()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenModifier.NativeMethodInfoPtr_InitListGenerator_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060063F6 RID: 25590 RVA: 0x0021E9A0 File Offset: 0x0021CBA0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GenModifier()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GenModifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GenModifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060063F7 RID: 25591 RVA: 0x0021E9EC File Offset: 0x0021CBEC
		// Note: this type is marked as 'beforefieldinit'.
		static GenModifier()
		{
			Il2CppClassPointerStore<GenModifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "GenModifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GenModifier>.NativeClassPtr);
			GenModifier.NativeFieldInfoPtr_RealTimeGenerator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, "RealTimeGenerator");
			GenModifier.NativeFieldInfoPtr_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, "Mode");
			GenModifier.NativeFieldInfoPtr_NormalizedVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, "NormalizedVal");
			GenModifier.NativeFieldInfoPtr_SoundFontVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, "SoundFontVal");
			GenModifier.NativeMethodInfoPtr_DefaultNormalizedVal_Public_Static_Single_fluid_gen_type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, 100679804);
			GenModifier.NativeMethodInfoPtr_InitListGenerator_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, 100679805);
			GenModifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GenModifier>.NativeClassPtr, 100679806);
		}

		// Token: 0x060063F8 RID: 25592 RVA: 0x00003C40 File Offset: 0x00001E40
		public GenModifier(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001286 RID: 4742
		// (get) Token: 0x060063F9 RID: 25593 RVA: 0x0021EAA8 File Offset: 0x0021CCA8
		// (set) Token: 0x060063FA RID: 25594 RVA: 0x0021EAD3 File Offset: 0x0021CCD3
		public unsafe static List<MPTKListItem> RealTimeGenerator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GenModifier.NativeFieldInfoPtr_RealTimeGenerator, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKListItem>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GenModifier.NativeFieldInfoPtr_RealTimeGenerator, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001287 RID: 4743
		// (get) Token: 0x060063FB RID: 25595 RVA: 0x0021EAE8 File Offset: 0x0021CCE8
		// (set) Token: 0x060063FC RID: 25596 RVA: 0x0021EB10 File Offset: 0x0021CD10
		public unsafe MPTKModeGeneratorChange Mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_Mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_Mode)) = value;
			}
		}

		// Token: 0x17001288 RID: 4744
		// (get) Token: 0x060063FD RID: 25597 RVA: 0x0021EB34 File Offset: 0x0021CD34
		// (set) Token: 0x060063FE RID: 25598 RVA: 0x0021EB5C File Offset: 0x0021CD5C
		public unsafe float NormalizedVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_NormalizedVal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_NormalizedVal)) = value;
			}
		}

		// Token: 0x17001289 RID: 4745
		// (get) Token: 0x060063FF RID: 25599 RVA: 0x0021EB80 File Offset: 0x0021CD80
		// (set) Token: 0x06006400 RID: 25600 RVA: 0x0021EBA8 File Offset: 0x0021CDA8
		public unsafe float SoundFontVal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_SoundFontVal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GenModifier.NativeFieldInfoPtr_SoundFontVal)) = value;
			}
		}

		// Token: 0x040052B8 RID: 21176
		private static readonly IntPtr NativeFieldInfoPtr_RealTimeGenerator;

		// Token: 0x040052B9 RID: 21177
		private static readonly IntPtr NativeFieldInfoPtr_Mode;

		// Token: 0x040052BA RID: 21178
		private static readonly IntPtr NativeFieldInfoPtr_NormalizedVal;

		// Token: 0x040052BB RID: 21179
		private static readonly IntPtr NativeFieldInfoPtr_SoundFontVal;

		// Token: 0x040052BC RID: 21180
		private static readonly IntPtr NativeMethodInfoPtr_DefaultNormalizedVal_Public_Static_Single_fluid_gen_type_0;

		// Token: 0x040052BD RID: 21181
		private static readonly IntPtr NativeMethodInfoPtr_InitListGenerator_Public_Static_Void_0;

		// Token: 0x040052BE RID: 21182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
