using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000448 RID: 1096
	public class HelperNoteLabel : Object
	{
		// Token: 0x0600C77D RID: 51069 RVA: 0x0041DEFC File Offset: 0x0041C0FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 470318, XrefRangeEnd = 470334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSharp(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_IsSharp_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600C77E RID: 51070 RVA: 0x0041DF50 File Offset: 0x0041C150
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 470334, RefRangeEnd = 470348, XrefRangeStart = 470334, XrefRangeEnd = 470334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int NoteNumber(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_NoteNumber_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600C77F RID: 51071 RVA: 0x0041DFA4 File Offset: 0x0041C1A4
		[CallerCount(0)]
		public unsafe static int OctaveNumber(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_OctaveNumber_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600C780 RID: 51072 RVA: 0x0041DFF8 File Offset: 0x0041C1F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 470360, RefRangeEnd = 470363, XrefRangeStart = 470348, XrefRangeEnd = 470360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LabelC4FromMidi(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_LabelC4FromMidi_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600C781 RID: 51073 RVA: 0x0041E048 File Offset: 0x0041C248
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 470381, RefRangeEnd = 470389, XrefRangeStart = 470363, XrefRangeEnd = 470381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LabelFromMidi(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_LabelFromMidi_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600C782 RID: 51074 RVA: 0x0041E098 File Offset: 0x0041C298
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 470389, XrefRangeEnd = 470404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LabelFromEcart(int valueNote)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref valueNote;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_LabelFromEcart_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600C783 RID: 51075 RVA: 0x0041E0E8 File Offset: 0x0041C2E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 470404, XrefRangeEnd = 470419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string LabelPercussion(int midiValue)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref midiValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_LabelPercussion_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600C784 RID: 51076 RVA: 0x0041E138 File Offset: 0x0041C338
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 472201, RefRangeEnd = 472206, XrefRangeStart = 470419, XrefRangeEnd = 472201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr_Init_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C785 RID: 51077 RVA: 0x0041E16C File Offset: 0x0041C36C
		[CallerCount(77)]
		[CachedScanResults(RefRangeStart = 472211, RefRangeEnd = 472288, XrefRangeStart = 472206, XrefRangeEnd = 472211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HelperNoteLabel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HelperNoteLabel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600C786 RID: 51078 RVA: 0x0041E1B8 File Offset: 0x0041C3B8
		// Note: this type is marked as 'beforefieldinit'.
		static HelperNoteLabel()
		{
			Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HelperNoteLabel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr);
			HelperNoteLabel.NativeFieldInfoPtr_Midi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "Midi");
			HelperNoteLabel.NativeFieldInfoPtr_Label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "Label");
			HelperNoteLabel.NativeFieldInfoPtr_Sharp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "Sharp");
			HelperNoteLabel.NativeFieldInfoPtr_IsNoteC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "IsNoteC");
			HelperNoteLabel.NativeFieldInfoPtr_Drum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "Drum");
			HelperNoteLabel.NativeFieldInfoPtr_ListNote = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "ListNote");
			HelperNoteLabel.NativeFieldInfoPtr_ListEcart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "ListEcart");
			HelperNoteLabel.NativeFieldInfoPtr__ratioHalfTone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, "_ratioHalfTone");
			HelperNoteLabel.NativeMethodInfoPtr_IsSharp_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694911);
			HelperNoteLabel.NativeMethodInfoPtr_NoteNumber_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694912);
			HelperNoteLabel.NativeMethodInfoPtr_OctaveNumber_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694913);
			HelperNoteLabel.NativeMethodInfoPtr_LabelC4FromMidi_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694914);
			HelperNoteLabel.NativeMethodInfoPtr_LabelFromMidi_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694915);
			HelperNoteLabel.NativeMethodInfoPtr_LabelFromEcart_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694916);
			HelperNoteLabel.NativeMethodInfoPtr_LabelPercussion_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694917);
			HelperNoteLabel.NativeMethodInfoPtr_Init_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694918);
			HelperNoteLabel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HelperNoteLabel>.NativeClassPtr, 100694919);
		}

		// Token: 0x0600C787 RID: 51079 RVA: 0x00003C40 File Offset: 0x00001E40
		public HelperNoteLabel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002665 RID: 9829
		// (get) Token: 0x0600C788 RID: 51080 RVA: 0x0041E33C File Offset: 0x0041C53C
		// (set) Token: 0x0600C789 RID: 51081 RVA: 0x0041E364 File Offset: 0x0041C564
		public unsafe int Midi
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Midi);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Midi)) = value;
			}
		}

		// Token: 0x17002666 RID: 9830
		// (get) Token: 0x0600C78A RID: 51082 RVA: 0x0041E388 File Offset: 0x0041C588
		// (set) Token: 0x0600C78B RID: 51083 RVA: 0x0041E3B1 File Offset: 0x0041C5B1
		public unsafe string Label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Label);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Label), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17002667 RID: 9831
		// (get) Token: 0x0600C78C RID: 51084 RVA: 0x0041E3D8 File Offset: 0x0041C5D8
		// (set) Token: 0x0600C78D RID: 51085 RVA: 0x0041E400 File Offset: 0x0041C600
		public unsafe bool Sharp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Sharp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Sharp)) = value;
			}
		}

		// Token: 0x17002668 RID: 9832
		// (get) Token: 0x0600C78E RID: 51086 RVA: 0x0041E424 File Offset: 0x0041C624
		// (set) Token: 0x0600C78F RID: 51087 RVA: 0x0041E44C File Offset: 0x0041C64C
		public unsafe bool IsNoteC
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_IsNoteC);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_IsNoteC)) = value;
			}
		}

		// Token: 0x17002669 RID: 9833
		// (get) Token: 0x0600C790 RID: 51088 RVA: 0x0041E470 File Offset: 0x0041C670
		// (set) Token: 0x0600C791 RID: 51089 RVA: 0x0041E499 File Offset: 0x0041C699
		public unsafe string Drum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Drum);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HelperNoteLabel.NativeFieldInfoPtr_Drum), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700266A RID: 9834
		// (get) Token: 0x0600C792 RID: 51090 RVA: 0x0041E4C0 File Offset: 0x0041C6C0
		// (set) Token: 0x0600C793 RID: 51091 RVA: 0x0041E4EB File Offset: 0x0041C6EB
		public unsafe static List<HelperNoteLabel> ListNote
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteLabel.NativeFieldInfoPtr_ListNote, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<HelperNoteLabel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteLabel.NativeFieldInfoPtr_ListNote, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700266B RID: 9835
		// (get) Token: 0x0600C794 RID: 51092 RVA: 0x0041E500 File Offset: 0x0041C700
		// (set) Token: 0x0600C795 RID: 51093 RVA: 0x0041E52B File Offset: 0x0041C72B
		public unsafe static List<HelperNoteLabel> ListEcart
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteLabel.NativeFieldInfoPtr_ListEcart, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<HelperNoteLabel>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteLabel.NativeFieldInfoPtr_ListEcart, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700266C RID: 9836
		// (get) Token: 0x0600C796 RID: 51094 RVA: 0x0041E540 File Offset: 0x0041C740
		// (set) Token: 0x0600C797 RID: 51095 RVA: 0x0041E55E File Offset: 0x0041C75E
		public unsafe static float _ratioHalfTone
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(HelperNoteLabel.NativeFieldInfoPtr__ratioHalfTone, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HelperNoteLabel.NativeFieldInfoPtr__ratioHalfTone, (void*)(&value));
			}
		}

		// Token: 0x0400A1CA RID: 41418
		private static readonly IntPtr NativeFieldInfoPtr_Midi;

		// Token: 0x0400A1CB RID: 41419
		private static readonly IntPtr NativeFieldInfoPtr_Label;

		// Token: 0x0400A1CC RID: 41420
		private static readonly IntPtr NativeFieldInfoPtr_Sharp;

		// Token: 0x0400A1CD RID: 41421
		private static readonly IntPtr NativeFieldInfoPtr_IsNoteC;

		// Token: 0x0400A1CE RID: 41422
		private static readonly IntPtr NativeFieldInfoPtr_Drum;

		// Token: 0x0400A1CF RID: 41423
		private static readonly IntPtr NativeFieldInfoPtr_ListNote;

		// Token: 0x0400A1D0 RID: 41424
		private static readonly IntPtr NativeFieldInfoPtr_ListEcart;

		// Token: 0x0400A1D1 RID: 41425
		private static readonly IntPtr NativeFieldInfoPtr__ratioHalfTone;

		// Token: 0x0400A1D2 RID: 41426
		private static readonly IntPtr NativeMethodInfoPtr_IsSharp_Public_Static_Boolean_Int32_0;

		// Token: 0x0400A1D3 RID: 41427
		private static readonly IntPtr NativeMethodInfoPtr_NoteNumber_Public_Static_Int32_Int32_0;

		// Token: 0x0400A1D4 RID: 41428
		private static readonly IntPtr NativeMethodInfoPtr_OctaveNumber_Public_Static_Int32_Int32_0;

		// Token: 0x0400A1D5 RID: 41429
		private static readonly IntPtr NativeMethodInfoPtr_LabelC4FromMidi_Public_Static_String_Int32_0;

		// Token: 0x0400A1D6 RID: 41430
		private static readonly IntPtr NativeMethodInfoPtr_LabelFromMidi_Public_Static_String_Int32_0;

		// Token: 0x0400A1D7 RID: 41431
		private static readonly IntPtr NativeMethodInfoPtr_LabelFromEcart_Public_Static_String_Int32_0;

		// Token: 0x0400A1D8 RID: 41432
		private static readonly IntPtr NativeMethodInfoPtr_LabelPercussion_Public_Static_String_Int32_0;

		// Token: 0x0400A1D9 RID: 41433
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_0;

		// Token: 0x0400A1DA RID: 41434
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
