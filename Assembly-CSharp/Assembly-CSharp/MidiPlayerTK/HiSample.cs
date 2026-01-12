using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace MidiPlayerTK
{
	// Token: 0x020001CE RID: 462
	public class HiSample : Object
	{
		// Token: 0x06005201 RID: 20993 RVA: 0x001C0124 File Offset: 0x001BE324
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HiSample()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HiSample>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HiSample.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005202 RID: 20994 RVA: 0x001C0170 File Offset: 0x001BE370
		// Note: this type is marked as 'beforefieldinit'.
		static HiSample()
		{
			Il2CppClassPointerStore<HiSample>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MidiPlayerTK", "HiSample");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HiSample>.NativeClassPtr);
			HiSample.NativeFieldInfoPtr_ItemId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "ItemId");
			HiSample.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Index");
			HiSample.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Name");
			HiSample.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Start");
			HiSample.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "End");
			HiSample.NativeFieldInfoPtr_LoopStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "LoopStart");
			HiSample.NativeFieldInfoPtr_LoopEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "LoopEnd");
			HiSample.NativeFieldInfoPtr_Correctedloopstart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Correctedloopstart");
			HiSample.NativeFieldInfoPtr_Correctedloopend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Correctedloopend");
			HiSample.NativeFieldInfoPtr_Correctedcoarseloopstart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Correctedcoarseloopstart");
			HiSample.NativeFieldInfoPtr_Correctedcoarseloopend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Correctedcoarseloopend");
			HiSample.NativeFieldInfoPtr_SampleRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "SampleRate");
			HiSample.NativeFieldInfoPtr_OrigPitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "OrigPitch");
			HiSample.NativeFieldInfoPtr_PitchAdj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "PitchAdj");
			HiSample.NativeFieldInfoPtr_SampleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "SampleType");
			HiSample.NativeFieldInfoPtr_Data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HiSample>.NativeClassPtr, "Data");
			HiSample.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HiSample>.NativeClassPtr, 100676789);
		}

		// Token: 0x06005203 RID: 20995 RVA: 0x00003C40 File Offset: 0x00001E40
		public HiSample(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06005204 RID: 20996 RVA: 0x001C02F4 File Offset: 0x001BE4F4
		// (set) Token: 0x06005205 RID: 20997 RVA: 0x001C031C File Offset: 0x001BE51C
		public unsafe int ItemId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_ItemId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_ItemId)) = value;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06005206 RID: 20998 RVA: 0x001C0340 File Offset: 0x001BE540
		// (set) Token: 0x06005207 RID: 20999 RVA: 0x001C0368 File Offset: 0x001BE568
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06005208 RID: 21000 RVA: 0x001C038C File Offset: 0x001BE58C
		// (set) Token: 0x06005209 RID: 21001 RVA: 0x001C03B5 File Offset: 0x001BE5B5
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600520A RID: 21002 RVA: 0x001C03DC File Offset: 0x001BE5DC
		// (set) Token: 0x0600520B RID: 21003 RVA: 0x001C0404 File Offset: 0x001BE604
		public unsafe uint Start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Start)) = value;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x0600520C RID: 21004 RVA: 0x001C0428 File Offset: 0x001BE628
		// (set) Token: 0x0600520D RID: 21005 RVA: 0x001C0450 File Offset: 0x001BE650
		public unsafe uint End
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_End);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_End)) = value;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x0600520E RID: 21006 RVA: 0x001C0474 File Offset: 0x001BE674
		// (set) Token: 0x0600520F RID: 21007 RVA: 0x001C049C File Offset: 0x001BE69C
		public unsafe uint LoopStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_LoopStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_LoopStart)) = value;
			}
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06005210 RID: 21008 RVA: 0x001C04C0 File Offset: 0x001BE6C0
		// (set) Token: 0x06005211 RID: 21009 RVA: 0x001C04E8 File Offset: 0x001BE6E8
		public unsafe uint LoopEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_LoopEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_LoopEnd)) = value;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06005212 RID: 21010 RVA: 0x001C050C File Offset: 0x001BE70C
		// (set) Token: 0x06005213 RID: 21011 RVA: 0x001C0534 File Offset: 0x001BE734
		public unsafe int Correctedloopstart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedloopstart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedloopstart)) = value;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06005214 RID: 21012 RVA: 0x001C0558 File Offset: 0x001BE758
		// (set) Token: 0x06005215 RID: 21013 RVA: 0x001C0580 File Offset: 0x001BE780
		public unsafe int Correctedloopend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedloopend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedloopend)) = value;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06005216 RID: 21014 RVA: 0x001C05A4 File Offset: 0x001BE7A4
		// (set) Token: 0x06005217 RID: 21015 RVA: 0x001C05CC File Offset: 0x001BE7CC
		public unsafe int Correctedcoarseloopstart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedcoarseloopstart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedcoarseloopstart)) = value;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x06005218 RID: 21016 RVA: 0x001C05F0 File Offset: 0x001BE7F0
		// (set) Token: 0x06005219 RID: 21017 RVA: 0x001C0618 File Offset: 0x001BE818
		public unsafe int Correctedcoarseloopend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedcoarseloopend);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Correctedcoarseloopend)) = value;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600521A RID: 21018 RVA: 0x001C063C File Offset: 0x001BE83C
		// (set) Token: 0x0600521B RID: 21019 RVA: 0x001C0664 File Offset: 0x001BE864
		public unsafe uint SampleRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_SampleRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_SampleRate)) = value;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x0600521C RID: 21020 RVA: 0x001C0688 File Offset: 0x001BE888
		// (set) Token: 0x0600521D RID: 21021 RVA: 0x001C06B0 File Offset: 0x001BE8B0
		public unsafe int OrigPitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_OrigPitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_OrigPitch)) = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x0600521E RID: 21022 RVA: 0x001C06D4 File Offset: 0x001BE8D4
		// (set) Token: 0x0600521F RID: 21023 RVA: 0x001C06FC File Offset: 0x001BE8FC
		public unsafe int PitchAdj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_PitchAdj);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_PitchAdj)) = value;
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06005220 RID: 21024 RVA: 0x001C0720 File Offset: 0x001BE920
		// (set) Token: 0x06005221 RID: 21025 RVA: 0x001C0748 File Offset: 0x001BE948
		public unsafe int SampleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_SampleType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_SampleType)) = value;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06005222 RID: 21026 RVA: 0x001C076C File Offset: 0x001BE96C
		// (set) Token: 0x06005223 RID: 21027 RVA: 0x001C07A0 File Offset: 0x001BE9A0
		public unsafe Il2CppStructArray<float> Data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(HiSample.NativeFieldInfoPtr_Data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400439D RID: 17309
		private static readonly IntPtr NativeFieldInfoPtr_ItemId;

		// Token: 0x0400439E RID: 17310
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x0400439F RID: 17311
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x040043A0 RID: 17312
		private static readonly IntPtr NativeFieldInfoPtr_Start;

		// Token: 0x040043A1 RID: 17313
		private static readonly IntPtr NativeFieldInfoPtr_End;

		// Token: 0x040043A2 RID: 17314
		private static readonly IntPtr NativeFieldInfoPtr_LoopStart;

		// Token: 0x040043A3 RID: 17315
		private static readonly IntPtr NativeFieldInfoPtr_LoopEnd;

		// Token: 0x040043A4 RID: 17316
		private static readonly IntPtr NativeFieldInfoPtr_Correctedloopstart;

		// Token: 0x040043A5 RID: 17317
		private static readonly IntPtr NativeFieldInfoPtr_Correctedloopend;

		// Token: 0x040043A6 RID: 17318
		private static readonly IntPtr NativeFieldInfoPtr_Correctedcoarseloopstart;

		// Token: 0x040043A7 RID: 17319
		private static readonly IntPtr NativeFieldInfoPtr_Correctedcoarseloopend;

		// Token: 0x040043A8 RID: 17320
		private static readonly IntPtr NativeFieldInfoPtr_SampleRate;

		// Token: 0x040043A9 RID: 17321
		private static readonly IntPtr NativeFieldInfoPtr_OrigPitch;

		// Token: 0x040043AA RID: 17322
		private static readonly IntPtr NativeFieldInfoPtr_PitchAdj;

		// Token: 0x040043AB RID: 17323
		private static readonly IntPtr NativeFieldInfoPtr_SampleType;

		// Token: 0x040043AC RID: 17324
		private static readonly IntPtr NativeFieldInfoPtr_Data;

		// Token: 0x040043AD RID: 17325
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
