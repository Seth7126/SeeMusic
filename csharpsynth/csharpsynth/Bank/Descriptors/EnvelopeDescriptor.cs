using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000048 RID: 72
	public class EnvelopeDescriptor : Object
	{
		// Token: 0x0600036E RID: 878 RVA: 0x00010534 File Offset: 0x0000E734
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126468, RefRangeEnd = 1126471, XrefRangeStart = 1126467, XrefRangeEnd = 1126468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnvelopeDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvelopeDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00010580 File Offset: 0x0000E780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126484, RefRangeEnd = 1126485, XrefRangeStart = 1126471, XrefRangeEnd = 1126484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvelopeDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x000105E8 File Offset: 0x0000E7E8
		[CallerCount(0)]
		public unsafe void ApplyDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvelopeDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0001062C File Offset: 0x0000E82C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126485, XrefRangeEnd = 1126498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckValidParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnvelopeDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00010670 File Offset: 0x0000E870
		// Note: this type is marked as 'beforefieldinit'.
		static EnvelopeDescriptor()
		{
			Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Descriptors", "EnvelopeDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr);
			EnvelopeDescriptor.NativeFieldInfoPtr_DelayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "DelayTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_AttackTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "AttackTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_AttackGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "AttackGraph");
			EnvelopeDescriptor.NativeFieldInfoPtr_HoldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "HoldTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_DecayTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "DecayTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_DecayGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "DecayGraph");
			EnvelopeDescriptor.NativeFieldInfoPtr_SustainTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "SustainTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "ReleaseTime");
			EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "ReleaseGraph");
			EnvelopeDescriptor.NativeFieldInfoPtr_SustainLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "SustainLevel");
			EnvelopeDescriptor.NativeFieldInfoPtr_PeakLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "PeakLevel");
			EnvelopeDescriptor.NativeFieldInfoPtr_StartLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "StartLevel");
			EnvelopeDescriptor.NativeFieldInfoPtr_Depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Depth");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Delay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Delay");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Attack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Attack");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Hold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Hold");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Decay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Decay");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Sustain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Sustain");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Release = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Release");
			EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, "Vel2Depth");
			EnvelopeDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, 100663561);
			EnvelopeDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, 100663562);
			EnvelopeDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, 100663563);
			EnvelopeDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnvelopeDescriptor>.NativeClassPtr, 100663564);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000245C File Offset: 0x0000065C
		public EnvelopeDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00010880 File Offset: 0x0000EA80
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000108A8 File Offset: 0x0000EAA8
		public unsafe float DelayTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DelayTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DelayTime)) = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000376 RID: 886 RVA: 0x000108CC File Offset: 0x0000EACC
		// (set) Token: 0x06000377 RID: 887 RVA: 0x000108F4 File Offset: 0x0000EAF4
		public unsafe float AttackTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_AttackTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_AttackTime)) = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000378 RID: 888 RVA: 0x00010918 File Offset: 0x0000EB18
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00010940 File Offset: 0x0000EB40
		public unsafe short AttackGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_AttackGraph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_AttackGraph)) = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00010964 File Offset: 0x0000EB64
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0001098C File Offset: 0x0000EB8C
		public unsafe float HoldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_HoldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_HoldTime)) = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000109B0 File Offset: 0x0000EBB0
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000109D8 File Offset: 0x0000EBD8
		public unsafe float DecayTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DecayTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DecayTime)) = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000109FC File Offset: 0x0000EBFC
		// (set) Token: 0x0600037F RID: 895 RVA: 0x00010A24 File Offset: 0x0000EC24
		public unsafe short DecayGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DecayGraph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_DecayGraph)) = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000380 RID: 896 RVA: 0x00010A48 File Offset: 0x0000EC48
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00010A70 File Offset: 0x0000EC70
		public unsafe float SustainTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_SustainTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_SustainTime)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00010A94 File Offset: 0x0000EC94
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00010ABC File Offset: 0x0000ECBC
		public unsafe float ReleaseTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseTime)) = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00010B08 File Offset: 0x0000ED08
		public unsafe short ReleaseGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseGraph);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_ReleaseGraph)) = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000386 RID: 902 RVA: 0x00010B2C File Offset: 0x0000ED2C
		// (set) Token: 0x06000387 RID: 903 RVA: 0x00010B54 File Offset: 0x0000ED54
		public unsafe float SustainLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_SustainLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_SustainLevel)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00010B78 File Offset: 0x0000ED78
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00010BA0 File Offset: 0x0000EDA0
		public unsafe float PeakLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_PeakLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_PeakLevel)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00010BC4 File Offset: 0x0000EDC4
		// (set) Token: 0x0600038B RID: 907 RVA: 0x00010BEC File Offset: 0x0000EDEC
		public unsafe float StartLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_StartLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_StartLevel)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00010C10 File Offset: 0x0000EE10
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00010C38 File Offset: 0x0000EE38
		public unsafe float Depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Depth)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00010C5C File Offset: 0x0000EE5C
		// (set) Token: 0x0600038F RID: 911 RVA: 0x00010C84 File Offset: 0x0000EE84
		public unsafe float Vel2Delay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Delay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Delay)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00010CA8 File Offset: 0x0000EEA8
		// (set) Token: 0x06000391 RID: 913 RVA: 0x00010CD0 File Offset: 0x0000EED0
		public unsafe float Vel2Attack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Attack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Attack)) = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00010CF4 File Offset: 0x0000EEF4
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00010D1C File Offset: 0x0000EF1C
		public unsafe float Vel2Hold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Hold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Hold)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00010D40 File Offset: 0x0000EF40
		// (set) Token: 0x06000395 RID: 917 RVA: 0x00010D68 File Offset: 0x0000EF68
		public unsafe float Vel2Decay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Decay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Decay)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00010D8C File Offset: 0x0000EF8C
		// (set) Token: 0x06000397 RID: 919 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		public unsafe float Vel2Sustain
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Sustain);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Sustain)) = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00010DD8 File Offset: 0x0000EFD8
		// (set) Token: 0x06000399 RID: 921 RVA: 0x00010E00 File Offset: 0x0000F000
		public unsafe float Vel2Release
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Release);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Release)) = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600039A RID: 922 RVA: 0x00010E24 File Offset: 0x0000F024
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00010E4C File Offset: 0x0000F04C
		public unsafe float Vel2Depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EnvelopeDescriptor.NativeFieldInfoPtr_Vel2Depth)) = value;
			}
		}

		// Token: 0x040002DE RID: 734
		private static readonly IntPtr NativeFieldInfoPtr_DelayTime;

		// Token: 0x040002DF RID: 735
		private static readonly IntPtr NativeFieldInfoPtr_AttackTime;

		// Token: 0x040002E0 RID: 736
		private static readonly IntPtr NativeFieldInfoPtr_AttackGraph;

		// Token: 0x040002E1 RID: 737
		private static readonly IntPtr NativeFieldInfoPtr_HoldTime;

		// Token: 0x040002E2 RID: 738
		private static readonly IntPtr NativeFieldInfoPtr_DecayTime;

		// Token: 0x040002E3 RID: 739
		private static readonly IntPtr NativeFieldInfoPtr_DecayGraph;

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_SustainTime;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_ReleaseTime;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_ReleaseGraph;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_SustainLevel;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_PeakLevel;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_StartLevel;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_Depth;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Delay;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Attack;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Hold;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Decay;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Sustain;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Release;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeFieldInfoPtr_Vel2Depth;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDefault_Private_Void_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidParameters_Private_Void_0;
	}
}
