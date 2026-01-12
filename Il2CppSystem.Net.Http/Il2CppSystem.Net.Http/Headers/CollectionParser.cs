using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Net.Http.Headers
{
	// Token: 0x02000024 RID: 36
	public static class CollectionParser : Object
	{
		// Token: 0x0600022F RID: 559 RVA: 0x0000C120 File Offset: 0x0000A320
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1129291, RefRangeEnd = 1129303, XrefRangeStart = 1129279, XrefRangeEnd = 1129291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse<T>(string input, int minimalCount, ElementTryParser<T> parser, out List<T> result) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parser);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionParser.MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_Int32_ElementTryParser_1_T_byref_List_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129303, XrefRangeEnd = 1129312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string input, int minimalCount, out List<string> result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minimalCount;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionParser.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_byref_List_1_String_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new List(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000C270 File Offset: 0x0000A470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1129312, XrefRangeEnd = 1129325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParseStringElement(Lexer lexer, out string parsedValue, out Token t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(lexer);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &t;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CollectionParser.NativeMethodInfoPtr_TryParseStringElement_Private_Static_Boolean_Lexer_byref_String_byref_Token_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			parsedValue = IL2CPP.Il2CppStringToManaged(intPtr);
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000C304 File Offset: 0x0000A504
		// Note: this type is marked as 'beforefieldinit'.
		static CollectionParser()
		{
			Il2CppClassPointerStore<CollectionParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Net.Http.dll", "System.Net.Http.Headers", "CollectionParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CollectionParser>.NativeClassPtr);
			CollectionParser.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_ElementTryParser_1_T_byref_List_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionParser>.NativeClassPtr, 100663507);
			CollectionParser.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_byref_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionParser>.NativeClassPtr, 100663508);
			CollectionParser.NativeMethodInfoPtr_TryParseStringElement_Private_Static_Boolean_Lexer_byref_String_byref_Token_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CollectionParser>.NativeClassPtr, 100663509);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00002823 File Offset: 0x00000A23
		public CollectionParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000166 RID: 358
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_ElementTryParser_1_T_byref_List_1_T_0;

		// Token: 0x04000167 RID: 359
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_byref_List_1_String_0;

		// Token: 0x04000168 RID: 360
		private static readonly IntPtr NativeMethodInfoPtr_TryParseStringElement_Private_Static_Boolean_Lexer_byref_String_byref_Token_0;

		// Token: 0x02000025 RID: 37
		private sealed class MethodInfoStoreGeneric_TryParse_Public_Static_Boolean_String_Int32_ElementTryParser_1_T_byref_List_1_T_0<T>
		{
			// Token: 0x04000169 RID: 361
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CollectionParser.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_Int32_ElementTryParser_1_T_byref_List_1_T_0, Il2CppClassPointerStore<CollectionParser>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
