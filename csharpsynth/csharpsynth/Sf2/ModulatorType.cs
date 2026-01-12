using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace AudioSynthesis.Sf2
{
	// Token: 0x02000025 RID: 37
	public class ModulatorType : Object
	{
		// Token: 0x06000162 RID: 354 RVA: 0x00007B0C File Offset: 0x00005D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124653, XrefRangeEnd = 1124654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ModulatorType(BinaryReader reader)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ModulatorType.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00007B70 File Offset: 0x00005D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1124654, XrefRangeEnd = 1124682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ModulatorType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00007BC8 File Offset: 0x00005DC8
		// Note: this type is marked as 'beforefieldinit'.
		static ModulatorType()
		{
			Il2CppClassPointerStore<ModulatorType>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Sf2", "ModulatorType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr);
			ModulatorType.NativeFieldInfoPtr_polarity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, "polarity");
			ModulatorType.NativeFieldInfoPtr_direction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, "direction");
			ModulatorType.NativeFieldInfoPtr_midiContinuousController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, "midiContinuousController");
			ModulatorType.NativeFieldInfoPtr_sourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, "sourceType");
			ModulatorType.NativeFieldInfoPtr_controllerSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, "controllerSource");
			ModulatorType.NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, 100663410);
			ModulatorType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ModulatorType>.NativeClassPtr, 100663411);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000245C File Offset: 0x0000065C
		public ModulatorType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00007C84 File Offset: 0x00005E84
		// (set) Token: 0x06000167 RID: 359 RVA: 0x00007CAC File Offset: 0x00005EAC
		public unsafe PolarityEnum polarity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_polarity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_polarity)) = value;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00007CD0 File Offset: 0x00005ED0
		// (set) Token: 0x06000169 RID: 361 RVA: 0x00007CF8 File Offset: 0x00005EF8
		public unsafe DirectionEnum direction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_direction);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_direction)) = value;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00007D1C File Offset: 0x00005F1C
		// (set) Token: 0x0600016B RID: 363 RVA: 0x00007D44 File Offset: 0x00005F44
		public unsafe bool midiContinuousController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_midiContinuousController);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_midiContinuousController)) = value;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00007D68 File Offset: 0x00005F68
		// (set) Token: 0x0600016D RID: 365 RVA: 0x00007D90 File Offset: 0x00005F90
		public unsafe SourceTypeEnum sourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_sourceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_sourceType)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00007DB4 File Offset: 0x00005FB4
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00007DDC File Offset: 0x00005FDC
		public unsafe ushort controllerSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_controllerSource);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ModulatorType.NativeFieldInfoPtr_controllerSource)) = value;
			}
		}

		// Token: 0x04000158 RID: 344
		private static readonly IntPtr NativeFieldInfoPtr_polarity;

		// Token: 0x04000159 RID: 345
		private static readonly IntPtr NativeFieldInfoPtr_direction;

		// Token: 0x0400015A RID: 346
		private static readonly IntPtr NativeFieldInfoPtr_midiContinuousController;

		// Token: 0x0400015B RID: 347
		private static readonly IntPtr NativeFieldInfoPtr_sourceType;

		// Token: 0x0400015C RID: 348
		private static readonly IntPtr NativeFieldInfoPtr_controllerSource;

		// Token: 0x0400015D RID: 349
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_BinaryReader_0;

		// Token: 0x0400015E RID: 350
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
