using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F4 RID: 244
	public sealed class RegexNode : Object
	{
		// Token: 0x06000C44 RID: 3140 RVA: 0x0003F218 File Offset: 0x0003D418
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575790, XrefRangeEnd = 575791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode(int type, RegexOptions options)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x0003F288 File Offset: 0x0003D488
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575791, XrefRangeEnd = 575792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode(int type, RegexOptions options, char ch)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ch;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Char_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0003F30C File Offset: 0x0003D50C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575794, RefRangeEnd = 575795, XrefRangeStart = 575792, XrefRangeEnd = 575794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode(int type, RegexOptions options, string str)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(str);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x0003F394 File Offset: 0x0003D594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575795, XrefRangeEnd = 575796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode(int type, RegexOptions options, int m)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x0003F418 File Offset: 0x0003D618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575796, XrefRangeEnd = 575797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode(int type, RegexOptions options, int m, int n)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexNode>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref m;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref n;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x0003F4B0 File Offset: 0x0003D6B0
		[CallerCount(0)]
		public unsafe bool UseOptionR()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_UseOptionR_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0003F500 File Offset: 0x0003D700
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 575801, RefRangeEnd = 575803, XrefRangeStart = 575797, XrefRangeEnd = 575801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReverseLeft()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReverseLeft_Public_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x0003F558 File Offset: 0x0003D758
		[CallerCount(0)]
		public unsafe void MakeRep(int type, int min, int max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_MakeRep_Private_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0003F5D4 File Offset: 0x0003D7D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575804, RefRangeEnd = 575805, XrefRangeStart = 575803, XrefRangeEnd = 575804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode Reduce()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_Reduce_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x0003F62C File Offset: 0x0003D82C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 575813, RefRangeEnd = 575815, XrefRangeStart = 575805, XrefRangeEnd = 575813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode StripEnation(int emptyType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref emptyType;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_StripEnation_Private_RegexNode_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x0003F694 File Offset: 0x0003D894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575815, XrefRangeEnd = 575819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReduceGroup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReduceGroup_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x0003F6EC File Offset: 0x0003D8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575819, XrefRangeEnd = 575831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReduceRep()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReduceRep_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x0003F744 File Offset: 0x0003D944
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575831, XrefRangeEnd = 575845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReduceSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReduceSet_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x0003F79C File Offset: 0x0003D99C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575895, RefRangeEnd = 575896, XrefRangeStart = 575845, XrefRangeEnd = 575895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReduceAlternation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReduceAlternation_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x0003F7F4 File Offset: 0x0003D9F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575896, XrefRangeEnd = 575942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode ReduceConcatenation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ReduceConcatenation_Private_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x0003F84C File Offset: 0x0003DA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575942, XrefRangeEnd = 575952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode MakeQuantifier(bool lazy, int min, int max)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lazy;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref min;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref max;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_MakeQuantifier_Public_RegexNode_Boolean_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0003F8DC File Offset: 0x0003DADC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 575965, RefRangeEnd = 575976, XrefRangeStart = 575952, XrefRangeEnd = 575965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddChild(RegexNode newChild)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(newChild);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_AddChild_Public_Void_RegexNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x0003F938 File Offset: 0x0003DB38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 575980, RefRangeEnd = 575982, XrefRangeStart = 575976, XrefRangeEnd = 575980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexNode Child(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_Child_Public_RegexNode_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr3) : null;
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x0003F9A0 File Offset: 0x0003DBA0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 575983, RefRangeEnd = 575987, XrefRangeStart = 575982, XrefRangeEnd = 575983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ChildCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_ChildCount_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x0003F9F0 File Offset: 0x0003DBF0
		[CallerCount(0)]
		public unsafe int Type()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexNode.NativeMethodInfoPtr_Type_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x0003FA40 File Offset: 0x0003DC40
		// Note: this type is marked as 'beforefieldinit'.
		static RegexNode()
		{
			Il2CppClassPointerStore<RegexNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexNode>.NativeClassPtr);
			RegexNode.NativeFieldInfoPtr_NType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "NType");
			RegexNode.NativeFieldInfoPtr_Children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "Children");
			RegexNode.NativeFieldInfoPtr_Str = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "Str");
			RegexNode.NativeFieldInfoPtr_Ch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "Ch");
			RegexNode.NativeFieldInfoPtr_M = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "M");
			RegexNode.NativeFieldInfoPtr_N = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "N");
			RegexNode.NativeFieldInfoPtr_Options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "Options");
			RegexNode.NativeFieldInfoPtr_Next = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, "Next");
			RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664761);
			RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664762);
			RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664763);
			RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664764);
			RegexNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664765);
			RegexNode.NativeMethodInfoPtr_UseOptionR_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664766);
			RegexNode.NativeMethodInfoPtr_ReverseLeft_Public_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664767);
			RegexNode.NativeMethodInfoPtr_MakeRep_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664768);
			RegexNode.NativeMethodInfoPtr_Reduce_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664769);
			RegexNode.NativeMethodInfoPtr_StripEnation_Private_RegexNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664770);
			RegexNode.NativeMethodInfoPtr_ReduceGroup_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664771);
			RegexNode.NativeMethodInfoPtr_ReduceRep_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664772);
			RegexNode.NativeMethodInfoPtr_ReduceSet_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664773);
			RegexNode.NativeMethodInfoPtr_ReduceAlternation_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664774);
			RegexNode.NativeMethodInfoPtr_ReduceConcatenation_Private_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664775);
			RegexNode.NativeMethodInfoPtr_MakeQuantifier_Public_RegexNode_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664776);
			RegexNode.NativeMethodInfoPtr_AddChild_Public_Void_RegexNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664777);
			RegexNode.NativeMethodInfoPtr_Child_Public_RegexNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664778);
			RegexNode.NativeMethodInfoPtr_ChildCount_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664779);
			RegexNode.NativeMethodInfoPtr_Type_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexNode>.NativeClassPtr, 100664780);
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x0000257C File Offset: 0x0000077C
		public RegexNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000C5A RID: 3162 RVA: 0x0003FCA0 File Offset: 0x0003DEA0
		// (set) Token: 0x06000C5B RID: 3163 RVA: 0x0003FCC8 File Offset: 0x0003DEC8
		public unsafe int NType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_NType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_NType)) = value;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0003FCEC File Offset: 0x0003DEEC
		// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0003FD20 File Offset: 0x0003DF20
		public unsafe List<RegexNode> Children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RegexNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0003FD48 File Offset: 0x0003DF48
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0003FD71 File Offset: 0x0003DF71
		public unsafe string Str
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Str);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Str), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0003FD98 File Offset: 0x0003DF98
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0003FDC0 File Offset: 0x0003DFC0
		public unsafe char Ch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Ch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Ch)) = value;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x0003FDE4 File Offset: 0x0003DFE4
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x0003FE0C File Offset: 0x0003E00C
		public unsafe int M
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_M);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_M)) = value;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0003FE30 File Offset: 0x0003E030
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x0003FE58 File Offset: 0x0003E058
		public unsafe int N
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_N);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_N)) = value;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x0003FE7C File Offset: 0x0003E07C
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x0003FEA4 File Offset: 0x0003E0A4
		public unsafe RegexOptions Options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Options)) = value;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0003FEC8 File Offset: 0x0003E0C8
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x0003FEFC File Offset: 0x0003E0FC
		public unsafe RegexNode Next
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Next);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegexNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexNode.NativeFieldInfoPtr_Next), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000998 RID: 2456
		private static readonly IntPtr NativeFieldInfoPtr_NType;

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr_Children;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr_Str;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr_Ch;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr_M;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr_N;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr_Options;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr_Next;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_0;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Char_0;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_String_0;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_0;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_RegexOptions_Int32_Int32_0;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeMethodInfoPtr_UseOptionR_Public_Boolean_0;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeMethodInfoPtr_ReverseLeft_Public_RegexNode_0;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr_MakeRep_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr_Reduce_Private_RegexNode_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_StripEnation_Private_RegexNode_Int32_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_ReduceGroup_Private_RegexNode_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_ReduceRep_Private_RegexNode_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_ReduceSet_Private_RegexNode_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_ReduceAlternation_Private_RegexNode_0;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeMethodInfoPtr_ReduceConcatenation_Private_RegexNode_0;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr_MakeQuantifier_Public_RegexNode_Boolean_Int32_Int32_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr_AddChild_Public_Void_RegexNode_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_Child_Public_RegexNode_Int32_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_ChildCount_Public_Int32_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_Type_Public_Int32_0;
	}
}
