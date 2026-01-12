using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000F0 RID: 240
	public sealed class RegexFCD : ValueType
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x0003CBEC File Offset: 0x0003ADEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575323, XrefRangeEnd = 575332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFCD(Span<int> intStack)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(intStack);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0003CC54 File Offset: 0x0003AE54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575372, RefRangeEnd = 575373, XrefRangeStart = 575332, XrefRangeEnd = 575372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Nullable<RegexPrefix> FirstChars(RegexTree t)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_FirstChars_Public_Static_Nullable_1_RegexPrefix_RegexTree_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Nullable<RegexPrefix>(intPtr);
			}
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0003CCA8 File Offset: 0x0003AEA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575385, RefRangeEnd = 575386, XrefRangeStart = 575373, XrefRangeEnd = 575385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexPrefix Prefix(RegexTree tree)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_Prefix_Public_Static_RegexPrefix_RegexTree_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new RegexPrefix(intPtr);
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0003CCFC File Offset: 0x0003AEFC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575399, RefRangeEnd = 575400, XrefRangeStart = 575386, XrefRangeEnd = 575399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Anchors(RegexTree tree)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_Anchors_Public_Static_Int32_RegexTree_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0003CD54 File Offset: 0x0003AF54
		[CallerCount(0)]
		public unsafe static int AnchorFromType(int type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref type;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_AnchorFromType_Private_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0003CDA8 File Offset: 0x0003AFA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575400, XrefRangeEnd = 575405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushInt(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_PushInt_Private_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0003CE04 File Offset: 0x0003B004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575405, XrefRangeEnd = 575406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IntIsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_IntIsEmpty_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0003CE5C File Offset: 0x0003B05C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575406, XrefRangeEnd = 575407, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int PopInt()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_PopInt_Private_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BDB RID: 3035 RVA: 0x0003CEB4 File Offset: 0x0003B0B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575411, RefRangeEnd = 575412, XrefRangeStart = 575407, XrefRangeEnd = 575411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushFC(RegexFC fc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_PushFC_Private_Void_RegexFC_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0003CF14 File Offset: 0x0003B114
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575412, XrefRangeEnd = 575413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool FCIsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_FCIsEmpty_Private_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0003CF6C File Offset: 0x0003B16C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575421, RefRangeEnd = 575422, XrefRangeStart = 575413, XrefRangeEnd = 575421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC PopFC()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_PopFC_Private_RegexFC_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexFC>(intPtr3) : null;
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x0003CFC8 File Offset: 0x0003B1C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575422, XrefRangeEnd = 575427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC TopFC()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_TopFC_Private_RegexFC_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexFC>(intPtr3) : null;
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0003D024 File Offset: 0x0003B224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 575427, XrefRangeEnd = 575434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0003D06C File Offset: 0x0003B26C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575453, RefRangeEnd = 575454, XrefRangeStart = 575434, XrefRangeEnd = 575453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexFC RegexFCFromRegexTree(RegexTree tree)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_RegexFCFromRegexTree_Private_RegexFC_RegexTree_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexFC>(intPtr3) : null;
			}
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x0003D0E0 File Offset: 0x0003B2E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575454, RefRangeEnd = 575455, XrefRangeStart = 575454, XrefRangeEnd = 575454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SkipChild()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_SkipChild_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0003D128 File Offset: 0x0003B328
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 575467, RefRangeEnd = 575470, XrefRangeStart = 575455, XrefRangeEnd = 575467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalculateFC(int NodeType, RegexNode node, int CurIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref NodeType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref CurIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexFCD.NativeMethodInfoPtr_CalculateFC_Private_Void_Int32_RegexNode_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0003D1AC File Offset: 0x0003B3AC
		// Note: this type is marked as 'beforefieldinit'.
		static RegexFCD()
		{
			Il2CppClassPointerStore<RegexFCD>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexFCD");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr);
			RegexFCD.NativeFieldInfoPtr__fcStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, "_fcStack");
			RegexFCD.NativeFieldInfoPtr__intStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, "_intStack");
			RegexFCD.NativeFieldInfoPtr__skipAllChildren = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, "_skipAllChildren");
			RegexFCD.NativeFieldInfoPtr__skipchild = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, "_skipchild");
			RegexFCD.NativeFieldInfoPtr__failed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, "_failed");
			RegexFCD.NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664691);
			RegexFCD.NativeMethodInfoPtr_FirstChars_Public_Static_Nullable_1_RegexPrefix_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664692);
			RegexFCD.NativeMethodInfoPtr_Prefix_Public_Static_RegexPrefix_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664693);
			RegexFCD.NativeMethodInfoPtr_Anchors_Public_Static_Int32_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664694);
			RegexFCD.NativeMethodInfoPtr_AnchorFromType_Private_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664695);
			RegexFCD.NativeMethodInfoPtr_PushInt_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664696);
			RegexFCD.NativeMethodInfoPtr_IntIsEmpty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664697);
			RegexFCD.NativeMethodInfoPtr_PopInt_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664698);
			RegexFCD.NativeMethodInfoPtr_PushFC_Private_Void_RegexFC_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664699);
			RegexFCD.NativeMethodInfoPtr_FCIsEmpty_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664700);
			RegexFCD.NativeMethodInfoPtr_PopFC_Private_RegexFC_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664701);
			RegexFCD.NativeMethodInfoPtr_TopFC_Private_RegexFC_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664702);
			RegexFCD.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664703);
			RegexFCD.NativeMethodInfoPtr_RegexFCFromRegexTree_Private_RegexFC_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664704);
			RegexFCD.NativeMethodInfoPtr_SkipChild_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664705);
			RegexFCD.NativeMethodInfoPtr_CalculateFC_Private_Void_Int32_RegexNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr, 100664706);
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000042F3 File Offset: 0x000024F3
		public RegexFCD(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0003D380 File Offset: 0x0003B580
		public RegexFCD()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexFCD>.NativeClassPtr))
		{
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0003D394 File Offset: 0x0003B594
		// (set) Token: 0x06000BE7 RID: 3047 RVA: 0x0003D3C8 File Offset: 0x0003B5C8
		public unsafe List<RegexFC> _fcStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__fcStack);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RegexFC>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__fcStack), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x0003D3F0 File Offset: 0x0003B5F0
		// (set) Token: 0x06000BE9 RID: 3049 RVA: 0x0003D422 File Offset: 0x0003B622
		public Il2CppSystem.Collections.Generic.ValueListBuilder<int> _intStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__intStack);
				return new Il2CppSystem.Collections.Generic.ValueListBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__intStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000BEA RID: 3050 RVA: 0x0003D458 File Offset: 0x0003B658
		// (set) Token: 0x06000BEB RID: 3051 RVA: 0x0003D480 File Offset: 0x0003B680
		public unsafe bool _skipAllChildren
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__skipAllChildren);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__skipAllChildren)) = value;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0003D4A4 File Offset: 0x0003B6A4
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x0003D4CC File Offset: 0x0003B6CC
		public unsafe bool _skipchild
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__skipchild);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__skipchild)) = value;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000BEE RID: 3054 RVA: 0x0003D4F0 File Offset: 0x0003B6F0
		// (set) Token: 0x06000BEF RID: 3055 RVA: 0x0003D518 File Offset: 0x0003B718
		public unsafe bool _failed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__failed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexFCD.NativeFieldInfoPtr__failed)) = value;
			}
		}

		// Token: 0x04000941 RID: 2369
		private static readonly IntPtr NativeFieldInfoPtr__fcStack;

		// Token: 0x04000942 RID: 2370
		private static readonly IntPtr NativeFieldInfoPtr__intStack;

		// Token: 0x04000943 RID: 2371
		private static readonly IntPtr NativeFieldInfoPtr__skipAllChildren;

		// Token: 0x04000944 RID: 2372
		private static readonly IntPtr NativeFieldInfoPtr__skipchild;

		// Token: 0x04000945 RID: 2373
		private static readonly IntPtr NativeFieldInfoPtr__failed;

		// Token: 0x04000946 RID: 2374
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_0;

		// Token: 0x04000947 RID: 2375
		private static readonly IntPtr NativeMethodInfoPtr_FirstChars_Public_Static_Nullable_1_RegexPrefix_RegexTree_0;

		// Token: 0x04000948 RID: 2376
		private static readonly IntPtr NativeMethodInfoPtr_Prefix_Public_Static_RegexPrefix_RegexTree_0;

		// Token: 0x04000949 RID: 2377
		private static readonly IntPtr NativeMethodInfoPtr_Anchors_Public_Static_Int32_RegexTree_0;

		// Token: 0x0400094A RID: 2378
		private static readonly IntPtr NativeMethodInfoPtr_AnchorFromType_Private_Static_Int32_Int32_0;

		// Token: 0x0400094B RID: 2379
		private static readonly IntPtr NativeMethodInfoPtr_PushInt_Private_Void_Int32_0;

		// Token: 0x0400094C RID: 2380
		private static readonly IntPtr NativeMethodInfoPtr_IntIsEmpty_Private_Boolean_0;

		// Token: 0x0400094D RID: 2381
		private static readonly IntPtr NativeMethodInfoPtr_PopInt_Private_Int32_0;

		// Token: 0x0400094E RID: 2382
		private static readonly IntPtr NativeMethodInfoPtr_PushFC_Private_Void_RegexFC_0;

		// Token: 0x0400094F RID: 2383
		private static readonly IntPtr NativeMethodInfoPtr_FCIsEmpty_Private_Boolean_0;

		// Token: 0x04000950 RID: 2384
		private static readonly IntPtr NativeMethodInfoPtr_PopFC_Private_RegexFC_0;

		// Token: 0x04000951 RID: 2385
		private static readonly IntPtr NativeMethodInfoPtr_TopFC_Private_RegexFC_0;

		// Token: 0x04000952 RID: 2386
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04000953 RID: 2387
		private static readonly IntPtr NativeMethodInfoPtr_RegexFCFromRegexTree_Private_RegexFC_RegexTree_0;

		// Token: 0x04000954 RID: 2388
		private static readonly IntPtr NativeMethodInfoPtr_SkipChild_Private_Void_0;

		// Token: 0x04000955 RID: 2389
		private static readonly IntPtr NativeMethodInfoPtr_CalculateFC_Private_Void_Int32_RegexNode_Int32_0;
	}
}
