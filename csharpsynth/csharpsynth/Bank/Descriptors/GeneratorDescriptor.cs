using System;
using AudioSynthesis.Bank.Components;
using AudioSynthesis.Bank.Components.Generators;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x0200004A RID: 74
	public class GeneratorDescriptor : Object
	{
		// Token: 0x060003AE RID: 942 RVA: 0x0001126C File Offset: 0x0000F46C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1126512, RefRangeEnd = 1126514, XrefRangeStart = 1126507, XrefRangeEnd = 1126512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GeneratorDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000112B8 File Offset: 0x0000F4B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126516, RefRangeEnd = 1126517, XrefRangeStart = 1126514, XrefRangeEnd = 1126516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00011320 File Offset: 0x0000F520
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1126526, RefRangeEnd = 1126530, XrefRangeStart = 1126517, XrefRangeEnd = 1126526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Generator ToGenerator(AssetManager assets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(assets);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorDescriptor.NativeMethodInfoPtr_ToGenerator_Public_Generator_AssetManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Generator>(intPtr3) : null;
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00011390 File Offset: 0x0000F590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126530, XrefRangeEnd = 1126534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000113D4 File Offset: 0x0000F5D4
		// Note: this type is marked as 'beforefieldinit'.
		static GeneratorDescriptor()
		{
			Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Descriptors", "GeneratorDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr);
			GeneratorDescriptor.NativeFieldInfoPtr_LoopMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "LoopMethod");
			GeneratorDescriptor.NativeFieldInfoPtr_SamplerType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "SamplerType");
			GeneratorDescriptor.NativeFieldInfoPtr_AssetName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "AssetName");
			GeneratorDescriptor.NativeFieldInfoPtr_EndPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "EndPhase");
			GeneratorDescriptor.NativeFieldInfoPtr_StartPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "StartPhase");
			GeneratorDescriptor.NativeFieldInfoPtr_LoopEndPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "LoopEndPhase");
			GeneratorDescriptor.NativeFieldInfoPtr_LoopStartPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "LoopStartPhase");
			GeneratorDescriptor.NativeFieldInfoPtr_Offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "Offset");
			GeneratorDescriptor.NativeFieldInfoPtr_Period = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "Period");
			GeneratorDescriptor.NativeFieldInfoPtr_Rootkey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "Rootkey");
			GeneratorDescriptor.NativeFieldInfoPtr_KeyTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "KeyTrack");
			GeneratorDescriptor.NativeFieldInfoPtr_VelTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "VelTrack");
			GeneratorDescriptor.NativeFieldInfoPtr_Tune = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, "Tune");
			GeneratorDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, 100663569);
			GeneratorDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, 100663570);
			GeneratorDescriptor.NativeMethodInfoPtr_ToGenerator_Public_Generator_AssetManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, 100663571);
			GeneratorDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorDescriptor>.NativeClassPtr, 100663572);
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x0000245C File Offset: 0x0000065C
		public GeneratorDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00011558 File Offset: 0x0000F758
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00011580 File Offset: 0x0000F780
		public unsafe LoopModeEnum LoopMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopMethod)) = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x000115A4 File Offset: 0x0000F7A4
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x000115CC File Offset: 0x0000F7CC
		public unsafe WaveformEnum SamplerType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_SamplerType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_SamplerType)) = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060003B8 RID: 952 RVA: 0x000115F0 File Offset: 0x0000F7F0
		// (set) Token: 0x060003B9 RID: 953 RVA: 0x00011619 File Offset: 0x0000F819
		public unsafe string AssetName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_AssetName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_AssetName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060003BA RID: 954 RVA: 0x00011640 File Offset: 0x0000F840
		// (set) Token: 0x060003BB RID: 955 RVA: 0x00011668 File Offset: 0x0000F868
		public unsafe double EndPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_EndPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_EndPhase)) = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060003BC RID: 956 RVA: 0x0001168C File Offset: 0x0000F88C
		// (set) Token: 0x060003BD RID: 957 RVA: 0x000116B4 File Offset: 0x0000F8B4
		public unsafe double StartPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_StartPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_StartPhase)) = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000116D8 File Offset: 0x0000F8D8
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00011700 File Offset: 0x0000F900
		public unsafe double LoopEndPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopEndPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopEndPhase)) = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00011724 File Offset: 0x0000F924
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001174C File Offset: 0x0000F94C
		public unsafe double LoopStartPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopStartPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_LoopStartPhase)) = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00011770 File Offset: 0x0000F970
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00011798 File Offset: 0x0000F998
		public unsafe double Offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Offset)) = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000117BC File Offset: 0x0000F9BC
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x000117E4 File Offset: 0x0000F9E4
		public unsafe double Period
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Period);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Period)) = value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00011808 File Offset: 0x0000FA08
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00011830 File Offset: 0x0000FA30
		public unsafe short Rootkey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Rootkey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Rootkey)) = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00011854 File Offset: 0x0000FA54
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x0001187C File Offset: 0x0000FA7C
		public unsafe short KeyTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_KeyTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_KeyTrack)) = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000118A0 File Offset: 0x0000FAA0
		// (set) Token: 0x060003CB RID: 971 RVA: 0x000118C8 File Offset: 0x0000FAC8
		public unsafe short VelTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_VelTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_VelTrack)) = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000118EC File Offset: 0x0000FAEC
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00011914 File Offset: 0x0000FB14
		public unsafe short Tune
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Tune);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorDescriptor.NativeFieldInfoPtr_Tune)) = value;
			}
		}

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeFieldInfoPtr_LoopMethod;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeFieldInfoPtr_SamplerType;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeFieldInfoPtr_AssetName;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeFieldInfoPtr_EndPhase;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeFieldInfoPtr_StartPhase;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeFieldInfoPtr_LoopEndPhase;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeFieldInfoPtr_LoopStartPhase;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeFieldInfoPtr_Offset;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeFieldInfoPtr_Period;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeFieldInfoPtr_Rootkey;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeFieldInfoPtr_KeyTrack;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeFieldInfoPtr_VelTrack;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeFieldInfoPtr_Tune;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_ToGenerator_Public_Generator_AssetManager_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDefault_Private_Void_0;
	}
}
