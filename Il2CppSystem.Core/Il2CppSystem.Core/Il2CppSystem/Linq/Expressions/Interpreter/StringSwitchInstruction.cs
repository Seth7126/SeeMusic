using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200016E RID: 366
	public sealed class StringSwitchInstruction : Instruction
	{
		// Token: 0x06000DC2 RID: 3522 RVA: 0x000531C8 File Offset: 0x000513C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577527, RefRangeEnd = 577530, XrefRangeStart = 577527, XrefRangeEnd = 577530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StringSwitchInstruction(Dictionary<string, int> cases, StrongBox<int> nullCase)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cases);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullCase);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringSwitchInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00053244 File Offset: 0x00051444
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861664, XrefRangeEnd = 861666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringSwitchInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00053290 File Offset: 0x00051490
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringSwitchInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x000532E0 File Offset: 0x000514E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 861666, XrefRangeEnd = 861672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StringSwitchInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00053348 File Offset: 0x00051548
		// Note: this type is marked as 'beforefieldinit'.
		static StringSwitchInstruction()
		{
			Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "StringSwitchInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr);
			StringSwitchInstruction.NativeFieldInfoPtr__cases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, "_cases");
			StringSwitchInstruction.NativeFieldInfoPtr__nullCase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, "_nullCase");
			StringSwitchInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, 100665125);
			StringSwitchInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, 100665126);
			StringSwitchInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, 100665127);
			StringSwitchInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StringSwitchInstruction>.NativeClassPtr, 100665128);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0004AD90 File Offset: 0x00048F90
		public StringSwitchInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000533F0 File Offset: 0x000515F0
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00053424 File Offset: 0x00051624
		public unsafe Dictionary<string, int> _cases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringSwitchInstruction.NativeFieldInfoPtr__cases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringSwitchInstruction.NativeFieldInfoPtr__cases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0005344C File Offset: 0x0005164C
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00053480 File Offset: 0x00051680
		public unsafe StrongBox<int> _nullCase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringSwitchInstruction.NativeFieldInfoPtr__nullCase);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StrongBox<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StringSwitchInstruction.NativeFieldInfoPtr__nullCase), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeFieldInfoPtr__cases;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeFieldInfoPtr__nullCase;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Dictionary_2_String_Int32_StrongBox_1_Int32_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x040009FC RID: 2556
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x040009FD RID: 2557
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;
	}
}
