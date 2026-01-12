using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace AudioSynthesis.Bank.Components.Generators
{
	// Token: 0x02000058 RID: 88
	public class GeneratorParameters : Object
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x00014908 File Offset: 0x00012B08
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1126795, RefRangeEnd = 1126798, XrefRangeStart = 1126795, XrefRangeEnd = 1126795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void QuickSetup(Generator generator)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(generator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorParameters.NativeMethodInfoPtr_QuickSetup_Public_Void_Generator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00014964 File Offset: 0x00012B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1126798, XrefRangeEnd = 1126822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GeneratorParameters.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x000149BC File Offset: 0x00012BBC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GeneratorParameters()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GeneratorParameters.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00014A08 File Offset: 0x00012C08
		// Note: this type is marked as 'beforefieldinit'.
		static GeneratorParameters()
		{
			Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr = IL2CPP.GetIl2CppClass("csharpsynth.dll", "AudioSynthesis.Bank.Components.Generators", "GeneratorParameters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr);
			GeneratorParameters.NativeFieldInfoPtr_phase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, "phase");
			GeneratorParameters.NativeFieldInfoPtr_currentStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, "currentStart");
			GeneratorParameters.NativeFieldInfoPtr_currentEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, "currentEnd");
			GeneratorParameters.NativeFieldInfoPtr_currentState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, "currentState");
			GeneratorParameters.NativeMethodInfoPtr_QuickSetup_Public_Void_Generator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, 100663640);
			GeneratorParameters.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, 100663641);
			GeneratorParameters.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GeneratorParameters>.NativeClassPtr, 100663642);
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0000245C File Offset: 0x0000065C
		public GeneratorParameters(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x00014AC4 File Offset: 0x00012CC4
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x00014AEC File Offset: 0x00012CEC
		public unsafe double phase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_phase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_phase)) = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00014B10 File Offset: 0x00012D10
		// (set) Token: 0x06000488 RID: 1160 RVA: 0x00014B38 File Offset: 0x00012D38
		public unsafe double currentStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentStart)) = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00014B5C File Offset: 0x00012D5C
		// (set) Token: 0x0600048A RID: 1162 RVA: 0x00014B84 File Offset: 0x00012D84
		public unsafe double currentEnd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentEnd);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentEnd)) = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00014BA8 File Offset: 0x00012DA8
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00014BD0 File Offset: 0x00012DD0
		public unsafe GeneratorStateEnum currentState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GeneratorParameters.NativeFieldInfoPtr_currentState)) = value;
			}
		}

		// Token: 0x040003AB RID: 939
		private static readonly IntPtr NativeFieldInfoPtr_phase;

		// Token: 0x040003AC RID: 940
		private static readonly IntPtr NativeFieldInfoPtr_currentStart;

		// Token: 0x040003AD RID: 941
		private static readonly IntPtr NativeFieldInfoPtr_currentEnd;

		// Token: 0x040003AE RID: 942
		private static readonly IntPtr NativeFieldInfoPtr_currentState;

		// Token: 0x040003AF RID: 943
		private static readonly IntPtr NativeMethodInfoPtr_QuickSetup_Public_Void_Generator_0;

		// Token: 0x040003B0 RID: 944
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040003B1 RID: 945
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
