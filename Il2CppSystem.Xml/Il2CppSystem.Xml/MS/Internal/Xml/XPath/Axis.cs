using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000278 RID: 632
	public class Axis : AstNode
	{
		// Token: 0x060031C2 RID: 12738 RVA: 0x0010AF6C File Offset: 0x0010916C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 558990, RefRangeEnd = 558995, XrefRangeStart = 558983, XrefRangeEnd = 558990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Axis(Axis.AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Axis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref axisType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nodetype;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_String_String_XPathNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060031C3 RID: 12739 RVA: 0x0010B024 File Offset: 0x00109224
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 559004, RefRangeEnd = 559008, XrefRangeStart = 558995, XrefRangeEnd = 559004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Axis(Axis.AxisType axisType, AstNode input)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Axis>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref axisType;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(input);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x060031C4 RID: 12740 RVA: 0x0010B09C File Offset: 0x0010929C
		public unsafe override AstNode.AstType Type
		{
			[CallerCount(113)]
			[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Axis.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x0010B0F8 File Offset: 0x001092F8
		public unsafe override XPathResultType ReturnType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 506384, RefRangeEnd = 506387, XrefRangeStart = 506384, XrefRangeEnd = 506387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Axis.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x060031C6 RID: 12742 RVA: 0x0010B154 File Offset: 0x00109354
		// (set) Token: 0x060031C7 RID: 12743 RVA: 0x0010B1AC File Offset: 0x001093AC
		public unsafe AstNode Input
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_Input_Public_get_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_set_Input_Public_set_Void_AstNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x060031C8 RID: 12744 RVA: 0x0010B208 File Offset: 0x00109408
		public unsafe string Prefix
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x0010B254 File Offset: 0x00109454
		public unsafe string Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x060031CA RID: 12746 RVA: 0x0010B2A0 File Offset: 0x001094A0
		public unsafe XPathNodeType NodeType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x0010B2F0 File Offset: 0x001094F0
		public unsafe Axis.AxisType TypeOfAxis
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_TypeOfAxis_Public_get_AxisType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x060031CC RID: 12748 RVA: 0x0010B340 File Offset: 0x00109540
		public unsafe bool AbbrAxis
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_AbbrAxis_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x0010B390 File Offset: 0x00109590
		// (set) Token: 0x060031CE RID: 12750 RVA: 0x0010B3DC File Offset: 0x001095DC
		public unsafe string Urn
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_get_Urn_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Axis.NativeMethodInfoPtr_set_Urn_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x0010B438 File Offset: 0x00109638
		// Note: this type is marked as 'beforefieldinit'.
		static Axis()
		{
			Il2CppClassPointerStore<Axis>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "MS.Internal.Xml.XPath", "Axis");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Axis>.NativeClassPtr);
			Axis.NativeFieldInfoPtr__axisType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_axisType");
			Axis.NativeFieldInfoPtr__input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_input");
			Axis.NativeFieldInfoPtr__prefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_prefix");
			Axis.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_name");
			Axis.NativeFieldInfoPtr__nodeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_nodeType");
			Axis.NativeFieldInfoPtr_abbrAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "abbrAxis");
			Axis.NativeFieldInfoPtr__urn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Axis>.NativeClassPtr, "_urn");
			Axis.NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_String_String_XPathNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669863);
			Axis.NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669864);
			Axis.NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669865);
			Axis.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669866);
			Axis.NativeMethodInfoPtr_get_Input_Public_get_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669867);
			Axis.NativeMethodInfoPtr_set_Input_Public_set_Void_AstNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669868);
			Axis.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669869);
			Axis.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669870);
			Axis.NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669871);
			Axis.NativeMethodInfoPtr_get_TypeOfAxis_Public_get_AxisType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669872);
			Axis.NativeMethodInfoPtr_get_AbbrAxis_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669873);
			Axis.NativeMethodInfoPtr_get_Urn_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669874);
			Axis.NativeMethodInfoPtr_set_Urn_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Axis>.NativeClassPtr, 100669875);
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x0010B5F8 File Offset: 0x001097F8
		public Axis(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x0010B604 File Offset: 0x00109804
		// (set) Token: 0x060031D2 RID: 12754 RVA: 0x0010B62C File Offset: 0x0010982C
		public unsafe Axis.AxisType _axisType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__axisType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__axisType)) = value;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x0010B650 File Offset: 0x00109850
		// (set) Token: 0x060031D4 RID: 12756 RVA: 0x0010B684 File Offset: 0x00109884
		public unsafe AstNode _input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AstNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060031D5 RID: 12757 RVA: 0x0010B6AC File Offset: 0x001098AC
		// (set) Token: 0x060031D6 RID: 12758 RVA: 0x0010B6D5 File Offset: 0x001098D5
		public unsafe string _prefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__prefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__prefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060031D7 RID: 12759 RVA: 0x0010B6FC File Offset: 0x001098FC
		// (set) Token: 0x060031D8 RID: 12760 RVA: 0x0010B725 File Offset: 0x00109925
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x060031D9 RID: 12761 RVA: 0x0010B74C File Offset: 0x0010994C
		// (set) Token: 0x060031DA RID: 12762 RVA: 0x0010B774 File Offset: 0x00109974
		public unsafe XPathNodeType _nodeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__nodeType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__nodeType)) = value;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x060031DB RID: 12763 RVA: 0x0010B798 File Offset: 0x00109998
		// (set) Token: 0x060031DC RID: 12764 RVA: 0x0010B7C0 File Offset: 0x001099C0
		public unsafe bool abbrAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr_abbrAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr_abbrAxis)) = value;
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x060031DD RID: 12765 RVA: 0x0010B7E4 File Offset: 0x001099E4
		// (set) Token: 0x060031DE RID: 12766 RVA: 0x0010B80D File Offset: 0x00109A0D
		public unsafe string _urn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__urn);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Axis.NativeFieldInfoPtr__urn), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400274E RID: 10062
		private static readonly IntPtr NativeFieldInfoPtr__axisType;

		// Token: 0x0400274F RID: 10063
		private static readonly IntPtr NativeFieldInfoPtr__input;

		// Token: 0x04002750 RID: 10064
		private static readonly IntPtr NativeFieldInfoPtr__prefix;

		// Token: 0x04002751 RID: 10065
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x04002752 RID: 10066
		private static readonly IntPtr NativeFieldInfoPtr__nodeType;

		// Token: 0x04002753 RID: 10067
		private static readonly IntPtr NativeFieldInfoPtr_abbrAxis;

		// Token: 0x04002754 RID: 10068
		private static readonly IntPtr NativeFieldInfoPtr__urn;

		// Token: 0x04002755 RID: 10069
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_String_String_XPathNodeType_0;

		// Token: 0x04002756 RID: 10070
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AxisType_AstNode_0;

		// Token: 0x04002757 RID: 10071
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_get_AstType_0;

		// Token: 0x04002758 RID: 10072
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_get_XPathResultType_0;

		// Token: 0x04002759 RID: 10073
		private static readonly IntPtr NativeMethodInfoPtr_get_Input_Public_get_AstNode_0;

		// Token: 0x0400275A RID: 10074
		private static readonly IntPtr NativeMethodInfoPtr_set_Input_Public_set_Void_AstNode_0;

		// Token: 0x0400275B RID: 10075
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x0400275C RID: 10076
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x0400275D RID: 10077
		private static readonly IntPtr NativeMethodInfoPtr_get_NodeType_Public_get_XPathNodeType_0;

		// Token: 0x0400275E RID: 10078
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeOfAxis_Public_get_AxisType_0;

		// Token: 0x0400275F RID: 10079
		private static readonly IntPtr NativeMethodInfoPtr_get_AbbrAxis_Public_get_Boolean_0;

		// Token: 0x04002760 RID: 10080
		private static readonly IntPtr NativeMethodInfoPtr_get_Urn_Public_get_String_0;

		// Token: 0x04002761 RID: 10081
		private static readonly IntPtr NativeMethodInfoPtr_set_Urn_Public_set_Void_String_0;

		// Token: 0x02000279 RID: 633
		public enum AxisType
		{
			// Token: 0x04002763 RID: 10083
			Ancestor,
			// Token: 0x04002764 RID: 10084
			AncestorOrSelf,
			// Token: 0x04002765 RID: 10085
			Attribute,
			// Token: 0x04002766 RID: 10086
			Child,
			// Token: 0x04002767 RID: 10087
			Descendant,
			// Token: 0x04002768 RID: 10088
			DescendantOrSelf,
			// Token: 0x04002769 RID: 10089
			Following,
			// Token: 0x0400276A RID: 10090
			FollowingSibling,
			// Token: 0x0400276B RID: 10091
			Namespace,
			// Token: 0x0400276C RID: 10092
			Parent,
			// Token: 0x0400276D RID: 10093
			Preceding,
			// Token: 0x0400276E RID: 10094
			PrecedingSibling,
			// Token: 0x0400276F RID: 10095
			Self,
			// Token: 0x04002770 RID: 10096
			None
		}
	}
}
