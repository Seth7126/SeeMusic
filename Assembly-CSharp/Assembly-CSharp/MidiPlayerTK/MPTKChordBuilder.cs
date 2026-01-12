using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace MidiPlayerTK
{
	// Token: 0x02000170 RID: 368
	public class MPTKChordBuilder : Object
	{
		// Token: 0x06004514 RID: 17684 RVA: 0x00172E88 File Offset: 0x00171088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 164229, XrefRangeEnd = 164230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MPTKChordBuilder(bool log = false)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref log;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordBuilder.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004515 RID: 17685 RVA: 0x00172EE8 File Offset: 0x001710E8
		[CallerCount(0)]
		public unsafe long Clamp(long val, long min, long max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref val;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordBuilder.NativeMethodInfoPtr_Clamp_Private_Int64_Int64_Int64_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004516 RID: 17686 RVA: 0x00172F70 File Offset: 0x00171170
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 164285, RefRangeEnd = 164287, XrefRangeStart = 164230, XrefRangeEnd = 164285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_BuildFromRange(MPTKRangeLib range = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(range);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromRange_Public_Void_MPTKRangeLib_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004517 RID: 17687 RVA: 0x00172FCC File Offset: 0x001711CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 164288, RefRangeEnd = 164289, XrefRangeStart = 164287, XrefRangeEnd = 164288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_BuildFromLib(MPTKChordName chordName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chordName;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_MPTKChordName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004518 RID: 17688 RVA: 0x00173020 File Offset: 0x00171220
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 164348, RefRangeEnd = 164350, XrefRangeStart = 164289, XrefRangeEnd = 164348, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MPTK_BuildFromLib(int pindex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pindex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004519 RID: 17689 RVA: 0x00173074 File Offset: 0x00171274
		// Note: this type is marked as 'beforefieldinit'.
		static MPTKChordBuilder()
		{
			Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "MPTKChordBuilder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr);
			MPTKChordBuilder.NativeFieldInfoPtr_Tonic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Tonic");
			MPTKChordBuilder.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Count");
			MPTKChordBuilder.NativeFieldInfoPtr_Degree = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Degree");
			MPTKChordBuilder.NativeFieldInfoPtr_FromLib = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "FromLib");
			MPTKChordBuilder.NativeFieldInfoPtr_Channel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Channel");
			MPTKChordBuilder.NativeFieldInfoPtr_Velocity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Velocity");
			MPTKChordBuilder.NativeFieldInfoPtr_Duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Duration");
			MPTKChordBuilder.NativeFieldInfoPtr_Delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Delay");
			MPTKChordBuilder.NativeFieldInfoPtr_Arpeggio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Arpeggio");
			MPTKChordBuilder.NativeFieldInfoPtr_Events = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "Events");
			MPTKChordBuilder.NativeFieldInfoPtr_logChord = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, "logChord");
			MPTKChordBuilder.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, 100674482);
			MPTKChordBuilder.NativeMethodInfoPtr_Clamp_Private_Int64_Int64_Int64_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, 100674483);
			MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromRange_Public_Void_MPTKRangeLib_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, 100674484);
			MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_MPTKChordName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, 100674485);
			MPTKChordBuilder.NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MPTKChordBuilder>.NativeClassPtr, 100674486);
		}

		// Token: 0x0600451A RID: 17690 RVA: 0x00003C40 File Offset: 0x00001E40
		public MPTKChordBuilder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x0600451B RID: 17691 RVA: 0x001731E4 File Offset: 0x001713E4
		// (set) Token: 0x0600451C RID: 17692 RVA: 0x0017320C File Offset: 0x0017140C
		public unsafe int Tonic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Tonic);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Tonic)) = value;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x0600451D RID: 17693 RVA: 0x00173230 File Offset: 0x00171430
		// (set) Token: 0x0600451E RID: 17694 RVA: 0x00173258 File Offset: 0x00171458
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x0600451F RID: 17695 RVA: 0x0017327C File Offset: 0x0017147C
		// (set) Token: 0x06004520 RID: 17696 RVA: 0x001732A4 File Offset: 0x001714A4
		public unsafe int Degree
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Degree);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Degree)) = value;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06004521 RID: 17697 RVA: 0x001732C8 File Offset: 0x001714C8
		// (set) Token: 0x06004522 RID: 17698 RVA: 0x001732F0 File Offset: 0x001714F0
		public unsafe int FromLib
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_FromLib);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_FromLib)) = value;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06004523 RID: 17699 RVA: 0x00173314 File Offset: 0x00171514
		// (set) Token: 0x06004524 RID: 17700 RVA: 0x0017333C File Offset: 0x0017153C
		public unsafe int Channel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Channel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Channel)) = value;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x00173360 File Offset: 0x00171560
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x00173388 File Offset: 0x00171588
		public unsafe int Velocity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Velocity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Velocity)) = value;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x001733AC File Offset: 0x001715AC
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x001733D4 File Offset: 0x001715D4
		public unsafe long Duration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Duration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Duration)) = value;
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06004529 RID: 17705 RVA: 0x001733F8 File Offset: 0x001715F8
		// (set) Token: 0x0600452A RID: 17706 RVA: 0x00173420 File Offset: 0x00171620
		public unsafe long Delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Delay)) = value;
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x0600452B RID: 17707 RVA: 0x00173444 File Offset: 0x00171644
		// (set) Token: 0x0600452C RID: 17708 RVA: 0x0017346C File Offset: 0x0017166C
		public unsafe long Arpeggio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Arpeggio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Arpeggio)) = value;
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x0600452D RID: 17709 RVA: 0x00173490 File Offset: 0x00171690
		// (set) Token: 0x0600452E RID: 17710 RVA: 0x001734C4 File Offset: 0x001716C4
		public unsafe List<MPTKEvent> Events
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Events);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<MPTKEvent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_Events), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600452F RID: 17711 RVA: 0x001734EC File Offset: 0x001716EC
		// (set) Token: 0x06004530 RID: 17712 RVA: 0x00173514 File Offset: 0x00171714
		public unsafe bool logChord
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_logChord);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MPTKChordBuilder.NativeFieldInfoPtr_logChord)) = value;
			}
		}

		// Token: 0x0400388B RID: 14475
		private static readonly IntPtr NativeFieldInfoPtr_Tonic;

		// Token: 0x0400388C RID: 14476
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x0400388D RID: 14477
		private static readonly IntPtr NativeFieldInfoPtr_Degree;

		// Token: 0x0400388E RID: 14478
		private static readonly IntPtr NativeFieldInfoPtr_FromLib;

		// Token: 0x0400388F RID: 14479
		private static readonly IntPtr NativeFieldInfoPtr_Channel;

		// Token: 0x04003890 RID: 14480
		private static readonly IntPtr NativeFieldInfoPtr_Velocity;

		// Token: 0x04003891 RID: 14481
		private static readonly IntPtr NativeFieldInfoPtr_Duration;

		// Token: 0x04003892 RID: 14482
		private static readonly IntPtr NativeFieldInfoPtr_Delay;

		// Token: 0x04003893 RID: 14483
		private static readonly IntPtr NativeFieldInfoPtr_Arpeggio;

		// Token: 0x04003894 RID: 14484
		private static readonly IntPtr NativeFieldInfoPtr_Events;

		// Token: 0x04003895 RID: 14485
		private static readonly IntPtr NativeFieldInfoPtr_logChord;

		// Token: 0x04003896 RID: 14486
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

		// Token: 0x04003897 RID: 14487
		private static readonly IntPtr NativeMethodInfoPtr_Clamp_Private_Int64_Int64_Int64_Int64_0;

		// Token: 0x04003898 RID: 14488
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BuildFromRange_Public_Void_MPTKRangeLib_0;

		// Token: 0x04003899 RID: 14489
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_MPTKChordName_0;

		// Token: 0x0400389A RID: 14490
		private static readonly IntPtr NativeMethodInfoPtr_MPTK_BuildFromLib_Public_Void_Int32_0;

		// Token: 0x02000171 RID: 369
		public enum Modifier3
		{
			// Token: 0x0400389C RID: 14492
			Maj,
			// Token: 0x0400389D RID: 14493
			Min,
			// Token: 0x0400389E RID: 14494
			Dim,
			// Token: 0x0400389F RID: 14495
			DimHalf,
			// Token: 0x040038A0 RID: 14496
			Aug,
			// Token: 0x040038A1 RID: 14497
			Sus2,
			// Token: 0x040038A2 RID: 14498
			Sus4
		}

		// Token: 0x02000172 RID: 370
		public enum Modifier4
		{
			// Token: 0x040038A4 RID: 14500
			Maj6,
			// Token: 0x040038A5 RID: 14501
			Min6,
			// Token: 0x040038A6 RID: 14502
			Maj7,
			// Token: 0x040038A7 RID: 14503
			Min7
		}
	}
}
