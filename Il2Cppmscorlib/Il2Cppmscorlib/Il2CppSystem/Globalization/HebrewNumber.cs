using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200066C RID: 1644
	public class HebrewNumber : Object
	{
		// Token: 0x06004DE2 RID: 19938 RVA: 0x001A6E60 File Offset: 0x001A5060
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1350012, RefRangeEnd = 1350015, XrefRangeStart = 1349968, XrefRangeEnd = 1350012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(int Number)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref Number;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HebrewNumber.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004DE3 RID: 19939 RVA: 0x001A6EB0 File Offset: 0x001A50B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1350024, RefRangeEnd = 1350027, XrefRangeStart = 1350015, XrefRangeEnd = 1350024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static HebrewNumberParsingState ParseByChar(char ch, ref HebrewNumberParsingContext context)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &context;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HebrewNumber.NativeMethodInfoPtr_ParseByChar_Internal_Static_HebrewNumberParsingState_Char_byref_HebrewNumberParsingContext_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004DE4 RID: 19940 RVA: 0x001A6F18 File Offset: 0x001A5118
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1350033, RefRangeEnd = 1350035, XrefRangeStart = 1350027, XrefRangeEnd = 1350033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDigit(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HebrewNumber.NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x001A6F6C File Offset: 0x001A516C
		// Note: this type is marked as 'beforefieldinit'.
		static HebrewNumber()
		{
			Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "HebrewNumber");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr);
			HebrewNumber.NativeFieldInfoPtr_s_hebrewValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, "s_hebrewValues");
			HebrewNumber.NativeFieldInfoPtr_s_maxHebrewNumberCh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, "s_maxHebrewNumberCh");
			HebrewNumber.NativeFieldInfoPtr_s_numberPasingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, "s_numberPasingState");
			HebrewNumber.NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, 100673767);
			HebrewNumber.NativeMethodInfoPtr_ParseByChar_Internal_Static_HebrewNumberParsingState_Char_byref_HebrewNumberParsingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, 100673768);
			HebrewNumber.NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, 100673769);
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x0000215C File Offset: 0x0000035C
		public HebrewNumber(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170012F5 RID: 4853
		// (get) Token: 0x06004DE7 RID: 19943 RVA: 0x001A7014 File Offset: 0x001A5214
		// (set) Token: 0x06004DE8 RID: 19944 RVA: 0x001A703F File Offset: 0x001A523F
		public unsafe static Il2CppStructArray<HebrewNumber.HebrewValue> s_hebrewValues
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HebrewNumber.NativeFieldInfoPtr_s_hebrewValues, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<HebrewNumber.HebrewValue>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HebrewNumber.NativeFieldInfoPtr_s_hebrewValues, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170012F6 RID: 4854
		// (get) Token: 0x06004DE9 RID: 19945 RVA: 0x001A7054 File Offset: 0x001A5254
		// (set) Token: 0x06004DEA RID: 19946 RVA: 0x001A7072 File Offset: 0x001A5272
		public unsafe static char s_maxHebrewNumberCh
		{
			get
			{
				char c;
				IL2CPP.il2cpp_field_static_get_value(HebrewNumber.NativeFieldInfoPtr_s_maxHebrewNumberCh, (void*)(&c));
				return c;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HebrewNumber.NativeFieldInfoPtr_s_maxHebrewNumberCh, (void*)(&value));
			}
		}

		// Token: 0x170012F7 RID: 4855
		// (get) Token: 0x06004DEB RID: 19947 RVA: 0x001A7084 File Offset: 0x001A5284
		// (set) Token: 0x06004DEC RID: 19948 RVA: 0x001A70AF File Offset: 0x001A52AF
		public unsafe static Il2CppStructArray<HebrewNumber.HS> s_numberPasingState
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HebrewNumber.NativeFieldInfoPtr_s_numberPasingState, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<HebrewNumber.HS>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HebrewNumber.NativeFieldInfoPtr_s_numberPasingState, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04004207 RID: 16903
		private static readonly IntPtr NativeFieldInfoPtr_s_hebrewValues;

		// Token: 0x04004208 RID: 16904
		private static readonly IntPtr NativeFieldInfoPtr_s_maxHebrewNumberCh;

		// Token: 0x04004209 RID: 16905
		private static readonly IntPtr NativeFieldInfoPtr_s_numberPasingState;

		// Token: 0x0400420A RID: 16906
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Internal_Static_String_Int32_0;

		// Token: 0x0400420B RID: 16907
		private static readonly IntPtr NativeMethodInfoPtr_ParseByChar_Internal_Static_HebrewNumberParsingState_Char_byref_HebrewNumberParsingContext_0;

		// Token: 0x0400420C RID: 16908
		private static readonly IntPtr NativeMethodInfoPtr_IsDigit_Internal_Static_Boolean_Char_0;

		// Token: 0x0200066D RID: 1645
		public enum HebrewToken : short
		{
			// Token: 0x0400420E RID: 16910
			Invalid = -1,
			// Token: 0x0400420F RID: 16911
			Digit400,
			// Token: 0x04004210 RID: 16912
			Digit200_300,
			// Token: 0x04004211 RID: 16913
			Digit100,
			// Token: 0x04004212 RID: 16914
			Digit10,
			// Token: 0x04004213 RID: 16915
			Digit1,
			// Token: 0x04004214 RID: 16916
			Digit6_7,
			// Token: 0x04004215 RID: 16917
			Digit7,
			// Token: 0x04004216 RID: 16918
			Digit9,
			// Token: 0x04004217 RID: 16919
			SingleQuote,
			// Token: 0x04004218 RID: 16920
			DoubleQuote
		}

		// Token: 0x0200066E RID: 1646
		[StructLayout(2)]
		public struct HebrewValue
		{
			// Token: 0x06004DED RID: 19949 RVA: 0x001A70C4 File Offset: 0x001A52C4
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 572308, RefRangeEnd = 572314, XrefRangeStart = 572308, XrefRangeEnd = 572314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HebrewValue(HebrewNumber.HebrewToken token, short value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref token;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HebrewNumber.HebrewValue.NativeMethodInfoPtr__ctor_Internal_Void_HebrewToken_Int16_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06004DEE RID: 19950 RVA: 0x001A711C File Offset: 0x001A531C
			// Note: this type is marked as 'beforefieldinit'.
			static HebrewValue()
			{
				Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<HebrewNumber>.NativeClassPtr, "HebrewValue");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr);
				HebrewNumber.HebrewValue.NativeFieldInfoPtr_token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr, "token");
				HebrewNumber.HebrewValue.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr, "value");
				HebrewNumber.HebrewValue.NativeMethodInfoPtr__ctor_Internal_Void_HebrewToken_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr, 100673771);
			}

			// Token: 0x06004DEF RID: 19951 RVA: 0x001A7183 File Offset: 0x001A5383
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<HebrewNumber.HebrewValue>.NativeClassPtr, ref this));
			}

			// Token: 0x04004219 RID: 16921
			private static readonly IntPtr NativeFieldInfoPtr_token;

			// Token: 0x0400421A RID: 16922
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0400421B RID: 16923
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_HebrewToken_Int16_0;

			// Token: 0x0400421C RID: 16924
			[FieldOffset(0)]
			public HebrewNumber.HebrewToken token;

			// Token: 0x0400421D RID: 16925
			[FieldOffset(2)]
			public short value;
		}

		// Token: 0x0200066F RID: 1647
		public enum HS : sbyte
		{
			// Token: 0x0400421F RID: 16927
			_err = -1,
			// Token: 0x04004220 RID: 16928
			Start,
			// Token: 0x04004221 RID: 16929
			S400,
			// Token: 0x04004222 RID: 16930
			S400_400,
			// Token: 0x04004223 RID: 16931
			S400_X00,
			// Token: 0x04004224 RID: 16932
			S400_X0,
			// Token: 0x04004225 RID: 16933
			X00_DQ,
			// Token: 0x04004226 RID: 16934
			S400_X00_X0,
			// Token: 0x04004227 RID: 16935
			X0_DQ,
			// Token: 0x04004228 RID: 16936
			X,
			// Token: 0x04004229 RID: 16937
			X0,
			// Token: 0x0400422A RID: 16938
			X00,
			// Token: 0x0400422B RID: 16939
			S400_DQ,
			// Token: 0x0400422C RID: 16940
			S400_400_DQ,
			// Token: 0x0400422D RID: 16941
			S400_400_100,
			// Token: 0x0400422E RID: 16942
			S9,
			// Token: 0x0400422F RID: 16943
			X00_S9,
			// Token: 0x04004230 RID: 16944
			S9_DQ,
			// Token: 0x04004231 RID: 16945
			EnumValue100 = 100
		}
	}
}
