using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000512 RID: 1298
	public sealed class InternalFE : Object
	{
		// Token: 0x060040CE RID: 16590 RVA: 0x00160C0C File Offset: 0x0015EE0C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InternalFE()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InternalFE>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InternalFE.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x00160C58 File Offset: 0x0015EE58
		// Note: this type is marked as 'beforefieldinit'.
		static InternalFE()
		{
			Il2CppClassPointerStore<InternalFE>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "InternalFE");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InternalFE>.NativeClassPtr);
			InternalFE.NativeFieldInfoPtr_FEtypeFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalFE>.NativeClassPtr, "FEtypeFormat");
			InternalFE.NativeFieldInfoPtr_FEassemblyFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalFE>.NativeClassPtr, "FEassemblyFormat");
			InternalFE.NativeFieldInfoPtr_FEsecurityLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalFE>.NativeClassPtr, "FEsecurityLevel");
			InternalFE.NativeFieldInfoPtr_FEserializerTypeEnum = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InternalFE>.NativeClassPtr, "FEserializerTypeEnum");
			InternalFE.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InternalFE>.NativeClassPtr, 100671979);
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x0000215C File Offset: 0x0000035C
		public InternalFE(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x060040D1 RID: 16593 RVA: 0x00160CEC File Offset: 0x0015EEEC
		// (set) Token: 0x060040D2 RID: 16594 RVA: 0x00160D14 File Offset: 0x0015EF14
		public unsafe FormatterTypeStyle FEtypeFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEtypeFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEtypeFormat)) = value;
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x060040D3 RID: 16595 RVA: 0x00160D38 File Offset: 0x0015EF38
		// (set) Token: 0x060040D4 RID: 16596 RVA: 0x00160D60 File Offset: 0x0015EF60
		public unsafe FormatterAssemblyStyle FEassemblyFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEassemblyFormat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEassemblyFormat)) = value;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x060040D5 RID: 16597 RVA: 0x00160D84 File Offset: 0x0015EF84
		// (set) Token: 0x060040D6 RID: 16598 RVA: 0x00160DAC File Offset: 0x0015EFAC
		public unsafe TypeFilterLevel FEsecurityLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEsecurityLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEsecurityLevel)) = value;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x060040D7 RID: 16599 RVA: 0x00160DD0 File Offset: 0x0015EFD0
		// (set) Token: 0x060040D8 RID: 16600 RVA: 0x00160DF8 File Offset: 0x0015EFF8
		public unsafe InternalSerializerTypeE FEserializerTypeEnum
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEserializerTypeEnum);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InternalFE.NativeFieldInfoPtr_FEserializerTypeEnum)) = value;
			}
		}

		// Token: 0x04003643 RID: 13891
		private static readonly IntPtr NativeFieldInfoPtr_FEtypeFormat;

		// Token: 0x04003644 RID: 13892
		private static readonly IntPtr NativeFieldInfoPtr_FEassemblyFormat;

		// Token: 0x04003645 RID: 13893
		private static readonly IntPtr NativeFieldInfoPtr_FEsecurityLevel;

		// Token: 0x04003646 RID: 13894
		private static readonly IntPtr NativeFieldInfoPtr_FEserializerTypeEnum;

		// Token: 0x04003647 RID: 13895
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
