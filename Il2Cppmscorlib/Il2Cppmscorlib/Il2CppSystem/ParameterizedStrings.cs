using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x0200021C RID: 540
	public static class ParameterizedStrings : Object
	{
		// Token: 0x06001B28 RID: 6952 RVA: 0x000A3ADC File Offset: 0x000A1CDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286705, RefRangeEnd = 1286706, XrefRangeStart = 1286687, XrefRangeEnd = 1286705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Evaluate(string format, Il2CppReferenceArray<ParameterizedStrings.FormatParam> args = null)
		{
			if (args == null)
			{
				args = new Il2CppStructArray<ParameterizedStrings.FormatParam>(0L);
			}
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_Evaluate_Public_Static_String_String_Il2CppReferenceArray_1_FormatParam_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000A3B5C File Offset: 0x000A1D5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1286835, RefRangeEnd = 1286838, XrefRangeStart = 1286706, XrefRangeEnd = 1286835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EvaluateInternal(string format, ref int pos, Il2CppReferenceArray<ParameterizedStrings.FormatParam> args, ParameterizedStrings.LowLevelStack stack, ref Il2CppReferenceArray<ParameterizedStrings.FormatParam> dynamicVars, ref Il2CppReferenceArray<ParameterizedStrings.FormatParam> staticVars)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stack);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dynamicVars);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(staticVars);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_EvaluateInternal_Private_Static_String_String_byref_Int32_Il2CppReferenceArray_1_FormatParam_LowLevelStack_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x000A3C28 File Offset: 0x000A1E28
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1117946, RefRangeEnd = 1117950, XrefRangeStart = 1117946, XrefRangeEnd = 1117950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool AsBool(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_AsBool_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x000A3C7C File Offset: 0x000A1E7C
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 1117928, RefRangeEnd = 1117945, XrefRangeStart = 1117928, XrefRangeEnd = 1117945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AsInt(bool b)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_AsInt_Private_Static_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x000A3CD0 File Offset: 0x000A1ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286838, XrefRangeEnd = 1286844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string StringFromAsciiBytes(Il2CppStructArray<byte> buffer, int offset, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_StringFromAsciiBytes_Private_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x000A3D4C File Offset: 0x000A1F4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286849, RefRangeEnd = 1286851, XrefRangeStart = 1286844, XrefRangeEnd = 1286849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int snprintf(byte* str, IntPtr size, string format, string arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg1);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x000A3DE8 File Offset: 0x000A1FE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286854, RefRangeEnd = 1286856, XrefRangeStart = 1286851, XrefRangeEnd = 1286854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int snprintf(byte* str, IntPtr size, string format, int arg1)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref arg1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B2F RID: 6959 RVA: 0x000A3E80 File Offset: 0x000A2080
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286880, RefRangeEnd = 1286881, XrefRangeStart = 1286856, XrefRangeEnd = 1286880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string FormatPrintF(string format, Object arg)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_FormatPrintF_Private_Static_String_String_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B30 RID: 6960 RVA: 0x000A3EEC File Offset: 0x000A20EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1286888, RefRangeEnd = 1286890, XrefRangeStart = 1286881, XrefRangeEnd = 1286888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<ParameterizedStrings.FormatParam> GetDynamicOrStaticVariables(char c, ref Il2CppReferenceArray<ParameterizedStrings.FormatParam> dynamicVars, ref Il2CppReferenceArray<ParameterizedStrings.FormatParam> staticVars, out int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(dynamicVars);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(staticVars);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.NativeMethodInfoPtr_GetDynamicOrStaticVariables_Private_Static_Il2CppReferenceArray_1_FormatParam_Char_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterizedStrings.FormatParam>>(intPtr3) : null;
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x000A3F8B File Offset: 0x000A218B
		public static string Evaluate(string format, params ParameterizedStrings.FormatParam[] args)
		{
			return ParameterizedStrings.Evaluate(format, new Il2CppReferenceArray<ParameterizedStrings.FormatParam>(args));
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x000A3FA0 File Offset: 0x000A21A0
		// Note: this type is marked as 'beforefieldinit'.
		static ParameterizedStrings()
		{
			Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "ParameterizedStrings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr);
			ParameterizedStrings.NativeFieldInfoPtr__cachedStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, "_cachedStack");
			ParameterizedStrings.NativeMethodInfoPtr_Evaluate_Public_Static_String_String_Il2CppReferenceArray_1_FormatParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667503);
			ParameterizedStrings.NativeMethodInfoPtr_EvaluateInternal_Private_Static_String_String_byref_Int32_Il2CppReferenceArray_1_FormatParam_LowLevelStack_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667504);
			ParameterizedStrings.NativeMethodInfoPtr_AsBool_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667505);
			ParameterizedStrings.NativeMethodInfoPtr_AsInt_Private_Static_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667506);
			ParameterizedStrings.NativeMethodInfoPtr_StringFromAsciiBytes_Private_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667507);
			ParameterizedStrings.NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667508);
			ParameterizedStrings.NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667509);
			ParameterizedStrings.NativeMethodInfoPtr_FormatPrintF_Private_Static_String_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667510);
			ParameterizedStrings.NativeMethodInfoPtr_GetDynamicOrStaticVariables_Private_Static_Il2CppReferenceArray_1_FormatParam_Char_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, 100667511);
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x0000215C File Offset: 0x0000035C
		public ParameterizedStrings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000A4098 File Offset: 0x000A2298
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x000A40C3 File Offset: 0x000A22C3
		public unsafe static ParameterizedStrings.LowLevelStack _cachedStack
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParameterizedStrings.NativeFieldInfoPtr__cachedStack, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParameterizedStrings.LowLevelStack>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParameterizedStrings.NativeFieldInfoPtr__cachedStack, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040018E8 RID: 6376
		private static readonly IntPtr NativeFieldInfoPtr__cachedStack;

		// Token: 0x040018E9 RID: 6377
		private static readonly IntPtr NativeMethodInfoPtr_Evaluate_Public_Static_String_String_Il2CppReferenceArray_1_FormatParam_0;

		// Token: 0x040018EA RID: 6378
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateInternal_Private_Static_String_String_byref_Int32_Il2CppReferenceArray_1_FormatParam_LowLevelStack_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_0;

		// Token: 0x040018EB RID: 6379
		private static readonly IntPtr NativeMethodInfoPtr_AsBool_Private_Static_Boolean_Int32_0;

		// Token: 0x040018EC RID: 6380
		private static readonly IntPtr NativeMethodInfoPtr_AsInt_Private_Static_Int32_Boolean_0;

		// Token: 0x040018ED RID: 6381
		private static readonly IntPtr NativeMethodInfoPtr_StringFromAsciiBytes_Private_Static_String_Il2CppStructArray_1_Byte_Int32_Int32_0;

		// Token: 0x040018EE RID: 6382
		private static readonly IntPtr NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_String_0;

		// Token: 0x040018EF RID: 6383
		private static readonly IntPtr NativeMethodInfoPtr_snprintf_Private_Static_Int32_ptr_Byte_IntPtr_String_Int32_0;

		// Token: 0x040018F0 RID: 6384
		private static readonly IntPtr NativeMethodInfoPtr_FormatPrintF_Private_Static_String_String_Object_0;

		// Token: 0x040018F1 RID: 6385
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicOrStaticVariables_Private_Static_Il2CppReferenceArray_1_FormatParam_Char_byref_Il2CppReferenceArray_1_FormatParam_byref_Il2CppReferenceArray_1_FormatParam_byref_Int32_0;

		// Token: 0x0200021D RID: 541
		public sealed class FormatParam : ValueType
		{
			// Token: 0x06001B36 RID: 6966 RVA: 0x000A40D8 File Offset: 0x000A22D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286649, XrefRangeEnd = 1286650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FormatParam(int value)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001B37 RID: 6967 RVA: 0x000A413C File Offset: 0x000A233C
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 496178, RefRangeEnd = 496191, XrefRangeStart = 496178, XrefRangeEnd = 496191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FormatParam(int intValue, string stringValue)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref intValue;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(stringValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr__ctor_Private_Void_Int32_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B38 RID: 6968 RVA: 0x000A41B8 File Offset: 0x000A23B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286650, XrefRangeEnd = 1286651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public new unsafe static implicit operator ParameterizedStrings.FormatParam(int value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr_op_Implicit_Public_Static_FormatParam_Int32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return new ParameterizedStrings.FormatParam(intPtr);
				}
			}

			// Token: 0x170004F6 RID: 1270
			// (get) Token: 0x06001B39 RID: 6969 RVA: 0x000A4208 File Offset: 0x000A2408
			public unsafe int Int32
			{
				[CallerCount(132)]
				[CachedScanResults(RefRangeStart = 34294, RefRangeEnd = 34426, XrefRangeStart = 34294, XrefRangeEnd = 34426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_Int32_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170004F7 RID: 1271
			// (get) Token: 0x06001B3A RID: 6970 RVA: 0x000A4260 File Offset: 0x000A2460
			public unsafe string String
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286651, XrefRangeEnd = 1286653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_String_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170004F8 RID: 1272
			// (get) Token: 0x06001B3B RID: 6971 RVA: 0x000A42B0 File Offset: 0x000A24B0
			public unsafe Object Object
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286653, XrefRangeEnd = 1286656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_Object_Public_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001B3C RID: 6972 RVA: 0x000A430C File Offset: 0x000A250C
			// Note: this type is marked as 'beforefieldinit'.
			static FormatParam()
			{
				Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, "FormatParam");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr);
				ParameterizedStrings.FormatParam.NativeFieldInfoPtr__int32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, "_int32");
				ParameterizedStrings.FormatParam.NativeFieldInfoPtr__string = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, "_string");
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667512);
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr__ctor_Private_Void_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667513);
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr_op_Implicit_Public_Static_FormatParam_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667514);
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_Int32_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667515);
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_String_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667516);
				ParameterizedStrings.FormatParam.NativeMethodInfoPtr_get_Object_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr, 100667517);
			}

			// Token: 0x06001B3D RID: 6973 RVA: 0x00007B0B File Offset: 0x00005D0B
			public FormatParam(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001B3E RID: 6974 RVA: 0x000A43D7 File Offset: 0x000A25D7
			public FormatParam()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterizedStrings.FormatParam>.NativeClassPtr))
			{
			}

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x06001B3F RID: 6975 RVA: 0x000A43EC File Offset: 0x000A25EC
			// (set) Token: 0x06001B40 RID: 6976 RVA: 0x000A4414 File Offset: 0x000A2614
			public unsafe int _int32
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.FormatParam.NativeFieldInfoPtr__int32);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.FormatParam.NativeFieldInfoPtr__int32)) = value;
				}
			}

			// Token: 0x170004F5 RID: 1269
			// (get) Token: 0x06001B41 RID: 6977 RVA: 0x000A4438 File Offset: 0x000A2638
			// (set) Token: 0x06001B42 RID: 6978 RVA: 0x000A4461 File Offset: 0x000A2661
			public unsafe string _string
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.FormatParam.NativeFieldInfoPtr__string);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.FormatParam.NativeFieldInfoPtr__string), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x040018F2 RID: 6386
			private static readonly IntPtr NativeFieldInfoPtr__int32;

			// Token: 0x040018F3 RID: 6387
			private static readonly IntPtr NativeFieldInfoPtr__string;

			// Token: 0x040018F4 RID: 6388
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040018F5 RID: 6389
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Int32_String_0;

			// Token: 0x040018F6 RID: 6390
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_FormatParam_Int32_0;

			// Token: 0x040018F7 RID: 6391
			private static readonly IntPtr NativeMethodInfoPtr_get_Int32_Public_get_Int32_0;

			// Token: 0x040018F8 RID: 6392
			private static readonly IntPtr NativeMethodInfoPtr_get_String_Public_get_String_0;

			// Token: 0x040018F9 RID: 6393
			private static readonly IntPtr NativeMethodInfoPtr_get_Object_Public_get_Object_0;
		}

		// Token: 0x0200021E RID: 542
		public sealed class LowLevelStack : Object
		{
			// Token: 0x06001B43 RID: 6979 RVA: 0x000A4488 File Offset: 0x000A2688
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286656, XrefRangeEnd = 1286660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LowLevelStack()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B44 RID: 6980 RVA: 0x000A44D4 File Offset: 0x000A26D4
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1286660, RefRangeEnd = 1286672, XrefRangeStart = 1286660, XrefRangeEnd = 1286660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParameterizedStrings.FormatParam Pop()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Pop_Public_FormatParam_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ParameterizedStrings.FormatParam(intPtr);
			}

			// Token: 0x06001B45 RID: 6981 RVA: 0x000A4520 File Offset: 0x000A2720
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1286680, RefRangeEnd = 1286686, XrefRangeStart = 1286672, XrefRangeEnd = 1286680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Push(ParameterizedStrings.FormatParam item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(item));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Push_Public_Void_FormatParam_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06001B46 RID: 6982 RVA: 0x000A4580 File Offset: 0x000A2780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286686, XrefRangeEnd = 1286687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Clear()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001B47 RID: 6983 RVA: 0x000A45C4 File Offset: 0x000A27C4
			// Note: this type is marked as 'beforefieldinit'.
			static LowLevelStack()
			{
				Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParameterizedStrings>.NativeClassPtr, "LowLevelStack");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr);
				ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__arr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, "_arr");
				ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, "_count");
				ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, 100667518);
				ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Pop_Public_FormatParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, 100667519);
				ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Push_Public_Void_FormatParam_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, 100667520);
				ParameterizedStrings.LowLevelStack.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParameterizedStrings.LowLevelStack>.NativeClassPtr, 100667521);
			}

			// Token: 0x06001B48 RID: 6984 RVA: 0x0000215C File Offset: 0x0000035C
			public LowLevelStack(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004F9 RID: 1273
			// (get) Token: 0x06001B49 RID: 6985 RVA: 0x000A4668 File Offset: 0x000A2868
			// (set) Token: 0x06001B4A RID: 6986 RVA: 0x000A469C File Offset: 0x000A289C
			public unsafe Il2CppReferenceArray<ParameterizedStrings.FormatParam> _arr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__arr);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ParameterizedStrings.FormatParam>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__arr), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004FA RID: 1274
			// (get) Token: 0x06001B4B RID: 6987 RVA: 0x000A46C4 File Offset: 0x000A28C4
			// (set) Token: 0x06001B4C RID: 6988 RVA: 0x000A46EC File Offset: 0x000A28EC
			public unsafe int _count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParameterizedStrings.LowLevelStack.NativeFieldInfoPtr__count)) = value;
				}
			}

			// Token: 0x040018FA RID: 6394
			private static readonly IntPtr NativeFieldInfoPtr__arr;

			// Token: 0x040018FB RID: 6395
			private static readonly IntPtr NativeFieldInfoPtr__count;

			// Token: 0x040018FC RID: 6396
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040018FD RID: 6397
			private static readonly IntPtr NativeMethodInfoPtr_Pop_Public_FormatParam_0;

			// Token: 0x040018FE RID: 6398
			private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_FormatParam_0;

			// Token: 0x040018FF RID: 6399
			private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;
		}
	}
}
