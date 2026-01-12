using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace NJsonSchema
{
	// Token: 0x02000008 RID: 8
	public class ConversionUtilities : Object
	{
		// Token: 0x0600000E RID: 14 RVA: 0x000024F4 File Offset: 0x000006F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1070714, RefRangeEnd = 1070715, XrefRangeStart = 1070660, XrefRangeEnd = 1070714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ConvertToUpperCamelCase(string input, bool firstCharacterMustBeAlpha)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref firstCharacterMustBeAlpha;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConversionUtilities.NativeMethodInfoPtr_ConvertToUpperCamelCase_Public_Static_String_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000255C File Offset: 0x0000075C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070715, XrefRangeEnd = 1070727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string Capitalize(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConversionUtilities.NativeMethodInfoPtr_Capitalize_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000025B0 File Offset: 0x000007B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1070727, XrefRangeEnd = 1070742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ConvertDashesToCamelCase(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ConversionUtilities.NativeMethodInfoPtr_ConvertDashesToCamelCase_Private_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002604 File Offset: 0x00000804
		// Note: this type is marked as 'beforefieldinit'.
		static ConversionUtilities()
		{
			Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("NJsonSchema.dll", "NJsonSchema", "ConversionUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr);
			ConversionUtilities.NativeFieldInfoPtr__whiteSpaceChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr, "_whiteSpaceChars");
			ConversionUtilities.NativeFieldInfoPtr__lineBreakTrimChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr, "_lineBreakTrimChars");
			ConversionUtilities.NativeMethodInfoPtr_ConvertToUpperCamelCase_Public_Static_String_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr, 100663303);
			ConversionUtilities.NativeMethodInfoPtr_Capitalize_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr, 100663304);
			ConversionUtilities.NativeMethodInfoPtr_ConvertDashesToCamelCase_Private_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ConversionUtilities>.NativeClassPtr, 100663305);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002344 File Offset: 0x00000544
		public ConversionUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002698 File Offset: 0x00000898
		// (set) Token: 0x06000014 RID: 20 RVA: 0x000026C3 File Offset: 0x000008C3
		public unsafe static Il2CppStructArray<char> _whiteSpaceChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConversionUtilities.NativeFieldInfoPtr__whiteSpaceChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConversionUtilities.NativeFieldInfoPtr__whiteSpaceChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000026D8 File Offset: 0x000008D8
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002703 File Offset: 0x00000903
		public unsafe static Il2CppStructArray<char> _lineBreakTrimChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ConversionUtilities.NativeFieldInfoPtr__lineBreakTrimChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ConversionUtilities.NativeFieldInfoPtr__lineBreakTrimChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr__whiteSpaceChars;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr__lineBreakTrimChars;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToUpperCamelCase_Public_Static_String_String_Boolean_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_Capitalize_Private_Static_String_String_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_ConvertDashesToCamelCase_Private_Static_String_String_0;
	}
}
