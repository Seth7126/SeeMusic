using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020002B5 RID: 693
	public class NumericConvertInstruction : Instruction
	{
		// Token: 0x060016FA RID: 5882 RVA: 0x000831F4 File Offset: 0x000813F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 870023, RefRangeEnd = 870025, XrefRangeStart = 870023, XrefRangeEnd = 870025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NumericConvertInstruction(TypeCode from, TypeCode to, bool isLiftedToNull)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref from;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.NativeMethodInfoPtr__ctor_Protected_Void_TypeCode_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x00083278 File Offset: 0x00081478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870301, XrefRangeEnd = 870309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int Run(InterpretedFrame frame)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000832E0 File Offset: 0x000814E0
		[CallerCount(0)]
		public unsafe virtual Object Convert(Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NumericConvertInstruction.NativeMethodInfoPtr_Convert_Protected_Abstract_Virtual_New_Object_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x00083358 File Offset: 0x00081558
		public unsafe override string InstructionName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870309, XrefRangeEnd = 870311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NumericConvertInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x000833B0 File Offset: 0x000815B0
		public unsafe override int ConsumedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NumericConvertInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x0008340C File Offset: 0x0008160C
		public unsafe override int ProducedStack
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 504654, RefRangeEnd = 504670, XrefRangeStart = 504654, XrefRangeEnd = 504670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NumericConvertInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x00083468 File Offset: 0x00081668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870311, XrefRangeEnd = 870341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), NumericConvertInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000834C0 File Offset: 0x000816C0
		// Note: this type is marked as 'beforefieldinit'.
		static NumericConvertInstruction()
		{
			Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "NumericConvertInstruction");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr);
			NumericConvertInstruction.NativeFieldInfoPtr__from = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "_from");
			NumericConvertInstruction.NativeFieldInfoPtr__to = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "_to");
			NumericConvertInstruction.NativeFieldInfoPtr__isLiftedToNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "_isLiftedToNull");
			NumericConvertInstruction.NativeMethodInfoPtr__ctor_Protected_Void_TypeCode_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666133);
			NumericConvertInstruction.NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666134);
			NumericConvertInstruction.NativeMethodInfoPtr_Convert_Protected_Abstract_Virtual_New_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666135);
			NumericConvertInstruction.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666136);
			NumericConvertInstruction.NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666137);
			NumericConvertInstruction.NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666138);
			NumericConvertInstruction.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, 100666139);
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x0004AD90 File Offset: 0x00048F90
		public NumericConvertInstruction(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x000835B8 File Offset: 0x000817B8
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x000835E0 File Offset: 0x000817E0
		public unsafe TypeCode _from
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__from);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__from)) = value;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00083604 File Offset: 0x00081804
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x0008362C File Offset: 0x0008182C
		public unsafe TypeCode _to
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__to);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__to)) = value;
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00083650 File Offset: 0x00081850
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x00083678 File Offset: 0x00081878
		public unsafe bool _isLiftedToNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__isLiftedToNull);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NumericConvertInstruction.NativeFieldInfoPtr__isLiftedToNull)) = value;
			}
		}

		// Token: 0x04000FAD RID: 4013
		private static readonly IntPtr NativeFieldInfoPtr__from;

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeFieldInfoPtr__to;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeFieldInfoPtr__isLiftedToNull;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_TypeCode_TypeCode_Boolean_0;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeMethodInfoPtr_Run_Public_Virtual_Final_Int32_InterpretedFrame_0;

		// Token: 0x04000FB2 RID: 4018
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Protected_Abstract_Virtual_New_Object_Object_0;

		// Token: 0x04000FB3 RID: 4019
		private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

		// Token: 0x04000FB4 RID: 4020
		private static readonly IntPtr NativeMethodInfoPtr_get_ConsumedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000FB5 RID: 4021
		private static readonly IntPtr NativeMethodInfoPtr_get_ProducedStack_Public_Virtual_get_Int32_0;

		// Token: 0x04000FB6 RID: 4022
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x020002B6 RID: 694
		public sealed class Unchecked : NumericConvertInstruction
		{
			// Token: 0x170005D9 RID: 1497
			// (get) Token: 0x06001709 RID: 5897 RVA: 0x0008369C File Offset: 0x0008189C
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870020, XrefRangeEnd = 870022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600170A RID: 5898 RVA: 0x000836E8 File Offset: 0x000818E8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870023, RefRangeEnd = 870025, XrefRangeStart = 870022, XrefRangeEnd = 870023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Unchecked(TypeCode from, TypeCode to, bool isLiftedToNull)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref from;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600170B RID: 5899 RVA: 0x0008376C File Offset: 0x0008196C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870025, XrefRangeEnd = 870088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object Convert(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600170C RID: 5900 RVA: 0x000837DC File Offset: 0x000819DC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 870103, RefRangeEnd = 870104, XrefRangeStart = 870088, XrefRangeEnd = 870103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertInt32(int obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600170D RID: 5901 RVA: 0x00083844 File Offset: 0x00081A44
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870118, RefRangeEnd = 870120, XrefRangeStart = 870104, XrefRangeEnd = 870118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertInt64(long obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600170E RID: 5902 RVA: 0x000838AC File Offset: 0x00081AAC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 870134, RefRangeEnd = 870135, XrefRangeStart = 870120, XrefRangeEnd = 870134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertUInt64(ulong obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600170F RID: 5903 RVA: 0x00083914 File Offset: 0x00081B14
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870149, RefRangeEnd = 870151, XrefRangeStart = 870135, XrefRangeEnd = 870149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertDouble(double obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001710 RID: 5904 RVA: 0x0008397C File Offset: 0x00081B7C
			// Note: this type is marked as 'beforefieldinit'.
			static Unchecked()
			{
				Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "Unchecked");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666140);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666141);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666142);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666143);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666144);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666145);
				NumericConvertInstruction.Unchecked.NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Unchecked>.NativeClassPtr, 100666146);
			}

			// Token: 0x06001711 RID: 5905 RVA: 0x00083A33 File Offset: 0x00081C33
			public Unchecked(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FB7 RID: 4023
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

			// Token: 0x04000FB8 RID: 4024
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0;

			// Token: 0x04000FB9 RID: 4025
			private static readonly IntPtr NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0;

			// Token: 0x04000FBA RID: 4026
			private static readonly IntPtr NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0;

			// Token: 0x04000FBB RID: 4027
			private static readonly IntPtr NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0;

			// Token: 0x04000FBC RID: 4028
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0;

			// Token: 0x04000FBD RID: 4029
			private static readonly IntPtr NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0;
		}

		// Token: 0x020002B7 RID: 695
		public sealed class Checked : NumericConvertInstruction
		{
			// Token: 0x170005DA RID: 1498
			// (get) Token: 0x06001712 RID: 5906 RVA: 0x00083A3C File Offset: 0x00081C3C
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870151, XrefRangeEnd = 870153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06001713 RID: 5907 RVA: 0x00083A88 File Offset: 0x00081C88
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870023, RefRangeEnd = 870025, XrefRangeStart = 870023, XrefRangeEnd = 870025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Checked(TypeCode from, TypeCode to, bool isLiftedToNull)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref from;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001714 RID: 5908 RVA: 0x00083B0C File Offset: 0x00081D0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870153, XrefRangeEnd = 870216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object Convert(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001715 RID: 5909 RVA: 0x00083B7C File Offset: 0x00081D7C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 870232, RefRangeEnd = 870233, XrefRangeStart = 870216, XrefRangeEnd = 870232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertInt32(int obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001716 RID: 5910 RVA: 0x00083BE4 File Offset: 0x00081DE4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870248, RefRangeEnd = 870250, XrefRangeStart = 870233, XrefRangeEnd = 870248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertInt64(long obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001717 RID: 5911 RVA: 0x00083C4C File Offset: 0x00081E4C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 870265, RefRangeEnd = 870266, XrefRangeStart = 870250, XrefRangeEnd = 870265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertUInt64(ulong obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001718 RID: 5912 RVA: 0x00083CB4 File Offset: 0x00081EB4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 870281, RefRangeEnd = 870283, XrefRangeStart = 870266, XrefRangeEnd = 870281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object ConvertDouble(double obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref obj;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001719 RID: 5913 RVA: 0x00083D1C File Offset: 0x00081F1C
			// Note: this type is marked as 'beforefieldinit'.
			static Checked()
			{
				Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "Checked");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666147);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666148);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666149);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666150);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666151);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666152);
				NumericConvertInstruction.Checked.NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.Checked>.NativeClassPtr, 100666153);
			}

			// Token: 0x0600171A RID: 5914 RVA: 0x00083A33 File Offset: 0x00081C33
			public Checked(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FBE RID: 4030
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

			// Token: 0x04000FBF RID: 4031
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeCode_TypeCode_Boolean_0;

			// Token: 0x04000FC0 RID: 4032
			private static readonly IntPtr NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0;

			// Token: 0x04000FC1 RID: 4033
			private static readonly IntPtr NativeMethodInfoPtr_ConvertInt32_Private_Object_Int32_0;

			// Token: 0x04000FC2 RID: 4034
			private static readonly IntPtr NativeMethodInfoPtr_ConvertInt64_Private_Object_Int64_0;

			// Token: 0x04000FC3 RID: 4035
			private static readonly IntPtr NativeMethodInfoPtr_ConvertUInt64_Private_Object_UInt64_0;

			// Token: 0x04000FC4 RID: 4036
			private static readonly IntPtr NativeMethodInfoPtr_ConvertDouble_Private_Object_Double_0;
		}

		// Token: 0x020002B8 RID: 696
		public sealed class ToUnderlying : NumericConvertInstruction
		{
			// Token: 0x170005DB RID: 1499
			// (get) Token: 0x0600171B RID: 5915 RVA: 0x00083DD4 File Offset: 0x00081FD4
			public unsafe override string InstructionName
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870283, XrefRangeEnd = 870285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600171C RID: 5916 RVA: 0x00083E20 File Offset: 0x00082020
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 870286, RefRangeEnd = 870287, XrefRangeStart = 870285, XrefRangeEnd = 870286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ToUnderlying(TypeCode to, bool isLiftedToNull)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref to;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isLiftedToNull;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600171D RID: 5917 RVA: 0x00083E90 File Offset: 0x00082090
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 870287, XrefRangeEnd = 870301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override Object Convert(Object obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x0600171E RID: 5918 RVA: 0x00083F00 File Offset: 0x00082100
			// Note: this type is marked as 'beforefieldinit'.
			static ToUnderlying()
			{
				Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NumericConvertInstruction>.NativeClassPtr, "ToUnderlying");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr);
				NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr, 100666154);
				NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr__ctor_Public_Void_TypeCode_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr, 100666155);
				NumericConvertInstruction.ToUnderlying.NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NumericConvertInstruction.ToUnderlying>.NativeClassPtr, 100666156);
			}

			// Token: 0x0600171F RID: 5919 RVA: 0x00083A33 File Offset: 0x00081C33
			public ToUnderlying(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000FC5 RID: 4037
			private static readonly IntPtr NativeMethodInfoPtr_get_InstructionName_Public_Virtual_get_String_0;

			// Token: 0x04000FC6 RID: 4038
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TypeCode_Boolean_0;

			// Token: 0x04000FC7 RID: 4039
			private static readonly IntPtr NativeMethodInfoPtr_Convert_Protected_Virtual_Object_Object_0;
		}
	}
}
