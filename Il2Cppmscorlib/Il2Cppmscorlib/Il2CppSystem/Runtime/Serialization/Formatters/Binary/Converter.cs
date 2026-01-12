using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004FE RID: 1278
	public sealed class Converter : Object
	{
		// Token: 0x06003D9B RID: 15771 RVA: 0x00151D18 File Offset: 0x0014FF18
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1329952, RefRangeEnd = 1329959, XrefRangeStart = 1329942, XrefRangeEnd = 1329952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InternalPrimitiveTypeE ToCode(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToCode_Internal_Static_InternalPrimitiveTypeE_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x00151D70 File Offset: 0x0014FF70
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1329959, RefRangeEnd = 1329962, XrefRangeStart = 1329959, XrefRangeEnd = 1329959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWriteAsByteArray(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_IsWriteAsByteArray_Internal_Static_Boolean_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x00151DC4 File Offset: 0x0014FFC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1329962, RefRangeEnd = 1329964, XrefRangeStart = 1329962, XrefRangeEnd = 1329962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int TypeLength(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_TypeLength_Internal_Static_Int32_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x00151E18 File Offset: 0x00150018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329964, XrefRangeEnd = 1329976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type ToArrayType(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToArrayType_Internal_Static_Type_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x00151E74 File Offset: 0x00150074
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1330065, RefRangeEnd = 1330067, XrefRangeStart = 1329976, XrefRangeEnd = 1330065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitTypeA()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_InitTypeA_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x00151EA8 File Offset: 0x001500A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1330156, RefRangeEnd = 1330157, XrefRangeStart = 1330067, XrefRangeEnd = 1330156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitArrayTypeA()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_InitArrayTypeA_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x00151EDC File Offset: 0x001500DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1330169, RefRangeEnd = 1330171, XrefRangeStart = 1330157, XrefRangeEnd = 1330169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type ToType(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToType_Internal_Static_Type_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x00151F38 File Offset: 0x00150138
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1330216, RefRangeEnd = 1330217, XrefRangeStart = 1330171, XrefRangeEnd = 1330216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Array CreatePrimitiveArray(InternalPrimitiveTypeE code, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_CreatePrimitiveArray_Internal_Static_Array_InternalPrimitiveTypeE_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Array>(intPtr3) : null;
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x00151FA4 File Offset: 0x001501A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1330260, RefRangeEnd = 1330262, XrefRangeStart = 1330217, XrefRangeEnd = 1330260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsPrimitiveArray(Type type, out Object typeInformation)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_IsPrimitiveArray_Internal_Static_Boolean_Type_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			typeInformation = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x0015202C File Offset: 0x0015022C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1330381, RefRangeEnd = 1330383, XrefRangeStart = 1330262, XrefRangeEnd = 1330381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitValueA()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_InitValueA_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x00152060 File Offset: 0x00150260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1330395, RefRangeEnd = 1330396, XrefRangeStart = 1330383, XrefRangeEnd = 1330395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToComType(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToComType_Internal_Static_String_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x001520B0 File Offset: 0x001502B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330396, XrefRangeEnd = 1330409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitTypeCodeA()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_InitTypeCodeA_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x001520E4 File Offset: 0x001502E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330409, XrefRangeEnd = 1330431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeCode ToTypeCode(InternalPrimitiveTypeE code)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref code;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToTypeCode_Internal_Static_TypeCode_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x00152138 File Offset: 0x00150338
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330431, XrefRangeEnd = 1330443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitCodeA()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_InitCodeA_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x0015216C File Offset: 0x0015036C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1330443, XrefRangeEnd = 1330464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static InternalPrimitiveTypeE ToPrimitiveTypeEnum(TypeCode typeCode)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_ToPrimitiveTypeEnum_Internal_Static_InternalPrimitiveTypeE_TypeCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x001521C0 File Offset: 0x001503C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1330467, RefRangeEnd = 1330470, XrefRangeStart = 1330464, XrefRangeEnd = 1330467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object FromString(string value, InternalPrimitiveTypeE code)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref code;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Converter.NativeMethodInfoPtr_FromString_Internal_Static_Object_String_InternalPrimitiveTypeE_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x00152234 File Offset: 0x00150434
		// Note: this type is marked as 'beforefieldinit'.
		static Converter()
		{
			Il2CppClassPointerStore<Converter>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "Converter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Converter>.NativeClassPtr);
			Converter.NativeFieldInfoPtr_primitiveTypeEnumLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "primitiveTypeEnumLength");
			Converter.NativeFieldInfoPtr_typeA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeA");
			Converter.NativeFieldInfoPtr_arrayTypeA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "arrayTypeA");
			Converter.NativeFieldInfoPtr_valueA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "valueA");
			Converter.NativeFieldInfoPtr_typeCodeA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeCodeA");
			Converter.NativeFieldInfoPtr_codeA = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "codeA");
			Converter.NativeFieldInfoPtr_typeofISerializable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofISerializable");
			Converter.NativeFieldInfoPtr_typeofString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofString");
			Converter.NativeFieldInfoPtr_typeofConverter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofConverter");
			Converter.NativeFieldInfoPtr_typeofBoolean = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofBoolean");
			Converter.NativeFieldInfoPtr_typeofByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofByte");
			Converter.NativeFieldInfoPtr_typeofChar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofChar");
			Converter.NativeFieldInfoPtr_typeofDecimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDecimal");
			Converter.NativeFieldInfoPtr_typeofDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDouble");
			Converter.NativeFieldInfoPtr_typeofInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt16");
			Converter.NativeFieldInfoPtr_typeofInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt32");
			Converter.NativeFieldInfoPtr_typeofInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt64");
			Converter.NativeFieldInfoPtr_typeofSByte = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofSByte");
			Converter.NativeFieldInfoPtr_typeofSingle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofSingle");
			Converter.NativeFieldInfoPtr_typeofTimeSpan = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofTimeSpan");
			Converter.NativeFieldInfoPtr_typeofDateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDateTime");
			Converter.NativeFieldInfoPtr_typeofUInt16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt16");
			Converter.NativeFieldInfoPtr_typeofUInt32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt32");
			Converter.NativeFieldInfoPtr_typeofUInt64 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt64");
			Converter.NativeFieldInfoPtr_typeofObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofObject");
			Converter.NativeFieldInfoPtr_typeofSystemVoid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofSystemVoid");
			Converter.NativeFieldInfoPtr_urtAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "urtAssembly");
			Converter.NativeFieldInfoPtr_urtAssemblyString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "urtAssemblyString");
			Converter.NativeFieldInfoPtr_typeofTypeArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofTypeArray");
			Converter.NativeFieldInfoPtr_typeofObjectArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofObjectArray");
			Converter.NativeFieldInfoPtr_typeofStringArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofStringArray");
			Converter.NativeFieldInfoPtr_typeofBooleanArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofBooleanArray");
			Converter.NativeFieldInfoPtr_typeofByteArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofByteArray");
			Converter.NativeFieldInfoPtr_typeofCharArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofCharArray");
			Converter.NativeFieldInfoPtr_typeofDecimalArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDecimalArray");
			Converter.NativeFieldInfoPtr_typeofDoubleArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDoubleArray");
			Converter.NativeFieldInfoPtr_typeofInt16Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt16Array");
			Converter.NativeFieldInfoPtr_typeofInt32Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt32Array");
			Converter.NativeFieldInfoPtr_typeofInt64Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofInt64Array");
			Converter.NativeFieldInfoPtr_typeofSByteArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofSByteArray");
			Converter.NativeFieldInfoPtr_typeofSingleArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofSingleArray");
			Converter.NativeFieldInfoPtr_typeofTimeSpanArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofTimeSpanArray");
			Converter.NativeFieldInfoPtr_typeofDateTimeArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofDateTimeArray");
			Converter.NativeFieldInfoPtr_typeofUInt16Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt16Array");
			Converter.NativeFieldInfoPtr_typeofUInt32Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt32Array");
			Converter.NativeFieldInfoPtr_typeofUInt64Array = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofUInt64Array");
			Converter.NativeFieldInfoPtr_typeofMarshalByRefObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Converter>.NativeClassPtr, "typeofMarshalByRefObject");
			Converter.NativeMethodInfoPtr_ToCode_Internal_Static_InternalPrimitiveTypeE_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671711);
			Converter.NativeMethodInfoPtr_IsWriteAsByteArray_Internal_Static_Boolean_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671712);
			Converter.NativeMethodInfoPtr_TypeLength_Internal_Static_Int32_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671713);
			Converter.NativeMethodInfoPtr_ToArrayType_Internal_Static_Type_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671714);
			Converter.NativeMethodInfoPtr_InitTypeA_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671715);
			Converter.NativeMethodInfoPtr_InitArrayTypeA_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671716);
			Converter.NativeMethodInfoPtr_ToType_Internal_Static_Type_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671717);
			Converter.NativeMethodInfoPtr_CreatePrimitiveArray_Internal_Static_Array_InternalPrimitiveTypeE_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671718);
			Converter.NativeMethodInfoPtr_IsPrimitiveArray_Internal_Static_Boolean_Type_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671719);
			Converter.NativeMethodInfoPtr_InitValueA_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671720);
			Converter.NativeMethodInfoPtr_ToComType_Internal_Static_String_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671721);
			Converter.NativeMethodInfoPtr_InitTypeCodeA_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671722);
			Converter.NativeMethodInfoPtr_ToTypeCode_Internal_Static_TypeCode_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671723);
			Converter.NativeMethodInfoPtr_InitCodeA_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671724);
			Converter.NativeMethodInfoPtr_ToPrimitiveTypeEnum_Internal_Static_InternalPrimitiveTypeE_TypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671725);
			Converter.NativeMethodInfoPtr_FromString_Internal_Static_Object_String_InternalPrimitiveTypeE_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Converter>.NativeClassPtr, 100671726);
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x0000215C File Offset: 0x0000035C
		public Converter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06003DAD RID: 15789 RVA: 0x00152750 File Offset: 0x00150950
		// (set) Token: 0x06003DAE RID: 15790 RVA: 0x0015276E File Offset: 0x0015096E
		public unsafe static int primitiveTypeEnumLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_primitiveTypeEnumLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_primitiveTypeEnumLength, (void*)(&value));
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x06003DAF RID: 15791 RVA: 0x00152780 File Offset: 0x00150980
		// (set) Token: 0x06003DB0 RID: 15792 RVA: 0x001527AB File Offset: 0x001509AB
		public unsafe static Il2CppReferenceArray<Type> typeA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x001527C0 File Offset: 0x001509C0
		// (set) Token: 0x06003DB2 RID: 15794 RVA: 0x001527EB File Offset: 0x001509EB
		public unsafe static Il2CppReferenceArray<Type> arrayTypeA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_arrayTypeA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_arrayTypeA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06003DB3 RID: 15795 RVA: 0x00152800 File Offset: 0x00150A00
		// (set) Token: 0x06003DB4 RID: 15796 RVA: 0x0015282B File Offset: 0x00150A2B
		public unsafe static Il2CppStringArray valueA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_valueA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_valueA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x00152840 File Offset: 0x00150A40
		// (set) Token: 0x06003DB6 RID: 15798 RVA: 0x0015286B File Offset: 0x00150A6B
		public unsafe static Il2CppStructArray<TypeCode> typeCodeA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeCodeA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<TypeCode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeCodeA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06003DB7 RID: 15799 RVA: 0x00152880 File Offset: 0x00150A80
		// (set) Token: 0x06003DB8 RID: 15800 RVA: 0x001528AB File Offset: 0x00150AAB
		public unsafe static Il2CppStructArray<InternalPrimitiveTypeE> codeA
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_codeA, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<InternalPrimitiveTypeE>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_codeA, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06003DB9 RID: 15801 RVA: 0x001528C0 File Offset: 0x00150AC0
		// (set) Token: 0x06003DBA RID: 15802 RVA: 0x001528EB File Offset: 0x00150AEB
		public unsafe static Type typeofISerializable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofISerializable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofISerializable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06003DBB RID: 15803 RVA: 0x00152900 File Offset: 0x00150B00
		// (set) Token: 0x06003DBC RID: 15804 RVA: 0x0015292B File Offset: 0x00150B2B
		public unsafe static Type typeofString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofString, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofString, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06003DBD RID: 15805 RVA: 0x00152940 File Offset: 0x00150B40
		// (set) Token: 0x06003DBE RID: 15806 RVA: 0x0015296B File Offset: 0x00150B6B
		public unsafe static Type typeofConverter
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofConverter, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofConverter, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x00152980 File Offset: 0x00150B80
		// (set) Token: 0x06003DC0 RID: 15808 RVA: 0x001529AB File Offset: 0x00150BAB
		public unsafe static Type typeofBoolean
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofBoolean, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofBoolean, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06003DC1 RID: 15809 RVA: 0x001529C0 File Offset: 0x00150BC0
		// (set) Token: 0x06003DC2 RID: 15810 RVA: 0x001529EB File Offset: 0x00150BEB
		public unsafe static Type typeofByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003DC3 RID: 15811 RVA: 0x00152A00 File Offset: 0x00150C00
		// (set) Token: 0x06003DC4 RID: 15812 RVA: 0x00152A2B File Offset: 0x00150C2B
		public unsafe static Type typeofChar
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofChar, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofChar, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06003DC5 RID: 15813 RVA: 0x00152A40 File Offset: 0x00150C40
		// (set) Token: 0x06003DC6 RID: 15814 RVA: 0x00152A6B File Offset: 0x00150C6B
		public unsafe static Type typeofDecimal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDecimal, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDecimal, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06003DC7 RID: 15815 RVA: 0x00152A80 File Offset: 0x00150C80
		// (set) Token: 0x06003DC8 RID: 15816 RVA: 0x00152AAB File Offset: 0x00150CAB
		public unsafe static Type typeofDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDouble, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDouble, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06003DC9 RID: 15817 RVA: 0x00152AC0 File Offset: 0x00150CC0
		// (set) Token: 0x06003DCA RID: 15818 RVA: 0x00152AEB File Offset: 0x00150CEB
		public unsafe static Type typeofInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06003DCB RID: 15819 RVA: 0x00152B00 File Offset: 0x00150D00
		// (set) Token: 0x06003DCC RID: 15820 RVA: 0x00152B2B File Offset: 0x00150D2B
		public unsafe static Type typeofInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06003DCD RID: 15821 RVA: 0x00152B40 File Offset: 0x00150D40
		// (set) Token: 0x06003DCE RID: 15822 RVA: 0x00152B6B File Offset: 0x00150D6B
		public unsafe static Type typeofInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003DCF RID: 15823 RVA: 0x00152B80 File Offset: 0x00150D80
		// (set) Token: 0x06003DD0 RID: 15824 RVA: 0x00152BAB File Offset: 0x00150DAB
		public unsafe static Type typeofSByte
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofSByte, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofSByte, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003DD1 RID: 15825 RVA: 0x00152BC0 File Offset: 0x00150DC0
		// (set) Token: 0x06003DD2 RID: 15826 RVA: 0x00152BEB File Offset: 0x00150DEB
		public unsafe static Type typeofSingle
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofSingle, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofSingle, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003DD3 RID: 15827 RVA: 0x00152C00 File Offset: 0x00150E00
		// (set) Token: 0x06003DD4 RID: 15828 RVA: 0x00152C2B File Offset: 0x00150E2B
		public unsafe static Type typeofTimeSpan
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofTimeSpan, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofTimeSpan, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003DD5 RID: 15829 RVA: 0x00152C40 File Offset: 0x00150E40
		// (set) Token: 0x06003DD6 RID: 15830 RVA: 0x00152C6B File Offset: 0x00150E6B
		public unsafe static Type typeofDateTime
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDateTime, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDateTime, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003DD7 RID: 15831 RVA: 0x00152C80 File Offset: 0x00150E80
		// (set) Token: 0x06003DD8 RID: 15832 RVA: 0x00152CAB File Offset: 0x00150EAB
		public unsafe static Type typeofUInt16
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt16, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt16, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003DD9 RID: 15833 RVA: 0x00152CC0 File Offset: 0x00150EC0
		// (set) Token: 0x06003DDA RID: 15834 RVA: 0x00152CEB File Offset: 0x00150EEB
		public unsafe static Type typeofUInt32
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt32, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt32, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003DDB RID: 15835 RVA: 0x00152D00 File Offset: 0x00150F00
		// (set) Token: 0x06003DDC RID: 15836 RVA: 0x00152D2B File Offset: 0x00150F2B
		public unsafe static Type typeofUInt64
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt64, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt64, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003DDD RID: 15837 RVA: 0x00152D40 File Offset: 0x00150F40
		// (set) Token: 0x06003DDE RID: 15838 RVA: 0x00152D6B File Offset: 0x00150F6B
		public unsafe static Type typeofObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003DDF RID: 15839 RVA: 0x00152D80 File Offset: 0x00150F80
		// (set) Token: 0x06003DE0 RID: 15840 RVA: 0x00152DAB File Offset: 0x00150FAB
		public unsafe static Type typeofSystemVoid
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofSystemVoid, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofSystemVoid, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003DE1 RID: 15841 RVA: 0x00152DC0 File Offset: 0x00150FC0
		// (set) Token: 0x06003DE2 RID: 15842 RVA: 0x00152DEB File Offset: 0x00150FEB
		public unsafe static Assembly urtAssembly
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_urtAssembly, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_urtAssembly, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003DE3 RID: 15843 RVA: 0x00152E00 File Offset: 0x00151000
		// (set) Token: 0x06003DE4 RID: 15844 RVA: 0x00152E20 File Offset: 0x00151020
		public unsafe static string urtAssemblyString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_urtAssemblyString, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_urtAssemblyString, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003DE5 RID: 15845 RVA: 0x00152E38 File Offset: 0x00151038
		// (set) Token: 0x06003DE6 RID: 15846 RVA: 0x00152E63 File Offset: 0x00151063
		public unsafe static Type typeofTypeArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofTypeArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofTypeArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003DE7 RID: 15847 RVA: 0x00152E78 File Offset: 0x00151078
		// (set) Token: 0x06003DE8 RID: 15848 RVA: 0x00152EA3 File Offset: 0x001510A3
		public unsafe static Type typeofObjectArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofObjectArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofObjectArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003DE9 RID: 15849 RVA: 0x00152EB8 File Offset: 0x001510B8
		// (set) Token: 0x06003DEA RID: 15850 RVA: 0x00152EE3 File Offset: 0x001510E3
		public unsafe static Type typeofStringArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofStringArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofStringArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003DEB RID: 15851 RVA: 0x00152EF8 File Offset: 0x001510F8
		// (set) Token: 0x06003DEC RID: 15852 RVA: 0x00152F23 File Offset: 0x00151123
		public unsafe static Type typeofBooleanArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofBooleanArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofBooleanArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003DED RID: 15853 RVA: 0x00152F38 File Offset: 0x00151138
		// (set) Token: 0x06003DEE RID: 15854 RVA: 0x00152F63 File Offset: 0x00151163
		public unsafe static Type typeofByteArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofByteArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofByteArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003DEF RID: 15855 RVA: 0x00152F78 File Offset: 0x00151178
		// (set) Token: 0x06003DF0 RID: 15856 RVA: 0x00152FA3 File Offset: 0x001511A3
		public unsafe static Type typeofCharArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofCharArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofCharArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003DF1 RID: 15857 RVA: 0x00152FB8 File Offset: 0x001511B8
		// (set) Token: 0x06003DF2 RID: 15858 RVA: 0x00152FE3 File Offset: 0x001511E3
		public unsafe static Type typeofDecimalArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDecimalArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDecimalArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003DF3 RID: 15859 RVA: 0x00152FF8 File Offset: 0x001511F8
		// (set) Token: 0x06003DF4 RID: 15860 RVA: 0x00153023 File Offset: 0x00151223
		public unsafe static Type typeofDoubleArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDoubleArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDoubleArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003DF5 RID: 15861 RVA: 0x00153038 File Offset: 0x00151238
		// (set) Token: 0x06003DF6 RID: 15862 RVA: 0x00153063 File Offset: 0x00151263
		public unsafe static Type typeofInt16Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt16Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt16Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003DF7 RID: 15863 RVA: 0x00153078 File Offset: 0x00151278
		// (set) Token: 0x06003DF8 RID: 15864 RVA: 0x001530A3 File Offset: 0x001512A3
		public unsafe static Type typeofInt32Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt32Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt32Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003DF9 RID: 15865 RVA: 0x001530B8 File Offset: 0x001512B8
		// (set) Token: 0x06003DFA RID: 15866 RVA: 0x001530E3 File Offset: 0x001512E3
		public unsafe static Type typeofInt64Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofInt64Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofInt64Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8D RID: 3725
		// (get) Token: 0x06003DFB RID: 15867 RVA: 0x001530F8 File Offset: 0x001512F8
		// (set) Token: 0x06003DFC RID: 15868 RVA: 0x00153123 File Offset: 0x00151323
		public unsafe static Type typeofSByteArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofSByteArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofSByteArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003DFD RID: 15869 RVA: 0x00153138 File Offset: 0x00151338
		// (set) Token: 0x06003DFE RID: 15870 RVA: 0x00153163 File Offset: 0x00151363
		public unsafe static Type typeofSingleArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofSingleArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofSingleArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003DFF RID: 15871 RVA: 0x00153178 File Offset: 0x00151378
		// (set) Token: 0x06003E00 RID: 15872 RVA: 0x001531A3 File Offset: 0x001513A3
		public unsafe static Type typeofTimeSpanArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofTimeSpanArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofTimeSpanArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E90 RID: 3728
		// (get) Token: 0x06003E01 RID: 15873 RVA: 0x001531B8 File Offset: 0x001513B8
		// (set) Token: 0x06003E02 RID: 15874 RVA: 0x001531E3 File Offset: 0x001513E3
		public unsafe static Type typeofDateTimeArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofDateTimeArray, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofDateTimeArray, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x06003E03 RID: 15875 RVA: 0x001531F8 File Offset: 0x001513F8
		// (set) Token: 0x06003E04 RID: 15876 RVA: 0x00153223 File Offset: 0x00151423
		public unsafe static Type typeofUInt16Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt16Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt16Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E92 RID: 3730
		// (get) Token: 0x06003E05 RID: 15877 RVA: 0x00153238 File Offset: 0x00151438
		// (set) Token: 0x06003E06 RID: 15878 RVA: 0x00153263 File Offset: 0x00151463
		public unsafe static Type typeofUInt32Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt32Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt32Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E93 RID: 3731
		// (get) Token: 0x06003E07 RID: 15879 RVA: 0x00153278 File Offset: 0x00151478
		// (set) Token: 0x06003E08 RID: 15880 RVA: 0x001532A3 File Offset: 0x001514A3
		public unsafe static Type typeofUInt64Array
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofUInt64Array, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofUInt64Array, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000E94 RID: 3732
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x001532B8 File Offset: 0x001514B8
		// (set) Token: 0x06003E0A RID: 15882 RVA: 0x001532E3 File Offset: 0x001514E3
		public unsafe static Type typeofMarshalByRefObject
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Converter.NativeFieldInfoPtr_typeofMarshalByRefObject, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Converter.NativeFieldInfoPtr_typeofMarshalByRefObject, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400343A RID: 13370
		private static readonly IntPtr NativeFieldInfoPtr_primitiveTypeEnumLength;

		// Token: 0x0400343B RID: 13371
		private static readonly IntPtr NativeFieldInfoPtr_typeA;

		// Token: 0x0400343C RID: 13372
		private static readonly IntPtr NativeFieldInfoPtr_arrayTypeA;

		// Token: 0x0400343D RID: 13373
		private static readonly IntPtr NativeFieldInfoPtr_valueA;

		// Token: 0x0400343E RID: 13374
		private static readonly IntPtr NativeFieldInfoPtr_typeCodeA;

		// Token: 0x0400343F RID: 13375
		private static readonly IntPtr NativeFieldInfoPtr_codeA;

		// Token: 0x04003440 RID: 13376
		private static readonly IntPtr NativeFieldInfoPtr_typeofISerializable;

		// Token: 0x04003441 RID: 13377
		private static readonly IntPtr NativeFieldInfoPtr_typeofString;

		// Token: 0x04003442 RID: 13378
		private static readonly IntPtr NativeFieldInfoPtr_typeofConverter;

		// Token: 0x04003443 RID: 13379
		private static readonly IntPtr NativeFieldInfoPtr_typeofBoolean;

		// Token: 0x04003444 RID: 13380
		private static readonly IntPtr NativeFieldInfoPtr_typeofByte;

		// Token: 0x04003445 RID: 13381
		private static readonly IntPtr NativeFieldInfoPtr_typeofChar;

		// Token: 0x04003446 RID: 13382
		private static readonly IntPtr NativeFieldInfoPtr_typeofDecimal;

		// Token: 0x04003447 RID: 13383
		private static readonly IntPtr NativeFieldInfoPtr_typeofDouble;

		// Token: 0x04003448 RID: 13384
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt16;

		// Token: 0x04003449 RID: 13385
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt32;

		// Token: 0x0400344A RID: 13386
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt64;

		// Token: 0x0400344B RID: 13387
		private static readonly IntPtr NativeFieldInfoPtr_typeofSByte;

		// Token: 0x0400344C RID: 13388
		private static readonly IntPtr NativeFieldInfoPtr_typeofSingle;

		// Token: 0x0400344D RID: 13389
		private static readonly IntPtr NativeFieldInfoPtr_typeofTimeSpan;

		// Token: 0x0400344E RID: 13390
		private static readonly IntPtr NativeFieldInfoPtr_typeofDateTime;

		// Token: 0x0400344F RID: 13391
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt16;

		// Token: 0x04003450 RID: 13392
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt32;

		// Token: 0x04003451 RID: 13393
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt64;

		// Token: 0x04003452 RID: 13394
		private static readonly IntPtr NativeFieldInfoPtr_typeofObject;

		// Token: 0x04003453 RID: 13395
		private static readonly IntPtr NativeFieldInfoPtr_typeofSystemVoid;

		// Token: 0x04003454 RID: 13396
		private static readonly IntPtr NativeFieldInfoPtr_urtAssembly;

		// Token: 0x04003455 RID: 13397
		private static readonly IntPtr NativeFieldInfoPtr_urtAssemblyString;

		// Token: 0x04003456 RID: 13398
		private static readonly IntPtr NativeFieldInfoPtr_typeofTypeArray;

		// Token: 0x04003457 RID: 13399
		private static readonly IntPtr NativeFieldInfoPtr_typeofObjectArray;

		// Token: 0x04003458 RID: 13400
		private static readonly IntPtr NativeFieldInfoPtr_typeofStringArray;

		// Token: 0x04003459 RID: 13401
		private static readonly IntPtr NativeFieldInfoPtr_typeofBooleanArray;

		// Token: 0x0400345A RID: 13402
		private static readonly IntPtr NativeFieldInfoPtr_typeofByteArray;

		// Token: 0x0400345B RID: 13403
		private static readonly IntPtr NativeFieldInfoPtr_typeofCharArray;

		// Token: 0x0400345C RID: 13404
		private static readonly IntPtr NativeFieldInfoPtr_typeofDecimalArray;

		// Token: 0x0400345D RID: 13405
		private static readonly IntPtr NativeFieldInfoPtr_typeofDoubleArray;

		// Token: 0x0400345E RID: 13406
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt16Array;

		// Token: 0x0400345F RID: 13407
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt32Array;

		// Token: 0x04003460 RID: 13408
		private static readonly IntPtr NativeFieldInfoPtr_typeofInt64Array;

		// Token: 0x04003461 RID: 13409
		private static readonly IntPtr NativeFieldInfoPtr_typeofSByteArray;

		// Token: 0x04003462 RID: 13410
		private static readonly IntPtr NativeFieldInfoPtr_typeofSingleArray;

		// Token: 0x04003463 RID: 13411
		private static readonly IntPtr NativeFieldInfoPtr_typeofTimeSpanArray;

		// Token: 0x04003464 RID: 13412
		private static readonly IntPtr NativeFieldInfoPtr_typeofDateTimeArray;

		// Token: 0x04003465 RID: 13413
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt16Array;

		// Token: 0x04003466 RID: 13414
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt32Array;

		// Token: 0x04003467 RID: 13415
		private static readonly IntPtr NativeFieldInfoPtr_typeofUInt64Array;

		// Token: 0x04003468 RID: 13416
		private static readonly IntPtr NativeFieldInfoPtr_typeofMarshalByRefObject;

		// Token: 0x04003469 RID: 13417
		private static readonly IntPtr NativeMethodInfoPtr_ToCode_Internal_Static_InternalPrimitiveTypeE_Type_0;

		// Token: 0x0400346A RID: 13418
		private static readonly IntPtr NativeMethodInfoPtr_IsWriteAsByteArray_Internal_Static_Boolean_InternalPrimitiveTypeE_0;

		// Token: 0x0400346B RID: 13419
		private static readonly IntPtr NativeMethodInfoPtr_TypeLength_Internal_Static_Int32_InternalPrimitiveTypeE_0;

		// Token: 0x0400346C RID: 13420
		private static readonly IntPtr NativeMethodInfoPtr_ToArrayType_Internal_Static_Type_InternalPrimitiveTypeE_0;

		// Token: 0x0400346D RID: 13421
		private static readonly IntPtr NativeMethodInfoPtr_InitTypeA_Private_Static_Void_0;

		// Token: 0x0400346E RID: 13422
		private static readonly IntPtr NativeMethodInfoPtr_InitArrayTypeA_Private_Static_Void_0;

		// Token: 0x0400346F RID: 13423
		private static readonly IntPtr NativeMethodInfoPtr_ToType_Internal_Static_Type_InternalPrimitiveTypeE_0;

		// Token: 0x04003470 RID: 13424
		private static readonly IntPtr NativeMethodInfoPtr_CreatePrimitiveArray_Internal_Static_Array_InternalPrimitiveTypeE_Int32_0;

		// Token: 0x04003471 RID: 13425
		private static readonly IntPtr NativeMethodInfoPtr_IsPrimitiveArray_Internal_Static_Boolean_Type_byref_Object_0;

		// Token: 0x04003472 RID: 13426
		private static readonly IntPtr NativeMethodInfoPtr_InitValueA_Private_Static_Void_0;

		// Token: 0x04003473 RID: 13427
		private static readonly IntPtr NativeMethodInfoPtr_ToComType_Internal_Static_String_InternalPrimitiveTypeE_0;

		// Token: 0x04003474 RID: 13428
		private static readonly IntPtr NativeMethodInfoPtr_InitTypeCodeA_Private_Static_Void_0;

		// Token: 0x04003475 RID: 13429
		private static readonly IntPtr NativeMethodInfoPtr_ToTypeCode_Internal_Static_TypeCode_InternalPrimitiveTypeE_0;

		// Token: 0x04003476 RID: 13430
		private static readonly IntPtr NativeMethodInfoPtr_InitCodeA_Private_Static_Void_0;

		// Token: 0x04003477 RID: 13431
		private static readonly IntPtr NativeMethodInfoPtr_ToPrimitiveTypeEnum_Internal_Static_InternalPrimitiveTypeE_TypeCode_0;

		// Token: 0x04003478 RID: 13432
		private static readonly IntPtr NativeMethodInfoPtr_FromString_Internal_Static_Object_String_InternalPrimitiveTypeE_0;
	}
}
