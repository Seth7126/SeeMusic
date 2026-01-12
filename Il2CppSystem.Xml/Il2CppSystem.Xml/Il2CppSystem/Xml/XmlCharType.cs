using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Xml
{
	// Token: 0x020000C4 RID: 196
	public sealed class XmlCharType : ValueType
	{
		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x00067BA8 File Offset: 0x00065DA8
		public unsafe static Object StaticLock
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510256, XrefRangeEnd = 510265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_get_StaticLock_Private_Static_get_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600125D RID: 4701 RVA: 0x00067BF0 File Offset: 0x00065DF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510338, RefRangeEnd = 510340, XrefRangeStart = 510265, XrefRangeEnd = 510338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitInstance()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_InitInstance_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600125E RID: 4702 RVA: 0x00067C24 File Offset: 0x00065E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510340, XrefRangeEnd = 510343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetProperties(Il2CppStructArray<byte> chProps, string ranges, byte value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(chProps);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ranges);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_SetProperties_Private_Static_Void_Il2CppStructArray_1_Byte_String_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x00067C9C File Offset: 0x00065E9C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlCharType(Il2CppStructArray<byte> charProperties)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(charProperties);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001260 RID: 4704 RVA: 0x00067D04 File Offset: 0x00065F04
		public unsafe static XmlCharType Instance
		{
			[CallerCount(26)]
			[CachedScanResults(RefRangeStart = 510350, RefRangeEnd = 510376, XrefRangeStart = 510343, XrefRangeEnd = 510350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_get_Instance_Public_Static_get_XmlCharType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new XmlCharType(intPtr);
			}
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00067D40 File Offset: 0x00065F40
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 510376, RefRangeEnd = 510388, XrefRangeStart = 510376, XrefRangeEnd = 510376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsWhiteSpace(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsWhiteSpace_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x00067DA8 File Offset: 0x00065FA8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 510388, RefRangeEnd = 510392, XrefRangeStart = 510388, XrefRangeEnd = 510388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNCNameSingleChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsNCNameSingleChar_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x00067E10 File Offset: 0x00066010
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510392, RefRangeEnd = 510394, XrefRangeStart = 510392, XrefRangeEnd = 510392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsStartNCNameSingleChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsStartNCNameSingleChar_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x00067E78 File Offset: 0x00066078
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510394, RefRangeEnd = 510396, XrefRangeStart = 510394, XrefRangeEnd = 510394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNameSingleChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsNameSingleChar_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00067EE0 File Offset: 0x000660E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510396, RefRangeEnd = 510398, XrefRangeStart = 510396, XrefRangeEnd = 510396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCharData(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsCharData_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00067F48 File Offset: 0x00066148
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510399, RefRangeEnd = 510400, XrefRangeStart = 510398, XrefRangeEnd = 510399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPubidChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsPubidChar_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00067FB0 File Offset: 0x000661B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 510400, RefRangeEnd = 510402, XrefRangeStart = 510400, XrefRangeEnd = 510400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTextChar(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsTextChar_Internal_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x00068018 File Offset: 0x00066218
		[CallerCount(0)]
		public unsafe bool IsLetter(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsLetter_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00068080 File Offset: 0x00066280
		[CallerCount(0)]
		public unsafe bool IsNCNameCharXml4e(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsNCNameCharXml4e_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x000680E8 File Offset: 0x000662E8
		[CallerCount(0)]
		public unsafe bool IsStartNCNameCharXml4e(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsStartNCNameCharXml4e_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126B RID: 4715 RVA: 0x00068150 File Offset: 0x00066350
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510402, RefRangeEnd = 510403, XrefRangeStart = 510402, XrefRangeEnd = 510402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNameCharXml4e(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsNameCharXml4e_Public_Boolean_Char_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126C RID: 4716 RVA: 0x000681B8 File Offset: 0x000663B8
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 510403, RefRangeEnd = 510415, XrefRangeStart = 510403, XrefRangeEnd = 510403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDigit(char ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsDigit_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126D RID: 4717 RVA: 0x0006820C File Offset: 0x0006640C
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 510415, RefRangeEnd = 510433, XrefRangeStart = 510415, XrefRangeEnd = 510415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHighSurrogate(int ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsHighSurrogate_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x00068260 File Offset: 0x00066460
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 510433, RefRangeEnd = 510453, XrefRangeStart = 510433, XrefRangeEnd = 510433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsLowSurrogate(int ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsLowSurrogate_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600126F RID: 4719 RVA: 0x000682B4 File Offset: 0x000664B4
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 510453, RefRangeEnd = 510469, XrefRangeStart = 510453, XrefRangeEnd = 510453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSurrogate(int ch)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsSurrogate_Internal_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001270 RID: 4720 RVA: 0x00068308 File Offset: 0x00066508
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 510469, RefRangeEnd = 510475, XrefRangeStart = 510469, XrefRangeEnd = 510469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CombineSurrogateChar(int lowChar, int highChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lowChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref highChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_CombineSurrogateChar_Internal_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001271 RID: 4721 RVA: 0x00068370 File Offset: 0x00066570
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 510475, RefRangeEnd = 510476, XrefRangeStart = 510475, XrefRangeEnd = 510475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SplitSurrogateChar(int combinedChar, out char lowChar, out char highChar)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref combinedChar;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lowChar;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &highChar;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_SplitSurrogateChar_Internal_Static_Void_Int32_byref_Char_byref_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x000683E0 File Offset: 0x000665E0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 510478, RefRangeEnd = 510489, XrefRangeStart = 510476, XrefRangeEnd = 510478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOnlyWhitespace(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsOnlyWhitespace_Internal_Boolean_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0006844C File Offset: 0x0006664C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 510489, XrefRangeEnd = 510492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IsOnlyWhitespaceWithPos(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsOnlyWhitespaceWithPos_Internal_Int32_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x000684B8 File Offset: 0x000666B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510497, RefRangeEnd = 510500, XrefRangeStart = 510492, XrefRangeEnd = 510497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IsOnlyCharData(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsOnlyCharData_Internal_Int32_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x00068524 File Offset: 0x00066724
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510501, RefRangeEnd = 510504, XrefRangeStart = 510500, XrefRangeEnd = 510501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOnlyDigits(string str, int startPos, int len)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsOnlyDigits_Internal_Static_Boolean_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x000685A4 File Offset: 0x000667A4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 510507, RefRangeEnd = 510510, XrefRangeStart = 510504, XrefRangeEnd = 510507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IsPublicId(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_IsPublicId_Internal_Int32_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001277 RID: 4727 RVA: 0x00068610 File Offset: 0x00066810
		[CallerCount(0)]
		public unsafe static bool InRange(int value, int start, int end)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(XmlCharType.NativeMethodInfoPtr_InRange_Private_Static_Boolean_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001278 RID: 4728 RVA: 0x0006868C File Offset: 0x0006688C
		// Note: this type is marked as 'beforefieldinit'.
		static XmlCharType()
		{
			Il2CppClassPointerStore<XmlCharType>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System.Xml", "XmlCharType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr);
			XmlCharType.NativeFieldInfoPtr_s_Lock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, "s_Lock");
			XmlCharType.NativeFieldInfoPtr_s_CharProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, "s_CharProperties");
			XmlCharType.NativeFieldInfoPtr_charProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, "charProperties");
			XmlCharType.NativeMethodInfoPtr_get_StaticLock_Private_Static_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665970);
			XmlCharType.NativeMethodInfoPtr_InitInstance_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665971);
			XmlCharType.NativeMethodInfoPtr_SetProperties_Private_Static_Void_Il2CppStructArray_1_Byte_String_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665972);
			XmlCharType.NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665973);
			XmlCharType.NativeMethodInfoPtr_get_Instance_Public_Static_get_XmlCharType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665974);
			XmlCharType.NativeMethodInfoPtr_IsWhiteSpace_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665975);
			XmlCharType.NativeMethodInfoPtr_IsNCNameSingleChar_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665976);
			XmlCharType.NativeMethodInfoPtr_IsStartNCNameSingleChar_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665977);
			XmlCharType.NativeMethodInfoPtr_IsNameSingleChar_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665978);
			XmlCharType.NativeMethodInfoPtr_IsCharData_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665979);
			XmlCharType.NativeMethodInfoPtr_IsPubidChar_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665980);
			XmlCharType.NativeMethodInfoPtr_IsTextChar_Internal_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665981);
			XmlCharType.NativeMethodInfoPtr_IsLetter_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665982);
			XmlCharType.NativeMethodInfoPtr_IsNCNameCharXml4e_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665983);
			XmlCharType.NativeMethodInfoPtr_IsStartNCNameCharXml4e_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665984);
			XmlCharType.NativeMethodInfoPtr_IsNameCharXml4e_Public_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665985);
			XmlCharType.NativeMethodInfoPtr_IsDigit_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665986);
			XmlCharType.NativeMethodInfoPtr_IsHighSurrogate_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665987);
			XmlCharType.NativeMethodInfoPtr_IsLowSurrogate_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665988);
			XmlCharType.NativeMethodInfoPtr_IsSurrogate_Internal_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665989);
			XmlCharType.NativeMethodInfoPtr_CombineSurrogateChar_Internal_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665990);
			XmlCharType.NativeMethodInfoPtr_SplitSurrogateChar_Internal_Static_Void_Int32_byref_Char_byref_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665991);
			XmlCharType.NativeMethodInfoPtr_IsOnlyWhitespace_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665992);
			XmlCharType.NativeMethodInfoPtr_IsOnlyWhitespaceWithPos_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665993);
			XmlCharType.NativeMethodInfoPtr_IsOnlyCharData_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665994);
			XmlCharType.NativeMethodInfoPtr_IsOnlyDigits_Internal_Static_Boolean_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665995);
			XmlCharType.NativeMethodInfoPtr_IsPublicId_Internal_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665996);
			XmlCharType.NativeMethodInfoPtr_InRange_Private_Static_Boolean_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr, 100665997);
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x0000A113 File Offset: 0x00008313
		public XmlCharType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x00068928 File Offset: 0x00066B28
		public XmlCharType()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XmlCharType>.NativeClassPtr))
		{
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0006893C File Offset: 0x00066B3C
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x00068967 File Offset: 0x00066B67
		public unsafe static Object s_Lock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlCharType.NativeFieldInfoPtr_s_Lock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlCharType.NativeFieldInfoPtr_s_Lock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x0006897C File Offset: 0x00066B7C
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x000689A7 File Offset: 0x00066BA7
		public unsafe static Il2CppStructArray<byte> s_CharProperties
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(XmlCharType.NativeFieldInfoPtr_s_CharProperties, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(XmlCharType.NativeFieldInfoPtr_s_CharProperties, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x000689BC File Offset: 0x00066BBC
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x000689F0 File Offset: 0x00066BF0
		public unsafe Il2CppStructArray<byte> charProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlCharType.NativeFieldInfoPtr_charProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XmlCharType.NativeFieldInfoPtr_charProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000FBE RID: 4030
		private static readonly IntPtr NativeFieldInfoPtr_s_Lock;

		// Token: 0x04000FBF RID: 4031
		private static readonly IntPtr NativeFieldInfoPtr_s_CharProperties;

		// Token: 0x04000FC0 RID: 4032
		private static readonly IntPtr NativeFieldInfoPtr_charProperties;

		// Token: 0x04000FC1 RID: 4033
		private static readonly IntPtr NativeMethodInfoPtr_get_StaticLock_Private_Static_get_Object_0;

		// Token: 0x04000FC2 RID: 4034
		private static readonly IntPtr NativeMethodInfoPtr_InitInstance_Private_Static_Void_0;

		// Token: 0x04000FC3 RID: 4035
		private static readonly IntPtr NativeMethodInfoPtr_SetProperties_Private_Static_Void_Il2CppStructArray_1_Byte_String_Byte_0;

		// Token: 0x04000FC4 RID: 4036
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000FC5 RID: 4037
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_XmlCharType_0;

		// Token: 0x04000FC6 RID: 4038
		private static readonly IntPtr NativeMethodInfoPtr_IsWhiteSpace_Public_Boolean_Char_0;

		// Token: 0x04000FC7 RID: 4039
		private static readonly IntPtr NativeMethodInfoPtr_IsNCNameSingleChar_Public_Boolean_Char_0;

		// Token: 0x04000FC8 RID: 4040
		private static readonly IntPtr NativeMethodInfoPtr_IsStartNCNameSingleChar_Public_Boolean_Char_0;

		// Token: 0x04000FC9 RID: 4041
		private static readonly IntPtr NativeMethodInfoPtr_IsNameSingleChar_Public_Boolean_Char_0;

		// Token: 0x04000FCA RID: 4042
		private static readonly IntPtr NativeMethodInfoPtr_IsCharData_Public_Boolean_Char_0;

		// Token: 0x04000FCB RID: 4043
		private static readonly IntPtr NativeMethodInfoPtr_IsPubidChar_Public_Boolean_Char_0;

		// Token: 0x04000FCC RID: 4044
		private static readonly IntPtr NativeMethodInfoPtr_IsTextChar_Internal_Boolean_Char_0;

		// Token: 0x04000FCD RID: 4045
		private static readonly IntPtr NativeMethodInfoPtr_IsLetter_Public_Boolean_Char_0;

		// Token: 0x04000FCE RID: 4046
		private static readonly IntPtr NativeMethodInfoPtr_IsNCNameCharXml4e_Public_Boolean_Char_0;

		// Token: 0x04000FCF RID: 4047
		private static readonly IntPtr NativeMethodInfoPtr_IsStartNCNameCharXml4e_Public_Boolean_Char_0;

		// Token: 0x04000FD0 RID: 4048
		private static readonly IntPtr NativeMethodInfoPtr_IsNameCharXml4e_Public_Boolean_Char_0;

		// Token: 0x04000FD1 RID: 4049
		private static readonly IntPtr NativeMethodInfoPtr_IsDigit_Public_Static_Boolean_Char_0;

		// Token: 0x04000FD2 RID: 4050
		private static readonly IntPtr NativeMethodInfoPtr_IsHighSurrogate_Internal_Static_Boolean_Int32_0;

		// Token: 0x04000FD3 RID: 4051
		private static readonly IntPtr NativeMethodInfoPtr_IsLowSurrogate_Internal_Static_Boolean_Int32_0;

		// Token: 0x04000FD4 RID: 4052
		private static readonly IntPtr NativeMethodInfoPtr_IsSurrogate_Internal_Static_Boolean_Int32_0;

		// Token: 0x04000FD5 RID: 4053
		private static readonly IntPtr NativeMethodInfoPtr_CombineSurrogateChar_Internal_Static_Int32_Int32_Int32_0;

		// Token: 0x04000FD6 RID: 4054
		private static readonly IntPtr NativeMethodInfoPtr_SplitSurrogateChar_Internal_Static_Void_Int32_byref_Char_byref_Char_0;

		// Token: 0x04000FD7 RID: 4055
		private static readonly IntPtr NativeMethodInfoPtr_IsOnlyWhitespace_Internal_Boolean_String_0;

		// Token: 0x04000FD8 RID: 4056
		private static readonly IntPtr NativeMethodInfoPtr_IsOnlyWhitespaceWithPos_Internal_Int32_String_0;

		// Token: 0x04000FD9 RID: 4057
		private static readonly IntPtr NativeMethodInfoPtr_IsOnlyCharData_Internal_Int32_String_0;

		// Token: 0x04000FDA RID: 4058
		private static readonly IntPtr NativeMethodInfoPtr_IsOnlyDigits_Internal_Static_Boolean_String_Int32_Int32_0;

		// Token: 0x04000FDB RID: 4059
		private static readonly IntPtr NativeMethodInfoPtr_IsPublicId_Internal_Int32_String_0;

		// Token: 0x04000FDC RID: 4060
		private static readonly IntPtr NativeMethodInfoPtr_InRange_Private_Static_Boolean_Int32_Int32_Int32_0;
	}
}
