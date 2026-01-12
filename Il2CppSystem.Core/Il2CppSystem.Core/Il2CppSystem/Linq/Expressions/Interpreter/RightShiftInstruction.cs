using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002C3 RID: 707
	public class RightShiftInstruction : Instruction
	{
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600175D RID: 5981 RVA: 0x00084DFC File Offset: 0x00082FFC
		public unsafe override int ConsumedStack
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 503578, RefRangeEnd = 503582, XrefRangeStart = 503578, XrefRangeEnd = 503582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RightShiftInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x0600175E RID: 5982 RVA: 0x00084E58 File Offset: 0x00083058
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RightShiftInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x00084EB4 File Offset: 0x000830B4
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870538, XrefRangeEnd = 870540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RightShiftInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x00084F0C File Offset: 0x0008310C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RightShiftInstruction()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00084F58 File Offset: 0x00083158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 870564, RefRangeEnd = 870565, XrefRangeStart = 870540, XrefRangeEnd = 870564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Instruction Create(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr3) : null;
			}
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x00084FB8 File Offset: 0x000831B8
		// Note: this type is marked as 'beforefieldinit'.
		static RightShiftInstruction()
		{
			Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "RightShiftInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr);
			RightShiftInstruction.NativeFieldInfoPtr_s_SByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_SByte");
			RightShiftInstruction.NativeFieldInfoPtr_s_Int16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_Int16");
			RightShiftInstruction.NativeFieldInfoPtr_s_Int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_Int32");
			RightShiftInstruction.NativeFieldInfoPtr_s_Int64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_Int64");
			RightShiftInstruction.NativeFieldInfoPtr_s_Byte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_Byte");
			RightShiftInstruction.NativeFieldInfoPtr_s_UInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_UInt16");
			RightShiftInstruction.NativeFieldInfoPtr_s_UInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_UInt32");
			RightShiftInstruction.NativeFieldInfoPtr_s_UInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "s_UInt64");
			RightShiftInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, 100666180);
			RightShiftInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, 100666181);
			RightShiftInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, 100666182);
			RightShiftInstruction.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, 100666183);
			RightShiftInstruction.NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, 100666184);
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x0004AD90 File Offset: 0x00048F90
		public RightShiftInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06001764 RID: 5988 RVA: 0x000850EC File Offset: 0x000832EC
		// (set) Token: 0x06001765 RID: 5989 RVA: 0x00085117 File Offset: 0x00083317
		public unsafe static Instruction s_SByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_SByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_SByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06001766 RID: 5990 RVA: 0x0008512C File Offset: 0x0008332C
		// (set) Token: 0x06001767 RID: 5991 RVA: 0x00085157 File Offset: 0x00083357
		public unsafe static Instruction s_Int16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06001768 RID: 5992 RVA: 0x0008516C File Offset: 0x0008336C
		// (set) Token: 0x06001769 RID: 5993 RVA: 0x00085197 File Offset: 0x00083397
		public unsafe static Instruction s_Int32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x0600176A RID: 5994 RVA: 0x000851AC File Offset: 0x000833AC
		// (set) Token: 0x0600176B RID: 5995 RVA: 0x000851D7 File Offset: 0x000833D7
		public unsafe static Instruction s_Int64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_Int64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x0600176C RID: 5996 RVA: 0x000851EC File Offset: 0x000833EC
		// (set) Token: 0x0600176D RID: 5997 RVA: 0x00085217 File Offset: 0x00083417
		public unsafe static Instruction s_Byte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_Byte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_Byte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x0600176E RID: 5998 RVA: 0x0008522C File Offset: 0x0008342C
		// (set) Token: 0x0600176F RID: 5999 RVA: 0x00085257 File Offset: 0x00083457
		public unsafe static Instruction s_UInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x0008526C File Offset: 0x0008346C
		// (set) Token: 0x06001771 RID: 6001 RVA: 0x00085297 File Offset: 0x00083497
		public unsafe static Instruction s_UInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x000852AC File Offset: 0x000834AC
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x000852D7 File Offset: 0x000834D7
		public unsafe static Instruction s_UInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Instruction>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RightShiftInstruction.NativeFieldInfoPtr_s_UInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FE8 RID: 4072
		private static readonly IntPtr NativeFieldInfoPtr_s_SByte;

		// Token: 0x04000FE9 RID: 4073
		private static readonly IntPtr NativeFieldInfoPtr_s_Int16;

		// Token: 0x04000FEA RID: 4074
		private static readonly IntPtr NativeFieldInfoPtr_s_Int32;

		// Token: 0x04000FEB RID: 4075
		private static readonly IntPtr NativeFieldInfoPtr_s_Int64;

		// Token: 0x04000FEC RID: 4076
		private static readonly IntPtr NativeFieldInfoPtr_s_Byte;

		// Token: 0x04000FED RID: 4077
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt16;

		// Token: 0x04000FEE RID: 4078
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt32;

		// Token: 0x04000FEF RID: 4079
		private static readonly IntPtr NativeFieldInfoPtr_s_UInt64;

		// Token: 0x04000FF0 RID: 4080
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000FF1 RID: 4081
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000FF2 RID: 4082
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000FF3 RID: 4083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x04000FF4 RID: 4084
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_Instruction_Type_0;

		// Token: 0x020002C4 RID: 708
		public sealed class RightShiftSByte : RightShiftInstruction
		{
			// Token: 0x06001774 RID: 6004 RVA: 0x000852EC File Offset: 0x000834EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870448, XrefRangeEnd = 870459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001775 RID: 6005 RVA: 0x00085354 File Offset: 0x00083554
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftSByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftSByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftSByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001776 RID: 6006 RVA: 0x000853A0 File Offset: 0x000835A0
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftSByte()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftSByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftSByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftSByte>.NativeClassPtr);
				RightShiftInstruction.RightShiftSByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftSByte>.NativeClassPtr, 100666185);
				RightShiftInstruction.RightShiftSByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftSByte>.NativeClassPtr, 100666186);
			}

			// Token: 0x06001777 RID: 6007 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftSByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FF5 RID: 4085
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000FF6 RID: 4086
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002C5 RID: 709
		public sealed class RightShiftInt16 : RightShiftInstruction
		{
			// Token: 0x06001778 RID: 6008 RVA: 0x000853FC File Offset: 0x000835FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870459, XrefRangeEnd = 870470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001779 RID: 6009 RVA: 0x00085464 File Offset: 0x00083664
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600177A RID: 6010 RVA: 0x000854B0 File Offset: 0x000836B0
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftInt16()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt16>.NativeClassPtr);
				RightShiftInstruction.RightShiftInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt16>.NativeClassPtr, 100666187);
				RightShiftInstruction.RightShiftInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt16>.NativeClassPtr, 100666188);
			}

			// Token: 0x0600177B RID: 6011 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FF7 RID: 4087
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000FF8 RID: 4088
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002C6 RID: 710
		public sealed class RightShiftInt32 : RightShiftInstruction
		{
			// Token: 0x0600177C RID: 6012 RVA: 0x00085504 File Offset: 0x00083704
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870470, XrefRangeEnd = 870480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600177D RID: 6013 RVA: 0x0008556C File Offset: 0x0008376C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600177E RID: 6014 RVA: 0x000855B8 File Offset: 0x000837B8
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftInt32()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt32>.NativeClassPtr);
				RightShiftInstruction.RightShiftInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt32>.NativeClassPtr, 100666189);
				RightShiftInstruction.RightShiftInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt32>.NativeClassPtr, 100666190);
			}

			// Token: 0x0600177F RID: 6015 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FF9 RID: 4089
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000FFA RID: 4090
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002C7 RID: 711
		public sealed class RightShiftInt64 : RightShiftInstruction
		{
			// Token: 0x06001780 RID: 6016 RVA: 0x0008560C File Offset: 0x0008380C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870480, XrefRangeEnd = 870492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001781 RID: 6017 RVA: 0x00085674 File Offset: 0x00083874
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001782 RID: 6018 RVA: 0x000856C0 File Offset: 0x000838C0
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftInt64()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt64>.NativeClassPtr);
				RightShiftInstruction.RightShiftInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt64>.NativeClassPtr, 100666191);
				RightShiftInstruction.RightShiftInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftInt64>.NativeClassPtr, 100666192);
			}

			// Token: 0x06001783 RID: 6019 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FFB RID: 4091
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000FFC RID: 4092
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002C8 RID: 712
		public sealed class RightShiftByte : RightShiftInstruction
		{
			// Token: 0x06001784 RID: 6020 RVA: 0x00085714 File Offset: 0x00083914
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870492, XrefRangeEnd = 870503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001785 RID: 6021 RVA: 0x0008577C File Offset: 0x0008397C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftByte()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftByte>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftByte.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001786 RID: 6022 RVA: 0x000857C8 File Offset: 0x000839C8
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftByte()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftByte>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftByte");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftByte>.NativeClassPtr);
				RightShiftInstruction.RightShiftByte.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftByte>.NativeClassPtr, 100666193);
				RightShiftInstruction.RightShiftByte.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftByte>.NativeClassPtr, 100666194);
			}

			// Token: 0x06001787 RID: 6023 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftByte(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FFD RID: 4093
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04000FFE RID: 4094
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002C9 RID: 713
		public sealed class RightShiftUInt16 : RightShiftInstruction
		{
			// Token: 0x06001788 RID: 6024 RVA: 0x0008581C File Offset: 0x00083A1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870503, XrefRangeEnd = 870514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001789 RID: 6025 RVA: 0x00085884 File Offset: 0x00083A84
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftUInt16()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt16>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt16.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600178A RID: 6026 RVA: 0x000858D0 File Offset: 0x00083AD0
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftUInt16()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftUInt16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt16>.NativeClassPtr);
				RightShiftInstruction.RightShiftUInt16.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt16>.NativeClassPtr, 100666195);
				RightShiftInstruction.RightShiftUInt16.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt16>.NativeClassPtr, 100666196);
			}

			// Token: 0x0600178B RID: 6027 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftUInt16(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FFF RID: 4095
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001000 RID: 4096
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002CA RID: 714
		public sealed class RightShiftUInt32 : RightShiftInstruction
		{
			// Token: 0x0600178C RID: 6028 RVA: 0x00085924 File Offset: 0x00083B24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870514, XrefRangeEnd = 870526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600178D RID: 6029 RVA: 0x0008598C File Offset: 0x00083B8C
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftUInt32()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt32>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt32.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600178E RID: 6030 RVA: 0x000859D8 File Offset: 0x00083BD8
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftUInt32()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt32>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftUInt32");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt32>.NativeClassPtr);
				RightShiftInstruction.RightShiftUInt32.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt32>.NativeClassPtr, 100666197);
				RightShiftInstruction.RightShiftUInt32.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt32>.NativeClassPtr, 100666198);
			}

			// Token: 0x0600178F RID: 6031 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftUInt32(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001001 RID: 4097
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001002 RID: 4098
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002CB RID: 715
		public sealed class RightShiftUInt64 : RightShiftInstruction
		{
			// Token: 0x06001790 RID: 6032 RVA: 0x00085A2C File Offset: 0x00083C2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870526, XrefRangeEnd = 870538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int Run(InterpretedFrame frame)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001791 RID: 6033 RVA: 0x00085A94 File Offset: 0x00083C94
			[CallerCount(153)]
			[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RightShiftUInt64()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt64>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RightShiftInstruction.RightShiftUInt64.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001792 RID: 6034 RVA: 0x00085AE0 File Offset: 0x00083CE0
			// Note: this type is marked as 'beforefieldinit'.
			static RightShiftUInt64()
			{
				Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt64>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RightShiftInstruction>.NativeClassPtr, "RightShiftUInt64");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt64>.NativeClassPtr);
				RightShiftInstruction.RightShiftUInt64.NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt64>.NativeClassPtr, 100666199);
				RightShiftInstruction.RightShiftUInt64.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RightShiftInstruction.RightShiftUInt64>.NativeClassPtr, 100666200);
			}

			// Token: 0x06001793 RID: 6035 RVA: 0x000853F3 File Offset: 0x000835F3
			public RightShiftUInt64(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04001003 RID: 4099
			private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Int32_InterpretedFrame_0;

			// Token: 0x04001004 RID: 4100
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
