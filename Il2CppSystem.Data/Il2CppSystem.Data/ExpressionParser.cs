using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Data
{
	// Token: 0x0200005F RID: 95
	public sealed class ExpressionParser : Object
	{
		// Token: 0x0600087A RID: 2170 RVA: 0x00033114 File Offset: 0x00031314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693735, XrefRangeEnd = 693745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionParser(DataTable table)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x00033178 File Offset: 0x00031378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693745, XrefRangeEnd = 693754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadExpression(string data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_LoadExpression_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x000331D4 File Offset: 0x000313D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 693754, XrefRangeEnd = 693819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartScan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_StartScan_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x00033218 File Offset: 0x00031418
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694070, RefRangeEnd = 694071, XrefRangeStart = 693819, XrefRangeEnd = 694070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionNode Parse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_Parse_Internal_ExpressionNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x00033270 File Offset: 0x00031470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694085, RefRangeEnd = 694086, XrefRangeStart = 694071, XrefRangeEnd = 694085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionNode ParseAggregateArgument(FunctionId aggregate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref aggregate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ParseAggregateArgument_Private_ExpressionNode_FunctionId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
			}
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x000332D8 File Offset: 0x000314D8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 694086, RefRangeEnd = 694093, XrefRangeStart = 694086, XrefRangeEnd = 694086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionNode NodePop()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_NodePop_Private_ExpressionNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x00033330 File Offset: 0x00031530
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 694093, RefRangeEnd = 694095, XrefRangeStart = 694093, XrefRangeEnd = 694093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExpressionNode NodePeek()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_NodePeek_Private_ExpressionNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr3) : null;
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x00033388 File Offset: 0x00031588
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 694104, RefRangeEnd = 694111, XrefRangeStart = 694095, XrefRangeEnd = 694104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NodePush(ExpressionNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_NodePush_Private_Void_ExpressionNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000882 RID: 2178 RVA: 0x000333E4 File Offset: 0x000315E4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 694137, RefRangeEnd = 694142, XrefRangeStart = 694111, XrefRangeEnd = 694137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildExpression(int pri)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pri;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_BuildExpression_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000883 RID: 2179 RVA: 0x00033438 File Offset: 0x00031638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694142, RefRangeEnd = 694143, XrefRangeStart = 694142, XrefRangeEnd = 694142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckToken(Tokens token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_CheckToken_Internal_Void_Tokens_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000884 RID: 2180 RVA: 0x0003348C File Offset: 0x0003168C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 694186, RefRangeEnd = 694197, XrefRangeStart = 694143, XrefRangeEnd = 694186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Tokens Scan()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_Scan_Internal_Tokens_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x000334DC File Offset: 0x000316DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694199, RefRangeEnd = 694200, XrefRangeStart = 694197, XrefRangeEnd = 694199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanNumeric()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanNumeric_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x00033520 File Offset: 0x00031720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 694201, RefRangeEnd = 694203, XrefRangeStart = 694200, XrefRangeEnd = 694201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanName_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000887 RID: 2183 RVA: 0x00033564 File Offset: 0x00031764
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 694204, RefRangeEnd = 694206, XrefRangeStart = 694203, XrefRangeEnd = 694204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanName(char chEnd, char esc, string charsToEscape)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref chEnd;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref esc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(charsToEscape);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanName_Private_Void_Char_Char_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000888 RID: 2184 RVA: 0x000335E4 File Offset: 0x000317E4
		[CallerCount(0)]
		public unsafe void ScanDate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanDate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x00033628 File Offset: 0x00031828
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanBinaryConstant()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanBinaryConstant_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x0003366C File Offset: 0x0003186C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694225, RefRangeEnd = 694226, XrefRangeStart = 694206, XrefRangeEnd = 694225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanReserved()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanReserved_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000336B0 File Offset: 0x000318B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 694226, XrefRangeEnd = 694227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanString(char escape)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref escape;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanString_Private_Void_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00033704 File Offset: 0x00031904
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 694228, RefRangeEnd = 694232, XrefRangeStart = 694227, XrefRangeEnd = 694228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanToken(Tokens token)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref token;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanToken_Internal_Void_Tokens_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00033758 File Offset: 0x00031958
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694233, RefRangeEnd = 694234, XrefRangeStart = 694232, XrefRangeEnd = 694233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ScanWhite()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_ScanWhite_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0003379C File Offset: 0x0003199C
		[CallerCount(0)]
		public unsafe bool IsWhiteSpace(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_IsWhiteSpace_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x00033800 File Offset: 0x00031A00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694234, RefRangeEnd = 694235, XrefRangeStart = 694234, XrefRangeEnd = 694234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsAlphaNumeric(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_IsAlphaNumeric_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x00033864 File Offset: 0x00031A64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 694235, RefRangeEnd = 694236, XrefRangeStart = 694235, XrefRangeEnd = 694235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsDigit(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_IsDigit_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x000338C8 File Offset: 0x00031AC8
		[CallerCount(0)]
		public unsafe bool IsAlpha(char ch)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.NativeMethodInfoPtr_IsAlpha_Private_Boolean_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0003392C File Offset: 0x00031B2C
		// Note: this type is marked as 'beforefieldinit'.
		static ExpressionParser()
		{
			Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "ExpressionParser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr);
			ExpressionParser.NativeFieldInfoPtr_s_reservedwords = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "s_reservedwords");
			ExpressionParser.NativeFieldInfoPtr__escape = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_escape");
			ExpressionParser.NativeFieldInfoPtr__decimalSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_decimalSeparator");
			ExpressionParser.NativeFieldInfoPtr__listSeparator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_listSeparator");
			ExpressionParser.NativeFieldInfoPtr__exponentL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_exponentL");
			ExpressionParser.NativeFieldInfoPtr__exponentU = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_exponentU");
			ExpressionParser.NativeFieldInfoPtr__text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_text");
			ExpressionParser.NativeFieldInfoPtr__pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_pos");
			ExpressionParser.NativeFieldInfoPtr__start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_start");
			ExpressionParser.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_token");
			ExpressionParser.NativeFieldInfoPtr__op = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_op");
			ExpressionParser.NativeFieldInfoPtr__ops = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_ops");
			ExpressionParser.NativeFieldInfoPtr__topOperator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_topOperator");
			ExpressionParser.NativeFieldInfoPtr__topNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_topNode");
			ExpressionParser.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_table");
			ExpressionParser.NativeFieldInfoPtr__nodeStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_nodeStack");
			ExpressionParser.NativeFieldInfoPtr__prevOperand = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_prevOperand");
			ExpressionParser.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "_expression");
			ExpressionParser.NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664649);
			ExpressionParser.NativeMethodInfoPtr_LoadExpression_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664650);
			ExpressionParser.NativeMethodInfoPtr_StartScan_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664651);
			ExpressionParser.NativeMethodInfoPtr_Parse_Internal_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664652);
			ExpressionParser.NativeMethodInfoPtr_ParseAggregateArgument_Private_ExpressionNode_FunctionId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664653);
			ExpressionParser.NativeMethodInfoPtr_NodePop_Private_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664654);
			ExpressionParser.NativeMethodInfoPtr_NodePeek_Private_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664655);
			ExpressionParser.NativeMethodInfoPtr_NodePush_Private_Void_ExpressionNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664656);
			ExpressionParser.NativeMethodInfoPtr_BuildExpression_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664657);
			ExpressionParser.NativeMethodInfoPtr_CheckToken_Internal_Void_Tokens_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664658);
			ExpressionParser.NativeMethodInfoPtr_Scan_Internal_Tokens_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664659);
			ExpressionParser.NativeMethodInfoPtr_ScanNumeric_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664660);
			ExpressionParser.NativeMethodInfoPtr_ScanName_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664661);
			ExpressionParser.NativeMethodInfoPtr_ScanName_Private_Void_Char_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664662);
			ExpressionParser.NativeMethodInfoPtr_ScanDate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664663);
			ExpressionParser.NativeMethodInfoPtr_ScanBinaryConstant_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664664);
			ExpressionParser.NativeMethodInfoPtr_ScanReserved_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664665);
			ExpressionParser.NativeMethodInfoPtr_ScanString_Private_Void_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664666);
			ExpressionParser.NativeMethodInfoPtr_ScanToken_Internal_Void_Tokens_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664667);
			ExpressionParser.NativeMethodInfoPtr_ScanWhite_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664668);
			ExpressionParser.NativeMethodInfoPtr_IsWhiteSpace_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664669);
			ExpressionParser.NativeMethodInfoPtr_IsAlphaNumeric_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664670);
			ExpressionParser.NativeMethodInfoPtr_IsDigit_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664671);
			ExpressionParser.NativeMethodInfoPtr_IsAlpha_Private_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, 100664672);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x000022B0 File Offset: 0x000004B0
		public ExpressionParser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00033CA4 File Offset: 0x00031EA4
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00033CCF File Offset: 0x00031ECF
		public unsafe static Il2CppReferenceArray<ExpressionParser.ReservedWords> s_reservedwords
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExpressionParser.NativeFieldInfoPtr_s_reservedwords, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExpressionParser.ReservedWords>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExpressionParser.NativeFieldInfoPtr_s_reservedwords, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00033CE4 File Offset: 0x00031EE4
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00033D0C File Offset: 0x00031F0C
		public unsafe char _escape
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__escape);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__escape)) = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00033D30 File Offset: 0x00031F30
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00033D58 File Offset: 0x00031F58
		public unsafe char _decimalSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__decimalSeparator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__decimalSeparator)) = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00033D7C File Offset: 0x00031F7C
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x00033DA4 File Offset: 0x00031FA4
		public unsafe char _listSeparator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__listSeparator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__listSeparator)) = value;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00033DC8 File Offset: 0x00031FC8
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00033DF0 File Offset: 0x00031FF0
		public unsafe char _exponentL
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__exponentL);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__exponentL)) = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00033E14 File Offset: 0x00032014
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00033E3C File Offset: 0x0003203C
		public unsafe char _exponentU
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__exponentU);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__exponentU)) = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00033E60 File Offset: 0x00032060
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00033E94 File Offset: 0x00032094
		public unsafe Il2CppStructArray<char> _text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__text);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__text), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00033EBC File Offset: 0x000320BC
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x00033EE4 File Offset: 0x000320E4
		public unsafe int _pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__pos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__pos)) = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00033F08 File Offset: 0x00032108
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00033F30 File Offset: 0x00032130
		public unsafe int _start
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__start);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__start)) = value;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x00033F54 File Offset: 0x00032154
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x00033F7C File Offset: 0x0003217C
		public unsafe Tokens _token
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__token);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__token)) = value;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00033FA0 File Offset: 0x000321A0
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x00033FC8 File Offset: 0x000321C8
		public unsafe int _op
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__op);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__op)) = value;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x00033FEC File Offset: 0x000321EC
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x00034020 File Offset: 0x00032220
		public unsafe Il2CppReferenceArray<OperatorInfo> _ops
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__ops);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<OperatorInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__ops), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x00034048 File Offset: 0x00032248
		// (set) Token: 0x060008AD RID: 2221 RVA: 0x00034070 File Offset: 0x00032270
		public unsafe int _topOperator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__topOperator);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__topOperator)) = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x00034094 File Offset: 0x00032294
		// (set) Token: 0x060008AF RID: 2223 RVA: 0x000340BC File Offset: 0x000322BC
		public unsafe int _topNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__topNode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__topNode)) = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x000340E0 File Offset: 0x000322E0
		// (set) Token: 0x060008B1 RID: 2225 RVA: 0x00034114 File Offset: 0x00032314
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x0003413C File Offset: 0x0003233C
		// (set) Token: 0x060008B3 RID: 2227 RVA: 0x00034170 File Offset: 0x00032370
		public unsafe Il2CppReferenceArray<ExpressionNode> _nodeStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__nodeStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExpressionNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__nodeStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00034198 File Offset: 0x00032398
		// (set) Token: 0x060008B5 RID: 2229 RVA: 0x000341C0 File Offset: 0x000323C0
		public unsafe int _prevOperand
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__prevOperand);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__prevOperand)) = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x000341E4 File Offset: 0x000323E4
		// (set) Token: 0x060008B7 RID: 2231 RVA: 0x00034218 File Offset: 0x00032418
		public unsafe ExpressionNode _expression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__expression);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExpressionNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeFieldInfoPtr_s_reservedwords;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeFieldInfoPtr__escape;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeFieldInfoPtr__decimalSeparator;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeFieldInfoPtr__listSeparator;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeFieldInfoPtr__exponentL;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeFieldInfoPtr__exponentU;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeFieldInfoPtr__text;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeFieldInfoPtr__pos;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeFieldInfoPtr__start;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeFieldInfoPtr__token;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeFieldInfoPtr__op;

		// Token: 0x04000711 RID: 1809
		private static readonly IntPtr NativeFieldInfoPtr__ops;

		// Token: 0x04000712 RID: 1810
		private static readonly IntPtr NativeFieldInfoPtr__topOperator;

		// Token: 0x04000713 RID: 1811
		private static readonly IntPtr NativeFieldInfoPtr__topNode;

		// Token: 0x04000714 RID: 1812
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x04000715 RID: 1813
		private static readonly IntPtr NativeFieldInfoPtr__nodeStack;

		// Token: 0x04000716 RID: 1814
		private static readonly IntPtr NativeFieldInfoPtr__prevOperand;

		// Token: 0x04000717 RID: 1815
		private static readonly IntPtr NativeFieldInfoPtr__expression;

		// Token: 0x04000718 RID: 1816
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_DataTable_0;

		// Token: 0x04000719 RID: 1817
		private static readonly IntPtr NativeMethodInfoPtr_LoadExpression_Internal_Void_String_0;

		// Token: 0x0400071A RID: 1818
		private static readonly IntPtr NativeMethodInfoPtr_StartScan_Internal_Void_0;

		// Token: 0x0400071B RID: 1819
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Internal_ExpressionNode_0;

		// Token: 0x0400071C RID: 1820
		private static readonly IntPtr NativeMethodInfoPtr_ParseAggregateArgument_Private_ExpressionNode_FunctionId_0;

		// Token: 0x0400071D RID: 1821
		private static readonly IntPtr NativeMethodInfoPtr_NodePop_Private_ExpressionNode_0;

		// Token: 0x0400071E RID: 1822
		private static readonly IntPtr NativeMethodInfoPtr_NodePeek_Private_ExpressionNode_0;

		// Token: 0x0400071F RID: 1823
		private static readonly IntPtr NativeMethodInfoPtr_NodePush_Private_Void_ExpressionNode_0;

		// Token: 0x04000720 RID: 1824
		private static readonly IntPtr NativeMethodInfoPtr_BuildExpression_Private_Void_Int32_0;

		// Token: 0x04000721 RID: 1825
		private static readonly IntPtr NativeMethodInfoPtr_CheckToken_Internal_Void_Tokens_0;

		// Token: 0x04000722 RID: 1826
		private static readonly IntPtr NativeMethodInfoPtr_Scan_Internal_Tokens_0;

		// Token: 0x04000723 RID: 1827
		private static readonly IntPtr NativeMethodInfoPtr_ScanNumeric_Private_Void_0;

		// Token: 0x04000724 RID: 1828
		private static readonly IntPtr NativeMethodInfoPtr_ScanName_Private_Void_0;

		// Token: 0x04000725 RID: 1829
		private static readonly IntPtr NativeMethodInfoPtr_ScanName_Private_Void_Char_Char_String_0;

		// Token: 0x04000726 RID: 1830
		private static readonly IntPtr NativeMethodInfoPtr_ScanDate_Private_Void_0;

		// Token: 0x04000727 RID: 1831
		private static readonly IntPtr NativeMethodInfoPtr_ScanBinaryConstant_Private_Void_0;

		// Token: 0x04000728 RID: 1832
		private static readonly IntPtr NativeMethodInfoPtr_ScanReserved_Private_Void_0;

		// Token: 0x04000729 RID: 1833
		private static readonly IntPtr NativeMethodInfoPtr_ScanString_Private_Void_Char_0;

		// Token: 0x0400072A RID: 1834
		private static readonly IntPtr NativeMethodInfoPtr_ScanToken_Internal_Void_Tokens_0;

		// Token: 0x0400072B RID: 1835
		private static readonly IntPtr NativeMethodInfoPtr_ScanWhite_Private_Void_0;

		// Token: 0x0400072C RID: 1836
		private static readonly IntPtr NativeMethodInfoPtr_IsWhiteSpace_Private_Boolean_Char_0;

		// Token: 0x0400072D RID: 1837
		private static readonly IntPtr NativeMethodInfoPtr_IsAlphaNumeric_Private_Boolean_Char_0;

		// Token: 0x0400072E RID: 1838
		private static readonly IntPtr NativeMethodInfoPtr_IsDigit_Private_Boolean_Char_0;

		// Token: 0x0400072F RID: 1839
		private static readonly IntPtr NativeMethodInfoPtr_IsAlpha_Private_Boolean_Char_0;

		// Token: 0x02000060 RID: 96
		public sealed class ReservedWords : ValueType
		{
			// Token: 0x060008B8 RID: 2232 RVA: 0x00034240 File Offset: 0x00032440
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 693727, RefRangeEnd = 693735, XrefRangeStart = 693726, XrefRangeEnd = 693727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ReservedWords(string word, Tokens token, int op)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(word);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref token;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExpressionParser.ReservedWords.NativeMethodInfoPtr__ctor_Internal_Void_String_Tokens_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060008B9 RID: 2233 RVA: 0x000342D0 File Offset: 0x000324D0
			// Note: this type is marked as 'beforefieldinit'.
			static ReservedWords()
			{
				Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExpressionParser>.NativeClassPtr, "ReservedWords");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr);
				ExpressionParser.ReservedWords.NativeFieldInfoPtr__word = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr, "_word");
				ExpressionParser.ReservedWords.NativeFieldInfoPtr__token = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr, "_token");
				ExpressionParser.ReservedWords.NativeFieldInfoPtr__op = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr, "_op");
				ExpressionParser.ReservedWords.NativeMethodInfoPtr__ctor_Internal_Void_String_Tokens_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr, 100664674);
			}

			// Token: 0x060008BA RID: 2234 RVA: 0x0000E777 File Offset: 0x0000C977
			public ReservedWords(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060008BB RID: 2235 RVA: 0x0003434B File Offset: 0x0003254B
			public ReservedWords()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExpressionParser.ReservedWords>.NativeClassPtr))
			{
			}

			// Token: 0x17000236 RID: 566
			// (get) Token: 0x060008BC RID: 2236 RVA: 0x00034360 File Offset: 0x00032560
			// (set) Token: 0x060008BD RID: 2237 RVA: 0x00034389 File Offset: 0x00032589
			public unsafe string _word
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__word);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__word), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000237 RID: 567
			// (get) Token: 0x060008BE RID: 2238 RVA: 0x000343B0 File Offset: 0x000325B0
			// (set) Token: 0x060008BF RID: 2239 RVA: 0x000343D8 File Offset: 0x000325D8
			public unsafe Tokens _token
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__token);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__token)) = value;
				}
			}

			// Token: 0x17000238 RID: 568
			// (get) Token: 0x060008C0 RID: 2240 RVA: 0x000343FC File Offset: 0x000325FC
			// (set) Token: 0x060008C1 RID: 2241 RVA: 0x00034424 File Offset: 0x00032624
			public unsafe int _op
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__op);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExpressionParser.ReservedWords.NativeFieldInfoPtr__op)) = value;
				}
			}

			// Token: 0x04000730 RID: 1840
			private static readonly IntPtr NativeFieldInfoPtr__word;

			// Token: 0x04000731 RID: 1841
			private static readonly IntPtr NativeFieldInfoPtr__token;

			// Token: 0x04000732 RID: 1842
			private static readonly IntPtr NativeFieldInfoPtr__op;

			// Token: 0x04000733 RID: 1843
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_Tokens_Int32_0;
		}
	}
}
