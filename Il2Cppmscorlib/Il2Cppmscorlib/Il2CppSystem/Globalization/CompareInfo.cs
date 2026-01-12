using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Globalization
{
	// Token: 0x0200065C RID: 1628
	[Serializable]
	public class CompareInfo : Object
	{
		// Token: 0x06004C4D RID: 19533 RVA: 0x0019E7C8 File Offset: 0x0019C9C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347641, XrefRangeEnd = 1347647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InvariantIndexOf(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InvariantIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x0019E874 File Offset: 0x0019CA74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347653, RefRangeEnd = 1347654, XrefRangeStart = 1347647, XrefRangeEnd = 1347653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InvariantLastIndexOf(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InvariantLastIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x0019E920 File Offset: 0x0019CB20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347655, RefRangeEnd = 1347657, XrefRangeStart = 1347654, XrefRangeEnd = 1347655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int InvariantFindString(char* source, int sourceCount, char* value, int valueCount, bool ignoreCase, bool start)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sourceCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueCount;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InvariantFindString_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_Boolean_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x0019E9DC File Offset: 0x0019CBDC
		[CallerCount(0)]
		public unsafe static char InvariantToUpper(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InvariantToUpper_Private_Static_Char_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C51 RID: 19537 RVA: 0x0019EA30 File Offset: 0x0019CC30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347678, RefRangeEnd = 1347679, XrefRangeStart = 1347657, XrefRangeEnd = 1347678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey InvariantCreateSortKey(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InvariantCreateSortKey_Private_SortKey_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06004C52 RID: 19538 RVA: 0x0019EAB0 File Offset: 0x0019CCB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347683, RefRangeEnd = 1347684, XrefRangeStart = 1347679, XrefRangeEnd = 1347683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompareInfo(CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C53 RID: 19539 RVA: 0x0019EB14 File Offset: 0x0019CD14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347684, XrefRangeEnd = 1347696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CompareInfo GetCompareInfo(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_GetCompareInfo_Public_Static_CompareInfo_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06004C54 RID: 19540 RVA: 0x0019EB74 File Offset: 0x0019CD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C55 RID: 19541 RVA: 0x0019EBD4 File Offset: 0x0019CDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347696, XrefRangeEnd = 1347697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void System_Runtime_Serialization_IDeserializationCallback_OnDeserialization(Object sender)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sender);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C56 RID: 19542 RVA: 0x0019EC30 File Offset: 0x0019CE30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C57 RID: 19543 RVA: 0x0019EC90 File Offset: 0x0019CE90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347706, RefRangeEnd = 1347708, XrefRangeStart = 1347697, XrefRangeEnd = 1347706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C58 RID: 19544 RVA: 0x0019ECD4 File Offset: 0x0019CED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347708, XrefRangeEnd = 1347712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSerializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06004C59 RID: 19545 RVA: 0x0019ED34 File Offset: 0x0019CF34
		public unsafe virtual string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347712, XrefRangeEnd = 1347718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06004C5A RID: 19546 RVA: 0x0019ED8C File Offset: 0x0019CF8C
		[CallerCount(0)]
		public unsafe virtual int Compare(string string1, string string2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(string1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C5B RID: 19547 RVA: 0x0019EE18 File Offset: 0x0019D018
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347718, XrefRangeEnd = 1347738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(string string1, string string2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(string1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C5C RID: 19548 RVA: 0x0019EEB8 File Offset: 0x0019D0B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1347779, RefRangeEnd = 1347782, XrefRangeStart = 1347738, XrefRangeEnd = 1347779, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(ReadOnlySpan<char> string1, string string2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_Compare_Internal_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C5D RID: 19549 RVA: 0x0019EF50 File Offset: 0x0019D150
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347794, RefRangeEnd = 1347796, XrefRangeStart = 1347782, XrefRangeEnd = 1347794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareOptionIgnoreCase(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string2));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareOptionIgnoreCase_Internal_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C5E RID: 19550 RVA: 0x0019EFDC File Offset: 0x0019D1DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347796, XrefRangeEnd = 1347809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int Compare(string string1, int offset1, int length1, string string2, int offset2, int length2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(string1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C5F RID: 19551 RVA: 0x0019F0C8 File Offset: 0x0019D2C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1347823, RefRangeEnd = 1347824, XrefRangeStart = 1347809, XrefRangeEnd = 1347823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinalIgnoreCase(string strA, int indexA, int lengthA, string strB, int indexB, int lengthB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(strA);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexA;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthA;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(strB);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexB;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lengthB;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_String_Int32_Int32_String_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C60 RID: 19552 RVA: 0x0019F184 File Offset: 0x0019D384
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1347850, RefRangeEnd = 1347861, XrefRangeStart = 1347824, XrefRangeEnd = 1347850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareOrdinalIgnoreCase(ReadOnlySpan<char> strA, ReadOnlySpan<char> strB)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(strA));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(strB));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C61 RID: 19553 RVA: 0x0019F200 File Offset: 0x0019D400
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347861, XrefRangeEnd = 1347868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPrefix(string source, string prefix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_IsPrefix_Public_Virtual_New_Boolean_String_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C62 RID: 19554 RVA: 0x0019F2A0 File Offset: 0x0019D4A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347871, RefRangeEnd = 1347873, XrefRangeStart = 1347868, XrefRangeEnd = 1347871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPrefix(ReadOnlySpan<char> source, ReadOnlySpan<char> prefix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(prefix));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_IsPrefix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C63 RID: 19555 RVA: 0x0019F33C File Offset: 0x0019D53C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347873, XrefRangeEnd = 1347880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsSuffix(string source, string suffix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(suffix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_IsSuffix_Public_Virtual_New_Boolean_String_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C64 RID: 19556 RVA: 0x0019F3DC File Offset: 0x0019D5DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347883, RefRangeEnd = 1347885, XrefRangeStart = 1347880, XrefRangeEnd = 1347883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSuffix(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(suffix));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_IsSuffix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C65 RID: 19557 RVA: 0x0019F478 File Offset: 0x0019D678
		[CallerCount(0)]
		public unsafe virtual int IndexOf(string source, string value, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C66 RID: 19558 RVA: 0x0019F518 File Offset: 0x0019D718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347885, XrefRangeEnd = 1347892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int IndexOf(string source, string value, int startIndex, int count, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C67 RID: 19559 RVA: 0x0019F5DC File Offset: 0x0019D7DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1347903, RefRangeEnd = 1347907, XrefRangeStart = 1347892, XrefRangeEnd = 1347903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_IndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C68 RID: 19560 RVA: 0x0019F694 File Offset: 0x0019D894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347907, XrefRangeEnd = 1347915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int LastIndexOf(string source, string value, int startIndex, int count, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_LastIndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C69 RID: 19561 RVA: 0x0019F758 File Offset: 0x0019D958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347915, XrefRangeEnd = 1347931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfOrdinal(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_LastIndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C6A RID: 19562 RVA: 0x0019F810 File Offset: 0x0019DA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347931, XrefRangeEnd = 1347940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SortKey GetSortKey(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_GetSortKey_Public_Virtual_New_SortKey_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06004C6B RID: 19563 RVA: 0x0019F89C File Offset: 0x0019DA9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347940, XrefRangeEnd = 1347943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C6C RID: 19564 RVA: 0x0019F910 File Offset: 0x0019DB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1347943, XrefRangeEnd = 1347944, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C6D RID: 19565 RVA: 0x0019F96C File Offset: 0x0019DB6C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1347991, RefRangeEnd = 1347995, XrefRangeStart = 1347944, XrefRangeEnd = 1347991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetIgnoreCaseHash(string source)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_GetIgnoreCaseHash_Internal_Static_Int32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C6E RID: 19566 RVA: 0x0019F9C4 File Offset: 0x0019DBC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1348022, RefRangeEnd = 1348024, XrefRangeStart = 1347995, XrefRangeEnd = 1348022, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetHashCodeOfString(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_GetHashCodeOfString_Internal_Int32_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C6F RID: 19567 RVA: 0x0019FA40 File Offset: 0x0019DC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348024, XrefRangeEnd = 1348036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetHashCode(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_String_CompareOptions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C70 RID: 19568 RVA: 0x0019FAC8 File Offset: 0x0019DCC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348036, XrefRangeEnd = 1348048, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CompareInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06004C71 RID: 19569 RVA: 0x0019FB20 File Offset: 0x0019DD20
		public unsafe static bool UseManagedCollation
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1348073, RefRangeEnd = 1348079, XrefRangeStart = 1348048, XrefRangeEnd = 1348073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_get_UseManagedCollation_Private_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004C72 RID: 19570 RVA: 0x0019FB64 File Offset: 0x0019DD64
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1348127, RefRangeEnd = 1348132, XrefRangeStart = 1348079, XrefRangeEnd = 1348127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ISimpleCollator GetCollator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_GetCollator_Private_ISimpleCollator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ISimpleCollator>(intPtr3) : null;
		}

		// Token: 0x06004C73 RID: 19571 RVA: 0x0019FBBC File Offset: 0x0019DDBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348132, XrefRangeEnd = 1348141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey CreateSortKeyCore(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CreateSortKeyCore_Private_SortKey_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06004C74 RID: 19572 RVA: 0x0019FC3C File Offset: 0x0019DE3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1348150, RefRangeEnd = 1348154, XrefRangeStart = 1348141, XrefRangeEnd = 1348150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int internal_index_switch(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sindex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_index_switch_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C75 RID: 19573 RVA: 0x0019FD08 File Offset: 0x0019DF08
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1348172, RefRangeEnd = 1348177, XrefRangeStart = 1348154, XrefRangeEnd = 1348172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int internal_compare_switch(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_compare_switch_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C76 RID: 19574 RVA: 0x0019FDE8 File Offset: 0x0019DFE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348177, XrefRangeEnd = 1348183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int internal_compare_managed(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_compare_managed_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C77 RID: 19575 RVA: 0x0019FEC8 File Offset: 0x0019E0C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348183, XrefRangeEnd = 1348189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int internal_index_managed(string s1, int sindex, int count, string s2, CompareOptions opt, bool first)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sindex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_index_managed_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C78 RID: 19576 RVA: 0x0019FF94 File Offset: 0x0019E194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348189, XrefRangeEnd = 1348190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int internal_compare_icall(char* str1, int length1, char* str2, int length2, CompareOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(str1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(str2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_compare_icall_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C79 RID: 19577 RVA: 0x001A0040 File Offset: 0x0019E240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348190, XrefRangeEnd = 1348196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int internal_compare(string str1, int offset1, int length1, string str2, int offset2, int length2, CompareOptions options)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_compare_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C7A RID: 19578 RVA: 0x001A0110 File Offset: 0x0019E310
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348196, XrefRangeEnd = 1348197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int internal_index_icall(char* source, int sindex, int count, char* value, int value_length, bool first)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sindex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value_length;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_index_icall_Private_Static_Int32_ptr_Char_Int32_Int32_ptr_Char_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C7B RID: 19579 RVA: 0x001A01CC File Offset: 0x0019E3CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348197, XrefRangeEnd = 1348203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int internal_index(string source, int sindex, int count, string value, bool first)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sindex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref first;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_internal_index_Private_Static_Int32_String_Int32_Int32_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C7C RID: 19580 RVA: 0x001A0278 File Offset: 0x0019E478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348203, XrefRangeEnd = 1348205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitSort(CultureInfo culture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_InitSort_Private_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004C7D RID: 19581 RVA: 0x001A02D4 File Offset: 0x0019E4D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348205, XrefRangeEnd = 1348209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CompareStringOrdinalIgnoreCase(char* pString1, int length1, char* pString2, int length2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pString1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pString2);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareStringOrdinalIgnoreCase_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C7E RID: 19582 RVA: 0x001A036C File Offset: 0x0019E56C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348209, XrefRangeEnd = 1348210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_IndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C7F RID: 19583 RVA: 0x001A0418 File Offset: 0x0019E618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348210, XrefRangeEnd = 1348211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int LastIndexOfOrdinalCore(string source, string value, int startIndex, int count, bool ignoreCase)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreCase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_LastIndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C80 RID: 19584 RVA: 0x001A04C4 File Offset: 0x0019E6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348211, XrefRangeEnd = 1348212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfCore(string source, string target, int startIndex, int count, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_LastIndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C81 RID: 19585 RVA: 0x001A057C File Offset: 0x0019E77C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348212, XrefRangeEnd = 1348219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfCore(string source, string target, int startIndex, int count, CompareOptions options, int* matchLengthPtr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(matchLengthPtr);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_IndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_ptr_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C82 RID: 19586 RVA: 0x001A064C File Offset: 0x0019E84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348219, XrefRangeEnd = 1348221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareString(ReadOnlySpan<char> string1, string string2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(string2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C83 RID: 19587 RVA: 0x001A06E4 File Offset: 0x0019E8E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348221, XrefRangeEnd = 1348227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareString(ReadOnlySpan<char> string1, ReadOnlySpan<char> string2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string1));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(string2));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C84 RID: 19588 RVA: 0x001A0780 File Offset: 0x0019E980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1348240, RefRangeEnd = 1348241, XrefRangeStart = 1348227, XrefRangeEnd = 1348240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey CreateSortKey(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_CreateSortKey_Private_SortKey_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06004C85 RID: 19589 RVA: 0x001A0800 File Offset: 0x0019EA00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1348246, RefRangeEnd = 1348249, XrefRangeStart = 1348241, XrefRangeEnd = 1348246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(string source, string prefix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_StartsWith_Private_Boolean_String_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C86 RID: 19590 RVA: 0x001A0894 File Offset: 0x0019EA94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347871, RefRangeEnd = 1347873, XrefRangeStart = 1347871, XrefRangeEnd = 1347873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool StartsWith(ReadOnlySpan<char> source, ReadOnlySpan<char> prefix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(prefix));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_StartsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C87 RID: 19591 RVA: 0x001A0930 File Offset: 0x0019EB30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1348254, RefRangeEnd = 1348257, XrefRangeStart = 1348249, XrefRangeEnd = 1348254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndsWith(string source, string suffix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(suffix);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_EndsWith_Private_Boolean_String_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C88 RID: 19592 RVA: 0x001A09C4 File Offset: 0x0019EBC4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1347883, RefRangeEnd = 1347885, XrefRangeStart = 1347883, XrefRangeEnd = 1347885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EndsWith(ReadOnlySpan<char> source, ReadOnlySpan<char> suffix, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(source));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(suffix));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_EndsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C89 RID: 19593 RVA: 0x001A0A60 File Offset: 0x0019EC60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348257, XrefRangeEnd = 1348258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetHashCodeOfStringCore(string source, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr_GetHashCodeOfStringCore_Internal_Int32_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004C8A RID: 19594 RVA: 0x001A0ADC File Offset: 0x0019ECDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1348258, XrefRangeEnd = 1348261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CompareInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CompareInfo.NativeMethodInfoPtr__ctor_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004C8B RID: 19595 RVA: 0x001A0B28 File Offset: 0x0019ED28
		// Note: this type is marked as 'beforefieldinit'.
		static CompareInfo()
		{
			Il2CppClassPointerStore<CompareInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Globalization", "CompareInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr);
			CompareInfo.NativeFieldInfoPtr_ValidIndexMaskOffFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "ValidIndexMaskOffFlags");
			CompareInfo.NativeFieldInfoPtr_ValidCompareMaskOffFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "ValidCompareMaskOffFlags");
			CompareInfo.NativeFieldInfoPtr_ValidHashCodeOfStringMaskOffFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "ValidHashCodeOfStringMaskOffFlags");
			CompareInfo.NativeFieldInfoPtr_ValidSortkeyCtorMaskOffFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "ValidSortkeyCtorMaskOffFlags");
			CompareInfo.NativeFieldInfoPtr_Invariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "Invariant");
			CompareInfo.NativeFieldInfoPtr_m_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "m_name");
			CompareInfo.NativeFieldInfoPtr__sortName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "_sortName");
			CompareInfo.NativeFieldInfoPtr_m_SortVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "m_SortVersion");
			CompareInfo.NativeFieldInfoPtr_culture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "culture");
			CompareInfo.NativeFieldInfoPtr_collator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "collator");
			CompareInfo.NativeFieldInfoPtr_collators = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "collators");
			CompareInfo.NativeFieldInfoPtr_managedCollation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "managedCollation");
			CompareInfo.NativeFieldInfoPtr_managedCollationChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, "managedCollationChecked");
			CompareInfo.NativeMethodInfoPtr_InvariantIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673580);
			CompareInfo.NativeMethodInfoPtr_InvariantLastIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673581);
			CompareInfo.NativeMethodInfoPtr_InvariantFindString_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673582);
			CompareInfo.NativeMethodInfoPtr_InvariantToUpper_Private_Static_Char_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673583);
			CompareInfo.NativeMethodInfoPtr_InvariantCreateSortKey_Private_SortKey_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673584);
			CompareInfo.NativeMethodInfoPtr__ctor_Internal_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673585);
			CompareInfo.NativeMethodInfoPtr_GetCompareInfo_Public_Static_CompareInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673586);
			CompareInfo.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673587);
			CompareInfo.NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673588);
			CompareInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673589);
			CompareInfo.NativeMethodInfoPtr_OnDeserialized_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673590);
			CompareInfo.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673591);
			CompareInfo.NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673592);
			CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673593);
			CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673594);
			CompareInfo.NativeMethodInfoPtr_Compare_Internal_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673595);
			CompareInfo.NativeMethodInfoPtr_CompareOptionIgnoreCase_Internal_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673596);
			CompareInfo.NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673597);
			CompareInfo.NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_String_Int32_Int32_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673598);
			CompareInfo.NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673599);
			CompareInfo.NativeMethodInfoPtr_IsPrefix_Public_Virtual_New_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673600);
			CompareInfo.NativeMethodInfoPtr_IsPrefix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673601);
			CompareInfo.NativeMethodInfoPtr_IsSuffix_Public_Virtual_New_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673602);
			CompareInfo.NativeMethodInfoPtr_IsSuffix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673603);
			CompareInfo.NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673604);
			CompareInfo.NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673605);
			CompareInfo.NativeMethodInfoPtr_IndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673606);
			CompareInfo.NativeMethodInfoPtr_LastIndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673607);
			CompareInfo.NativeMethodInfoPtr_LastIndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673608);
			CompareInfo.NativeMethodInfoPtr_GetSortKey_Public_Virtual_New_SortKey_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673609);
			CompareInfo.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673610);
			CompareInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673611);
			CompareInfo.NativeMethodInfoPtr_GetIgnoreCaseHash_Internal_Static_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673612);
			CompareInfo.NativeMethodInfoPtr_GetHashCodeOfString_Internal_Int32_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673613);
			CompareInfo.NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673614);
			CompareInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673615);
			CompareInfo.NativeMethodInfoPtr_get_UseManagedCollation_Private_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673616);
			CompareInfo.NativeMethodInfoPtr_GetCollator_Private_ISimpleCollator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673617);
			CompareInfo.NativeMethodInfoPtr_CreateSortKeyCore_Private_SortKey_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673618);
			CompareInfo.NativeMethodInfoPtr_internal_index_switch_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673619);
			CompareInfo.NativeMethodInfoPtr_internal_compare_switch_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673620);
			CompareInfo.NativeMethodInfoPtr_internal_compare_managed_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673621);
			CompareInfo.NativeMethodInfoPtr_internal_index_managed_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673622);
			CompareInfo.NativeMethodInfoPtr_internal_compare_icall_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673623);
			CompareInfo.NativeMethodInfoPtr_internal_compare_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673624);
			CompareInfo.NativeMethodInfoPtr_internal_index_icall_Private_Static_Int32_ptr_Char_Int32_Int32_ptr_Char_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673625);
			CompareInfo.NativeMethodInfoPtr_internal_index_Private_Static_Int32_String_Int32_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673626);
			CompareInfo.NativeMethodInfoPtr_InitSort_Private_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673627);
			CompareInfo.NativeMethodInfoPtr_CompareStringOrdinalIgnoreCase_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673628);
			CompareInfo.NativeMethodInfoPtr_IndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673629);
			CompareInfo.NativeMethodInfoPtr_LastIndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673630);
			CompareInfo.NativeMethodInfoPtr_LastIndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673631);
			CompareInfo.NativeMethodInfoPtr_IndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_ptr_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673632);
			CompareInfo.NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673633);
			CompareInfo.NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673634);
			CompareInfo.NativeMethodInfoPtr_CreateSortKey_Private_SortKey_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673635);
			CompareInfo.NativeMethodInfoPtr_StartsWith_Private_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673636);
			CompareInfo.NativeMethodInfoPtr_StartsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673637);
			CompareInfo.NativeMethodInfoPtr_EndsWith_Private_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673638);
			CompareInfo.NativeMethodInfoPtr_EndsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673639);
			CompareInfo.NativeMethodInfoPtr_GetHashCodeOfStringCore_Internal_Int32_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673640);
			CompareInfo.NativeMethodInfoPtr__ctor_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CompareInfo>.NativeClassPtr, 100673642);
		}

		// Token: 0x06004C8C RID: 19596 RVA: 0x0000215C File Offset: 0x0000035C
		public CompareInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x06004C8D RID: 19597 RVA: 0x001A1134 File Offset: 0x0019F334
		// (set) Token: 0x06004C8E RID: 19598 RVA: 0x001A1152 File Offset: 0x0019F352
		public unsafe static CompareOptions ValidIndexMaskOffFlags
		{
			get
			{
				CompareOptions compareOptions;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_ValidIndexMaskOffFlags, (void*)(&compareOptions));
				return compareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_ValidIndexMaskOffFlags, (void*)(&value));
			}
		}

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x06004C8F RID: 19599 RVA: 0x001A1164 File Offset: 0x0019F364
		// (set) Token: 0x06004C90 RID: 19600 RVA: 0x001A1182 File Offset: 0x0019F382
		public unsafe static CompareOptions ValidCompareMaskOffFlags
		{
			get
			{
				CompareOptions compareOptions;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_ValidCompareMaskOffFlags, (void*)(&compareOptions));
				return compareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_ValidCompareMaskOffFlags, (void*)(&value));
			}
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x06004C91 RID: 19601 RVA: 0x001A1194 File Offset: 0x0019F394
		// (set) Token: 0x06004C92 RID: 19602 RVA: 0x001A11B2 File Offset: 0x0019F3B2
		public unsafe static CompareOptions ValidHashCodeOfStringMaskOffFlags
		{
			get
			{
				CompareOptions compareOptions;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_ValidHashCodeOfStringMaskOffFlags, (void*)(&compareOptions));
				return compareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_ValidHashCodeOfStringMaskOffFlags, (void*)(&value));
			}
		}

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x06004C93 RID: 19603 RVA: 0x001A11C4 File Offset: 0x0019F3C4
		// (set) Token: 0x06004C94 RID: 19604 RVA: 0x001A11E2 File Offset: 0x0019F3E2
		public unsafe static CompareOptions ValidSortkeyCtorMaskOffFlags
		{
			get
			{
				CompareOptions compareOptions;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_ValidSortkeyCtorMaskOffFlags, (void*)(&compareOptions));
				return compareOptions;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_ValidSortkeyCtorMaskOffFlags, (void*)(&value));
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x06004C95 RID: 19605 RVA: 0x001A11F4 File Offset: 0x0019F3F4
		// (set) Token: 0x06004C96 RID: 19606 RVA: 0x001A121F File Offset: 0x0019F41F
		public unsafe static CompareInfo Invariant
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_Invariant, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompareInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_Invariant, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06004C97 RID: 19607 RVA: 0x001A1234 File Offset: 0x0019F434
		// (set) Token: 0x06004C98 RID: 19608 RVA: 0x001A125D File Offset: 0x0019F45D
		public unsafe string m_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_m_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_m_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06004C99 RID: 19609 RVA: 0x001A1284 File Offset: 0x0019F484
		// (set) Token: 0x06004C9A RID: 19610 RVA: 0x001A12AD File Offset: 0x0019F4AD
		public unsafe string _sortName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr__sortName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr__sortName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x06004C9B RID: 19611 RVA: 0x001A12D4 File Offset: 0x0019F4D4
		// (set) Token: 0x06004C9C RID: 19612 RVA: 0x001A1308 File Offset: 0x0019F508
		public unsafe SortVersion m_SortVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_m_SortVersion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SortVersion>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_m_SortVersion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06004C9D RID: 19613 RVA: 0x001A1330 File Offset: 0x0019F530
		// (set) Token: 0x06004C9E RID: 19614 RVA: 0x001A1358 File Offset: 0x0019F558
		public unsafe int culture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_culture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_culture)) = value;
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06004C9F RID: 19615 RVA: 0x001A137C File Offset: 0x0019F57C
		// (set) Token: 0x06004CA0 RID: 19616 RVA: 0x001A13B0 File Offset: 0x0019F5B0
		public unsafe ISimpleCollator collator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_collator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISimpleCollator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CompareInfo.NativeFieldInfoPtr_collator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06004CA1 RID: 19617 RVA: 0x001A13D8 File Offset: 0x0019F5D8
		// (set) Token: 0x06004CA2 RID: 19618 RVA: 0x001A1403 File Offset: 0x0019F603
		public unsafe static Dictionary<string, ISimpleCollator> collators
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_collators, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ISimpleCollator>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_collators, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06004CA3 RID: 19619 RVA: 0x001A1418 File Offset: 0x0019F618
		// (set) Token: 0x06004CA4 RID: 19620 RVA: 0x001A1436 File Offset: 0x0019F636
		public unsafe static bool managedCollation
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_managedCollation, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_managedCollation, (void*)(&value));
			}
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06004CA5 RID: 19621 RVA: 0x001A1448 File Offset: 0x0019F648
		// (set) Token: 0x06004CA6 RID: 19622 RVA: 0x001A1466 File Offset: 0x0019F666
		public unsafe static bool managedCollationChecked
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(CompareInfo.NativeFieldInfoPtr_managedCollationChecked, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CompareInfo.NativeFieldInfoPtr_managedCollationChecked, (void*)(&value));
			}
		}

		// Token: 0x04004085 RID: 16517
		private static readonly IntPtr NativeFieldInfoPtr_ValidIndexMaskOffFlags;

		// Token: 0x04004086 RID: 16518
		private static readonly IntPtr NativeFieldInfoPtr_ValidCompareMaskOffFlags;

		// Token: 0x04004087 RID: 16519
		private static readonly IntPtr NativeFieldInfoPtr_ValidHashCodeOfStringMaskOffFlags;

		// Token: 0x04004088 RID: 16520
		private static readonly IntPtr NativeFieldInfoPtr_ValidSortkeyCtorMaskOffFlags;

		// Token: 0x04004089 RID: 16521
		private static readonly IntPtr NativeFieldInfoPtr_Invariant;

		// Token: 0x0400408A RID: 16522
		private static readonly IntPtr NativeFieldInfoPtr_m_name;

		// Token: 0x0400408B RID: 16523
		private static readonly IntPtr NativeFieldInfoPtr__sortName;

		// Token: 0x0400408C RID: 16524
		private static readonly IntPtr NativeFieldInfoPtr_m_SortVersion;

		// Token: 0x0400408D RID: 16525
		private static readonly IntPtr NativeFieldInfoPtr_culture;

		// Token: 0x0400408E RID: 16526
		private static readonly IntPtr NativeFieldInfoPtr_collator;

		// Token: 0x0400408F RID: 16527
		private static readonly IntPtr NativeFieldInfoPtr_collators;

		// Token: 0x04004090 RID: 16528
		private static readonly IntPtr NativeFieldInfoPtr_managedCollation;

		// Token: 0x04004091 RID: 16529
		private static readonly IntPtr NativeFieldInfoPtr_managedCollationChecked;

		// Token: 0x04004092 RID: 16530
		private static readonly IntPtr NativeMethodInfoPtr_InvariantIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x04004093 RID: 16531
		private static readonly IntPtr NativeMethodInfoPtr_InvariantLastIndexOf_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x04004094 RID: 16532
		private static readonly IntPtr NativeMethodInfoPtr_InvariantFindString_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_Boolean_Boolean_0;

		// Token: 0x04004095 RID: 16533
		private static readonly IntPtr NativeMethodInfoPtr_InvariantToUpper_Private_Static_Char_Char_0;

		// Token: 0x04004096 RID: 16534
		private static readonly IntPtr NativeMethodInfoPtr_InvariantCreateSortKey_Private_SortKey_String_CompareOptions_0;

		// Token: 0x04004097 RID: 16535
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_CultureInfo_0;

		// Token: 0x04004098 RID: 16536
		private static readonly IntPtr NativeMethodInfoPtr_GetCompareInfo_Public_Static_CompareInfo_String_0;

		// Token: 0x04004099 RID: 16537
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0;

		// Token: 0x0400409A RID: 16538
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_IDeserializationCallback_OnDeserialization_Private_Virtual_Final_New_Void_Object_0;

		// Token: 0x0400409B RID: 16539
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x0400409C RID: 16540
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_0;

		// Token: 0x0400409D RID: 16541
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0;

		// Token: 0x0400409E RID: 16542
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_Virtual_New_get_String_0;

		// Token: 0x0400409F RID: 16543
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_0;

		// Token: 0x040040A0 RID: 16544
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_String_CompareOptions_0;

		// Token: 0x040040A1 RID: 16545
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Internal_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0;

		// Token: 0x040040A2 RID: 16546
		private static readonly IntPtr NativeMethodInfoPtr_CompareOptionIgnoreCase_Internal_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040040A3 RID: 16547
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Virtual_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040A4 RID: 16548
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_String_Int32_Int32_String_Int32_Int32_0;

		// Token: 0x040040A5 RID: 16549
		private static readonly IntPtr NativeMethodInfoPtr_CompareOrdinalIgnoreCase_Internal_Static_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_0;

		// Token: 0x040040A6 RID: 16550
		private static readonly IntPtr NativeMethodInfoPtr_IsPrefix_Public_Virtual_New_Boolean_String_String_CompareOptions_0;

		// Token: 0x040040A7 RID: 16551
		private static readonly IntPtr NativeMethodInfoPtr_IsPrefix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0;

		// Token: 0x040040A8 RID: 16552
		private static readonly IntPtr NativeMethodInfoPtr_IsSuffix_Public_Virtual_New_Boolean_String_String_CompareOptions_0;

		// Token: 0x040040A9 RID: 16553
		private static readonly IntPtr NativeMethodInfoPtr_IsSuffix_Internal_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0;

		// Token: 0x040040AA RID: 16554
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_CompareOptions_0;

		// Token: 0x040040AB RID: 16555
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040AC RID: 16556
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x040040AD RID: 16557
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Virtual_New_Int32_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040AE RID: 16558
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfOrdinal_Internal_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x040040AF RID: 16559
		private static readonly IntPtr NativeMethodInfoPtr_GetSortKey_Public_Virtual_New_SortKey_String_CompareOptions_0;

		// Token: 0x040040B0 RID: 16560
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040040B1 RID: 16561
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040040B2 RID: 16562
		private static readonly IntPtr NativeMethodInfoPtr_GetIgnoreCaseHash_Internal_Static_Int32_String_0;

		// Token: 0x040040B3 RID: 16563
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCodeOfString_Internal_Int32_String_CompareOptions_0;

		// Token: 0x040040B4 RID: 16564
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_New_Int32_String_CompareOptions_0;

		// Token: 0x040040B5 RID: 16565
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040040B6 RID: 16566
		private static readonly IntPtr NativeMethodInfoPtr_get_UseManagedCollation_Private_Static_get_Boolean_0;

		// Token: 0x040040B7 RID: 16567
		private static readonly IntPtr NativeMethodInfoPtr_GetCollator_Private_ISimpleCollator_0;

		// Token: 0x040040B8 RID: 16568
		private static readonly IntPtr NativeMethodInfoPtr_CreateSortKeyCore_Private_SortKey_String_CompareOptions_0;

		// Token: 0x040040B9 RID: 16569
		private static readonly IntPtr NativeMethodInfoPtr_internal_index_switch_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0;

		// Token: 0x040040BA RID: 16570
		private static readonly IntPtr NativeMethodInfoPtr_internal_compare_switch_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040BB RID: 16571
		private static readonly IntPtr NativeMethodInfoPtr_internal_compare_managed_Private_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040BC RID: 16572
		private static readonly IntPtr NativeMethodInfoPtr_internal_index_managed_Private_Int32_String_Int32_Int32_String_CompareOptions_Boolean_0;

		// Token: 0x040040BD RID: 16573
		private static readonly IntPtr NativeMethodInfoPtr_internal_compare_icall_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_CompareOptions_0;

		// Token: 0x040040BE RID: 16574
		private static readonly IntPtr NativeMethodInfoPtr_internal_compare_Private_Static_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040BF RID: 16575
		private static readonly IntPtr NativeMethodInfoPtr_internal_index_icall_Private_Static_Int32_ptr_Char_Int32_Int32_ptr_Char_Int32_Boolean_0;

		// Token: 0x040040C0 RID: 16576
		private static readonly IntPtr NativeMethodInfoPtr_internal_index_Private_Static_Int32_String_Int32_Int32_String_Boolean_0;

		// Token: 0x040040C1 RID: 16577
		private static readonly IntPtr NativeMethodInfoPtr_InitSort_Private_Void_CultureInfo_0;

		// Token: 0x040040C2 RID: 16578
		private static readonly IntPtr NativeMethodInfoPtr_CompareStringOrdinalIgnoreCase_Private_Static_Int32_ptr_Char_Int32_ptr_Char_Int32_0;

		// Token: 0x040040C3 RID: 16579
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x040040C4 RID: 16580
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfOrdinalCore_Internal_Static_Int32_String_String_Int32_Int32_Boolean_0;

		// Token: 0x040040C5 RID: 16581
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x040040C6 RID: 16582
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfCore_Private_Int32_String_String_Int32_Int32_CompareOptions_ptr_Int32_0;

		// Token: 0x040040C7 RID: 16583
		private static readonly IntPtr NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_String_CompareOptions_0;

		// Token: 0x040040C8 RID: 16584
		private static readonly IntPtr NativeMethodInfoPtr_CompareString_Private_Int32_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0;

		// Token: 0x040040C9 RID: 16585
		private static readonly IntPtr NativeMethodInfoPtr_CreateSortKey_Private_SortKey_String_CompareOptions_0;

		// Token: 0x040040CA RID: 16586
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Private_Boolean_String_String_CompareOptions_0;

		// Token: 0x040040CB RID: 16587
		private static readonly IntPtr NativeMethodInfoPtr_StartsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0;

		// Token: 0x040040CC RID: 16588
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Private_Boolean_String_String_CompareOptions_0;

		// Token: 0x040040CD RID: 16589
		private static readonly IntPtr NativeMethodInfoPtr_EndsWith_Private_Boolean_ReadOnlySpan_1_Char_ReadOnlySpan_1_Char_CompareOptions_0;

		// Token: 0x040040CE RID: 16590
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCodeOfStringCore_Internal_Int32_String_CompareOptions_0;

		// Token: 0x040040CF RID: 16591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_0;
	}
}
