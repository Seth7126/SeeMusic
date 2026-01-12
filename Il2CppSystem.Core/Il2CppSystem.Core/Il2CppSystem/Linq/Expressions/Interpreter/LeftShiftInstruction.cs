using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001DB RID: 475
	public class LeftShiftInstruction : Instruction
	{
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00063E3C File Offset: 0x0006203C
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LeftShiftInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00063E98 File Offset: 0x00062098
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LeftShiftInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00063EF4 File Offset: 0x000620F4
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864778, XrefRangeEnd = 864780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LeftShiftInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x00063F4C File Offset: 0x0006214C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LeftShiftInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060011A5 RID: 4517 RVA: 0x00063F98 File Offset: 0x00062198
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 864804, RefRangeEnd = 864805, XrefRangeStart = 864780, XrefRangeEnd = 864804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x00063FF8 File Offset: 0x000621F8
		// Note: this type is marked as 'beforefieldinit'.
		static LeftShiftInstruction()
		{
			Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "LeftShiftInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr);
			LeftShiftInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_SByte");
			LeftShiftInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_Int16");
			LeftShiftInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_Int32");
			LeftShiftInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_Int64");
			LeftShiftInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_Byte");
			LeftShiftInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_UInt16");
			LeftShiftInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_UInt32");
			LeftShiftInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "s_UInt64");
			LeftShiftInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, 100665545);
			LeftShiftInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, 100665546);
			LeftShiftInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, 100665547);
			LeftShiftInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, 100665548);
			LeftShiftInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, 100665549);
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x0004AD90 File Offset: 0x00048F90
		public LeftShiftInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x0006412C File Offset: 0x0006232C
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x00064157 File Offset: 0x00062357
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x0006416C File Offset: 0x0006236C
		// (set) Token: 0x060011AB RID: 4523 RVA: 0x00064197 File Offset: 0x00062397
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x000641AC File Offset: 0x000623AC
		// (set) Token: 0x060011AD RID: 4525 RVA: 0x000641D7 File Offset: 0x000623D7
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x000641EC File Offset: 0x000623EC
		// (set) Token: 0x060011AF RID: 4527 RVA: 0x00064217 File Offset: 0x00062417
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0006422C File Offset: 0x0006242C
		// (set) Token: 0x060011B1 RID: 4529 RVA: 0x00064257 File Offset: 0x00062457
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x0006426C File Offset: 0x0006246C
		// (set) Token: 0x060011B3 RID: 4531 RVA: 0x00064297 File Offset: 0x00062497
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x000642AC File Offset: 0x000624AC
		// (set) Token: 0x060011B5 RID: 4533 RVA: 0x000642D7 File Offset: 0x000624D7
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x000642EC File Offset: 0x000624EC
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x00064317 File Offset: 0x00062517
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LeftShiftInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000C60 RID: 3168
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000C61 RID: 3169
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000C62 RID: 3170
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000C63 RID: 3171
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000C64 RID: 3172
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x020001DC RID: 476
		public sealed class LeftShiftSByte : LeftShiftInstruction
		{
			// Token: 0x060011B8 RID: 4536 RVA: 0x0006432C File Offset: 0x0006252C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864701, XrefRangeEnd = 864710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011B9 RID: 4537 RVA: 0x00064394 File Offset: 0x00062594
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011BA RID: 4538 RVA: 0x000643E0 File Offset: 0x000625E0
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftSByte()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftSByte>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftSByte>.NativeClassPtr, 100665550);
				LeftShiftInstruction.LeftShiftSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftSByte>.NativeClassPtr, 100665551);
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C65 RID: 3173
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C66 RID: 3174
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DD RID: 477
		public sealed class LeftShiftInt16 : LeftShiftInstruction
		{
			// Token: 0x060011BC RID: 4540 RVA: 0x0006443C File Offset: 0x0006263C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864710, XrefRangeEnd = 864719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x000644A4 File Offset: 0x000626A4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011BE RID: 4542 RVA: 0x000644F0 File Offset: 0x000626F0
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftInt16()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt16>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt16>.NativeClassPtr, 100665552);
				LeftShiftInstruction.LeftShiftInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt16>.NativeClassPtr, 100665553);
			}

			// Token: 0x060011BF RID: 4543 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C67 RID: 3175
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C68 RID: 3176
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DE RID: 478
		public sealed class LeftShiftInt32 : LeftShiftInstruction
		{
			// Token: 0x060011C0 RID: 4544 RVA: 0x00064544 File Offset: 0x00062744
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864719, XrefRangeEnd = 864727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011C1 RID: 4545 RVA: 0x000645AC File Offset: 0x000627AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011C2 RID: 4546 RVA: 0x000645F8 File Offset: 0x000627F8
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftInt32()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt32>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt32>.NativeClassPtr, 100665554);
				LeftShiftInstruction.LeftShiftInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt32>.NativeClassPtr, 100665555);
			}

			// Token: 0x060011C3 RID: 4547 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C69 RID: 3177
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C6A RID: 3178
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001DF RID: 479
		public sealed class LeftShiftInt64 : LeftShiftInstruction
		{
			// Token: 0x060011C4 RID: 4548 RVA: 0x0006464C File Offset: 0x0006284C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864727, XrefRangeEnd = 864738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011C5 RID: 4549 RVA: 0x000646B4 File Offset: 0x000628B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011C6 RID: 4550 RVA: 0x00064700 File Offset: 0x00062900
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftInt64()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt64>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt64>.NativeClassPtr, 100665556);
				LeftShiftInstruction.LeftShiftInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftInt64>.NativeClassPtr, 100665557);
			}

			// Token: 0x060011C7 RID: 4551 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C6B RID: 3179
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C6C RID: 3180
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E0 RID: 480
		public sealed class LeftShiftByte : LeftShiftInstruction
		{
			// Token: 0x060011C8 RID: 4552 RVA: 0x00064754 File Offset: 0x00062954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864738, XrefRangeEnd = 864747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011C9 RID: 4553 RVA: 0x000647BC File Offset: 0x000629BC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CA RID: 4554 RVA: 0x00064808 File Offset: 0x00062A08
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftByte()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftByte>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftByte>.NativeClassPtr, 100665558);
				LeftShiftInstruction.LeftShiftByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftByte>.NativeClassPtr, 100665559);
			}

			// Token: 0x060011CB RID: 4555 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C6D RID: 3181
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C6E RID: 3182
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E1 RID: 481
		public sealed class LeftShiftUInt16 : LeftShiftInstruction
		{
			// Token: 0x060011CC RID: 4556 RVA: 0x0006485C File Offset: 0x00062A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864747, XrefRangeEnd = 864756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011CD RID: 4557 RVA: 0x000648C4 File Offset: 0x00062AC4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011CE RID: 4558 RVA: 0x00064910 File Offset: 0x00062B10
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftUInt16()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt16>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt16>.NativeClassPtr, 100665560);
				LeftShiftInstruction.LeftShiftUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt16>.NativeClassPtr, 100665561);
			}

			// Token: 0x060011CF RID: 4559 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C6F RID: 3183
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C70 RID: 3184
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E2 RID: 482
		public sealed class LeftShiftUInt32 : LeftShiftInstruction
		{
			// Token: 0x060011D0 RID: 4560 RVA: 0x00064964 File Offset: 0x00062B64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864756, XrefRangeEnd = 864767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011D1 RID: 4561 RVA: 0x000649CC File Offset: 0x00062BCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011D2 RID: 4562 RVA: 0x00064A18 File Offset: 0x00062C18
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftUInt32()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt32>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt32>.NativeClassPtr, 100665562);
				LeftShiftInstruction.LeftShiftUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt32>.NativeClassPtr, 100665563);
			}

			// Token: 0x060011D3 RID: 4563 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C71 RID: 3185
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C72 RID: 3186
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020001E3 RID: 483
		public sealed class LeftShiftUInt64 : LeftShiftInstruction
		{
			// Token: 0x060011D4 RID: 4564 RVA: 0x00064A6C File Offset: 0x00062C6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 864767, XrefRangeEnd = 864778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x00064AD4 File Offset: 0x00062CD4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LeftShiftUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LeftShiftInstruction.LeftShiftUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x00064B20 File Offset: 0x00062D20
			// Note: this type is marked as 'beforefieldinit'.
			static LeftShiftUInt64()
			{
				Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LeftShiftInstruction>.NativeClassPtr, "LeftShiftUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt64>.NativeClassPtr);
				LeftShiftInstruction.LeftShiftUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt64>.NativeClassPtr, 100665564);
				LeftShiftInstruction.LeftShiftUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LeftShiftInstruction.LeftShiftUInt64>.NativeClassPtr, 100665565);
			}

			// Token: 0x060011D7 RID: 4567 RVA: 0x00064433 File Offset: 0x00062633
			public LeftShiftUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C73 RID: 3187
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000C74 RID: 3188
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
