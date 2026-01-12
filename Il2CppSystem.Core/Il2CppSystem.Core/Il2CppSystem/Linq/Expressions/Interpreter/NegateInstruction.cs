using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000285 RID: 645
	public class NegateInstruction : Instruction
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x0007E7A4 File Offset: 0x0007C9A4
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x0007E800 File Offset: 0x0007CA00
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x0007E85C File Offset: 0x0007CA5C
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869510, XrefRangeEnd = 869512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x0007E8B4 File Offset: 0x0007CAB4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NegateInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x0007E900 File Offset: 0x0007CB00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 869533, RefRangeEnd = 869534, XrefRangeStart = 869512, XrefRangeEnd = 869533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x0007E960 File Offset: 0x0007CB60
		// Note: this type is marked as 'beforefieldinit'.
		static NegateInstruction()
		{
			Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "NegateInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr);
			NegateInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "s_Int16");
			NegateInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "s_Int32");
			NegateInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "s_Int64");
			NegateInstruction.NativeFieldInfoPtr_s_Single = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "s_Single");
			NegateInstruction.NativeFieldInfoPtr_s_Double = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "s_Double");
			NegateInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, 100666015);
			NegateInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, 100666016);
			NegateInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, 100666017);
			NegateInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, 100666018);
			NegateInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, 100666019);
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0004AD90 File Offset: 0x00048F90
		public NegateInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x0007EA58 File Offset: 0x0007CC58
		// (set) Token: 0x060015D3 RID: 5587 RVA: 0x0007EA83 File Offset: 0x0007CC83
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x060015D4 RID: 5588 RVA: 0x0007EA98 File Offset: 0x0007CC98
		// (set) Token: 0x060015D5 RID: 5589 RVA: 0x0007EAC3 File Offset: 0x0007CCC3
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x0007EAD8 File Offset: 0x0007CCD8
		// (set) Token: 0x060015D7 RID: 5591 RVA: 0x0007EB03 File Offset: 0x0007CD03
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x0007EB18 File Offset: 0x0007CD18
		// (set) Token: 0x060015D9 RID: 5593 RVA: 0x0007EB43 File Offset: 0x0007CD43
		public unsafe static Instruction s_Single
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateInstruction.NativeFieldInfoPtr_s_Single, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateInstruction.NativeFieldInfoPtr_s_Single, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x060015DA RID: 5594 RVA: 0x0007EB58 File Offset: 0x0007CD58
		// (set) Token: 0x060015DB RID: 5595 RVA: 0x0007EB83 File Offset: 0x0007CD83
		public unsafe static Instruction s_Double
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateInstruction.NativeFieldInfoPtr_s_Double, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateInstruction.NativeFieldInfoPtr_s_Double, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeFieldInfoPtr_s_Single;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeFieldInfoPtr_s_Double;

		// Token: 0x04000F10 RID: 3856
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F11 RID: 3857
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F12 RID: 3858
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000F13 RID: 3859
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000F14 RID: 3860
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x02000286 RID: 646
		public sealed class NegateInt16 : NegateInstruction
		{
			// Token: 0x060015DC RID: 5596 RVA: 0x0007EB98 File Offset: 0x0007CD98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869476, XrefRangeEnd = 869481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015DD RID: 5597 RVA: 0x0007EC00 File Offset: 0x0007CE00
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction.NegateInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015DE RID: 5598 RVA: 0x0007EC4C File Offset: 0x0007CE4C
			// Note: this type is marked as 'beforefieldinit'.
			static NegateInt16()
			{
				Il2CppClassPointerStore<NegateInstruction.NegateInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "NegateInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction.NegateInt16>.NativeClassPtr);
				NegateInstruction.NegateInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt16>.NativeClassPtr, 100666020);
				NegateInstruction.NegateInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt16>.NativeClassPtr, 100666021);
			}

			// Token: 0x060015DF RID: 5599 RVA: 0x0007EC9F File Offset: 0x0007CE9F
			public NegateInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F15 RID: 3861
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F16 RID: 3862
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000287 RID: 647
		public sealed class NegateInt32 : NegateInstruction
		{
			// Token: 0x060015E0 RID: 5600 RVA: 0x0007ECA8 File Offset: 0x0007CEA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869481, XrefRangeEnd = 869486, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015E1 RID: 5601 RVA: 0x0007ED10 File Offset: 0x0007CF10
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction.NegateInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015E2 RID: 5602 RVA: 0x0007ED5C File Offset: 0x0007CF5C
			// Note: this type is marked as 'beforefieldinit'.
			static NegateInt32()
			{
				Il2CppClassPointerStore<NegateInstruction.NegateInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "NegateInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction.NegateInt32>.NativeClassPtr);
				NegateInstruction.NegateInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt32>.NativeClassPtr, 100666022);
				NegateInstruction.NegateInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt32>.NativeClassPtr, 100666023);
			}

			// Token: 0x060015E3 RID: 5603 RVA: 0x0007EC9F File Offset: 0x0007CE9F
			public NegateInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F17 RID: 3863
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F18 RID: 3864
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000288 RID: 648
		public sealed class NegateInt64 : NegateInstruction
		{
			// Token: 0x060015E4 RID: 5604 RVA: 0x0007EDB0 File Offset: 0x0007CFB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869486, XrefRangeEnd = 869494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015E5 RID: 5605 RVA: 0x0007EE18 File Offset: 0x0007D018
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction.NegateInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015E6 RID: 5606 RVA: 0x0007EE64 File Offset: 0x0007D064
			// Note: this type is marked as 'beforefieldinit'.
			static NegateInt64()
			{
				Il2CppClassPointerStore<NegateInstruction.NegateInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "NegateInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction.NegateInt64>.NativeClassPtr);
				NegateInstruction.NegateInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt64>.NativeClassPtr, 100666024);
				NegateInstruction.NegateInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateInt64>.NativeClassPtr, 100666025);
			}

			// Token: 0x060015E7 RID: 5607 RVA: 0x0007EC9F File Offset: 0x0007CE9F
			public NegateInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F19 RID: 3865
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F1A RID: 3866
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000289 RID: 649
		public sealed class NegateSingle : NegateInstruction
		{
			// Token: 0x060015E8 RID: 5608 RVA: 0x0007EEB8 File Offset: 0x0007D0B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869494, XrefRangeEnd = 869502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015E9 RID: 5609 RVA: 0x0007EF20 File Offset: 0x0007D120
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateSingle()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction.NegateSingle>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateSingle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015EA RID: 5610 RVA: 0x0007EF6C File Offset: 0x0007D16C
			// Note: this type is marked as 'beforefieldinit'.
			static NegateSingle()
			{
				Il2CppClassPointerStore<NegateInstruction.NegateSingle>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "NegateSingle");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction.NegateSingle>.NativeClassPtr);
				NegateInstruction.NegateSingle.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateSingle>.NativeClassPtr, 100666026);
				NegateInstruction.NegateSingle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateSingle>.NativeClassPtr, 100666027);
			}

			// Token: 0x060015EB RID: 5611 RVA: 0x0007EC9F File Offset: 0x0007CE9F
			public NegateSingle(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F1B RID: 3867
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F1C RID: 3868
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200028A RID: 650
		public sealed class NegateDouble : NegateInstruction
		{
			// Token: 0x060015EC RID: 5612 RVA: 0x0007EFC0 File Offset: 0x0007D1C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869502, XrefRangeEnd = 869510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015ED RID: 5613 RVA: 0x0007F028 File Offset: 0x0007D228
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateDouble()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateInstruction.NegateDouble>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateInstruction.NegateDouble.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015EE RID: 5614 RVA: 0x0007F074 File Offset: 0x0007D274
			// Note: this type is marked as 'beforefieldinit'.
			static NegateDouble()
			{
				Il2CppClassPointerStore<NegateInstruction.NegateDouble>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateInstruction>.NativeClassPtr, "NegateDouble");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateInstruction.NegateDouble>.NativeClassPtr);
				NegateInstruction.NegateDouble.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateDouble>.NativeClassPtr, 100666028);
				NegateInstruction.NegateDouble.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateInstruction.NegateDouble>.NativeClassPtr, 100666029);
			}

			// Token: 0x060015EF RID: 5615 RVA: 0x0007EC9F File Offset: 0x0007CE9F
			public NegateDouble(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F1D RID: 3869
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F1E RID: 3870
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
