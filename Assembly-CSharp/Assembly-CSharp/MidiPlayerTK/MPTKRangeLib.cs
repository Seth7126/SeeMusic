using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000460 RID: 1120
	public class MPTKRangeLib : Object
	{
		// Token: 0x17002768 RID: 10088
		public unsafe int this[int index]
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 483327, RefRangeEnd = 483328, XrefRangeStart = 483322, XrefRangeEnd = 483327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}
		}

		// Token: 0x0600CCDA RID: 52442 RVA: 0x0043D7B4 File Offset: 0x0043B9B4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 483334, RefRangeEnd = 483337, XrefRangeStart = 483328, XrefRangeEnd = 483334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MPTKRangeLib Range(int index, bool log = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref log;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKRangeLib>(intPtr3) : null;
		}

		// Token: 0x0600CCDB RID: 52443 RVA: 0x0043D820 File Offset: 0x0043BA20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 483337, XrefRangeEnd = 483349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MPTKRangeLib Range(MPTKRangeName index, bool log = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref log;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_MPTKRangeName_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MPTKRangeLib>(intPtr3) : null;
		}

		// Token: 0x17002769 RID: 10089
		// (get) Token: 0x0600CCDC RID: 52444 RVA: 0x0043D88C File Offset: 0x0043BA8C
		public unsafe static int RangeCount
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 483349, XrefRangeEnd = 483354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_get_RangeCount_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600CCDD RID: 52445 RVA: 0x0043D8D0 File Offset: 0x0043BAD0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 483418, RefRangeEnd = 483421, XrefRangeStart = 483354, XrefRangeEnd = 483418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init(bool log = false)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref log;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600CCDE RID: 52446 RVA: 0x0043D918 File Offset: 0x0043BB18
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 483450, RefRangeEnd = 483452, XrefRangeStart = 483421, XrefRangeEnd = 483450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildOctave(bool log = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref log;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr_BuildOctave_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600CCDF RID: 52447 RVA: 0x0043D96C File Offset: 0x0043BB6C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKRangeLib()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKRangeLib.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600CCE0 RID: 52448 RVA: 0x0043D9B8 File Offset: 0x0043BBB8
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKRangeLib()
		{
			Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKRangeLib");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr);
			MPTKRangeLib.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Index");
			MPTKRangeLib.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Name");
			MPTKRangeLib.NativeFieldInfoPtr_Short = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Short");
			MPTKRangeLib.NativeFieldInfoPtr_Flag = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Flag");
			MPTKRangeLib.NativeFieldInfoPtr_Main = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Main");
			MPTKRangeLib.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "Count");
			MPTKRangeLib.NativeFieldInfoPtr_octave = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "octave");
			MPTKRangeLib.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "position");
			MPTKRangeLib.NativeFieldInfoPtr_scales = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, "scales");
			MPTKRangeLib.NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695795);
			MPTKRangeLib.NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695796);
			MPTKRangeLib.NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_MPTKRangeName_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695797);
			MPTKRangeLib.NativeMethodInfoPtr_get_RangeCount_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695798);
			MPTKRangeLib.NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695799);
			MPTKRangeLib.NativeMethodInfoPtr_BuildOctave_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695800);
			MPTKRangeLib.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKRangeLib>.NativeClassPtr, 100695801);
		}

		// Token: 0x0600CCE1 RID: 52449 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKRangeLib(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700275F RID: 10079
		// (get) Token: 0x0600CCE2 RID: 52450 RVA: 0x0043DB28 File Offset: 0x0043BD28
		// (set) Token: 0x0600CCE3 RID: 52451 RVA: 0x0043DB50 File Offset: 0x0043BD50
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17002760 RID: 10080
		// (get) Token: 0x0600CCE4 RID: 52452 RVA: 0x0043DB74 File Offset: 0x0043BD74
		// (set) Token: 0x0600CCE5 RID: 52453 RVA: 0x0043DB9D File Offset: 0x0043BD9D
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17002761 RID: 10081
		// (get) Token: 0x0600CCE6 RID: 52454 RVA: 0x0043DBC4 File Offset: 0x0043BDC4
		// (set) Token: 0x0600CCE7 RID: 52455 RVA: 0x0043DBED File Offset: 0x0043BDED
		public unsafe string Short
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Short);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Short), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17002762 RID: 10082
		// (get) Token: 0x0600CCE8 RID: 52456 RVA: 0x0043DC14 File Offset: 0x0043BE14
		// (set) Token: 0x0600CCE9 RID: 52457 RVA: 0x0043DC3D File Offset: 0x0043BE3D
		public unsafe string Flag
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Flag);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Flag), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17002763 RID: 10083
		// (get) Token: 0x0600CCEA RID: 52458 RVA: 0x0043DC64 File Offset: 0x0043BE64
		// (set) Token: 0x0600CCEB RID: 52459 RVA: 0x0043DC8C File Offset: 0x0043BE8C
		public unsafe bool Main
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Main);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Main)) = value;
			}
		}

		// Token: 0x17002764 RID: 10084
		// (get) Token: 0x0600CCEC RID: 52460 RVA: 0x0043DCB0 File Offset: 0x0043BEB0
		// (set) Token: 0x0600CCED RID: 52461 RVA: 0x0043DCD8 File Offset: 0x0043BED8
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x17002765 RID: 10085
		// (get) Token: 0x0600CCEE RID: 52462 RVA: 0x0043DCFC File Offset: 0x0043BEFC
		// (set) Token: 0x0600CCEF RID: 52463 RVA: 0x0043DD30 File Offset: 0x0043BF30
		public unsafe Il2CppStructArray<int> octave
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_octave);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_octave), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002766 RID: 10086
		// (get) Token: 0x0600CCF0 RID: 52464 RVA: 0x0043DD58 File Offset: 0x0043BF58
		// (set) Token: 0x0600CCF1 RID: 52465 RVA: 0x0043DD8C File Offset: 0x0043BF8C
		public unsafe Il2CppStringArray position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_position);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKRangeLib.NativeFieldInfoPtr_position), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002767 RID: 10087
		// (get) Token: 0x0600CCF2 RID: 52466 RVA: 0x0043DDB4 File Offset: 0x0043BFB4
		// (set) Token: 0x0600CCF3 RID: 52467 RVA: 0x0043DDDF File Offset: 0x0043BFDF
		public unsafe static List<MPTKRangeLib> scales
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MPTKRangeLib.NativeFieldInfoPtr_scales, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKRangeLib>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MPTKRangeLib.NativeFieldInfoPtr_scales, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A637 RID: 42551
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x0400A638 RID: 42552
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x0400A639 RID: 42553
		private static readonly IntPtr NativeFieldInfoPtr_Short;

		// Token: 0x0400A63A RID: 42554
		private static readonly IntPtr NativeFieldInfoPtr_Flag;

		// Token: 0x0400A63B RID: 42555
		private static readonly IntPtr NativeFieldInfoPtr_Main;

		// Token: 0x0400A63C RID: 42556
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x0400A63D RID: 42557
		private static readonly IntPtr NativeFieldInfoPtr_octave;

		// Token: 0x0400A63E RID: 42558
		private static readonly IntPtr NativeFieldInfoPtr_position;

		// Token: 0x0400A63F RID: 42559
		private static readonly IntPtr NativeFieldInfoPtr_scales;

		// Token: 0x0400A640 RID: 42560
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_get_Int32_Int32_0;

		// Token: 0x0400A641 RID: 42561
		private static readonly IntPtr NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_Int32_Boolean_0;

		// Token: 0x0400A642 RID: 42562
		private static readonly IntPtr NativeMethodInfoPtr_Range_Public_Static_MPTKRangeLib_MPTKRangeName_Boolean_0;

		// Token: 0x0400A643 RID: 42563
		private static readonly IntPtr NativeMethodInfoPtr_get_RangeCount_Public_Static_get_Int32_0;

		// Token: 0x0400A644 RID: 42564
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Static_Void_Boolean_0;

		// Token: 0x0400A645 RID: 42565
		private static readonly IntPtr NativeMethodInfoPtr_BuildOctave_Private_Void_Boolean_0;

		// Token: 0x0400A646 RID: 42566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
