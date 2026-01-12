using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000010 RID: 16
	public class MPTKChordLib : Object
	{
		// Token: 0x170000CB RID: 203
		public unsafe int this[int index]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 19806, RefRangeEnd = 19807, XrefRangeStart = 19794, XrefRangeEnd = 19806, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordLib.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000D7F0 File Offset: 0x0000B9F0
		public unsafe static List<MPTKChordLib> Chords
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 19811, RefRangeEnd = 19812, XrefRangeStart = 19807, XrefRangeEnd = 19811, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordLib.NativeMethodInfoPtr_get_Chords_Public_Static_get_List_1_MPTKChordLib_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<MPTKChordLib>>(intPtr3) : null;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000D838 File Offset: 0x0000BA38
		public unsafe static int ChordCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 19817, RefRangeEnd = 19818, XrefRangeStart = 19812, XrefRangeEnd = 19817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordLib.NativeMethodInfoPtr_get_ChordCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D87C File Offset: 0x0000BA7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 19875, RefRangeEnd = 19878, XrefRangeStart = 19818, XrefRangeEnd = 19875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init(bool log = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref log;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordLib.NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D8C4 File Offset: 0x0000BAC4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKChordLib()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordLib.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D910 File Offset: 0x0000BB10
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKChordLib()
		{
			Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKChordLib");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr);
			MPTKChordLib.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "Index");
			MPTKChordLib.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "Name");
			MPTKChordLib.NativeFieldInfoPtr_Modifier3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "Modifier3");
			MPTKChordLib.NativeFieldInfoPtr_Modifier7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "Modifier7");
			MPTKChordLib.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "Count");
			MPTKChordLib.NativeFieldInfoPtr_chord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "chord");
			MPTKChordLib.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "position");
			MPTKChordLib.NativeFieldInfoPtr_chords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, "chords");
			MPTKChordLib.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, 100663553);
			MPTKChordLib.NativeMethodInfoPtr_get_Chords_Public_Static_get_List_1_MPTKChordLib_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, 100663554);
			MPTKChordLib.NativeMethodInfoPtr_get_ChordCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, 100663555);
			MPTKChordLib.NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, 100663556);
			MPTKChordLib.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordLib>.NativeClassPtr, 100663557);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKChordLib(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000DA44 File Offset: 0x0000BC44
		// (set) Token: 0x06000297 RID: 663 RVA: 0x0000DA6C File Offset: 0x0000BC6C
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000298 RID: 664 RVA: 0x0000DA90 File Offset: 0x0000BC90
		// (set) Token: 0x06000299 RID: 665 RVA: 0x0000DAB9 File Offset: 0x0000BCB9
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000DAE0 File Offset: 0x0000BCE0
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000DB09 File Offset: 0x0000BD09
		public unsafe string Modifier3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Modifier3);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Modifier3), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000DB30 File Offset: 0x0000BD30
		// (set) Token: 0x0600029D RID: 669 RVA: 0x0000DB59 File Offset: 0x0000BD59
		public unsafe string Modifier7
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Modifier7);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Modifier7), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000DB80 File Offset: 0x0000BD80
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000DBA8 File Offset: 0x0000BDA8
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000DBCC File Offset: 0x0000BDCC
		// (set) Token: 0x060002A1 RID: 673 RVA: 0x0000DC00 File Offset: 0x0000BE00
		public unsafe Il2CppStructArray<int> chord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_chord);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_chord), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000DC28 File Offset: 0x0000BE28
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000DC5C File Offset: 0x0000BE5C
		public unsafe Il2CppStructArray<char> position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_position);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordLib.NativeFieldInfoPtr_position), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000DC84 File Offset: 0x0000BE84
		// (set) Token: 0x060002A5 RID: 677 RVA: 0x0000DCAF File Offset: 0x0000BEAF
		public unsafe static List<MPTKChordLib> chords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MPTKChordLib.NativeFieldInfoPtr_chords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKChordLib>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MPTKChordLib.NativeFieldInfoPtr_chords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeFieldInfoPtr_Modifier3;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeFieldInfoPtr_Modifier7;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeFieldInfoPtr_chord;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeFieldInfoPtr_chords;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_get_Chords_Public_Static_get_List_1_MPTKChordLib_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_get_ChordCount_Public_Static_get_Int32_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
