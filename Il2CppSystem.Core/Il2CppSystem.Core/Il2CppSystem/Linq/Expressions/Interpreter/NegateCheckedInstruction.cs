using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x0200028B RID: 651
	public class NegateCheckedInstruction : Instruction
	{
		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060015F0 RID: 5616 RVA: 0x0007F0C8 File Offset: 0x0007D2C8
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateCheckedInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060015F1 RID: 5617 RVA: 0x0007F124 File Offset: 0x0007D324
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateCheckedInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060015F2 RID: 5618 RVA: 0x0007F180 File Offset: 0x0007D380
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869568, XrefRangeEnd = 869570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NegateCheckedInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0007F1D8 File Offset: 0x0007D3D8
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NegateCheckedInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0007F224 File Offset: 0x0007D424
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 869589, RefRangeEnd = 869590, XrefRangeStart = 869570, XrefRangeEnd = 869589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0007F284 File Offset: 0x0007D484
		// Note: this type is marked as 'beforefieldinit'.
		static NegateCheckedInstruction()
		{
			Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "NegateCheckedInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr);
			NegateCheckedInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "s_Int16");
			NegateCheckedInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "s_Int32");
			NegateCheckedInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "s_Int64");
			NegateCheckedInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, 100666030);
			NegateCheckedInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, 100666031);
			NegateCheckedInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, 100666032);
			NegateCheckedInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, 100666033);
			NegateCheckedInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, 100666034);
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0004AD90 File Offset: 0x00048F90
		public NegateCheckedInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060015F7 RID: 5623 RVA: 0x0007F354 File Offset: 0x0007D554
		// (set) Token: 0x060015F8 RID: 5624 RVA: 0x0007F37F File Offset: 0x0007D57F
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060015F9 RID: 5625 RVA: 0x0007F394 File Offset: 0x0007D594
		// (set) Token: 0x060015FA RID: 5626 RVA: 0x0007F3BF File Offset: 0x0007D5BF
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060015FB RID: 5627 RVA: 0x0007F3D4 File Offset: 0x0007D5D4
		// (set) Token: 0x060015FC RID: 5628 RVA: 0x0007F3FF File Offset: 0x0007D5FF
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NegateCheckedInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F1F RID: 3871
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000F20 RID: 3872
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000F21 RID: 3873
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000F22 RID: 3874
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F23 RID: 3875
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000F24 RID: 3876
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000F25 RID: 3877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000F26 RID: 3878
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x0200028C RID: 652
		public sealed class NegateCheckedInt32 : NegateCheckedInstruction
		{
			// Token: 0x060015FD RID: 5629 RVA: 0x0007F414 File Offset: 0x0007D614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869534, XrefRangeEnd = 869544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060015FE RID: 5630 RVA: 0x0007F47C File Offset: 0x0007D67C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateCheckedInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060015FF RID: 5631 RVA: 0x0007F4C8 File Offset: 0x0007D6C8
			// Note: this type is marked as 'beforefieldinit'.
			static NegateCheckedInt32()
			{
				Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "NegateCheckedInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt32>.NativeClassPtr);
				NegateCheckedInstruction.NegateCheckedInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt32>.NativeClassPtr, 100666035);
				NegateCheckedInstruction.NegateCheckedInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt32>.NativeClassPtr, 100666036);
			}

			// Token: 0x06001600 RID: 5632 RVA: 0x0007F51B File Offset: 0x0007D71B
			public NegateCheckedInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F27 RID: 3879
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F28 RID: 3880
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200028D RID: 653
		public sealed class NegateCheckedInt16 : NegateCheckedInstruction
		{
			// Token: 0x06001601 RID: 5633 RVA: 0x0007F524 File Offset: 0x0007D724
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869544, XrefRangeEnd = 869556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001602 RID: 5634 RVA: 0x0007F58C File Offset: 0x0007D78C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateCheckedInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001603 RID: 5635 RVA: 0x0007F5D8 File Offset: 0x0007D7D8
			// Note: this type is marked as 'beforefieldinit'.
			static NegateCheckedInt16()
			{
				Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "NegateCheckedInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt16>.NativeClassPtr);
				NegateCheckedInstruction.NegateCheckedInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt16>.NativeClassPtr, 100666037);
				NegateCheckedInstruction.NegateCheckedInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt16>.NativeClassPtr, 100666038);
			}

			// Token: 0x06001604 RID: 5636 RVA: 0x0007F51B File Offset: 0x0007D71B
			public NegateCheckedInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F29 RID: 3881
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F2A RID: 3882
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200028E RID: 654
		public sealed class NegateCheckedInt64 : NegateCheckedInstruction
		{
			// Token: 0x06001605 RID: 5637 RVA: 0x0007F62C File Offset: 0x0007D82C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 869556, XrefRangeEnd = 869568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001606 RID: 5638 RVA: 0x0007F694 File Offset: 0x0007D894
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NegateCheckedInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NegateCheckedInstruction.NegateCheckedInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001607 RID: 5639 RVA: 0x0007F6E0 File Offset: 0x0007D8E0
			// Note: this type is marked as 'beforefieldinit'.
			static NegateCheckedInt64()
			{
				Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NegateCheckedInstruction>.NativeClassPtr, "NegateCheckedInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt64>.NativeClassPtr);
				NegateCheckedInstruction.NegateCheckedInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt64>.NativeClassPtr, 100666039);
				NegateCheckedInstruction.NegateCheckedInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NegateCheckedInstruction.NegateCheckedInt64>.NativeClassPtr, 100666040);
			}

			// Token: 0x06001608 RID: 5640 RVA: 0x0007F51B File Offset: 0x0007D71B
			public NegateCheckedInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000F2B RID: 3883
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000F2C RID: 3884
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
