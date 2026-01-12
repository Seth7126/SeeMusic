using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200025E RID: 606
	public class InitializeLocalInstruction : LocalAccessInstruction
	{
		// Token: 0x060014BC RID: 5308 RVA: 0x0007A060 File Offset: 0x00078260
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitializeLocalInstruction(int index)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0007A0BD File Offset: 0x000782BD
		// Note: this type is marked as 'beforefieldinit'.
		static InitializeLocalInstruction()
		{
			Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "InitializeLocalInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr);
			InitializeLocalInstruction.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, 100665903);
		}

		// Token: 0x060014BE RID: 5310 RVA: 0x00078C88 File Offset: 0x00076E88
		public InitializeLocalInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000E73 RID: 3699
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

		// Token: 0x0200025F RID: 607
		public sealed class Reference : InitializeLocalInstruction
		{
			// Token: 0x060014BF RID: 5311 RVA: 0x0007A0F8 File Offset: 0x000782F8
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Reference(int index)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Reference.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014C0 RID: 5312 RVA: 0x0007A158 File Offset: 0x00078358
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869091, XrefRangeEnd = 869092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Reference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014C1 RID: 5313 RVA: 0x0007A1C0 File Offset: 0x000783C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869092, XrefRangeEnd = 869096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Instruction BoxIfIndexMatches(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Reference.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
				}
			}

			// Token: 0x17000551 RID: 1361
			// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0007A228 File Offset: 0x00078428
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869096, XrefRangeEnd = 869098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Reference.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014C3 RID: 5315 RVA: 0x0007A274 File Offset: 0x00078474
			// Note: this type is marked as 'beforefieldinit'.
			static Reference()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "Reference");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr);
				InitializeLocalInstruction.Reference.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr, 100665904);
				InitializeLocalInstruction.Reference.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr, 100665905);
				InitializeLocalInstruction.Reference.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr, 100665906);
				InitializeLocalInstruction.Reference.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Reference>.NativeClassPtr, 100665907);
			}

			// Token: 0x060014C4 RID: 5316 RVA: 0x0007A2EF File Offset: 0x000784EF
			public Reference(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E74 RID: 3700
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04000E75 RID: 3701
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E76 RID: 3702
			private static readonly IntPtr NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0;

			// Token: 0x04000E77 RID: 3703
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000260 RID: 608
		public sealed class ImmutableValue : InitializeLocalInstruction
		{
			// Token: 0x060014C5 RID: 5317 RVA: 0x0007A2F8 File Offset: 0x000784F8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869098, XrefRangeEnd = 869100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ImmutableValue(int index, Object defaultValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014C6 RID: 5318 RVA: 0x0007A370 File Offset: 0x00078570
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869104, XrefRangeEnd = 869106, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014C7 RID: 5319 RVA: 0x0007A3D8 File Offset: 0x000785D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869106, XrefRangeEnd = 869111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Instruction BoxIfIndexMatches(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
				}
			}

			// Token: 0x17000553 RID: 1363
			// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0007A440 File Offset: 0x00078640
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869111, XrefRangeEnd = 869113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014C9 RID: 5321 RVA: 0x0007A48C File Offset: 0x0007868C
			// Note: this type is marked as 'beforefieldinit'.
			static ImmutableValue()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "ImmutableValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr);
				InitializeLocalInstruction.ImmutableValue.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr, "_defaultValue");
				InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr, 100665908);
				InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr, 100665909);
				InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr, 100665910);
				InitializeLocalInstruction.ImmutableValue.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableValue>.NativeClassPtr, 100665911);
			}

			// Token: 0x060014CA RID: 5322 RVA: 0x0007A2EF File Offset: 0x000784EF
			public ImmutableValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000552 RID: 1362
			// (get) Token: 0x060014CB RID: 5323 RVA: 0x0007A51C File Offset: 0x0007871C
			// (set) Token: 0x060014CC RID: 5324 RVA: 0x0007A550 File Offset: 0x00078750
			public unsafe Object _defaultValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.ImmutableValue.NativeFieldInfoPtr__defaultValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.ImmutableValue.NativeFieldInfoPtr__defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E78 RID: 3704
			private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

			// Token: 0x04000E79 RID: 3705
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0;

			// Token: 0x04000E7A RID: 3706
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E7B RID: 3707
			private static readonly IntPtr NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0;

			// Token: 0x04000E7C RID: 3708
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000261 RID: 609
		public sealed class ImmutableBox : InitializeLocalInstruction
		{
			// Token: 0x060014CD RID: 5325 RVA: 0x0007A578 File Offset: 0x00078778
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869100, XrefRangeEnd = 869104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ImmutableBox(int index, Object defaultValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014CE RID: 5326 RVA: 0x0007A5F0 File Offset: 0x000787F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869113, XrefRangeEnd = 869121, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000555 RID: 1365
			// (get) Token: 0x060014CF RID: 5327 RVA: 0x0007A658 File Offset: 0x00078858
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869121, XrefRangeEnd = 869123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014D0 RID: 5328 RVA: 0x0007A6A4 File Offset: 0x000788A4
			// Note: this type is marked as 'beforefieldinit'.
			static ImmutableBox()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "ImmutableBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr);
				InitializeLocalInstruction.ImmutableBox.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr, "_defaultValue");
				InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr, 100665912);
				InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr, 100665913);
				InitializeLocalInstruction.ImmutableBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableBox>.NativeClassPtr, 100665914);
			}

			// Token: 0x060014D1 RID: 5329 RVA: 0x0007A2EF File Offset: 0x000784EF
			public ImmutableBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000554 RID: 1364
			// (get) Token: 0x060014D2 RID: 5330 RVA: 0x0007A720 File Offset: 0x00078920
			// (set) Token: 0x060014D3 RID: 5331 RVA: 0x0007A754 File Offset: 0x00078954
			public unsafe Object _defaultValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.ImmutableBox.NativeFieldInfoPtr__defaultValue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.ImmutableBox.NativeFieldInfoPtr__defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E7D RID: 3709
			private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

			// Token: 0x04000E7E RID: 3710
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0;

			// Token: 0x04000E7F RID: 3711
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E80 RID: 3712
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000262 RID: 610
		public sealed class ImmutableRefBox : InitializeLocalInstruction
		{
			// Token: 0x060014D4 RID: 5332 RVA: 0x0007A77C File Offset: 0x0007897C
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ImmutableRefBox(int index)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014D5 RID: 5333 RVA: 0x0007A7DC File Offset: 0x000789DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869123, XrefRangeEnd = 869131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000556 RID: 1366
			// (get) Token: 0x060014D6 RID: 5334 RVA: 0x0007A844 File Offset: 0x00078A44
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869131, XrefRangeEnd = 869133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014D7 RID: 5335 RVA: 0x0007A890 File Offset: 0x00078A90
			// Note: this type is marked as 'beforefieldinit'.
			static ImmutableRefBox()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "ImmutableRefBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr);
				InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr, 100665915);
				InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr, 100665916);
				InitializeLocalInstruction.ImmutableRefBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ImmutableRefBox>.NativeClassPtr, 100665917);
			}

			// Token: 0x060014D8 RID: 5336 RVA: 0x0007A2EF File Offset: 0x000784EF
			public ImmutableRefBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E81 RID: 3713
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04000E82 RID: 3714
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E83 RID: 3715
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000263 RID: 611
		public sealed class ParameterBox : InitializeLocalInstruction
		{
			// Token: 0x060014D9 RID: 5337 RVA: 0x0007A8F8 File Offset: 0x00078AF8
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParameterBox(int index)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014DA RID: 5338 RVA: 0x0007A958 File Offset: 0x00078B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869133, XrefRangeEnd = 869141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000557 RID: 1367
			// (get) Token: 0x060014DB RID: 5339 RVA: 0x0007A9C0 File Offset: 0x00078BC0
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869141, XrefRangeEnd = 869143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014DC RID: 5340 RVA: 0x0007AA0C File Offset: 0x00078C0C
			// Note: this type is marked as 'beforefieldinit'.
			static ParameterBox()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "ParameterBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr);
				InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr, 100665918);
				InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr, 100665919);
				InitializeLocalInstruction.ParameterBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.ParameterBox>.NativeClassPtr, 100665920);
			}

			// Token: 0x060014DD RID: 5341 RVA: 0x0007A2EF File Offset: 0x000784EF
			public ParameterBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E84 RID: 3716
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000E85 RID: 3717
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E86 RID: 3718
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000264 RID: 612
		public sealed class Parameter : InitializeLocalInstruction
		{
			// Token: 0x060014DE RID: 5342 RVA: 0x0007AA74 File Offset: 0x00078C74
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 606072, RefRangeEnd = 606099, XrefRangeStart = 606072, XrefRangeEnd = 606099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Parameter(int index)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Parameter.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014DF RID: 5343 RVA: 0x0007AAD4 File Offset: 0x00078CD4
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014E0 RID: 5344 RVA: 0x0007AB3C File Offset: 0x00078D3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869143, XrefRangeEnd = 869144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Instruction BoxIfIndexMatches(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
				}
			}

			// Token: 0x17000558 RID: 1368
			// (get) Token: 0x060014E1 RID: 5345 RVA: 0x0007ABA4 File Offset: 0x00078DA4
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869144, XrefRangeEnd = 869146, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014E2 RID: 5346 RVA: 0x0007ABF0 File Offset: 0x00078DF0
			// Note: this type is marked as 'beforefieldinit'.
			static Parameter()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "Parameter");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr);
				InitializeLocalInstruction.Parameter.NativeMethodInfoPtr__ctor_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr, 100665921);
				InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr, 100665922);
				InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr, 100665923);
				InitializeLocalInstruction.Parameter.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.Parameter>.NativeClassPtr, 100665924);
			}

			// Token: 0x060014E3 RID: 5347 RVA: 0x0007A2EF File Offset: 0x000784EF
			public Parameter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000E87 RID: 3719
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_0;

			// Token: 0x04000E88 RID: 3720
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E89 RID: 3721
			private static readonly IntPtr NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0;

			// Token: 0x04000E8A RID: 3722
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000265 RID: 613
		public sealed class MutableValue : InitializeLocalInstruction
		{
			// Token: 0x060014E4 RID: 5348 RVA: 0x0007AC6C File Offset: 0x00078E6C
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869100, XrefRangeEnd = 869104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MutableValue(int index, Type type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014E5 RID: 5349 RVA: 0x0007ACE4 File Offset: 0x00078EE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869146, XrefRangeEnd = 869149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060014E6 RID: 5350 RVA: 0x0007AD4C File Offset: 0x00078F4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869149, XrefRangeEnd = 869154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Instruction BoxIfIndexMatches(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
				}
			}

			// Token: 0x1700055A RID: 1370
			// (get) Token: 0x060014E7 RID: 5351 RVA: 0x0007ADB4 File Offset: 0x00078FB4
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869154, XrefRangeEnd = 869156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014E8 RID: 5352 RVA: 0x0007AE00 File Offset: 0x00079000
			// Note: this type is marked as 'beforefieldinit'.
			static MutableValue()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "MutableValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr);
				InitializeLocalInstruction.MutableValue.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr, "_type");
				InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr, 100665925);
				InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr, 100665926);
				InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr, 100665927);
				InitializeLocalInstruction.MutableValue.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableValue>.NativeClassPtr, 100665928);
			}

			// Token: 0x060014E9 RID: 5353 RVA: 0x0007A2EF File Offset: 0x000784EF
			public MutableValue(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000559 RID: 1369
			// (get) Token: 0x060014EA RID: 5354 RVA: 0x0007AE90 File Offset: 0x00079090
			// (set) Token: 0x060014EB RID: 5355 RVA: 0x0007AEC4 File Offset: 0x000790C4
			public unsafe Type _type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.MutableValue.NativeFieldInfoPtr__type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.MutableValue.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E8B RID: 3723
			private static readonly IntPtr NativeFieldInfoPtr__type;

			// Token: 0x04000E8C RID: 3724
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0;

			// Token: 0x04000E8D RID: 3725
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E8E RID: 3726
			private static readonly IntPtr NativeMethodInfoPtr_BoxIfIndexMatches_Public_Virtual_Final_New_Instruction_Int32_0;

			// Token: 0x04000E8F RID: 3727
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}

		// Token: 0x02000266 RID: 614
		public sealed class MutableBox : InitializeLocalInstruction
		{
			// Token: 0x060014EC RID: 5356 RVA: 0x0007AEEC File Offset: 0x000790EC
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 869100, RefRangeEnd = 869104, XrefRangeStart = 869100, XrefRangeEnd = 869104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MutableBox(int index, Type type)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014ED RID: 5357 RVA: 0x0007AF64 File Offset: 0x00079164
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869156, XrefRangeEnd = 869165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x1700055C RID: 1372
			// (get) Token: 0x060014EE RID: 5358 RVA: 0x0007AFCC File Offset: 0x000791CC
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869165, XrefRangeEnd = 869167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060014EF RID: 5359 RVA: 0x0007B018 File Offset: 0x00079218
			// Note: this type is marked as 'beforefieldinit'.
			static MutableBox()
			{
				Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InitializeLocalInstruction>.NativeClassPtr, "MutableBox");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr);
				InitializeLocalInstruction.MutableBox.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr, "_type");
				InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr, 100665929);
				InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr, 100665930);
				InitializeLocalInstruction.MutableBox.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InitializeLocalInstruction.MutableBox>.NativeClassPtr, 100665931);
			}

			// Token: 0x060014F0 RID: 5360 RVA: 0x0007A2EF File Offset: 0x000784EF
			public MutableBox(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700055B RID: 1371
			// (get) Token: 0x060014F1 RID: 5361 RVA: 0x0007B094 File Offset: 0x00079294
			// (set) Token: 0x060014F2 RID: 5362 RVA: 0x0007B0C8 File Offset: 0x000792C8
			public unsafe Type _type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.MutableBox.NativeFieldInfoPtr__type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InitializeLocalInstruction.MutableBox.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E90 RID: 3728
			private static readonly IntPtr NativeFieldInfoPtr__type;

			// Token: 0x04000E91 RID: 3729
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Type_0;

			// Token: 0x04000E92 RID: 3730
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000E93 RID: 3731
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;
		}
	}
}
