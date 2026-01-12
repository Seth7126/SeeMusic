using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Globalization;

namespace Il2CppSystem
{
	// Token: 0x0200023B RID: 571
	[Serializable]
	[StructLayout(2)]
	public struct Decimal
	{
		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x06001C18 RID: 7192 RVA: 0x000A896C File Offset: 0x000A6B6C
		public unsafe uint High
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_High_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x06001C19 RID: 7193 RVA: 0x000A89B0 File Offset: 0x000A6BB0
		public unsafe uint Low
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_Low_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x06001C1A RID: 7194 RVA: 0x000A89F4 File Offset: 0x000A6BF4
		public unsafe uint Mid
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_Mid_Internal_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06001C1B RID: 7195 RVA: 0x000A8A38 File Offset: 0x000A6C38
		public unsafe bool IsNegative
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287538, RefRangeEnd = 1287539, XrefRangeStart = 1287538, XrefRangeEnd = 1287539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_IsNegative_Internal_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06001C1C RID: 7196 RVA: 0x000A8A7C File Offset: 0x000A6C7C
		public unsafe int Scale
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1081840, RefRangeEnd = 1081841, XrefRangeStart = 1081840, XrefRangeEnd = 1081841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_Scale_Internal_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06001C1D RID: 7197 RVA: 0x000A8AC0 File Offset: 0x000A6CC0
		public unsafe ulong Low64
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1288138, RefRangeEnd = 1288143, XrefRangeStart = 1288133, XrefRangeEnd = 1288138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C1E RID: 7198 RVA: 0x000A8B04 File Offset: 0x000A6D04
		[CallerCount(941)]
		[CachedScanResults(RefRangeStart = 21451, RefRangeEnd = 22392, XrefRangeStart = 21451, XrefRangeEnd = 22392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref Decimal.DecCalc AsMutable(ref Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_AsMutable_Private_Static_byref_DecCalc_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref Decimal.DecCalc>(intPtr3) : null;
			}
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x000A8B60 File Offset: 0x000A6D60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288149, RefRangeEnd = 1288150, XrefRangeStart = 1288143, XrefRangeEnd = 1288149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint DecDivMod1E9(ref Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x000A8BB4 File Offset: 0x000A6DB4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1288150, RefRangeEnd = 1288156, XrefRangeStart = 1288150, XrefRangeEnd = 1288150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x000A8BFC File Offset: 0x000A6DFC
		[CallerCount(0)]
		public unsafe Decimal(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C22 RID: 7202 RVA: 0x000A8C44 File Offset: 0x000A6E44
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288156, RefRangeEnd = 1288160, XrefRangeStart = 1288156, XrefRangeEnd = 1288156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C23 RID: 7203 RVA: 0x000A8C8C File Offset: 0x000A6E8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288160, RefRangeEnd = 1288161, XrefRangeStart = 1288160, XrefRangeEnd = 1288160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C24 RID: 7204 RVA: 0x000A8CD4 File Offset: 0x000A6ED4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288168, RefRangeEnd = 1288170, XrefRangeStart = 1288161, XrefRangeEnd = 1288168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C25 RID: 7205 RVA: 0x000A8D1C File Offset: 0x000A6F1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288177, RefRangeEnd = 1288179, XrefRangeStart = 1288170, XrefRangeEnd = 1288177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Double_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C26 RID: 7206 RVA: 0x000A8D64 File Offset: 0x000A6F64
		[CallerCount(0)]
		public unsafe static bool IsValid(int flags)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flags;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C27 RID: 7207 RVA: 0x000A8DB8 File Offset: 0x000A6FB8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288182, RefRangeEnd = 1288186, XrefRangeStart = 1288179, XrefRangeEnd = 1288182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(Il2CppStructArray<int> bits)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bits);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x000A8E04 File Offset: 0x000A7004
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 1288186, RefRangeEnd = 1288242, XrefRangeStart = 1288186, XrefRangeEnd = 1288186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal(int lo, int mid, int hi, bool isNegative, byte scale)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isNegative;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Byte_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x000A8E98 File Offset: 0x000A7098
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288242, XrefRangeEnd = 1288245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000A8EE4 File Offset: 0x000A70E4
		[CallerCount(0)]
		public unsafe Decimal([In] ref Decimal d, int flags)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flags;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr__ctor_Private_Void_byref_Decimal_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x000A8F40 File Offset: 0x000A7140
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288245, RefRangeEnd = 1288246, XrefRangeStart = 1288245, XrefRangeEnd = 1288245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Abs(ref Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Abs_Internal_Static_Decimal_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x000A8F94 File Offset: 0x000A7194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288246, XrefRangeEnd = 1288253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Add(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Add_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000A8FFC File Offset: 0x000A71FC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288257, RefRangeEnd = 1288259, XrefRangeStart = 1288253, XrefRangeEnd = 1288257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Compare(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Compare_Public_Static_Int32_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C2E RID: 7214 RVA: 0x000A9064 File Offset: 0x000A7264
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288266, RefRangeEnd = 1288268, XrefRangeStart = 1288259, XrefRangeEnd = 1288266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C2F RID: 7215 RVA: 0x000A90BC File Offset: 0x000A72BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288272, RefRangeEnd = 1288274, XrefRangeStart = 1288268, XrefRangeEnd = 1288272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareTo(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C30 RID: 7216 RVA: 0x000A9110 File Offset: 0x000A7310
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288281, RefRangeEnd = 1288282, XrefRangeStart = 1288274, XrefRangeEnd = 1288281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Divide(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Divide_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C31 RID: 7217 RVA: 0x000A9178 File Offset: 0x000A7378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288282, XrefRangeEnd = 1288289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C32 RID: 7218 RVA: 0x000A91D0 File Offset: 0x000A73D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288293, RefRangeEnd = 1288295, XrefRangeStart = 1288289, XrefRangeEnd = 1288293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Decimal_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C33 RID: 7219 RVA: 0x000A9224 File Offset: 0x000A7424
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288309, RefRangeEnd = 1288311, XrefRangeStart = 1288295, XrefRangeEnd = 1288309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C34 RID: 7220 RVA: 0x000A9268 File Offset: 0x000A7468
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288319, RefRangeEnd = 1288321, XrefRangeStart = 1288311, XrefRangeEnd = 1288319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001C35 RID: 7221 RVA: 0x000A92A4 File Offset: 0x000A74A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288329, RefRangeEnd = 1288330, XrefRangeStart = 1288321, XrefRangeEnd = 1288329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToString_Public_String_String_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001C36 RID: 7222 RVA: 0x000A92F8 File Offset: 0x000A74F8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1288338, RefRangeEnd = 1288344, XrefRangeStart = 1288330, XrefRangeEnd = 1288338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001C37 RID: 7223 RVA: 0x000A934C File Offset: 0x000A754C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1288352, RefRangeEnd = 1288359, XrefRangeStart = 1288344, XrefRangeEnd = 1288352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ToString(string format, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(format);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001C38 RID: 7224 RVA: 0x000A93B8 File Offset: 0x000A75B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288359, XrefRangeEnd = 1288364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = null, IFormatProvider provider = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(destination));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &charsWritten;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(format));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C39 RID: 7225 RVA: 0x000A9460 File Offset: 0x000A7660
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288373, RefRangeEnd = 1288375, XrefRangeStart = 1288364, XrefRangeEnd = 1288373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Parse(string s, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C3A RID: 7226 RVA: 0x000A94D0 File Offset: 0x000A76D0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288385, RefRangeEnd = 1288389, XrefRangeStart = 1288375, XrefRangeEnd = 1288385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Parse(string s, NumberStyles style, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_NumberStyles_IFormatProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C3B RID: 7227 RVA: 0x000A9554 File Offset: 0x000A7754
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288398, RefRangeEnd = 1288402, XrefRangeStart = 1288389, XrefRangeEnd = 1288398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out Decimal result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_NumberStyles_IFormatProvider_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C3C RID: 7228 RVA: 0x000A95EC File Offset: 0x000A77EC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1288405, RefRangeEnd = 1288410, XrefRangeStart = 1288402, XrefRangeEnd = 1288405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<int> GetBits(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_GetBits_Public_Static_Il2CppStructArray_1_Int32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr3) : null;
			}
		}

		// Token: 0x06001C3D RID: 7229 RVA: 0x000A9648 File Offset: 0x000A7848
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288414, RefRangeEnd = 1288415, XrefRangeStart = 1288410, XrefRangeEnd = 1288414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref Decimal Max(ref Decimal d1, ref Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Max_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref Decimal>(intPtr3) : null;
		}

		// Token: 0x06001C3E RID: 7230 RVA: 0x000A96B8 File Offset: 0x000A78B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288419, RefRangeEnd = 1288421, XrefRangeStart = 1288415, XrefRangeEnd = 1288419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ref Decimal Min(ref Decimal d1, ref Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Min_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ref Decimal>(intPtr3) : null;
		}

		// Token: 0x06001C3F RID: 7231 RVA: 0x000A9728 File Offset: 0x000A7928
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288428, RefRangeEnd = 1288429, XrefRangeStart = 1288421, XrefRangeEnd = 1288428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Multiply(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Multiply_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x000A9790 File Offset: 0x000A7990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288429, RefRangeEnd = 1288431, XrefRangeStart = 1288429, XrefRangeEnd = 1288429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Negate(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Negate_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x000A97E4 File Offset: 0x000A79E4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1288435, RefRangeEnd = 1288446, XrefRangeStart = 1288431, XrefRangeEnd = 1288435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Round(Decimal d, int decimals)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref decimals;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Round_Public_Static_Decimal_Decimal_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C42 RID: 7234 RVA: 0x000A984C File Offset: 0x000A7A4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288455, RefRangeEnd = 1288456, XrefRangeStart = 1288446, XrefRangeEnd = 1288455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Round(ref Decimal d, int decimals, MidpointRounding mode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref decimals;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Round_Private_Static_Decimal_byref_Decimal_Int32_MidpointRounding_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C43 RID: 7235 RVA: 0x000A98C8 File Offset: 0x000A7AC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288460, RefRangeEnd = 1288461, XrefRangeStart = 1288456, XrefRangeEnd = 1288460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C44 RID: 7236 RVA: 0x000A991C File Offset: 0x000A7B1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288465, RefRangeEnd = 1288466, XrefRangeStart = 1288461, XrefRangeEnd = 1288465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C45 RID: 7237 RVA: 0x000A9970 File Offset: 0x000A7B70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288470, RefRangeEnd = 1288471, XrefRangeStart = 1288466, XrefRangeEnd = 1288470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C46 RID: 7238 RVA: 0x000A99C4 File Offset: 0x000A7BC4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1288475, RefRangeEnd = 1288478, XrefRangeStart = 1288471, XrefRangeEnd = 1288475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000A9A18 File Offset: 0x000A7C18
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288484, RefRangeEnd = 1288488, XrefRangeStart = 1288478, XrefRangeEnd = 1288484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000A9A6C File Offset: 0x000A7C6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288495, RefRangeEnd = 1288496, XrefRangeStart = 1288488, XrefRangeEnd = 1288495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x000A9AC0 File Offset: 0x000A7CC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288500, RefRangeEnd = 1288501, XrefRangeStart = 1288496, XrefRangeEnd = 1288500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x000A9B14 File Offset: 0x000A7D14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1288507, RefRangeEnd = 1288510, XrefRangeStart = 1288501, XrefRangeEnd = 1288507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x000A9B68 File Offset: 0x000A7D68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288517, RefRangeEnd = 1288518, XrefRangeStart = 1288510, XrefRangeEnd = 1288517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x000A9BBC File Offset: 0x000A7DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288518, XrefRangeEnd = 1288525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x000A9C10 File Offset: 0x000A7E10
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1288529, RefRangeEnd = 1288536, XrefRangeStart = 1288525, XrefRangeEnd = 1288529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal Truncate(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Truncate_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x000A9C64 File Offset: 0x000A7E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288536, XrefRangeEnd = 1288543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Truncate(ref Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_Truncate_Private_Static_Void_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000A9CAC File Offset: 0x000A7EAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1288543, RefRangeEnd = 1288546, XrefRangeStart = 1288543, XrefRangeEnd = 1288543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x000A9D00 File Offset: 0x000A7F00
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288546, RefRangeEnd = 1288548, XrefRangeStart = 1288546, XrefRangeEnd = 1288546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000A9D54 File Offset: 0x000A7F54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1288548, RefRangeEnd = 1288551, XrefRangeStart = 1288548, XrefRangeEnd = 1288548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x000A9DA8 File Offset: 0x000A7FA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288551, RefRangeEnd = 1288555, XrefRangeStart = 1288551, XrefRangeEnd = 1288551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000A9DFC File Offset: 0x000A7FFC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1288551, RefRangeEnd = 1288555, XrefRangeStart = 1288551, XrefRangeEnd = 1288555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000A9E50 File Offset: 0x000A8050
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1288555, RefRangeEnd = 1288576, XrefRangeStart = 1288555, XrefRangeEnd = 1288555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000A9EA4 File Offset: 0x000A80A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288576, RefRangeEnd = 1288578, XrefRangeStart = 1288576, XrefRangeEnd = 1288576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000A9EF8 File Offset: 0x000A80F8
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1288578, RefRangeEnd = 1288588, XrefRangeStart = 1288578, XrefRangeEnd = 1288578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C57 RID: 7255 RVA: 0x000A9F4C File Offset: 0x000A814C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1288588, RefRangeEnd = 1288598, XrefRangeStart = 1288588, XrefRangeEnd = 1288588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Decimal(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C58 RID: 7256 RVA: 0x000A9FA0 File Offset: 0x000A81A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1288599, RefRangeEnd = 1288602, XrefRangeStart = 1288598, XrefRangeEnd = 1288599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Decimal(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000A9FF4 File Offset: 0x000A81F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288603, RefRangeEnd = 1288605, XrefRangeStart = 1288602, XrefRangeEnd = 1288603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator Decimal(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5A RID: 7258 RVA: 0x000AA048 File Offset: 0x000A8248
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288609, RefRangeEnd = 1288610, XrefRangeStart = 1288605, XrefRangeEnd = 1288609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator int(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x000AA09C File Offset: 0x000A829C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1288634, RefRangeEnd = 1288640, XrefRangeStart = 1288610, XrefRangeEnd = 1288634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator long(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x000AA0F0 File Offset: 0x000A82F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288663, RefRangeEnd = 1288665, XrefRangeStart = 1288640, XrefRangeEnd = 1288663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator ulong(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x000AA144 File Offset: 0x000A8344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1288675, RefRangeEnd = 1288676, XrefRangeStart = 1288665, XrefRangeEnd = 1288675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator float(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Single_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5E RID: 7262 RVA: 0x000AA198 File Offset: 0x000A8398
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1288683, RefRangeEnd = 1288693, XrefRangeStart = 1288676, XrefRangeEnd = 1288683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static explicit operator double(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C5F RID: 7263 RVA: 0x000AA1EC File Offset: 0x000A83EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288429, RefRangeEnd = 1288431, XrefRangeStart = 1288429, XrefRangeEnd = 1288431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator -(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x000AA240 File Offset: 0x000A8440
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1288704, RefRangeEnd = 1288706, XrefRangeStart = 1288693, XrefRangeEnd = 1288704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator ++(Decimal d)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Increment_Public_Static_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x000AA294 File Offset: 0x000A8494
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 1288713, RefRangeEnd = 1288739, XrefRangeStart = 1288706, XrefRangeEnd = 1288713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator +(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Addition_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x000AA2FC File Offset: 0x000A84FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1288746, RefRangeEnd = 1288751, XrefRangeStart = 1288739, XrefRangeEnd = 1288746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator -(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Subtraction_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x000AA364 File Offset: 0x000A8564
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1288758, RefRangeEnd = 1288770, XrefRangeStart = 1288751, XrefRangeEnd = 1288758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator *(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Multiply_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x000AA3CC File Offset: 0x000A85CC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1288777, RefRangeEnd = 1288785, XrefRangeStart = 1288770, XrefRangeEnd = 1288777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal operator /(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Division_Public_Static_Decimal_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x000AA434 File Offset: 0x000A8634
		[CallerCount(59)]
		[CachedScanResults(RefRangeStart = 1288789, RefRangeEnd = 1288848, XrefRangeStart = 1288785, XrefRangeEnd = 1288789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x000AA49C File Offset: 0x000A869C
		[CallerCount(39)]
		[CachedScanResults(RefRangeStart = 1288852, RefRangeEnd = 1288891, XrefRangeStart = 1288848, XrefRangeEnd = 1288852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x000AA504 File Offset: 0x000A8704
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1288895, RefRangeEnd = 1288907, XrefRangeStart = 1288891, XrefRangeEnd = 1288895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x000AA56C File Offset: 0x000A876C
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1288911, RefRangeEnd = 1288925, XrefRangeStart = 1288907, XrefRangeEnd = 1288911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator <=(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x000AA5D4 File Offset: 0x000A87D4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1288929, RefRangeEnd = 1288948, XrefRangeStart = 1288925, XrefRangeEnd = 1288929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x000AA63C File Offset: 0x000A883C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288948, XrefRangeEnd = 1288952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator >=(Decimal d1, Decimal d2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref d1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref d2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x000AA6A4 File Offset: 0x000A88A4
		[CallerCount(0)]
		public unsafe TypeCode GetTypeCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x000AA6E8 File Offset: 0x000A88E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288952, XrefRangeEnd = 1288956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool System_IConvertible_ToBoolean(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000AA740 File Offset: 0x000A8940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288956, XrefRangeEnd = 1288966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe char System_IConvertible_ToChar(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C6E RID: 7278 RVA: 0x000AA798 File Offset: 0x000A8998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288966, XrefRangeEnd = 1288970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe sbyte System_IConvertible_ToSByte(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C6F RID: 7279 RVA: 0x000AA7F0 File Offset: 0x000A89F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288970, XrefRangeEnd = 1288974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte System_IConvertible_ToByte(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C70 RID: 7280 RVA: 0x000AA848 File Offset: 0x000A8A48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288974, XrefRangeEnd = 1288978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe short System_IConvertible_ToInt16(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C71 RID: 7281 RVA: 0x000AA8A0 File Offset: 0x000A8AA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288978, XrefRangeEnd = 1288982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ushort System_IConvertible_ToUInt16(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C72 RID: 7282 RVA: 0x000AA8F8 File Offset: 0x000A8AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288982, XrefRangeEnd = 1288986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int System_IConvertible_ToInt32(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C73 RID: 7283 RVA: 0x000AA950 File Offset: 0x000A8B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288986, XrefRangeEnd = 1288990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe uint System_IConvertible_ToUInt32(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000AA9A8 File Offset: 0x000A8BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288990, XrefRangeEnd = 1288994, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long System_IConvertible_ToInt64(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C75 RID: 7285 RVA: 0x000AAA00 File Offset: 0x000A8C00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288994, XrefRangeEnd = 1288998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ulong System_IConvertible_ToUInt64(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C76 RID: 7286 RVA: 0x000AAA58 File Offset: 0x000A8C58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1288998, XrefRangeEnd = 1289002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float System_IConvertible_ToSingle(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C77 RID: 7287 RVA: 0x000AAAB0 File Offset: 0x000A8CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289002, XrefRangeEnd = 1289006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double System_IConvertible_ToDouble(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C78 RID: 7288 RVA: 0x000AAB08 File Offset: 0x000A8D08
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 722961, RefRangeEnd = 722967, XrefRangeStart = 722961, XrefRangeEnd = 722967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Decimal System_IConvertible_ToDecimal(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C79 RID: 7289 RVA: 0x000AAB60 File Offset: 0x000A8D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289006, XrefRangeEnd = 1289016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTime System_IConvertible_ToDateTime(IFormatProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001C7A RID: 7290 RVA: 0x000AABB8 File Offset: 0x000A8DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1289016, XrefRangeEnd = 1289023, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object System_IConvertible_ToType(Type type, IFormatProvider provider)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(provider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06001C7B RID: 7291 RVA: 0x000AAC30 File Offset: 0x000A8E30
		// Note: this type is marked as 'beforefieldinit'.
		static Decimal()
		{
			Il2CppClassPointerStore<Decimal>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "Decimal");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal>.NativeClassPtr);
			Decimal.NativeFieldInfoPtr_SignMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "SignMask");
			Decimal.NativeFieldInfoPtr_ScaleMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "ScaleMask");
			Decimal.NativeFieldInfoPtr_ScaleShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "ScaleShift");
			Decimal.NativeFieldInfoPtr_Zero = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "Zero");
			Decimal.NativeFieldInfoPtr_One = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "One");
			Decimal.NativeFieldInfoPtr_MinusOne = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "MinusOne");
			Decimal.NativeFieldInfoPtr_MaxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "MaxValue");
			Decimal.NativeFieldInfoPtr_MinValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "MinValue");
			Decimal.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "flags");
			Decimal.NativeFieldInfoPtr_hi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "hi");
			Decimal.NativeFieldInfoPtr_lo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "lo");
			Decimal.NativeFieldInfoPtr_mid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "mid");
			Decimal.NativeFieldInfoPtr_ulomidLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "ulomidLE");
			Decimal.NativeMethodInfoPtr_get_High_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667622);
			Decimal.NativeMethodInfoPtr_get_Low_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667623);
			Decimal.NativeMethodInfoPtr_get_Mid_Internal_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667624);
			Decimal.NativeMethodInfoPtr_get_IsNegative_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667625);
			Decimal.NativeMethodInfoPtr_get_Scale_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667626);
			Decimal.NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667627);
			Decimal.NativeMethodInfoPtr_AsMutable_Private_Static_byref_DecCalc_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667628);
			Decimal.NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667629);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667630);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667631);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667632);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667633);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667634);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667635);
			Decimal.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667636);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667637);
			Decimal.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667638);
			Decimal.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667639);
			Decimal.NativeMethodInfoPtr__ctor_Private_Void_byref_Decimal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667640);
			Decimal.NativeMethodInfoPtr_Abs_Internal_Static_Decimal_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667641);
			Decimal.NativeMethodInfoPtr_Add_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667642);
			Decimal.NativeMethodInfoPtr_Compare_Public_Static_Int32_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667643);
			Decimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667644);
			Decimal.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667645);
			Decimal.NativeMethodInfoPtr_Divide_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667646);
			Decimal.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667647);
			Decimal.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667648);
			Decimal.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667649);
			Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667650);
			Decimal.NativeMethodInfoPtr_ToString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667651);
			Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667652);
			Decimal.NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667653);
			Decimal.NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667654);
			Decimal.NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667655);
			Decimal.NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_NumberStyles_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667656);
			Decimal.NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_NumberStyles_IFormatProvider_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667657);
			Decimal.NativeMethodInfoPtr_GetBits_Public_Static_Il2CppStructArray_1_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667658);
			Decimal.NativeMethodInfoPtr_Max_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667659);
			Decimal.NativeMethodInfoPtr_Min_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667660);
			Decimal.NativeMethodInfoPtr_Multiply_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667661);
			Decimal.NativeMethodInfoPtr_Negate_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667662);
			Decimal.NativeMethodInfoPtr_Round_Public_Static_Decimal_Decimal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667663);
			Decimal.NativeMethodInfoPtr_Round_Private_Static_Decimal_byref_Decimal_Int32_MidpointRounding_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667664);
			Decimal.NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667665);
			Decimal.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667666);
			Decimal.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667667);
			Decimal.NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667668);
			Decimal.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667669);
			Decimal.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667670);
			Decimal.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667671);
			Decimal.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667672);
			Decimal.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667673);
			Decimal.NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667674);
			Decimal.NativeMethodInfoPtr_Truncate_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667675);
			Decimal.NativeMethodInfoPtr_Truncate_Private_Static_Void_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667676);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667677);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667678);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667679);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667680);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667681);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667682);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667683);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667684);
			Decimal.NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667685);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667686);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667687);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667688);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667689);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667690);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Single_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667691);
			Decimal.NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667692);
			Decimal.NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667693);
			Decimal.NativeMethodInfoPtr_op_Increment_Public_Static_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667694);
			Decimal.NativeMethodInfoPtr_op_Addition_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667695);
			Decimal.NativeMethodInfoPtr_op_Subtraction_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667696);
			Decimal.NativeMethodInfoPtr_op_Multiply_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667697);
			Decimal.NativeMethodInfoPtr_op_Division_Public_Static_Decimal_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667698);
			Decimal.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667699);
			Decimal.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667700);
			Decimal.NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667701);
			Decimal.NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667702);
			Decimal.NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667703);
			Decimal.NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667704);
			Decimal.NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667705);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667706);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667707);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667708);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667709);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667710);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667711);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667712);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667713);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667714);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667715);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667716);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667717);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667718);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667719);
			Decimal.NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal>.NativeClassPtr, 100667720);
		}

		// Token: 0x06001C7C RID: 7292 RVA: 0x000AB520 File Offset: 0x000A9720
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal>.NativeClassPtr, ref this));
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000AB534 File Offset: 0x000A9734
		// (set) Token: 0x06001C7E RID: 7294 RVA: 0x000AB552 File Offset: 0x000A9752
		public unsafe static int SignMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_SignMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_SignMask, (void*)(&value));
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001C7F RID: 7295 RVA: 0x000AB564 File Offset: 0x000A9764
		// (set) Token: 0x06001C80 RID: 7296 RVA: 0x000AB582 File Offset: 0x000A9782
		public unsafe static int ScaleMask
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_ScaleMask, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_ScaleMask, (void*)(&value));
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001C81 RID: 7297 RVA: 0x000AB594 File Offset: 0x000A9794
		// (set) Token: 0x06001C82 RID: 7298 RVA: 0x000AB5B2 File Offset: 0x000A97B2
		public unsafe static int ScaleShift
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_ScaleShift, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_ScaleShift, (void*)(&value));
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001C83 RID: 7299 RVA: 0x000AB5C4 File Offset: 0x000A97C4
		// (set) Token: 0x06001C84 RID: 7300 RVA: 0x000AB5E2 File Offset: 0x000A97E2
		public unsafe static Decimal Zero
		{
			get
			{
				Decimal @decimal;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_Zero, (void*)(&@decimal));
				return @decimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_Zero, (void*)(&value));
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001C85 RID: 7301 RVA: 0x000AB5F4 File Offset: 0x000A97F4
		// (set) Token: 0x06001C86 RID: 7302 RVA: 0x000AB612 File Offset: 0x000A9812
		public unsafe static Decimal One
		{
			get
			{
				Decimal @decimal;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_One, (void*)(&@decimal));
				return @decimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_One, (void*)(&value));
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001C87 RID: 7303 RVA: 0x000AB624 File Offset: 0x000A9824
		// (set) Token: 0x06001C88 RID: 7304 RVA: 0x000AB642 File Offset: 0x000A9842
		public unsafe static Decimal MinusOne
		{
			get
			{
				Decimal @decimal;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_MinusOne, (void*)(&@decimal));
				return @decimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_MinusOne, (void*)(&value));
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x06001C89 RID: 7305 RVA: 0x000AB654 File Offset: 0x000A9854
		// (set) Token: 0x06001C8A RID: 7306 RVA: 0x000AB672 File Offset: 0x000A9872
		public unsafe static Decimal MaxValue
		{
			get
			{
				Decimal @decimal;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_MaxValue, (void*)(&@decimal));
				return @decimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_MaxValue, (void*)(&value));
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x000AB684 File Offset: 0x000A9884
		// (set) Token: 0x06001C8C RID: 7308 RVA: 0x000AB6A2 File Offset: 0x000A98A2
		public unsafe static Decimal MinValue
		{
			get
			{
				Decimal @decimal;
				IL2CPP.il2cpp_field_static_get_value(Decimal.NativeFieldInfoPtr_MinValue, (void*)(&@decimal));
				return @decimal;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Decimal.NativeFieldInfoPtr_MinValue, (void*)(&value));
			}
		}

		// Token: 0x04001B8C RID: 7052
		private static readonly IntPtr NativeFieldInfoPtr_SignMask;

		// Token: 0x04001B8D RID: 7053
		private static readonly IntPtr NativeFieldInfoPtr_ScaleMask;

		// Token: 0x04001B8E RID: 7054
		private static readonly IntPtr NativeFieldInfoPtr_ScaleShift;

		// Token: 0x04001B8F RID: 7055
		private static readonly IntPtr NativeFieldInfoPtr_Zero;

		// Token: 0x04001B90 RID: 7056
		private static readonly IntPtr NativeFieldInfoPtr_One;

		// Token: 0x04001B91 RID: 7057
		private static readonly IntPtr NativeFieldInfoPtr_MinusOne;

		// Token: 0x04001B92 RID: 7058
		private static readonly IntPtr NativeFieldInfoPtr_MaxValue;

		// Token: 0x04001B93 RID: 7059
		private static readonly IntPtr NativeFieldInfoPtr_MinValue;

		// Token: 0x04001B94 RID: 7060
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04001B95 RID: 7061
		private static readonly IntPtr NativeFieldInfoPtr_hi;

		// Token: 0x04001B96 RID: 7062
		private static readonly IntPtr NativeFieldInfoPtr_lo;

		// Token: 0x04001B97 RID: 7063
		private static readonly IntPtr NativeFieldInfoPtr_mid;

		// Token: 0x04001B98 RID: 7064
		private static readonly IntPtr NativeFieldInfoPtr_ulomidLE;

		// Token: 0x04001B99 RID: 7065
		private static readonly IntPtr NativeMethodInfoPtr_get_High_Internal_get_UInt32_0;

		// Token: 0x04001B9A RID: 7066
		private static readonly IntPtr NativeMethodInfoPtr_get_Low_Internal_get_UInt32_0;

		// Token: 0x04001B9B RID: 7067
		private static readonly IntPtr NativeMethodInfoPtr_get_Mid_Internal_get_UInt32_0;

		// Token: 0x04001B9C RID: 7068
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNegative_Internal_get_Boolean_0;

		// Token: 0x04001B9D RID: 7069
		private static readonly IntPtr NativeMethodInfoPtr_get_Scale_Internal_get_Int32_0;

		// Token: 0x04001B9E RID: 7070
		private static readonly IntPtr NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0;

		// Token: 0x04001B9F RID: 7071
		private static readonly IntPtr NativeMethodInfoPtr_AsMutable_Private_Static_byref_DecCalc_byref_Decimal_0;

		// Token: 0x04001BA0 RID: 7072
		private static readonly IntPtr NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_Decimal_0;

		// Token: 0x04001BA1 RID: 7073
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04001BA2 RID: 7074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_0;

		// Token: 0x04001BA3 RID: 7075
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int64_0;

		// Token: 0x04001BA4 RID: 7076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt64_0;

		// Token: 0x04001BA5 RID: 7077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_0;

		// Token: 0x04001BA6 RID: 7078
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Double_0;

		// Token: 0x04001BA7 RID: 7079
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Private_Static_Boolean_Int32_0;

		// Token: 0x04001BA8 RID: 7080
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_0;

		// Token: 0x04001BA9 RID: 7081
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_Boolean_Byte_0;

		// Token: 0x04001BAA RID: 7082
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x04001BAB RID: 7083
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_byref_Decimal_Int32_0;

		// Token: 0x04001BAC RID: 7084
		private static readonly IntPtr NativeMethodInfoPtr_Abs_Internal_Static_Decimal_byref_Decimal_0;

		// Token: 0x04001BAD RID: 7085
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BAE RID: 7086
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Int32_Decimal_Decimal_0;

		// Token: 0x04001BAF RID: 7087
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Object_0;

		// Token: 0x04001BB0 RID: 7088
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Decimal_0;

		// Token: 0x04001BB1 RID: 7089
		private static readonly IntPtr NativeMethodInfoPtr_Divide_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BB2 RID: 7090
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001BB3 RID: 7091
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Decimal_0;

		// Token: 0x04001BB4 RID: 7092
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001BB5 RID: 7093
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04001BB6 RID: 7094
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_String_String_0;

		// Token: 0x04001BB7 RID: 7095
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_IFormatProvider_0;

		// Token: 0x04001BB8 RID: 7096
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_Final_New_String_String_IFormatProvider_0;

		// Token: 0x04001BB9 RID: 7097
		private static readonly IntPtr NativeMethodInfoPtr_TryFormat_Public_Virtual_Final_New_Boolean_Span_1_Char_byref_Int32_ReadOnlySpan_1_Char_IFormatProvider_0;

		// Token: 0x04001BBA RID: 7098
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_IFormatProvider_0;

		// Token: 0x04001BBB RID: 7099
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Public_Static_Decimal_String_NumberStyles_IFormatProvider_0;

		// Token: 0x04001BBC RID: 7100
		private static readonly IntPtr NativeMethodInfoPtr_TryParse_Public_Static_Boolean_String_NumberStyles_IFormatProvider_byref_Decimal_0;

		// Token: 0x04001BBD RID: 7101
		private static readonly IntPtr NativeMethodInfoPtr_GetBits_Public_Static_Il2CppStructArray_1_Int32_Decimal_0;

		// Token: 0x04001BBE RID: 7102
		private static readonly IntPtr NativeMethodInfoPtr_Max_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0;

		// Token: 0x04001BBF RID: 7103
		private static readonly IntPtr NativeMethodInfoPtr_Min_Internal_Static_byref_Decimal_byref_Decimal_byref_Decimal_0;

		// Token: 0x04001BC0 RID: 7104
		private static readonly IntPtr NativeMethodInfoPtr_Multiply_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BC1 RID: 7105
		private static readonly IntPtr NativeMethodInfoPtr_Negate_Public_Static_Decimal_Decimal_0;

		// Token: 0x04001BC2 RID: 7106
		private static readonly IntPtr NativeMethodInfoPtr_Round_Public_Static_Decimal_Decimal_Int32_0;

		// Token: 0x04001BC3 RID: 7107
		private static readonly IntPtr NativeMethodInfoPtr_Round_Private_Static_Decimal_byref_Decimal_Int32_MidpointRounding_0;

		// Token: 0x04001BC4 RID: 7108
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_Decimal_0;

		// Token: 0x04001BC5 RID: 7109
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_Decimal_0;

		// Token: 0x04001BC6 RID: 7110
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_Decimal_0;

		// Token: 0x04001BC7 RID: 7111
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_Decimal_0;

		// Token: 0x04001BC8 RID: 7112
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_Decimal_0;

		// Token: 0x04001BC9 RID: 7113
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_Decimal_0;

		// Token: 0x04001BCA RID: 7114
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_Decimal_0;

		// Token: 0x04001BCB RID: 7115
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_Decimal_0;

		// Token: 0x04001BCC RID: 7116
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_Decimal_0;

		// Token: 0x04001BCD RID: 7117
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_Decimal_0;

		// Token: 0x04001BCE RID: 7118
		private static readonly IntPtr NativeMethodInfoPtr_Truncate_Public_Static_Decimal_Decimal_0;

		// Token: 0x04001BCF RID: 7119
		private static readonly IntPtr NativeMethodInfoPtr_Truncate_Private_Static_Void_byref_Decimal_0;

		// Token: 0x04001BD0 RID: 7120
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Byte_0;

		// Token: 0x04001BD1 RID: 7121
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_SByte_0;

		// Token: 0x04001BD2 RID: 7122
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int16_0;

		// Token: 0x04001BD3 RID: 7123
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt16_0;

		// Token: 0x04001BD4 RID: 7124
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Char_0;

		// Token: 0x04001BD5 RID: 7125
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int32_0;

		// Token: 0x04001BD6 RID: 7126
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt32_0;

		// Token: 0x04001BD7 RID: 7127
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_Int64_0;

		// Token: 0x04001BD8 RID: 7128
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Decimal_UInt64_0;

		// Token: 0x04001BD9 RID: 7129
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Single_0;

		// Token: 0x04001BDA RID: 7130
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Decimal_Double_0;

		// Token: 0x04001BDB RID: 7131
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Int32_Decimal_0;

		// Token: 0x04001BDC RID: 7132
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Int64_Decimal_0;

		// Token: 0x04001BDD RID: 7133
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_UInt64_Decimal_0;

		// Token: 0x04001BDE RID: 7134
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Single_Decimal_0;

		// Token: 0x04001BDF RID: 7135
		private static readonly IntPtr NativeMethodInfoPtr_op_Explicit_Public_Static_Double_Decimal_0;

		// Token: 0x04001BE0 RID: 7136
		private static readonly IntPtr NativeMethodInfoPtr_op_UnaryNegation_Public_Static_Decimal_Decimal_0;

		// Token: 0x04001BE1 RID: 7137
		private static readonly IntPtr NativeMethodInfoPtr_op_Increment_Public_Static_Decimal_Decimal_0;

		// Token: 0x04001BE2 RID: 7138
		private static readonly IntPtr NativeMethodInfoPtr_op_Addition_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BE3 RID: 7139
		private static readonly IntPtr NativeMethodInfoPtr_op_Subtraction_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BE4 RID: 7140
		private static readonly IntPtr NativeMethodInfoPtr_op_Multiply_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BE5 RID: 7141
		private static readonly IntPtr NativeMethodInfoPtr_op_Division_Public_Static_Decimal_Decimal_Decimal_0;

		// Token: 0x04001BE6 RID: 7142
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BE7 RID: 7143
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BE8 RID: 7144
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThan_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BE9 RID: 7145
		private static readonly IntPtr NativeMethodInfoPtr_op_LessThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BEA RID: 7146
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThan_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BEB RID: 7147
		private static readonly IntPtr NativeMethodInfoPtr_op_GreaterThanOrEqual_Public_Static_Boolean_Decimal_Decimal_0;

		// Token: 0x04001BEC RID: 7148
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeCode_Public_Virtual_Final_New_TypeCode_0;

		// Token: 0x04001BED RID: 7149
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToBoolean_Private_Virtual_Final_New_Boolean_IFormatProvider_0;

		// Token: 0x04001BEE RID: 7150
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToChar_Private_Virtual_Final_New_Char_IFormatProvider_0;

		// Token: 0x04001BEF RID: 7151
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSByte_Private_Virtual_Final_New_SByte_IFormatProvider_0;

		// Token: 0x04001BF0 RID: 7152
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToByte_Private_Virtual_Final_New_Byte_IFormatProvider_0;

		// Token: 0x04001BF1 RID: 7153
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt16_Private_Virtual_Final_New_Int16_IFormatProvider_0;

		// Token: 0x04001BF2 RID: 7154
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt16_Private_Virtual_Final_New_UInt16_IFormatProvider_0;

		// Token: 0x04001BF3 RID: 7155
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt32_Private_Virtual_Final_New_Int32_IFormatProvider_0;

		// Token: 0x04001BF4 RID: 7156
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt32_Private_Virtual_Final_New_UInt32_IFormatProvider_0;

		// Token: 0x04001BF5 RID: 7157
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToInt64_Private_Virtual_Final_New_Int64_IFormatProvider_0;

		// Token: 0x04001BF6 RID: 7158
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToUInt64_Private_Virtual_Final_New_UInt64_IFormatProvider_0;

		// Token: 0x04001BF7 RID: 7159
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToSingle_Private_Virtual_Final_New_Single_IFormatProvider_0;

		// Token: 0x04001BF8 RID: 7160
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDouble_Private_Virtual_Final_New_Double_IFormatProvider_0;

		// Token: 0x04001BF9 RID: 7161
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDecimal_Private_Virtual_Final_New_Decimal_IFormatProvider_0;

		// Token: 0x04001BFA RID: 7162
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToDateTime_Private_Virtual_Final_New_DateTime_IFormatProvider_0;

		// Token: 0x04001BFB RID: 7163
		private static readonly IntPtr NativeMethodInfoPtr_System_IConvertible_ToType_Private_Virtual_Final_New_Object_Type_IFormatProvider_0;

		// Token: 0x04001BFC RID: 7164
		[FieldOffset(0)]
		public readonly int flags;

		// Token: 0x04001BFD RID: 7165
		[FieldOffset(4)]
		public readonly int hi;

		// Token: 0x04001BFE RID: 7166
		[FieldOffset(8)]
		public readonly int lo;

		// Token: 0x04001BFF RID: 7167
		[FieldOffset(12)]
		public readonly int mid;

		// Token: 0x04001C00 RID: 7168
		[NonSerialized]
		[FieldOffset(8)]
		public readonly ulong ulomidLE;

		// Token: 0x0200023C RID: 572
		[StructLayout(2)]
		public struct DecCalc
		{
			// Token: 0x17000534 RID: 1332
			// (get) Token: 0x06001C8D RID: 7309 RVA: 0x000AB6B4 File Offset: 0x000A98B4
			// (set) Token: 0x06001C8E RID: 7310 RVA: 0x000AB6F8 File Offset: 0x000A98F8
			public unsafe uint High
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_get_High_Private_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(18)]
				[CachedScanResults(RefRangeStart = 760509, RefRangeEnd = 760527, XrefRangeStart = 760509, XrefRangeEnd = 760527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_set_High_Private_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000535 RID: 1333
			// (get) Token: 0x06001C8F RID: 7311 RVA: 0x000AB740 File Offset: 0x000A9940
			// (set) Token: 0x06001C90 RID: 7312 RVA: 0x000AB784 File Offset: 0x000A9984
			public unsafe uint Low
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_get_Low_Private_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(12)]
				[CachedScanResults(RefRangeStart = 172954, RefRangeEnd = 172966, XrefRangeStart = 172954, XrefRangeEnd = 172966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_set_Low_Private_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000536 RID: 1334
			// (get) Token: 0x06001C91 RID: 7313 RVA: 0x000AB7CC File Offset: 0x000A99CC
			// (set) Token: 0x06001C92 RID: 7314 RVA: 0x000AB810 File Offset: 0x000A9A10
			public unsafe uint Mid
			{
				[CallerCount(0)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_get_Mid_Private_get_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 172974, RefRangeEnd = 172985, XrefRangeStart = 172974, XrefRangeEnd = 172985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_set_Mid_Private_set_Void_UInt32_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x17000537 RID: 1335
			// (get) Token: 0x06001C93 RID: 7315 RVA: 0x000AB858 File Offset: 0x000A9A58
			public unsafe bool IsNegative
			{
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 1287538, RefRangeEnd = 1287539, XrefRangeStart = 1287538, XrefRangeEnd = 1287538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_get_IsNegative_Private_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000538 RID: 1336
			// (get) Token: 0x06001C94 RID: 7316 RVA: 0x000AB89C File Offset: 0x000A9A9C
			// (set) Token: 0x06001C95 RID: 7317 RVA: 0x000AB8E0 File Offset: 0x000A9AE0
			public unsafe ulong Low64
			{
				[CallerCount(6)]
				[CachedScanResults(RefRangeStart = 1287543, RefRangeEnd = 1287549, XrefRangeStart = 1287539, XrefRangeEnd = 1287543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(9)]
				[CachedScanResults(RefRangeStart = 1287553, RefRangeEnd = 1287562, XrefRangeStart = 1287549, XrefRangeEnd = 1287553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_set_Low64_Private_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06001C96 RID: 7318 RVA: 0x000AB928 File Offset: 0x000A9B28
			[CallerCount(0)]
			public unsafe static uint GetExponent(float f)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref f;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Single_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001C97 RID: 7319 RVA: 0x000AB97C File Offset: 0x000A9B7C
			[CallerCount(0)]
			public unsafe static uint GetExponent(double d)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref d;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Double_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001C98 RID: 7320 RVA: 0x000AB9D0 File Offset: 0x000A9BD0
			[CallerCount(0)]
			public unsafe static ulong UInt32x32To64(uint a, uint b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_UInt32x32To64_Private_Static_UInt64_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001C99 RID: 7321 RVA: 0x000ABA38 File Offset: 0x000A9C38
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1287570, RefRangeEnd = 1287572, XrefRangeStart = 1287562, XrefRangeEnd = 1287570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void UInt64x64To128(ulong a, ulong b, ref Decimal.DecCalc result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_UInt64x64To128_Private_Static_Void_UInt64_UInt64_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C9A RID: 7322 RVA: 0x000ABAA4 File Offset: 0x000A9CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287572, XrefRangeEnd = 1287578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static uint Div96By32(ref Decimal.DecCalc.Buf12 bufNum, uint den)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref den;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Div96By32_Private_Static_UInt32_byref_Buf12_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001C9B RID: 7323 RVA: 0x000ABB0C File Offset: 0x000A9D0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287578, XrefRangeEnd = 1287579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool Div96ByConst(ref ulong high64, ref uint low, uint pow)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &high64;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &low;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pow;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Div96ByConst_Private_Static_Boolean_byref_UInt64_byref_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001C9C RID: 7324 RVA: 0x000ABB88 File Offset: 0x000A9D88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287579, XrefRangeEnd = 1287588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void Unscale(ref uint low, ref ulong high64, ref int scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &low;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &high64;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Unscale_Private_Static_Void_byref_UInt32_byref_UInt64_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001C9D RID: 7325 RVA: 0x000ABBF8 File Offset: 0x000A9DF8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1287600, RefRangeEnd = 1287603, XrefRangeStart = 1287588, XrefRangeEnd = 1287600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static uint Div96By64(ref Decimal.DecCalc.Buf12 bufNum, ulong den)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref den;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Div96By64_Private_Static_UInt32_byref_Buf12_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001C9E RID: 7326 RVA: 0x000ABC60 File Offset: 0x000A9E60
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1287615, RefRangeEnd = 1287617, XrefRangeStart = 1287603, XrefRangeEnd = 1287615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static uint Div128By96(ref Decimal.DecCalc.Buf16 bufNum, ref Decimal.DecCalc.Buf12 bufDen)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bufDen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Div128By96_Private_Static_UInt32_byref_Buf16_byref_Buf12_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001C9F RID: 7327 RVA: 0x000ABCC8 File Offset: 0x000A9EC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287617, XrefRangeEnd = 1287620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static uint IncreaseScale(ref Decimal.DecCalc.Buf12 bufNum, uint power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_IncreaseScale_Private_Static_UInt32_byref_Buf12_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA0 RID: 7328 RVA: 0x000ABD30 File Offset: 0x000A9F30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287620, XrefRangeEnd = 1287624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void IncreaseScale64(ref Decimal.DecCalc.Buf12 bufNum, uint power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_IncreaseScale64_Private_Static_Void_byref_Buf12_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CA1 RID: 7329 RVA: 0x000ABD8C File Offset: 0x000A9F8C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287651, RefRangeEnd = 1287652, XrefRangeStart = 1287624, XrefRangeEnd = 1287651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int ScaleResult(Decimal.DecCalc.Buf24* bufRes, uint hiRes, int scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(bufRes);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hiRes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_ScaleResult_Private_Static_Int32_ptr_Buf24_UInt32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA2 RID: 7330 RVA: 0x000ABE0C File Offset: 0x000AA00C
			[CallerCount(0)]
			public unsafe static uint DivByConst(uint* result, uint hiRes, out uint quotient, out uint remainder, uint power)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hiRes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &quotient;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remainder;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref power;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_DivByConst_Private_Static_UInt32_ptr_UInt32_UInt32_byref_UInt32_byref_UInt32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA3 RID: 7331 RVA: 0x000ABEB4 File Offset: 0x000AA0B4
			[CallerCount(0)]
			public unsafe static int LeadingZeroCount(uint value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_LeadingZeroCount_Private_Static_Int32_UInt32_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CA4 RID: 7332 RVA: 0x000ABF08 File Offset: 0x000AA108
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1287656, RefRangeEnd = 1287658, XrefRangeStart = 1287652, XrefRangeEnd = 1287656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int OverflowUnscale(ref Decimal.DecCalc.Buf12 bufQuo, int scale, bool sticky)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufQuo;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sticky;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_OverflowUnscale_Private_Static_Int32_byref_Buf12_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA5 RID: 7333 RVA: 0x000ABF84 File Offset: 0x000AA184
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1287667, RefRangeEnd = 1287670, XrefRangeStart = 1287658, XrefRangeEnd = 1287667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int SearchScale(ref Decimal.DecCalc.Buf12 bufQuo, int scale)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufQuo;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_SearchScale_Private_Static_Int32_byref_Buf12_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA6 RID: 7334 RVA: 0x000ABFEC File Offset: 0x000AA1EC
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287676, RefRangeEnd = 1287677, XrefRangeStart = 1287670, XrefRangeEnd = 1287676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool Add32To96(ref Decimal.DecCalc.Buf12 bufNum, uint value)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &bufNum;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_Add32To96_Private_Static_Boolean_byref_Buf12_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA7 RID: 7335 RVA: 0x000AC054 File Offset: 0x000AA254
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1287706, RefRangeEnd = 1287710, XrefRangeStart = 1287677, XrefRangeEnd = 1287706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void DecAddSub(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2, bool sign)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sign;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_DecAddSub_Internal_Static_Void_byref_DecCalc_byref_DecCalc_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CA8 RID: 7336 RVA: 0x000AC0C4 File Offset: 0x000AA2C4
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1287719, RefRangeEnd = 1287732, XrefRangeStart = 1287710, XrefRangeEnd = 1287719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int VarDecCmp([In] ref Decimal d1, [In] ref Decimal d2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecCmp_Internal_Static_Int32_byref_Decimal_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CA9 RID: 7337 RVA: 0x000AC12C File Offset: 0x000AA32C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287746, RefRangeEnd = 1287747, XrefRangeStart = 1287732, XrefRangeEnd = 1287746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int VarDecCmpSub([In] ref Decimal d1, [In] ref Decimal d2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecCmpSub_Private_Static_Int32_byref_Decimal_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001CAA RID: 7338 RVA: 0x000AC194 File Offset: 0x000AA394
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1287812, RefRangeEnd = 1287814, XrefRangeStart = 1287747, XrefRangeEnd = 1287812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void VarDecMul(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecMul_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CAB RID: 7339 RVA: 0x000AC1F0 File Offset: 0x000AA3F0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287836, RefRangeEnd = 1287837, XrefRangeStart = 1287814, XrefRangeEnd = 1287836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void VarDecFromR4(float input, out Decimal.DecCalc result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref input;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecFromR4_Internal_Static_Void_Single_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CAC RID: 7340 RVA: 0x000AC24C File Offset: 0x000AA44C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1287856, RefRangeEnd = 1287857, XrefRangeStart = 1287837, XrefRangeEnd = 1287856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void VarDecFromR8(double input, out Decimal.DecCalc result)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref input;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecFromR8_Internal_Static_Void_Double_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CAD RID: 7341 RVA: 0x000AC2A8 File Offset: 0x000AA4A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287857, XrefRangeEnd = 1287861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static float VarR4FromDec([In] ref Decimal value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarR4FromDec_Internal_Static_Single_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CAE RID: 7342 RVA: 0x000AC2FC File Offset: 0x000AA4FC
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1287870, RefRangeEnd = 1287875, XrefRangeStart = 1287861, XrefRangeEnd = 1287870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static double VarR8FromDec([In] ref Decimal value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarR8FromDec_Internal_Static_Double_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CAF RID: 7343 RVA: 0x000AC350 File Offset: 0x000AA550
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287875, XrefRangeEnd = 1287886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static int GetHashCode([In] ref Decimal d)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_GetHashCode_Internal_Static_Int32_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CB0 RID: 7344 RVA: 0x000AC3A4 File Offset: 0x000AA5A4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1288112, RefRangeEnd = 1288114, XrefRangeStart = 1287886, XrefRangeEnd = 1288112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void VarDecDiv(ref Decimal.DecCalc d1, ref Decimal.DecCalc d2)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d1;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &d2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_VarDecDiv_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CB1 RID: 7345 RVA: 0x000AC400 File Offset: 0x000AA600
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1288129, RefRangeEnd = 1288133, XrefRangeStart = 1288114, XrefRangeEnd = 1288129, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void InternalRound(ref Decimal.DecCalc d, uint scale, Decimal.DecCalc.RoundingMode mode)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &d;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scale;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_InternalRound_Internal_Static_Void_byref_DecCalc_UInt32_RoundingMode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001CB2 RID: 7346 RVA: 0x000AC46C File Offset: 0x000AA66C
			[CallerCount(0)]
			public unsafe static uint DecDivMod1E9(ref Decimal.DecCalc value)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = &value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_DecCalc_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001CB3 RID: 7347 RVA: 0x000AC4C0 File Offset: 0x000AA6C0
			// Note: this type is marked as 'beforefieldinit'.
			static DecCalc()
			{
				Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Decimal>.NativeClassPtr, "DecCalc");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr);
				Decimal.DecCalc.NativeFieldInfoPtr_uflags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "uflags");
				Decimal.DecCalc.NativeFieldInfoPtr_uhi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "uhi");
				Decimal.DecCalc.NativeFieldInfoPtr_ulo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "ulo");
				Decimal.DecCalc.NativeFieldInfoPtr_umid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "umid");
				Decimal.DecCalc.NativeFieldInfoPtr_ulomidLE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "ulomidLE");
				Decimal.DecCalc.NativeFieldInfoPtr_s_powers10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "s_powers10");
				Decimal.DecCalc.NativeFieldInfoPtr_s_ulongPowers10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "s_ulongPowers10");
				Decimal.DecCalc.NativeFieldInfoPtr_s_doublePowers10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "s_doublePowers10");
				Decimal.DecCalc.NativeFieldInfoPtr_PowerOvflValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "PowerOvflValues");
				Decimal.DecCalc.NativeMethodInfoPtr_get_High_Private_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667722);
				Decimal.DecCalc.NativeMethodInfoPtr_set_High_Private_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667723);
				Decimal.DecCalc.NativeMethodInfoPtr_get_Low_Private_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667724);
				Decimal.DecCalc.NativeMethodInfoPtr_set_Low_Private_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667725);
				Decimal.DecCalc.NativeMethodInfoPtr_get_Mid_Private_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667726);
				Decimal.DecCalc.NativeMethodInfoPtr_set_Mid_Private_set_Void_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667727);
				Decimal.DecCalc.NativeMethodInfoPtr_get_IsNegative_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667728);
				Decimal.DecCalc.NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667729);
				Decimal.DecCalc.NativeMethodInfoPtr_set_Low64_Private_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667730);
				Decimal.DecCalc.NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667731);
				Decimal.DecCalc.NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667732);
				Decimal.DecCalc.NativeMethodInfoPtr_UInt32x32To64_Private_Static_UInt64_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667733);
				Decimal.DecCalc.NativeMethodInfoPtr_UInt64x64To128_Private_Static_Void_UInt64_UInt64_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667734);
				Decimal.DecCalc.NativeMethodInfoPtr_Div96By32_Private_Static_UInt32_byref_Buf12_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667735);
				Decimal.DecCalc.NativeMethodInfoPtr_Div96ByConst_Private_Static_Boolean_byref_UInt64_byref_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667736);
				Decimal.DecCalc.NativeMethodInfoPtr_Unscale_Private_Static_Void_byref_UInt32_byref_UInt64_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667737);
				Decimal.DecCalc.NativeMethodInfoPtr_Div96By64_Private_Static_UInt32_byref_Buf12_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667738);
				Decimal.DecCalc.NativeMethodInfoPtr_Div128By96_Private_Static_UInt32_byref_Buf16_byref_Buf12_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667739);
				Decimal.DecCalc.NativeMethodInfoPtr_IncreaseScale_Private_Static_UInt32_byref_Buf12_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667740);
				Decimal.DecCalc.NativeMethodInfoPtr_IncreaseScale64_Private_Static_Void_byref_Buf12_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667741);
				Decimal.DecCalc.NativeMethodInfoPtr_ScaleResult_Private_Static_Int32_ptr_Buf24_UInt32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667742);
				Decimal.DecCalc.NativeMethodInfoPtr_DivByConst_Private_Static_UInt32_ptr_UInt32_UInt32_byref_UInt32_byref_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667743);
				Decimal.DecCalc.NativeMethodInfoPtr_LeadingZeroCount_Private_Static_Int32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667744);
				Decimal.DecCalc.NativeMethodInfoPtr_OverflowUnscale_Private_Static_Int32_byref_Buf12_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667745);
				Decimal.DecCalc.NativeMethodInfoPtr_SearchScale_Private_Static_Int32_byref_Buf12_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667746);
				Decimal.DecCalc.NativeMethodInfoPtr_Add32To96_Private_Static_Boolean_byref_Buf12_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667747);
				Decimal.DecCalc.NativeMethodInfoPtr_DecAddSub_Internal_Static_Void_byref_DecCalc_byref_DecCalc_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667748);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecCmp_Internal_Static_Int32_byref_Decimal_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667749);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecCmpSub_Private_Static_Int32_byref_Decimal_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667750);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecMul_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667751);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecFromR4_Internal_Static_Void_Single_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667752);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecFromR8_Internal_Static_Void_Double_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667753);
				Decimal.DecCalc.NativeMethodInfoPtr_VarR4FromDec_Internal_Static_Single_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667754);
				Decimal.DecCalc.NativeMethodInfoPtr_VarR8FromDec_Internal_Static_Double_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667755);
				Decimal.DecCalc.NativeMethodInfoPtr_GetHashCode_Internal_Static_Int32_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667756);
				Decimal.DecCalc.NativeMethodInfoPtr_VarDecDiv_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667757);
				Decimal.DecCalc.NativeMethodInfoPtr_InternalRound_Internal_Static_Void_byref_DecCalc_UInt32_RoundingMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667758);
				Decimal.DecCalc.NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_DecCalc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, 100667759);
			}

			// Token: 0x06001CB4 RID: 7348 RVA: 0x000AC897 File Offset: 0x000AAA97
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, ref this));
			}

			// Token: 0x17000530 RID: 1328
			// (get) Token: 0x06001CB5 RID: 7349 RVA: 0x000AC8AC File Offset: 0x000AAAAC
			// (set) Token: 0x06001CB6 RID: 7350 RVA: 0x000AC8D7 File Offset: 0x000AAAD7
			public unsafe static Il2CppStructArray<uint> s_powers10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Decimal.DecCalc.NativeFieldInfoPtr_s_powers10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<uint>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Decimal.DecCalc.NativeFieldInfoPtr_s_powers10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000531 RID: 1329
			// (get) Token: 0x06001CB7 RID: 7351 RVA: 0x000AC8EC File Offset: 0x000AAAEC
			// (set) Token: 0x06001CB8 RID: 7352 RVA: 0x000AC917 File Offset: 0x000AAB17
			public unsafe static Il2CppStructArray<ulong> s_ulongPowers10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Decimal.DecCalc.NativeFieldInfoPtr_s_ulongPowers10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<ulong>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Decimal.DecCalc.NativeFieldInfoPtr_s_ulongPowers10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000532 RID: 1330
			// (get) Token: 0x06001CB9 RID: 7353 RVA: 0x000AC92C File Offset: 0x000AAB2C
			// (set) Token: 0x06001CBA RID: 7354 RVA: 0x000AC957 File Offset: 0x000AAB57
			public unsafe static Il2CppStructArray<double> s_doublePowers10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Decimal.DecCalc.NativeFieldInfoPtr_s_doublePowers10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Decimal.DecCalc.NativeFieldInfoPtr_s_doublePowers10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000533 RID: 1331
			// (get) Token: 0x06001CBB RID: 7355 RVA: 0x000AC96C File Offset: 0x000AAB6C
			// (set) Token: 0x06001CBC RID: 7356 RVA: 0x000AC997 File Offset: 0x000AAB97
			public unsafe static Il2CppStructArray<Decimal.DecCalc.PowerOvfl> PowerOvflValues
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Decimal.DecCalc.NativeFieldInfoPtr_PowerOvflValues, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Decimal.DecCalc.PowerOvfl>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Decimal.DecCalc.NativeFieldInfoPtr_PowerOvflValues, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001C01 RID: 7169
			private static readonly IntPtr NativeFieldInfoPtr_uflags;

			// Token: 0x04001C02 RID: 7170
			private static readonly IntPtr NativeFieldInfoPtr_uhi;

			// Token: 0x04001C03 RID: 7171
			private static readonly IntPtr NativeFieldInfoPtr_ulo;

			// Token: 0x04001C04 RID: 7172
			private static readonly IntPtr NativeFieldInfoPtr_umid;

			// Token: 0x04001C05 RID: 7173
			private static readonly IntPtr NativeFieldInfoPtr_ulomidLE;

			// Token: 0x04001C06 RID: 7174
			private static readonly IntPtr NativeFieldInfoPtr_s_powers10;

			// Token: 0x04001C07 RID: 7175
			private static readonly IntPtr NativeFieldInfoPtr_s_ulongPowers10;

			// Token: 0x04001C08 RID: 7176
			private static readonly IntPtr NativeFieldInfoPtr_s_doublePowers10;

			// Token: 0x04001C09 RID: 7177
			private static readonly IntPtr NativeFieldInfoPtr_PowerOvflValues;

			// Token: 0x04001C0A RID: 7178
			private static readonly IntPtr NativeMethodInfoPtr_get_High_Private_get_UInt32_0;

			// Token: 0x04001C0B RID: 7179
			private static readonly IntPtr NativeMethodInfoPtr_set_High_Private_set_Void_UInt32_0;

			// Token: 0x04001C0C RID: 7180
			private static readonly IntPtr NativeMethodInfoPtr_get_Low_Private_get_UInt32_0;

			// Token: 0x04001C0D RID: 7181
			private static readonly IntPtr NativeMethodInfoPtr_set_Low_Private_set_Void_UInt32_0;

			// Token: 0x04001C0E RID: 7182
			private static readonly IntPtr NativeMethodInfoPtr_get_Mid_Private_get_UInt32_0;

			// Token: 0x04001C0F RID: 7183
			private static readonly IntPtr NativeMethodInfoPtr_set_Mid_Private_set_Void_UInt32_0;

			// Token: 0x04001C10 RID: 7184
			private static readonly IntPtr NativeMethodInfoPtr_get_IsNegative_Private_get_Boolean_0;

			// Token: 0x04001C11 RID: 7185
			private static readonly IntPtr NativeMethodInfoPtr_get_Low64_Private_get_UInt64_0;

			// Token: 0x04001C12 RID: 7186
			private static readonly IntPtr NativeMethodInfoPtr_set_Low64_Private_set_Void_UInt64_0;

			// Token: 0x04001C13 RID: 7187
			private static readonly IntPtr NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Single_0;

			// Token: 0x04001C14 RID: 7188
			private static readonly IntPtr NativeMethodInfoPtr_GetExponent_Private_Static_UInt32_Double_0;

			// Token: 0x04001C15 RID: 7189
			private static readonly IntPtr NativeMethodInfoPtr_UInt32x32To64_Private_Static_UInt64_UInt32_UInt32_0;

			// Token: 0x04001C16 RID: 7190
			private static readonly IntPtr NativeMethodInfoPtr_UInt64x64To128_Private_Static_Void_UInt64_UInt64_byref_DecCalc_0;

			// Token: 0x04001C17 RID: 7191
			private static readonly IntPtr NativeMethodInfoPtr_Div96By32_Private_Static_UInt32_byref_Buf12_UInt32_0;

			// Token: 0x04001C18 RID: 7192
			private static readonly IntPtr NativeMethodInfoPtr_Div96ByConst_Private_Static_Boolean_byref_UInt64_byref_UInt32_UInt32_0;

			// Token: 0x04001C19 RID: 7193
			private static readonly IntPtr NativeMethodInfoPtr_Unscale_Private_Static_Void_byref_UInt32_byref_UInt64_byref_Int32_0;

			// Token: 0x04001C1A RID: 7194
			private static readonly IntPtr NativeMethodInfoPtr_Div96By64_Private_Static_UInt32_byref_Buf12_UInt64_0;

			// Token: 0x04001C1B RID: 7195
			private static readonly IntPtr NativeMethodInfoPtr_Div128By96_Private_Static_UInt32_byref_Buf16_byref_Buf12_0;

			// Token: 0x04001C1C RID: 7196
			private static readonly IntPtr NativeMethodInfoPtr_IncreaseScale_Private_Static_UInt32_byref_Buf12_UInt32_0;

			// Token: 0x04001C1D RID: 7197
			private static readonly IntPtr NativeMethodInfoPtr_IncreaseScale64_Private_Static_Void_byref_Buf12_UInt32_0;

			// Token: 0x04001C1E RID: 7198
			private static readonly IntPtr NativeMethodInfoPtr_ScaleResult_Private_Static_Int32_ptr_Buf24_UInt32_Int32_0;

			// Token: 0x04001C1F RID: 7199
			private static readonly IntPtr NativeMethodInfoPtr_DivByConst_Private_Static_UInt32_ptr_UInt32_UInt32_byref_UInt32_byref_UInt32_UInt32_0;

			// Token: 0x04001C20 RID: 7200
			private static readonly IntPtr NativeMethodInfoPtr_LeadingZeroCount_Private_Static_Int32_UInt32_0;

			// Token: 0x04001C21 RID: 7201
			private static readonly IntPtr NativeMethodInfoPtr_OverflowUnscale_Private_Static_Int32_byref_Buf12_Int32_Boolean_0;

			// Token: 0x04001C22 RID: 7202
			private static readonly IntPtr NativeMethodInfoPtr_SearchScale_Private_Static_Int32_byref_Buf12_Int32_0;

			// Token: 0x04001C23 RID: 7203
			private static readonly IntPtr NativeMethodInfoPtr_Add32To96_Private_Static_Boolean_byref_Buf12_UInt32_0;

			// Token: 0x04001C24 RID: 7204
			private static readonly IntPtr NativeMethodInfoPtr_DecAddSub_Internal_Static_Void_byref_DecCalc_byref_DecCalc_Boolean_0;

			// Token: 0x04001C25 RID: 7205
			private static readonly IntPtr NativeMethodInfoPtr_VarDecCmp_Internal_Static_Int32_byref_Decimal_byref_Decimal_0;

			// Token: 0x04001C26 RID: 7206
			private static readonly IntPtr NativeMethodInfoPtr_VarDecCmpSub_Private_Static_Int32_byref_Decimal_byref_Decimal_0;

			// Token: 0x04001C27 RID: 7207
			private static readonly IntPtr NativeMethodInfoPtr_VarDecMul_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0;

			// Token: 0x04001C28 RID: 7208
			private static readonly IntPtr NativeMethodInfoPtr_VarDecFromR4_Internal_Static_Void_Single_byref_DecCalc_0;

			// Token: 0x04001C29 RID: 7209
			private static readonly IntPtr NativeMethodInfoPtr_VarDecFromR8_Internal_Static_Void_Double_byref_DecCalc_0;

			// Token: 0x04001C2A RID: 7210
			private static readonly IntPtr NativeMethodInfoPtr_VarR4FromDec_Internal_Static_Single_byref_Decimal_0;

			// Token: 0x04001C2B RID: 7211
			private static readonly IntPtr NativeMethodInfoPtr_VarR8FromDec_Internal_Static_Double_byref_Decimal_0;

			// Token: 0x04001C2C RID: 7212
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Internal_Static_Int32_byref_Decimal_0;

			// Token: 0x04001C2D RID: 7213
			private static readonly IntPtr NativeMethodInfoPtr_VarDecDiv_Internal_Static_Void_byref_DecCalc_byref_DecCalc_0;

			// Token: 0x04001C2E RID: 7214
			private static readonly IntPtr NativeMethodInfoPtr_InternalRound_Internal_Static_Void_byref_DecCalc_UInt32_RoundingMode_0;

			// Token: 0x04001C2F RID: 7215
			private static readonly IntPtr NativeMethodInfoPtr_DecDivMod1E9_Internal_Static_UInt32_byref_DecCalc_0;

			// Token: 0x04001C30 RID: 7216
			[FieldOffset(0)]
			public uint uflags;

			// Token: 0x04001C31 RID: 7217
			[FieldOffset(4)]
			public uint uhi;

			// Token: 0x04001C32 RID: 7218
			[FieldOffset(8)]
			public uint ulo;

			// Token: 0x04001C33 RID: 7219
			[FieldOffset(12)]
			public uint umid;

			// Token: 0x04001C34 RID: 7220
			[FieldOffset(8)]
			public ulong ulomidLE;

			// Token: 0x0200023D RID: 573
			public enum RoundingMode
			{
				// Token: 0x04001C36 RID: 7222
				ToEven,
				// Token: 0x04001C37 RID: 7223
				AwayFromZero,
				// Token: 0x04001C38 RID: 7224
				Truncate,
				// Token: 0x04001C39 RID: 7225
				Floor,
				// Token: 0x04001C3A RID: 7226
				Ceiling
			}

			// Token: 0x0200023E RID: 574
			[StructLayout(2)]
			public struct PowerOvfl
			{
				// Token: 0x06001CBD RID: 7357 RVA: 0x000AC9AC File Offset: 0x000AABAC
				[CallerCount(0)]
				public unsafe PowerOvfl(uint hi, uint mid, uint lo)
				{
					IntPtr* ptr;
					checked
					{
						ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref hi;
					}
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mid;
					ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lo;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.PowerOvfl.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x06001CBE RID: 7358 RVA: 0x000ACA18 File Offset: 0x000AAC18
				// Note: this type is marked as 'beforefieldinit'.
				static PowerOvfl()
				{
					Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "PowerOvfl");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr);
					Decimal.DecCalc.PowerOvfl.NativeFieldInfoPtr_Hi = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr, "Hi");
					Decimal.DecCalc.PowerOvfl.NativeFieldInfoPtr_MidLo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr, "MidLo");
					Decimal.DecCalc.PowerOvfl.NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr, 100667761);
				}

				// Token: 0x06001CBF RID: 7359 RVA: 0x000ACA7F File Offset: 0x000AAC7F
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal.DecCalc.PowerOvfl>.NativeClassPtr, ref this));
				}

				// Token: 0x04001C3B RID: 7227
				private static readonly IntPtr NativeFieldInfoPtr_Hi;

				// Token: 0x04001C3C RID: 7228
				private static readonly IntPtr NativeFieldInfoPtr_MidLo;

				// Token: 0x04001C3D RID: 7229
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UInt32_UInt32_UInt32_0;

				// Token: 0x04001C3E RID: 7230
				[FieldOffset(0)]
				public readonly uint Hi;

				// Token: 0x04001C3F RID: 7231
				[FieldOffset(8)]
				public readonly ulong MidLo;
			}

			// Token: 0x0200023F RID: 575
			[StructLayout(2)]
			public struct Buf12
			{
				// Token: 0x17000539 RID: 1337
				// (get) Token: 0x06001CC0 RID: 7360 RVA: 0x000ACA94 File Offset: 0x000AAC94
				// (set) Token: 0x06001CC1 RID: 7361 RVA: 0x000ACAD8 File Offset: 0x000AACD8
				public unsafe ulong Low64
				{
					[CallerCount(6)]
					[CachedScanResults(RefRangeStart = 1287469, RefRangeEnd = 1287475, XrefRangeStart = 1287465, XrefRangeEnd = 1287469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf12.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(7)]
					[CachedScanResults(RefRangeStart = 1287479, RefRangeEnd = 1287486, XrefRangeStart = 1287475, XrefRangeEnd = 1287479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf12.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700053A RID: 1338
				// (get) Token: 0x06001CC2 RID: 7362 RVA: 0x000ACB20 File Offset: 0x000AAD20
				// (set) Token: 0x06001CC3 RID: 7363 RVA: 0x000ACB64 File Offset: 0x000AAD64
				public unsafe ulong High64
				{
					[CallerCount(3)]
					[CachedScanResults(RefRangeStart = 1287490, RefRangeEnd = 1287493, XrefRangeStart = 1287486, XrefRangeEnd = 1287490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf12.NativeMethodInfoPtr_get_High64_Public_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(3)]
					[CachedScanResults(RefRangeStart = 1287497, RefRangeEnd = 1287500, XrefRangeStart = 1287493, XrefRangeEnd = 1287497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf12.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x06001CC4 RID: 7364 RVA: 0x000ACBAC File Offset: 0x000AADAC
				// Note: this type is marked as 'beforefieldinit'.
				static Buf12()
				{
					Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "Buf12");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr);
					Decimal.DecCalc.Buf12.NativeFieldInfoPtr_U0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, "U0");
					Decimal.DecCalc.Buf12.NativeFieldInfoPtr_U1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, "U1");
					Decimal.DecCalc.Buf12.NativeFieldInfoPtr_U2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, "U2");
					Decimal.DecCalc.Buf12.NativeFieldInfoPtr_ulo64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, "ulo64LE");
					Decimal.DecCalc.Buf12.NativeFieldInfoPtr_uhigh64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, "uhigh64LE");
					Decimal.DecCalc.Buf12.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, 100667762);
					Decimal.DecCalc.Buf12.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, 100667763);
					Decimal.DecCalc.Buf12.NativeMethodInfoPtr_get_High64_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, 100667764);
					Decimal.DecCalc.Buf12.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, 100667765);
				}

				// Token: 0x06001CC5 RID: 7365 RVA: 0x000ACC8B File Offset: 0x000AAE8B
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal.DecCalc.Buf12>.NativeClassPtr, ref this));
				}

				// Token: 0x04001C40 RID: 7232
				private static readonly IntPtr NativeFieldInfoPtr_U0;

				// Token: 0x04001C41 RID: 7233
				private static readonly IntPtr NativeFieldInfoPtr_U1;

				// Token: 0x04001C42 RID: 7234
				private static readonly IntPtr NativeFieldInfoPtr_U2;

				// Token: 0x04001C43 RID: 7235
				private static readonly IntPtr NativeFieldInfoPtr_ulo64LE;

				// Token: 0x04001C44 RID: 7236
				private static readonly IntPtr NativeFieldInfoPtr_uhigh64LE;

				// Token: 0x04001C45 RID: 7237
				private static readonly IntPtr NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0;

				// Token: 0x04001C46 RID: 7238
				private static readonly IntPtr NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0;

				// Token: 0x04001C47 RID: 7239
				private static readonly IntPtr NativeMethodInfoPtr_get_High64_Public_get_UInt64_0;

				// Token: 0x04001C48 RID: 7240
				private static readonly IntPtr NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0;

				// Token: 0x04001C49 RID: 7241
				[FieldOffset(0)]
				public uint U0;

				// Token: 0x04001C4A RID: 7242
				[FieldOffset(4)]
				public uint U1;

				// Token: 0x04001C4B RID: 7243
				[FieldOffset(8)]
				public uint U2;

				// Token: 0x04001C4C RID: 7244
				[FieldOffset(0)]
				public ulong ulo64LE;

				// Token: 0x04001C4D RID: 7245
				[FieldOffset(4)]
				public ulong uhigh64LE;
			}

			// Token: 0x02000240 RID: 576
			[StructLayout(2)]
			public struct Buf16
			{
				// Token: 0x1700053B RID: 1339
				// (get) Token: 0x06001CC6 RID: 7366 RVA: 0x000ACCA0 File Offset: 0x000AAEA0
				// (set) Token: 0x06001CC7 RID: 7367 RVA: 0x000ACCE4 File Offset: 0x000AAEE4
				public unsafe ulong Low64
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 1287504, RefRangeEnd = 1287506, XrefRangeStart = 1287500, XrefRangeEnd = 1287504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf16.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 1287510, RefRangeEnd = 1287512, XrefRangeStart = 1287506, XrefRangeEnd = 1287510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf16.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700053C RID: 1340
				// (get) Token: 0x06001CC8 RID: 7368 RVA: 0x000ACD2C File Offset: 0x000AAF2C
				// (set) Token: 0x06001CC9 RID: 7369 RVA: 0x000ACD70 File Offset: 0x000AAF70
				public unsafe ulong High64
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287512, XrefRangeEnd = 1287516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf16.NativeMethodInfoPtr_get_High64_Public_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287516, XrefRangeEnd = 1287520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf16.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x06001CCA RID: 7370 RVA: 0x000ACDB8 File Offset: 0x000AAFB8
				// Note: this type is marked as 'beforefieldinit'.
				static Buf16()
				{
					Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "Buf16");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr);
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_U0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "U0");
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_U1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "U1");
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_U2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "U2");
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_U3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "U3");
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_ulo64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "ulo64LE");
					Decimal.DecCalc.Buf16.NativeFieldInfoPtr_uhigh64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, "uhigh64LE");
					Decimal.DecCalc.Buf16.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, 100667766);
					Decimal.DecCalc.Buf16.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, 100667767);
					Decimal.DecCalc.Buf16.NativeMethodInfoPtr_get_High64_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, 100667768);
					Decimal.DecCalc.Buf16.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, 100667769);
				}

				// Token: 0x06001CCB RID: 7371 RVA: 0x000ACEAB File Offset: 0x000AB0AB
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal.DecCalc.Buf16>.NativeClassPtr, ref this));
				}

				// Token: 0x04001C4E RID: 7246
				private static readonly IntPtr NativeFieldInfoPtr_U0;

				// Token: 0x04001C4F RID: 7247
				private static readonly IntPtr NativeFieldInfoPtr_U1;

				// Token: 0x04001C50 RID: 7248
				private static readonly IntPtr NativeFieldInfoPtr_U2;

				// Token: 0x04001C51 RID: 7249
				private static readonly IntPtr NativeFieldInfoPtr_U3;

				// Token: 0x04001C52 RID: 7250
				private static readonly IntPtr NativeFieldInfoPtr_ulo64LE;

				// Token: 0x04001C53 RID: 7251
				private static readonly IntPtr NativeFieldInfoPtr_uhigh64LE;

				// Token: 0x04001C54 RID: 7252
				private static readonly IntPtr NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0;

				// Token: 0x04001C55 RID: 7253
				private static readonly IntPtr NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0;

				// Token: 0x04001C56 RID: 7254
				private static readonly IntPtr NativeMethodInfoPtr_get_High64_Public_get_UInt64_0;

				// Token: 0x04001C57 RID: 7255
				private static readonly IntPtr NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0;

				// Token: 0x04001C58 RID: 7256
				[FieldOffset(0)]
				public uint U0;

				// Token: 0x04001C59 RID: 7257
				[FieldOffset(4)]
				public uint U1;

				// Token: 0x04001C5A RID: 7258
				[FieldOffset(8)]
				public uint U2;

				// Token: 0x04001C5B RID: 7259
				[FieldOffset(12)]
				public uint U3;

				// Token: 0x04001C5C RID: 7260
				[FieldOffset(0)]
				public ulong ulo64LE;

				// Token: 0x04001C5D RID: 7261
				[FieldOffset(8)]
				public ulong uhigh64LE;
			}

			// Token: 0x02000241 RID: 577
			[StructLayout(2)]
			public struct Buf24
			{
				// Token: 0x1700053D RID: 1341
				// (get) Token: 0x06001CCC RID: 7372 RVA: 0x000ACEC0 File Offset: 0x000AB0C0
				// (set) Token: 0x06001CCD RID: 7373 RVA: 0x000ACF04 File Offset: 0x000AB104
				public unsafe ulong Low64
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287520, XrefRangeEnd = 1287524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf24.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0, ref this, (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287524, XrefRangeEnd = 1287528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700053E RID: 1342
				// (set) Token: 0x06001CCE RID: 7374 RVA: 0x000ACF4C File Offset: 0x000AB14C
				public unsafe ulong Mid64
				{
					[CallerCount(2)]
					[CachedScanResults(RefRangeStart = 1287532, RefRangeEnd = 1287534, XrefRangeStart = 1287528, XrefRangeEnd = 1287532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_Mid64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x1700053F RID: 1343
				// (set) Token: 0x06001CCF RID: 7375 RVA: 0x000ACF94 File Offset: 0x000AB194
				public unsafe ulong High64
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287534, XrefRangeEnd = 1287538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					set
					{
						checked
						{
							IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
							*ptr = ref value;
							IntPtr intPtr2;
							IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0, ref this, (void**)ptr, ref intPtr2);
							Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						}
					}
				}

				// Token: 0x06001CD0 RID: 7376 RVA: 0x000ACFDC File Offset: 0x000AB1DC
				// Note: this type is marked as 'beforefieldinit'.
				static Buf24()
				{
					Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Decimal.DecCalc>.NativeClassPtr, "Buf24");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr);
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U0");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U1");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U2");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U3");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U4");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_U5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "U5");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_ulo64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "ulo64LE");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_umid64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "umid64LE");
					Decimal.DecCalc.Buf24.NativeFieldInfoPtr_uhigh64LE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, "uhigh64LE");
					Decimal.DecCalc.Buf24.NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, 100667770);
					Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, 100667771);
					Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_Mid64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, 100667772);
					Decimal.DecCalc.Buf24.NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, 100667773);
				}

				// Token: 0x06001CD1 RID: 7377 RVA: 0x000AD10B File Offset: 0x000AB30B
				public Object BoxIl2CppObject()
				{
					return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Decimal.DecCalc.Buf24>.NativeClassPtr, ref this));
				}

				// Token: 0x04001C5E RID: 7262
				private static readonly IntPtr NativeFieldInfoPtr_U0;

				// Token: 0x04001C5F RID: 7263
				private static readonly IntPtr NativeFieldInfoPtr_U1;

				// Token: 0x04001C60 RID: 7264
				private static readonly IntPtr NativeFieldInfoPtr_U2;

				// Token: 0x04001C61 RID: 7265
				private static readonly IntPtr NativeFieldInfoPtr_U3;

				// Token: 0x04001C62 RID: 7266
				private static readonly IntPtr NativeFieldInfoPtr_U4;

				// Token: 0x04001C63 RID: 7267
				private static readonly IntPtr NativeFieldInfoPtr_U5;

				// Token: 0x04001C64 RID: 7268
				private static readonly IntPtr NativeFieldInfoPtr_ulo64LE;

				// Token: 0x04001C65 RID: 7269
				private static readonly IntPtr NativeFieldInfoPtr_umid64LE;

				// Token: 0x04001C66 RID: 7270
				private static readonly IntPtr NativeFieldInfoPtr_uhigh64LE;

				// Token: 0x04001C67 RID: 7271
				private static readonly IntPtr NativeMethodInfoPtr_get_Low64_Public_get_UInt64_0;

				// Token: 0x04001C68 RID: 7272
				private static readonly IntPtr NativeMethodInfoPtr_set_Low64_Public_set_Void_UInt64_0;

				// Token: 0x04001C69 RID: 7273
				private static readonly IntPtr NativeMethodInfoPtr_set_Mid64_Public_set_Void_UInt64_0;

				// Token: 0x04001C6A RID: 7274
				private static readonly IntPtr NativeMethodInfoPtr_set_High64_Public_set_Void_UInt64_0;

				// Token: 0x04001C6B RID: 7275
				[FieldOffset(0)]
				public uint U0;

				// Token: 0x04001C6C RID: 7276
				[FieldOffset(4)]
				public uint U1;

				// Token: 0x04001C6D RID: 7277
				[FieldOffset(8)]
				public uint U2;

				// Token: 0x04001C6E RID: 7278
				[FieldOffset(12)]
				public uint U3;

				// Token: 0x04001C6F RID: 7279
				[FieldOffset(16)]
				public uint U4;

				// Token: 0x04001C70 RID: 7280
				[FieldOffset(20)]
				public uint U5;

				// Token: 0x04001C71 RID: 7281
				[FieldOffset(0)]
				public ulong ulo64LE;

				// Token: 0x04001C72 RID: 7282
				[FieldOffset(8)]
				public ulong umid64LE;

				// Token: 0x04001C73 RID: 7283
				[FieldOffset(16)]
				public ulong uhigh64LE;
			}
		}
	}
}
