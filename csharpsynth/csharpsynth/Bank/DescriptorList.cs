using System;
using AudioSynthesis.Bank.Descriptors;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Bank
{
	// Token: 0x0200003A RID: 58
	public class DescriptorList : Object
	{
		// Token: 0x06000258 RID: 600 RVA: 0x0000B89C File Offset: 0x00009A9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1125412, RefRangeEnd = 1125413, XrefRangeStart = 1125297, XrefRangeEnd = 1125412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DescriptorList(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DescriptorList.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000B900 File Offset: 0x00009B00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1125415, RefRangeEnd = 1125417, XrefRangeStart = 1125413, XrefRangeEnd = 1125415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomDescriptor FindCustomDescriptor(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DescriptorList.NativeMethodInfoPtr_FindCustomDescriptor_Public_CustomDescriptor_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CustomDescriptor>(intPtr3) : null;
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000B970 File Offset: 0x00009B70
		// Note: this type is marked as 'beforefieldinit'.
		static DescriptorList()
		{
			Il2CppClassPointerStore<DescriptorList>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank", "DescriptorList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr);
			DescriptorList.NativeFieldInfoPtr_EnvelopeDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, "EnvelopeDescriptions");
			DescriptorList.NativeFieldInfoPtr_FilterDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, "FilterDescriptions");
			DescriptorList.NativeFieldInfoPtr_LfoDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, "LfoDescriptions");
			DescriptorList.NativeFieldInfoPtr_GenDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, "GenDescriptions");
			DescriptorList.NativeFieldInfoPtr_CustomDescriptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, "CustomDescriptions");
			DescriptorList.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, 100663480);
			DescriptorList.NativeMethodInfoPtr_FindCustomDescriptor_Public_CustomDescriptor_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DescriptorList>.NativeClassPtr, 100663481);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000245C File Offset: 0x0000065C
		public DescriptorList(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600025C RID: 604 RVA: 0x0000BA2C File Offset: 0x00009C2C
		// (set) Token: 0x0600025D RID: 605 RVA: 0x0000BA60 File Offset: 0x00009C60
		public unsafe Il2CppReferenceArray<EnvelopeDescriptor> EnvelopeDescriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_EnvelopeDescriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<EnvelopeDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_EnvelopeDescriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600025E RID: 606 RVA: 0x0000BA88 File Offset: 0x00009C88
		// (set) Token: 0x0600025F RID: 607 RVA: 0x0000BABC File Offset: 0x00009CBC
		public unsafe Il2CppReferenceArray<FilterDescriptor> FilterDescriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_FilterDescriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<FilterDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_FilterDescriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000260 RID: 608 RVA: 0x0000BAE4 File Offset: 0x00009CE4
		// (set) Token: 0x06000261 RID: 609 RVA: 0x0000BB18 File Offset: 0x00009D18
		public unsafe Il2CppReferenceArray<LfoDescriptor> LfoDescriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_LfoDescriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<LfoDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_LfoDescriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000262 RID: 610 RVA: 0x0000BB40 File Offset: 0x00009D40
		// (set) Token: 0x06000263 RID: 611 RVA: 0x0000BB74 File Offset: 0x00009D74
		public unsafe Il2CppReferenceArray<GeneratorDescriptor> GenDescriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_GenDescriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GeneratorDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_GenDescriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000264 RID: 612 RVA: 0x0000BB9C File Offset: 0x00009D9C
		// (set) Token: 0x06000265 RID: 613 RVA: 0x0000BBD0 File Offset: 0x00009DD0
		public unsafe Il2CppReferenceArray<CustomDescriptor> CustomDescriptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_CustomDescriptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomDescriptor>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DescriptorList.NativeFieldInfoPtr_CustomDescriptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeFieldInfoPtr_EnvelopeDescriptions;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeFieldInfoPtr_FilterDescriptions;

		// Token: 0x04000231 RID: 561
		private static readonly IntPtr NativeFieldInfoPtr_LfoDescriptions;

		// Token: 0x04000232 RID: 562
		private static readonly IntPtr NativeFieldInfoPtr_GenDescriptions;

		// Token: 0x04000233 RID: 563
		private static readonly IntPtr NativeFieldInfoPtr_CustomDescriptions;

		// Token: 0x04000234 RID: 564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x04000235 RID: 565
		private static readonly IntPtr NativeMethodInfoPtr_FindCustomDescriptor_Public_CustomDescriptor_String_0;
	}
}
