using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001D5 RID: 469
	public sealed class Interpreter : Object
	{
		// Token: 0x06001159 RID: 4441 RVA: 0x000628D8 File Offset: 0x00060AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864476, XrefRangeEnd = 864484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Interpreter(string name, LocalVariables locals, InstructionArray instructions, Il2CppReferenceArray<DebugInfo> debugInfos)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Interpreter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(locals);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(instructions));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(debugInfos);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr__ctor_Internal_Void_String_LocalVariables_InstructionArray_Il2CppReferenceArray_1_DebugInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x00062988 File Offset: 0x00060B88
		public unsafe string Name
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x0600115B RID: 4443 RVA: 0x000629D4 File Offset: 0x00060BD4
		public unsafe int LocalCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_get_LocalCount_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x00062A24 File Offset: 0x00060C24
		public unsafe int ClosureSize
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 864487, RefRangeEnd = 864488, XrefRangeStart = 864484, XrefRangeEnd = 864487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_get_ClosureSize_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x00062A74 File Offset: 0x00060C74
		public unsafe InstructionArray Instructions
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_get_Instructions_Internal_get_InstructionArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new InstructionArray(intPtr);
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x00062AC0 File Offset: 0x00060CC0
		public unsafe Dictionary<ParameterExpression, LocalVariable> ClosureVariables
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr3) : null;
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00062B18 File Offset: 0x00060D18
		[CallerCount(35)]
		[CachedScanResults(RefRangeStart = 864489, RefRangeEnd = 864524, XrefRangeStart = 864488, XrefRangeEnd = 864489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Interpreter.NativeMethodInfoPtr_Run_Public_Void_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00062B74 File Offset: 0x00060D74
		// Note: this type is marked as 'beforefieldinit'.
		static Interpreter()
		{
			Il2CppClassPointerStore<Interpreter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "Interpreter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Interpreter>.NativeClassPtr);
			Interpreter.NativeFieldInfoPtr_NoValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "NoValue");
			Interpreter.NativeFieldInfoPtr__instructions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "_instructions");
			Interpreter.NativeFieldInfoPtr__objects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "_objects");
			Interpreter.NativeFieldInfoPtr__labels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "_labels");
			Interpreter.NativeFieldInfoPtr__debugInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "_debugInfos");
			Interpreter.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "<Name>k__BackingField");
			Interpreter.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "<LocalCount>k__BackingField");
			Interpreter.NativeFieldInfoPtr_field_Private_Dictionary_2_ParameterExpression_LocalVariable_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, "<ClosureVariables>k__BackingField");
			Interpreter.NativeMethodInfoPtr__ctor_Internal_Void_String_LocalVariables_InstructionArray_Il2CppReferenceArray_1_DebugInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665516);
			Interpreter.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665517);
			Interpreter.NativeMethodInfoPtr_get_LocalCount_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665518);
			Interpreter.NativeMethodInfoPtr_get_ClosureSize_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665519);
			Interpreter.NativeMethodInfoPtr_get_Instructions_Internal_get_InstructionArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665520);
			Interpreter.NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665521);
			Interpreter.NativeMethodInfoPtr_Run_Public_Void_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Interpreter>.NativeClassPtr, 100665522);
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00002075 File Offset: 0x00000275
		public Interpreter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x00062CD0 File Offset: 0x00060ED0
		// (set) Token: 0x06001163 RID: 4451 RVA: 0x00062CFB File Offset: 0x00060EFB
		public unsafe static Object NoValue
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Interpreter.NativeFieldInfoPtr_NoValue, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Interpreter.NativeFieldInfoPtr_NoValue, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x00062D10 File Offset: 0x00060F10
		// (set) Token: 0x06001165 RID: 4453 RVA: 0x00062D42 File Offset: 0x00060F42
		public InstructionArray _instructions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__instructions);
				return new InstructionArray(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__instructions), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InstructionArray>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x00062D78 File Offset: 0x00060F78
		// (set) Token: 0x06001167 RID: 4455 RVA: 0x00062DAC File Offset: 0x00060FAC
		public unsafe Il2CppReferenceArray<Object> _objects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__objects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__objects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00062DD4 File Offset: 0x00060FD4
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x00062E08 File Offset: 0x00061008
		public unsafe Il2CppStructArray<RuntimeLabel> _labels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__labels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RuntimeLabel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__labels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00062E30 File Offset: 0x00061030
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x00062E64 File Offset: 0x00061064
		public unsafe Il2CppReferenceArray<DebugInfo> _debugInfos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__debugInfos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr__debugInfos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x00062E8C File Offset: 0x0006108C
		// (set) Token: 0x0600116D RID: 4461 RVA: 0x00062EB5 File Offset: 0x000610B5
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x0600116E RID: 4462 RVA: 0x00062EDC File Offset: 0x000610DC
		// (set) Token: 0x0600116F RID: 4463 RVA: 0x00062F04 File Offset: 0x00061104
		public unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x00062F28 File Offset: 0x00061128
		// (set) Token: 0x06001171 RID: 4465 RVA: 0x00062F5C File Offset: 0x0006115C
		public unsafe Dictionary<ParameterExpression, LocalVariable> field_Private_Dictionary_2_ParameterExpression_LocalVariable_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_Dictionary_2_ParameterExpression_LocalVariable_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ParameterExpression, LocalVariable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Interpreter.NativeFieldInfoPtr_field_Private_Dictionary_2_ParameterExpression_LocalVariable_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C20 RID: 3104
		private static readonly IntPtr NativeFieldInfoPtr_NoValue;

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeFieldInfoPtr__instructions;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeFieldInfoPtr__objects;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeFieldInfoPtr__labels;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeFieldInfoPtr__debugInfos;

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Dictionary_2_ParameterExpression_LocalVariable_0;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_LocalVariables_InstructionArray_Il2CppReferenceArray_1_DebugInfo_0;

		// Token: 0x04000C29 RID: 3113
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

		// Token: 0x04000C2A RID: 3114
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalCount_Internal_get_Int32_0;

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeMethodInfoPtr_get_ClosureSize_Internal_get_Int32_0;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeMethodInfoPtr_get_Instructions_Internal_get_InstructionArray_0;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeMethodInfoPtr_get_ClosureVariables_Internal_get_Dictionary_2_ParameterExpression_LocalVariable_0;

		// Token: 0x04000C2E RID: 3118
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Void_InterpretedFrame_0;
	}
}
