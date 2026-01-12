using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200027B RID: 635
	public class Function : AstNode
	{
		// Token: 0x060031E8 RID: 12776 RVA: 0x0010BAB4 File Offset: 0x00109CB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559008, XrefRangeEnd = 559017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(Function.FunctionType ftype, List<AstNode> argumentList)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ftype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Public_Void_FunctionType_List_1_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x0010BB2C File Offset: 0x00109D2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559017, XrefRangeEnd = 559028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(string prefix, string name, List<AstNode> argumentList)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(prefix);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(argumentList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Public_Void_String_String_List_1_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x0010BBC0 File Offset: 0x00109DC0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 559040, RefRangeEnd = 559042, XrefRangeStart = 559028, XrefRangeEnd = 559040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Function(Function.FunctionType ftype, AstNode arg)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Function>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ftype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Function.NativeMethodInfoPtr__ctor_Public_Void_FunctionType_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x0010BC38 File Offset: 0x00109E38
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Function.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x0010BC94 File Offset: 0x00109E94
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 559042, XrefRangeEnd = 559046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Function.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031ED RID: 12781 RVA: 0x0010BCF0 File Offset: 0x00109EF0
		// Note: this type is marked as 'beforefieldinit'.
		static Function()
		{
			Il2CppClassPointerStore<Function>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Function");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Function>.NativeClassPtr);
			Function.NativeFieldInfoPtr__functionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_functionType");
			Function.NativeFieldInfoPtr__argumentList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_argumentList");
			Function.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_name");
			Function.NativeFieldInfoPtr__prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "_prefix");
			Function.NativeFieldInfoPtr_ReturnTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Function>.NativeClassPtr, "ReturnTypes");
			Function.NativeMethodInfoPtr__ctor_Public_Void_FunctionType_List_1_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100669879);
			Function.NativeMethodInfoPtr__ctor_Public_Void_String_String_List_1_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100669880);
			Function.NativeMethodInfoPtr__ctor_Public_Void_FunctionType_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100669881);
			Function.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100669882);
			Function.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Function>.NativeClassPtr, 100669883);
		}

		// Token: 0x060031EE RID: 12782 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Function(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x060031EF RID: 12783 RVA: 0x0010BDE8 File Offset: 0x00109FE8
		// (set) Token: 0x060031F0 RID: 12784 RVA: 0x0010BE10 File Offset: 0x0010A010
		public unsafe Function.FunctionType _functionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__functionType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__functionType)) = value;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x060031F1 RID: 12785 RVA: 0x0010BE34 File Offset: 0x0010A034
		// (set) Token: 0x060031F2 RID: 12786 RVA: 0x0010BE68 File Offset: 0x0010A068
		public unsafe List<AstNode> _argumentList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__argumentList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AstNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__argumentList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x060031F3 RID: 12787 RVA: 0x0010BE90 File Offset: 0x0010A090
		// (set) Token: 0x060031F4 RID: 12788 RVA: 0x0010BEB9 File Offset: 0x0010A0B9
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x060031F5 RID: 12789 RVA: 0x0010BEE0 File Offset: 0x0010A0E0
		// (set) Token: 0x060031F6 RID: 12790 RVA: 0x0010BF09 File Offset: 0x0010A109
		public unsafe string _prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Function.NativeFieldInfoPtr__prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x060031F7 RID: 12791 RVA: 0x0010BF30 File Offset: 0x0010A130
		// (set) Token: 0x060031F8 RID: 12792 RVA: 0x0010BF5B File Offset: 0x0010A15B
		public unsafe static Il2CppStructArray<XPathResultType> ReturnTypes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Function.NativeFieldInfoPtr_ReturnTypes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<XPathResultType>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Function.NativeFieldInfoPtr_ReturnTypes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002776 RID: 10102
		private static readonly IntPtr NativeFieldInfoPtr__functionType;

		// Token: 0x04002777 RID: 10103
		private static readonly IntPtr NativeFieldInfoPtr__argumentList;

		// Token: 0x04002778 RID: 10104
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04002779 RID: 10105
		private static readonly IntPtr NativeFieldInfoPtr__prefix;

		// Token: 0x0400277A RID: 10106
		private static readonly IntPtr NativeFieldInfoPtr_ReturnTypes;

		// Token: 0x0400277B RID: 10107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FunctionType_List_1_AstNode_0;

		// Token: 0x0400277C RID: 10108
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_List_1_AstNode_0;

		// Token: 0x0400277D RID: 10109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_FunctionType_AstNode_0;

		// Token: 0x0400277E RID: 10110
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x0400277F RID: 10111
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;

		// Token: 0x0200027C RID: 636
		public enum FunctionType
		{
			// Token: 0x04002781 RID: 10113
			FuncLast,
			// Token: 0x04002782 RID: 10114
			FuncPosition,
			// Token: 0x04002783 RID: 10115
			FuncCount,
			// Token: 0x04002784 RID: 10116
			FuncID,
			// Token: 0x04002785 RID: 10117
			FuncLocalName,
			// Token: 0x04002786 RID: 10118
			FuncNameSpaceUri,
			// Token: 0x04002787 RID: 10119
			FuncName,
			// Token: 0x04002788 RID: 10120
			FuncString,
			// Token: 0x04002789 RID: 10121
			FuncBoolean,
			// Token: 0x0400278A RID: 10122
			FuncNumber,
			// Token: 0x0400278B RID: 10123
			FuncTrue,
			// Token: 0x0400278C RID: 10124
			FuncFalse,
			// Token: 0x0400278D RID: 10125
			FuncNot,
			// Token: 0x0400278E RID: 10126
			FuncConcat,
			// Token: 0x0400278F RID: 10127
			FuncStartsWith,
			// Token: 0x04002790 RID: 10128
			FuncContains,
			// Token: 0x04002791 RID: 10129
			FuncSubstringBefore,
			// Token: 0x04002792 RID: 10130
			FuncSubstringAfter,
			// Token: 0x04002793 RID: 10131
			FuncSubstring,
			// Token: 0x04002794 RID: 10132
			FuncStringLength,
			// Token: 0x04002795 RID: 10133
			FuncNormalize,
			// Token: 0x04002796 RID: 10134
			FuncTranslate,
			// Token: 0x04002797 RID: 10135
			FuncLang,
			// Token: 0x04002798 RID: 10136
			FuncSum,
			// Token: 0x04002799 RID: 10137
			FuncFloor,
			// Token: 0x0400279A RID: 10138
			FuncCeiling,
			// Token: 0x0400279B RID: 10139
			FuncRound,
			// Token: 0x0400279C RID: 10140
			FuncUserDefined
		}
	}
}
