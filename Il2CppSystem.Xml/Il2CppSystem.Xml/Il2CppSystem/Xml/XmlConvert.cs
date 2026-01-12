using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text.RegularExpressions;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000C8 RID: 200
	public class XmlConvert : Object
	{
		// Token: 0x06001285 RID: 4741 RVA: 0x00068B18 File Offset: 0x00066D18
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 510570, RefRangeEnd = 510581, XrefRangeStart = 510566, XrefRangeEnd = 510570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_EncodeName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00068B6C File Offset: 0x00066D6C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 510585, RefRangeEnd = 510613, XrefRangeStart = 510581, XrefRangeEnd = 510585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeLocalName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_EncodeLocalName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00068BC0 File Offset: 0x00066DC0
		[CallerCount(56)]
		[CachedScanResults(RefRangeStart = 510706, RefRangeEnd = 510762, XrefRangeStart = 510613, XrefRangeEnd = 510706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string DecodeName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_DecodeName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00068C14 File Offset: 0x00066E14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510875, RefRangeEnd = 510877, XrefRangeStart = 510762, XrefRangeEnd = 510875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncodeName(string name, bool first, bool local)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref local;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_EncodeName_Private_Static_String_String_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001289 RID: 4745 RVA: 0x00068C90 File Offset: 0x00066E90
		[CallerCount(0)]
		public unsafe static int FromHex(char digit)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref digit;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_FromHex_Private_Static_Int32_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600128A RID: 4746 RVA: 0x00068CE4 File Offset: 0x00066EE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510877, XrefRangeEnd = 510889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromBinHexString(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x0600128B RID: 4747 RVA: 0x00068D44 File Offset: 0x00066F44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510898, RefRangeEnd = 510900, XrefRangeStart = 510889, XrefRangeEnd = 510898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> FromBinHexString(string s, bool allowOddCount)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowOddCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x0600128C RID: 4748 RVA: 0x00068DB8 File Offset: 0x00066FB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510908, RefRangeEnd = 510909, XrefRangeStart = 510900, XrefRangeEnd = 510908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToBinHexString(Il2CppStructArray<byte> inArray)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inArray);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToBinHexString_Internal_Static_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00068E0C File Offset: 0x0006700C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510913, RefRangeEnd = 510915, XrefRangeStart = 510909, XrefRangeEnd = 510913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string VerifyName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x00068E60 File Offset: 0x00067060
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510934, RefRangeEnd = 510935, XrefRangeStart = 510915, XrefRangeEnd = 510934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryVerifyName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryVerifyName_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x0600128F RID: 4751 RVA: 0x00068EC0 File Offset: 0x000670C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510946, RefRangeEnd = 510947, XrefRangeStart = 510935, XrefRangeEnd = 510946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string VerifyQName(string name, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyQName_Internal_Static_String_String_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001290 RID: 4752 RVA: 0x00068F28 File Offset: 0x00067128
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 510954, RefRangeEnd = 510962, XrefRangeStart = 510947, XrefRangeEnd = 510954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string VerifyNCName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyNCName_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001291 RID: 4753 RVA: 0x00068F7C File Offset: 0x0006717C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510962, XrefRangeEnd = 510966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string VerifyNCName(string name, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyNCName_Internal_Static_String_String_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001292 RID: 4754 RVA: 0x00068FE4 File Offset: 0x000671E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510973, RefRangeEnd = 510974, XrefRangeStart = 510966, XrefRangeEnd = 510973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryVerifyNCName(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryVerifyNCName_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001293 RID: 4755 RVA: 0x00069044 File Offset: 0x00067244
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510984, RefRangeEnd = 510986, XrefRangeStart = 510974, XrefRangeEnd = 510984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string VerifyTOKEN(string token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyTOKEN_Public_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001294 RID: 4756 RVA: 0x00069098 File Offset: 0x00067298
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510998, RefRangeEnd = 510999, XrefRangeStart = 510986, XrefRangeEnd = 510998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryVerifyTOKEN(string token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryVerifyTOKEN_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x000690F8 File Offset: 0x000672F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511022, RefRangeEnd = 511023, XrefRangeStart = 510999, XrefRangeEnd = 511022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryVerifyNMTOKEN(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryVerifyNMTOKEN_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00069158 File Offset: 0x00067358
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511030, RefRangeEnd = 511031, XrefRangeStart = 511023, XrefRangeEnd = 511030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryVerifyNormalizedString(string str)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryVerifyNormalizedString_Internal_Static_Exception_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x06001297 RID: 4759 RVA: 0x000691B8 File Offset: 0x000673B8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 511035, RefRangeEnd = 511039, XrefRangeStart = 511031, XrefRangeEnd = 511035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(bool value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001298 RID: 4760 RVA: 0x00069208 File Offset: 0x00067408
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511043, RefRangeEnd = 511044, XrefRangeStart = 511039, XrefRangeEnd = 511043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(char value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001299 RID: 4761 RVA: 0x00069258 File Offset: 0x00067458
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 511049, RefRangeEnd = 511054, XrefRangeStart = 511044, XrefRangeEnd = 511049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Decimal value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129A RID: 4762 RVA: 0x000692A8 File Offset: 0x000674A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511056, RefRangeEnd = 511057, XrefRangeStart = 511054, XrefRangeEnd = 511056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(sbyte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_SByte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x000692F8 File Offset: 0x000674F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511059, RefRangeEnd = 511061, XrefRangeStart = 511057, XrefRangeEnd = 511059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(short value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00069348 File Offset: 0x00067548
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 511063, RefRangeEnd = 511074, XrefRangeStart = 511061, XrefRangeEnd = 511063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(int value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129D RID: 4765 RVA: 0x00069398 File Offset: 0x00067598
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 511076, RefRangeEnd = 511082, XrefRangeStart = 511074, XrefRangeEnd = 511076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(long value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x000693E8 File Offset: 0x000675E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511084, RefRangeEnd = 511086, XrefRangeStart = 511082, XrefRangeEnd = 511084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(byte value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00069438 File Offset: 0x00067638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511088, RefRangeEnd = 511089, XrefRangeStart = 511086, XrefRangeEnd = 511088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(ushort value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt16_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x00069488 File Offset: 0x00067688
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511091, RefRangeEnd = 511092, XrefRangeStart = 511089, XrefRangeEnd = 511091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(uint value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x000694D8 File Offset: 0x000676D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511094, RefRangeEnd = 511095, XrefRangeStart = 511092, XrefRangeEnd = 511094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(ulong value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00069528 File Offset: 0x00067728
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 511101, RefRangeEnd = 511109, XrefRangeStart = 511095, XrefRangeEnd = 511101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(float value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00069578 File Offset: 0x00067778
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 511115, RefRangeEnd = 511123, XrefRangeStart = 511109, XrefRangeEnd = 511115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x000695C8 File Offset: 0x000677C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511125, RefRangeEnd = 511127, XrefRangeStart = 511123, XrefRangeEnd = 511125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(TimeSpan value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00069618 File Offset: 0x00067818
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511135, RefRangeEnd = 511136, XrefRangeStart = 511127, XrefRangeEnd = 511135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(DateTime value, string format)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(format);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00069680 File Offset: 0x00067880
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511156, RefRangeEnd = 511158, XrefRangeStart = 511136, XrefRangeEnd = 511156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(DateTime value, XmlDateTimeSerializationMode dateTimeOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_XmlDateTimeSerializationMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x000696E4 File Offset: 0x000678E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511163, RefRangeEnd = 511165, XrefRangeStart = 511158, XrefRangeEnd = 511163, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(DateTimeOffset value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A8 RID: 4776 RVA: 0x00069734 File Offset: 0x00067934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511166, RefRangeEnd = 511167, XrefRangeStart = 511165, XrefRangeEnd = 511166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToString(Guid value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Guid_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012A9 RID: 4777 RVA: 0x00069784 File Offset: 0x00067984
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 511187, RefRangeEnd = 511214, XrefRangeStart = 511167, XrefRangeEnd = 511187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ToBoolean(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x000697DC File Offset: 0x000679DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511251, RefRangeEnd = 511252, XrefRangeStart = 511214, XrefRangeEnd = 511251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToBoolean(string s, out bool result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToBoolean_Internal_Static_Exception_String_byref_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x00069850 File Offset: 0x00067A50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511268, RefRangeEnd = 511270, XrefRangeStart = 511252, XrefRangeEnd = 511268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static char ToChar(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x000698A8 File Offset: 0x00067AA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511278, RefRangeEnd = 511279, XrefRangeStart = 511270, XrefRangeEnd = 511278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToChar(string s, out char result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToChar_Internal_Static_Exception_String_byref_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0006991C File Offset: 0x00067B1C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 511284, RefRangeEnd = 511292, XrefRangeStart = 511279, XrefRangeEnd = 511284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToDecimal(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012AE RID: 4782 RVA: 0x00069974 File Offset: 0x00067B74
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511301, RefRangeEnd = 511303, XrefRangeStart = 511292, XrefRangeEnd = 511301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToDecimal(string s, out Decimal result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToDecimal_Internal_Static_Exception_String_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012AF RID: 4783 RVA: 0x000699E8 File Offset: 0x00067BE8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 511308, RefRangeEnd = 511311, XrefRangeStart = 511303, XrefRangeEnd = 511308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal ToInteger(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToInteger_Internal_Static_Decimal_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B0 RID: 4784 RVA: 0x00069A40 File Offset: 0x00067C40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511320, RefRangeEnd = 511321, XrefRangeStart = 511311, XrefRangeEnd = 511320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToInteger(string s, out Decimal result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToInteger_Internal_Static_Exception_String_byref_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00069AB4 File Offset: 0x00067CB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511323, RefRangeEnd = 511325, XrefRangeStart = 511321, XrefRangeEnd = 511323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static sbyte ToSByte(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00069B0C File Offset: 0x00067D0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511331, RefRangeEnd = 511332, XrefRangeStart = 511325, XrefRangeEnd = 511331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToSByte(string s, out sbyte result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToSByte_Internal_Static_Exception_String_byref_SByte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00069B80 File Offset: 0x00067D80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511334, RefRangeEnd = 511336, XrefRangeStart = 511332, XrefRangeEnd = 511334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static short ToInt16(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B4 RID: 4788 RVA: 0x00069BD8 File Offset: 0x00067DD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511342, RefRangeEnd = 511343, XrefRangeStart = 511336, XrefRangeEnd = 511342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToInt16(string s, out short result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToInt16_Internal_Static_Exception_String_byref_Int16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00069C4C File Offset: 0x00067E4C
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 511345, RefRangeEnd = 511354, XrefRangeStart = 511343, XrefRangeEnd = 511345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int ToInt32(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00069CA4 File Offset: 0x00067EA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511360, RefRangeEnd = 511361, XrefRangeStart = 511354, XrefRangeEnd = 511360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToInt32(string s, out int result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToInt32_Internal_Static_Exception_String_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00069D18 File Offset: 0x00067F18
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 511363, RefRangeEnd = 511371, XrefRangeStart = 511361, XrefRangeEnd = 511363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long ToInt64(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00069D70 File Offset: 0x00067F70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511377, RefRangeEnd = 511378, XrefRangeStart = 511371, XrefRangeEnd = 511377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToInt64(string s, out long result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToInt64_Internal_Static_Exception_String_byref_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00069DE4 File Offset: 0x00067FE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511380, RefRangeEnd = 511382, XrefRangeStart = 511378, XrefRangeEnd = 511380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte ToByte(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00069E3C File Offset: 0x0006803C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511388, RefRangeEnd = 511389, XrefRangeStart = 511382, XrefRangeEnd = 511388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToByte(string s, out byte result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToByte_Internal_Static_Exception_String_byref_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012BB RID: 4795 RVA: 0x00069EB0 File Offset: 0x000680B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511391, RefRangeEnd = 511393, XrefRangeStart = 511389, XrefRangeEnd = 511391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ushort ToUInt16(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012BC RID: 4796 RVA: 0x00069F08 File Offset: 0x00068108
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511399, RefRangeEnd = 511400, XrefRangeStart = 511393, XrefRangeEnd = 511399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToUInt16(string s, out ushort result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToUInt16_Internal_Static_Exception_String_byref_UInt16_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012BD RID: 4797 RVA: 0x00069F7C File Offset: 0x0006817C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511402, RefRangeEnd = 511404, XrefRangeStart = 511400, XrefRangeEnd = 511402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint ToUInt32(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012BE RID: 4798 RVA: 0x00069FD4 File Offset: 0x000681D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511410, RefRangeEnd = 511411, XrefRangeStart = 511404, XrefRangeEnd = 511410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToUInt32(string s, out uint result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToUInt32_Internal_Static_Exception_String_byref_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012BF RID: 4799 RVA: 0x0006A048 File Offset: 0x00068248
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511413, RefRangeEnd = 511415, XrefRangeStart = 511411, XrefRangeEnd = 511413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong ToUInt64(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C0 RID: 4800 RVA: 0x0006A0A0 File Offset: 0x000682A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511421, RefRangeEnd = 511422, XrefRangeStart = 511415, XrefRangeEnd = 511421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToUInt64(string s, out ulong result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToUInt64_Internal_Static_Exception_String_byref_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012C1 RID: 4801 RVA: 0x0006A114 File Offset: 0x00068314
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 511439, RefRangeEnd = 511446, XrefRangeStart = 511422, XrefRangeEnd = 511439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float ToSingle(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C2 RID: 4802 RVA: 0x0006A16C File Offset: 0x0006836C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511467, RefRangeEnd = 511468, XrefRangeStart = 511446, XrefRangeEnd = 511467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToSingle(string s, out float result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToSingle_Internal_Static_Exception_String_byref_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012C3 RID: 4803 RVA: 0x0006A1E0 File Offset: 0x000683E0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 511485, RefRangeEnd = 511492, XrefRangeStart = 511468, XrefRangeEnd = 511485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToDouble(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C4 RID: 4804 RVA: 0x0006A238 File Offset: 0x00068438
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511513, RefRangeEnd = 511514, XrefRangeStart = 511492, XrefRangeEnd = 511513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToDouble(string s, out double result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToDouble_Internal_Static_Exception_String_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012C5 RID: 4805 RVA: 0x0006A2AC File Offset: 0x000684AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 511522, RefRangeEnd = 511525, XrefRangeStart = 511514, XrefRangeEnd = 511522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double ToXPathDouble(Object o)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToXPathDouble_Internal_Static_Double_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x0006A304 File Offset: 0x00068504
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 511527, RefRangeEnd = 511530, XrefRangeStart = 511525, XrefRangeEnd = 511527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeSpan ToTimeSpan(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToTimeSpan_Public_Static_TimeSpan_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x0006A35C File Offset: 0x0006855C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511533, RefRangeEnd = 511534, XrefRangeStart = 511530, XrefRangeEnd = 511533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToTimeSpan(string s, out TimeSpan result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToTimeSpan_Internal_Static_Exception_String_byref_TimeSpan_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060012C8 RID: 4808 RVA: 0x0006A3D0 File Offset: 0x000685D0
		public unsafe static Il2CppStringArray AllDateTimeFormats
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511534, XrefRangeEnd = 511546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_get_AllDateTimeFormats_Private_Static_get_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x0006A418 File Offset: 0x00068618
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511680, RefRangeEnd = 511682, XrefRangeStart = 511546, XrefRangeEnd = 511680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateAllDateTimeFormats()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateAllDateTimeFormats_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012CA RID: 4810 RVA: 0x0006A44C File Offset: 0x0006864C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511705, RefRangeEnd = 511706, XrefRangeStart = 511682, XrefRangeEnd = 511705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012CB RID: 4811 RVA: 0x0006A4A4 File Offset: 0x000686A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511706, XrefRangeEnd = 511714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(string s, Il2CppStringArray formats)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(formats);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012CC RID: 4812 RVA: 0x0006A514 File Offset: 0x00068714
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511726, RefRangeEnd = 511728, XrefRangeStart = 511714, XrefRangeEnd = 511726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime ToDateTime(string s, XmlDateTimeSerializationMode dateTimeOption)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeOption;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_XmlDateTimeSerializationMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012CD RID: 4813 RVA: 0x0006A580 File Offset: 0x00068780
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511733, RefRangeEnd = 511734, XrefRangeStart = 511728, XrefRangeEnd = 511733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset ToDateTimeOffset(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToDateTimeOffset_Public_Static_DateTimeOffset_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012CE RID: 4814 RVA: 0x0006A5D8 File Offset: 0x000687D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511735, RefRangeEnd = 511737, XrefRangeStart = 511734, XrefRangeEnd = 511735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Guid ToGuid(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToGuid_Public_Static_Guid_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012CF RID: 4815 RVA: 0x0006A630 File Offset: 0x00068830
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511761, RefRangeEnd = 511762, XrefRangeStart = 511737, XrefRangeEnd = 511761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToGuid(string s, out Guid result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToGuid_Internal_Static_Exception_String_byref_Guid_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012D0 RID: 4816 RVA: 0x0006A6A4 File Offset: 0x000688A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511766, RefRangeEnd = 511767, XrefRangeStart = 511762, XrefRangeEnd = 511766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime SwitchToLocalTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012D1 RID: 4817 RVA: 0x0006A6F8 File Offset: 0x000688F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511774, RefRangeEnd = 511775, XrefRangeStart = 511767, XrefRangeEnd = 511774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTime SwitchToUtcTime(DateTime value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012D2 RID: 4818 RVA: 0x0006A74C File Offset: 0x0006894C
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 511790, RefRangeEnd = 511803, XrefRangeStart = 511775, XrefRangeEnd = 511790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Uri ToUri(string s)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_ToUri_Internal_Static_Uri_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x060012D3 RID: 4819 RVA: 0x0006A7AC File Offset: 0x000689AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511833, RefRangeEnd = 511835, XrefRangeStart = 511803, XrefRangeEnd = 511833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception TryToUri(string s, out Uri result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TryToUri_Internal_Static_Exception_String_byref_Uri_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			result = ((intPtr4 == 0) ? null : new Uri(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr5) : null;
		}

		// Token: 0x060012D4 RID: 4820 RVA: 0x0006A83C File Offset: 0x00068A3C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 511836, RefRangeEnd = 511852, XrefRangeStart = 511835, XrefRangeEnd = 511836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StrEqual(Il2CppStructArray<char> chars, int strPos1, int strLen1, string str2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chars);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strPos1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref strLen1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_StrEqual_Internal_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060012D5 RID: 4821 RVA: 0x0006A8D4 File Offset: 0x00068AD4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 511858, RefRangeEnd = 511863, XrefRangeStart = 511852, XrefRangeEnd = 511858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TrimString(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TrimString_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x0006A928 File Offset: 0x00068B28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511869, RefRangeEnd = 511870, XrefRangeStart = 511863, XrefRangeEnd = 511869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TrimStringStart(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TrimStringStart_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x0006A97C File Offset: 0x00068B7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511876, RefRangeEnd = 511877, XrefRangeStart = 511870, XrefRangeEnd = 511876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string TrimStringEnd(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_TrimStringEnd_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0006A9D0 File Offset: 0x00068BD0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 511883, RefRangeEnd = 511890, XrefRangeStart = 511877, XrefRangeEnd = 511883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray SplitString(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_SplitString_Internal_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x0006AA30 File Offset: 0x00068C30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511890, XrefRangeEnd = 511893, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsNegativeZero(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_IsNegativeZero_Internal_Static_Boolean_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012DA RID: 4826 RVA: 0x0006AA84 File Offset: 0x00068C84
		[CallerCount(0)]
		public unsafe static long DoubleToInt64Bits(double value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_DoubleToInt64Bits_Private_Static_Int64_Double_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012DB RID: 4827 RVA: 0x0006AAD8 File Offset: 0x00068CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511902, RefRangeEnd = 511903, XrefRangeStart = 511893, XrefRangeEnd = 511902, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void VerifyCharData(string data, ExceptionType invCharExceptionType, ExceptionType invSurrogateExceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invCharExceptionType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invSurrogateExceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_VerifyCharData_Internal_Static_Void_String_ExceptionType_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012DC RID: 4828 RVA: 0x0006AB48 File Offset: 0x00068D48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511903, XrefRangeEnd = 511909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateException(string res, ExceptionType exceptionType, int lineNo, int linePos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_ExceptionType_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0006ABE0 File Offset: 0x00068DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511909, XrefRangeEnd = 511920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateException(string res, string arg, ExceptionType exceptionType, int lineNo, int linePos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_String_ExceptionType_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0006AC90 File Offset: 0x00068E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511920, XrefRangeEnd = 511924, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateException(string res, Il2CppStringArray args, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012DF RID: 4831 RVA: 0x0006AD1C File Offset: 0x00068F1C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 511930, RefRangeEnd = 511935, XrefRangeStart = 511924, XrefRangeEnd = 511930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateException(string res, Il2CppStringArray args, ExceptionType exceptionType, int lineNo, int linePos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(res);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E0 RID: 4832 RVA: 0x0006ADCC File Offset: 0x00068FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 511942, RefRangeEnd = 511943, XrefRangeStart = 511935, XrefRangeEnd = 511942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidSurrogatePairException(char low, char hi)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref low;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E1 RID: 4833 RVA: 0x0006AE38 File Offset: 0x00069038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511943, XrefRangeEnd = 511947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref low;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E2 RID: 4834 RVA: 0x0006AEB8 File Offset: 0x000690B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 511970, RefRangeEnd = 511972, XrefRangeStart = 511947, XrefRangeEnd = 511970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidSurrogatePairException(char low, char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref low;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hi;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E3 RID: 4835 RVA: 0x0006AF60 File Offset: 0x00069160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511972, XrefRangeEnd = 511979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidHighSurrogateCharException(char hi)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hi;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
			}
		}

		// Token: 0x060012E4 RID: 4836 RVA: 0x0006AFBC File Offset: 0x000691BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 511979, XrefRangeEnd = 511983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hi;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E5 RID: 4837 RVA: 0x0006B028 File Offset: 0x00069228
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 512010, RefRangeEnd = 512012, XrefRangeStart = 511983, XrefRangeEnd = 512010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidHighSurrogateCharException(char hi, ExceptionType exceptionType, int lineNo, int linePos)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hi;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lineNo;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref linePos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E6 RID: 4838 RVA: 0x0006B0BC File Offset: 0x000692BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512012, XrefRangeEnd = 512022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidCharException(string data, int invCharPos, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref invCharPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_String_Int32_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E7 RID: 4839 RVA: 0x0006B140 File Offset: 0x00069340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512022, XrefRangeEnd = 512040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidCharException(char invChar, char nextChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref invChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E8 RID: 4840 RVA: 0x0006B1AC File Offset: 0x000693AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512040, XrefRangeEnd = 512050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidCharException(char invChar, char nextChar, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref invChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nextChar;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012E9 RID: 4841 RVA: 0x0006B22C File Offset: 0x0006942C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512050, XrefRangeEnd = 512062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Exception CreateInvalidNameCharException(string name, int index, ExceptionType exceptionType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref exceptionType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidNameCharException_Internal_Static_Exception_String_Int32_ExceptionType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr3) : null;
		}

		// Token: 0x060012EA RID: 4842 RVA: 0x0006B2B0 File Offset: 0x000694B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 512062, XrefRangeEnd = 512068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ArgumentException CreateInvalidNameArgumentException(string name, string argumentName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(argumentName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlConvert.NativeMethodInfoPtr_CreateInvalidNameArgumentException_Internal_Static_ArgumentException_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ArgumentException>(intPtr3) : null;
		}

		// Token: 0x060012EB RID: 4843 RVA: 0x0006B328 File Offset: 0x00069528
		// Note: this type is marked as 'beforefieldinit'.
		static XmlConvert()
		{
			Il2CppClassPointerStore<XmlConvert>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlConvert");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr);
			XmlConvert.NativeFieldInfoPtr_xmlCharType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "xmlCharType");
			XmlConvert.NativeFieldInfoPtr_crt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "crt");
			XmlConvert.NativeFieldInfoPtr_c_EncodedCharLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "c_EncodedCharLength");
			XmlConvert.NativeFieldInfoPtr_c_EncodeCharPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "c_EncodeCharPattern");
			XmlConvert.NativeFieldInfoPtr_c_DecodeCharPattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "c_DecodeCharPattern");
			XmlConvert.NativeFieldInfoPtr_s_allDateTimeFormats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "s_allDateTimeFormats");
			XmlConvert.NativeFieldInfoPtr_WhitespaceChars = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, "WhitespaceChars");
			XmlConvert.NativeMethodInfoPtr_EncodeName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666000);
			XmlConvert.NativeMethodInfoPtr_EncodeLocalName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666001);
			XmlConvert.NativeMethodInfoPtr_DecodeName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666002);
			XmlConvert.NativeMethodInfoPtr_EncodeName_Private_Static_String_String_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666003);
			XmlConvert.NativeMethodInfoPtr_FromHex_Private_Static_Int32_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666004);
			XmlConvert.NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666005);
			XmlConvert.NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666006);
			XmlConvert.NativeMethodInfoPtr_ToBinHexString_Internal_Static_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666007);
			XmlConvert.NativeMethodInfoPtr_VerifyName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666008);
			XmlConvert.NativeMethodInfoPtr_TryVerifyName_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666009);
			XmlConvert.NativeMethodInfoPtr_VerifyQName_Internal_Static_String_String_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666010);
			XmlConvert.NativeMethodInfoPtr_VerifyNCName_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666011);
			XmlConvert.NativeMethodInfoPtr_VerifyNCName_Internal_Static_String_String_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666012);
			XmlConvert.NativeMethodInfoPtr_TryVerifyNCName_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666013);
			XmlConvert.NativeMethodInfoPtr_VerifyTOKEN_Public_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666014);
			XmlConvert.NativeMethodInfoPtr_TryVerifyTOKEN_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666015);
			XmlConvert.NativeMethodInfoPtr_TryVerifyNMTOKEN_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666016);
			XmlConvert.NativeMethodInfoPtr_TryVerifyNormalizedString_Internal_Static_Exception_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666017);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666018);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666019);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666020);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666021);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666022);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666023);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666024);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666025);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666026);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666027);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666028);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666029);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666030);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666031);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666032);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_XmlDateTimeSerializationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666033);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666034);
			XmlConvert.NativeMethodInfoPtr_ToString_Public_Static_String_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666035);
			XmlConvert.NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666036);
			XmlConvert.NativeMethodInfoPtr_TryToBoolean_Internal_Static_Exception_String_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666037);
			XmlConvert.NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666038);
			XmlConvert.NativeMethodInfoPtr_TryToChar_Internal_Static_Exception_String_byref_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666039);
			XmlConvert.NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666040);
			XmlConvert.NativeMethodInfoPtr_TryToDecimal_Internal_Static_Exception_String_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666041);
			XmlConvert.NativeMethodInfoPtr_ToInteger_Internal_Static_Decimal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666042);
			XmlConvert.NativeMethodInfoPtr_TryToInteger_Internal_Static_Exception_String_byref_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666043);
			XmlConvert.NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666044);
			XmlConvert.NativeMethodInfoPtr_TryToSByte_Internal_Static_Exception_String_byref_SByte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666045);
			XmlConvert.NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666046);
			XmlConvert.NativeMethodInfoPtr_TryToInt16_Internal_Static_Exception_String_byref_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666047);
			XmlConvert.NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666048);
			XmlConvert.NativeMethodInfoPtr_TryToInt32_Internal_Static_Exception_String_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666049);
			XmlConvert.NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666050);
			XmlConvert.NativeMethodInfoPtr_TryToInt64_Internal_Static_Exception_String_byref_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666051);
			XmlConvert.NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666052);
			XmlConvert.NativeMethodInfoPtr_TryToByte_Internal_Static_Exception_String_byref_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666053);
			XmlConvert.NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666054);
			XmlConvert.NativeMethodInfoPtr_TryToUInt16_Internal_Static_Exception_String_byref_UInt16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666055);
			XmlConvert.NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666056);
			XmlConvert.NativeMethodInfoPtr_TryToUInt32_Internal_Static_Exception_String_byref_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666057);
			XmlConvert.NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666058);
			XmlConvert.NativeMethodInfoPtr_TryToUInt64_Internal_Static_Exception_String_byref_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666059);
			XmlConvert.NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666060);
			XmlConvert.NativeMethodInfoPtr_TryToSingle_Internal_Static_Exception_String_byref_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666061);
			XmlConvert.NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666062);
			XmlConvert.NativeMethodInfoPtr_TryToDouble_Internal_Static_Exception_String_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666063);
			XmlConvert.NativeMethodInfoPtr_ToXPathDouble_Internal_Static_Double_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666064);
			XmlConvert.NativeMethodInfoPtr_ToTimeSpan_Public_Static_TimeSpan_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666065);
			XmlConvert.NativeMethodInfoPtr_TryToTimeSpan_Internal_Static_Exception_String_byref_TimeSpan_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666066);
			XmlConvert.NativeMethodInfoPtr_get_AllDateTimeFormats_Private_Static_get_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666067);
			XmlConvert.NativeMethodInfoPtr_CreateAllDateTimeFormats_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666068);
			XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666069);
			XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666070);
			XmlConvert.NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_XmlDateTimeSerializationMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666071);
			XmlConvert.NativeMethodInfoPtr_ToDateTimeOffset_Public_Static_DateTimeOffset_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666072);
			XmlConvert.NativeMethodInfoPtr_ToGuid_Public_Static_Guid_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666073);
			XmlConvert.NativeMethodInfoPtr_TryToGuid_Internal_Static_Exception_String_byref_Guid_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666074);
			XmlConvert.NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666075);
			XmlConvert.NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666076);
			XmlConvert.NativeMethodInfoPtr_ToUri_Internal_Static_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666077);
			XmlConvert.NativeMethodInfoPtr_TryToUri_Internal_Static_Exception_String_byref_Uri_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666078);
			XmlConvert.NativeMethodInfoPtr_StrEqual_Internal_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666079);
			XmlConvert.NativeMethodInfoPtr_TrimString_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666080);
			XmlConvert.NativeMethodInfoPtr_TrimStringStart_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666081);
			XmlConvert.NativeMethodInfoPtr_TrimStringEnd_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666082);
			XmlConvert.NativeMethodInfoPtr_SplitString_Internal_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666083);
			XmlConvert.NativeMethodInfoPtr_IsNegativeZero_Internal_Static_Boolean_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666084);
			XmlConvert.NativeMethodInfoPtr_DoubleToInt64Bits_Private_Static_Int64_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666085);
			XmlConvert.NativeMethodInfoPtr_VerifyCharData_Internal_Static_Void_String_ExceptionType_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666086);
			XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_ExceptionType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666087);
			XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_String_ExceptionType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666088);
			XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666089);
			XmlConvert.NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666090);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666091);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666092);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666093);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666094);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666095);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666096);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_String_Int32_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666097);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666098);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666099);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidNameCharException_Internal_Static_Exception_String_Int32_ExceptionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666100);
			XmlConvert.NativeMethodInfoPtr_CreateInvalidNameArgumentException_Internal_Static_ArgumentException_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlConvert>.NativeClassPtr, 100666101);
		}

		// Token: 0x060012EC RID: 4844 RVA: 0x000021EC File Offset: 0x000003EC
		public XmlConvert(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0006BBDC File Offset: 0x00069DDC
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x0006BC1F File Offset: 0x00069E1F
		public unsafe static XmlCharType xmlCharType
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_xmlCharType, intPtr);
				return new XmlCharType(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_xmlCharType, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0006BC3C File Offset: 0x00069E3C
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x0006BC67 File Offset: 0x00069E67
		public unsafe static Il2CppStructArray<char> crt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_crt, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_crt, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0006BC7C File Offset: 0x00069E7C
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x0006BC9A File Offset: 0x00069E9A
		public unsafe static int c_EncodedCharLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_c_EncodedCharLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_c_EncodedCharLength, (void*)(&value));
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0006BCAC File Offset: 0x00069EAC
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x0006BCD7 File Offset: 0x00069ED7
		public unsafe static Regex c_EncodeCharPattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_c_EncodeCharPattern, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_c_EncodeCharPattern, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0006BCEC File Offset: 0x00069EEC
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0006BD17 File Offset: 0x00069F17
		public unsafe static Regex c_DecodeCharPattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_c_DecodeCharPattern, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_c_DecodeCharPattern, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0006BD2C File Offset: 0x00069F2C
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0006BD57 File Offset: 0x00069F57
		public unsafe static Il2CppStringArray s_allDateTimeFormats
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_s_allDateTimeFormats, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_s_allDateTimeFormats, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0006BD6C File Offset: 0x00069F6C
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0006BD97 File Offset: 0x00069F97
		public unsafe static Il2CppStructArray<char> WhitespaceChars
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlConvert.NativeFieldInfoPtr_WhitespaceChars, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlConvert.NativeFieldInfoPtr_WhitespaceChars, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FE7 RID: 4071
		private static readonly IntPtr NativeFieldInfoPtr_xmlCharType;

		// Token: 0x04000FE8 RID: 4072
		private static readonly IntPtr NativeFieldInfoPtr_crt;

		// Token: 0x04000FE9 RID: 4073
		private static readonly IntPtr NativeFieldInfoPtr_c_EncodedCharLength;

		// Token: 0x04000FEA RID: 4074
		private static readonly IntPtr NativeFieldInfoPtr_c_EncodeCharPattern;

		// Token: 0x04000FEB RID: 4075
		private static readonly IntPtr NativeFieldInfoPtr_c_DecodeCharPattern;

		// Token: 0x04000FEC RID: 4076
		private static readonly IntPtr NativeFieldInfoPtr_s_allDateTimeFormats;

		// Token: 0x04000FED RID: 4077
		private static readonly IntPtr NativeFieldInfoPtr_WhitespaceChars;

		// Token: 0x04000FEE RID: 4078
		private static readonly IntPtr NativeMethodInfoPtr_EncodeName_Public_Static_String_String_0;

		// Token: 0x04000FEF RID: 4079
		private static readonly IntPtr NativeMethodInfoPtr_EncodeLocalName_Public_Static_String_String_0;

		// Token: 0x04000FF0 RID: 4080
		private static readonly IntPtr NativeMethodInfoPtr_DecodeName_Public_Static_String_String_0;

		// Token: 0x04000FF1 RID: 4081
		private static readonly IntPtr NativeMethodInfoPtr_EncodeName_Private_Static_String_String_Boolean_Boolean_0;

		// Token: 0x04000FF2 RID: 4082
		private static readonly IntPtr NativeMethodInfoPtr_FromHex_Private_Static_Int32_Char_0;

		// Token: 0x04000FF3 RID: 4083
		private static readonly IntPtr NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_0;

		// Token: 0x04000FF4 RID: 4084
		private static readonly IntPtr NativeMethodInfoPtr_FromBinHexString_Internal_Static_Il2CppStructArray_1_Byte_String_Boolean_0;

		// Token: 0x04000FF5 RID: 4085
		private static readonly IntPtr NativeMethodInfoPtr_ToBinHexString_Internal_Static_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FF6 RID: 4086
		private static readonly IntPtr NativeMethodInfoPtr_VerifyName_Public_Static_String_String_0;

		// Token: 0x04000FF7 RID: 4087
		private static readonly IntPtr NativeMethodInfoPtr_TryVerifyName_Internal_Static_Exception_String_0;

		// Token: 0x04000FF8 RID: 4088
		private static readonly IntPtr NativeMethodInfoPtr_VerifyQName_Internal_Static_String_String_ExceptionType_0;

		// Token: 0x04000FF9 RID: 4089
		private static readonly IntPtr NativeMethodInfoPtr_VerifyNCName_Public_Static_String_String_0;

		// Token: 0x04000FFA RID: 4090
		private static readonly IntPtr NativeMethodInfoPtr_VerifyNCName_Internal_Static_String_String_ExceptionType_0;

		// Token: 0x04000FFB RID: 4091
		private static readonly IntPtr NativeMethodInfoPtr_TryVerifyNCName_Internal_Static_Exception_String_0;

		// Token: 0x04000FFC RID: 4092
		private static readonly IntPtr NativeMethodInfoPtr_VerifyTOKEN_Public_Static_String_String_0;

		// Token: 0x04000FFD RID: 4093
		private static readonly IntPtr NativeMethodInfoPtr_TryVerifyTOKEN_Internal_Static_Exception_String_0;

		// Token: 0x04000FFE RID: 4094
		private static readonly IntPtr NativeMethodInfoPtr_TryVerifyNMTOKEN_Internal_Static_Exception_String_0;

		// Token: 0x04000FFF RID: 4095
		private static readonly IntPtr NativeMethodInfoPtr_TryVerifyNormalizedString_Internal_Static_Exception_String_0;

		// Token: 0x04001000 RID: 4096
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Boolean_0;

		// Token: 0x04001001 RID: 4097
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Char_0;

		// Token: 0x04001002 RID: 4098
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Decimal_0;

		// Token: 0x04001003 RID: 4099
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_SByte_0;

		// Token: 0x04001004 RID: 4100
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int16_0;

		// Token: 0x04001005 RID: 4101
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int32_0;

		// Token: 0x04001006 RID: 4102
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Int64_0;

		// Token: 0x04001007 RID: 4103
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Byte_0;

		// Token: 0x04001008 RID: 4104
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_UInt16_0;

		// Token: 0x04001009 RID: 4105
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_UInt32_0;

		// Token: 0x0400100A RID: 4106
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_UInt64_0;

		// Token: 0x0400100B RID: 4107
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Single_0;

		// Token: 0x0400100C RID: 4108
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Double_0;

		// Token: 0x0400100D RID: 4109
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_TimeSpan_0;

		// Token: 0x0400100E RID: 4110
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_String_0;

		// Token: 0x0400100F RID: 4111
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_DateTime_XmlDateTimeSerializationMode_0;

		// Token: 0x04001010 RID: 4112
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_DateTimeOffset_0;

		// Token: 0x04001011 RID: 4113
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Static_String_Guid_0;

		// Token: 0x04001012 RID: 4114
		private static readonly IntPtr NativeMethodInfoPtr_ToBoolean_Public_Static_Boolean_String_0;

		// Token: 0x04001013 RID: 4115
		private static readonly IntPtr NativeMethodInfoPtr_TryToBoolean_Internal_Static_Exception_String_byref_Boolean_0;

		// Token: 0x04001014 RID: 4116
		private static readonly IntPtr NativeMethodInfoPtr_ToChar_Public_Static_Char_String_0;

		// Token: 0x04001015 RID: 4117
		private static readonly IntPtr NativeMethodInfoPtr_TryToChar_Internal_Static_Exception_String_byref_Char_0;

		// Token: 0x04001016 RID: 4118
		private static readonly IntPtr NativeMethodInfoPtr_ToDecimal_Public_Static_Decimal_String_0;

		// Token: 0x04001017 RID: 4119
		private static readonly IntPtr NativeMethodInfoPtr_TryToDecimal_Internal_Static_Exception_String_byref_Decimal_0;

		// Token: 0x04001018 RID: 4120
		private static readonly IntPtr NativeMethodInfoPtr_ToInteger_Internal_Static_Decimal_String_0;

		// Token: 0x04001019 RID: 4121
		private static readonly IntPtr NativeMethodInfoPtr_TryToInteger_Internal_Static_Exception_String_byref_Decimal_0;

		// Token: 0x0400101A RID: 4122
		private static readonly IntPtr NativeMethodInfoPtr_ToSByte_Public_Static_SByte_String_0;

		// Token: 0x0400101B RID: 4123
		private static readonly IntPtr NativeMethodInfoPtr_TryToSByte_Internal_Static_Exception_String_byref_SByte_0;

		// Token: 0x0400101C RID: 4124
		private static readonly IntPtr NativeMethodInfoPtr_ToInt16_Public_Static_Int16_String_0;

		// Token: 0x0400101D RID: 4125
		private static readonly IntPtr NativeMethodInfoPtr_TryToInt16_Internal_Static_Exception_String_byref_Int16_0;

		// Token: 0x0400101E RID: 4126
		private static readonly IntPtr NativeMethodInfoPtr_ToInt32_Public_Static_Int32_String_0;

		// Token: 0x0400101F RID: 4127
		private static readonly IntPtr NativeMethodInfoPtr_TryToInt32_Internal_Static_Exception_String_byref_Int32_0;

		// Token: 0x04001020 RID: 4128
		private static readonly IntPtr NativeMethodInfoPtr_ToInt64_Public_Static_Int64_String_0;

		// Token: 0x04001021 RID: 4129
		private static readonly IntPtr NativeMethodInfoPtr_TryToInt64_Internal_Static_Exception_String_byref_Int64_0;

		// Token: 0x04001022 RID: 4130
		private static readonly IntPtr NativeMethodInfoPtr_ToByte_Public_Static_Byte_String_0;

		// Token: 0x04001023 RID: 4131
		private static readonly IntPtr NativeMethodInfoPtr_TryToByte_Internal_Static_Exception_String_byref_Byte_0;

		// Token: 0x04001024 RID: 4132
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt16_Public_Static_UInt16_String_0;

		// Token: 0x04001025 RID: 4133
		private static readonly IntPtr NativeMethodInfoPtr_TryToUInt16_Internal_Static_Exception_String_byref_UInt16_0;

		// Token: 0x04001026 RID: 4134
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt32_Public_Static_UInt32_String_0;

		// Token: 0x04001027 RID: 4135
		private static readonly IntPtr NativeMethodInfoPtr_TryToUInt32_Internal_Static_Exception_String_byref_UInt32_0;

		// Token: 0x04001028 RID: 4136
		private static readonly IntPtr NativeMethodInfoPtr_ToUInt64_Public_Static_UInt64_String_0;

		// Token: 0x04001029 RID: 4137
		private static readonly IntPtr NativeMethodInfoPtr_TryToUInt64_Internal_Static_Exception_String_byref_UInt64_0;

		// Token: 0x0400102A RID: 4138
		private static readonly IntPtr NativeMethodInfoPtr_ToSingle_Public_Static_Single_String_0;

		// Token: 0x0400102B RID: 4139
		private static readonly IntPtr NativeMethodInfoPtr_TryToSingle_Internal_Static_Exception_String_byref_Single_0;

		// Token: 0x0400102C RID: 4140
		private static readonly IntPtr NativeMethodInfoPtr_ToDouble_Public_Static_Double_String_0;

		// Token: 0x0400102D RID: 4141
		private static readonly IntPtr NativeMethodInfoPtr_TryToDouble_Internal_Static_Exception_String_byref_Double_0;

		// Token: 0x0400102E RID: 4142
		private static readonly IntPtr NativeMethodInfoPtr_ToXPathDouble_Internal_Static_Double_Object_0;

		// Token: 0x0400102F RID: 4143
		private static readonly IntPtr NativeMethodInfoPtr_ToTimeSpan_Public_Static_TimeSpan_String_0;

		// Token: 0x04001030 RID: 4144
		private static readonly IntPtr NativeMethodInfoPtr_TryToTimeSpan_Internal_Static_Exception_String_byref_TimeSpan_0;

		// Token: 0x04001031 RID: 4145
		private static readonly IntPtr NativeMethodInfoPtr_get_AllDateTimeFormats_Private_Static_get_Il2CppStringArray_0;

		// Token: 0x04001032 RID: 4146
		private static readonly IntPtr NativeMethodInfoPtr_CreateAllDateTimeFormats_Private_Static_Void_0;

		// Token: 0x04001033 RID: 4147
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_0;

		// Token: 0x04001034 RID: 4148
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_Il2CppStringArray_0;

		// Token: 0x04001035 RID: 4149
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTime_Public_Static_DateTime_String_XmlDateTimeSerializationMode_0;

		// Token: 0x04001036 RID: 4150
		private static readonly IntPtr NativeMethodInfoPtr_ToDateTimeOffset_Public_Static_DateTimeOffset_String_0;

		// Token: 0x04001037 RID: 4151
		private static readonly IntPtr NativeMethodInfoPtr_ToGuid_Public_Static_Guid_String_0;

		// Token: 0x04001038 RID: 4152
		private static readonly IntPtr NativeMethodInfoPtr_TryToGuid_Internal_Static_Exception_String_byref_Guid_0;

		// Token: 0x04001039 RID: 4153
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToLocalTime_Private_Static_DateTime_DateTime_0;

		// Token: 0x0400103A RID: 4154
		private static readonly IntPtr NativeMethodInfoPtr_SwitchToUtcTime_Private_Static_DateTime_DateTime_0;

		// Token: 0x0400103B RID: 4155
		private static readonly IntPtr NativeMethodInfoPtr_ToUri_Internal_Static_Uri_String_0;

		// Token: 0x0400103C RID: 4156
		private static readonly IntPtr NativeMethodInfoPtr_TryToUri_Internal_Static_Exception_String_byref_Uri_0;

		// Token: 0x0400103D RID: 4157
		private static readonly IntPtr NativeMethodInfoPtr_StrEqual_Internal_Static_Boolean_Il2CppStructArray_1_Char_Int32_Int32_String_0;

		// Token: 0x0400103E RID: 4158
		private static readonly IntPtr NativeMethodInfoPtr_TrimString_Internal_Static_String_String_0;

		// Token: 0x0400103F RID: 4159
		private static readonly IntPtr NativeMethodInfoPtr_TrimStringStart_Internal_Static_String_String_0;

		// Token: 0x04001040 RID: 4160
		private static readonly IntPtr NativeMethodInfoPtr_TrimStringEnd_Internal_Static_String_String_0;

		// Token: 0x04001041 RID: 4161
		private static readonly IntPtr NativeMethodInfoPtr_SplitString_Internal_Static_Il2CppStringArray_String_0;

		// Token: 0x04001042 RID: 4162
		private static readonly IntPtr NativeMethodInfoPtr_IsNegativeZero_Internal_Static_Boolean_Double_0;

		// Token: 0x04001043 RID: 4163
		private static readonly IntPtr NativeMethodInfoPtr_DoubleToInt64Bits_Private_Static_Int64_Double_0;

		// Token: 0x04001044 RID: 4164
		private static readonly IntPtr NativeMethodInfoPtr_VerifyCharData_Internal_Static_Void_String_ExceptionType_ExceptionType_0;

		// Token: 0x04001045 RID: 4165
		private static readonly IntPtr NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_ExceptionType_Int32_Int32_0;

		// Token: 0x04001046 RID: 4166
		private static readonly IntPtr NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_String_ExceptionType_Int32_Int32_0;

		// Token: 0x04001047 RID: 4167
		private static readonly IntPtr NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_0;

		// Token: 0x04001048 RID: 4168
		private static readonly IntPtr NativeMethodInfoPtr_CreateException_Internal_Static_Exception_String_Il2CppStringArray_ExceptionType_Int32_Int32_0;

		// Token: 0x04001049 RID: 4169
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_0;

		// Token: 0x0400104A RID: 4170
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_0;

		// Token: 0x0400104B RID: 4171
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidSurrogatePairException_Internal_Static_Exception_Char_Char_ExceptionType_Int32_Int32_0;

		// Token: 0x0400104C RID: 4172
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_0;

		// Token: 0x0400104D RID: 4173
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_0;

		// Token: 0x0400104E RID: 4174
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidHighSurrogateCharException_Internal_Static_Exception_Char_ExceptionType_Int32_Int32_0;

		// Token: 0x0400104F RID: 4175
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_String_Int32_ExceptionType_0;

		// Token: 0x04001050 RID: 4176
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_0;

		// Token: 0x04001051 RID: 4177
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidCharException_Internal_Static_Exception_Char_Char_ExceptionType_0;

		// Token: 0x04001052 RID: 4178
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidNameCharException_Internal_Static_Exception_String_Int32_ExceptionType_0;

		// Token: 0x04001053 RID: 4179
		private static readonly IntPtr NativeMethodInfoPtr_CreateInvalidNameArgumentException_Internal_Static_ArgumentException_String_String_0;
	}
}
