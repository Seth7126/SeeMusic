using System;
using AudioSynthesis.Bank.Components;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank.Descriptors
{
	// Token: 0x02000049 RID: 73
	public class FilterDescriptor : Object
	{
		// Token: 0x0600039C RID: 924 RVA: 0x00010E70 File Offset: 0x0000F070
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126499, RefRangeEnd = 1126502, XrefRangeStart = 1126498, XrefRangeEnd = 1126499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FilterDescriptor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilterDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00010EBC File Offset: 0x0000F0BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1126504, RefRangeEnd = 1126505, XrefRangeStart = 1126502, XrefRangeEnd = 1126504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Read(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilterDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00010F24 File Offset: 0x0000F124
		[CallerCount(0)]
		public unsafe void ApplyDefault()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilterDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00010F68 File Offset: 0x0000F168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126505, XrefRangeEnd = 1126507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckValidParameters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FilterDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00010FAC File Offset: 0x0000F1AC
		// Note: this type is marked as 'beforefieldinit'.
		static FilterDescriptor()
		{
			Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Descriptors", "FilterDescriptor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr);
			FilterDescriptor.NativeFieldInfoPtr_FilterMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "FilterMethod");
			FilterDescriptor.NativeFieldInfoPtr_CutOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "CutOff");
			FilterDescriptor.NativeFieldInfoPtr_Resonance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "Resonance");
			FilterDescriptor.NativeFieldInfoPtr_RootKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "RootKey");
			FilterDescriptor.NativeFieldInfoPtr_KeyTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "KeyTrack");
			FilterDescriptor.NativeFieldInfoPtr_VelTrack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, "VelTrack");
			FilterDescriptor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, 100663565);
			FilterDescriptor.NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, 100663566);
			FilterDescriptor.NativeMethodInfoPtr_ApplyDefault_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, 100663567);
			FilterDescriptor.NativeMethodInfoPtr_CheckValidParameters_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FilterDescriptor>.NativeClassPtr, 100663568);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000245C File Offset: 0x0000065C
		public FilterDescriptor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x000110A4 File Offset: 0x0000F2A4
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x000110CC File Offset: 0x0000F2CC
		public unsafe FilterTypeEnum FilterMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_FilterMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_FilterMethod)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x000110F0 File Offset: 0x0000F2F0
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00011118 File Offset: 0x0000F318
		public unsafe float CutOff
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_CutOff);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_CutOff)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x0001113C File Offset: 0x0000F33C
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00011164 File Offset: 0x0000F364
		public unsafe float Resonance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_Resonance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_Resonance)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00011188 File Offset: 0x0000F388
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x000111B0 File Offset: 0x0000F3B0
		public unsafe short RootKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_RootKey);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_RootKey)) = value;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060003AA RID: 938 RVA: 0x000111D4 File Offset: 0x0000F3D4
		// (set) Token: 0x060003AB RID: 939 RVA: 0x000111FC File Offset: 0x0000F3FC
		public unsafe short KeyTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_KeyTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_KeyTrack)) = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00011220 File Offset: 0x0000F420
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00011248 File Offset: 0x0000F448
		public unsafe short VelTrack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_VelTrack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FilterDescriptor.NativeFieldInfoPtr_VelTrack)) = value;
			}
		}

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeFieldInfoPtr_FilterMethod;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_CutOff;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_Resonance;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_RootKey;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_KeyTrack;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_VelTrack;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_Read_Public_Virtual_Final_New_Int32_BinaryReader_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_ApplyDefault_Private_Void_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_CheckValidParameters_Private_Void_0;
	}
}
