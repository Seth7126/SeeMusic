using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Numerics;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000055 RID: 85
	public static class ConvertUtils : Object
	{
		// Token: 0x06000453 RID: 1107 RVA: 0x00018948 File Offset: 0x00016B48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882393, RefRangeEnd = 882395, XrefRangeStart = 882389, XrefRangeEnd = 882393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrimitiveTypeCode GetTypeCode(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000189A0 File Offset: 0x00016BA0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 882423, RefRangeEnd = 882430, XrefRangeStart = 882395, XrefRangeEnd = 882423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isEnum;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00018A0C File Offset: 0x00016C0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882437, RefRangeEnd = 882438, XrefRangeStart = 882430, XrefRangeEnd = 882437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TypeInformation GetTypeInformation(IConvertible convertable)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(convertable);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_GetTypeInformation_Public_Static_TypeInformation_IConvertible_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInformation>(intPtr3) : null;
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00018A6C File Offset: 0x00016C6C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 882445, RefRangeEnd = 882448, XrefRangeStart = 882438, XrefRangeEnd = 882445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsConvertible(Type t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00018AC4 File Offset: 0x00016CC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882456, RefRangeEnd = 882457, XrefRangeStart = 882448, XrefRangeEnd = 882456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan ParseTimeSpan(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_ParseTimeSpan_Public_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00018B1C File Offset: 0x00016D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882457, XrefRangeEnd = 882491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Func<Object, Object> CreateCastConverter(StructMultiKey<Type, Type> t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(t));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_CreateCastConverter_Private_Static_Func_2_Object_Object_StructMultiKey_2_Type_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Object, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00018B80 File Offset: 0x00016D80
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 882543, RefRangeEnd = 882548, XrefRangeStart = 882491, XrefRangeEnd = 882543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static BigInteger ToBigInteger(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_ToBigInteger_Internal_Static_BigInteger_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new BigInteger(intPtr);
			}
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00018BD4 File Offset: 0x00016DD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882599, RefRangeEnd = 882600, XrefRangeStart = 882548, XrefRangeEnd = 882599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object FromBigInteger(BigInteger i, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(i));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_FromBigInteger_Public_Static_Object_BigInteger_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00018C50 File Offset: 0x00016E50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 882605, RefRangeEnd = 882606, XrefRangeStart = 882600, XrefRangeEnd = 882605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object Convert(Object initialValue, CultureInfo culture, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_Convert_Public_Static_Object_Object_CultureInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00018CE0 File Offset: 0x00016EE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882606, XrefRangeEnd = 882614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryConvert(Object initialValue, CultureInfo culture, Type targetType, out Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_TryConvert_Private_Static_Boolean_Object_CultureInfo_Type_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00018D98 File Offset: 0x00016F98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882763, RefRangeEnd = 882765, XrefRangeStart = 882614, XrefRangeEnd = 882763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConvertUtils.ConvertResult TryConvertInternal(Object initialValue, CultureInfo culture, Type targetType, out Object value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_TryConvertInternal_Private_Static_ConvertResult_Object_CultureInfo_Type_byref_Object_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			value = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00018E50 File Offset: 0x00017050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 882783, RefRangeEnd = 882785, XrefRangeStart = 882765, XrefRangeEnd = 882783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object ConvertOrCast(Object initialValue, CultureInfo culture, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialValue);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(culture);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_ConvertOrCast_Public_Static_Object_Object_CultureInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x0600045F RID: 1119 RVA: 0x00018EE0 File Offset: 0x000170E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882785, XrefRangeEnd = 882798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Object EnsureTypeAssignable(Object value, Type initialType, Type targetType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initialType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_EnsureTypeAssignable_Private_Static_Object_Object_Type_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000460 RID: 1120 RVA: 0x00018F70 File Offset: 0x00017170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882798, XrefRangeEnd = 883228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool VersionTryParse(string input, out Version result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_VersionTryParse_Public_Static_Boolean_String_byref_Version_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Version(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000461 RID: 1121 RVA: 0x00018FF8 File Offset: 0x000171F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883236, RefRangeEnd = 883238, XrefRangeStart = 883228, XrefRangeEnd = 883236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsInteger(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000462 RID: 1122 RVA: 0x00019050 File Offset: 0x00017250
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883238, RefRangeEnd = 883239, XrefRangeStart = 883238, XrefRangeEnd = 883238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseResult Int32TryParse(Il2CppStructArray<char> chars, int start, int length, out int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_Int32TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000463 RID: 1123 RVA: 0x000190E4 File Offset: 0x000172E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 883239, RefRangeEnd = 883240, XrefRangeStart = 883239, XrefRangeEnd = 883239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseResult Int64TryParse(Il2CppStructArray<char> chars, int start, int length, out long value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_Int64TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000464 RID: 1124 RVA: 0x00019178 File Offset: 0x00017378
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 883291, RefRangeEnd = 883294, XrefRangeStart = 883240, XrefRangeEnd = 883291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ParseResult DecimalTryParse(Il2CppStructArray<char> chars, int start, int length, out Decimal value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_DecimalTryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001920C File Offset: 0x0001740C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883297, RefRangeEnd = 883299, XrefRangeStart = 883294, XrefRangeEnd = 883297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryConvertGuid(string s, out Guid g)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &g;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_TryConvertGuid_Public_Static_Boolean_String_byref_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00019278 File Offset: 0x00017478
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 883301, RefRangeEnd = 883303, XrefRangeStart = 883299, XrefRangeEnd = 883301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryHexTextToInt(Il2CppStructArray<char> text, int start, int end, out int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(text);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.NativeMethodInfoPtr_TryHexTextToInt_Public_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x0001930C File Offset: 0x0001750C
		// Note: this type is marked as 'beforefieldinit'.
		static ConvertUtils()
		{
			Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ConvertUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr);
			ConvertUtils.NativeFieldInfoPtr_TypeCodeMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, "TypeCodeMap");
			ConvertUtils.NativeFieldInfoPtr_PrimitiveTypeCodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, "PrimitiveTypeCodes");
			ConvertUtils.NativeFieldInfoPtr_CastConverters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, "CastConverters");
			ConvertUtils.NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663863);
			ConvertUtils.NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663864);
			ConvertUtils.NativeMethodInfoPtr_GetTypeInformation_Public_Static_TypeInformation_IConvertible_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663865);
			ConvertUtils.NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663866);
			ConvertUtils.NativeMethodInfoPtr_ParseTimeSpan_Public_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663867);
			ConvertUtils.NativeMethodInfoPtr_CreateCastConverter_Private_Static_Func_2_Object_Object_StructMultiKey_2_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663868);
			ConvertUtils.NativeMethodInfoPtr_ToBigInteger_Internal_Static_BigInteger_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663869);
			ConvertUtils.NativeMethodInfoPtr_FromBigInteger_Public_Static_Object_BigInteger_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663870);
			ConvertUtils.NativeMethodInfoPtr_Convert_Public_Static_Object_Object_CultureInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663871);
			ConvertUtils.NativeMethodInfoPtr_TryConvert_Private_Static_Boolean_Object_CultureInfo_Type_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663872);
			ConvertUtils.NativeMethodInfoPtr_TryConvertInternal_Private_Static_ConvertResult_Object_CultureInfo_Type_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663873);
			ConvertUtils.NativeMethodInfoPtr_ConvertOrCast_Public_Static_Object_Object_CultureInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663874);
			ConvertUtils.NativeMethodInfoPtr_EnsureTypeAssignable_Private_Static_Object_Object_Type_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663875);
			ConvertUtils.NativeMethodInfoPtr_VersionTryParse_Public_Static_Boolean_String_byref_Version_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663876);
			ConvertUtils.NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663877);
			ConvertUtils.NativeMethodInfoPtr_Int32TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663878);
			ConvertUtils.NativeMethodInfoPtr_Int64TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663879);
			ConvertUtils.NativeMethodInfoPtr_DecimalTryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663880);
			ConvertUtils.NativeMethodInfoPtr_TryConvertGuid_Public_Static_Boolean_String_byref_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663881);
			ConvertUtils.NativeMethodInfoPtr_TryHexTextToInt_Public_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, 100663882);
		}

		// Token: 0x06000468 RID: 1128 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ConvertUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00019508 File Offset: 0x00017708
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00019533 File Offset: 0x00017733
		public unsafe static Dictionary<Type, PrimitiveTypeCode> TypeCodeMap
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConvertUtils.NativeFieldInfoPtr_TypeCodeMap, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, PrimitiveTypeCode>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConvertUtils.NativeFieldInfoPtr_TypeCodeMap, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00019548 File Offset: 0x00017748
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00019573 File Offset: 0x00017773
		public unsafe static Il2CppReferenceArray<TypeInformation> PrimitiveTypeCodes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConvertUtils.NativeFieldInfoPtr_PrimitiveTypeCodes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TypeInformation>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConvertUtils.NativeFieldInfoPtr_PrimitiveTypeCodes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00019588 File Offset: 0x00017788
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x000195B3 File Offset: 0x000177B3
		public unsafe static ThreadSafeStore<StructMultiKey<Type, Type>, Func<Object, Object>> CastConverters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConvertUtils.NativeFieldInfoPtr_CastConverters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ThreadSafeStore<StructMultiKey<Type, Type>, Func<Object, Object>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConvertUtils.NativeFieldInfoPtr_CastConverters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003D7 RID: 983
		private static readonly IntPtr NativeFieldInfoPtr_TypeCodeMap;

		// Token: 0x040003D8 RID: 984
		private static readonly IntPtr NativeFieldInfoPtr_PrimitiveTypeCodes;

		// Token: 0x040003D9 RID: 985
		private static readonly IntPtr NativeFieldInfoPtr_CastConverters;

		// Token: 0x040003DA RID: 986
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_0;

		// Token: 0x040003DB RID: 987
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Static_PrimitiveTypeCode_Type_byref_Boolean_0;

		// Token: 0x040003DC RID: 988
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeInformation_Public_Static_TypeInformation_IConvertible_0;

		// Token: 0x040003DD RID: 989
		private static readonly IntPtr NativeMethodInfoPtr_IsConvertible_Public_Static_Boolean_Type_0;

		// Token: 0x040003DE RID: 990
		private static readonly IntPtr NativeMethodInfoPtr_ParseTimeSpan_Public_Static_TimeSpan_String_0;

		// Token: 0x040003DF RID: 991
		private static readonly IntPtr NativeMethodInfoPtr_CreateCastConverter_Private_Static_Func_2_Object_Object_StructMultiKey_2_Type_Type_0;

		// Token: 0x040003E0 RID: 992
		private static readonly IntPtr NativeMethodInfoPtr_ToBigInteger_Internal_Static_BigInteger_Object_0;

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr_FromBigInteger_Public_Static_Object_BigInteger_Type_0;

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr_Convert_Public_Static_Object_Object_CultureInfo_Type_0;

		// Token: 0x040003E3 RID: 995
		private static readonly IntPtr NativeMethodInfoPtr_TryConvert_Private_Static_Boolean_Object_CultureInfo_Type_byref_Object_0;

		// Token: 0x040003E4 RID: 996
		private static readonly IntPtr NativeMethodInfoPtr_TryConvertInternal_Private_Static_ConvertResult_Object_CultureInfo_Type_byref_Object_0;

		// Token: 0x040003E5 RID: 997
		private static readonly IntPtr NativeMethodInfoPtr_ConvertOrCast_Public_Static_Object_Object_CultureInfo_Type_0;

		// Token: 0x040003E6 RID: 998
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTypeAssignable_Private_Static_Object_Object_Type_Type_0;

		// Token: 0x040003E7 RID: 999
		private static readonly IntPtr NativeMethodInfoPtr_VersionTryParse_Public_Static_Boolean_String_byref_Version_0;

		// Token: 0x040003E8 RID: 1000
		private static readonly IntPtr NativeMethodInfoPtr_IsInteger_Public_Static_Boolean_Object_0;

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeMethodInfoPtr_Int32TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr_Int64TryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Int64_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr_DecimalTryParse_Public_Static_ParseResult_Il2CppStructArray_1_Char_Int32_Int32_byref_Decimal_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_TryConvertGuid_Public_Static_Boolean_String_byref_Guid_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_TryHexTextToInt_Public_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_byref_Int32_0;

		// Token: 0x02000056 RID: 86
		public enum ConvertResult
		{
			// Token: 0x040003EF RID: 1007
			Success,
			// Token: 0x040003F0 RID: 1008
			CannotConvertNull,
			// Token: 0x040003F1 RID: 1009
			NotInstantiableType,
			// Token: 0x040003F2 RID: 1010
			NoValidConversion
		}

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("Newtonsoft.Json.Utilities.ConvertUtils/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique : Object
		{
			// Token: 0x0600046F RID: 1135 RVA: 0x000195C8 File Offset: 0x000177C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x00019614 File Offset: 0x00017814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 882356, XrefRangeEnd = 882389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateCastConverter_b__0(Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeMethodInfoPtr__CreateCastConverter_b__0_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x00019684 File Offset: 0x00017884
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique()
			{
				Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ConvertUtils>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr);
				ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeFieldInfoPtr_call = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr, "call");
				ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr, 100663884);
				ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeMethodInfoPtr__CreateCastConverter_b__0_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique>.NativeClassPtr, 100663885);
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700014C RID: 332
			// (get) Token: 0x06000473 RID: 1139 RVA: 0x000196EC File Offset: 0x000178EC
			// (set) Token: 0x06000474 RID: 1140 RVA: 0x00019720 File Offset: 0x00017920
			public unsafe MethodCall<Object, Object> call
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeFieldInfoPtr_call);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodCall<Object, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ConvertUtils.ObjectCompilerGeneratedNPrivateSealedMe2ObcaObUnique.NativeFieldInfoPtr_call), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003F3 RID: 1011
			private static readonly IntPtr NativeFieldInfoPtr_call;

			// Token: 0x040003F4 RID: 1012
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003F5 RID: 1013
			private static readonly IntPtr NativeMethodInfoPtr__CreateCastConverter_b__0_Internal_Object_Object_0;
		}
	}
}
